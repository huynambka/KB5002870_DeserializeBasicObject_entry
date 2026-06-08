using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class LoadableLruCachedObject : LruCachedObject
{
	private enum ExceptionKeys
	{
		ExceptionIsTrackable
	}

	private int isLoaded;

	private CachedExceptionData loadErrorData;

	private int expirationTickCount;

	private ISPReaderWriterLock loadingLock;

	public override bool IsLoaded => Interlocked.CompareExchange(ref isLoaded, 0, 0) != 0;

	public bool HasLoadError
	{
		get
		{
			if (!IsLoaded)
			{
				return false;
			}
			return loadErrorData != null;
		}
	}

	public int ExpirationTickCount => expirationTickCount;

	protected abstract ISPReaderWriterLock CacheLock { get; }

	public LoadableLruCachedObject()
	{
		loadingLock = SPReaderWriterLock.Create("LoadableLruCachedObject", ULSCat.msoulscat_CMS_Caching, -1, LockRecursionPolicy.NoRecursion);
	}

	protected override int CalculateEstimatedSize()
	{
		int num = base.CalculateEstimatedSize();
		checked
		{
			num += CachedObjectUtils.EstimateSize(isLoaded);
			num += CachedObjectUtils.EstimateSize(loadErrorData);
			if (loadErrorData != null)
			{
				num += CachedObjectUtils.EstimateSize(loadErrorData.OriginalException);
				num += CachedObjectUtils.EstimateSize(loadErrorData.OriginalUtcTime);
				num += CachedObjectUtils.EstimateSize(loadErrorData.OriginalCorrelationId);
			}
			return num + CachedObjectUtils.EstimateSize(loadingLock);
		}
	}

	protected void LoadIfNotAlreadyLoaded(Action loadMethodCall)
	{
		if (IsLoaded)
		{
			return;
		}
		bool flag = false;
		using (loadingLock.AcquireWriterLock())
		{
			if (!IsLoaded)
			{
				try
				{
					loadMethodCall();
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2377115u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "LoadableLruCachedObject: Recording load error: {0}", ex.Message);
					loadErrorData = new CachedExceptionData(ex);
					if (IsExceptionTrackable(ex))
					{
						expirationTickCount = Environment.TickCount + 900000;
						ULS.SendTraceTag(2377116u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "TaxonomyNavigationCache.CachedTermSet: Caching trackable error for 15 mins: {0}", ex.Message);
					}
					else
					{
						expirationTickCount = Environment.TickCount + 5000;
						ULS.SendTraceTag(2377117u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "TaxonomyNavigationCache.CachedTermSet: Caching non-trackable error for 5 secs: {0}", ex.Message);
					}
				}
				finally
				{
					Interlocked.Exchange(ref isLoaded, 1);
				}
			}
		}
		if (!flag)
		{
			return;
		}
		using (CacheLock.AcquireWriterLock())
		{
			if (base.IsInCache)
			{
				AddToStatistics();
			}
		}
	}

	public CachedException CreateCachedExceptionIfLoadError()
	{
		if (!HasLoadError)
		{
			return null;
		}
		return loadErrorData.CreateCachedException();
	}

	public bool IsExpired(int currentTickCount)
	{
		if (ExpirationTickCount != 0 && currentTickCount - ExpirationTickCount > 0)
		{
			return true;
		}
		return false;
	}

	protected static void ThrowTrackableException(Exception ex)
	{
		ex.Data[ExceptionKeys.ExceptionIsTrackable] = true;
		throw ex;
	}

	protected static bool IsExceptionTrackable(Exception ex)
	{
		return (bool?)ex.Data[ExceptionKeys.ExceptionIsTrackable] == true;
	}
}
