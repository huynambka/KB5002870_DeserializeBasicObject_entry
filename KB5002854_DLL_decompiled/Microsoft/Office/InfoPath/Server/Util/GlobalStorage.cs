using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class GlobalStorage
{
	internal enum GlobalStorageItemType
	{
		DocumentGlobal,
		PageGlobal
	}

	private const string _formIdIdentifier = "__GlobalStorage.FormIds";

	private static readonly string[] GlobalItemsMap = GenerateGlobalItemsMap();

	private static Stack<string> CurrentFormIdStack
	{
		get
		{
			if (HttpContext.Current != null)
			{
				if (HttpContext.Current.Items["__GlobalStorage.FormIds"] == null)
				{
					HttpContext.Current.Items["__GlobalStorage.FormIds"] = new Stack<string>();
				}
				return (Stack<string>)HttpContext.Current.Items["__GlobalStorage.FormIds"];
			}
			object obj = Thread.GetData(Thread.GetNamedDataSlot("__GlobalStorage.FormIds"));
			if (obj == null)
			{
				obj = new Stack<string>();
				Thread.SetData(Thread.GetNamedDataSlot("__GlobalStorage.FormIds"), obj);
			}
			return (Stack<string>)obj;
		}
	}

	internal static string CurrentFormId
	{
		get
		{
			Stack<string> currentFormIdStack = CurrentFormIdStack;
			if (currentFormIdStack.Count <= 0)
			{
				throw new InfoPathFatalException();
			}
			return currentFormIdStack.Peek();
		}
	}

	internal static bool HasFormId
	{
		get
		{
			Stack<string> currentFormIdStack = CurrentFormIdStack;
			if (currentFormIdStack != null)
			{
				return currentFormIdStack.Count > 0;
			}
			return false;
		}
	}

	private static IDictionary CurrentContext
	{
		get
		{
			IDictionary dictionary = HttpContext.Current.Items[CurrentFormId] as IDictionary;
			if (dictionary == null)
			{
				dictionary = new Hashtable(GlobalItemsMap.Length);
				HttpContext.Current.Items[CurrentFormId] = dictionary;
			}
			return dictionary;
		}
	}

	internal static Exception LastExceptionLogged
	{
		get
		{
			return GetItem<Exception>(GlobalItems.LastExceptionLogged);
		}
		set
		{
			SetItem(GlobalItems.LastExceptionLogged, value);
		}
	}

	private static string[] GenerateGlobalItemsMap()
	{
		return new string[14]
		{
			"FormState", "XmlForm", "BusinessLogicAssemblies", "LastOMException", "IsConversionInProgress", "CultureData", "SiteAndWebCache", "IsVerificationInProgress", "LastExceptionLogged", "DocumentSessionStateManager",
			"GlobalPageObjectsRendered", "GlobalPTCData", "EditingSessionId", "TimeZoneId"
		};
	}

	internal static void Enter(string formId)
	{
		Stack<string> currentFormIdStack = CurrentFormIdStack;
		currentFormIdStack.Push(formId);
		ULS.SendTraceTag(1831957345u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "GlobalStorage.Enter: New context - {0}   Total contexts - {1}", formId, currentFormIdStack.Count);
	}

	internal static void Leave()
	{
		Stack<string> currentFormIdStack = CurrentFormIdStack;
		ULS.SendTraceTag(1831957347u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "GlobalStorage.Leave: Old context - {0}   Total contexts after Leave - {1}", currentFormIdStack.Peek(), currentFormIdStack.Count - 1);
		currentFormIdStack.Pop();
	}

	private static GlobalStorageItemType GetItemType(GlobalItems key)
	{
		switch (key)
		{
		case GlobalItems.BusinessLogicAssemblies:
		case GlobalItems.IsConversionInProgress:
		case GlobalItems.CultureData:
		case GlobalItems.SiteAndWebCache:
		case GlobalItems.IsVerificationInProgress:
		case GlobalItems.LastExceptionLogged:
		case GlobalItems.DocumentSessionStateManager:
		case GlobalItems.GlobalPageObjectsRendered:
			return GlobalStorageItemType.PageGlobal;
		default:
			return GlobalStorageItemType.DocumentGlobal;
		}
	}

	internal static T GetItem<T>(GlobalItems key)
	{
		if (HttpContext.Current != null)
		{
			if (GetItemType(key) == GlobalStorageItemType.DocumentGlobal)
			{
				return (T)CurrentContext[GlobalItemsMap[(int)key]];
			}
			return (T)HttpContext.Current.Items[GlobalItemsMap[(int)key]];
		}
		object data = Thread.GetData(Thread.GetNamedDataSlot(GlobalItemsMap[(int)key]));
		if (data != null)
		{
			return (T)data;
		}
		return default(T);
	}

	internal static bool IsDefined(GlobalItems key)
	{
		if (HttpContext.Current != null)
		{
			if (GetItemType(key) == GlobalStorageItemType.DocumentGlobal)
			{
				return CurrentContext[GlobalItemsMap[(int)key]] != null;
			}
			return HttpContext.Current.Items[GlobalItemsMap[(int)key]] != null;
		}
		object data = Thread.GetData(Thread.GetNamedDataSlot(GlobalItemsMap[(int)key]));
		return data != null;
	}

	internal static void SetItem<T>(GlobalItems key, T value)
	{
		ULS.SendTraceTag(1831957350u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Calling GlobalStorage.SetItem with index {0} value type {1}.", new object[2]
		{
			key,
			value.GetType().Name
		}));
		if (HttpContext.Current != null)
		{
			if (GetItemType(key) == GlobalStorageItemType.DocumentGlobal)
			{
				CurrentContext[GlobalItemsMap[(int)key]] = value;
			}
			else
			{
				HttpContext.Current.Items[GlobalItemsMap[(int)key]] = value;
			}
		}
		else
		{
			Thread.SetData(Thread.GetNamedDataSlot(GlobalItemsMap[(int)key]), value);
		}
	}

	internal static bool ContainsItem(GlobalItems key)
	{
		if (HttpContext.Current != null)
		{
			if (GetItemType(key) == GlobalStorageItemType.DocumentGlobal)
			{
				return CurrentContext.Contains(GlobalItemsMap[(int)key]);
			}
			return HttpContext.Current.Items.Contains(GlobalItemsMap[(int)key]);
		}
		return true;
	}

	internal static void Remove(GlobalItems key)
	{
		RemoveHelper(key);
	}

	private static void RemoveHelper(GlobalItems key)
	{
		string text = GlobalItemsMap[(int)key];
		if (HttpContext.Current != null)
		{
			if (GetItemType(key) == GlobalStorageItemType.DocumentGlobal)
			{
				if (CurrentContext.Contains(text))
				{
					CurrentContext.Remove(text);
				}
			}
			else if (HttpContext.Current.Items.Contains(text))
			{
				HttpContext.Current.Items.Remove(text);
			}
		}
		else
		{
			Thread.SetData(Thread.GetNamedDataSlot(text), null);
		}
	}

	internal static void RemoveAll()
	{
		SiteAndWebCache.Clear();
		ULS.SendTraceTag(1831957351u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Calling GlobalStorage.RemoveAll!");
		for (int i = 0; i < GlobalItemsMap.Length; i++)
		{
			RemoveHelper((GlobalItems)i);
		}
	}

	internal static void RemoveAll(GlobalStorageItemType typeToRemove)
	{
		SiteAndWebCache.Clear();
		ULS.SendTraceTag(1831957352u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Calling GlobalStorage.RemoveAllDecumentOnly!");
		for (int i = 0; i < GlobalItemsMap.Length; i++)
		{
			if (GetItemType((GlobalItems)i) == typeToRemove)
			{
				RemoveHelper((GlobalItems)i);
			}
		}
	}
}
