using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Win32;

namespace Microsoft.SharePoint;

internal sealed class SPRequestManager : IDisposable
{
	public enum SPRequestAuthenticationMode
	{
		NoAuthentication,
		CurrentUser,
		Administrator
	}

	private const uint m_SPRequestDefaultWarning = 15u;

	private Dictionary<Guid, SPObjectHandle> m_TrackedRequests;

	private uint? m_SPRequestsPerThreadWarning = null;

	private int m_maxSPRequests;

	public static SPRequestManager Instance => SPThreadContext.Get<SPRequestManager>();

	public int SPRequestsInUse => m_TrackedRequests.Count;

	internal static int ActiveSPRequestsInThread => Instance.SPRequestsInUse;

	internal static int MaxSPRequestsInThread
	{
		get
		{
			return Instance.m_maxSPRequests;
		}
		set
		{
			Instance.m_maxSPRequests = value;
		}
	}

	internal static uint SPRequestsPerThreadWarning
	{
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
		get
		{
			uint? num = Instance.m_SPRequestsPerThreadWarning;
			if (!num.HasValue)
			{
				uint? num2 = null;
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEHeapSettings);
						if (registryKey != null)
						{
							num2 = (uint?)(int?)registryKey.GetValue("LocalSPRequestWarnCount");
						}
					}
				}
				catch
				{
					throw;
				}
				if (!num2.HasValue)
				{
					num2 = 15u;
				}
				Instance.m_SPRequestsPerThreadWarning = num2;
				num = num2;
			}
			return num.Value;
		}
		set
		{
			Instance.m_SPRequestsPerThreadWarning = value;
		}
	}

	public SPRequestManager()
	{
		m_TrackedRequests = new Dictionary<Guid, SPObjectHandle>();
	}

	internal static void Add(SPRequest request, bool shareable)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		GCHandleType handleType = (shareable ? GCHandleType.Normal : GCHandleType.Weak);
		Instance.m_TrackedRequests[request.m_AllocationId] = new SPObjectHandle(request, handleType, request.m_StackTrace, request.m_AllocationId);
		int sPRequestsInUse = Instance.SPRequestsInUse;
		if (Instance.m_TrackedRequests.Count > SPRequestsPerThreadWarning)
		{
			bool allowCleanupWhenThreadEnds = request.m_AllowCleanupWhenThreadEnds;
			ULSTraceLevel level = ((shareable && allowCleanupWhenThreadEnds) ? ULSTraceLevel.Verbose : ((!shareable && allowCleanupWhenThreadEnds) ? ULSTraceLevel.Monitorable : ((shareable || allowCleanupWhenThreadEnds) ? ULSTraceLevel.Monitorable : ULSTraceLevel.Monitorable)));
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Performance, level))
			{
				string text = "Potentially excessive number of SPRequest objects (" + sPRequestsInUse.ToString(CultureInfo.InvariantCulture) + ") currently unreleased on thread " + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + ".  Ensure that this object or its parent (such as an SPWeb or SPSite) is being properly disposed. " + (shareable ? "" : "This object is holding on to a separate native heap.") + (allowCleanupWhenThreadEnds ? "" : "This object will not be automatically disposed.") + " Allocation Id for this object: " + SPUtility.FormatGuid(request.m_AllocationId) + " Stack trace of current allocation: " + SPUtility.StackTraceString(1);
				ULS.SendTraceTag(1851879800u, ULSCat.msoulscat_WSS_Performance, level, "{0}", text);
			}
			if (!shareable)
			{
				Instance.DisposeInternal(bOnlyClearGCdObjects: true);
			}
		}
		SPRequestUsageCounter.IncrementValue(request);
	}

	internal void Release(SPRequest request)
	{
		if (request == null)
		{
			return;
		}
		bool flag = false;
		try
		{
			if (m_TrackedRequests.ContainsKey(request.m_AllocationId))
			{
				SPObjectHandle sPObjectHandle = m_TrackedRequests[request.m_AllocationId];
				if (sPObjectHandle != null)
				{
					sPObjectHandle.Free();
					m_TrackedRequests.Remove(request.m_AllocationId);
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1851880049u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Releasing SPRequest with allocation Id {0}", new object[1] { SPUtility.FormatGuid(sPObjectHandle.ObjectId) }));
					}
				}
			}
			else
			{
				ULSTraceLevel level = ULSTraceLevel.Verbose;
				if (Thread.CurrentThread.Priority > ThreadPriority.Normal)
				{
					level = ULSTraceLevel.Unexpected;
				}
				flag = true;
				StackTrace stackTrace = new StackTrace();
				ULS.SendTraceTag(1851880293u, ULSCat.msoulscat_WSS_General, level, "{0}", string.Format(CultureInfo.InvariantCulture, "ERROR: request not found in the TrackedRequests. We might be creating and closing webs on different threads. ThreadId = {0}, Free call stack = {1}, Allocation call stack (if present) {2}", new object[3]
				{
					Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture),
					stackTrace,
					(request.m_StackTrace != null) ? request.m_StackTrace : "null"
				}));
			}
			request.Dispose();
		}
		catch (Exception ex)
		{
			if (flag)
			{
				ULS.SendTraceTag(1851880294u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", "ERROR: SPRequestManager.Release() threw an exception, possibly on a different thread than the SPRequest was allocated.  Exception data: " + ex.ToString());
				return;
			}
			throw;
		}
	}

	public static void ForceDisposal()
	{
		foreach (SPRequestManager fromAllCache in SPThreadContext.GetFromAllCaches<SPRequestManager>())
		{
			fromAllCache.Dispose();
		}
	}

	public void Dispose()
	{
		DisposeInternal(bOnlyClearGCdObjects: false);
	}

	private void DisposeInternal(bool bOnlyClearGCdObjects)
	{
		if (!bOnlyClearGCdObjects)
		{
			try
			{
				SPControl.FreeContextObjects(HttpContext.Current);
			}
			catch (Exception ex)
			{
				try
				{
					ULS.SendTraceTag(1851880298u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", "ERROR: An exception was thrown during SPRequestManager.Dispose() processing the context requests, possiblydue to prior incorrect SPRequest usage.   Exception data: " + ex.ToString());
				}
				catch
				{
				}
			}
		}
		if (m_TrackedRequests != null)
		{
			SPObjectHandle[] array = new SPObjectHandle[m_TrackedRequests.Count];
			m_TrackedRequests.Values.CopyTo(array, 0);
			SPObjectHandle[] array2 = array;
			foreach (SPObjectHandle sPObjectHandle in array2)
			{
				try
				{
					SPRequest sPRequest = null;
					sPRequest = ((!bOnlyClearGCdObjects) ? ((SPRequest)sPObjectHandle.GetTrackedObjectAndFree()) : ((SPRequest)sPObjectHandle.TrackedObject));
					string text = null;
					string text2 = null;
					bool flag = true;
					string text3 = SPUtility.FormatGuid(sPObjectHandle.ObjectId);
					GCHandleType handleType = sPObjectHandle.HandleType;
					bool flag2 = handleType == GCHandleType.Normal;
					bool flag3 = sPRequest == null;
					bool flag4 = !flag3 && !bOnlyClearGCdObjects;
					if (flag4)
					{
						text = "An SPRequest object was not disposed before the end of this thread.  To avoid wasting system resources, dispose of this object or its parent (such as an SPSite or SPWeb) as soon as you are done using it.";
						text2 = sPRequest.m_StackTrace;
						flag = sPRequest.m_AllowCleanupWhenThreadEnds;
						goto IL_0123;
					}
					if (flag3)
					{
						text = "An SPRequest object was reclaimed by the garbage collector instead of being explicitly freed.  To avoid wasting system resources, dispose of this object or its parent (such as an SPSite or SPWeb) as soon as you are done using it.";
						text2 = sPObjectHandle.StackTrace;
						goto IL_0123;
					}
					if (bOnlyClearGCdObjects)
					{
						continue;
					}
					text = "ERROR: Unexpected condition when dealing with active SPRequest object in SPRequestManager.Dispose()";
					goto IL_0123;
					IL_0123:
					if (flag4)
					{
						text = ((!flag) ? (text + "  Due to flags specified at object creation, this will not be freed until processed by garbage collection.") : (text + "  This object will now be disposed."));
					}
					text = text + "  Allocation Id: " + text3;
					text = ((text2 == null) ? (text + "  To determine where this object was allocated, set Microsoft.SharePoint.Administration.SPWebService.ContentService.CollectSPRequestAllocationCallStacks = true.") : (text + "  This SPRequest was allocated at " + text2));
					ULSTraceLevel level = ((flag2 && flag) ? ULSTraceLevel.High : ((!flag2 && flag) ? ULSTraceLevel.Monitorable : ((flag2 || flag) ? ULSTraceLevel.Unexpected : ULSTraceLevel.Unexpected)));
					ULS.SendTraceTag(1851880299u, ULSCat.msoulscat_WSS_Performance, level, "{0}", text);
					if (flag4 && sPRequest.m_AllowCleanupWhenThreadEnds)
					{
						sPRequest.Dispose();
					}
					if (bOnlyClearGCdObjects && flag3)
					{
						Guid objectId = sPObjectHandle.ObjectId;
						sPObjectHandle.GetTrackedObjectAndFree();
						m_TrackedRequests.Remove(objectId);
					}
					sPRequest = null;
				}
				catch (Exception ex2)
				{
					try
					{
						ULS.SendTraceTag(1851880300u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", "ERROR: An exception was thrown during SPRequestManager.Dispose(), possibly due to prior incorrect SPRequest usage.   Exception data: " + ex2.ToString());
					}
					catch
					{
					}
				}
			}
		}
		if (!bOnlyClearGCdObjects)
		{
			SPThreadContext.Set<SPRequestManager>(null);
		}
	}

	public static SPRequest GetContextRequest(SPRequestAuthenticationMode authenticationMode)
	{
		SPRequest sPRequest = null;
		switch (authenticationMode)
		{
		case SPRequestAuthenticationMode.Administrator:
			_ = HttpContext.Current;
			return SPGlobal.CreateSPRequestAndSetIdentity(null, "SPFarm.Request", bNotGlobalAdminCode: false, null, bNotAddToContext: true, null, null, null, bIgnoreTokenTimeout: false, bAsAnonymous: false);
		case SPRequestAuthenticationMode.CurrentUser:
		{
			byte[] userToken = SPSecurity.GetDefaultUserTokenForWorkerProcessProxy()?.BinaryToken;
			return SPGlobal.CreateSPRequestAndSetIdentity(null, "SPFarm.RequestAuth", bNotGlobalAdminCode: true, null, bNotAddToContext: true, userToken, SPSecurity.CurrentAppPrincipalToken, null, bIgnoreTokenTimeout: false, bAsAnonymous: false);
		}
		case SPRequestAuthenticationMode.NoAuthentication:
			return SPGlobal.CreateSPRequestAndSetIdentity(null, "SPFarm.RequestNoAuth", bNotGlobalAdminCode: true, null, bNotAddToContext: true, null, null, null, bIgnoreTokenTimeout: false, bAsAnonymous: true);
		default:
			throw new ArgumentException();
		}
	}
}
