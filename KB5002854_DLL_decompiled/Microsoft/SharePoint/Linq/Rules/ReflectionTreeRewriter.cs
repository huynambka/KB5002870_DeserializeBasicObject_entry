using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Rules;

internal class ReflectionTreeRewriter<TNodeBase> : ITreeRewriter<TNodeBase>
{
	private readonly ConcurrentDictionary<Type, ITreeRewriter<TNodeBase>> typeRewriters = new ConcurrentDictionary<Type, ITreeRewriter<TNodeBase>>();

	protected virtual ITreeRewriter<TNodeBase> GetRewriterForType(Type type)
	{
		return null;
	}

	private bool TryGetRewriterLoop(Type type, out ITreeRewriter<TNodeBase> rewriter)
	{
		while (!typeRewriters.TryGetValue(type, out rewriter))
		{
			type = type.BaseType;
			if (null == type)
			{
				return false;
			}
		}
		return true;
	}

	private ITreeRewriter<TNodeBase> GetRewriter(Type type)
	{
		if (!TryGetRewriterLoop(type, out var rewriter))
		{
			rewriter = GetRewriterForType(type);
			if (rewriter == null)
			{
				ULS.SendTraceTag(6877266u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find node rewriter for type '{0}'", new object[1] { type.FullName });
				throw new InvalidOperationException(Resources.GetString("CannotFindTypeNodeRewriter", type.FullName));
			}
			return typeRewriters.GetOrAdd(type, rewriter);
		}
		return rewriter;
	}

	public ReflectionTreeRewriter(params KeyValuePair<Type, ITreeRewriter<TNodeBase>>[] typeRewriters)
	{
		for (int i = 0; i < typeRewriters.Length; i++)
		{
			KeyValuePair<Type, ITreeRewriter<TNodeBase>> keyValuePair = typeRewriters[i];
			this.typeRewriters.TryAdd(keyValuePair.Key, keyValuePair.Value);
		}
	}

	public IEnumerable<KeyValuePair<object, TNodeBase>> GetChildren(TNodeBase node)
	{
		return GetRewriter(node.GetType()).GetChildren(node);
	}

	public TNodeBase CopyNode(TNodeBase node, IEnumerable<KeyValuePair<object, TNodeBase>> newChildren)
	{
		return GetRewriter(node.GetType()).CopyNode(node, newChildren);
	}
}
