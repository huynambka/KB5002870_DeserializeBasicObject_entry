using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityServices
{
	// Token: 0x02001B0F RID: 6927
	internal static class SPApplicationSecurityTokenServiceClient
	{
		// Token: 0x0601138A RID: 70538 RVA: 0x006AE8CC File Offset: 0x006ACACC
		internal static RequestApplicationSecurityTokenResponse RequestSelfIssuedToken(RequestApplicationSecurityToken rst)
		{
			if (rst == null)
			{
				throw new ArgumentNullException("rst");
			}
			ULS.SendTraceTag(2185024U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Requesting self-issued token for '{0}'.", new object[] { rst.AppliesTo });
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2185025U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "RST: {0}", new object[] { rst.ToString() });
			}
			RequestApplicationSecurityTokenResponse rstr = null;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Request self-issued token"))
			{
				try
				{
					SecurityContext.RunAsProcess(delegate
					{
						IChannel internalAppStsChannel = SPApplicationSecurityTokenServiceClient.GetInternalAppStsChannel();
						try
						{
							rstr = ((IApplicationSecurityTokenServiceContract)internalAppStsChannel).Issue(rst);
							internalAppStsChannel.Close();
							if (rstr == null)
							{
								throw new InvalidOperationException("Unexpected empty response from security token service.");
							}
						}
						finally
						{
							if (internalAppStsChannel.State != CommunicationState.Closed)
							{
								internalAppStsChannel.Abort();
							}
						}
					});
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestSelfIssuedToken, 1L);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.RequestSelfIssuedTokenLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
				}
				catch (EndpointNotFoundException ex)
				{
					if (!SPKillSwitch.IsActivated(SPApplicationSecurityTokenServiceClient.LogEndpointNotFoundException, "3/28/2018", "LogEndpointNotFound"))
					{
						SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestSelfIssuedTokenErrors, 1L);
						ULS.SendExceptionTag(36762368U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
					}
					throw;
				}
				catch (Exception ex2)
				{
					if (!(ex2 is ThreadAbortException))
					{
						SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestSelfIssuedTokenErrors, 1L);
						ULS.SendExceptionTag(2185026U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex2);
					}
					throw;
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2185027U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "RSTR: {0}", new object[] { rstr.ToString() });
			}
			ULS.SendTraceTag(2185028U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Self-issued token request for '{0}' succeeded.", new object[] { rst.AppliesTo });
			return rstr;
		}

		// Token: 0x0601138B RID: 70539 RVA: 0x006AEB4C File Offset: 0x006ACD4C
		internal static byte[] DecryptProofKeyClaimValue(string proofKey)
		{
			if (proofKey == null)
			{
				throw new ArgumentNullException("proofKey");
			}
			ULS.SendTraceTag(18473613U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Proof Key value '{0}'.", new object[] { proofKey });
			byte[] rstr = null;
			using (new SPMonitoredScope("Decrypt Proof Key"))
			{
				try
				{
					SecurityContext.RunAsProcess(delegate
					{
						IChannel internalAppStsChannel = SPApplicationSecurityTokenServiceClient.GetInternalAppStsChannel();
						try
						{
							rstr = ((IApplicationSecurityTokenServiceContract)internalAppStsChannel).DecryptProofKeyClaimValue(proofKey);
							internalAppStsChannel.Close();
							if (rstr == null)
							{
								throw new InvalidOperationException("Unexpected empty response from security token service.");
							}
						}
						finally
						{
							if (internalAppStsChannel.State != CommunicationState.Closed)
							{
								internalAppStsChannel.Abort();
							}
						}
					});
				}
				catch (Exception ex)
				{
					if (!(ex is ThreadAbortException))
					{
						ULS.SendExceptionTag(18473614U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
					}
					throw;
				}
			}
			return rstr;
		}

		// Token: 0x0601138C RID: 70540 RVA: 0x006AEC18 File Offset: 0x006ACE18
		private static IChannel GetInternalAppStsChannel()
		{
			if (SPApplicationSecurityTokenServiceClient.s_AppChannelFactory == null)
			{
				lock (SPApplicationSecurityTokenServiceClient.s_AppChannelFactoryLockObject)
				{
					if (SPApplicationSecurityTokenServiceClient.s_AppChannelFactory == null)
					{
						ChannelFactory<IApplicationSecurityTokenServiceContract> channelFactory = SPSecurityTokenServiceApplication.CreateApplicationStsChannelFactory();
						SPServiceContextBehavior.Attach(channelFactory);
						SPApplicationSecurityTokenServiceClient.s_AppChannelFactory = channelFactory;
					}
				}
			}
			return (IChannel)SPApplicationSecurityTokenServiceClient.s_AppChannelFactory.CreateChannel();
		}

		// Token: 0x0400B6D4 RID: 46804
		private static ChannelFactory<IApplicationSecurityTokenServiceContract> s_AppChannelFactory;

		// Token: 0x0400B6D5 RID: 46805
		private static readonly object s_AppChannelFactoryLockObject = new object();

		// Token: 0x0400B6D6 RID: 46806
		private static Guid GenevaLogForNetPipeSwitch = new Guid("164AE0D1-518B-447B-80FD-F13B4D4F5D87");

		// Token: 0x0400B6D7 RID: 46807
		private static Guid LogEndpointNotFoundException = new Guid("467c3eed-4784-4b1a-9408-60682db03dad");
	}
}
