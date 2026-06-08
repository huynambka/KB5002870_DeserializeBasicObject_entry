using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ObjectCache;

[Guid("1C1A187E-71A2-4585-9F0D-A484E68BE884")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCacheConfig : IDisposable
{
	private List<CacheParameter> cacheParameters = new List<CacheParameter>();

	private static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		RemoveCaches(cacheParameters.ToArray());
	}

	protected static void LogException(Exception e)
	{
		ULS.SendMappedEventTag(1731685231u, ULSEvent.eventOSrvSPCacheConfigException, e.ToString());
	}

	public void AddCaches(CacheParameter[] cacheParams)
	{
		if (cacheParams != null)
		{
			foreach (CacheParameter cacheParameter in cacheParams)
			{
				AddCache(cacheParameter);
			}
		}
	}

	internal void AddCache(CacheParameter cacheParameter)
	{
		if (SPCache.Cache.ObjectCacheExists(cacheParameter.objectType) || cacheParameter.maxCacheSize == 0)
		{
			return;
		}
		CreateCache(cacheParameter);
		rwLock.EnterWriteLock();
		try
		{
			cacheParameters.Add(cacheParameter);
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
		finally
		{
			rwLock.ExitWriteLock();
		}
	}

	private void CreateCache(CacheParameter cacheParameter)
	{
		if (!SPCache.Cache.ObjectCacheExists(cacheParameter.objectType) && cacheParameter.maxCacheSize != 0)
		{
			SPCache.Cache.CreateMossObjectCache(cacheParameter.objectType, checked((byte)cacheParameter.priority), cacheParameter.lifetime, cacheParameter.maxCacheSize);
		}
	}

	public void RemoveCaches(string serviceName)
	{
		if (cacheParameters == null)
		{
			return;
		}
		foreach (CacheParameter cacheParameter in cacheParameters)
		{
			if (cacheParameter.serviceName == serviceName)
			{
				RemoveCache(cacheParameter);
			}
		}
	}

	public void RemoveCaches(CacheParameter[] cacheParams)
	{
		if (cacheParams == null)
		{
			return;
		}
		rwLock.EnterUpgradeableReadLock();
		try
		{
			for (int i = 0; i < cacheParams.Length; i++)
			{
				CacheParameter cacheParameter = cacheParams[i];
				if (SPCache.Cache.ObjectCacheExists(cacheParameter.objectType))
				{
					RemoveCache(cacheParameter);
				}
			}
		}
		catch (Exception e)
		{
			LogException(e);
			throw;
		}
		finally
		{
			rwLock.ExitUpgradeableReadLock();
		}
	}

	internal void RemoveCache(CacheParameter cacheParameter)
	{
		if (SPCache.Cache.ObjectCacheExists(cacheParameter.objectType))
		{
			rwLock.EnterWriteLock();
			try
			{
				cacheParameters.Remove(cacheParameter);
			}
			finally
			{
				rwLock.ExitWriteLock();
			}
			ReleaseCache(cacheParameter);
		}
	}

	private void ReleaseCache(CacheParameter cacheParameter)
	{
		SPCache.Cache.ReleaseMossObjectCache(cacheParameter.objectType);
	}

	internal void SetCacheEnabled(string serviceName, string objectType, bool cacheEnabled, ulong maxCacheSize)
	{
		if (objectType.Length == 0)
		{
			if (!cacheEnabled)
			{
				rwLock.EnterReadLock();
				try
				{
					bool flag = serviceName.Length == 0;
					foreach (CacheParameter cacheParameter2 in cacheParameters)
					{
						if (flag)
						{
							ReleaseCache(cacheParameter2);
						}
						else if (cacheParameter2.serviceName == serviceName)
						{
							ReleaseCache(cacheParameter2);
						}
					}
					return;
				}
				catch (Exception e)
				{
					LogException(e);
					throw;
				}
				finally
				{
					rwLock.ExitReadLock();
				}
			}
			rwLock.EnterReadLock();
			try
			{
				bool flag2 = serviceName.Length == 0;
				for (int i = 0; i < cacheParameters.Count; i = checked(i + 1))
				{
					CacheParameter cacheParameter = cacheParameters[i];
					cacheParameter._maxCacheSize = maxCacheSize;
					if (flag2)
					{
						CreateCache(cacheParameter);
					}
					else if (cacheParameter.serviceName == serviceName)
					{
						CreateCache(cacheParameter);
					}
				}
				return;
			}
			catch (Exception e2)
			{
				LogException(e2);
				throw;
			}
			finally
			{
				rwLock.ExitReadLock();
			}
		}
		rwLock.EnterReadLock();
		try
		{
			foreach (CacheParameter cacheParameter3 in cacheParameters)
			{
				if (cacheParameter3.serviceName == serviceName && cacheParameter3.objectType == objectType)
				{
					if (!cacheEnabled)
					{
						ReleaseCache(cacheParameter3);
					}
					else
					{
						CreateCache(cacheParameter3);
					}
					break;
				}
			}
		}
		catch (Exception e3)
		{
			LogException(e3);
			throw;
		}
		finally
		{
			rwLock.ExitReadLock();
		}
	}
}
