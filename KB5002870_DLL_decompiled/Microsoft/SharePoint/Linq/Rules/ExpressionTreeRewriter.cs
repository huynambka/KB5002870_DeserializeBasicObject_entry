using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Rules;

[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
internal class ExpressionTreeRewriter : ReflectionTreeRewriter<Expression>
{
	private class UnaryRewriter : ReflectionNodeRewriter<UnaryExpression, Expression>
	{
		private static UnaryExpression Creator(UnaryExpression ue, Splitter s)
		{
			Expression expression = s.NextChild();
			switch (ue.NodeType)
			{
			case ExpressionType.ArrayLength:
				return Expression.ArrayLength(expression);
			case ExpressionType.Quote:
				return Expression.Quote(expression);
			case ExpressionType.Convert:
				return Expression.Convert(expression, ue.Type, ue.Method);
			case ExpressionType.ConvertChecked:
				return Expression.ConvertChecked(expression, ue.Type, ue.Method);
			case ExpressionType.Negate:
				return Expression.Negate(expression, ue.Method);
			case ExpressionType.NegateChecked:
				return Expression.NegateChecked(expression, ue.Method);
			case ExpressionType.Not:
				return Expression.Not(expression, ue.Method);
			case ExpressionType.TypeAs:
				return Expression.TypeAs(expression, ue.Type);
			default:
				ULS.SendTraceTag(6877219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unhandled Expression '{0}' of type '{1}' during rewrite", new object[2]
				{
					ue.ToString(),
					ue.NodeType
				});
				throw new InvalidOperationException(Resources.GetString("UnhandledExpression", ue.ToString(), ue.NodeType));
			}
		}

		public UnaryRewriter()
			: base((Func<UnaryExpression, Splitter, UnaryExpression>)Creator, new string[1] { "Operand" })
		{
		}
	}

	private class BinaryRewriter : ReflectionNodeRewriter<BinaryExpression, Expression>
	{
		private static BinaryExpression Creator(BinaryExpression be, Splitter s)
		{
			Expression expression = s.NextChild();
			Expression expression2 = s.NextChild();
			switch (be.NodeType)
			{
			case ExpressionType.Add:
				return Expression.Add(expression, expression2, be.Method);
			case ExpressionType.AddChecked:
				return Expression.AddChecked(expression, expression2, be.Method);
			case ExpressionType.And:
				return Expression.And(expression, expression2, be.Method);
			case ExpressionType.AndAlso:
				return Expression.AndAlso(expression, expression2, be.Method);
			case ExpressionType.ArrayIndex:
				return Expression.ArrayIndex(expression, expression2);
			case ExpressionType.Coalesce:
				return Expression.Coalesce(expression, expression2, be.Conversion);
			case ExpressionType.Divide:
				return Expression.Divide(expression, expression2, be.Method);
			case ExpressionType.ExclusiveOr:
				return Expression.ExclusiveOr(expression, expression2, be.Method);
			case ExpressionType.LeftShift:
				return Expression.LeftShift(expression, expression2, be.Method);
			case ExpressionType.Modulo:
				return Expression.Modulo(expression, expression2, be.Method);
			case ExpressionType.Multiply:
				return Expression.Multiply(expression, expression2, be.Method);
			case ExpressionType.MultiplyChecked:
				return Expression.MultiplyChecked(expression, expression2, be.Method);
			case ExpressionType.Or:
				return Expression.Or(expression, expression2, be.Method);
			case ExpressionType.OrElse:
				return Expression.OrElse(expression, expression2, be.Method);
			case ExpressionType.RightShift:
				return Expression.RightShift(expression, expression2, be.Method);
			case ExpressionType.Subtract:
				return Expression.Subtract(expression, expression2, be.Method);
			case ExpressionType.SubtractChecked:
				return Expression.SubtractChecked(expression, expression2, be.Method);
			case ExpressionType.Equal:
				return Expression.Equal(expression, expression2, be.IsLiftedToNull, be.Method);
			case ExpressionType.GreaterThan:
				return Expression.GreaterThan(expression, expression2, be.IsLiftedToNull, be.Method);
			case ExpressionType.GreaterThanOrEqual:
				return Expression.GreaterThanOrEqual(expression, expression2, be.IsLiftedToNull, be.Method);
			case ExpressionType.LessThan:
				return Expression.LessThan(expression, expression2, be.IsLiftedToNull, be.Method);
			case ExpressionType.LessThanOrEqual:
				return Expression.LessThanOrEqual(expression, expression2, be.IsLiftedToNull, be.Method);
			case ExpressionType.NotEqual:
				return Expression.NotEqual(expression, expression2, be.IsLiftedToNull, be.Method);
			default:
				ULS.SendTraceTag(6877248u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unhandled Expression '{0}' of type '{1}' during rewrite", new object[2]
				{
					be.ToString(),
					be.NodeType
				});
				throw new InvalidOperationException(Resources.GetString("UnhandledExpression", be.ToString(), be.NodeType));
			}
		}

		public BinaryRewriter()
			: base((Func<BinaryExpression, Splitter, BinaryExpression>)Creator, new string[2] { "Left", "Right" })
		{
		}
	}

	private class CallRewriter : INodeRewriter<MethodCallExpression, Expression>, ITreeRewriter<Expression>
	{
		public IEnumerable<KeyValuePair<object, Expression>> GetChildren(Expression e)
		{
			MethodCallExpression mce = (MethodCallExpression)e;
			if (mce.Object != null)
			{
				yield return new KeyValuePair<object, Expression>("Object", mce.Object);
			}
			foreach (Expression args in mce.Arguments)
			{
				yield return new KeyValuePair<object, Expression>("Arguments", args);
			}
		}

		public Expression CopyNode(Expression e, IEnumerable<KeyValuePair<object, Expression>> newChildren)
		{
			MethodCallExpression methodCallExpression = (MethodCallExpression)e;
			KeyValuePair<object, Expression> keyValuePair = newChildren.FirstOrDefault();
			if ((string)keyValuePair.Key == "Object")
			{
				return Expression.Call(keyValuePair.Value, methodCallExpression.Method, from c in newChildren.Skip(1)
					select c.Value);
			}
			return Expression.Call(null, methodCallExpression.Method, newChildren.Select((KeyValuePair<object, Expression> c) => c.Value));
		}
	}

	private class NewRewriter : INodeRewriter<NewExpression, Expression>, ITreeRewriter<Expression>
	{
		public IEnumerable<KeyValuePair<object, Expression>> GetChildren(Expression e)
		{
			NewExpression ne = (NewExpression)e;
			foreach (Expression arg in ne.Arguments)
			{
				yield return new KeyValuePair<object, Expression>("Arguments", arg);
			}
		}

		public Expression CopyNode(Expression e, IEnumerable<KeyValuePair<object, Expression>> newChildren)
		{
			NewExpression newExpression = (NewExpression)e;
			if (newExpression.Arguments == null)
			{
				return Expression.New(newExpression.Constructor);
			}
			if (newExpression.Members == null)
			{
				return Expression.New(newExpression.Constructor, newChildren.Select((KeyValuePair<object, Expression> c) => c.Value));
			}
			return Expression.New(newExpression.Constructor, newChildren.Select((KeyValuePair<object, Expression> c) => c.Value), newExpression.Members);
		}
	}

	private class NewArrayRewriter : ReflectionNodeRewriter<NewArrayExpression, Expression>
	{
		private static NewArrayExpression Creator(NewArrayExpression nae, Splitter s)
		{
			IEnumerable<Expression> enumerable = s.NextList();
			switch (nae.NodeType)
			{
			case ExpressionType.NewArrayBounds:
				return Expression.NewArrayBounds(nae.Type.GetElementType(), enumerable);
			case ExpressionType.NewArrayInit:
				return Expression.NewArrayInit(nae.Type.GetElementType(), enumerable);
			default:
				ULS.SendTraceTag(6877249u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unhandled Expression '{0}' of type '{1}' during rewrite", new object[2]
				{
					nae.ToString(),
					nae.NodeType
				});
				throw new InvalidOperationException(Resources.GetString("UnhandledExpression", nae.ToString(), nae.NodeType));
			}
		}

		public NewArrayRewriter()
			: base((Func<NewArrayExpression, Splitter, NewArrayExpression>)Creator, new string[1] { "Expressions" })
		{
		}
	}

	private class MemberInitRewriter : INodeRewriter<MemberInitExpression, Expression>, ITreeRewriter<Expression>
	{
		private class BindingPath
		{
			public BindingPath Parent { get; set; }

			public MemberBindingType BindingType { get; set; }

			public MemberInfo Member { get; set; }

			public int Index { get; set; }

			public MethodInfo AddMethod { get; set; }
		}

		private class NewChildStream : Util.EnumerableSplitter<KeyValuePair<BindingPath, Expression>>
		{
			public NewChildStream(IEnumerator<KeyValuePair<BindingPath, Expression>> newChildren)
				: base(newChildren)
			{
			}
		}

		IEnumerable<KeyValuePair<object, Expression>> ITreeRewriter<Expression>.GetChildren(Expression e)
		{
			MemberInitExpression mie = (MemberInitExpression)e;
			yield return new KeyValuePair<object, Expression>("NewExpression", mie.NewExpression);
			foreach (KeyValuePair<object, Expression> child in GetChildren(null, mie.Bindings))
			{
				yield return child;
			}
		}

		Expression ITreeRewriter<Expression>.CopyNode(Expression e, IEnumerable<KeyValuePair<object, Expression>> newChildren)
		{
			using NewChildStream newChildren2 = new NewChildStream((from p in newChildren.Skip(1)
				select new KeyValuePair<BindingPath, Expression>((BindingPath)p.Key, p.Value)).GetEnumerator());
			MemberBinding[] bindings = GetMemberBindings(null, newChildren2).ToArray();
			return Expression.MemberInit((NewExpression)newChildren.First().Value, bindings);
		}

		private static IEnumerable<KeyValuePair<object, Expression>> GetChildren(BindingPath parentPath, IEnumerable<MemberBinding> bindings)
		{
			return bindings.SelectMany((MemberBinding b) => GetChildren(parentPath, b));
		}

		private static IEnumerable<KeyValuePair<object, Expression>> GetChildren(BindingPath parentPath, MemberBinding b)
		{
			switch (b.BindingType)
			{
			case MemberBindingType.Assignment:
			{
				BindingPath bindingPath2 = new BindingPath();
				bindingPath2.Parent = parentPath;
				bindingPath2.BindingType = b.BindingType;
				bindingPath2.Member = b.Member;
				return Util.Single(new KeyValuePair<object, Expression>(bindingPath2, ((MemberAssignment)b).Expression));
			}
			case MemberBindingType.ListBinding:
				return ((MemberListBinding)b).Initializers.Select((ElementInit ei, int index) => GetChildren(new BindingPath
				{
					Parent = parentPath,
					BindingType = b.BindingType,
					Member = b.Member,
					AddMethod = ei.AddMethod,
					Index = index
				}, ei.Arguments)).SelectMany((IEnumerable<KeyValuePair<object, Expression>> list) => list);
			case MemberBindingType.MemberBinding:
			{
				BindingPath bindingPath = new BindingPath();
				bindingPath.Parent = parentPath;
				bindingPath.BindingType = b.BindingType;
				bindingPath.Member = b.Member;
				return GetChildren(bindingPath, ((MemberMemberBinding)b).Bindings);
			}
			default:
				ULS.SendTraceTag(6877250u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unhandled Expression '{0}' of type '{1}' during rewrite", new object[2]
				{
					b.ToString(),
					b.BindingType
				});
				throw new InvalidOperationException(Resources.GetString("UnhandledExpression", b.ToString(), b.BindingType));
			}
		}

		private static IEnumerable<KeyValuePair<object, Expression>> GetChildren(BindingPath path, IEnumerable<Expression> exprs)
		{
			return exprs.Select((Expression e) => new KeyValuePair<object, Expression>(path, e));
		}

		private static IEnumerable<MemberBinding> GetMemberBindings(BindingPath parentPath, NewChildStream newChildren)
		{
			while (newChildren.HasMore() && newChildren.Peek().Key.Parent == parentPath)
			{
				yield return GetMemberBinding(newChildren);
			}
		}

		private static MemberBinding GetMemberBinding(NewChildStream newChildren)
		{
			switch (newChildren.Peek().Key.BindingType)
			{
			case MemberBindingType.Assignment:
				try
				{
					return Expression.Bind(newChildren.Peek().Key.Member, newChildren.Peek().Value);
				}
				finally
				{
					newChildren.Skip();
				}
			case MemberBindingType.ListBinding:
				return Expression.ListBind(newChildren.Peek().Key.Member, ListBindings(newChildren));
			case MemberBindingType.MemberBinding:
				return Expression.MemberBind(newChildren.Peek().Key.Member, GetMemberBindings(newChildren.Peek().Key, newChildren));
			default:
				ULS.SendTraceTag(6877251u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unhandled Expression '{0}' of type '{1}' during rewrite", new object[2]
				{
					newChildren.Peek().Key.ToString(),
					newChildren.Peek().Key.BindingType
				});
				throw new InvalidOperationException(Resources.GetString("UnhandledExpression", newChildren.Peek().Key.ToString(), newChildren.Peek().Key.BindingType));
			}
		}

		private static IEnumerable<ElementInit> ListBindings(NewChildStream newChildren)
		{
			BindingPath path = newChildren.Peek().Key;
			do
			{
				yield return Expression.ElementInit(path.AddMethod, ListBindingArguments(newChildren));
			}
			while (newChildren.HasMore() && newChildren.Peek().Key.Parent == path.Parent && newChildren.Peek().Key.Member == path.Member && newChildren.Peek().Key.BindingType == path.BindingType);
		}

		private static IEnumerable<Expression> ListBindingArguments(NewChildStream newChildren)
		{
			BindingPath path = newChildren.Peek().Key;
			return from p in newChildren.ReadList((KeyValuePair<BindingPath, Expression> p) => p.Key == path)
				select p.Value;
		}
	}

	private class ListInitRewriter : INodeRewriter<ListInitExpression, Expression>, ITreeRewriter<Expression>
	{
		private class InitGroup
		{
			public MethodInfo AddMethod;

			public int Index;
		}

		private class NewChildStream : Util.EnumerableSplitter<KeyValuePair<InitGroup, Expression>>
		{
			public NewChildStream(IEnumerator<KeyValuePair<InitGroup, Expression>> newChildren)
				: base(newChildren)
			{
			}
		}

		IEnumerable<KeyValuePair<object, Expression>> ITreeRewriter<Expression>.GetChildren(Expression node)
		{
			ListInitExpression listInitExpression = (ListInitExpression)node;
			return Util.Single(new KeyValuePair<object, Expression>("NewExpression", listInitExpression.NewExpression)).Concat(GetInitializers(listInitExpression.Initializers));
		}

		Expression ITreeRewriter<Expression>.CopyNode(Expression node, IEnumerable<KeyValuePair<object, Expression>> newChildren)
		{
			using NewChildStream newChildren2 = new NewChildStream((from p in newChildren.Skip(1)
				select new KeyValuePair<InitGroup, Expression>((InitGroup)p.Key, p.Value)).GetEnumerator());
			ElementInit[] initializers = GetInitializers(newChildren2).ToArray();
			return Expression.ListInit((NewExpression)newChildren.First().Value, initializers);
		}

		private static IEnumerable<KeyValuePair<object, Expression>> GetInitializers(IEnumerable<ElementInit> initializers)
		{
			int index = 0;
			foreach (ElementInit ei in initializers)
			{
				InitGroup ig = new InitGroup
				{
					AddMethod = ei.AddMethod,
					Index = index++
				};
				foreach (Expression a in ei.Arguments)
				{
					yield return new KeyValuePair<object, Expression>(ig, a);
				}
			}
		}

		private static IEnumerable<ElementInit> GetInitializers(NewChildStream newChildren)
		{
			while (newChildren.HasMore())
			{
				InitGroup ig = newChildren.Peek().Key;
				yield return Expression.ElementInit(ig.AddMethod, from p in newChildren.ReadList((KeyValuePair<InitGroup, Expression> p) => p.Key.AddMethod == ig.AddMethod && p.Key.Index == ig.Index)
					select p.Value);
			}
		}
	}

	private static readonly ITreeRewriter<Expression> defaultRewriter = new ReflectionNodeRewriter<Expression, Expression>((Expression e, ReflectionNodeRewriter<Expression, Expression>.Splitter s) => e);

	private static readonly ITreeRewriter<Expression> lambdaRewriter = new ReflectionNodeRewriter<LambdaExpression, Expression>((LambdaExpression e, ReflectionNodeRewriter<LambdaExpression, Expression>.Splitter s) => Expression.Lambda(e.Type, s.NextChild(), e.Parameters.ToArray()), "Body");

	private static readonly ITreeRewriter<Expression> typeBinaryRewriter = new ReflectionNodeRewriter<TypeBinaryExpression, Expression>((TypeBinaryExpression e, ReflectionNodeRewriter<TypeBinaryExpression, Expression>.Splitter s) => Expression.TypeIs(s.NextChild(), e.TypeOperand), "Expression");

	private static readonly ITreeRewriter<Expression> conditionalRewriter = new ReflectionNodeRewriter<ConditionalExpression, Expression>((ConditionalExpression e, ReflectionNodeRewriter<ConditionalExpression, Expression>.Splitter s) => Expression.Condition(s.NextChild(), s.NextChild(), s.NextChild()), "Test", "IfTrue", "IfFalse");

	private static readonly ITreeRewriter<Expression> invocationRewriter = new ReflectionNodeRewriter<InvocationExpression, Expression>((InvocationExpression e, ReflectionNodeRewriter<InvocationExpression, Expression>.Splitter s) => Expression.Invoke(s.NextChild(), s.NextList()), "Expression", "Arguments");

	private static readonly ITreeRewriter<Expression> memberRewriter = new ReflectionNodeRewriter<MemberExpression, Expression>((MemberExpression e, ReflectionNodeRewriter<MemberExpression, Expression>.Splitter s) => Expression.MakeMemberAccess(s.NextChild(), e.Member), "Expression");

	private static readonly KeyValuePair<Type, ITreeRewriter<Expression>>[] typeRewriters = new KeyValuePair<Type, ITreeRewriter<Expression>>[12]
	{
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(UnaryExpression), new UnaryRewriter()),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(BinaryExpression), new BinaryRewriter()),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(TypeBinaryExpression), typeBinaryRewriter),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(ConditionalExpression), conditionalRewriter),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(LambdaExpression), lambdaRewriter),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(InvocationExpression), invocationRewriter),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(MemberExpression), memberRewriter),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(MethodCallExpression), new CallRewriter()),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(NewArrayExpression), new NewArrayRewriter()),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(NewExpression), new NewRewriter()),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(MemberInitExpression), new MemberInitRewriter()),
		new KeyValuePair<Type, ITreeRewriter<Expression>>(typeof(ListInitExpression), new ListInitRewriter())
	};

	public static readonly ExpressionTreeRewriter Singleton = new ExpressionTreeRewriter();

	protected override ITreeRewriter<Expression> GetRewriterForType(Type type)
	{
		if (typeof(LambdaExpression).IsAssignableFrom(type))
		{
			return lambdaRewriter;
		}
		return defaultRewriter;
	}

	private ExpressionTreeRewriter()
		: base(typeRewriters)
	{
	}
}
