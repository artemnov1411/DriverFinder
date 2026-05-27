using DriverFinder.Api.Requests;
using DriverFinder.Core.Algorithms;
using DriverFinder.Core.Models;
using DriverFinder.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace DriverFinder.Api.Controllers;

[ApiController]
[Route("drivers")]
public class DriversController : ControllerBase
{
    private static readonly List<Driver> Drivers = new()
    {
        new Driver { Id = Guid.NewGuid(), X = 1, Y = 1 },
        new Driver { Id = Guid.NewGuid(), X = 5, Y = 5 },
        new Driver { Id = Guid.NewGuid(), X = 10, Y = 10 },
        new Driver { Id = Guid.NewGuid(), X = 2, Y = 3 },
        new Driver { Id = Guid.NewGuid(), X = 8, Y = 1 },
        new Driver { Id = Guid.NewGuid(), X = 7, Y = 7 },
        new Driver { Id = Guid.NewGuid(), X = 15, Y = 15 }
    };

    [HttpPost("nearest/bruteforce")]
    public IActionResult FindBruteForce(
        [FromBody] FindDriversRequest request)
    {
        var service = new DriverSearchService(
            new BruteForceSearchAlgorithm());

        var result = service.FindNearestDrivers(
            Drivers,
            request.OrderX,
            request.OrderY,
            5);

        return Ok(result);
    }

    [HttpPost("nearest/priorityqueue")]
    public IActionResult FindPriorityQueue(
        [FromBody] FindDriversRequest request)
    {
        var service = new DriverSearchService(
            new PriorityQueueSearchAlgorithm());

        var result = service.FindNearestDrivers(
            Drivers,
            request.OrderX,
            request.OrderY,
            5);

        return Ok(result);
    }

    [HttpPost("nearest/spatial")]
    public IActionResult FindSpatial(
        [FromBody] FindDriversRequest request)
    {
        var service = new DriverSearchService(
            new SpatialGridSearchAlgorithm());

        var result = service.FindNearestDrivers(
            Drivers,
            request.OrderX,
            request.OrderY,
            5);

        return Ok(result);
    }
}