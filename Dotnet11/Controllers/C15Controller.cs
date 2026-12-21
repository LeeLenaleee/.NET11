using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Dotnet11.Controllers;

[ApiController]
[Route("c15")]
public class C15Controller
{
    #region Collection expression arguments
    [HttpPost("collection-expression-arguments")]
    public void CollectionExpressionArguments()
    {
        HashSet<string> stringHashset = new(50, StringComparer.CurrentCulture);

        for (int i = 0; i < 48; i++)
            stringHashset.Add(i.ToString());
    }
    #endregion

    #region Union types
    public record ApiKeyAuth(string Key);
    public record ClientAuth(string ClientId, string ClientSecret);

    [JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]
    public readonly union AuthMethod(ApiKeyAuth, ClientAuth);

    [HttpPost("json-unions")]
    public string Unions([FromBody] AuthMethod authMethod)
    {
        return authMethod switch
        {
            ApiKeyAuth apiKeyAuth => $"ApiKeyAuth: {apiKeyAuth.Key}",
            ClientAuth clientAuth => $"ClientAuth: {clientAuth.ClientId}, {clientAuth.ClientSecret}",
        };
    }
    #endregion

    #region Closed hierachies
    public closed record class GateState(int GateId);
    public record class Closed(int GateId) : GateState(GateId);
    public record class Open(double Percent, int GateId) : GateState(GateId);

    [HttpGet("closed-hierarchies")]
    public string ClosedHierarchies()
    {
        GateState gateState = Random.Shared.Next(10) > 5 ? new Closed(4) : new Open(Random.Shared.NextDouble() * 100, 4);
        return gateState switch
        {
            Closed => "closed",
            Open(double Percent, int _) => $"{Percent}% open",
        };
    }
    #endregion

    #region Labeled break
    [HttpGet("labeled-break")]
    public bool GridContainsValue(int value)
    {
        int[][] grid = [[2,3,4], [4,5,6], [88,6,5]];

        bool found = false;
        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col] == value)
                {
                    found = true;
                    break;
                }
            }

            if (found)
                break;
        }

        return found;
    }
    #endregion
}
