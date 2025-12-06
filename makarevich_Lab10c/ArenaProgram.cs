using System;

class ArenaProgram
{
    public static void Run()
    {
        Arena arena = new Arena();
        arena.AddUnit(new Warrior("Боромир"));
        arena.AddUnit(new Mage("Гендальф"));
        arena.AddUnit(new Archer("Леголас"));
        arena.StartBattle();
    }
}
