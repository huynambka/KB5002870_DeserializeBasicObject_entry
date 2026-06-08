using System;
using System.Data.Services;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ProjectServerExpressionVisitor : ExpressionVisitor
{
	protected readonly ICommandBuilder command;

	protected readonly IODataContext context;

	protected readonly IResultItemBuilder itemBuilder;

	protected readonly QueryResponseBuilderFactory resultsBuilderFactory;

	protected ProjectServerExpressionVisitor(IODataContext context, ICommandBuilder command, IResultItemBuilder itemBuilder)
	{
		this.context = context;
		this.command = command;
		this.itemBuilder = itemBuilder;
		resultsBuilderFactory = QueryResponseBuilderFactory.GetInstance(context);
	}

	public static IQueryResponseBuilder VisitExpression(IODataContext context, Expression expression)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Parsing the user entered OData query To Generate the SQL Query. Context ID:" + context.TrackingId.ToString(string.Empty, CultureInfo.InvariantCulture));
		ProjectServerExpressionVisitor projectServerExpressionVisitor;
		try
		{
			context.Error.SendTraceTag(1061643u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Start processing the query: {0}", expression);
			ICommandBuilder instance = CommandBuilder.GetInstance(context);
			IResultItemBuilder instance2 = ResultItemBuilder.GetInstance(context);
			projectServerExpressionVisitor = new ProjectServerExpressionVisitor(context, instance, instance2);
			projectServerExpressionVisitor.Visit(expression);
			context.Error.SendTraceTag(1061644u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully processed the query: {0}", expression);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return projectServerExpressionVisitor.GetResultsBuilder();
	}

	protected override Expression VisitConstant(ConstantExpression node)
	{
		if (TryProcessOdataQuery(node, out var result) || TryProcessNavigationalProperty(node, out result))
		{
			return result;
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected constant type in '{0}' visitor: {1}", new object[2]
		{
			GetType().Name,
			node.Value.GetType().FullName
		}));
	}

	protected override Expression VisitMethodCall(MethodCallExpression node)
	{
		switch (node.Method.Name)
		{
		case "OrderBy":
		case "ThenBy":
			return Expression.Call(node.Method, Visit(node.Arguments[0]), SortExpressionVisitor.VisitExpression(context, command, itemBuilder, node.Arguments[1], sortAscending: true));
		case "OrderByDescending":
		case "ThenByDescending":
			return Expression.Call(node.Method, Visit(node.Arguments[0]), SortExpressionVisitor.VisitExpression(context, command, itemBuilder, node.Arguments[1], sortAscending: false));
		case "Where":
			return Expression.Call(node.Method, Visit(node.Arguments[0]), FilterExpressionVisitor.VisitExpression(context, command, itemBuilder, node.Arguments[1]));
		case "Take":
			return Expression.Call(node.Method, Visit(node.Arguments[0]), VisitIntegerOdataArgument(node.Arguments[1] as ConstantExpression, "$top", command.SetMaxRowsToBeReturned));
		case "Skip":
			return Expression.Call(node.Method, Visit(node.Arguments[0]), VisitIntegerOdataArgument(node.Arguments[1] as ConstantExpression, "$skip", command.SetRowsCountToBeSkipped));
		case "LongCount":
			command.IsCountRequest = true;
			return base.VisitMethodCall(node);
		case "Select":
		case "SelectMany":
		case "GetValue":
		case "GetSequenceValue":
			return base.VisitMethodCall(node);
		default:
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected method call in '{0}' visitor: {1}", new object[2]
			{
				GetType().Name,
				node.Method.Name
			}));
		}
	}

	protected override Expression VisitMemberInit(MemberInitExpression node)
	{
		if (SelectExpressionVisitor.TryVisitExpression(context, command, itemBuilder, ref node))
		{
			itemBuilder.SetCustomItemBuilderExpression(node);
			return node;
		}
		if (ExpandExpressionVisitor.TryVisitExpression(context, command, itemBuilder, ref node))
		{
			itemBuilder.SetCustomItemBuilderExpression(node);
			return node;
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected type encountered for initialization request in '{0}' visitor: {1}", new object[2]
		{
			GetType().Name,
			node.Type.FullName
		}));
	}

	protected static bool TryCast<T>(object value, out T typedValue) where T : class
	{
		typedValue = value as T;
		return typedValue != null;
	}

	protected bool TryProcessNavigationalProperty(ConstantExpression node, out Expression result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		result = node;
		if (!TryCast<ResourceProperty>(node.Value, out var typedValue))
		{
			return false;
		}
		if ((int)typedValue.Kind != 16 && (int)typedValue.Kind != 8)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected property kind encountered in '{0}' visitor: {1}. Property '{2}'", new object[3]
			{
				GetType().Name,
				typedValue.Kind,
				typedValue.Name
			}));
		}
		command.ProcessNavigationalProperty(typedValue);
		return true;
	}

	protected bool TryProcessPrimitiveProperty(ConstantExpression node, out Expression result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		result = node;
		if (!TryCast<ResourceProperty>(node.Value, out var typedValue))
		{
			return false;
		}
		if ((typedValue.Kind & 1) != 1)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unexpected property kind encountered in '{0}' visitor: {1}. Property '{2}'", new object[3]
			{
				GetType().Name,
				typedValue.Kind,
				typedValue.Name
			}));
		}
		result = ProcessPrimitiveProperty(typedValue, node);
		return true;
	}

	protected bool TryProcessOdataQuery(ConstantExpression node, out Expression result)
	{
		result = node;
		if (!TryCast<OdataQuery<OdataResultItem>>(node.Value, out var typedValue))
		{
			return false;
		}
		command.EntityType = typedValue.EntityType;
		return true;
	}

	protected virtual Expression ProcessPrimitiveProperty(ResourceProperty property, ConstantExpression node)
	{
		return node;
	}

	protected Expression VisitIntegerOdataArgument(ConstantExpression constantExpression, string queryOption, Action<int> setValue)
	{
		if (constantExpression == null)
		{
			throw new ArgumentNullException("constantExpression");
		}
		int num = System.Convert.ToInt32(constantExpression.Value);
		if (num < 0)
		{
			throw BuildLocalizedException(HttpStatusCode.BadRequest, "ODATA_POSITIVE_INT_CONSTANT_EXPRESSION_EXPECTED_FOR_PARAMETER", context.LanguageCulture, queryOption);
		}
		setValue(num);
		return constantExpression;
	}

	protected DataServiceException BuildLocalizedException(HttpStatusCode statusCode, string msgResourceId, CultureInfo culture, params object[] args)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string text = PSResourceManager.PSI.GetString(msgResourceId, culture);
		if (args != null && args.Length > 0)
		{
			text = string.Format(culture, text, args);
		}
		return new DataServiceException((int)statusCode, text);
	}

	private IQueryResponseBuilder GetResultsBuilder()
	{
		itemBuilder.Setup(command);
		command.AddSqmInformation();
		return resultsBuilderFactory.GetResultsBuilderInstance(command, itemBuilder);
	}
}
