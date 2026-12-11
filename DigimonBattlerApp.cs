using DigimonBattler.Io;

// The game: choose an Attribute, a Digimon and an opponent, battle, and play again.
// It only uses Terminal, so the same code runs in the terminal and in the browser.
public static class DigimonBattlerApp
{
    public static async Task RunAsync(
        List<Digimon> digimonList,
        List<Move> moveList)
    {
        while (true)
        {
            // Let the player choose an Attribute first.
            string selectedAttribute = await BattleView.ChooseAttributeAsync(
                digimonList
            );

            // Let the player choose a Digimon with that Attribute.
            Digimon player = await BattleView.ChooseDigimonAsync(
                digimonList,
                selectedAttribute
            );

            Digimon opponent = await BattleView.ChooseOpponentAsync(
                digimonList,
                player
            );

            // Confirm the selected Digimon before starting the battle.
            if (!await BattleView.ConfirmBattleAsync(player, opponent))
            {
                continue;
            }

            // Get all inheritable offensive Moves available to the player's Digimon.
            List<Move> playerMoves = moveList
                .Where(move =>
                    move.Inheritable &&
                    move.Type != "Support" &&
                    (
                        move.Attribute == player.Attribute ||
                        move.Attribute == "Neutral"
                    ))
                .ToList();

            // Get all inheritable offensive Moves available to the opponent's Digimon.
            List<Move> opponentMoves = moveList
                .Where(move =>
                    move.Inheritable &&
                    move.Type != "Support" &&
                    (
                        move.Attribute == opponent.Attribute ||
                        move.Attribute == "Neutral"
                    ))
                .ToList();

            // Reset both Digimon for a new battle.
            player.CurrentHp = player.MaxHp;
            player.CurrentSp = player.MaxSp;

            opponent.CurrentHp = opponent.MaxHp;
            opponent.CurrentSp = opponent.MaxSp;


            // Create a new battle using the selected Digimon.
            Battle battle = new Battle(
                player,
                opponent
            );

            string battleLog = "";
            bool firstTurn = true;


            // Run the battle until one side wins, flees, or runs out of moves.
            while (!battle.IsFinished)
            {
                // Let the player choose a Move or battle action.
                var playerChoice = await BattleView.ChooseMoveAsync(
                    playerMoves,
                    player,
                    player,
                    opponent,
                    battle.Round,
                    !firstTurn
                );

                Move? playerMove = playerChoice.Move;


                // Fleeing gives the victory to the opponent.
                if (playerChoice.Fled)
                {
                    battle.IsFinished = true;
                    battle.Winner = opponent;
                    break;
                }


                // No Move means the player cannot continue.
                if (playerMove == null)
                {
                    battle.IsFinished = true;
                    battle.Winner = opponent;
                    break;
                }


                // The player always attacks first.
                int playerDamage = battle.Attack(
                    player,
                    opponent,
                    playerMove
                );

                await BattleView.ShowDamageAnimationAsync(
                    player,
                    opponent,
                    opponent,
                    battle.Round
                );

                battleLog =
                    $"{player.Name} used {playerMove.Name}! " +
                    $"{opponent.Name} took {playerDamage} damage!";

                await BattleView.ShowBattleResultAsync(
                    player,
                    opponent,
                    battle.Round,
                    battleLog
                );


                // The opponent cannot attack if they were defeated.
                if (battle.IsFinished)
                {
                    break;
                }


                // Let the opponent choose a random affordable Move.
                Move? opponentMove = ChooseOpponentMove(
                    opponentMoves,
                    opponent
                );

                if (opponentMove == null)
                {
                    battle.IsFinished = true;
                    battle.Winner = player;
                    break;
                }


                // The opponent attacks after the player continues.
                int opponentDamage = battle.Attack(
                    opponent,
                    player,
                    opponentMove
                );

                await BattleView.ShowDamageAnimationAsync(
                    player,
                    opponent,
                    player,
                    battle.Round
                );

                battleLog =
                    $"{opponent.Name} used {opponentMove.Name}! " +
                    $"{player.Name} took {opponentDamage} damage!";

                await BattleView.ShowBattleResultAsync(
                    player,
                    opponent,
                    battle.Round,
                    battleLog
                );


                // The battle ends immediately if the player was defeated.
                if (battle.IsFinished)
                {
                    break;
                }


                // Prepare for the next round.
                firstTurn = false;
                battle.Round++;
            }


            // Show the appropriate end screen.
            bool playAgain = battle.Winner == player
                ? await BattleView.ShowVictoryScreenAsync()
                : await BattleView.ShowDefeatScreenAsync();

            if (!playAgain)
            {
                Terminal.Clear();
                break;
            }
        }
    }


    // Chooses a random Move the opponent can currently afford.
    private static Move? ChooseOpponentMove(
        List<Move> moves,
        Digimon opponent)
    {
        List<Move> availableMoves = moves
            .Where(move => move.SpCost <= opponent.CurrentSp)
            .ToList();

        if (availableMoves.Count == 0)
        {
            return null;
        }

        return availableMoves[
            Random.Shared.Next(availableMoves.Count)
        ];
    }
}
