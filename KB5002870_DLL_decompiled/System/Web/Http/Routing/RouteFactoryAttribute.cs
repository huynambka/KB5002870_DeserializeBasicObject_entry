using System.Collections.Generic;

namespace System.Web.Http.Routing;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false, AllowMultiple = true)]
public abstract class RouteFactoryAttribute : Attribute, IDirectRouteFactory
{
	private readonly string _template;

	public string Template => _template;

	public string Name { get; set; }

	public int Order { get; set; }

	public virtual IDictionary<string, object> Defaults => null;

	public virtual IDictionary<string, object> Constraints => null;

	public virtual IDictionary<string, object> DataTokens => null;

	protected RouteFactoryAttribute(string template)
	{
		_template = template;
	}

	public RouteEntry CreateRoute(DirectRouteFactoryContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		IDirectRouteBuilder directRouteBuilder = context.CreateBuilder(Template);
		directRouteBuilder.Name = Name;
		directRouteBuilder.Order = Order;
		IDictionary<string, object> defaults = directRouteBuilder.Defaults;
		if (defaults == null)
		{
			directRouteBuilder.Defaults = Defaults;
		}
		else
		{
			IDictionary<string, object> defaults2 = Defaults;
			if (defaults2 != null)
			{
				foreach (KeyValuePair<string, object> item in defaults2)
				{
					defaults[item.Key] = item.Value;
				}
			}
		}
		IDictionary<string, object> constraints = directRouteBuilder.Constraints;
		if (constraints == null)
		{
			directRouteBuilder.Constraints = Constraints;
		}
		else
		{
			IDictionary<string, object> constraints2 = Constraints;
			if (constraints2 != null)
			{
				foreach (KeyValuePair<string, object> item2 in constraints2)
				{
					constraints[item2.Key] = item2.Value;
				}
			}
		}
		IDictionary<string, object> dataTokens = directRouteBuilder.DataTokens;
		if (dataTokens == null)
		{
			directRouteBuilder.DataTokens = DataTokens;
		}
		else
		{
			IDictionary<string, object> dataTokens2 = DataTokens;
			if (dataTokens2 != null)
			{
				foreach (KeyValuePair<string, object> item3 in dataTokens2)
				{
					dataTokens[item3.Key] = item3.Value;
				}
			}
		}
		return directRouteBuilder.Build();
	}
}
