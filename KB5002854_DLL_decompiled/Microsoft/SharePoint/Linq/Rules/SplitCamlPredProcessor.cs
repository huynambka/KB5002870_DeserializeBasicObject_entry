using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Rules;

internal class SplitCamlPredProcessor
{
	public class Parameters
	{
		public Parameters Next { get; private set; }

		public SPDataParameter Param { get; private set; }

		public Expression Value { get; private set; }

		public Parameters(Parameters next, SPDataParameter param, Expression value)
		{
			Next = next;
			Param = param;
			Value = value;
		}

		public static Parameters Concat(Parameters p1, Parameters p2)
		{
			if (p1 == null)
			{
				return p2;
			}
			if (p2 == null)
			{
				return p1;
			}
			while (p2 != null)
			{
				p1 = new Parameters(p1, p2.Param, p2.Value);
				p2 = p2.Next;
			}
			return p1;
		}
	}

	public class Result
	{
		public SPDataWhere CamlPred { get; private set; }

		public Parameters CamlParameters { get; private set; }

		public Expression LinqPred { get; private set; }

		public object Folder { get; private set; }

		public Result(SPDataWhere camlPred, Parameters camlParameters, Expression linqPred, object folder)
		{
			CamlPred = camlPred;
			CamlParameters = camlParameters;
			LinqPred = linqPred;
			Folder = folder;
		}
	}

	public static Result Process(Expression pred, ParameterExpression selectorParam)
	{
		return SplitPred(PushNotDown(pred, negate: false), selectorParam);
	}

	private static Result SplitPred(Expression e, ParameterExpression selectorParam)
	{
		if (e is BinaryExpression { NodeType: var nodeType } binaryExpression)
		{
			switch (nodeType)
			{
			case ExpressionType.And:
			case ExpressionType.AndAlso:
				return SplitAnd(binaryExpression, selectorParam);
			case ExpressionType.Or:
			case ExpressionType.OrElse:
				return SplitOr(binaryExpression, selectorParam);
			case ExpressionType.Equal:
			case ExpressionType.GreaterThan:
			case ExpressionType.GreaterThanOrEqual:
			case ExpressionType.LessThan:
			case ExpressionType.LessThanOrEqual:
			case ExpressionType.NotEqual:
				return SplitComparison(binaryExpression, selectorParam);
			}
		}
		if (e is UnaryExpression { NodeType: var nodeType2 } unaryExpression)
		{
			switch (nodeType2)
			{
			case ExpressionType.Not:
				return SplitNot(unaryExpression, selectorParam);
			case ExpressionType.Convert:
			case ExpressionType.ConvertChecked:
				return SplitConvert(unaryExpression, selectorParam);
			}
		}
		if (typeof(bool) == e.Type && Util.TryGetDataBindingFromExpression(e, selectorParam, out var pm, out var _, out var _, out var joinPath))
		{
			return new Result(new SPDataComparison(SPDataCompOp.Eq, pm.ToFieldRef(joinPath), true), null, null, null);
		}
		if (e is MethodCallExpression me)
		{
			return SplitContains(me, selectorParam);
		}
		return new Result(null, null, e, null);
	}

	private static Result SplitConvert(UnaryExpression ue, ParameterExpression selectorParam)
	{
		Result result = SplitPred(ue.Operand, selectorParam);
		if (ExpressionType.Convert == ue.NodeType)
		{
			return new Result(result.CamlPred, result.CamlParameters, (result.LinqPred != null) ? Expression.MakeUnary(ExpressionType.Convert, result.LinqPred, ue.Type) : null, result.Folder);
		}
		return new Result(result.CamlPred, result.CamlParameters, (result.LinqPred != null) ? Expression.MakeUnary(ExpressionType.ConvertChecked, result.LinqPred, ue.Type) : null, result.Folder);
	}

	private static Result SplitNot(UnaryExpression ue, ParameterExpression selectorParam)
	{
		if (typeof(bool) == ue.Operand.Type && Util.TryGetDataBindingFromExpression(ue.Operand, selectorParam, out var pm, out var _, out var _, out var joinPath))
		{
			return new Result(new SPDataComparison(SPDataCompOp.Eq, pm.ToFieldRef(joinPath), false), null, null, null);
		}
		return new Result(null, null, ue, null);
	}

	private static Result SplitAnd(BinaryExpression be, ParameterExpression selectorParam)
	{
		if (null != be.Method)
		{
			return new Result(null, null, be, null);
		}
		if (Util.IsConstantExpression(be.Left, true))
		{
			return SplitPred(be.Right, selectorParam);
		}
		if (Util.IsConstantExpression(be.Right, true))
		{
			return SplitPred(be.Left, selectorParam);
		}
		Result result = SplitPred(be.Left, selectorParam);
		Result result2 = SplitPred(be.Right, selectorParam);
		return new Result(SPDataWhere.And(result.CamlPred, result2.CamlPred), Parameters.Concat(result.CamlParameters, result2.CamlParameters), Util.AndOr(be.NodeType, result.LinqPred, result2.LinqPred), (result.Folder != null) ? result.Folder : result2.Folder);
	}

	private static Result SplitOr(BinaryExpression be, ParameterExpression selectorParam)
	{
		if (null != be.Method)
		{
			return new Result(null, null, be, null);
		}
		if (Util.IsConstantExpression(be.Left, false))
		{
			return SplitPred(be.Right, selectorParam);
		}
		if (Util.IsConstantExpression(be.Right, false))
		{
			return SplitPred(be.Left, selectorParam);
		}
		Result result = SplitPred(be.Left, selectorParam);
		Result result2 = SplitPred(be.Right, selectorParam);
		if (result.LinqPred != null || result2.LinqPred != null)
		{
			return new Result(null, null, be, null);
		}
		return new Result(SPDataWhere.Or(result.CamlPred, result2.CamlPred), Parameters.Concat(result.CamlParameters, result2.CamlParameters), null, null);
	}

	private static Result SplitContains(MethodCallExpression me, ParameterExpression selectorParam)
	{
		if (IsCamlStringOperator(me, out var camlOp))
		{
			Expression expression = null;
			if (Util.TryGetDataBindingFromExpression(me.Object, selectorParam, out var pm, out var _, out var _, out var joinPath))
			{
				expression = me.Arguments[0];
			}
			if (expression != null && !HasSelectorParamRef(expression, selectorParam) && pm != null && CanPushDownProperty(pm, expression))
			{
				Parameters parameters;
				object value;
				if (expression is ConstantExpression constantExpression)
				{
					parameters = null;
					value = constantExpression.Value;
				}
				else
				{
					parameters = new Parameters(null, new SPDataParameter(), expression);
					value = parameters.Param;
				}
				return new Result(new SPDataComparison(camlOp, pm.ToFieldRef(joinPath), value), parameters, null, null);
			}
		}
		return new Result(null, null, me, null);
	}

	private static bool IsCamlStringOperator(MethodCallExpression me, out SPDataCompOp camlOp)
	{
		if (me.IsStringContainsExpression())
		{
			camlOp = SPDataCompOp.Contains;
			return true;
		}
		if (me.IsStringStartsWithExpression())
		{
			camlOp = SPDataCompOp.BeginsWith;
			return true;
		}
		camlOp = SPDataCompOp.None;
		return false;
	}

	private static Result SplitComparison(BinaryExpression be, ParameterExpression selectorParam)
	{
		if (IsCamlComparisonOperator(be, out var camlOp))
		{
			Expression expression = null;
			if (Util.TryGetDataBindingFromExpression(be.Left, selectorParam, out var pm, out var dc, out var entity, out var joinPath) && PropertyMapType.LookupList != pm.PropertyMapType && AssociationType.Multi != pm.AssociationType)
			{
				expression = be.Right;
			}
			else if (Util.TryGetDataBindingFromExpression(be.Right, selectorParam, out pm, out dc, out entity, out joinPath) && PropertyMapType.LookupList != pm.PropertyMapType && AssociationType.Multi != pm.AssociationType)
			{
				expression = be.Left;
				switch (camlOp)
				{
				case SPDataCompOp.Geq:
					camlOp = SPDataCompOp.Lt;
					break;
				case SPDataCompOp.Gt:
					camlOp = SPDataCompOp.Leq;
					break;
				case SPDataCompOp.Leq:
					camlOp = SPDataCompOp.Gt;
					break;
				case SPDataCompOp.Lt:
					camlOp = SPDataCompOp.Geq;
					break;
				}
			}
			if (expression != null && !HasSelectorParamRef(expression, selectorParam) && pm != null && CanPushDownProperty(pm, expression))
			{
				Parameters parameters;
				object obj;
				if (expression is ConstantExpression constantExpression)
				{
					parameters = null;
					obj = constantExpression.Value;
				}
				else
				{
					parameters = new Parameters(null, new SPDataParameter(), expression);
					obj = parameters.Param;
				}
				if (SPDataCompOp.Eq == camlOp && PropertyMapType.Folder == pm.PropertyMapType && obj != null)
				{
					return new Result(null, parameters, null, obj);
				}
				return new Result(new SPDataComparison(camlOp, pm.ToFieldRef(joinPath), obj), parameters, null, null);
			}
		}
		return new Result(null, null, be, null);
	}

	private static bool CanPushDownProperty(PropertyMap pm, Expression arg)
	{
		if (PropertyMapType.Association == pm.PropertyMapType || PropertyMapType.Enum == pm.PropertyMapType || PropertyMapType.DataServiceChoice == pm.PropertyMapType)
		{
			return Util.IsNullExpression(arg);
		}
		return true;
	}

	private static bool IsCamlComparisonOperator(BinaryExpression be, out SPDataCompOp camlOp)
	{
		if (null == be.Method || typeof(DateTime) == be.Method.DeclaringType || typeof(string) == be.Method.DeclaringType || typeof(Guid) == be.Method.DeclaringType)
		{
			switch (be.NodeType)
			{
			case ExpressionType.GreaterThan:
				camlOp = SPDataCompOp.Gt;
				return true;
			case ExpressionType.GreaterThanOrEqual:
				camlOp = SPDataCompOp.Geq;
				return true;
			case ExpressionType.LessThan:
				camlOp = SPDataCompOp.Lt;
				return true;
			case ExpressionType.LessThanOrEqual:
				camlOp = SPDataCompOp.Leq;
				return true;
			case ExpressionType.NotEqual:
				camlOp = SPDataCompOp.Neq;
				return true;
			case ExpressionType.Equal:
				camlOp = SPDataCompOp.Eq;
				return true;
			}
		}
		camlOp = SPDataCompOp.None;
		return false;
	}

	private static bool HasSelectorParamRef(Expression e, ParameterExpression selectorParam)
	{
		foreach (Expression item in from p in ExpressionTreeRewriter.Singleton.GetChildren(e)
			select p.Value)
		{
			if ((item is ParameterExpression parameterExpression) ? (selectorParam == parameterExpression) : HasSelectorParamRef(item, selectorParam))
			{
				return true;
			}
		}
		return false;
	}

	private static ExpressionType NegateOp(ExpressionType op)
	{
		switch (op)
		{
		case ExpressionType.And:
			return ExpressionType.Or;
		case ExpressionType.Or:
			return ExpressionType.And;
		case ExpressionType.AndAlso:
			return ExpressionType.OrElse;
		case ExpressionType.OrElse:
			return ExpressionType.AndAlso;
		case ExpressionType.GreaterThan:
			return ExpressionType.LessThanOrEqual;
		case ExpressionType.LessThanOrEqual:
			return ExpressionType.GreaterThan;
		case ExpressionType.GreaterThanOrEqual:
			return ExpressionType.LessThan;
		case ExpressionType.LessThan:
			return ExpressionType.GreaterThanOrEqual;
		case ExpressionType.NotEqual:
			return ExpressionType.Equal;
		case ExpressionType.Equal:
			return ExpressionType.NotEqual;
		default:
			ULS.SendTraceTag(6877267u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot negate expression of type '{0}'", new object[1] { op });
			throw new InvalidOperationException(Resources.GetString("CannotNegateExpression", op));
		}
	}

	private static Expression PushNotDown(Expression e, bool negate)
	{
		if (e is UnaryExpression unaryExpression && null == unaryExpression.Method && ExpressionType.Not == unaryExpression.NodeType)
		{
			return PushNotDown(unaryExpression.Operand, !negate);
		}
		if (e is BinaryExpression { NodeType: var nodeType } binaryExpression)
		{
			switch (nodeType)
			{
			case ExpressionType.And:
			case ExpressionType.AndAlso:
			case ExpressionType.Or:
			case ExpressionType.OrElse:
				if (null == binaryExpression.Method)
				{
					return Expression.MakeBinary(negate ? NegateOp(binaryExpression.NodeType) : binaryExpression.NodeType, PushNotDown(binaryExpression.Left, negate), PushNotDown(binaryExpression.Right, negate));
				}
				break;
			case ExpressionType.Equal:
			case ExpressionType.GreaterThan:
			case ExpressionType.GreaterThanOrEqual:
			case ExpressionType.LessThan:
			case ExpressionType.LessThanOrEqual:
			case ExpressionType.NotEqual:
				if (null == binaryExpression.Method || typeof(DateTime) == binaryExpression.Method.DeclaringType || typeof(string) == binaryExpression.Method.DeclaringType || typeof(Guid) == binaryExpression.Method.DeclaringType)
				{
					if (negate)
					{
						return Expression.MakeBinary(NegateOp(binaryExpression.NodeType), binaryExpression.Left, binaryExpression.Right);
					}
					return e;
				}
				break;
			}
		}
		if (!negate)
		{
			return e;
		}
		return Expression.Not(e);
	}
}
