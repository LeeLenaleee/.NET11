using Dotnet11.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Dotnet11.Controllers;

[ApiController]
[Route("ef11")]
public class EF11Controller
{
    #region CTOR
    private readonly DemoDbContext _dbContext;

    public EF11Controller(DemoDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    #endregion

    #region Full Join
    [HttpGet("full-join")]
    public string FullJoin()
    {
        return _dbContext.Users
            .FullJoin(_dbContext.Orders, u => u.Id, o => o.UserId, (u, o) => new { u, o })
            .ToQueryString();
    }
    #endregion

    #region MaxBy and MinBy
    [HttpGet("max-by")]
    public async Task<Car>? MaxBy()
    {
        return await _dbContext.Cars.MaxByAsync(c => c.Price);
    }

    [HttpGet("min-by")]
    public async Task<Car>? MinBy()
    {
        return await _dbContext.Cars.MinByAsync(c => c.Price);
    }
    #endregion
}
