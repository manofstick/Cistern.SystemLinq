namespace Cistern.SystemLinq.Aggregation;

using Cistern.SystemLinq.Chain;
using System.Collections.Generic;

internal ref struct ToList<T> : IPushEnumerator<T, List<T>>, IConstruct<ToList<T>>
{
    private List<T> _list;

    public static void Construct(ref ToList<T> target) => target._list = [];

    public bool ProcessNext(T input)
    {
        _list.Add(input);
        return true;
    }

    public List<T> GetResult() => _list;

    public void Dispose() { }
}
