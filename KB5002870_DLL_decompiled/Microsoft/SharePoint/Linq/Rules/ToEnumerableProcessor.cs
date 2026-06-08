using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Rules;

internal class ToEnumerableProcessor
{
	private struct Context
	{
		public bool ForEnum { get; private set; }

		public Action<Func<bool>> AddAssumption { get; private set; }

		public static Context New(bool forEnum, Action<Func<bool>> addAssumption)
		{
			return new Context
			{
				ForEnum = forEnum,
				AddAssumption = addAssumption
			};
		}

		public Context New(bool forEnum)
		{
			return new Context
			{
				ForEnum = forEnum,
				AddAssumption = AddAssumption
			};
		}
	}

	[Serializable]
	private sealed class CantConvertException : Exception
	{
		public CantConvertException()
		{
		}

		private CantConvertException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}

	private static readonly GuardedRule<Expression, Context, Expression> QueryClosureRule;

	private static readonly GuardedRule<Expression, Context, Expression> QueryPropertyRule;

	private static MethodInfo M_GetList;

	private static readonly Lazy<ConcurrentDictionary<string, IEnumerable<MethodInfo>>> enumerableOpsByName;

	private static readonly Rule<Expression, Context, Expression> DefaultRule;

	private static readonly Rule<Expression, Context, Expression> ToEnumerableRule;

	public static Expression Process(Expression e, ref List<Func<bool>> assumptions)
	{
		List<Func<bool>> _assumptions = assumptions;
		try
		{
			return ToEnumerableRule.Apply(e, Context.New(forEnum: true, delegate(Func<bool> assumption)
			{
				if (_assumptions == null)
				{
					_assumptions = new List<Func<bool>>();
				}
				_assumptions.Add(assumption);
			}));
		}
		finally
		{
			assumptions = _assumptions;
		}
	}

	private static EntityList<T> GetList<T>(DataContext dc, string listName)
	{
		return dc.GetList<T>(listName);
	}

	private static bool IsMatchingEnumerableType(Type qtype, Type etype)
	{
		if (qtype == etype)
		{
			return true;
		}
		if (Util.IsExpression(qtype))
		{
			return qtype.GetGenericArguments()[0] == etype;
		}
		if (Util.IsIQueryable(qtype))
		{
			if (Util.IsIEnumerable(etype))
			{
				return qtype.GetGenericArguments()[0] == etype.GetGenericArguments()[0];
			}
			return false;
		}
		if (qtype == typeof(IQueryable))
		{
			return etype == typeof(IEnumerable);
		}
		return false;
	}

	private static IEnumerable<MethodInfo> BuildEnumerableMethodInfosFromOpName(string name)
	{
		return typeof(Enumerable).GetMember(name, MemberTypes.Method, BindingFlags.Static | BindingFlags.Public).Cast<MethodInfo>().ToArray();
	}

	private static MethodInfo GetEnumerableOperator(MethodInfo qm)
	{
		MethodInfo methodInfo = OpUtil.GetOperator(qm);
		if (null == methodInfo)
		{
			return qm;
		}
		IEnumerable<MethodInfo> orAdd = enumerableOpsByName.Value.GetOrAdd(methodInfo.Name, BuildEnumerableMethodInfosFromOpName);
		foreach (MethodInfo item in orAdd)
		{
			if (methodInfo.GetParameters().Length != item.GetParameters().Length)
			{
				continue;
			}
			MethodInfo methodInfo2;
			if (!methodInfo.IsGenericMethodDefinition)
			{
				if (item.IsGenericMethodDefinition)
				{
					continue;
				}
				methodInfo2 = item;
			}
			else
			{
				if (!item.IsGenericMethodDefinition || methodInfo.GetGenericArguments().Length != item.GetGenericArguments().Length)
				{
					continue;
				}
				methodInfo2 = item.MakeGenericMethod(qm.GetGenericArguments());
			}
			if (IsMatchingEnumerableType(qm.ReturnType, methodInfo2.ReturnType) && !qm.GetParameters().Splice(methodInfo2.GetParameters()).Any((Util.Pair<ParameterInfo, ParameterInfo> p) => !IsMatchingEnumerableType(p.First.ParameterType, p.Second.ParameterType)))
			{
				return methodInfo2;
			}
		}
		return qm;
	}

	private static Expression ConvertMethod(MethodCallExpression mce, Context ctx)
	{
		MethodInfo methodInfo = mce.Method;
		if (ctx.ForEnum || !Util.IsIQueryable(mce.Type))
		{
			methodInfo = GetEnumerableOperator(methodInfo);
		}
		try
		{
			Expression[] arguments = (from p in methodInfo.GetParameters().Splice(mce.Arguments)
				select ConvertMethodArgument(p.First.ParameterType, p.Second, ctx)).ToArray();
			return Expression.Call(methodInfo.IsStatic ? null : ConvertMethodArgument(methodInfo.DeclaringType, mce.Object, ctx), methodInfo, arguments);
		}
		catch (CantConvertException)
		{
			return mce;
		}
	}

	private static Expression ConvertMethodArgument(Type paramType, Expression arg, Context ctx)
	{
		if (Util.IsIQueryable(paramType) || paramType == typeof(IQueryable))
		{
			return ToEnumerableRule.Apply(arg, ctx.New(forEnum: false));
		}
		if (Util.IsIEnumerable(paramType) || paramType == typeof(IEnumerable))
		{
			return ToEnumerableRule.Apply(arg, ctx.New(forEnum: true));
		}
		if (paramType.IsAssignableFrom(arg.Type))
		{
			return ToEnumerableRule.Apply(arg, ctx.New(forEnum: false));
		}
		if (Util.IsFunc(paramType) && arg.NodeType == ExpressionType.Quote)
		{
			return ToEnumerableRule.Apply(((UnaryExpression)arg).Operand, ctx.New(forEnum: false));
		}
		ULS.SendTraceTag(6877269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot convert method argument for type '{0}'", new object[1] { paramType.FullName });
		throw new CantConvertException();
	}

	static ToEnumerableProcessor()
	{
		QueryClosureRule = new GuardedRule<MemberExpression, Expression, Context, Expression>((MemberExpression me, Context ctx) => ctx.ForEnum && Util.IsClosureVariableRef(me) && Util.IsIEnumerable(me.Type), delegate(MemberExpression me, Context ctx)
		{
			Func<bool> assumption;
			object closureVariableRefValue = Util.GetClosureVariableRefValue(me, out assumption);
			if (!(closureVariableRefValue is IQueryable queryable) || !(queryable.Provider is SPLinqProvider))
			{
				return DefaultRule.Apply(me, ctx);
			}
			ctx.AddAssumption(assumption);
			return ToEnumerableRule.Apply(queryable.Expression, ctx);
		});
		QueryPropertyRule = new GuardedRule<MemberExpression, Expression, Context, Expression>((MemberExpression me, Context ctx) => ctx.ForEnum && Util.IsClosureVariableRef(me.Expression as MemberExpression) && typeof(DataContext).IsAssignableFrom(me.Expression.Type) && Util.IsListProperty(me.Member as PropertyInfo) && Util.IsIEnumerable(me.Type), delegate(MemberExpression me, Context ctx)
		{
			Func<bool> assumption;
			DataContext dataContext = Util.GetClosureVariableRefValue(me.Expression as MemberExpression, out assumption) as DataContext;
			PropertyInfo propertyInfo = me.Member as PropertyInfo;
			Util.IsListProperty(propertyInfo, out var listName);
			IQueryable queryable = M_GetList.MakeGenericMethod(propertyInfo.PropertyType.GetGenericArguments()[0]).Invoke(null, new object[2] { dataContext, listName }) as IQueryable;
			return ToEnumerableRule.Apply(queryable.Expression, ctx);
		});
		M_GetList = OpUtil.GetMethodOperator(() => GetList<int>(null, null));
		enumerableOpsByName = new Lazy<ConcurrentDictionary<string, IEnumerable<MethodInfo>>>(LazyThreadSafetyMode.PublicationOnly);
		DefaultRule = new ChildRule<Expression, Context>(ExpressionTreeRewriter.Singleton, (Expression e, Context ctx) => ToEnumerableRule.Apply(e, ctx.New(forEnum: false)));
		ToEnumerableRule = new SwitchRule<Expression, Context, Expression>(new GuardedRule<UnaryExpression, Expression, Context, Expression>((UnaryExpression ue, Context ctx) => ue.NodeType == ExpressionType.Quote, (UnaryExpression ue, Context ctx) => ue), QueryClosureRule, QueryPropertyRule, new GuardedRule<MethodCallExpression, Expression, Context, Expression>((MethodCallExpression mce, Context ctx) => ctx.ForEnum && OpUtil.IsOperator(mce.Method, OpUtil.Q_AsQueryable), (MethodCallExpression mce, Context ctx) => ToEnumerableRule.Apply(mce.Arguments[0], ctx)), new GuardedRule<MethodCallExpression, Expression, Context, Expression>((MethodCallExpression mce, Context ctx) => ConvertMethod(mce, ctx)), DefaultRule);
	}
}
