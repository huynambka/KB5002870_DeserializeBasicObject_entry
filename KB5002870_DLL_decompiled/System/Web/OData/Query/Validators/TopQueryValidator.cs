using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Query.Validators;

public class TopQueryValidator
{
	public virtual void Validate(TopQueryOption topQueryOption, ODataValidationSettings validationSettings)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (topQueryOption == null)
		{
			throw Error.ArgumentNull("topQueryOption");
		}
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		if (topQueryOption.Value > validationSettings.MaxTop)
		{
			throw new ODataException(Error.Format(SRResources.SkipTopLimitExceeded, validationSettings.MaxTop, AllowedQueryOptions.Top, topQueryOption.Value));
		}
		IEdmProperty targetProperty = topQueryOption.Context.TargetProperty;
		IEdmStructuredType targetStructuredType = topQueryOption.Context.TargetStructuredType;
		if (EdmLibHelpers.IsTopLimitExceeded(targetProperty, targetStructuredType, topQueryOption.Context.Model, topQueryOption.Value, topQueryOption.Context.DefaultQuerySettings, out var maxTop))
		{
			throw new ODataException(Error.Format(SRResources.SkipTopLimitExceeded, maxTop, AllowedQueryOptions.Top, topQueryOption.Value));
		}
	}

	internal static TopQueryValidator GetTopQueryValidator(ODataQueryContext context)
	{
		if (context == null || context.RequestContainer == null)
		{
			return new TopQueryValidator();
		}
		return ServiceProviderServiceExtensions.GetRequiredService<TopQueryValidator>(context.RequestContainer);
	}
}
