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

namespace Microsoft.SharePoint
{
	// Token: 0x020015EE RID: 5614
	internal sealed class SPRequestManager : IDisposable
	{
		// Token: 0x0600E50F RID: 58639 RVA: 0x0059FB28 File Offset: 0x0059DD28
		public SPRequestManager()
		{
			this.m_TrackedRequests = new Dictionary<Guid, SPObjectHandle>();
		}

		// Token: 0x170045F8 RID: 17912
		// (get) Token: 0x0600E510 RID: 58640 RVA: 0x0059FB47 File Offset: 0x0059DD47
		public static SPRequestManager Instance
		{
			get
			{
				return SPThreadContext.Get<SPRequestManager>();
			}
		}

		// Token: 0x170045F9 RID: 17913
		// (get) Token: 0x0600E511 RID: 58641 RVA: 0x0059FB4E File Offset: 0x0059DD4E
		public int SPRequestsInUse
		{
			get
			{
				return this.m_TrackedRequests.Count;
			}
		}

		// Token: 0x170045FA RID: 17914
		// (get) Token: 0x0600E512 RID: 58642 RVA: 0x0059FB5B File Offset: 0x0059DD5B
		internal static int ActiveSPRequestsInThread
		{
			get
			{
				return SPRequestManager.Instance.SPRequestsInUse;
			}
		}

		// Token: 0x170045FB RID: 17915
		// (get) Token: 0x0600E513 RID: 58643 RVA: 0x0059FB67 File Offset: 0x0059DD67
		// (set) Token: 0x0600E514 RID: 58644 RVA: 0x0059FB73 File Offset: 0x0059DD73
		internal static int MaxSPRequestsInThread
		{
			get
			{
				return SPRequestManager.Instance.m_maxSPRequests;
			}
			set
			{
				SPRequestManager.Instance.m_maxSPRequests = value;
			}
		}

		// Token: 0x170045FC RID: 17916
		// (get) Token: 0x0600E515 RID: 58645 RVA: 0x0059FB80 File Offset: 0x0059DD80
		// (set) Token: 0x0600E516 RID: 58646 RVA: 0x0059FC64 File Offset: 0x0059DE64
		internal static uint SPRequestsPerThreadWarning
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				uint? num = SPRequestManager.Instance.m_SPRequestsPerThreadWarning;
				if (num == null)
				{
					uint? num2 = null;
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEHeapSettings))
							{
								if (registryKey != null)
								{
									int? num3 = (int?)registryKey.GetValue("LocalSPRequestWarnCount");
									num2 = ((num3 != null) ? new uint?((uint)num3.GetValueOrDefault()) : null);
								}
							}
						}
					}
					catch
					{
						throw;
					}
					if (num2 == null)
					{
						num2 = new uint?(15U);
					}
					SPRequestManager.Instance.m_SPRequestsPerThreadWarning = num2;
					num = num2;
				}
				return num.Value;
			}
			set
			{
				SPRequestManager.Instance.m_SPRequestsPerThreadWarning = new uint?(value);
			}
		}

		// Token: 0x0600E517 RID: 58647 RVA: 0x0059FC78 File Offset: 0x0059DE78
		internal static void Add(SPRequest request, bool shareable)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			GCHandleType gchandleType = (shareable ? GCHandleType.Normal : GCHandleType.Weak);
			SPRequestManager.Instance.m_TrackedRequests[request.m_AllocationId] = new SPObjectHandle(request, gchandleType, request.m_StackTrace, request.m_AllocationId);
			int sprequestsInUse = SPRequestManager.Instance.SPRequestsInUse;
			if ((long)SPRequestManager.Instance.m_TrackedRequests.Count > (long)((ulong)SPRequestManager.SPRequestsPerThreadWarning))
			{
				bool allowCleanupWhenThreadEnds = request.m_AllowCleanupWhenThreadEnds;
				ULSTraceLevel ulstraceLevel;
				if (shareable && allowCleanupWhenThreadEnds)
				{
					ulstraceLevel = ULSTraceLevel.Verbose;
				}
				else if (!shareable && allowCleanupWhenThreadEnds)
				{
					ulstraceLevel = ULSTraceLevel.Monitorable;
				}
				else if (!shareable && !allowCleanupWhenThreadEnds)
				{
					ulstraceLevel = ULSTraceLevel.Monitorable;
				}
				else
				{
					ulstraceLevel = ULSTraceLevel.Monitorable;
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Performance, ulstraceLevel))
				{
					string text = string.Concat(new string[]
					{
						"Potentially excessive number of SPRequest objects (",
						sprequestsInUse.ToString(CultureInfo.InvariantCulture),
						") currently unreleased on thread ",
						Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture),
						".  Ensure that this object or its parent (such as an SPWeb or SPSite) is being properly disposed. ",
						shareable ? "" : "This object is holding on to a separate native heap.",
						allowCleanupWhenThreadEnds ? "" : "This object will not be automatically disposed.",
						" Allocation Id for this object: ",
						SPUtility.FormatGuid(request.m_AllocationId),
						" Stack trace of current allocation: ",
						SPUtility.StackTraceString(1)
					});
					ULS.SendTraceTag(1851879800U, ULSCat.msoulscat_WSS_Performance, ulstraceLevel, "{0}", new object[] { text });
				}
				if (!shareable)
				{
					SPRequestManager.Instance.DisposeInternal(true);
				}
			}
			SPRequestUsageCounter.IncrementValue(request);
		}

		// Token: 0x0600E518 RID: 58648 RVA: 0x0059FE0C File Offset: 0x0059E00C
		internal void Release(SPRequest request)
		{
			if (request == null)
			{
				return;
			}
			bool flag = false;
			try
			{
				if (this.m_TrackedRequests.ContainsKey(request.m_AllocationId))
				{
					SPObjectHandle spobjectHandle = this.m_TrackedRequests[request.m_AllocationId];
					if (spobjectHandle != null)
					{
						spobjectHandle.Free();
						this.m_TrackedRequests.Remove(request.m_AllocationId);
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(1851880049U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Releasing SPRequest with allocation Id {0}", new object[] { SPUtility.FormatGuid(spobjectHandle.ObjectId) }) });
						}
					}
				}
				else
				{
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
					if (Thread.CurrentThread.Priority > ThreadPriority.Normal)
					{
						ulstraceLevel = ULSTraceLevel.Unexpected;
					}
					flag = true;
					StackTrace stackTrace = new StackTrace();
					ULS.SendTraceTag(1851880293U, ULSCat.msoulscat_WSS_General, ulstraceLevel, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "ERROR: request not found in the TrackedRequests. We might be creating and closing webs on different threads. ThreadId = {0}, Free call stack = {1}, Allocation call stack (if present) {2}", new object[]
					{
						Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture),
						stackTrace,
						(request.m_StackTrace != null) ? request.m_StackTrace : "null"
					}) });
				}
				request.Dispose();
			}
			catch (Exception ex)
			{
				if (!flag)
				{
					throw;
				}
				ULS.SendTraceTag(1851880294U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", new object[] { "ERROR: SPRequestManager.Release() threw an exception, possibly on a different thread than the SPRequest was allocated.  Exception data: " + ex.ToString() });
			}
		}

		// Token: 0x0600E519 RID: 58649 RVA: 0x0059FFBC File Offset: 0x0059E1BC
		public static void ForceDisposal()
		{
			foreach (SPRequestManager sprequestManager in SPThreadContext.GetFromAllCaches<SPRequestManager>())
			{
				sprequestManager.Dispose();
			}
		}

		// Token: 0x0600E51A RID: 58650 RVA: 0x005A0008 File Offset: 0x0059E208
		public void Dispose()
		{
			this.DisposeInternal(false);
		}

		// Token: 0x0600E51B RID: 58651 RVA: 0x005A0014 File Offset: 0x0059E214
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
						ULS.SendTraceTag(1851880298U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", new object[] { "ERROR: An exception was thrown during SPRequestManager.Dispose() processing the context requests, possiblydue to prior incorrect SPRequest usage.   Exception data: " + ex.ToString() });
					}
					catch
					{
					}
				}
			}
			if (this.m_TrackedRequests != null)
			{
				SPObjectHandle[] array = new SPObjectHandle[this.m_TrackedRequests.Count];
				this.m_TrackedRequests.Values.CopyTo(array, 0);
				foreach (SPObjectHandle spobjectHandle in array)
				{
					try
					{
						SPRequest sprequest;
						if (bOnlyClearGCdObjects)
						{
							sprequest = (SPRequest)spobjectHandle.TrackedObject;
						}
						else
						{
							sprequest = (SPRequest)spobjectHandle.GetTrackedObjectAndFree();
						}
						string text = null;
						bool flag = true;
						string text2 = SPUtility.FormatGuid(spobjectHandle.ObjectId);
						GCHandleType handleType = spobjectHandle.HandleType;
						bool flag2 = handleType == GCHandleType.Normal;
						bool flag3 = sprequest == null;
						bool flag4 = !flag3 && !bOnlyClearGCdObjects;
						string text3;
						if (flag4)
						{
							text3 = "An SPRequest object was not disposed before the end of this thread.  To avoid wasting system resources, dispose of this object or its parent (such as an SPSite or SPWeb) as soon as you are done using it.";
							text = sprequest.m_StackTrace;
							flag = sprequest.m_AllowCleanupWhenThreadEnds;
						}
						else if (flag3)
						{
							text3 = "An SPRequest object was reclaimed by the garbage collector instead of being explicitly freed.  To avoid wasting system resources, dispose of this object or its parent (such as an SPSite or SPWeb) as soon as you are done using it.";
							text = spobjectHandle.StackTrace;
						}
						else
						{
							if (bOnlyClearGCdObjects)
							{
								goto IL_0249;
							}
							text3 = "ERROR: Unexpected condition when dealing with active SPRequest object in SPRequestManager.Dispose()";
						}
						if (flag4)
						{
							if (flag)
							{
								text3 += "  This object will now be disposed.";
							}
							else
							{
								text3 += "  Due to flags specified at object creation, this will not be freed until processed by garbage collection.";
							}
						}
						text3 = text3 + "  Allocation Id: " + text2;
						if (text != null)
						{
							text3 = text3 + "  This SPRequest was allocated at " + text;
						}
						else
						{
							text3 += "  To determine where this object was allocated, set Microsoft.SharePoint.Administration.SPWebService.ContentService.CollectSPRequestAllocationCallStacks = true.";
						}
						ULSTraceLevel ulstraceLevel;
						if (flag2 && flag)
						{
							ulstraceLevel = ULSTraceLevel.High;
						}
						else if (!flag2 && flag)
						{
							ulstraceLevel = ULSTraceLevel.Monitorable;
						}
						else if (!flag2 && !flag)
						{
							ulstraceLevel = ULSTraceLevel.Unexpected;
						}
						else
						{
							ulstraceLevel = ULSTraceLevel.Unexpected;
						}
						ULS.SendTraceTag(1851880299U, ULSCat.msoulscat_WSS_Performance, ulstraceLevel, "{0}", new object[] { text3 });
						if (flag4 && sprequest.m_AllowCleanupWhenThreadEnds)
						{
							sprequest.Dispose();
						}
						if (bOnlyClearGCdObjects && flag3)
						{
							Guid objectId = spobjectHandle.ObjectId;
							spobjectHandle.GetTrackedObjectAndFree();
							this.m_TrackedRequests.Remove(objectId);
						}
					}
					catch (Exception ex2)
					{
						try
						{
							ULS.SendTraceTag(1851880300U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", new object[] { "ERROR: An exception was thrown during SPRequestManager.Dispose(), possibly due to prior incorrect SPRequest usage.   Exception data: " + ex2.ToString() });
						}
						catch
						{
						}
					}
					IL_0249:;
				}
			}
			if (!bOnlyClearGCdObjects)
			{
				SPThreadContext.Set<SPRequestManager>(null);
			}
		}

		// Token: 0x0600E51C RID: 58652 RVA: 0x005A02E8 File Offset: 0x0059E4E8
		public static SPRequest GetContextRequest(SPRequestManager.SPRequestAuthenticationMode authenticationMode)
		{
			SPRequest sprequest;
			switch (authenticationMode)
			{
			case SPRequestManager.SPRequestAuthenticationMode.NoAuthentication:
				sprequest = SPGlobal.CreateSPRequestAndSetIdentity(null, "SPFarm.RequestNoAuth", true, null, true, null, null, null, false, true);
				break;
			case SPRequestManager.SPRequestAuthenticationMode.CurrentUser:
			{
				SPUserToken defaultUserTokenForWorkerProcessProxy = SPSecurity.GetDefaultUserTokenForWorkerProcessProxy();
				byte[] array = ((defaultUserTokenForWorkerProcessProxy != null) ? defaultUserTokenForWorkerProcessProxy.BinaryToken : null);
				sprequest = SPGlobal.CreateSPRequestAndSetIdentity(null, "SPFarm.RequestAuth", true, null, true, array, SPSecurity.CurrentAppPrincipalToken, null, false, false);
				break;
			}
			case SPRequestManager.SPRequestAuthenticationMode.Administrator:
			{
				HttpContext httpContext = HttpContext.Current;
				sprequest = SPGlobal.CreateSPRequestAndSetIdentity(null, "SPFarm.Request", false, null, true, null, null, null, false, false);
				break;
			}
			default:
				throw new ArgumentException();
			}
			return sprequest;
		}

		// Token: 0x0400900A RID: 36874
		private const uint m_SPRequestDefaultWarning = 15U;

		// Token: 0x0400900B RID: 36875
		private Dictionary<Guid, SPObjectHandle> m_TrackedRequests;

		// Token: 0x0400900C RID: 36876
		private uint? m_SPRequestsPerThreadWarning = null;

		// Token: 0x0400900D RID: 36877
		private int m_maxSPRequests;

		// Token: 0x020015EF RID: 5615
		public enum SPRequestAuthenticationMode
		{
			// Token: 0x0400900F RID: 36879
			NoAuthentication,
			// Token: 0x04009010 RID: 36880
			CurrentUser,
			// Token: 0x04009011 RID: 36881
			Administrator
		}
	}
}
