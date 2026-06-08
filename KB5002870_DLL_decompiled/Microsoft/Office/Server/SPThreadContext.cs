using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Web;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server;

[SubsetCallableType]
internal static class SPThreadContext
{
	private const string s_CallContextCache = "SP_CALL_CONTEXT_CACHE_OSRV";

	internal static IDictionary Items => CommonContext;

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
				dictionary = (IDictionary)CallContext.GetData("SP_CALL_CONTEXT_CACHE_OSRV");
				if (dictionary == null)
				{
					dictionary = new Hashtable();
					CallContext.SetData("SP_CALL_CONTEXT_CACHE_OSRV", dictionary);
				}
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
		IDictionary callContext = (IDictionary)CallContext.GetData("SP_CALL_CONTEXT_CACHE_OSRV");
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
}
