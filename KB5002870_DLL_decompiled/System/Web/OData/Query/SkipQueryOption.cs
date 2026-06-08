using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Query.Validators;
using Microsoft.OData;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class SkipQueryOption
{
	private int? _value;

	private ODataQueryOptionParser _queryOptionParser;

	public ODataQueryContext Context { get; private set; }

	public string RawValue { get; private set; }

	public int Value
	{
		get
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			if (!_value.HasValue)
			{
				long? num = _queryOptionParser.ParseSkip();
				if (num.HasValue && num > int.MaxValue)
				{
					throw new ODataException(Error.Format(SRResources.SkipTopLimitExceeded, int.MaxValue, AllowedQueryOptions.Skip, RawValue));
				}
				_value = (int?)num;
			}
			return _value.Value;
		}
	}

	public SkipQueryValidator Validator { get; set; }

	public SkipQueryOption(string rawValue, ODataQueryContext context, ODataQueryOptionParser queryOptionParser)
	{
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		if (string.IsNullOrEmpty(rawValue))
		{
			throw Error.ArgumentNullOrEmpty("rawValue");
		}
		if (queryOptionParser == null)
		{
			throw Error.ArgumentNull("queryOptionParser");
		}
		Context = context;
		RawValue = rawValue;
		Validator = SkipQueryValidator.GetSkipQueryValidator(context);
		_queryOptionParser = queryOptionParser;
	}

	internal SkipQueryOption(string rawValue, ODataQueryContext context)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		if (string.IsNullOrEmpty(rawValue))
		{
			throw Error.ArgumentNullOrEmpty("rawValue");
		}
		Context = context;
		RawValue = rawValue;
		Validator = SkipQueryValidator.GetSkipQueryValidator(context);
		_queryOptionParser = new ODataQueryOptionParser(context.Model, context.ElementType, context.NavigationSource, (IDictionary<string, string>)new Dictionary<string, string> { { "$skip", rawValue } });
	}

	public IQueryable<T> ApplyTo<T>(IQueryable<T> query, ODataQuerySettings querySettings)
	{
		return ApplyToCore(query, querySettings) as IOrderedQueryable<T>;
	}

	public IQueryable ApplyTo(IQueryable query, ODataQuerySettings querySettings)
	{
		return ApplyToCore(query, querySettings);
	}

	public void Validate(ODataValidationSettings validationSettings)
	{
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		if (Validator != null)
		{
			Validator.Validate(this, validationSettings);
		}
	}

	private IQueryable ApplyToCore(IQueryable query, ODataQuerySettings querySettings)
	{
		if (Context.ElementClrType == null)
		{
			throw Error.NotSupported(SRResources.ApplyToOnUntypedQueryOption, "ApplyTo");
		}
		return ExpressionHelpers.Skip(query, Value, Context.ElementClrType, querySettings.EnableConstantParameterization);
	}
}
