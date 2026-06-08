using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Query.Expressions;
using System.Web.OData.Query.Validators;
using Microsoft.OData;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class OrderByQueryOption
{
	private OrderByClause _orderByClause;

	private IList<OrderByNode> _orderByNodes;

	private ODataQueryOptionParser _queryOptionParser;

	public ODataQueryContext Context { get; private set; }

	public IList<OrderByNode> OrderByNodes
	{
		get
		{
			if (_orderByNodes == null)
			{
				_orderByNodes = OrderByNode.CreateCollection(OrderByClause);
			}
			return _orderByNodes;
		}
	}

	public string RawValue { get; private set; }

	public OrderByQueryValidator Validator { get; set; }

	public OrderByClause OrderByClause
	{
		get
		{
			if (_orderByClause == null)
			{
				_orderByClause = _queryOptionParser.ParseOrderBy();
				_orderByClause = TranslateParameterAlias(_orderByClause);
			}
			return _orderByClause;
		}
	}

	public OrderByQueryOption(string rawValue, ODataQueryContext context, ODataQueryOptionParser queryOptionParser)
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
		Validator = OrderByQueryValidator.GetOrderByQueryValidator(context);
		_queryOptionParser = queryOptionParser;
	}

	internal OrderByQueryOption(string rawValue, ODataQueryContext context)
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
		Validator = OrderByQueryValidator.GetOrderByQueryValidator(context);
		_queryOptionParser = new ODataQueryOptionParser(context.Model, context.ElementType, context.NavigationSource, (IDictionary<string, string>)new Dictionary<string, string> { { "$orderby", rawValue } });
	}

	internal OrderByQueryOption(OrderByQueryOption orderBy)
	{
		Context = orderBy.Context;
		RawValue = orderBy.RawValue;
		Validator = orderBy.Validator;
		_queryOptionParser = orderBy._queryOptionParser;
		_orderByClause = orderBy._orderByClause;
		_orderByNodes = orderBy._orderByNodes;
	}

	public IOrderedQueryable<T> ApplyTo<T>(IQueryable<T> query)
	{
		return ApplyToCore(query, new ODataQuerySettings()) as IOrderedQueryable<T>;
	}

	public IOrderedQueryable<T> ApplyTo<T>(IQueryable<T> query, ODataQuerySettings querySettings)
	{
		return ApplyToCore(query, querySettings) as IOrderedQueryable<T>;
	}

	public IOrderedQueryable ApplyTo(IQueryable query)
	{
		return ApplyToCore(query, new ODataQuerySettings());
	}

	public IOrderedQueryable ApplyTo(IQueryable query, ODataQuerySettings querySettings)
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

	private IOrderedQueryable ApplyToCore(IQueryable query, ODataQuerySettings querySettings)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (Context.ElementClrType == null)
		{
			throw Error.NotSupported(SRResources.ApplyToOnUntypedQueryOption, "ApplyTo");
		}
		ICollection<OrderByNode> orderByNodes = OrderByNodes;
		bool alreadyOrdered = false;
		IQueryable queryable = query;
		HashSet<object> hashSet = new HashSet<object>();
		HashSet<string> hashSet2 = new HashSet<string>();
		bool flag = false;
		foreach (OrderByNode item in orderByNodes)
		{
			OrderByPropertyNode orderByPropertyNode = item as OrderByPropertyNode;
			OrderByOpenPropertyNode orderByOpenPropertyNode = item as OrderByOpenPropertyNode;
			if (orderByPropertyNode != null)
			{
				var anon = new { orderByPropertyNode.Property, orderByPropertyNode.PropertyPath };
				OrderByDirection direction = orderByPropertyNode.Direction;
				if (hashSet.Contains(anon))
				{
					throw new ODataException(Error.Format(SRResources.OrderByDuplicateProperty, anon.PropertyPath));
				}
				hashSet.Add(anon);
				queryable = ((orderByPropertyNode.OrderByClause == null) ? ExpressionHelpers.OrderByProperty(queryable, Context.Model, anon.Property, direction, Context.ElementClrType, alreadyOrdered) : AddOrderByQueryForProperty(query, querySettings, orderByPropertyNode.OrderByClause, queryable, direction, alreadyOrdered));
				alreadyOrdered = true;
			}
			else if (orderByOpenPropertyNode != null)
			{
				if (hashSet2.Contains(orderByOpenPropertyNode.PropertyName))
				{
					throw new ODataException(Error.Format(SRResources.OrderByDuplicateProperty, orderByOpenPropertyNode.PropertyPath));
				}
				hashSet2.Add(orderByOpenPropertyNode.PropertyName);
				queryable = AddOrderByQueryForProperty(query, querySettings, orderByOpenPropertyNode.OrderByClause, queryable, orderByOpenPropertyNode.Direction, alreadyOrdered);
				alreadyOrdered = true;
			}
			else
			{
				if (flag)
				{
					throw new ODataException(Error.Format(SRResources.OrderByDuplicateIt));
				}
				queryable = ExpressionHelpers.OrderByIt(queryable, item.Direction, Context.ElementClrType, alreadyOrdered);
				alreadyOrdered = true;
				flag = true;
			}
		}
		return queryable as IOrderedQueryable;
	}

	private IQueryable AddOrderByQueryForProperty(IQueryable query, ODataQuerySettings querySettings, OrderByClause orderbyClause, IQueryable querySoFar, OrderByDirection direction, bool alreadyOrdered)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Context.UpdateQuerySettings(querySettings, query);
		LambdaExpression orderByLambda = FilterBinder.Bind(orderbyClause, Context.ElementClrType, Context.RequestContainer);
		querySoFar = ExpressionHelpers.OrderBy(querySoFar, orderByLambda, direction, Context.ElementClrType, alreadyOrdered);
		return querySoFar;
	}

	private OrderByClause TranslateParameterAlias(OrderByClause orderBy)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (orderBy == null)
		{
			return null;
		}
		QueryNode obj = ((QueryNode)orderBy.Expression).Accept<QueryNode>((QueryNodeVisitor<QueryNode>)new ParameterAliasNodeTranslator(_queryOptionParser.ParameterAliasNodes));
		SingleValueNode val = (SingleValueNode)(object)((obj is SingleValueNode) ? obj : null);
		val = (SingleValueNode)(((object)val) ?? ((object)new ConstantNode((object)null, "null")));
		return new OrderByClause(TranslateParameterAlias(orderBy.ThenBy), val, orderBy.Direction, orderBy.RangeVariable);
	}
}
