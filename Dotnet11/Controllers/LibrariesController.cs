using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Dotnet11.Controllers;

[ApiController]
[Route("libraries")]
public partial class LibrariesController : ControllerBase
{
    #region Character equals string comparer
    public record CharacterEquals(bool Normal, bool CaseInsensitive);

    [HttpGet("char-equals")]
    public CharacterEquals CharEquals(char character)
    {
        char validChar = 'b';
        return new(validChar.Equals(character), validChar.Equals(character, StringComparison.OrdinalIgnoreCase));
    }
    #endregion

    #region System Text Json Union Serialization
    public readonly union Result(int, string);
    public record SerializationResult(Result Result, string Json);

    [HttpGet("system-text-json-unions")]
    public SerializationResult SystemTextJsonUionTypes(bool resultIsString)
    {
        var result = resultIsString ? new Result("Hello world") : new Result(55);

        string json = JsonSerializer.Serialize(result);
        var copy = JsonSerializer.Deserialize<Result>(json);

        return new(copy, json);
    }
    #endregion

    #region Regex
    [HttpGet("any-new-line")]
    public int RegexAnyNewLine()
    {
        const string text = "line1\r\nline2\u0085line3\u2028line4";

        var matches = AnyNewLineGeneratedRegex.Matches(text);
        return matches.Count;
    }

    [GeneratedRegex(@"^line\d$", RegexOptions.Multiline | RegexOptions.AnyNewLine)]
    private static partial Regex AnyNewLineGeneratedRegex { get; }
    #endregion

    #region Linq FullJoin
    public record JoinResult(string ProductName, string CategoryName);

    [HttpGet("linq-full-join")]
    public List<JoinResult> LinqFullJoin()
    {
        var products = new List<(int Id, string Name, string? Category)>
        {
            (1, "Laptop", "Electronics"),
            (2, "Mouse", "Electronics"),
            (3, "Orphan", null), // No matching category
        };
        var categories = new List<(string Name, string Description)>
        {
            ("Electronics", "Electronic devices"),
            ("Furniture", "Office furniture"), // No matching product
        };

        return products.FullJoin(categories, p => p.Category, c => c.Name, (product, category) => new JoinResult(product.Name, category.Name)).ToList();
    }
    #endregion

    #region Random Generic methods
    public record RandomNumericValues(int Int, long Long, byte Byte, float Float, double Double, Half Half);

    [HttpGet("random-generic-numbers-methods")]
    public RandomNumericValues GetRandomNumericNumbersUsingGenericMethods()
    {
        byte randomByte = Random.Shared.NextInteger<byte>(10);
        int randomInt = Random.Shared.NextInteger<int>();
        long randomLong = Random.Shared.NextInteger<long>(0, 100);

        Half randomHalf = Random.Shared.NextBinaryFloat<Half>();
        float randomFloat = Random.Shared.NextBinaryFloat<float>();
        double randomDouble = Random.Shared.NextBinaryFloat<double>();

        return new(randomInt, randomLong, randomByte, randomFloat, randomDouble, randomHalf);
    }
    #endregion
}
