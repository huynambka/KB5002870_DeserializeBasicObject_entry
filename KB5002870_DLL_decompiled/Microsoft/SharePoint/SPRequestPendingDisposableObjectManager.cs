using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPRequestPendingDisposableObjectManager
{
	private const string ContextItemKey = "SPRequestPendingDisposableObjects";

	internal static void AddPendingDisposableObject(IDisposable disposable)
	{
		if (disposable == null)
		{
			throw new ArgumentNullException("disposable");
		}
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException();
		}
		IList<IDisposable> list = HttpContext.Current.Items["SPRequestPendingDisposableObjects"] as IList<IDisposable>;
		if (list == null)
		{
			list = new List<IDisposable>();
			HttpContext.Current.Items["SPRequestPendingDisposableObjects"] = list;
		}
		list.Add(disposable);
	}

	internal static void DisposePendingDisposableObjects()
	{
		if (HttpContext.Current == null || !(HttpContext.Current.Items["SPRequestPendingDisposableObjects"] is IList<IDisposable> list))
		{
			return;
		}
		HttpContext.Current.Items["SPRequestPendingDisposableObjects"] = null;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IDisposable disposable = list[num];
			if (disposable != null)
			{
				try
				{
					disposable.Dispose();
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(2418187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An exception was thrown during DisposePendingDisposalObjects. Exception={0}", ex.ToString());
				}
			}
		}
	}
}
