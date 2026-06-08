using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Query.Validators;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class CountQueryOption
{
	private bool? _value;

	private ODataQueryOptionParser _queryOptionParser;

	public ODataQueryContext Context { get; private set; }

	public string RawValue { get; private set; }

	public bool Value
	{
		get
		{
			if (!_value.HasValue)
			{
				_value = _queryOptionParser.ParseCount();
			}
			return _value.Value;
		}
	}

	public CountQueryValidator Validator { get; set; }

	public CountQueryOption(string rawValue, ODataQueryContext context, ODataQueryOptionParser queryOptionParser)
	{
		if (string.IsNullOrEmpty(rawValue))
		{
			throw Error.ArgumentNullOrEmpty("rawValue");
		}
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		if (queryOptionParser == null)
		{
			throw Error.ArgumentNull("queryOptionParser");
		}
		Context = context;
		RawValue = rawValue;
		Validator = CountQueryValidator.GetCountQueryValidator(context);
		_queryOptionParser = queryOptionParser;
	}

	internal CountQueryOption(string rawValue, ODataQueryContext context)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		if (string.IsNullOrEmpty(rawValue))
		{
			throw Error.ArgumentNullOrEmpty("rawValue");
		}
		if (context == null)
		{
			throw Error.ArgumentNull("context");
		}
		Context = context;
		RawValue = rawValue;
		Validator = CountQueryValidator.GetCountQueryValidator(context);
		_queryOptionParser = new ODataQueryOptionParser(context.Model, context.ElementType, context.NavigationSource, (IDictionary<string, string>)new Dictionary<string, string> { { "$count", rawValue } });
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

	public long? GetEntityCount(IQueryable query)
	{
		if (Context.ElementClrType == null)
		{
			throw Error.NotSupported(SRResources.ApplyToOnUntypedQueryOption, "GetEntityCount");
		}
		if (Value)
		{
			return ExpressionHelpers.Count(query, Context.ElementClrType)();
		}
		return null;
	}

	internal Func<long> GetEntityCountFunc(IQueryable query)
	{
		if (Context.ElementClrType == null)
		{
			throw Error.NotSupported(SRResources.ApplyToOnUntypedQueryOption, "GetEntityCount");
		}
		if (Value)
		{
			return ExpressionHelpers.Count(query, Context.ElementClrType);
		}
		return null;
	}
}
