using System.Linq;
using System.Linq.Expressions;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Web.OData.Properties;
using System.Web.OData.Query.Expressions;
using Microsoft.OData.UriParser;
using Microsoft.OData.UriParser.Aggregation;

namespace System.Web.OData.Query;

public class ApplyQueryOption
{
	private readonly IAssembliesResolver _assembliesResolver;

	private ApplyClause _applyClause;

	private ODataQueryOptionParser _queryOptionParser;

	public ODataQueryContext Context { get; private set; }

	public Type ResultClrType { get; private set; }

	public ApplyClause ApplyClause
	{
		get
		{
			if (_applyClause == null)
			{
				_applyClause = _queryOptionParser.ParseApply();
			}
			return _applyClause;
		}
	}

	public string RawValue { get; private set; }

	public ApplyQueryOption(string rawValue, ODataQueryContext context, ODataQueryOptionParser queryOptionParser)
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
		_queryOptionParser = queryOptionParser;
		ResultClrType = Context.ElementClrType;
		_assembliesResolver = context.GetAssembliesResolver();
	}

	public IQueryable ApplyTo(IQueryable query, ODataQuerySettings querySettings)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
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
		ApplyClause applyClause = ApplyClause;
		ODataQuerySettings settings = Context.UpdateQuerySettings(querySettings, query);
		foreach (TransformationNode transformation in applyClause.Transformations)
		{
			if ((int)transformation.Kind == 0 || (int)transformation.Kind == 1)
			{
				AggregationBinder aggregationBinder = new AggregationBinder(settings, _assembliesResolver, ResultClrType, Context.Model, transformation);
				query = aggregationBinder.Bind(query);
				ResultClrType = aggregationBinder.ResultClrType;
			}
			else if ((int)transformation.Kind == 2)
			{
				FilterTransformationNode val = (FilterTransformationNode)(object)((transformation is FilterTransformationNode) ? transformation : null);
				Expression expression = FilterBinder.Bind(val.FilterClause, ResultClrType, Context.RequestContainer);
				query = ExpressionHelpers.Where(query, expression, ResultClrType);
			}
		}
		return query;
	}
}
