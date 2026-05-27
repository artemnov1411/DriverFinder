using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using DriverFinder.Core.Algorithms;
using DriverFinder.Core.Models;

BenchmarkRunner.Run<SearchBenchmark>();

public class SearchBenchmark
{
    private readonly List<Driver> _drivers;

    private readonly BruteForceSearchAlgorithm _bruteForce =
        new();

    private readonly PriorityQueueSearchAlgorithm _priorityQueue =
        new();

    private readonly SpatialGridSearchAlgorithm _spatial =
        new();

    public SearchBenchmark()
    {
        var random = new Random();

        _drivers = Enumerable.Range(0, 100000)
            .Select(_ => new Driver
            {
                Id = Guid.NewGuid(),
                X = random.Next(0, 1000),
                Y = random.Next(0, 1000)
            })
            .ToList();
    }

    [Benchmark]
    public void BruteForce()
    {
        _bruteForce.FindNearestDrivers(
            _drivers,
            500,
            500,
            5);
    }

    [Benchmark]
    public void PriorityQueue()
    {
        _priorityQueue.FindNearestDrivers(
            _drivers,
            500,
            500,
            5);
    }

    [Benchmark]
    public void Spatial()
    {
        _spatial.FindNearestDrivers(
            _drivers,
            500,
            500,
            5);
    }
}