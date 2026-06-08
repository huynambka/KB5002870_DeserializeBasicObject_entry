using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;

namespace System.Web.OData.Query.Validators;

public class CountQueryValidator
{
	private readonly DefaultQuerySettings _defaultQuerySettings;

	public CountQueryValidator(DefaultQuerySettings defaultQuerySettings)
	{
		_defaultQuerySettings = defaultQuerySettings;
	}

	public virtual void Validate(CountQueryOption countQueryOption, ODataValidationSettings validationSettings)
	{
		if (countQueryOption == null)
		{
			throw Error.ArgumentNull("countQueryOption");
		}
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		ODataPath path = countQueryOption.Context.Path;
		if (path == null || path.Segments.Count <= 0)
		{
			return;
		}
		IEdmProperty targetProperty = countQueryOption.Context.TargetProperty;
		IEdmStructuredType targetStructuredType = countQueryOption.Context.TargetStructuredType;
		string targetName = countQueryOption.Context.TargetName;
		if (EdmLibHelpers.IsNotCountable(targetProperty, targetStructuredType, countQueryOption.Context.Model, _defaultQuerySettings.EnableCount))
		{
			if (targetProperty == null)
			{
				throw new InvalidOperationException(Error.Format(SRResources.NotCountableEntitySetUsedForCount, targetName));
			}
			throw new InvalidOperationException(Error.Format(SRResources.NotCountablePropertyUsedForCount, targetName));
		}
	}

	internal static CountQueryValidator GetCountQueryValidator(ODataQueryContext context)
	{
		if (context == null)
		{
			return new CountQueryValidator(new DefaultQuerySettings());
		}
		if (context.RequestContainer != null)
		{
			return ServiceProviderServiceExtensions.GetRequiredService<CountQueryValidator>(context.RequestContainer);
		}
		return new CountQueryValidator(context.DefaultQuerySettings);
	}
}
