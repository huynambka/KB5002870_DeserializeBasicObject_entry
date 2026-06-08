using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;
using Microsoft.SharePoint.Linq.Rules;

namespace Microsoft.SharePoint.Linq;

internal class SelectMappingInfo
{
	private class Context
	{
		public ParameterExpression AfterParam { get; set; }

		public ParameterExpression ReplaceParam { get; set; }

		public SelectMappingInfo SelectMappingInfo { get; set; }

		public JoinPath ParentJoinPath { get; set; }
	}

	private class Result
	{
		private Func<Expression> getPushBackExpression;

		public Result(Func<Expression> getPushBackExpression)
		{
			this.getPushBackExpression = getPushBackExpression;
		}

		public virtual bool HasConvertPushBack()
		{
			return false;
		}

		public virtual Result GetConvertPushBack(Type type, Context ctx)
		{
			ULS.SendTraceTag(6875354u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Result is an invalid operation");
			throw new InvalidOperationException();
		}

		public virtual bool HasTypeIsPushBack(TypeBinaryExpression tbe)
		{
			return false;
		}

		public virtual Result GetTypeIsPushBack(TypeBinaryExpression tbe, Context ctx)
		{
			ULS.SendTraceTag(6875355u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetTypeIsPushBack is an invalid operation");
			throw new InvalidOperationException();
		}

		public virtual bool HasMemberPushBack(object member, Context ctx)
		{
			return false;
		}

		public virtual Result GetMemberPushBack(object member, Context ctx)
		{
			ULS.SendTraceTag(6875356u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetMemberPushBack is an invalid operation");
			throw new InvalidOperationException();
		}

		public virtual bool HasMemberMapExprExtension(MemberInfo member, Context ctx)
		{
			return false;
		}

		public virtual Result GetMemberMapExprExtension(MemberInfo member, Context ctx)
		{
			ULS.SendTraceTag(6875357u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetMemberMapExprExtension is an invalid operation");
			throw new InvalidOperationException();
		}

		public virtual Expression GetPushBackExpression()
		{
			return getPushBackExpression();
		}
	}

	private class MapInfoResult : Result
	{
		private DataContext dc;

		private SPItemMappingInfo itemMappingInfo;

		private MemberExpressionMap memberExprMap;

		private Func<MemberExpressionMap> getMemberExprMap;

		private JoinPath joinPath;

		private MemberExpressionMap MemberExprMap
		{
			get
			{
				if (memberExprMap == null)
				{
					memberExprMap = getMemberExprMap();
				}
				return memberExprMap;
			}
		}

		public MapInfoResult(Func<Expression> getPushBackExpression, SPItemMappingInfo itemMappingInfo, Func<MemberExpressionMap> getMemberExprMap, DataContext dc, JoinPath joinPath)
			: base(getPushBackExpression)
		{
			this.dc = dc;
			this.itemMappingInfo = itemMappingInfo;
			this.getMemberExprMap = getMemberExprMap;
			this.joinPath = joinPath;
		}

		public override bool HasConvertPushBack()
		{
			return null != getMemberExprMap;
		}

		public override Result GetConvertPushBack(Type type, Context ctx)
		{
			SPItemMappingInfo newItemMappingInfo = ((itemMappingInfo == null) ? null : itemMappingInfo.FindDerivedMapping(type));
			if (newItemMappingInfo == null)
			{
				return new MapInfoResult(() => Expression.Convert(GetPushBackExpression(), type), itemMappingInfo, getMemberExprMap, dc, joinPath);
			}
			return new MapInfoResult(() => Expression.Convert(GetPushBackExpression(), type), newItemMappingInfo, () => newItemMappingInfo.RewriteMemberExprMap(dc, joinPath, null, ctx.SelectMappingInfo.selectorParam, null), dc, joinPath);
		}

		public override bool HasTypeIsPushBack(TypeBinaryExpression tbe)
		{
			if (itemMappingInfo != null)
			{
				return null != itemMappingInfo.FindDerivedMapping(tbe.TypeOperand);
			}
			return false;
		}

		public override Result GetTypeIsPushBack(TypeBinaryExpression tbe, Context ctx)
		{
			return new Result(() => itemMappingInfo.GetDerivedContentTypePredicate(tbe.TypeOperand, joinPath, ctx.SelectMappingInfo.selectorParam));
		}

		public override bool HasMemberPushBack(object member, Context ctx)
		{
			if (MemberExprMap == null || !MemberExprMap.TryGetExpression(member, out var e))
			{
				return false;
			}
			if (e is MethodCallExpression mce)
			{
				if (Util.IsGetFieldValueExpression(mce, ctx.SelectMappingInfo.selectorParam, out var pm, out var dataContext, out var _, out var joinPath) && JoinPath.IsValidJoinPath(joinPath) && !Util.CanProjectProperty(pm.FieldType))
				{
					return false;
				}
				if (Util.IsMaterializeEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out var _, out dataContext, out var _, out var _, out joinPath) && JoinPath.IsValidJoinPath(joinPath))
				{
					return false;
				}
			}
			return true;
		}

		public override Result GetMemberPushBack(object member, Context ctx)
		{
			MemberExprMap.TryGetExpression(member, out var memberPushBackExpr);
			if (memberPushBackExpr is MethodCallExpression mce)
			{
				SPItemMappingInfo itemMappingInfo2;
				if (Util.IsGetFieldValueExpression(mce, ctx.SelectMappingInfo.selectorParam, out var pm, out var dc2, out var entity, out var joinPath2))
				{
					if (PropertyMapType.Association == pm.PropertyMapType && AssociationType.Single == pm.AssociationType)
					{
						itemMappingInfo2 = dc2.GetItemMappingInfo(pm.StorageMemberType.GetGenericArguments()[0], pm.LookupListName);
						JoinPath jp = new JoinPath(JoinType.LEFT, joinPath2, pm.InternalName, pm.LookupListName);
						return new MapInfoResult(() => Expression.Call(memberPushBackExpr, pm.StorageMemberType.GetMethod("GetEntity", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)), itemMappingInfo2, () => itemMappingInfo2.RewriteMemberExprMap(dc2, jp, null, ctx.SelectMappingInfo.selectorParam, pm), dc2, jp);
					}
					if (PropertyMapType.DataServiceChoice == pm.PropertyMapType && SPDataFieldType.Choice == pm.FieldType)
					{
						return new Result(() => Expression.Call(memberPushBackExpr, typeof(EntityRef<DataServiceEntity>).GetMethod("GetEntity", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)));
					}
					if (PropertyMapType.DataFile == pm.PropertyMapType)
					{
						return new Result(() => Expression.Call(memberPushBackExpr, DataFile.M_GetName));
					}
					if (PropertyMapType.LookupList == pm.PropertyMapType)
					{
						return new Result(() => Expression.Convert(memberPushBackExpr, typeof(IList<>).MakeGenericType(pm.StorageMemberType.GetGenericArguments()[0])));
					}
					return new Result(() => memberPushBackExpr);
				}
				if (Util.IsMaterializeEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out var _, out dc2, out var _, out itemMappingInfo2, out joinPath2))
				{
					return new MapInfoResult(() => memberPushBackExpr, itemMappingInfo2, () => itemMappingInfo2.RewriteMemberExprMap(dc2, joinPath2, null, ctx.SelectMappingInfo.selectorParam, null), dc2, joinPath2);
				}
				if (Util.IsEntityRefTGetEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out pm, out dc2, out entity, out joinPath2))
				{
					itemMappingInfo2 = dc2.GetItemMappingInfo(pm.StorageMemberType.GetGenericArguments()[0], pm.LookupListName);
					JoinPath jp2 = new JoinPath(JoinType.LEFT, joinPath2, pm.InternalName, pm.LookupListName);
					return new MapInfoResult(() => memberPushBackExpr, itemMappingInfo2, () => itemMappingInfo2.RewriteMemberExprMap(dc2, jp2, null, ctx.SelectMappingInfo.selectorParam, pm), dc2, jp2);
				}
			}
			if (memberPushBackExpr is NewExpression newExpression)
			{
				if (Util.IsAnonymousConstructor(newExpression, out var members))
				{
					MemberExpressionMap memberExprMap = new MemberExpressionMap();
					for (int num = 0; num < members.Length; num++)
					{
						memberExprMap.Add(members[num], newExpression.Arguments[num]);
					}
					return new MapInfoResult(() => memberPushBackExpr, null, () => memberExprMap, null, null);
				}
				return new Result(() => memberPushBackExpr);
			}
			if (memberPushBackExpr is MemberInitExpression memberInitExpression)
			{
				MemberExpressionMap memberExprMap2 = new MemberExpressionMap();
				for (int num2 = 0; num2 < memberInitExpression.Bindings.Count; num2++)
				{
					if (memberInitExpression.Bindings[num2] is MemberAssignment)
					{
						memberExprMap2.Add(memberInitExpression.Bindings[num2].Member, ((MemberAssignment)memberInitExpression.Bindings[num2]).Expression);
					}
				}
				return new MapInfoResult(() => memberPushBackExpr, null, () => memberExprMap2, null, null);
			}
			return new Result(() => memberPushBackExpr);
		}

		public override bool HasMemberMapExprExtension(MemberInfo member, Context ctx)
		{
			if (MemberExprMap == null || !MemberExprMap.TryGetExpression(member, out var e))
			{
				return false;
			}
			if (!(e is MethodCallExpression mce))
			{
				return false;
			}
			if (Util.IsGetFieldValueExpression(mce, ctx.SelectMappingInfo.selectorParam, out var pm, out var dataContext, out var _, out var joinPath) && PropertyMapType.Association == pm.PropertyMapType && AssociationType.Single == pm.AssociationType && JoinPath.IsValidJoinPath(joinPath))
			{
				return true;
			}
			if (Util.IsMaterializeEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out var _, out dataContext, out var _, out var _, out joinPath) && JoinPath.IsValidJoinPath(joinPath))
			{
				return true;
			}
			return false;
		}

		public override Result GetMemberMapExprExtension(MemberInfo member, Context ctx)
		{
			MemberExprMap.TryGetExpression(member, out var e);
			if (!(e is MethodCallExpression methodCallExpression))
			{
				ULS.SendTraceTag(6875358u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot convert MemberInfo for method name '{0}' in type '{1}' to MethodCallExpression", new object[2] { member.Name, member.ReflectedType });
				throw new InvalidOperationException();
			}
			SPItemMappingInfo itemMappingInfo2;
			if (Util.IsGetFieldValueExpression(methodCallExpression, ctx.SelectMappingInfo.selectorParam, out var pm, out var dc2, out var _, out var joinPath2) && PropertyMapType.Association == pm.PropertyMapType && AssociationType.Single == pm.AssociationType && JoinPath.IsValidJoinPath(joinPath2))
			{
				itemMappingInfo2 = dc2.GetItemMappingInfo(pm.StorageMemberType.GetGenericArguments()[0], pm.LookupListName);
				JoinPath jp = new JoinPath(JoinType.LEFT, joinPath2, pm.InternalName, pm.LookupListName);
				return new MapInfoResult(() => Expression.MakeMemberAccess(GetPushBackExpression(), member), itemMappingInfo2, () => itemMappingInfo2.RewriteMemberExprMap(dc2, jp, null, ctx.SelectMappingInfo.selectorParam, pm), dc2, jp);
			}
			if (Util.IsMaterializeEntityExpression(methodCallExpression, ctx.SelectMappingInfo.selectorParam, out var _, out dc2, out var _, out itemMappingInfo2, out joinPath2) && JoinPath.IsValidJoinPath(joinPath2))
			{
				return new MapInfoResult(() => Expression.MakeMemberAccess(GetPushBackExpression(), member), itemMappingInfo2, () => itemMappingInfo2.RewriteMemberExprMap(dc2, joinPath2, null, ctx.SelectMappingInfo.selectorParam, null), dc2, joinPath2);
			}
			ULS.SendTraceTag(6875359u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid operation for MethodCallExpression '{0}'", new object[1] { methodCallExpression.ToString() });
			throw new InvalidOperationException();
		}
	}

	private LambdaExpression selector;

	private ParameterExpression selectorParam;

	private IEnumerable<FieldRef> mappedFields;

	private static readonly Rule<Expression, Context, Expression> SelectorSearchAndReplaceRule;

	private static readonly Rule<Expression, Context, Result> PushBackRule;

	public SelectMappingInfo(LambdaExpression selector)
	{
		selectorParam = Util.GetParameterExpression(selector);
		this.selector = selector;
	}

	static SelectMappingInfo()
	{
		SelectorSearchAndReplaceRule = new SwitchRule<Expression, Context, Expression>(new GuardedRule<MethodCallExpression, Expression, Context, Expression>((MethodCallExpression mce, Context ctx) => Util.IsGetFieldValueExpression(mce, ctx.SelectMappingInfo.selectorParam, out var _, out var _, out var _, out var joinPath), delegate(MethodCallExpression mce, Context ctx)
		{
			Util.IsGetFieldValueExpression(mce, ctx.SelectMappingInfo.selectorParam, out pm, out dc, out entity, out joinPath);
			if (JoinPath.IsValidJoinPath(ctx.ParentJoinPath))
			{
				joinPath = ((!JoinPath.IsValidJoinPath(joinPath)) ? ctx.ParentJoinPath : joinPath.PrependJoinPath(ctx.ParentJoinPath));
			}
			return Expression.Call(mce.Method, mce.Arguments[0], mce.Arguments[1], ctx.ReplaceParam, mce.Arguments[3], Expression.Constant(joinPath, typeof(JoinPath)));
		}), new GuardedRule<MethodCallExpression, Expression, Context, Expression>((MethodCallExpression mce, Context ctx) => Util.IsMaterializeEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out var _, out dc, out var _, out var _, out joinPath), delegate(MethodCallExpression mce, Context ctx)
		{
			Util.IsMaterializeEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out entityType, out dc, out list, out itemMappingInfo, out joinPath);
			if (JoinPath.IsValidJoinPath(ctx.ParentJoinPath))
			{
				joinPath = ((!JoinPath.IsValidJoinPath(joinPath)) ? ctx.ParentJoinPath : joinPath.PrependJoinPath(ctx.ParentJoinPath));
			}
			return Expression.Call(mce.Method, mce.Arguments[0], mce.Arguments[1], ctx.ReplaceParam, mce.Arguments[3], Expression.Constant(joinPath, typeof(JoinPath)));
		}), new ChildRule<Expression, Context>(ExpressionTreeRewriter.Singleton, (Expression e, Context ctx) => (e != null) ? SelectorSearchAndReplaceRule.Apply(e, ctx) : null));
		PushBackRule = new SwitchRule<Expression, Context, Result>(new GuardedRule<MemberExpression, Expression, Context, Result>((MemberExpression me, Context ctx) => null != me.Expression, delegate(MemberExpression me, Context ctx)
		{
			Result r = PushBackRule.Apply(me.Expression, ctx);
			if (r.HasMemberPushBack(me.Member, ctx))
			{
				return r.GetMemberPushBack(me.Member, ctx);
			}
			return r.HasMemberMapExprExtension(me.Member, ctx) ? r.GetMemberMapExprExtension(me.Member, ctx) : new Result(() => Expression.MakeMemberAccess(r.GetPushBackExpression(), me.Member));
		}), new GuardedRule<MethodCallExpression, Expression, Context, Result>((MethodCallExpression mce, Context ctx) => DataServiceUtil.DataServiceEnabled && mce.IsDataServiceUtilGetValueExpression(), delegate(MethodCallExpression mce, Context ctx)
		{
			Result r = PushBackRule.Apply(mce.Arguments[0], ctx);
			ConstantExpression constantExpression = (ConstantExpression)mce.Arguments[1];
			string resourcePropertyName = DataServiceUtil.GetResourcePropertyName(constantExpression.Value);
			return r.HasMemberPushBack(resourcePropertyName, ctx) ? r.GetMemberPushBack(resourcePropertyName, ctx) : new Result(() => Expression.Call(mce.Method, r.GetPushBackExpression(), mce.Arguments[1]));
		}), new GuardedRule<ParameterExpression, Expression, Context, Result>((ParameterExpression pe, Context ctx) => ctx.AfterParam == pe, (ParameterExpression pe, Context ctx) => GetAfterParamResult(ctx)), new GuardedRule<UnaryExpression, Expression, Context, Result>((UnaryExpression ue, Context ctx) => ExpressionType.Convert == ue.NodeType || ExpressionType.ConvertChecked == ue.NodeType, delegate(UnaryExpression ue, Context ctx)
		{
			Result r = PushBackRule.Apply(ue.Operand, ctx);
			if (r.HasConvertPushBack())
			{
				return r.GetConvertPushBack(ue.Type, ctx);
			}
			return (ExpressionType.Convert == ue.NodeType) ? new Result(() => Expression.Convert(r.GetPushBackExpression(), ue.Type)) : new Result(() => Expression.ConvertChecked(r.GetPushBackExpression(), ue.Type));
		}), new GuardedRule<TypeBinaryExpression, Expression, Context, Result>(delegate(TypeBinaryExpression tbe, Context ctx)
		{
			Result r = PushBackRule.Apply(tbe.Expression, ctx);
			return r.HasTypeIsPushBack(tbe) ? r.GetTypeIsPushBack(tbe, ctx) : new Result(() => Expression.TypeIs(r.GetPushBackExpression(), tbe.TypeOperand));
		}), new GuardedRule<Expression, Context, Result>((Expression e, Context ctx) => true, delegate(Expression e, Context ctx)
		{
			IEnumerable<KeyValuePair<object, Expression>> children = ExpressionTreeRewriter.Singleton.GetChildren(e).ToArray();
			return new Result(() => ExpressionTreeRewriter.Singleton.CopyNode(e, children.Select((KeyValuePair<object, Expression> c) => new KeyValuePair<object, Expression>(c.Key, PushBackRule.Apply(c.Value, ctx).GetPushBackExpression()))));
		}));
	}

	public Expression RewriteSelector(ParameterExpression replaceParam, JoinPath joinPath)
	{
		Context context = new Context();
		context.ReplaceParam = replaceParam;
		context.SelectMappingInfo = this;
		context.ParentJoinPath = joinPath;
		Context ctx = context;
		return SelectorSearchAndReplaceRule.Apply(selector.Body, ctx);
	}

	public IEnumerable<FieldRef> GetDistinctMappedFields()
	{
		if (mappedFields == null)
		{
			mappedFields = Util.GetDistinctMappedFields(selector.Body, selectorParam).ToArray();
		}
		return mappedFields;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public LambdaExpression PushBackLambdaExpression(LambdaExpression afterExpr)
	{
		ParameterExpression parameterExpression = Util.GetParameterExpression(afterExpr);
		Context context = new Context();
		context.AfterParam = parameterExpression;
		context.SelectMappingInfo = this;
		Context ctx = context;
		try
		{
			Result result = PushBackRule.Apply(afterExpr.Body, ctx);
			return Expression.Lambda(result.GetPushBackExpression(), selectorParam);
		}
		catch (NotSupportedException)
		{
			return null;
		}
	}

	private static Result GetAfterParamResult(Context ctx)
	{
		if (ctx.SelectMappingInfo.selector.Body is NewExpression newExpression)
		{
			if (Util.IsAnonymousConstructor(newExpression, out var members))
			{
				MemberExpressionMap memberExprMap = new MemberExpressionMap();
				for (int i = 0; i < members.Length; i++)
				{
					memberExprMap.Add(members[i], newExpression.Arguments[i]);
				}
				return new MapInfoResult(() => NoPushBackExpression(), null, () => memberExprMap, null, null);
			}
			return new Result(() => NoPushBackExpression());
		}
		if (ctx.SelectMappingInfo.selector.Body is MemberInitExpression memberInitExpression)
		{
			MemberExpressionMap memberExprMap2 = new MemberExpressionMap();
			for (int num = 0; num < memberInitExpression.Bindings.Count; num++)
			{
				if (memberInitExpression.Bindings[num] is MemberAssignment)
				{
					memberExprMap2.Add(memberInitExpression.Bindings[num].Member, ((MemberAssignment)memberInitExpression.Bindings[num]).Expression);
				}
			}
			return new MapInfoResult(() => NoPushBackExpression(), null, () => memberExprMap2, null, null);
		}
		if (ctx.SelectMappingInfo.selector.Body is MethodCallExpression mce)
		{
			if (Util.IsMaterializeEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out var _, out var dc, out var _, out var itemMappingInfo, out var joinPath))
			{
				return new MapInfoResult(() => NoPushBackExpression(), itemMappingInfo, () => itemMappingInfo.RewriteMemberExprMap(dc, joinPath, null, ctx.SelectMappingInfo.selectorParam, null), dc, joinPath);
			}
			if (Util.IsEntityRefTGetEntityExpression(mce, ctx.SelectMappingInfo.selectorParam, out var pm, out dc, out var _, out joinPath))
			{
				itemMappingInfo = dc.GetItemMappingInfo(pm.StorageMemberType.GetGenericArguments()[0], pm.LookupListName);
				JoinPath jp = new JoinPath(JoinType.LEFT, joinPath, pm.InternalName, pm.LookupListName);
				return new MapInfoResult(() => NoPushBackExpression(), itemMappingInfo, () => itemMappingInfo.RewriteMemberExprMap(dc, jp, null, ctx.SelectMappingInfo.selectorParam, pm), dc, jp);
			}
			return new Result(() => NoPushBackExpression());
		}
		return new Result(() => NoPushBackExpression());
	}

	private static Expression NoPushBackExpression()
	{
		ULS.SendTraceTag(6875360u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "NotSupported SelectMappingInfo.NoPushBackExpression");
		throw new NotSupportedException();
	}
}
