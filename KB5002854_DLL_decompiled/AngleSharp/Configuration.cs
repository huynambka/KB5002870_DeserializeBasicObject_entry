using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace AngleSharp;

[DebuggerStepThrough]
public class Configuration : IConfiguration
{
	private readonly IEnumerable<object> _services;

	private static readonly object[] standardServices = new object[15]
	{
		Factory.HtmlElements,
		Factory.MathElements,
		Factory.SvgElements,
		Factory.Events,
		Factory.AttributeSelector,
		Factory.InputTypes,
		Factory.LinkRelations,
		Factory.MediaFeatures,
		Factory.Properties,
		Factory.PseudoClassSelector,
		Factory.PseudoElementSelector,
		Factory.Document,
		Factory.BrowsingContext,
		Factory.Service,
		(Func<IBrowsingContext, IEventLoop>)((IBrowsingContext ctx) => new TaskEventLoop())
	};

	private static readonly Configuration defaultConfiguration = new Configuration();

	private static IConfiguration customConfiguration;

	public static IConfiguration Default => customConfiguration ?? defaultConfiguration;

	public IEnumerable<object> Services => _services;

	public Configuration(IEnumerable<object> services = null)
	{
		_services = services ?? standardServices;
	}

	public static void SetDefault(IConfiguration configuration)
	{
		customConfiguration = configuration;
	}
}
