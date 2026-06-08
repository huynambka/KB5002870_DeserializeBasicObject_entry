using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

public class DirectRouteFactoryContext
{
	private readonly string _actionName;

	private readonly string _prefix;

	private readonly IReadOnlyCollection<HttpActionDescriptor> _actions;

	private readonly IInlineConstraintResolver _inlineConstraintResolver;

	private readonly bool _targetIsAction;

	public string Prefix => _prefix;

	public IReadOnlyCollection<HttpActionDescriptor> Actions => _actions;

	public IInlineConstraintResolver InlineConstraintResolver => _inlineConstraintResolver;

	public bool TargetIsAction => _targetIsAction;

	public DirectRouteFactoryContext(string prefix, IReadOnlyCollection<HttpActionDescriptor> actions, IInlineConstraintResolver inlineConstraintResolver, bool targetIsAction)
	{
		if (actions == null)
		{
			throw new ArgumentNullException("actions");
		}
		if (inlineConstraintResolver == null)
		{
			throw new ArgumentNullException("inlineConstraintResolver");
		}
		_prefix = prefix;
		_actions = actions;
		_inlineConstraintResolver = inlineConstraintResolver;
		HttpActionDescriptor httpActionDescriptor = actions.FirstOrDefault();
		if (httpActionDescriptor != null)
		{
			_actionName = httpActionDescriptor.ActionName;
		}
		_targetIsAction = targetIsAction;
	}

	public IDirectRouteBuilder CreateBuilder(string template)
	{
		return CreateBuilderInternal(template);
	}

	internal virtual IDirectRouteBuilder CreateBuilderInternal(string template)
	{
		return CreateBuilder(template, _inlineConstraintResolver);
	}

	public IDirectRouteBuilder CreateBuilder(string template, IInlineConstraintResolver constraintResolver)
	{
		DirectRouteBuilder directRouteBuilder = new DirectRouteBuilder(_actions, _targetIsAction);
		string text = BuildRouteTemplate(_prefix, template);
		ValidateTemplate(text);
		if (constraintResolver != null)
		{
			HttpRouteValueDictionary defaults = new HttpRouteValueDictionary();
			HttpRouteValueDictionary constraints = new HttpRouteValueDictionary();
			string text2 = InlineRouteTemplateParser.ParseRouteTemplate(text, defaults, constraints, constraintResolver);
			HttpParsedRoute parsedRoute = RouteParser.Parse(text2);
			decimal precedence = RoutePrecedence.Compute(parsedRoute, constraints);
			directRouteBuilder.Defaults = defaults;
			directRouteBuilder.Constraints = constraints;
			directRouteBuilder.Template = text2;
			directRouteBuilder.Precedence = precedence;
			directRouteBuilder.ParsedRoute = parsedRoute;
		}
		else
		{
			directRouteBuilder.Template = text;
		}
		return directRouteBuilder;
	}

	private static string BuildRouteTemplate(string routePrefix, string routeTemplate)
	{
		if (string.IsNullOrEmpty(routeTemplate))
		{
			return routePrefix ?? string.Empty;
		}
		if (routeTemplate.StartsWith("~/", StringComparison.Ordinal))
		{
			return routeTemplate.Substring(2);
		}
		if (string.IsNullOrEmpty(routePrefix))
		{
			return routeTemplate;
		}
		return routePrefix + '/' + routeTemplate;
	}

	private void ValidateTemplate(string template)
	{
		if (template != null && template.StartsWith("/", StringComparison.Ordinal))
		{
			string message = Error.Format(SRResources.AttributeRoutes_InvalidTemplate, template, _actionName);
			throw new InvalidOperationException(message);
		}
	}
}
