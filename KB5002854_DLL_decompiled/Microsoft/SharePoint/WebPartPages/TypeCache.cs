using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class TypeCache
{
	private Hashtable _typeCacheTable;

	private SafeControls _safeControls;

	private Hashtable TypeCacheTable => _typeCacheTable;

	public TypeCacheEntry this[Type type, bool isAppWeb, bool disableSafeControlsCheck]
	{
		get
		{
			if (type == null)
			{
				throw new SafeControls.UnsafeControlException();
			}
			TypeCacheEntry typeCacheEntry = null;
			typeCacheEntry = (TypeCacheEntry)_typeCacheTable[type];
			if (typeCacheEntry == TypeCacheEntry.FailedEntry)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FailedToInitializeXmlSerializer"));
			}
			if (typeCacheEntry == null)
			{
				lock (_typeCacheTable.SyncRoot)
				{
					typeCacheEntry = (TypeCacheEntry)_typeCacheTable[type];
					if (typeCacheEntry == null)
					{
						bool? isSafe = null;
						if (!disableSafeControlsCheck)
						{
							CheckIfSafeControl(type, isAppWeb: false);
							isSafe = true;
						}
						try
						{
							typeCacheEntry = new TypeCacheEntry(type, isSafe);
							_typeCacheTable[type] = typeCacheEntry;
						}
						catch (Exception ex)
						{
							if ((Thread.CurrentThread.ThreadState & ThreadState.AbortRequested) == 0 && !(ex is FileNotFoundException) && !(ex is BadImageFormatException))
							{
								_typeCacheTable[type] = TypeCacheEntry.FailedEntry;
								ULSEvent.eventULS6636.Send(ex.Message);
							}
							throw;
						}
					}
				}
			}
			if (typeCacheEntry != null && !disableSafeControlsCheck)
			{
				CheckIfSafeControl(typeCacheEntry, isAppWeb);
			}
			return typeCacheEntry;
		}
	}

	public TypeCache(SafeControls safeControls)
	{
		_typeCacheTable = Hashtable.Synchronized(new Hashtable());
		_safeControls = safeControls;
	}

	internal TypeCacheEntry GetTypeCacheEntry(SPWeb web, string assembly, string typeName)
	{
		TypeCacheEntry result = null;
		bool flag = false;
		IEnumerable enumerable = null;
		foreach (TypeCacheEntry item in enumerable)
		{
			if (typeName == item.TypeName && string.Compare(assembly, item.AssemblyName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				CheckIfSafeControl(item, web.IsAppWeb);
				flag = true;
				result = item;
				break;
			}
		}
		if (!flag)
		{
			Assembly assembly2 = SPAssemblyLoader.LoadForObjectModel(web.Site, assembly);
			Type type = assembly2.GetType(typeName);
			result = web.TypeCache[type, web.IsAppWeb, false];
		}
		return result;
	}

	private void CheckIfSafeControl(TypeCacheEntry typeEntry, bool isAppWeb)
	{
		string unsafeErrorMessage = null;
		if (!typeEntry.IsSafeControl(_safeControls, isAppWeb, out unsafeErrorMessage))
		{
			throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(unsafeErrorMessage));
		}
	}

	private void CheckIfSafeControl(Type type, bool isAppWeb)
	{
		string unsafeErrorMessage = null;
		if (!_safeControls.IsSafeControl(isAppWeb, type, out unsafeErrorMessage))
		{
			throw new SafeControls.UnsafeControlException(SafeControls.UnsafeControlException.MakeGenericUnsafeExceptionMessage(unsafeErrorMessage));
		}
	}
}
