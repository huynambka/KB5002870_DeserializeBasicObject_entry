using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Query.Validators;

public class SkipQueryValidator
{
	public virtual void Validate(SkipQueryOption skipQueryOption, ODataValidationSettings validationSettings)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (skipQueryOption == null)
		{
			throw Error.ArgumentNull("skipQueryOption");
		}
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		if (skipQueryOption.Value > validationSettings.MaxSkip)
		{
			throw new ODataException(Error.Format(SRResources.SkipTopLimitExceeded, validationSettings.MaxSkip, AllowedQueryOptions.Skip, skipQueryOption.Value));
		}
	}

	internal static SkipQueryValidator GetSkipQueryValidator(ODataQueryContext context)
	{
		if (context == null || context.RequestContainer == null)
		{
			return new SkipQueryValidator();
		}
		return ServiceProviderServiceExtensions.GetRequiredService<SkipQueryValidator>(context.RequestContainer);
	}
}
