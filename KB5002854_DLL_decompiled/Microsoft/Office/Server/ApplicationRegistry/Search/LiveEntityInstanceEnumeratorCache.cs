using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class LiveEntityInstanceEnumeratorCache
{
	private const int LockTimeout = 100000;

	private static IDictionary<EntityInstanceEnumeratorHandle, IEntityInstanceEnumerator> enumeratorMap = new Dictionary<EntityInstanceEnumeratorHandle, IEntityInstanceEnumerator>();

	private static ReaderWriterLock rwLock = new ReaderWriterLock();

	private static EntityInstanceEnumeratorHandle defaultEnumeratorHandle;

	private static IEntityInstanceEnumerator defaultEnumerator;

	internal static EntityInstanceEnumeratorHandle CacheEnumerator(IEntityInstanceEnumerator enumerator)
	{
		if (enumerator == null)
		{
			throw new ArgumentNullException("enumerator");
		}
		EntityInstanceEnumeratorHandle entityInstanceEnumeratorHandle = null;
		rwLock.AcquireWriterLock(100000);
		try
		{
			if (enumeratorMap.Values.Contains(enumerator) || enumerator.Equals(defaultEnumerator))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8694)), "enumerator");
			}
			entityInstanceEnumeratorHandle = new EntityInstanceEnumeratorHandle();
			if (defaultEnumerator == null)
			{
				defaultEnumerator = enumerator;
				defaultEnumeratorHandle = entityInstanceEnumeratorHandle;
			}
			else
			{
				enumeratorMap[entityInstanceEnumeratorHandle] = enumerator;
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926250857u, ULSCat.msoulscat_SPS_BusinessData, "Added entity instance enumerator to cache with Handle '" + entityInstanceEnumeratorHandle.ToString() + "'");
			}
		}
		finally
		{
			rwLock.ReleaseWriterLock();
		}
		return entityInstanceEnumeratorHandle;
	}

	internal static void RemoveEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		if (handle == null)
		{
			throw new ArgumentNullException("handle");
		}
		if (handle.Equals(defaultEnumeratorHandle))
		{
			defaultEnumerator = null;
			defaultEnumeratorHandle = null;
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926250858u, ULSCat.msoulscat_SPS_BusinessData, "Removed entity instance enumerator with Handle '" + handle.ToString() + "' from cache");
			}
			return;
		}
		rwLock.AcquireWriterLock(100000);
		try
		{
			if (enumeratorMap.ContainsKey(handle))
			{
				enumeratorMap.Remove(handle);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(926250859u, ULSCat.msoulscat_SPS_BusinessData, "Removed entity instance enumerator with Handle '" + handle.ToString() + "' from cache");
				}
				return;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8695)), "enumerator");
		}
		finally
		{
			rwLock.ReleaseWriterLock();
		}
	}

	internal static IEntityInstanceEnumerator GetEnumerator(EntityInstanceEnumeratorHandle handle)
	{
		if (handle == null)
		{
			throw new ArgumentNullException("handle");
		}
		if (handle.Equals(defaultEnumeratorHandle))
		{
			return defaultEnumerator;
		}
		rwLock.AcquireReaderLock(100000);
		try
		{
			IEntityInstanceEnumerator value = null;
			enumeratorMap.TryGetValue(handle, out value);
			if (value == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8695)), "enumerator");
			}
			return value;
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}
}
