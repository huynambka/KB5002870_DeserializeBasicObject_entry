using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Utilities;

[SubsetCallableType]
internal static class SPThreadContext
{
	private const string s_CallContextCache = "SP_CALL_CONTEXT_CACHE";

	internal static IDictionary Items
	{
		get
		{
			switch (SPUserCodeContext.Current.Role)
			{
			case SPUserCodeContextRole.WorkerProcessProxy:
				if (SPProxyThreadEnabler.InProxyCall)
				{
					return UserCodeContext;
				}
				return CommonContext;
			case SPUserCodeContextRole.WorkerProcess:
			case SPUserCodeContextRole.WorkerProcessPartialTrustAppDomain:
				return UserCodeContext;
			default:
				return CommonContext;
			}
		}
	}

	private static IDictionary CommonContext
	{
		get
		{
			IDictionary dictionary;
			if (HttpContext.Current != null)
			{
				dictionary = HttpContext.Current.Items;
			}
			else
			{
				dictionary = (IDictionary)CallContext.GetData("SP_CALL_CONTEXT_CACHE");
				if (dictionary == null)
				{
					dictionary = new Hashtable();
					CallContext.SetData("SP_CALL_CONTEXT_CACHE", dictionary);
				}
			}
			return dictionary;
		}
	}

	private static IDictionary UserCodeContext
	{
		get
		{
			Guid empty = Guid.Empty;
			SPCallContextId current = SPCallContextId.Current;
			if (current == null)
			{
				if (!Guid.Empty.Equals(SPCallContextIdClone.Value))
				{
					ULS.SendTraceTag(7115164u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "User code context is null, so falling back to the cloned instance whose value is {0}.", SPCallContextIdClone.Value);
					empty = SPCallContextIdClone.Value;
				}
				else
				{
					ULS.SendTraceTag(18720030u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "User code context has not been initialized and unable to fallback to the cloned instance. A new one will be created. Stack: {0}", Environment.StackTrace);
					current = SPCallContextId.TryCreateAndOverwriteCurrent();
					if (current == null)
					{
						ULS.SendTraceTag(18720031u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "User code context has not been initialized, unable to fallback to the cloned instance, and unable to create a new conext. And InvalidOperationException will be thrown. Stack: {0}", Environment.StackTrace);
						throw new InvalidOperationException();
					}
					empty = current.Value;
				}
			}
			else
			{
				empty = current.Value;
			}
			IDictionary dictionary = (IDictionary)SPProcessContext.Current[empty];
			if (dictionary == null)
			{
				dictionary = (IDictionary)(SPProcessContext.Current[empty] = new Hashtable());
			}
			return dictionary;
		}
	}

	public static object Get(string key)
	{
		return Items[key];
	}

	public static void Set(string objectName, object objectValue)
	{
		if (objectValue == null)
		{
			Items.Remove(objectName);
		}
		else
		{
			Items[objectName] = objectValue;
		}
	}

	internal static T Get<T>() where T : new()
	{
		string text = KeyFromType<T>();
		T val = (T)Get(text);
		if (val == null)
		{
			val = new T();
			Set(text, val);
		}
		return val;
	}

	internal static T GetWithoutCreating<T>()
	{
		string key = KeyFromType<T>();
		return (T)Get(key);
	}

	internal static void Set<T>(T objectValue)
	{
		Set(KeyFromType<T>(), objectValue);
	}

	internal static IEnumerable<T> GetFromAllCaches<T>()
	{
		string key = KeyFromType<T>();
		HttpContext cxt = HttpContext.Current;
		if (cxt != null)
		{
			object obj = cxt.Items[key];
			T retval = (T)obj;
			if (retval != null)
			{
				yield return retval;
			}
		}
		IDictionary callContext = (IDictionary)CallContext.GetData("SP_CALL_CONTEXT_CACHE");
		if (callContext != null)
		{
			object obj2 = callContext[key];
			T retval2 = (T)obj2;
			if (retval2 != null)
			{
				yield return retval2;
			}
		}
	}

	private static string KeyFromType<T>()
	{
		return typeof(T).FullName;
	}

	[SubsetCallableIncludeInternalMember]
	internal static void FreeUserCodeCallContext()
	{
		try
		{
			Set("Microsoft.SharePoint.SPServiceContext", null);
			SPCallContextId current = SPCallContextId.Current;
			if (current == null)
			{
				return;
			}
			IDictionary dictionary = (IDictionary)SPProcessContext.Current[current.Value];
			if (dictionary != null)
			{
				object[] array = new object[dictionary.Values.Count];
				dictionary.Values.CopyTo(array, 0);
				object[] array2 = array;
				foreach (object obj in array2)
				{
					if (obj is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			SPProcessContext.Current.Remove(current.Value);
		}
		catch
		{
		}
	}
}
