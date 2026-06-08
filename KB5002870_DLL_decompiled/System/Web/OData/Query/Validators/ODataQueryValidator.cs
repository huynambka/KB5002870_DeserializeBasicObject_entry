using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Query.Validators;

public class ODataQueryValidator
{
	public virtual void Validate(ODataQueryOptions options, ODataValidationSettings validationSettings)
	{
		if (options == null)
		{
			throw Error.ArgumentNull("options");
		}
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		if (options.Apply != null && options.Apply.ApplyClause != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Apply, validationSettings.AllowedQueryOptions);
		}
		if (options.Skip != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Skip, validationSettings.AllowedQueryOptions);
			options.Skip.Validate(validationSettings);
		}
		if (options.Top != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Top, validationSettings.AllowedQueryOptions);
			options.Top.Validate(validationSettings);
		}
		if (options.OrderBy != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.OrderBy, validationSettings.AllowedQueryOptions);
			options.OrderBy.Validate(validationSettings);
		}
		if (options.Filter != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Filter, validationSettings.AllowedQueryOptions);
			options.Filter.Validate(validationSettings);
		}
		if (options.Count != null || ODataCountMediaTypeMapping.IsCountRequest(options.Request))
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Count, validationSettings.AllowedQueryOptions);
			if (options.Count != null)
			{
				options.Count.Validate(validationSettings);
			}
		}
		if (options.RawValues.Expand != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Expand, validationSettings.AllowedQueryOptions);
		}
		if (options.RawValues.Select != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Select, validationSettings.AllowedQueryOptions);
		}
		if (options.SelectExpand != null)
		{
			options.SelectExpand.Validate(validationSettings);
		}
		if (options.RawValues.Format != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.Format, validationSettings.AllowedQueryOptions);
		}
		if (options.RawValues.SkipToken != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.SkipToken, validationSettings.AllowedQueryOptions);
		}
		if (options.RawValues.DeltaToken != null)
		{
			ValidateQueryOptionAllowed(AllowedQueryOptions.DeltaToken, validationSettings.AllowedQueryOptions);
		}
	}

	internal static ODataQueryValidator GetODataQueryValidator(ODataQueryContext context)
	{
		if (context == null || context.RequestContainer == null)
		{
			return new ODataQueryValidator();
		}
		return ServiceProviderServiceExtensions.GetRequiredService<ODataQueryValidator>(context.RequestContainer);
	}

	private static void ValidateQueryOptionAllowed(AllowedQueryOptions queryOption, AllowedQueryOptions allowed)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if ((queryOption & allowed) == 0)
		{
			throw new ODataException(Error.Format(SRResources.NotAllowedQueryOption, queryOption, "AllowedQueryOptions"));
		}
	}
}
