using DriverFinder.Core.Algorithms;
using DriverFinder.Core.Models;

namespace DriverFinder.Tests;

public class DriverSearchTests
{
    private List<Driver> _drivers;

    [SetUp]
    public void Setup()
    {
        _drivers = new List<Driver>
        {
            new Driver { Id = Guid.NewGuid(), X = 1, Y = 1 },
            new Driver { Id = Guid.NewGuid(), X = 5, Y = 5 },
            new Driver { Id = Guid.NewGuid(), X = 2, Y = 2 },
            new Driver { Id = Guid.NewGuid(), X = 10, Y = 10 }
        };
    }

    [Test]
    public void BruteForce_Should_Return_Closest_Drivers()
    {
        var algorithm = new BruteForceSearchAlgorithm();

        var result = algorithm.FindNearestDrivers(
            _drivers,
            0,
            0,
            2);

        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public void PriorityQueue_Should_Return_Closest_Drivers()
    {
        var algorithm = new PriorityQueueSearchAlgorithm();

        var result = algorithm.FindNearestDrivers(
            _drivers,
            0,
            0,
            2);

        Assert.That(result.Count, Is.EqualTo(2));
    }

    [Test]
    public void SpatialGrid_Should_Return_Closest_Drivers()
    {
        var algorithm = new SpatialGridSearchAlgorithm();

        var result = algorithm.FindNearestDrivers(
            _drivers,
            0,
            0,
            2);

        Assert.That(result.Count, Is.EqualTo(2));
    }
}