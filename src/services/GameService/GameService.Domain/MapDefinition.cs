namespace GameService.Domain;

public static class MapDefinition
{
    public static IReadOnlyCollection<Territory> CreateDefaultTerritories()
    {
        var templates = new[]
        {
            new TerritoryTemplate(1, "North Gate", [2, 4, 5]),
            new TerritoryTemplate(2, "Iron Hills", [1, 3, 6]),
            new TerritoryTemplate(3, "East Watch", [2, 4, 7]),
            new TerritoryTemplate(4, "Stone Plains", [1, 3, 8]),
            new TerritoryTemplate(5, "Red Valley", [1, 6, 8, 9]),
            new TerritoryTemplate(6, "Blue Marsh", [2, 5, 7, 10]),
            new TerritoryTemplate(7, "Golden Ridge", [3, 6, 8, 11]),
            new TerritoryTemplate(8, "White Woods", [4, 5, 7, 12]),
            new TerritoryTemplate(9, "South Port", [5, 10, 12]),
            new TerritoryTemplate(10, "Dune Crossing", [6, 9, 11]),
            new TerritoryTemplate(11, "Black Keep", [7, 10, 12]),
            new TerritoryTemplate(12, "Frost Bay", [8, 9, 11])
        };

        return templates
            .Select(template => new Territory(template.Id, template.Name, template.NeighborIds))
            .ToArray();
    }

    private sealed record TerritoryTemplate(int Id, string Name, IReadOnlyCollection<int> NeighborIds);
}
