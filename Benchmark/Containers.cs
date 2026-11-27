using System;
using System.Collections.Generic;
using System.Linq;

namespace Cistern.Benchmarks;

// those listed in CISTERN_CONTAINERS (comma-separated names) when it is set, so a run can measure one case per process
public static class Containers
{
    public static IEnumerable<ContainerTypes> Values =>
        Environment.GetEnvironmentVariable("CISTERN_CONTAINERS") is { Length: > 0 } containers
            ? containers.Split(',').Select(Enum.Parse<ContainerTypes>)
            : Enum.GetValues<ContainerTypes>();
}
