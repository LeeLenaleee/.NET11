using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Dotnet11.Controllers;

[ApiController]
[Route("runtime")]
public class RuntimeController : ControllerBase
{
    [HttpPost("random-number")]
    public async Task<int> GetRandomNumber(CancellationToken cancellationToken)
    {
        return await GetRandomIntAsync(cancellationToken);
    }

    [HttpGet("statemachines")]
    public List<string> StateMachines()
    {
        return typeof(RuntimeController)
            .GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Public)
            .Where(t => typeof(IAsyncStateMachine).IsAssignableFrom(t))
            .Select(t => t.Name)
            .ToList();
    }

    private static async Task<int> GetRandomIntAsync(CancellationToken cancellationToken)
    {
        return await GetRandomIntExternallyAsync(cancellationToken);
    }

    private static async Task<int> GetRandomIntExternallyAsync(CancellationToken cancellationToken)
    {
        if (Random.Shared.Next(10) > 5)
            return 10;

        await Task.Delay(1, cancellationToken);

        return 4; // chosen by fair dice roll.
                  // guaranteed to be random.
    }
}