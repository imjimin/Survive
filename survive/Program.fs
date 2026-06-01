open System

type Stats = {
    Str: int
    Agi: int
    Int: int
    Luk: int
}

type GameState = {
    HP: int
    MaxHP: int
    Stats: Stats
    Day: int
    EventCountToday: int
    VaccineProgress: int
    Supplies: int
    Noise: int
    HasVaccine: bool
    IsGameOver: bool
    EndingType: string option
}

type EventType =
    | ZombieEncounter
    | AbandonedStore
    | InjuredSurvivor
    | RuinedLaboratory
    | QuietStreet
    | MilitaryCache
    | ResearchConvoy
    | FinalBreakthrough

let rng = Random()

let createInitialStats () =
    let values = [| 3; 3; 3; 3 |]
    let mutable remaining = 8

    while remaining > 0 do
        let index = rng.Next(0, values.Length)

        if values[index] < 7 then
            values[index] <- values[index] + 1
            remaining <- remaining - 1

    {
        Str = values[0]
        Agi = values[1]
        Int = values[2]
        Luk = values[3]
    }

let initialState = {
    HP = 100
    MaxHP = 100
    Stats = createInitialStats ()
    Day = 1
    EventCountToday = 0
    VaccineProgress = 0
    Supplies = 3
    Noise = 0
    HasVaccine = false
    IsGameOver = false
    EndingType = None
}

let readInput () =
    match Console.ReadLine() with
    | null -> "quit"
    | input -> input.Trim()

let clamp low high value =
    max low (min high value)

let clampHP state hp =
    clamp 0 state.MaxHP hp

let updateStats stats state =
    { state with Stats = stats }

let addHP amount state =
    { state with HP = clampHP state (state.HP + amount) }

let addSupplies amount state =
    { state with Supplies = max 0 (state.Supplies + amount) }

let addNoise amount state =
    { state with Noise = clamp 0 6 (state.Noise + amount) }

let addProgress amount state =
    { state with VaccineProgress = clamp 0 10 (state.VaccineProgress + amount) }

let checkVaccineProgress state =
    if state.VaccineProgress >= 10 then
        { state with HasVaccine = true }
    else
        state

let effective stat luck =
    stat + (luck / 2)

let threat state =
    7 + state.Day + state.EventCountToday + state.Noise

let gapDamage required actual multiplier minimumDamage =
    let gap = max 0 (required - actual)
    minimumDamage + gap * multiplier

let capDamage maximum damage =
    min maximum damage

let statRangeChance minChance maxChance stat =
    let statInRange = clamp 5 20 stat
    minChance + ((statInRange - 5) * (maxChance - minChance)) / 15

let successChance stat =
    let chance =
        if stat <= 7 then
            clamp 10 90 (10 + (stat - 3) * 20)
        else
            statRangeChance 90 95 stat

    chance - 8

let successChanceWithBonus stat bonus =
    clamp 10 95 (successChance stat + bonus)

let rollSuccess chance =
    rng.Next(1, 101) <= chance

let successChanceWithDifficulty stat difficulty =
    clamp 5 85 (successChance stat - difficulty)

let lateSuccessChanceWithDifficulty stat difficulty =
    let latePenalty = max 0 (difficulty - 40)
    clamp 5 85 (statRangeChance 5 85 stat - latePenalty - 8)

let finalChoiceChance stat state =
    clamp 10 65 (statRangeChance 15 65 stat - state.Noise * 4)

let dayDifficulty state =
    match state.Day with
    | 1 | 2 -> 10 + state.Noise * 4
    | 3 | 4 -> 25 + state.Noise * 5
    | 5 | 6 -> 40 + state.Noise * 6
    | _ -> 55 + state.Noise * 8

let printStats state =
    printfn "HP: %d / %d" state.HP state.MaxHP
    printfn "str: %d" state.Stats.Str
    printfn "agi: %d" state.Stats.Agi
    printfn "int: %d" state.Stats.Int
    printfn "luk: %d" state.Stats.Luk
    printfn "Supplies: %d" state.Supplies
    printfn "Noise: %d / 6" state.Noise
    printfn "Day: %d / 7" state.Day
    printfn "Vaccine Progress: %d / 10" state.VaccineProgress

let printStartScreen state =
    printfn "=============================="
    printfn "          Survive!"
    printfn "=============================="
    printfn ""
    printfn "You are a survivor in a zombie apocalypse."
    printfn "Find the vaccine within 7 days."
    printfn ""
    printfn "This version rewards planning:"
    printfn "- Choices show their risks before you commit."
    printfn "- Supplies prevent damage and unlock safer options."
    printfn "- Noise makes later encounters more dangerous."
    printfn "- luk affects risky distraction choices; your choices matter most."
    printfn ""
    printfn "Starting Stats:"
    printStats state
    printfn ""
    printfn "Press Enter to start..."
    readInput () |> ignore

let printDayStart state =
    printfn ""
    printfn "=============================="
    printfn "Day %d - Event %d / 3" state.Day (state.EventCountToday + 1)
    printfn "=============================="
    printStats state
    printfn ""

let checkGameOver state =
    if state.HP <= 0 then
        { state with
            HP = 0
            IsGameOver = true
            EndingType = Some "Bad Ending: You died." }

    elif state.HasVaccine then
        { state with
            IsGameOver = true
            EndingType = Some "Happy Ending: You found the vaccine." }

    elif state.Day > 7 then
        { state with
            IsGameOver = true
            EndingType = Some "Bad Ending: You failed to find the vaccine in time." }

    else
        state

let finishEvent state =
    let nextEventCount = state.EventCountToday + 1

    if nextEventCount >= 3 then
        printfn ""
        printfn "The day has ended. Night travel raises the danger."
        { state with
            Day = state.Day + 1
            EventCountToday = 0
            Noise = max 0 (state.Noise - 1) }
        |> checkGameOver
    else
        { state with EventCountToday = nextEventCount }
        |> checkGameOver

let askChoice validChoices =
    let rec loop () =
        printf "> "
        let input = readInput ()

        if input = "quit" then
            input
        elif List.contains input validChoices then
            input
        else
            printfn "Invalid choice. Please enter one of: %s" (String.concat ", " validChoices)
            loop ()

    loop ()

let applyStatBonus statName state =
    match statName with
    | "str" -> { state with Stats = { state.Stats with Str = state.Stats.Str + 1 } }
    | "agi" -> { state with Stats = { state.Stats with Agi = state.Stats.Agi + 1 } }
    | "int" -> { state with Stats = { state.Stats with Int = state.Stats.Int + 1 } }
    | "luk" -> { state with Stats = { state.Stats with Luk = state.Stats.Luk + 1 } }
    | _ -> state

let giveDailyStatBonus state =
    let rec loop remaining currentState =
        if remaining <= 0 then
            currentState
        else
            printfn ""
            printfn "Daily training: assign %d stat point(s)." remaining
            printfn "1. str  2. agi  3. int  4. luk"
            printStats currentState
            printf "> "

            match readInput().ToLower() with
            | "1" | "str" -> loop (remaining - 1) (applyStatBonus "str" currentState)
            | "2" | "agi" -> loop (remaining - 1) (applyStatBonus "agi" currentState)
            | "3" | "int" -> loop (remaining - 1) (applyStatBonus "int" currentState)
            | "4" | "luk" -> loop (remaining - 1) (applyStatBonus "luk" currentState)
            | "quit" ->
                { currentState with
                    IsGameOver = true
                    EndingType = Some "Bad Ending: You gave up." }
            | _ ->
                printfn "Invalid choice. Please choose str, agi, int, or luk."
                loop remaining currentState

    if state.EventCountToday = 0 then
        printfn ""
        printfn "A new day begins. You gain 3 stat points."
        loop 3 state
    else
        state

let randomEvent state =
    let events =
        match state.Day with
        | 1 | 2 ->
            [| AbandonedStore; InjuredSurvivor; QuietStreet; ZombieEncounter |]
        | 3 | 4 ->
            [| ZombieEncounter; RuinedLaboratory; MilitaryCache; InjuredSurvivor |]
        | 5 | 6 ->
            [| MilitaryCache; ResearchConvoy; RuinedLaboratory; ZombieEncounter |]
        | _ ->
            [| FinalBreakthrough; FinalBreakthrough; ResearchConvoy; MilitaryCache |]

    events[rng.Next(0, events.Length)]

let zombieEncounter state =
    let danger = threat state
    let difficulty = dayDifficulty state
    let fightPower = effective state.Stats.Str state.Stats.Luk
    let escapePower = effective state.Stats.Agi state.Stats.Luk
    let fightChance = successChanceWithDifficulty state.Stats.Str difficulty
    let escapeChance = successChanceWithDifficulty state.Stats.Agi difficulty
    let distractChance = successChanceWithDifficulty state.Stats.Luk (difficulty / 2)
    let fightDamage = gapDamage (danger + difficulty / 4) fightPower 4 (5 + state.Day) |> capDamage 85
    let escapeDamage = gapDamage (danger + difficulty / 4 + 1) escapePower 3 (2 + state.Day) |> capDamage 60

    printfn "Event: Zombie Encounter"
    printfn "A zombie blocks the street. Current threat: %d" danger
    printfn "1. Fight it      - %d%% success, high reward, damage %d on failure" fightChance fightDamage
    printfn "2. Run away      - %d%% success, avoid damage if successful" escapeChance
    printfn "3. Distract it   - %d%% success, spend 1 Supply if possible" distractChance

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""
        printfn "You fight with everything you have."

        if rollSuccess fightChance then
            printfn "Success. Your str turns danger into an opening."
            state
            |> updateStats { state.Stats with Str = state.Stats.Str + 1 }
            |> addSupplies 1
        else
            printfn "Failure. You are not strong enough to control the fight."
            state
            |> addHP -fightDamage
            |> addNoise 2

    | "2" ->
        printfn ""
        printfn "You choose distance over pride."

        if rollSuccess escapeChance then
            printfn "Success. Your agi lets you vanish through a side route."
            state |> addNoise -1
        else
            printfn "Failure. You stumble while escaping."
            state
            |> addHP -escapeDamage
            |> addNoise (if escapeDamage = 0 then 0 else 1)

    | "3" ->
        printfn ""

        if state.Supplies <= 0 then
            printfn "You have no supplies to spare. The hesitation hurts."
            state |> addHP -15 |> addNoise 1
        elif rollSuccess distractChance then
            printfn "Success. Your lucky distraction works."
            state |> addSupplies -1 |> addNoise -1
        else
            printfn "Failure. The distraction fails and the zombie follows the sound back to you."
            state |> addSupplies -1 |> addHP -10 |> addNoise 1

    | _ -> state

let abandonedStore state =
    let difficulty = dayDifficulty state
    let carefulNeed = 8 + state.Day
    let quickDamage = max 8 ((10 + difficulty / 5) - effective state.Stats.Agi state.Stats.Luk) * 3 |> capDamage 45
    let carefulPower = effective state.Stats.Int state.Stats.Luk
    let quickChance = successChanceWithDifficulty state.Stats.Agi difficulty
    let carefulChance = successChanceWithDifficulty state.Stats.Int difficulty

    printfn "Event: Abandoned Store"
    printfn "Shelves are scattered, exits are narrow, and noise will travel."
    printfn "1. Quick loot    - %d%% success, agi-based, high supply reward" quickChance
    printfn "2. Careful search- %d%% success, int-based, vaccine progress reward" carefulChance
    printfn "3. Leave quietly - 100%% success, reduce Noise by 1"

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""
        printfn "You grab what you can before the room turns ugly."

        if rollSuccess quickChance then
            printfn "Success. Your agi makes the risky grab pay off."
            state |> addSupplies 3
        else
            printfn "Failure. Your movement is not clean enough to avoid the cost."
            state
            |> addSupplies 2
            |> addHP -quickDamage
            |> addNoise 2

    | "2" ->
        printfn ""

        if rollSuccess carefulChance then
            printfn "Success. Your int turns the store into a jackpot."
            state
            |> addSupplies 2
            |> addProgress 1
        else
            let damage = gapDamage carefulNeed carefulPower 4 4
            printfn "Failure. You miss a warning sign and trigger a noisy collapse."
            state
            |> addSupplies 1
            |> addHP -damage
            |> addNoise 1

    | "3" ->
        printfn ""
        printfn "You leave without greed making the decision for you."
        state |> addNoise -1

    | _ -> state

let injuredSurvivor state =
    let difficulty = dayDifficulty state
    let medicalNeed = 9 + state.Day
    let medicalPower = effective state.Stats.Int state.Stats.Luk
    let treatChance = successChanceWithDifficulty state.Stats.Int difficulty
    let escortChance = successChanceWithDifficulty state.Stats.Str difficulty

    printfn "Event: Injured Survivor"
    printfn "A survivor knows a lab route, but helping them costs time and supplies."
    printfn "1. Treat them    - %d%% success, int-based, spend 1 Supply" treatChance
    printfn "2. Escort them   - %d%% success, str-based, gain route progress" escortChance
    printfn "3. Move on       - 100%% success, no reward, +1 Noise"

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""

        if state.Supplies <= 0 then
            printfn "You have no supplies. Improvising wastes precious energy."
            state |> addHP -(10 + state.Day * 2)
        elif rollSuccess treatChance then
            printfn "Success. Your int makes the treatment efficient."
            state
            |> addSupplies -1
            |> addProgress 1
        else
            printfn "Failure. You help, but not cleanly."
            state
            |> addSupplies -1
            |> addHP -(8 + state.Day * 2)

    | "2" ->
        printfn ""
        let escortPower = effective state.Stats.Str state.Stats.Luk
        let damage = gapDamage (medicalNeed - 1) escortPower 4 2
        printfn "You take the hard road together."

        if rollSuccess escortChance then
            printfn "Success. Your str makes the escort look easy."
            state
            |> updateStats { state.Stats with Str = state.Stats.Str + 1 }
            |> addProgress 1
        else
            printfn "Failure. You protect them, but the route is painful."
            state
            |> addHP -damage
            |> addNoise 1

    | "3" ->
        printfn ""
        printfn "You keep moving. It is safer now, but the noise spreads."
        state |> addNoise 1

    | _ -> state

let ruinedLaboratory state =
    let difficulty = dayDifficulty state
    let analysisNeed = 10 + state.Day - state.VaccineProgress
    let analysisPower = effective state.Stats.Int state.Stats.Luk
    let forceDamage = max 14 (22 + state.Day * 2 + state.Noise * 3 - state.Stats.Str) |> capDamage 70
    let analyzeChance = successChanceWithDifficulty state.Stats.Int difficulty
    let forceChance = successChanceWithDifficulty state.Stats.Str difficulty

    printfn "Event: Ruined Laboratory"
    printfn "This is where the game can be won, but only if you have enough clues."
    printfn "1. Analyze data  - %d%% success, int-based, can finish vaccine with enough progress" analyzeChance
    printfn "2. Force search  - %d%% success, str-based, damage %d on failure" forceChance forceDamage
    printfn "3. Mark exit     - 100%% success, leave safely, reduce Noise by 1"

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""
        let success = rollSuccess analyzeChance

        if success && state.VaccineProgress >= 10 then
            printfn "You connect the data, isolate the sample, and secure the vaccine."
            { state with HasVaccine = true }
        elif success then
            printfn "Success. Your int makes the lab readable."
            state |> addProgress 2 |> checkVaccineProgress
        else
            let damage = gapDamage analysisNeed analysisPower 3 5
            printfn "Failure. The lab is too complex under pressure. You salvage a clue, but get hurt."
            state
            |> addProgress 1
            |> addHP -damage

    | "2" ->
        printfn ""
        printfn "You break through locked rooms by force."

        if rollSuccess forceChance then
            printfn "Success. Your str lets you force the right door quickly."
            state
            |> addProgress 2
            |> addNoise 1
        else
            printfn "Failure. You make progress, but the building punishes the brute-force route."
            state
            |> addProgress 1
            |> addHP -forceDamage
            |> addNoise 2

    | "3" ->
        printfn ""
        printfn "You memorize the exits and back out before the building wakes up."
        state |> addNoise -1

    | _ -> state

let quietStreet state =
    let difficulty = dayDifficulty state / 2
    let trainChance = successChanceWithDifficulty state.Stats.Agi difficulty
    let studyChance = successChanceWithDifficulty state.Stats.Int difficulty

    printfn "Event: Quiet Street"
    printfn "For once, nothing is chasing you. This is a chance to prepare."
    printfn "1. Rest          - 100%% success, spend 1 Supply, recover HP"
    printfn "2. Train route   - %d%% success, agi-based, improve movement" trainChance
    printfn "3. Study notes   - %d%% success, int-based, improve research skill" studyChance

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""

        if state.Supplies > 0 then
            printfn "Food, bandages, and a closed door make a real rest possible."
            state |> addSupplies -1 |> addHP 25
        else
            printfn "You try to rest without supplies. It barely helps."
            state |> addHP 8

    | "2" ->
        printfn ""

        if rollSuccess trainChance then
            printfn "Success. You map alleys and practice moving without freezing."
            state |> updateStats { state.Stats with Agi = state.Stats.Agi + 1 }
        else
            printfn "Failure. The route is harder than expected, but the practice still teaches you something."
            state
            |> updateStats { state.Stats with Agi = state.Stats.Agi + 1 }
            |> addNoise 1

    | "3" ->
        printfn ""

        if state.VaccineProgress <= 0 then
            printfn "You have no useful notes yet. The quiet helps you focus anyway."
            state |> addNoise -1
        elif rollSuccess studyChance then
            printfn "Success. You turn clues into understanding."
            state |> updateStats { state.Stats with Int = state.Stats.Int + 1 }
        else
            printfn "Failure. The notes do not click yet."
            state

    | _ -> state

let militaryCache state =
    let difficulty = dayDifficulty state + 15
    let breachChance = lateSuccessChanceWithDifficulty state.Stats.Str difficulty
    let sneakChance = lateSuccessChanceWithDifficulty state.Stats.Agi difficulty
    let forcedDamage = 20 + state.Day * 3 + state.Noise * 4 |> capDamage 75

    printfn "Event: Military Cache"
    printfn "A locked military cache sits behind a swarm-heavy checkpoint."
    printfn "This late-game event is dangerous, but the reward can change the run."
    printfn "1. Breach door   - %d%% success, str-based, huge supplies and progress" breachChance
    printfn "2. Sneak inside  - %d%% success, agi-based, good supplies, lower noise" sneakChance
    printfn "3. Retreat       - 100%% success, avoid risk, reduce Noise by 1"

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""

        if rollSuccess breachChance then
            printfn "Success. Your str breaks the cache open before the swarm closes in."
            state
            |> addSupplies 4
            |> addProgress 2
            |> updateStats { state.Stats with Str = state.Stats.Str + 1 }
            |> addNoise 2
        else
            printfn "Failure. The door holds, and the noise brings the swarm to you."
            state
            |> addHP -forcedDamage
            |> addNoise 3

    | "2" ->
        printfn ""

        if rollSuccess sneakChance then
            printfn "Success. Your agi gets you through a maintenance gap."
            state
            |> addSupplies 3
            |> addProgress 1
        else
            printfn "Failure. You are spotted while crawling out."
            state
            |> addHP -(forcedDamage / 2)
            |> addNoise 2

    | "3" ->
        printfn ""
        printfn "You mark the location and leave before the checkpoint wakes up."
        state |> addNoise -1

    | _ -> state

let researchConvoy state =
    let difficulty = dayDifficulty state + 20
    let decodeChance = lateSuccessChanceWithDifficulty state.Stats.Int difficulty
    let bluffChance = lateSuccessChanceWithDifficulty state.Stats.Luk difficulty
    let ambushDamage = 24 + state.Day * 3 + state.Noise * 4 |> capDamage 80

    printfn "Event: Research Convoy"
    printfn "An abandoned research convoy may contain the final vaccine formula."
    printfn "The data is valuable, but every minute here attracts more infected."
    printfn "1. Decode files  - %d%% success, int-based, valuable vaccine progress" decodeChance
    printfn "2. Risky bluff   - %d%% success, luk-based, finish vaccine only at 10 Progress" bluffChance
    printfn "3. Salvage fast  - 100%% success, +1 Progress, take minor damage"

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""

        if rollSuccess decodeChance then
            printfn "Success. Your int pulls a clean formula from corrupted files."
            state
            |> addProgress 2
            |> updateStats { state.Stats with Int = state.Stats.Int + 1 }
            |> checkVaccineProgress
        else
            printfn "Failure. You salvage fragments, but the convoy turns into a trap."
            state
            |> addProgress 1
            |> addHP -ambushDamage
            |> addNoise 2

    | "2" ->
        printfn ""
        let success = rollSuccess bluffChance

        if success && state.VaccineProgress >= 10 then
            printfn "Success. Against the odds, the sample case is intact."
            { state with HasVaccine = true }
        elif success then
            printfn "Success, but the sample is incomplete. You recover useful vaccine data."
            state |> addProgress 2 |> addNoise 1
        else
            printfn "Failure. The case is a decoy, and the delay hurts."
            state
            |> addHP -ambushDamage
            |> addNoise 3

    | "3" ->
        printfn ""
        printfn "You grab what is clearly useful and leave before the whole area collapses."
        state
        |> addProgress 1
        |> addHP -8
        |> addNoise 1

    | _ -> state

let finalBreakthrough state =
    let escapeChance = finalChoiceChance state.Stats.Agi state
    let forceChance = finalChoiceChance state.Stats.Str state
    let gambleChance = finalChoiceChance state.Stats.Luk state
    let finalDamage = 38 + state.Noise * 5 |> capDamage 85

    printfn "Event: Final Breakthrough"
    printfn "This is the last day. The vaccine signal is close, but the city is collapsing."
    printfn "Every option is dangerous. Success can end the game immediately."
    printfn "1. Evac route       - %d%% success, agi-based, +3 Progress" escapeChance
    printfn "2. Break quarantine - %d%% success, str-based, +3 Progress" forceChance
    printfn "3. Last gamble      - %d%% success, luk-based, +4 Progress" gambleChance

    match askChoice ["1"; "2"; "3"] with
    | "1" ->
        printfn ""
        let success = rollSuccess escapeChance

        if success then
            printfn "Success. Your agi gets you through the evacuation route and into the final sample room."
            state |> addProgress 3 |> checkVaccineProgress
        else
            printfn "Failure. The route collapses and the lab exposure is brutal."
            state |> addHP -finalDamage |> addProgress 1 |> addNoise 2

    | "2" ->
        printfn ""
        let success = rollSuccess forceChance

        if success then
            printfn "Success. You force your way through quarantine and recover the sealed sample."
            state |> addProgress 3 |> checkVaccineProgress |> addNoise 2
        else
            printfn "Failure. The barricade collapses on you."
            state |> addHP -(finalDamage + 10) |> addNoise 3

    | "3" ->
        printfn ""
        let success = rollSuccess gambleChance

        if success then
            printfn "Success. The final case is real enough to complete the vaccine data."
            state |> addProgress 4 |> checkVaccineProgress |> addNoise 2
        else
            printfn "Failure. The gamble burns your last safe route."
            state |> addHP -(finalDamage + 20) |> addNoise 4

    | _ -> state

let resolveEvent event state =
    match event with
    | ZombieEncounter -> zombieEncounter state
    | AbandonedStore -> abandonedStore state
    | InjuredSurvivor -> injuredSurvivor state
    | RuinedLaboratory -> ruinedLaboratory state
    | QuietStreet -> quietStreet state
    | MilitaryCache -> militaryCache state
    | ResearchConvoy -> researchConvoy state
    | FinalBreakthrough -> finalBreakthrough state

let printEnding state =
    printfn ""
    printfn "=============================="
    printfn "Game Over"
    printfn "=============================="

    match state.EndingType with
    | Some ending -> printfn "%s" ending
    | None -> printfn "Unknown ending."

    printfn ""
    printfn "Final Stats:"
    printStats state

let useSupplies state =
    if state.Supplies <= 0 then
        printfn "No supplies left."
        state
    else
        printfn "How many supplies do you want to use? You have %d." state.Supplies
        printf "> "

        match Int32.TryParse(readInput()) with
        | true, amount when amount > 0 ->
            let used = min amount state.Supplies
            printfn "You use %d supplies and recover %d HP." used (used * 15)

            state
            |> addSupplies (-used)
            |> addHP (used * 15)
        | _ ->
            printfn "Invalid amount. No supplies used."
            state

let rec gameLoop state =
    let checkedState = checkGameOver state

    if checkedState.IsGameOver then
        printEnding checkedState
    else
        let dayReadyState = giveDailyStatBonus checkedState

        if dayReadyState.IsGameOver then
            gameLoop dayReadyState
        else
            printDayStart dayReadyState

            printfn "Type 'status', 'use' to spend supplies and heal 15 HP each, 'quit', or press Enter to continue."
            printf "> "
            let command = readInput().ToLower()

            let stateAfterCommand =
                match command with
                | "status" ->
                    printfn ""
                    printStats dayReadyState
                    dayReadyState
                | "use" ->
                    useSupplies dayReadyState
                | "quit" ->
                    { dayReadyState with
                        IsGameOver = true
                        EndingType = Some "Bad Ending: You gave up." }
                | _ ->
                    dayReadyState

            if stateAfterCommand.IsGameOver then
                gameLoop stateAfterCommand
            else
                let event = randomEvent stateAfterCommand
                let afterEvent = resolveEvent event stateAfterCommand
                let afterFinish = finishEvent afterEvent

                gameLoop afterFinish

[<EntryPoint>]
let main argv =
    let state = initialState
    printStartScreen state
    gameLoop state
    0
