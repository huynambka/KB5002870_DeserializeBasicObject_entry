using System;
using System.Runtime.Remoting.Messaging;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F46 RID: 8006
	internal static class SPProxyThreadEnabler
	{
		// Token: 0x06013CF7 RID: 81143 RVA: 0x007AE941 File Offset: 0x007ACB41
		internal static void Enter(string fullyQualifiedClassName, string methodName)
		{
			if (SPProxyThreadEnabler.s_ProxyCallCount != 0)
			{
				SPProxyThreadEnabler.TryLogProxyCallCount(TaggingUtilities.ReserveTag(18720026U), SPProxyThreadEnabler.s_ProxyCallCount);
			}
			SPProxyThreadEnabler.s_ProxyCallCount++;
			SPProxyThreadEnabler.TryStartCorrelationId(fullyQualifiedClassName, methodName);
			SPCallContextIdClone.Clone(SPCallContextId.Current, fullyQualifiedClassName, methodName);
		}

		// Token: 0x06013CF8 RID: 81144 RVA: 0x007AE97D File Offset: 0x007ACB7D
		internal static void Leave(string fullyQualifiedClassName, string methodName)
		{
			if (1 != SPProxyThreadEnabler.s_ProxyCallCount)
			{
				SPProxyThreadEnabler.TryLogProxyCallCount(TaggingUtilities.ReserveTag(18720027U), SPProxyThreadEnabler.s_ProxyCallCount);
			}
			SPProxyThreadEnabler.s_ProxyCallCount--;
			SPCallContextIdClone.Clear();
			SPProxyThreadEnabler.TryEndCorrelationId(fullyQualifiedClassName, methodName);
		}

		// Token: 0x17005F90 RID: 24464
		// (get) Token: 0x06013CF9 RID: 81145 RVA: 0x007AE9B3 File Offset: 0x007ACBB3
		internal static bool InProxyCall
		{
			get
			{
				return SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy && SPProxyThreadEnabler.s_ProxyCallCount > 0;
			}
		}

		// Token: 0x06013CFA RID: 81146 RVA: 0x007AE9CC File Offset: 0x007ACBCC
		internal static void TryStartCorrelationId(string fullyQualifiedClassName, string methodName)
		{
			try
			{
				SPProxyThreadEnabler.StartCorrelationId();
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901970U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Entering sandbox proxy call to class and method,{0},{1}", new object[] { fullyQualifiedClassName, methodName });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6901971U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler was unable to set the call context correlation Id. Operation will continue. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06013CFB RID: 81147 RVA: 0x007AEA50 File Offset: 0x007ACC50
		private static void TryEndCorrelationId(string fullyQualifiedClassName, string methodName)
		{
			try
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901972U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Leaving sandbox proxy call to class and method,{0},{1}", new object[] { fullyQualifiedClassName, methodName });
				}
				SPProxyThreadEnabler.EndCorrelationId();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6901973U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler was unable to end the call context correlation Id. Operation will continue. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06013CFC RID: 81148 RVA: 0x007AEAD4 File Offset: 0x007ACCD4
		private static Guid TryGetCorrelationId()
		{
			Guid guid = Guid.Empty;
			try
			{
				guid = SPProxyThreadEnabler.GetCorrelationId();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6901974U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler was unable to get the call context correlation Id. Operation will continue. Exception: {0}", new object[] { ex.ToString() });
			}
			return guid;
		}

		// Token: 0x06013CFD RID: 81149 RVA: 0x007AEB2C File Offset: 0x007ACD2C
		private static void StartCorrelationId()
		{
			if (!SPProxyThreadEnabler.s_CorrelationId.Equals(Guid.Empty))
			{
				Guid guid = ULS.CorrelationGetVisibleID();
				if (guid.Equals(SPProxyThreadEnabler.s_CorrelationId))
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(6901975U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler correlation Id ({0}) and current correlation Id are the same. Will not start a new correlation", new object[] { SPProxyThreadEnabler.s_CorrelationId });
					}
					return;
				}
				ULS.SendTraceTag(6901976U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler correlation Id ({0}) and current correlation Id ({1}) are different. Previous correlation was not ended properly, so will start new correlation.", new object[]
				{
					SPProxyThreadEnabler.s_CorrelationId,
					guid
				});
				SPProxyThreadEnabler.s_CorrelationId = Guid.Empty;
			}
			Guid guid2 = SPProxyThreadEnabler.TryGetCorrelationId();
			if (!guid2.Equals(Guid.Empty))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901977U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler will set the correlation id to {0}. Current correlation Id is {1}", new object[]
					{
						guid2,
						ULS.CorrelationGetVisibleID()
					});
				}
				ULS.CorrelationCloseExistingAndStartNew(guid2);
				SPProxyThreadEnabler.s_CorrelationId = guid2;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901978U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler sets correlation id to {0}.", new object[] { guid2 });
				}
			}
		}

		// Token: 0x06013CFE RID: 81150 RVA: 0x007AEC7C File Offset: 0x007ACE7C
		private static void EndCorrelationId()
		{
			if (!SPProxyThreadEnabler.s_CorrelationId.Equals(Guid.Empty))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901979U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler will end the correlation id. Call context correlation Id is {0}. Current correlation Id is {1}", new object[]
					{
						SPProxyThreadEnabler.s_CorrelationId,
						ULS.CorrelationGetVisibleID()
					});
				}
				SPProxyThreadEnabler.s_CorrelationId = Guid.Empty;
				ULS.CorrelationEnd();
				return;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901980U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context correlation Id is not set. Did not attempt to end the correlation. Current correlation Id is {0}", new object[] { ULS.CorrelationGetVisibleID() });
			}
		}

		// Token: 0x06013CFF RID: 81151 RVA: 0x007AED2C File Offset: 0x007ACF2C
		private static Guid GetCorrelationId()
		{
			SPUserCodeCorrelationIdContext spuserCodeCorrelationIdContext = CallContext.GetData("SP_USERCODE_CORRELATIONID_CONTEXT_ID") as SPUserCodeCorrelationIdContext;
			if (spuserCodeCorrelationIdContext != null)
			{
				if (!spuserCodeCorrelationIdContext.CorrelationId.Equals(Guid.Empty))
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(6901981U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context correlation Id is {0}. Current correlation Id is {1}.", new object[]
						{
							spuserCodeCorrelationIdContext.CorrelationId,
							ULS.CorrelationGetVisibleID()
						});
					}
					return spuserCodeCorrelationIdContext.CorrelationId;
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901982U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context correlation Id is the null GUID and will not be set. Current correlation Id is {0}.", new object[] { ULS.CorrelationGetVisibleID() });
				}
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901983U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context object does not exist. Current correlation Id is {0}.", new object[] { ULS.CorrelationGetVisibleID() });
			}
			return Guid.Empty;
		}

		// Token: 0x06013D00 RID: 81152 RVA: 0x007AEE30 File Offset: 0x007AD030
		private static void TryLogProxyCallCount(uint tag, int count)
		{
			try
			{
				ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Proxy call count is: {0}", new object[] { count });
			}
			catch
			{
			}
		}

		// Token: 0x0400CF58 RID: 53080
		[ThreadStatic]
		private static int s_ProxyCallCount;

		// Token: 0x0400CF59 RID: 53081
		[ThreadStatic]
		private static Guid s_CorrelationId;
	}
}
