using DriverFinder.Core.Interfaces;
using DriverFinder.Core.Models;

namespace DriverFinder.Core.Algorithms;

public class BruteForceSearchAlgorithm : IDriverSearchAlgorithm
{
    public List<Driver> FindNearestDrivers(
        List<Driver> drivers,
        int orderX,
        int orderY,
        int count)
    {
        return drivers
            .OrderBy(driver => GetDistance(
                driver.X,
                driver.Y,
                orderX,
                orderY))
            .Take(count)
            .ToList();
    }

    private static int GetDistance(
        int x1,
        int y1,
        int x2,
        int y2)
    {
        int dx = x2 - x1;
        int dy = y2 - y1;

        return dx * dx + dy * dy;
    }
}