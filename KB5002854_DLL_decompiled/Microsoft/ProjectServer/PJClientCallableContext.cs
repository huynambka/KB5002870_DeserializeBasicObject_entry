using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Office.Project.PWA;
using Microsoft.SharePoint;

namespace Microsoft.ProjectServer;

internal sealed class PJClientCallableContext : IDisposable
{
	private static List<PJClientCallableContext> _stack = new List<PJClientCallableContext>();

	private IDictionary _cache;

	private Lazy<PJContext> _pjcontext;

	public static PJContext PJContext => RetrieveValue((HttpContext http) => PJContext.GetObjectModelContextWithHttpContext(), (PJClientCallableContext context) => context._pjcontext.Value);

	internal static IDictionary Cache => RetrieveValue((HttpContext http) => http.Items, (PJClientCallableContext context) => context._cache);

	internal PJClientCallableContext()
	{
		Initialize(null);
	}

	public PJClientCallableContext(SPWeb pwaWeb)
	{
		if (pwaWeb == null)
		{
			throw new ArgumentNullException("pwaWeb");
		}
		Initialize(pwaWeb);
	}

	private void Initialize(SPWeb pwaWeb)
	{
		_cache = new Dictionary<string, object>();
		lock (_stack)
		{
			if (_stack.Any())
			{
				_pjcontext = _stack[0]._pjcontext;
			}
			else
			{
				_pjcontext = new Lazy<PJContext>(() => PJContext.GetObjectModelContext(pwaWeb));
			}
			_stack.Insert(0, this);
		}
	}

	private static T RetrieveValue<T>(Func<HttpContext, T> fromHttp, Func<PJClientCallableContext, T> fromContext)
	{
		if (HttpContext.Current != null)
		{
			return fromHttp(HttpContext.Current);
		}
		lock (_stack)
		{
			if (!_stack.Any())
			{
				throw new InvalidOperationException("You must wrap your server OM code in a PJClientCallableContext when outside of an HttpContext.");
			}
			return fromContext(_stack[0]);
		}
	}

	public void Dispose()
	{
		bool flag;
		lock (_stack)
		{
			flag = _stack.Remove(this) && !_stack.Any();
		}
		if (_pjcontext != null)
		{
			if (flag && _pjcontext.IsValueCreated && _pjcontext.Value != null)
			{
				_pjcontext.Value.Dispose();
			}
			_pjcontext = null;
		}
		_cache = null;
	}
}
