using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Rules;

internal class ReflectionNodeRewriter<TNode, TNodeBase> : INodeRewriter<TNode, TNodeBase>, ITreeRewriter<TNodeBase> where TNode : TNodeBase
{
	public class Splitter : IDisposable
	{
		private IEnumerator<KeyValuePair<object, TNodeBase>> newChildren;

		private IEnumerator<NodeMember> nodeMembers;

		private bool returncurrent;

		public Splitter(IEnumerable<KeyValuePair<object, TNodeBase>> newChildren, IEnumerable<NodeMember> nodeMembers)
		{
			this.newChildren = newChildren.GetEnumerator();
			this.nodeMembers = nodeMembers.GetEnumerator();
		}

		public void Dispose()
		{
			if (newChildren != null)
			{
				newChildren.Dispose();
				newChildren = null;
			}
			if (nodeMembers != null)
			{
				nodeMembers.Dispose();
				nodeMembers = null;
			}
			GC.SuppressFinalize(this);
		}

		private bool NextMember()
		{
			if (!nodeMembers.MoveNext())
			{
				return false;
			}
			if (!returncurrent)
			{
				returncurrent = true;
				if (!newChildren.MoveNext())
				{
					return false;
				}
			}
			if ((MemberInfo)newChildren.Current.Key != nodeMembers.Current.Member)
			{
				return false;
			}
			returncurrent = false;
			return true;
		}

		public TNodeBase NextChild()
		{
			if (NextMember())
			{
				return newChildren.Current.Value;
			}
			return default(TNodeBase);
		}

		public IEnumerable<TNodeBase> NextList()
		{
			if (!NextMember())
			{
				yield break;
			}
			while (true)
			{
				yield return newChildren.Current.Value;
				if (newChildren.MoveNext())
				{
					if ((MemberInfo)newChildren.Current.Key != nodeMembers.Current.Member)
					{
						returncurrent = true;
						break;
					}
					continue;
				}
				break;
			}
		}
	}

	public class NodeMember
	{
		public MemberInfo Member;

		public Func<TNode, IEnumerable<TNodeBase>> Accessor;

		public NodeMember(MemberInfo member)
		{
			Member = member;
			Accessor = CreateAccessor(member);
		}

		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private static Func<TNode, IEnumerable<TNodeBase>> CreateAccessor(MemberInfo member)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TNode), "n");
			Expression expression = Expression.MakeMemberAccess(parameterExpression, member);
			if (typeof(TNodeBase).IsAssignableFrom(expression.Type))
			{
				if (typeof(TNodeBase) != expression.Type)
				{
					expression = Expression.Convert(expression, typeof(TNodeBase));
				}
				expression = Expression.Call(Util.M_Single.MakeGenericMethod(typeof(TNodeBase)), expression);
			}
			else
			{
				if (!Util.IsIEnumerable(expression.Type, out var element) || !typeof(TNodeBase).IsAssignableFrom(element))
				{
					ULS.SendTraceTag(6877264u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Member '{0}' must be a node or sequence of nodes", new object[1] { member.Name });
					throw new InvalidOperationException(Resources.GetString("MemberMustBeNodeOrSequenceOfNode", member.Name));
				}
				if (typeof(TNodeBase) != element)
				{
					expression = Expression.Call(Util.M_SelectWiden.MakeGenericMethod(element, typeof(TNodeBase)), expression);
				}
			}
			return Expression.Lambda<Func<TNode, IEnumerable<TNodeBase>>>(expression, new ParameterExpression[1] { parameterExpression }).Compile();
		}
	}

	private List<NodeMember> nodeMembers;

	private Func<TNode, Splitter, TNode> creator;

	public ReflectionNodeRewriter(Func<TNode, Splitter, TNode> creator)
	{
		this.creator = creator;
		nodeMembers = new List<NodeMember>();
	}

	public ReflectionNodeRewriter(Func<TNode, Splitter, TNode> creator, params string[] memberNames)
	{
		this.creator = creator;
		nodeMembers = new List<NodeMember>(from mi in GetFieldsAndProperties(typeof(TNode), memberNames)
			select new NodeMember(mi));
	}

	IEnumerable<KeyValuePair<object, TNodeBase>> ITreeRewriter<TNodeBase>.GetChildren(TNodeBase node)
	{
		return nodeMembers.SelectMany((NodeMember m) => from c in m.Accessor((TNode)(object)node)
			where null != (object)c
			select new KeyValuePair<object, TNodeBase>(m.Member, c));
	}

	TNodeBase ITreeRewriter<TNodeBase>.CopyNode(TNodeBase node, IEnumerable<KeyValuePair<object, TNodeBase>> newChildren)
	{
		return (TNodeBase)(object)creator((TNode)(object)node, new Splitter(newChildren, nodeMembers));
	}

	public static IEnumerable<MemberInfo> GetFieldsAndProperties(Type type, IEnumerable<string> memberNames)
	{
		return memberNames.Select((string m) => GetFieldOrProperty(type, m));
	}

	private static MemberInfo GetFieldOrProperty(Type type, string memberName)
	{
		MemberInfo[] member = type.GetMember(memberName, BindingFlags.Instance | BindingFlags.Public);
		foreach (MemberInfo memberInfo in member)
		{
			if (memberInfo is FieldInfo || memberInfo is PropertyInfo)
			{
				return memberInfo;
			}
		}
		ULS.SendTraceTag(6877265u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Member '{0}' is not a public property or field of '{1}'", new object[2] { memberName, type.FullName });
		throw new InvalidOperationException(Resources.GetString("MemberIsNotPublicPropOrField", memberName, type.FullName));
	}
}
