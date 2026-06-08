using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Rules;

internal class QueryEfficiencyProcessor
{
	private struct Result
	{
		public bool? AllowInefficientQueries { get; set; }

		public int QueryCount { get; set; }

		public void Merge(Result result)
		{
			if (AllowInefficientQueries.HasValue && result.AllowInefficientQueries.HasValue && AllowInefficientQueries.Value != result.AllowInefficientQueries.Value)
			{
				ULS.SendTraceTag(6877260u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DataContexts with conflicting AllowInefficientQueries properties encountered");
				throw new InvalidOperationException(Resources.GetString("ConflictingDataContextAllowInefficientQueries"));
			}
			if (result.AllowInefficientQueries.HasValue)
			{
				AllowInefficientQueries = result.AllowInefficientQueries;
			}
			QueryCount += result.QueryCount;
		}
	}

	public static void Process(Expression e)
	{
		Result result = CheckEfficiency(e);
		if (result.QueryCount > 1 && result.AllowInefficientQueries.HasValue && !result.AllowInefficientQueries.Value)
		{
			ULS.SendTraceTag(6877261u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The query uses unsupported elements, such as references to more than one list, or the projection of a complete entity by using EntityRef/EntitySet");
			throw new InvalidOperationException(Resources.GetString("SemiEfficientQueriesDisallowed"));
		}
	}

	private static Result CheckEfficiency(Expression e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		switch (e.NodeType)
		{
		case ExpressionType.Add:
		case ExpressionType.AddChecked:
		case ExpressionType.And:
		case ExpressionType.AndAlso:
		case ExpressionType.ArrayLength:
		case ExpressionType.ArrayIndex:
		case ExpressionType.Coalesce:
		case ExpressionType.Divide:
		case ExpressionType.Equal:
		case ExpressionType.ExclusiveOr:
		case ExpressionType.GreaterThan:
		case ExpressionType.GreaterThanOrEqual:
		case ExpressionType.LeftShift:
		case ExpressionType.LessThan:
		case ExpressionType.LessThanOrEqual:
		case ExpressionType.Modulo:
		case ExpressionType.Multiply:
		case ExpressionType.MultiplyChecked:
		case ExpressionType.NotEqual:
		case ExpressionType.Or:
		case ExpressionType.OrElse:
		case ExpressionType.Power:
		case ExpressionType.RightShift:
		case ExpressionType.Subtract:
		case ExpressionType.SubtractChecked:
			return CheckEfficiency((BinaryExpression)e);
		case ExpressionType.Convert:
		case ExpressionType.ConvertChecked:
		case ExpressionType.Negate:
		case ExpressionType.UnaryPlus:
		case ExpressionType.NegateChecked:
		case ExpressionType.Not:
		case ExpressionType.Quote:
		case ExpressionType.TypeAs:
			return CheckEfficiency((UnaryExpression)e);
		case ExpressionType.Call:
			return CheckEfficiency((MethodCallExpression)e);
		case ExpressionType.Conditional:
			return CheckEfficiency((ConditionalExpression)e);
		case ExpressionType.Constant:
			return default(Result);
		case ExpressionType.Invoke:
			return CheckEfficiency((InvocationExpression)e);
		case ExpressionType.Lambda:
			return CheckEfficiency((LambdaExpression)e);
		case ExpressionType.ListInit:
			return CheckEfficiency((ListInitExpression)e);
		case ExpressionType.MemberAccess:
			return CheckEfficiency((MemberExpression)e);
		case ExpressionType.MemberInit:
			return CheckEfficiency((MemberInitExpression)e);
		case ExpressionType.New:
			return CheckEfficiency((NewExpression)e);
		case ExpressionType.NewArrayInit:
		case ExpressionType.NewArrayBounds:
			return CheckEfficiency((NewArrayExpression)e);
		case ExpressionType.Parameter:
			return default(Result);
		case ExpressionType.TypeIs:
			return CheckEfficiency((TypeBinaryExpression)e);
		default:
			ULS.SendTraceTag(6877262u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid ExpressionType '{0}'", new object[1] { e.NodeType });
			throw new NotImplementedException();
		}
	}

	private static Result CheckEfficiency(BinaryExpression e)
	{
		Result result = CheckEfficiency(e.Left);
		result.Merge(CheckEfficiency(e.Right));
		if (e.Conversion != null)
		{
			result.Merge(CheckEfficiency(e.Conversion));
		}
		return result;
	}

	private static Result CheckEfficiency(UnaryExpression e)
	{
		return CheckEfficiency(e.Operand);
	}

	private static Result CheckEfficiency(ConditionalExpression e)
	{
		Result result = CheckEfficiency(e.IfFalse);
		result.Merge(CheckEfficiency(e.IfTrue));
		result.Merge(CheckEfficiency(e.Test));
		return result;
	}

	private static Result CheckEfficiency(MemberExpression e)
	{
		if (Util.IsClosureVariableRef(e) && typeof(DataContext) == e.Type)
		{
			if (Util.GetClosureVariableRefValue(e) is DataContext dataContext)
			{
				return new Result
				{
					AllowInefficientQueries = dataContext.AllowInefficientQueries
				};
			}
			return default(Result);
		}
		if (Util.IsClosureVariableRef(e) && Util.IsIQueryable(e.Type))
		{
			if (Util.GetClosureVariableRefValue(e) is IQueryable queryable && queryable.Provider is SPLinqProvider)
			{
				return CheckEfficiency(queryable.Expression);
			}
			return default(Result);
		}
		if (Util.IsListProperty(e.Member as PropertyInfo))
		{
			Result result = new Result
			{
				QueryCount = 1
			};
			if (e.Expression != null)
			{
				result.Merge(CheckEfficiency(e.Expression));
			}
			return result;
		}
		if (Util.IsAssociationProperty(e.Member as PropertyInfo))
		{
			Result result2 = new Result
			{
				QueryCount = 1
			};
			if (e.Expression != null)
			{
				result2.Merge(CheckEfficiency(e.Expression));
			}
			return result2;
		}
		if (e.Expression != null)
		{
			return CheckEfficiency(e.Expression);
		}
		return default(Result);
	}

	private static Result CheckEfficiency(TypeBinaryExpression e)
	{
		return CheckEfficiency(e.Expression);
	}

	private static Result CheckEfficiency(IEnumerable<Expression> es)
	{
		Result result = default(Result);
		foreach (Expression e in es)
		{
			result.Merge(CheckEfficiency(e));
		}
		return result;
	}

	private static Result CheckEfficiency(MethodCallExpression e)
	{
		QueryEfficiencyAttribute operatorAttribute = OpUtil.GetOperatorAttribute<QueryEfficiencyAttribute>(e.Method);
		if (operatorAttribute != null && operatorAttribute.HasDataContext && operatorAttribute.HasQuery)
		{
			Result result = new Result
			{
				AllowInefficientQueries = ((DataContext)((ConstantExpression)e.Arguments[0]).Value).AllowInefficientQueries,
				QueryCount = 1
			};
			if (e.Object != null)
			{
				result.Merge(CheckEfficiency(e.Object));
			}
			return result;
		}
		if (Util.IsGetFieldValueExpression(e, null, ignoreSelectorParam: true, out var pm, out var dc, out var _, out var _) && pm.PropertyMapType == PropertyMapType.Association)
		{
			Result result2 = new Result
			{
				AllowInefficientQueries = dc.AllowInefficientQueries,
				QueryCount = 1
			};
			if (e.Object != null)
			{
				result2.Merge(CheckEfficiency(e.Object));
			}
			return result2;
		}
		Result result3 = CheckEfficiency(e.Arguments);
		if (e.Object != null)
		{
			result3.Merge(CheckEfficiency(e.Object));
		}
		return result3;
	}

	private static Result CheckEfficiency(InvocationExpression e)
	{
		Result result = CheckEfficiency(e.Expression);
		result.Merge(CheckEfficiency(e.Arguments));
		return result;
	}

	private static Result CheckEfficiency(LambdaExpression e)
	{
		return CheckEfficiency(e.Body);
	}

	private static Result CheckEfficiency(IEnumerable<ElementInit> inits)
	{
		Result result = default(Result);
		foreach (ElementInit init in inits)
		{
			result.Merge(CheckEfficiency(init));
		}
		return result;
	}

	private static Result CheckEfficiency(ElementInit init)
	{
		return CheckEfficiency(init.Arguments);
	}

	private static Result CheckEfficiency(ListInitExpression e)
	{
		Result result = CheckEfficiency(e.Initializers);
		if (e.NewExpression != null)
		{
			result.Merge(CheckEfficiency(e.NewExpression));
		}
		return result;
	}

	private static Result CheckEfficiency(NewExpression e)
	{
		return CheckEfficiency(e.Arguments);
	}

	private static Result CheckEfficiency(IEnumerable<MemberBinding> bindings)
	{
		Result result = default(Result);
		foreach (MemberBinding binding in bindings)
		{
			result.Merge(CheckEfficiency(binding));
		}
		return result;
	}

	private static Result CheckEfficiency(MemberBinding b)
	{
		switch (b.BindingType)
		{
		case MemberBindingType.Assignment:
			return CheckEfficiency((MemberAssignment)b);
		case MemberBindingType.MemberBinding:
			return CheckEfficiency((MemberMemberBinding)b);
		case MemberBindingType.ListBinding:
			return CheckEfficiency((MemberListBinding)b);
		default:
			ULS.SendTraceTag(6877263u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid MemberBindingType '{0}'", new object[1] { b.BindingType });
			throw new NotImplementedException();
		}
	}

	private static Result CheckEfficiency(MemberAssignment b)
	{
		return CheckEfficiency(b.Expression);
	}

	private static Result CheckEfficiency(MemberMemberBinding b)
	{
		return CheckEfficiency(b.Bindings);
	}

	private static Result CheckEfficiency(MemberListBinding b)
	{
		return CheckEfficiency(b.Initializers);
	}

	private static Result CheckEfficiency(MemberInitExpression e)
	{
		Result result = CheckEfficiency(e.Bindings);
		if (e.NewExpression != null)
		{
			result.Merge(CheckEfficiency(e.NewExpression));
		}
		return result;
	}

	private static Result CheckEfficiency(NewArrayExpression e)
	{
		return CheckEfficiency(e.Expressions);
	}
}
