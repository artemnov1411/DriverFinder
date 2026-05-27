using DriverFinder.Core.Models;

namespace DriverFinder.Core.Interfaces;

public interface IDriverSearchAlgorithm
{
    List<Driver> FindNearestDrivers(
        List<Driver> drivers,
        int orderX,
        int orderY,
        int count);
}