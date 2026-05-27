using DriverFinder.Core.Interfaces;
using DriverFinder.Core.Models;

namespace DriverFinder.Core.Algorithms;

public class PriorityQueueSearchAlgorithm : IDriverSearchAlgorithm
{
    public List<Driver> FindNearestDrivers(
        List<Driver> drivers,
        int orderX,
        int orderY,
        int count)
    {
        var queue = new PriorityQueue<Driver, int>();

        foreach (var driver in drivers)
        {
            int distance = GetDistance(
                driver.X,
                driver.Y,
                orderX,
                orderY);

            queue.Enqueue(driver, distance);
        }

        var result = new List<Driver>();

        for (int i = 0; i < count && queue.Count > 0; i++)
        {
            result.Add(queue.Dequeue());
        }

        return result;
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