using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Query.Expressions;
using System.Web.OData.Query.Validators;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class FilterQueryOption
{
	private FilterClause _filterClause;

	private ODataQueryOptionParser _queryOptionParser;

	public ODataQueryContext Context { get; private set; }

	public FilterQueryValidator Validator { get; set; }

	public FilterClause FilterClause
	{
		get
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected O, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (_filterClause == null)
			{
				_filterClause = _queryOptionParser.ParseFilter();
				QueryNode obj = ((QueryNode)_filterClause.Expression).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)new ParameterAliasNodeTranslator(_queryOptionParser.ParameterAliasNodes));
				SingleValueNode val = (SingleValueNode)(object)((obj is SingleValueNode) ? obj : null);
				val = (SingleValueNode)(((object)val) ?? ((object)new ConstantNode((object)null)));
				_filterClause = new FilterClause(val, _filterClause.RangeVariable);
			}
			return _filterClause;
		}
	}

	public string RawValue { get; private set; }

	public FilterQueryOption(string rawValue, ODataQueryContext context, ODataQueryOptionParser queryOptionParser)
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
		Validator = FilterQueryValidator.GetFilterQueryValidator(context);
		_queryOptionParser = queryOptionParser;
	}

	internal FilterQueryOption(string rawValue, ODataQueryContext context)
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
		Validator = FilterQueryValidator.GetFilterQueryValidator(context);
		_queryOptionParser = new ODataQueryOptionParser(context.Model, context.ElementType, context.NavigationSource, (IDictionary<string, string>)new Dictionary<string, string> { { "$filter", rawValue } });
	}

	public IQueryable ApplyTo(IQueryable query, ODataQuerySettings querySettings)
	{
		if (query == null)
		{
			throw Error.ArgumentNull("query");
		}
		if (querySettings == null)
		{
			throw Error.ArgumentNull("querySettings");
		}
		if (Context.ElementClrType == null)
		{
			throw Error.NotSupported(SRResources.ApplyToOnUntypedQueryOption, "ApplyTo");
		}
		FilterClause filterClause = FilterClause;
		Context.UpdateQuerySettings(querySettings, query);
		Expression expression = FilterBinder.Bind(filterClause, Context.ElementClrType, Context.RequestContainer);
		query = ExpressionHelpers.Where(query, expression, Context.ElementClrType);
		return query;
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
}
