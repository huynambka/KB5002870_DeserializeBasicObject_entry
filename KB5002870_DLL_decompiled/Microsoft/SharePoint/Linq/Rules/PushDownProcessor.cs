using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq.Rules;

internal class PushDownProcessor
{
	private class Context
	{
		public Dictionary<KeyValuePair<Expression, Context>, Expression> ResultCache { get; private set; }

		public Dictionary<Expression, QueryableOp> OpCache { get; private set; }

		public bool ParentIsThenBy { get; set; }

		public Context()
		{
			ResultCache = new Dictionary<KeyValuePair<Expression, Context>, Expression>();
			OpCache = new Dictionary<Expression, QueryableOp>();
		}

		private Context(Context ctx, bool parentIsThenBy)
		{
			ResultCache = ctx.ResultCache;
			OpCache = ctx.OpCache;
			ParentIsThenBy = parentIsThenBy;
		}

		public override bool Equals(object obj)
		{
			return ((Context)obj).ParentIsThenBy == ParentIsThenBy;
		}

		public override int GetHashCode()
		{
			return Convert.ToInt32(ParentIsThenBy);
		}

		public Context NewContext(bool parentIsThenBy)
		{
			if (parentIsThenBy == ParentIsThenBy)
			{
				return this;
			}
			return new Context(this, parentIsThenBy);
		}
	}

	private abstract class QueryableOp
	{
		public MethodCallExpression OriginalExpression { get; private set; }

		public virtual Expression Process(Context ctx)
		{
			return OriginalExpression;
		}

		public QueryableOp(MethodCallExpression originalExpression)
		{
			OriginalExpression = originalExpression;
		}

		protected static bool TryRewriteQuery(SPDataQuery oldQuery, IEnumerable<FieldRef> selectFields, IEnumerable<FieldRef> fieldsNotPushedDown, IEnumerable<SPDataOrderBy> orderBys, uint rowLimit, out SPDataQuery newQuery)
		{
			newQuery = null;
			bool flag = selectFields != null && Util.AreValuesDifferent(oldQuery.SelectFields, selectFields, ignoreOrder: true, FieldRef.Comparer);
			bool flag2 = !IsSubSet(oldQuery.FieldsNotPushDown, fieldsNotPushedDown, FieldRef.Comparer);
			bool flag3 = orderBys != null && Util.AreValuesDifferent(oldQuery.OrderBys, orderBys, ignoreOrder: false, SPDataOrderBy.Comparer);
			bool flag4 = rowLimit < oldQuery.RowLimit;
			if (!flag && !flag2 && !flag3 && !flag4)
			{
				return false;
			}
			newQuery = new SPDataQuery(oldQuery);
			if (flag)
			{
				newQuery.ReplaceSelectFields(selectFields);
			}
			if (flag2)
			{
				newQuery.MergeFieldsNotPushedDown(fieldsNotPushedDown);
			}
			if (flag3)
			{
				newQuery.MergeOrderBys(orderBys);
			}
			if (flag4)
			{
				newQuery.RowLimit = rowLimit;
			}
			return true;
		}

		private static bool IsSubSet<TElement>(IEnumerable<TElement> firstSet, IEnumerable<TElement> secondSet, IEqualityComparer<TElement> comparer)
		{
			if (secondSet == null || secondSet.Count() == 0)
			{
				return true;
			}
			if (firstSet == null || firstSet.Count() == 0)
			{
				return false;
			}
			return secondSet.All((TElement pf) => firstSet.Contains(pf, (comparer != null) ? comparer : EqualityComparer<TElement>.Default));
		}
	}

	private abstract class PathOp : QueryableOp
	{
		public Expression Source => base.OriginalExpression.Arguments[0];

		public virtual Type TSource => base.OriginalExpression.Method.GetGenericArguments()[0];

		public PathOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public QueryableOp FindSource(Context ctx, Func<PathOp, bool> skip)
		{
			Expression source = Source;
			PathOp pathOp;
			while (true)
			{
				QueryableOp queryableOp = OpFromExpr(source, ctx);
				if (queryableOp == null)
				{
					return null;
				}
				pathOp = queryableOp as PathOp;
				if (pathOp == null)
				{
					return queryableOp;
				}
				if (!skip(pathOp))
				{
					break;
				}
				source = pathOp.Source;
			}
			return pathOp;
		}

		public Expression PushBackOverSource(Context ctx, QueryableOp oldSource, Expression newSource)
		{
			List<PathOp> list = null;
			Expression source = Source;
			QueryableOp queryableOp;
			while (true)
			{
				queryableOp = OpFromExpr(source, ctx);
				if (queryableOp == null)
				{
					ULS.SendTraceTag(6877252u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation occured in PushBackOverSource");
					throw new InvalidOperationException();
				}
				if (queryableOp == oldSource)
				{
					source = newSource;
					if (list != null)
					{
						for (int num = list.Count - 1; num >= 0; num--)
						{
							source = list[num].SetSource(source);
						}
					}
					return source;
				}
				if (!(queryableOp is PathOp pathOp))
				{
					break;
				}
				if (list == null)
				{
					list = new List<PathOp>();
				}
				list.Add(pathOp);
				source = pathOp.Source;
			}
			ULS.SendTraceTag(6877253u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation, object is not of type PathOp, type is '{0}'", new object[1] { (queryableOp == null) ? "null" : queryableOp.GetType().FullName });
			throw new InvalidOperationException();
		}

		public MethodCallExpression SetSource(Expression newSource)
		{
			List<Expression> list = new List<Expression>();
			list.Add(newSource);
			list.AddRange(base.OriginalExpression.Arguments.Skip(1));
			return Expression.Call(base.OriginalExpression.Method, list.ToArray());
		}
	}

	private sealed class GetSPDataListItemsOp : QueryableOp
	{
		public DataContext dataContext;

		private SPDataList list;

		private SPDataQuery query;

		private ReadOnlyCollection<Expression> arguments;

		public DataContext DataContext
		{
			get
			{
				if (dataContext == null)
				{
					dataContext = (DataContext)((ConstantExpression)base.OriginalExpression.Arguments[0]).Value;
				}
				return dataContext;
			}
		}

		public SPDataList List
		{
			get
			{
				if (list == null)
				{
					list = (SPDataList)((ConstantExpression)base.OriginalExpression.Arguments[1]).Value;
				}
				return list;
			}
		}

		public SPDataQuery Query
		{
			get
			{
				if (query == null)
				{
					query = (SPDataQuery)((ConstantExpression)base.OriginalExpression.Arguments[2]).Value;
				}
				return query;
			}
		}

		public ReadOnlyCollection<Expression> Arguments
		{
			get
			{
				if (arguments == null)
				{
					arguments = ((NewArrayExpression)base.OriginalExpression.Arguments[3]).Expressions;
				}
				return arguments;
			}
		}

		public GetSPDataListItemsOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}
	}

	private sealed class OfTypeOp : PathOp
	{
		public override Type TSource
		{
			get
			{
				ULS.SendTraceTag(6877254u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
				throw new InvalidOperationException();
			}
		}

		public Type TResult => base.OriginalExpression.Method.GetGenericArguments()[0];

		public OfTypeOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public override Expression Process(Context ctx)
		{
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (!(queryableOp is SelectWithInfoOp selectWithInfoOp))
			{
				return base.OriginalExpression;
			}
			if (selectWithInfoOp.TSource != typeof(SPListItem))
			{
				return base.OriginalExpression;
			}
			ParameterExpression parameterExpression = Expression.Parameter(selectWithInfoOp.TResult, "i");
			ParameterExpression parameterExpression2 = Expression.Parameter(selectWithInfoOp.TResult, "i");
			return Expression.Call(OpUtil.E_Select.MakeGenericMethod(selectWithInfoOp.TResult, TResult), Expression.Call(OpUtil.E_Where.MakeGenericMethod(selectWithInfoOp.TResult), base.Source, Expression.Lambda(Expression.TypeIs(parameterExpression2, TResult), parameterExpression2)), Expression.Lambda(Expression.Convert(parameterExpression, TResult), parameterExpression));
		}
	}

	private sealed class SelectWithInfoOp : PathOp
	{
		public Type TResult => base.OriginalExpression.Method.GetGenericArguments()[1];

		public Expression Selector => base.OriginalExpression.Arguments[1];

		public SelectMappingInfo SelectMappingInfo { get; private set; }

		public SelectWithInfoOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
			if (originalExpression.IsSelectWithInfoExpression())
			{
				SelectMappingInfo = (SelectMappingInfo)((ConstantExpression)originalExpression.Arguments[2]).Value;
				return;
			}
			if (originalExpression.IsSelectExpression())
			{
				if (Selector is LambdaExpression selector)
				{
					SelectMappingInfo = new SelectMappingInfo(selector);
				}
				return;
			}
			ULS.SendTraceTag(6877255u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
			throw new InvalidOperationException();
		}

		public override Expression Process(Context ctx)
		{
			Expression expression = PushBackSelect(ctx);
			if (expression != null)
			{
				return expression;
			}
			Expression expression2 = PushDownSelect(ctx);
			if (expression2 != null)
			{
				return expression2;
			}
			return base.OriginalExpression;
		}

		private Expression PushDownSelect(Context ctx)
		{
			if (!(Selector is LambdaExpression))
			{
				return null;
			}
			if (!(FindSource(ctx, (PathOp pathOp) => !(pathOp is SelectWithInfoOp)) is GetSPDataListItemsOp getSPDataListItemsOp))
			{
				return null;
			}
			IEnumerable<FieldRef> distinctMappedFields = SelectMappingInfo.GetDistinctMappedFields();
			if (!QueryableOp.TryRewriteQuery(getSPDataListItemsOp.Query, distinctMappedFields, null, null, 2147483647u, out var newQuery))
			{
				return null;
			}
			Expression newSource = SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery, getSPDataListItemsOp.Arguments);
			Expression source = PushBackOverSource(ctx, getSPDataListItemsOp, newSource);
			return SetSource(source);
		}

		private Expression PushBackSelect(Context ctx)
		{
			if (!(Selector is LambdaExpression afterExpr))
			{
				return null;
			}
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return null;
			}
			if (!(queryableOp is SelectWithInfoOp selectWithInfoOp))
			{
				return null;
			}
			if (selectWithInfoOp.SelectMappingInfo == null)
			{
				return null;
			}
			LambdaExpression lambdaExpression = selectWithInfoOp.SelectMappingInfo.PushBackLambdaExpression(afterExpr);
			if (lambdaExpression != null)
			{
				SelectMappingInfo selMapInfo = new SelectMappingInfo(lambdaExpression);
				return SPQueryable.MakeSelectWithInfo(selectWithInfoOp.TSource, TResult, selectWithInfoOp.Source, lambdaExpression, selMapInfo);
			}
			return null;
		}
	}

	private sealed class ContainsOp : PathOp
	{
		private Expression Item => base.OriginalExpression.Arguments[1];

		public ContainsOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public override Expression Process(Context ctx)
		{
			if (!(FindSource(ctx, (PathOp pathOp) => true) is GetSPDataListItemsOp getSPDataListItemsOp))
			{
				return base.OriginalExpression;
			}
			SPItemMappingInfo itemMappingInfo = getSPDataListItemsOp.DataContext.GetItemMappingInfo(Item.Type, getSPDataListItemsOp.List.Name);
			if (itemMappingInfo == null || itemMappingInfo.IdPropertyMap == null)
			{
				return base.OriginalExpression;
			}
			ParameterExpression parameterExpression = Expression.Parameter(Item.Type, "i");
			return Expression.Call(OpUtil.E_Any.MakeGenericMethod(Item.Type), Expression.Call(OpUtil.E_Where.MakeGenericMethod(Item.Type), base.Source, Expression.Lambda(Expression.Equal(Expression.MakeMemberAccess(parameterExpression, itemMappingInfo.IdPropertyMap.Member), Expression.MakeMemberAccess(Item, itemMappingInfo.IdPropertyMap.Member)), parameterExpression)));
		}
	}

	private sealed class CountOp : PathOp
	{
		public CountOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				return Expression.Call(OpUtil.E_Count.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source);
			}
			if (queryableOp is OrderByOp orderByOp)
			{
				return Expression.Call(OpUtil.E_Count.MakeGenericMethod(orderByOp.TSource), orderByOp.Source);
			}
			if (queryableOp is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				return SPQueryable.MakeCountSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, getSPDataListItemsOp.Arguments);
			}
			return base.OriginalExpression;
		}
	}

	private sealed class LongCountOp : PathOp
	{
		public LongCountOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				return Expression.Call(OpUtil.E_LongCount.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source);
			}
			if (queryableOp is OrderByOp orderByOp)
			{
				return Expression.Call(OpUtil.E_LongCount.MakeGenericMethod(orderByOp.TSource), orderByOp.Source);
			}
			if (queryableOp is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				return Expression.Convert(SPQueryable.MakeCountSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, getSPDataListItemsOp.Arguments), typeof(long));
			}
			return base.OriginalExpression;
		}
	}

	private sealed class SkipOp : PathOp
	{
		private Expression Count => base.OriginalExpression.Arguments[1];

		public SkipOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				Expression source = Expression.Call(OpUtil.E_Skip.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source, Count);
				return selectWithInfoOp.SetSource(source);
			}
			if (queryableOp is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				return SPQueryable.MakeSkipSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, Count, getSPDataListItemsOp.Arguments);
			}
			return base.OriginalExpression;
		}
	}

	private sealed class TakeOp : PathOp
	{
		private Expression Count => base.OriginalExpression.Arguments[1];

		public TakeOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				Expression source = Expression.Call(OpUtil.E_Take.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source, Count);
				return selectWithInfoOp.SetSource(source);
			}
			if (queryableOp is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				if (Count is ConstantExpression constantExpression && constantExpression.Value is int)
				{
					int num = (int)constantExpression.Value;
					if (num < 0)
					{
						num = 0;
					}
					if (QueryableOp.TryRewriteQuery(getSPDataListItemsOp.Query, null, null, null, (uint)num, out var newQuery))
					{
						return SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery, getSPDataListItemsOp.Arguments);
					}
					return getSPDataListItemsOp.OriginalExpression;
				}
				return SPQueryable.MakeTakeSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, Count, getSPDataListItemsOp.Arguments);
			}
			return base.OriginalExpression;
		}
	}

	private sealed class SkipWhileOp : PathOp
	{
		public Expression Predicate => base.OriginalExpression.Arguments[1];

		public SkipWhileOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			if (!(Predicate is LambdaExpression lambdaExpression))
			{
				return base.OriginalExpression;
			}
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				if (selectWithInfoOp.SelectMappingInfo == null)
				{
					return base.OriginalExpression;
				}
				LambdaExpression lambdaExpression2 = selectWithInfoOp.SelectMappingInfo.PushBackLambdaExpression(lambdaExpression);
				if (lambdaExpression2 != null)
				{
					Expression source = Expression.Call(OpUtil.E_SkipWhile.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source, lambdaExpression2);
					return selectWithInfoOp.SetSource(source);
				}
				return base.OriginalExpression;
			}
			if (FindSource(ctx, (PathOp pathOp) => !(pathOp is SelectWithInfoOp)) is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				ParameterExpression parameterExpression = Util.GetParameterExpression(lambdaExpression);
				IEnumerable<FieldRef> distinctMappedFields = Util.GetDistinctMappedFields(lambdaExpression, parameterExpression);
				if (QueryableOp.TryRewriteQuery(getSPDataListItemsOp.Query, null, distinctMappedFields, null, 2147483647u, out var newQuery))
				{
					Expression newSource = SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery, getSPDataListItemsOp.Arguments);
					Expression source2 = PushBackOverSource(ctx, getSPDataListItemsOp, newSource);
					return SetSource(source2);
				}
				return base.OriginalExpression;
			}
			return base.OriginalExpression;
		}
	}

	private sealed class TakeWhileOp : PathOp
	{
		public Expression Predicate => base.OriginalExpression.Arguments[1];

		public TakeWhileOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			if (!(Predicate is LambdaExpression lambdaExpression))
			{
				return base.OriginalExpression;
			}
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				if (selectWithInfoOp.SelectMappingInfo == null)
				{
					return base.OriginalExpression;
				}
				LambdaExpression lambdaExpression2 = selectWithInfoOp.SelectMappingInfo.PushBackLambdaExpression(lambdaExpression);
				if (lambdaExpression2 != null)
				{
					Expression source = Expression.Call(OpUtil.E_TakeWhile.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source, lambdaExpression2);
					return selectWithInfoOp.SetSource(source);
				}
				return base.OriginalExpression;
			}
			if (FindSource(ctx, (PathOp pathOp) => !(pathOp is SelectWithInfoOp)) is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				ParameterExpression parameterExpression = Util.GetParameterExpression(lambdaExpression);
				IEnumerable<FieldRef> distinctMappedFields = Util.GetDistinctMappedFields(lambdaExpression, parameterExpression);
				if (QueryableOp.TryRewriteQuery(getSPDataListItemsOp.Query, null, distinctMappedFields, null, 2147483647u, out var newQuery))
				{
					Expression newSource = SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery, getSPDataListItemsOp.Arguments);
					Expression source2 = PushBackOverSource(ctx, getSPDataListItemsOp, newSource);
					return SetSource(source2);
				}
				return base.OriginalExpression;
			}
			return base.OriginalExpression;
		}
	}

	private sealed class ElementAtOp : PathOp
	{
		public ElementAtOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				QueryableOp queryableOp2 = OpFromExpr(selectWithInfoOp.Source, ctx);
				if (queryableOp2 == null)
				{
					return base.OriginalExpression;
				}
				List<Expression> list = new List<Expression>();
				list.Add(selectWithInfoOp.Source);
				if (base.OriginalExpression.Arguments.Count > 1)
				{
					list.Add(base.OriginalExpression.Arguments[1]);
				}
				Expression source = SPQueryable.MakeGetElementAsEnumerable(selectWithInfoOp.TSource, Expression.Call(base.OriginalExpression.Method.GetGenericMethodDefinition().MakeGenericMethod(selectWithInfoOp.TSource), list.ToArray()));
				Expression arg = selectWithInfoOp.SetSource(source);
				return Expression.Call(OpUtil.E_FirstOrDefault.MakeGenericMethod(selectWithInfoOp.TResult), arg);
			}
			if (queryableOp is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				if (base.OriginalExpression.IsElementAtExpression())
				{
					return SPQueryable.MakeElementAtSPDataListItem(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, base.OriginalExpression.Arguments[1], throwExceptionOnDefault: true, getSPDataListItemsOp.Arguments);
				}
				if (base.OriginalExpression.IsElementAtOrDefaultExpression())
				{
					return SPQueryable.MakeElementAtSPDataListItem(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, base.OriginalExpression.Arguments[1], throwExceptionOnDefault: false, getSPDataListItemsOp.Arguments);
				}
				if (base.OriginalExpression.IsLastExpression())
				{
					return SPQueryable.MakeLastSPDataListItem(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, throwExceptionOnDefault: true, getSPDataListItemsOp.Arguments);
				}
				if (base.OriginalExpression.IsLastOrDefaultExpression())
				{
					return SPQueryable.MakeLastSPDataListItem(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, throwExceptionOnDefault: false, getSPDataListItemsOp.Arguments);
				}
				if (base.OriginalExpression.IsFirstExpression())
				{
					return SPQueryable.MakeElementAtSPDataListItem(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, Expression.Constant(0, typeof(int)), throwExceptionOnDefault: true, getSPDataListItemsOp.Arguments);
				}
				if (base.OriginalExpression.IsFirstOrDefaultExpression())
				{
					return SPQueryable.MakeElementAtSPDataListItem(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, Expression.Constant(0, typeof(int)), throwExceptionOnDefault: false, getSPDataListItemsOp.Arguments);
				}
				ULS.SendTraceTag(6877256u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
				throw new InvalidOperationException();
			}
			return base.OriginalExpression;
		}
	}

	private sealed class AnyOp : PathOp
	{
		public AnyOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			QueryableOp queryableOp = OpFromExpr(base.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				return Expression.Call(OpUtil.E_Any.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source);
			}
			if (queryableOp is OrderByOp orderByOp)
			{
				return Expression.Call(OpUtil.E_Any.MakeGenericMethod(orderByOp.TSource), orderByOp.Source);
			}
			if (queryableOp is GetSPDataListItemsOp getSPDataListItemsOp)
			{
				return SPQueryable.MakeAnySPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, getSPDataListItemsOp.Query, getSPDataListItemsOp.Arguments);
			}
			return base.OriginalExpression;
		}
	}

	private sealed class WhereOp : PathOp
	{
		public Expression Predicate => base.OriginalExpression.Arguments[1];

		public WhereOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			Expression expression = PushBackWhere(ctx);
			if (expression != null)
			{
				return expression;
			}
			Expression expression2 = PushDownWhere(ctx);
			if (expression2 != null)
			{
				return expression2;
			}
			return base.OriginalExpression;
		}

		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private Expression PushDownWhere(Context ctx)
		{
			if (!(Predicate is LambdaExpression lambdaExpression))
			{
				return null;
			}
			if (!(FindSource(ctx, (PathOp pathOp) => pathOp is OrderByOp || pathOp is WhereOp) is GetSPDataListItemsOp getSPDataListItemsOp))
			{
				return null;
			}
			ParameterExpression parameterExpression = Util.GetParameterExpression(lambdaExpression);
			SplitCamlPredProcessor.Result result = SplitCamlPredProcessor.Process(lambdaExpression.Body, parameterExpression);
			IEnumerable<FieldRef> fieldsNotPushedDown = ((result.LinqPred == null) ? null : Util.GetDistinctMappedFields(result.LinqPred, parameterExpression));
			if (!QueryableOp.TryRewriteQuery(getSPDataListItemsOp.Query, null, fieldsNotPushedDown, null, 2147483647u, out var newQuery))
			{
				if (result.CamlPred == null && result.Folder == null)
				{
					return null;
				}
				newQuery = new SPDataQuery(getSPDataListItemsOp.Query);
			}
			IEnumerable<Expression> enumerable = getSPDataListItemsOp.Arguments;
			if (enumerable == null)
			{
				enumerable = Enumerable.Empty<Expression>();
			}
			if (result.CamlParameters != null)
			{
				List<Expression> list = new List<Expression>(enumerable);
				for (SplitCamlPredProcessor.Parameters parameters = result.CamlParameters; parameters != null; parameters = parameters.Next)
				{
					parameters.Param.Index = list.Count;
					list.Add(parameters.Value);
				}
				enumerable = list;
			}
			if (result.CamlPred != null)
			{
				newQuery.MergeWhere(result.CamlPred);
			}
			if (result.Folder != null)
			{
				newQuery.Scope = new SPDataFolderScope
				{
					FolderUrl = result.Folder,
					Recursive = false,
					FromScopeToFolder = false
				};
			}
			Expression newSource = SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery, enumerable);
			Expression expression = PushBackOverSource(ctx, getSPDataListItemsOp, newSource);
			if (result.LinqPred != null)
			{
				return Expression.Call(OpUtil.E_Where.MakeGenericMethod(TSource), expression, Expression.Lambda(result.LinqPred, parameterExpression));
			}
			return expression;
		}

		private Expression PushBackWhere(Context ctx)
		{
			if (!(Predicate is LambdaExpression afterExpr))
			{
				return null;
			}
			if (!(FindSource(ctx, (PathOp pathOp) => pathOp is OrderByOp || pathOp is WhereOp) is SelectWithInfoOp selectWithInfoOp))
			{
				return null;
			}
			if (selectWithInfoOp.SelectMappingInfo == null)
			{
				return null;
			}
			Expression expression = selectWithInfoOp.SelectMappingInfo.PushBackLambdaExpression(afterExpr);
			if (expression != null)
			{
				Expression source = Expression.Call(OpUtil.E_Where.MakeGenericMethod(selectWithInfoOp.TSource), selectWithInfoOp.Source, expression);
				Expression newSource = selectWithInfoOp.SetSource(source);
				return PushBackOverSource(ctx, selectWithInfoOp, newSource);
			}
			return null;
		}
	}

	private sealed class OrderByOp : PathOp
	{
		public bool Descending { get; set; }

		public Expression Selector => base.OriginalExpression.Arguments[1];

		public OrderByOp(MethodCallExpression originalExpression, bool descending)
			: this(originalExpression)
		{
			Descending = descending;
		}

		public OrderByOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			if (ctx.ParentIsThenBy)
			{
				return base.OriginalExpression;
			}
			List<KeyValuePair<OrderByOp, LambdaExpression>> orderByOps = GetOrderByOps(ctx);
			if (orderByOps == null)
			{
				return base.OriginalExpression;
			}
			QueryableOp queryableOp = OpFromExpr(orderByOps[0].Key.Source, ctx);
			if (queryableOp == null)
			{
				return base.OriginalExpression;
			}
			if (queryableOp is SelectWithInfoOp selectWithInfoOp)
			{
				if (selectWithInfoOp.SelectMappingInfo == null)
				{
					return base.OriginalExpression;
				}
				Expression expression = PushBackOrderBy(orderByOps, selectWithInfoOp);
				if (expression == null)
				{
					return base.OriginalExpression;
				}
				return expression;
			}
			GetSPDataListItemsOp getSPDataListItemsOp = queryableOp as GetSPDataListItemsOp;
			if (getSPDataListItemsOp != null)
			{
				List<SPDataOrderBy> orderBys = GetOrderBys(orderByOps);
				if (orderBys != null)
				{
					if (QueryableOp.TryRewriteQuery(getSPDataListItemsOp.Query, null, null, orderBys, 2147483647u, out var newQuery))
					{
						return SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery, getSPDataListItemsOp.Arguments);
					}
					return getSPDataListItemsOp.OriginalExpression;
				}
			}
			if (getSPDataListItemsOp == null)
			{
				getSPDataListItemsOp = FindSource(ctx, (PathOp pathOp) => !(pathOp is SelectWithInfoOp)) as GetSPDataListItemsOp;
			}
			if (getSPDataListItemsOp != null)
			{
				IEnumerable<FieldRef> enumerable = Enumerable.Empty<FieldRef>();
				for (int num = 0; num < orderByOps.Count; num++)
				{
					ParameterExpression parameterExpression = Util.GetParameterExpression(orderByOps[num].Value);
					enumerable = enumerable.Union(Util.GetDistinctMappedFields(orderByOps[num].Value, parameterExpression));
				}
				enumerable = enumerable.Distinct(FieldRef.Comparer);
				if (QueryableOp.TryRewriteQuery(getSPDataListItemsOp.Query, null, enumerable, null, 2147483647u, out var newQuery2))
				{
					Expression newSource = SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery2, getSPDataListItemsOp.Arguments);
					Expression source = PushBackOverSource(ctx, getSPDataListItemsOp, newSource);
					return SetSource(source);
				}
			}
			return base.OriginalExpression;
		}

		private static List<SPDataOrderBy> GetOrderBys(List<KeyValuePair<OrderByOp, LambdaExpression>> orderByOps)
		{
			List<SPDataOrderBy> list = null;
			for (int i = 0; i < orderByOps.Count; i++)
			{
				ParameterExpression parameterExpression = Util.GetParameterExpression(orderByOps[i].Value);
				if (!Util.TryGetDataBindingFromExpression(orderByOps[i].Value.Body, parameterExpression, out var pm, out var _, out var _, out var joinPath))
				{
					return null;
				}
				if (SPDataFieldType.MultiChoice == pm.FieldType || PropertyMapType.Association == pm.PropertyMapType || PropertyMapType.LookupList == pm.PropertyMapType || pm.IsLookupId)
				{
					return null;
				}
				if (list == null)
				{
					list = new List<SPDataOrderBy>();
				}
				list.Add(new SPDataOrderBy(pm.ToFieldRef(joinPath), orderByOps[i].Key.Descending));
			}
			return list;
		}

		private List<KeyValuePair<OrderByOp, LambdaExpression>> GetOrderByOps(Context ctx)
		{
			List<KeyValuePair<OrderByOp, LambdaExpression>> list = null;
			OrderByOp orderByOp = this;
			while (true)
			{
				if (orderByOp == null)
				{
					return list;
				}
				if (!(orderByOp.Selector is LambdaExpression value))
				{
					break;
				}
				if (list == null)
				{
					list = new List<KeyValuePair<OrderByOp, LambdaExpression>>();
				}
				list.Insert(0, new KeyValuePair<OrderByOp, LambdaExpression>(orderByOp, value));
				orderByOp = OpFromExpr(orderByOp.Source, ctx) as OrderByOp;
			}
			return null;
		}

		private static Expression PushBackOrderBy(List<KeyValuePair<OrderByOp, LambdaExpression>> orderByOps, SelectWithInfoOp selOp)
		{
			List<Expression> list = new List<Expression>();
			for (int i = 0; i < orderByOps.Count; i++)
			{
				Expression expression = selOp.SelectMappingInfo.PushBackLambdaExpression(orderByOps[i].Value);
				if (expression == null)
				{
					return null;
				}
				list.Add(expression);
			}
			Expression expression2 = selOp.Source;
			for (int j = 0; j < orderByOps.Count; j++)
			{
				expression2 = Expression.Call(orderByOps[j].Key.OriginalExpression.Method.GetGenericMethodDefinition().MakeGenericMethod(selOp.TSource, orderByOps[j].Value.Body.Type), expression2, list[j]);
			}
			return selOp.SetSource(expression2);
		}
	}

	private sealed class JoinOp : QueryableOp
	{
		private class JoinSelectInfo
		{
			public GetSPDataListItemsOp GetDataListItemsOp { get; private set; }

			public SelectMappingInfo SelectMappingInfo { get; private set; }

			public PropertyMap KeyPropertyMap { get; private set; }

			public JoinPath KeyJoinPath { get; private set; }

			public string ListName => GetDataListItemsOp.List.Name;

			public bool HasLookup { get; private set; }

			private JoinSelectInfo(SelectMappingInfo selMapInfo, GetSPDataListItemsOp getDataListItemsOp, PropertyMap keyPropertyMap, JoinPath keyJoinPath)
			{
				SelectMappingInfo = selMapInfo;
				KeyPropertyMap = keyPropertyMap;
				GetDataListItemsOp = getDataListItemsOp;
				if (keyPropertyMap.IsLookupId && !string.IsNullOrEmpty(keyPropertyMap.LookupListName) && !JoinPath.IsValidJoinPath(keyJoinPath))
				{
					KeyJoinPath = new JoinPath(JoinType.LEFT, null, keyPropertyMap.InternalName, keyPropertyMap.LookupListName);
					HasLookup = true;
				}
				else
				{
					KeyJoinPath = keyJoinPath;
					HasLookup = JoinPath.IsValidJoinPath(keyJoinPath);
				}
			}

			public static JoinSelectInfo GetSelectInfoForJoin(SelectWithInfoOp selOp, LambdaExpression joinKeyExpr, GetSPDataListItemsOp getItemsOp)
			{
				LambdaExpression lambdaExpression = selOp.SelectMappingInfo.PushBackLambdaExpression(joinKeyExpr);
				if (lambdaExpression == null)
				{
					return null;
				}
				ParameterExpression parameterExpression = Util.GetParameterExpression(lambdaExpression);
				if (!Util.TryGetDataBindingFromExpression(lambdaExpression.Body, parameterExpression, out var pm, out var _, out var _, out var joinPath))
				{
					return null;
				}
				return new JoinSelectInfo(selOp.SelectMappingInfo, getItemsOp, pm, joinPath);
			}
		}

		private Expression LeftSource => base.OriginalExpression.Arguments[0];

		private Expression RightSource => base.OriginalExpression.Arguments[1];

		private Expression LeftKeySelector => base.OriginalExpression.Arguments[2];

		private Expression RightKeySelector => base.OriginalExpression.Arguments[3];

		private Expression JoinSelector => base.OriginalExpression.Arguments[4];

		public JoinOp(MethodCallExpression originalExpression)
			: base(originalExpression)
		{
		}

		public override Expression Process(Context ctx)
		{
			SelectWithInfoOp selectWithInfoOp = OpFromExpr(LeftSource, ctx) as SelectWithInfoOp;
			SelectWithInfoOp selectWithInfoOp2 = OpFromExpr(RightSource, ctx) as SelectWithInfoOp;
			if (selectWithInfoOp == null || selectWithInfoOp2 == null)
			{
				return base.OriginalExpression;
			}
			LambdaExpression lambdaExpression = selectWithInfoOp.Selector as LambdaExpression;
			LambdaExpression lambdaExpression2 = selectWithInfoOp2.Selector as LambdaExpression;
			if (lambdaExpression == null || lambdaExpression2 == null)
			{
				return base.OriginalExpression;
			}
			GetSPDataListItemsOp getSPDataListItemsOp = OpFromExpr(selectWithInfoOp.Source, ctx) as GetSPDataListItemsOp;
			GetSPDataListItemsOp getSPDataListItemsOp2 = OpFromExpr(selectWithInfoOp2.Source, ctx) as GetSPDataListItemsOp;
			if (getSPDataListItemsOp == null || getSPDataListItemsOp2 == null)
			{
				return base.OriginalExpression;
			}
			if (getSPDataListItemsOp.DataContext != getSPDataListItemsOp2.DataContext)
			{
				return base.OriginalExpression;
			}
			if (int.MaxValue != getSPDataListItemsOp.Query.RowLimit || int.MaxValue != getSPDataListItemsOp2.Query.RowLimit)
			{
				return base.OriginalExpression;
			}
			LambdaExpression lambdaExpression3 = LeftKeySelector as LambdaExpression;
			LambdaExpression lambdaExpression4 = RightKeySelector as LambdaExpression;
			LambdaExpression lambdaExpression5 = JoinSelector as LambdaExpression;
			if (lambdaExpression3 == null || lambdaExpression4 == null || lambdaExpression5 == null)
			{
				return base.OriginalExpression;
			}
			JoinSelectInfo selectInfoForJoin = JoinSelectInfo.GetSelectInfoForJoin(selectWithInfoOp, lambdaExpression3, getSPDataListItemsOp);
			if (selectInfoForJoin == null)
			{
				return base.OriginalExpression;
			}
			JoinSelectInfo selectInfoForJoin2 = JoinSelectInfo.GetSelectInfoForJoin(selectWithInfoOp2, lambdaExpression4, getSPDataListItemsOp2);
			if (selectInfoForJoin2 == null)
			{
				return base.OriginalExpression;
			}
			if (!TryJoinSelectMappingInfo(selectInfoForJoin, selectInfoForJoin2, lambdaExpression5, out var _, out var joinSelectSourceSelMapInfo, out var joinSelectSourceDataQuery, out var joinSelectSelector))
			{
				return base.OriginalExpression;
			}
			LambdaExpression lambdaExpression6 = joinSelectSourceSelMapInfo.PushBackLambdaExpression(joinSelectSelector);
			if (lambdaExpression6 != null)
			{
				SelectMappingInfo selectMappingInfo = new SelectMappingInfo(lambdaExpression6);
				IEnumerable<FieldRef> distinctMappedFields = selectMappingInfo.GetDistinctMappedFields();
				if (!QueryableOp.TryRewriteQuery(joinSelectSourceDataQuery, distinctMappedFields, null, null, 2147483647u, out var newQuery))
				{
					return base.OriginalExpression;
				}
				return SPQueryable.MakeSelectWithInfo(source: (!selectInfoForJoin.HasLookup) ? SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp2.DataContext, getSPDataListItemsOp2.List, newQuery, getSPDataListItemsOp.Arguments.Union(getSPDataListItemsOp2.Arguments)) : SPQueryable.MakeGetSPDataListItems(getSPDataListItemsOp.DataContext, getSPDataListItemsOp.List, newQuery, getSPDataListItemsOp.Arguments.Union(getSPDataListItemsOp2.Arguments)), TSource: typeof(SPListItem), TResult: joinSelectSelector.Body.Type, selector: lambdaExpression6, selMapInfo: selectMappingInfo);
			}
			return base.OriginalExpression;
		}

		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private static bool TryJoinSelectMappingInfo(JoinSelectInfo leftJoinSelInfo, JoinSelectInfo rightJoinSelInfo, LambdaExpression joinSelector, out LambdaExpression joinSelectSourceSelector, out SelectMappingInfo joinSelectSourceSelMapInfo, out SPDataQuery joinSelectSourceDataQuery, out LambdaExpression joinSelectSelector)
		{
			joinSelectSelector = null;
			joinSelectSourceSelector = null;
			joinSelectSourceDataQuery = null;
			joinSelectSourceSelMapInfo = null;
			JoinSelectInfo joinSelectInfo;
			JoinSelectInfo joinSelectInfo2;
			if (leftJoinSelInfo.HasLookup && !rightJoinSelInfo.HasLookup)
			{
				joinSelectInfo = leftJoinSelInfo;
				joinSelectInfo2 = rightJoinSelInfo;
			}
			else
			{
				if (leftJoinSelInfo.HasLookup || !rightJoinSelInfo.HasLookup)
				{
					return false;
				}
				joinSelectInfo = rightJoinSelInfo;
				joinSelectInfo2 = leftJoinSelInfo;
			}
			if (joinSelectInfo.KeyJoinPath.RightListName != joinSelectInfo2.GetDataListItemsOp.List.Name || ("ID" != joinSelectInfo.KeyPropertyMap.InternalName && !joinSelectInfo.KeyPropertyMap.IsLookupId) || "ID" != joinSelectInfo2.KeyPropertyMap.InternalName || joinSelectInfo2.GetDataListItemsOp.Query.Scope != null)
			{
				return false;
			}
			ParameterExpression parameterExpression = Expression.Parameter(typeof(SPListItem), "r");
			JoinPath joinPath = new JoinPath(JoinType.INNER, joinSelectInfo.KeyJoinPath.LeftJoin, joinSelectInfo.KeyJoinPath.LeftFieldName, joinSelectInfo2.ListName);
			Expression expression = leftJoinSelInfo.SelectMappingInfo.RewriteSelector(parameterExpression, leftJoinSelInfo.HasLookup ? null : joinPath);
			Expression expression2 = rightJoinSelInfo.SelectMappingInfo.RewriteSelector(parameterExpression, rightJoinSelInfo.HasLookup ? null : joinPath);
			ParameterExpression parameterExpression2 = joinSelector.Parameters[0];
			ParameterExpression parameterExpression3 = joinSelector.Parameters[1];
			Type type = typeof(Util.Pair<, >).MakeGenericType(parameterExpression2.Type, parameterExpression3.Type);
			ParameterExpression parameterExpression4 = Expression.Parameter(type, "x");
			MemberExpression memberExpression = Expression.Property(parameterExpression4, "First");
			MemberExpression memberExpression2 = Expression.Property(parameterExpression4, "Second");
			joinSelectSourceSelector = Expression.Lambda(Expression.MemberInit(Expression.New(type), Expression.Bind(memberExpression.Member, expression), Expression.Bind(memberExpression2.Member, expression2)), parameterExpression);
			KeyValuePair<Expression, Expression>[] substitutions = new KeyValuePair<Expression, Expression>[2]
			{
				new KeyValuePair<Expression, Expression>(parameterExpression2, memberExpression),
				new KeyValuePair<Expression, Expression>(parameterExpression3, memberExpression2)
			};
			Expression body = SearchAndReplaceProcessor.Process(joinSelector.Body, substitutions);
			joinSelectSelector = Expression.Lambda(body, parameterExpression4);
			joinSelectSourceSelMapInfo = new SelectMappingInfo(joinSelectSourceSelector);
			joinSelectSourceDataQuery = GetJoinedQuery(joinSelectInfo, joinSelectInfo2, joinPath);
			return true;
		}

		private static SPDataQuery GetJoinedQuery(JoinSelectInfo lookupSel, JoinSelectInfo projectedSel, JoinPath joinPath)
		{
			SPDataQuery sPDataQuery = new SPDataQuery();
			sPDataQuery.MergeWhere(lookupSel.GetDataListItemsOp.Query.Where);
			sPDataQuery.MergeWhere(GetProjectedWhere(joinPath, projectedSel.GetDataListItemsOp.Query.Where, lookupSel.GetDataListItemsOp.Arguments.Count()));
			sPDataQuery.MergeOrderBys(GetProjectedOrderBys(joinPath, projectedSel.GetDataListItemsOp.Query.OrderBys));
			sPDataQuery.MergeOrderBys(lookupSel.GetDataListItemsOp.Query.OrderBys);
			sPDataQuery.MergeInnerJoins(lookupSel.GetDataListItemsOp.Query.InnerJoins);
			sPDataQuery.MergeInnerJoins(GetProjectedInnerJoinPaths(joinPath, projectedSel.GetDataListItemsOp.Query.InnerJoins));
			sPDataQuery.MergeFieldsNotPushedDown(lookupSel.GetDataListItemsOp.Query.FieldsNotPushDown);
			sPDataQuery.MergeFieldsNotPushedDown(projectedSel.GetDataListItemsOp.Query.FieldsNotPushDown);
			return sPDataQuery;
		}

		private static SPDataWhere GetProjectedWhere(JoinPath joinPath, SPDataWhere where, int argOffset)
		{
			if (where == null)
			{
				return null;
			}
			if (where is SPDataComparison { Field: var field } sPDataComparison)
			{
				FieldRef field2 = ((!JoinPath.IsValidJoinPath(field.JoinPath)) ? new FieldRef(joinPath, sPDataComparison.Field.InternalName, sPDataComparison.Field.FieldType, sPDataComparison.Field.IsLookupId) : new FieldRef(sPDataComparison.Field.JoinPath.PrependJoinPath(joinPath), sPDataComparison.Field.InternalName, sPDataComparison.Field.FieldType, sPDataComparison.Field.IsLookupId));
				if (sPDataComparison.Value is SPDataParameter sPDataParameter)
				{
					return new SPDataComparison(sPDataComparison.ComparisonOperator, field2, new SPDataParameter
					{
						Index = argOffset + sPDataParameter.Index
					});
				}
				return new SPDataComparison(sPDataComparison.ComparisonOperator, field2, sPDataComparison.Value);
			}
			if (where is SPDataLogicalJoin sPDataLogicalJoin)
			{
				return new SPDataLogicalJoin(sPDataLogicalJoin.LogicalOperator, GetProjectedWhere(joinPath, sPDataLogicalJoin.First, argOffset), GetProjectedWhere(joinPath, sPDataLogicalJoin.Second, argOffset));
			}
			ULS.SendTraceTag(6877257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
			throw new InvalidOperationException();
		}

		private static IEnumerable<SPDataOrderBy> GetProjectedOrderBys(JoinPath joinPath, IEnumerable<SPDataOrderBy> orderBys)
		{
			if (orderBys == null)
			{
				yield break;
			}
			foreach (SPDataOrderBy orderBy in orderBys)
			{
				FieldRef field = ((!JoinPath.IsValidJoinPath(orderBy.Field.JoinPath)) ? new FieldRef(joinPath, orderBy.Field.InternalName, orderBy.Field.FieldType, orderBy.Field.IsLookupId) : new FieldRef(orderBy.Field.JoinPath.PrependJoinPath(joinPath), orderBy.Field.InternalName, orderBy.Field.FieldType, orderBy.Field.IsLookupId));
				yield return new SPDataOrderBy(field, orderBy.Descending);
			}
		}

		private static IEnumerable<JoinPath> GetProjectedInnerJoinPaths(JoinPath joinPath, HashSet<JoinPath> innerJoinPaths)
		{
			yield return joinPath;
			if (innerJoinPaths == null)
			{
				yield break;
			}
			foreach (JoinPath innerJoinPath in innerJoinPaths)
			{
				yield return innerJoinPath.PrependJoinPath(joinPath);
			}
		}
	}

	private static Dictionary<MethodInfo, Func<MethodCallExpression, QueryableOp>> OpFromCallDict;

	private static readonly Rule<Expression, Context, Expression> RecurseRule;

	private static readonly Rule<Expression, Context, Expression> PushDownRule;

	public static Expression Process(Expression e)
	{
		return PushDownRule.Apply(e, new Context());
	}

	static PushDownProcessor()
	{
		OpFromCallDict = new Dictionary<MethodInfo, Func<MethodCallExpression, QueryableOp>>();
		RecurseRule = new ChildRule<Expression, Context>(ExpressionTreeRewriter.Singleton, (Expression e, Context ctx) => (e != null) ? PushDownRule.Apply(e, ctx) : null);
		PushDownRule = new CacheRule<Expression, Context, Expression>((Context ctx) => ctx.ResultCache, new RewriteRule<Expression, Context>(new GuardedRule<Expression, Context, Expression>((Expression e, Context ctx) => true, delegate(Expression e, Context ctx)
		{
			MethodCallExpression methodCallExpression = e as MethodCallExpression;
			return RecurseRule.Apply(e, ctx.NewContext(methodCallExpression != null && (methodCallExpression.IsThenByExpression() || methodCallExpression.IsThenByDescendingExpression())));
		}), new GuardedRule<MemberExpression, Expression, Context, Expression>((MemberExpression e, Context ctx) => e.Expression != null && (e.Expression is MemberInitExpression || e.Expression is NewExpression), (MemberExpression e, Context ctx) => SimplifyMemberExpression(e)), new GuardedRule<MethodCallExpression, Expression, Context, Expression>((MethodCallExpression e, Context ctx) => DataServiceUtil.DataServiceEnabled && e.IsLateBoundMethodCallExpression(), (MethodCallExpression e, Context ctx) => ReplaceLateBoundMethodCallExpression(e)), new GuardedRule<MethodCallExpression, Expression, Context, Expression>((MethodCallExpression e, Context ctx) => null != OpFromCall(e, ctx), (MethodCallExpression e, Context ctx) => OpFromCall(e, ctx).Process(ctx))));
		OpFromCallDict.Add(OpUtil.E_Where, (MethodCallExpression e) => new WhereOp(e));
		OpFromCallDict.Add(OpUtil.SPQ_GetSPDataListItems, (MethodCallExpression e) => new GetSPDataListItemsOp(e));
		OpFromCallDict.Add(OpUtil.SPQ_SelectWithInfo, (MethodCallExpression e) => new SelectWithInfoOp(e));
		OpFromCallDict.Add(OpUtil.E_Select, (MethodCallExpression e) => new SelectWithInfoOp(e));
		OpFromCallDict.Add(OpUtil.E_OrderBy, (MethodCallExpression e) => new OrderByOp(e));
		OpFromCallDict.Add(OpUtil.E_OrderByDesc, (MethodCallExpression e) => new OrderByOp(e, descending: true));
		OpFromCallDict.Add(OpUtil.E_ThenBy, (MethodCallExpression e) => new OrderByOp(e));
		OpFromCallDict.Add(OpUtil.E_ThenByDesc, (MethodCallExpression e) => new OrderByOp(e, descending: true));
		OpFromCallDict.Add(OpUtil.E_Contains, (MethodCallExpression e) => new ContainsOp(e));
		OpFromCallDict.Add(OpUtil.E_Count, (MethodCallExpression e) => new CountOp(e));
		OpFromCallDict.Add(OpUtil.E_LongCount, (MethodCallExpression e) => new LongCountOp(e));
		OpFromCallDict.Add(OpUtil.E_Skip, (MethodCallExpression e) => new SkipOp(e));
		OpFromCallDict.Add(OpUtil.E_Take, (MethodCallExpression e) => new TakeOp(e));
		OpFromCallDict.Add(OpUtil.E_SkipWhile, (MethodCallExpression e) => new SkipWhileOp(e));
		OpFromCallDict.Add(OpUtil.E_TakeWhile, (MethodCallExpression e) => new TakeWhileOp(e));
		OpFromCallDict.Add(OpUtil.E_Any, (MethodCallExpression e) => new AnyOp(e));
		OpFromCallDict.Add(OpUtil.E_ElementAt, (MethodCallExpression e) => new ElementAtOp(e));
		OpFromCallDict.Add(OpUtil.E_ElementAtOrDefault, (MethodCallExpression e) => new ElementAtOp(e));
		OpFromCallDict.Add(OpUtil.E_Last, (MethodCallExpression e) => new ElementAtOp(e));
		OpFromCallDict.Add(OpUtil.E_LastOrDefault, (MethodCallExpression e) => new ElementAtOp(e));
		OpFromCallDict.Add(OpUtil.E_First, (MethodCallExpression e) => new ElementAtOp(e));
		OpFromCallDict.Add(OpUtil.E_FirstOrDefault, (MethodCallExpression e) => new ElementAtOp(e));
		OpFromCallDict.Add(OpUtil.E_Join, (MethodCallExpression e) => new JoinOp(e));
		OpFromCallDict.Add(OpUtil.E_OfType, (MethodCallExpression e) => new OfTypeOp(e));
	}

	private static QueryableOp OpFromExpr(Expression e, Context ctx)
	{
		if (!(e is MethodCallExpression mce))
		{
			return null;
		}
		return OpFromCall(mce, ctx);
	}

	private static QueryableOp OpFromCall(MethodCallExpression mce, Context ctx)
	{
		if (ctx.OpCache.TryGetValue(mce, out var value))
		{
			return value;
		}
		MethodInfo methodInfo = mce.Method;
		if (methodInfo.IsGenericMethod)
		{
			methodInfo = methodInfo.GetGenericMethodDefinition();
		}
		if (!OpFromCallDict.TryGetValue(methodInfo, out var value2))
		{
			return null;
		}
		value = value2(mce);
		ctx.OpCache.Add(mce, value);
		return value;
	}

	private static Expression ReplaceLateBoundMethodCallExpression(MethodCallExpression e)
	{
		if (e.IsLateBoundGetValueExpression())
		{
			return Expression.Call(DataServiceUtil.DataServiceUtilGetValue, e.Arguments[0], e.Arguments[1]);
		}
		if (e.IsLateBoundGetSequenceValueExpression())
		{
			return Expression.Call(DataServiceUtil.DataServiceUtilGetSequenceValue.MakeGenericMethod(e.Method.GetGenericArguments()[0]), e.Arguments[0], e.Arguments[1]);
		}
		if (e.IsLateBoundTypeIsExpression())
		{
			return Expression.Call(DataServiceUtil.DataServiceUtilTypeIs, e.Arguments[0], e.Arguments[1]);
		}
		if (e.IsLateBoundConvertExpression())
		{
			return Expression.Call(DataServiceUtil.DataServiceUtilConvert, e.Arguments[0], e.Arguments[1]);
		}
		ULS.SendTraceTag(6877258u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
		throw new InvalidOperationException();
	}

	private static Expression SimplifyMemberExpression(MemberExpression e)
	{
		if (e.Expression is MemberInitExpression memberInitExpression)
		{
			{
				foreach (MemberAssignment item in memberInitExpression.Bindings.OfType<MemberAssignment>())
				{
					if (Util.MemberInfoEqualityComparer.Comparer.Equals(item.Member, e.Member))
					{
						return item.Expression;
					}
				}
				return e;
			}
		}
		if (e.Expression is NewExpression newExpression)
		{
			if (Util.IsAnonymousConstructor(newExpression, out var members))
			{
				for (int i = 0; i < members.Length; i++)
				{
					if (Util.MemberInfoEqualityComparer.Comparer.Equals(members[i], e.Member))
					{
						return newExpression.Arguments[i];
					}
				}
			}
			return e;
		}
		ULS.SendTraceTag(6877259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid Operation");
		throw new InvalidOperationException();
	}
}
