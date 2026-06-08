using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

internal class SubRouteCollection : IReadOnlyCollection<IHttpRoute>, IEnumerable<IHttpRoute>, IEnumerable
{
	private readonly List<IHttpRoute> _routes = new List<IHttpRoute>();

	private readonly List<RouteEntry> _entries = new List<RouteEntry>();

	public int Count => _entries.Count;

	public IReadOnlyCollection<RouteEntry> Entries => _entries;

	public void Add(RouteEntry entry)
	{
		IHttpRoute route = entry.Route;
		string name = entry.Name;
		if (name != null)
		{
			RouteEntry routeEntry = _entries.SingleOrDefault((RouteEntry e) => e.Name == name);
			if (routeEntry != null)
			{
				ThrowExceptionForDuplicateRouteNames(name, route, routeEntry.Route);
			}
		}
		_routes.Add(route);
		_entries.Add(entry);
	}

	public void AddRange(IEnumerable<RouteEntry> entries)
	{
		foreach (RouteEntry entry in entries)
		{
			Add(entry);
		}
	}

	public IEnumerator<IHttpRoute> GetEnumerator()
	{
		return _routes.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)_routes).GetEnumerator();
	}

	private static void ThrowExceptionForDuplicateRouteNames(string name, IHttpRoute route1, IHttpRoute route2)
	{
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SRResources.SubRouteCollection_DuplicateRouteName, new object[3] { name, route1.RouteTemplate, route2.RouteTemplate }));
	}
}
