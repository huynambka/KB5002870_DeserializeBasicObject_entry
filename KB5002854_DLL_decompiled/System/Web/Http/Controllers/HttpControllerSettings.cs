using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Controllers;

public sealed class HttpControllerSettings
{
	private MediaTypeFormatterCollection _formatters;

	private ParameterBindingRulesCollection _parameterBindingRules;

	private ServicesContainer _services;

	private HttpConfiguration _configuration;

	public MediaTypeFormatterCollection Formatters
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected O, but got Unknown
			if (_formatters == null)
			{
				_formatters = new MediaTypeFormatterCollection((IEnumerable<MediaTypeFormatter>)_configuration.Formatters);
			}
			return _formatters;
		}
	}

	public ParameterBindingRulesCollection ParameterBindingRules
	{
		get
		{
			if (_parameterBindingRules == null)
			{
				_parameterBindingRules = new ParameterBindingRulesCollection();
				foreach (Func<HttpParameterDescriptor, HttpParameterBinding> parameterBindingRule in _configuration.ParameterBindingRules)
				{
					_parameterBindingRules.Add(parameterBindingRule);
				}
			}
			return _parameterBindingRules;
		}
	}

	public ServicesContainer Services
	{
		get
		{
			if (_services == null)
			{
				_services = new ControllerServices(_configuration.Services);
			}
			return _services;
		}
	}

	internal bool IsFormatterCollectionInitialized => _formatters != null;

	internal bool IsParameterBindingRuleCollectionInitialized => _parameterBindingRules != null;

	internal bool IsServiceCollectionInitialized => _services != null;

	public HttpControllerSettings(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		_configuration = configuration;
	}
}
