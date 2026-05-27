using DriverFinder.Core.Interfaces;
using DriverFinder.Core.Models;

namespace DriverFinder.Core.Services;

public class DriverSearchService
{
    private readonly IDriverSearchAlgorithm _algorithm;

    public DriverSearchService(IDriverSearchAlgorithm algorithm)
    {
        _algorithm = algorithm;
    }

    public List<Driver> FindNearestDrivers(
        List<Driver> drivers,
        int orderX,
        int orderY,
        int count)
    {
        return _algorithm.FindNearestDrivers(
            drivers,
            orderX,
            orderY,
            count);
    }
}