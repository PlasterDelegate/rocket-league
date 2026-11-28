using System.Diagnostics;

namespace RocketLeagueTrainer.Trainer;

internal static class Memory
{
    internal static bool Find() => Process.GetProcessesByName("rocket").Length > 0;
}
