// Checagem de logica pura, sem UnityEngine. Compile com mcs/dotnet e rode.
// Replica as contas do GDD §3: TTK do slime e curva de essencia.
using System;
public static class LogicCheck
{
    public static int EssenceForLevel(int level) => (int)Math.Round(20 * Math.Pow(1.35, level - 1));
    public static int HitsToKill(int hp, float damage) => (int)Math.Ceiling(hp / damage);
    public static int WaveHp(int baseHp, int wave) => (int)Math.Round(baseHp * (1 + 0.12 * (wave - 1)));
    public static int Main()
    {
        bool ok = true;
        void Check(string name, int got, int expected) { Console.WriteLine($"{name}: {got} (esperado {expected}) {(got == expected ? "PASS" : "FAIL")}"); if (got != expected) ok = false; }
        Check("Slime 2 golpes (HP 10 / dano 6)", HitsToKill(10, 6f), 2);
        Check("Essencia nivel 1", EssenceForLevel(1), 20);
        Check("Essencia nivel 2", EssenceForLevel(2), 27);
        Check("Essencia nivel 3", EssenceForLevel(3), 36);
        Check("HP slime onda 5", WaveHp(10, 5), 15);
        Console.WriteLine(ok ? "TODOS PASS" : "FALHA - revisar numeros");
        return ok ? 0 : 1;
    }
}
