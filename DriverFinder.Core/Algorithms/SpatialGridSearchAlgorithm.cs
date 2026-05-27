using DriverFinder.Core.Interfaces;
using DriverFinder.Core.Models;

namespace DriverFinder.Core.Algorithms;

public class SpatialGridSearchAlgorithm : IDriverSearchAlgorithm
{
    public List<Driver> FindNearestDrivers(
        List<Driver> drivers,
        int orderX,
        int orderY,
        int count)
    {
        int radius = 5;

        var nearbyDrivers = drivers
            .Where(driver =>
                Math.Abs(driver.X - orderX) <= radius &&
                Math.Abs(driver.Y - orderY) <= radius)
            .OrderBy(driver => GetDistance(
                driver.X,
                driver.Y,
                orderX,
                orderY))
            .Take(count)
            .ToList();

        return nearbyDrivers;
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