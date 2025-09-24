using System;
using BenchmarkDotNet.Attributes;
using Gen_1PokemonCaptureSimulation;
using System.IO;

namespace Gen_1PokemonCaptureSimulation.Benchmarks
{
    [MemoryDiagnoser]
    [Microsoft.VSDiagnostics.PerformanceProvider.PerformanceDiagnoser]
    public class GameLogicBenchmarks
    {
        private GameLogic logic;
        private string tempPath;

        [GlobalSetup]
        public void Setup()
        {
            logic = new GameLogic(10, 5, 3, 3, 1, 0, 500);
            tempPath = Path.GetTempPath();
        }

        [Benchmark]
        public void TryCatchSimulation()
        {
            logic.TryCatch(100, 50, 190, 12, "PokeBall", out bool caught, out int reward);
        }

        [Benchmark]
        public void SaveGame()
        {
            logic.SaveGame(tempPath);
        }

        [Benchmark]
        public void LoadGame()
        {
            logic.LoadGame(tempPath);
        }

        [Benchmark]
        public void PurchaseItem()
        {
            logic.PurchaseItem(200, () => logic.PB++);
        }
    }
}
