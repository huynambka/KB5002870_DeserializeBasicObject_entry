using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015F2 RID: 5618
	internal static class SPRequestPendingDisposableObjectManager
	{
		// Token: 0x0600E525 RID: 58661 RVA: 0x005A03FC File Offset: 0x0059E5FC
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

		// Token: 0x0600E526 RID: 58662 RVA: 0x005A0464 File Offset: 0x0059E664
		internal static void DisposePendingDisposableObjects()
		{
			if (HttpContext.Current == null)
			{
				return;
			}
			IList<IDisposable> list = HttpContext.Current.Items["SPRequestPendingDisposableObjects"] as IList<IDisposable>;
			if (list == null)
			{
				return;
			}
			HttpContext.Current.Items["SPRequestPendingDisposableObjects"] = null;
			for (int i = list.Count - 1; i >= 0; i--)
			{
				IDisposable disposable = list[i];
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
						ULS.SendTraceTag(2418187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "An exception was thrown during DisposePendingDisposalObjects. Exception={0}", new object[] { ex.ToString() });
					}
				}
			}
		}

		// Token: 0x04009015 RID: 36885
		private const string ContextItemKey = "SPRequestPendingDisposableObjects";
	}
}
