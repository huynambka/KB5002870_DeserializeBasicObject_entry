using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class XPathResolverStack
{
	private Stack<string> _contexts;

	internal XPathResolverStack()
	{
		_contexts = new Stack<string>();
	}

	internal void Push(string contextPath)
	{
		if (contextPath == null)
		{
			throw new ArgumentNullException("contextPath");
		}
		if (contextPath == null)
		{
			throw new ArgumentException("The contextPath must be non-empty.", "contextPath");
		}
		if (contextPath[contextPath.Length - 1] == '/')
		{
			_contexts.Push(contextPath);
		}
		else
		{
			_contexts.Push(Resolve(contextPath) + "/");
		}
	}

	internal void Pop()
	{
		_contexts.Pop();
	}

	internal string Resolve(string path)
	{
		if (IsRelative(path))
		{
			return _contexts.Peek() + path;
		}
		return path;
	}

	private static bool IsRelative(string path)
	{
		return path[0] != '/';
	}
}
