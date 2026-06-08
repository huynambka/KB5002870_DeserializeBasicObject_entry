using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityServices;

internal static class SPApplicationSecurityTokenServiceClient
{
	private static ChannelFactory<IApplicationSecurityTokenServiceContract> s_AppChannelFactory;

	private static readonly object s_AppChannelFactoryLockObject = new object();

	private static Guid GenevaLogForNetPipeSwitch = new Guid("164AE0D1-518B-447B-80FD-F13B4D4F5D87");

	private static Guid LogEndpointNotFoundException = new Guid("467c3eed-4784-4b1a-9408-60682db03dad");

	internal static RequestApplicationSecurityTokenResponse RequestSelfIssuedToken(RequestApplicationSecurityToken rst)
	{
		if (rst == null)
		{
			throw new ArgumentNullException("rst");
		}
		ULS.SendTraceTag(2185024u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Requesting self-issued token for '{0}'.", rst.AppliesTo);
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2185025u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "RST: {0}", rst.ToString());
		}
		RequestApplicationSecurityTokenResponse rstr = null;
		using (SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Request self-issued token"))
		{
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					IChannel internalAppStsChannel = GetInternalAppStsChannel();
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
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.RequestSelfIssuedTokenLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			}
			catch (EndpointNotFoundException ex)
			{
				if (!SPKillSwitch.IsActivated(LogEndpointNotFoundException, "3/28/2018", "LogEndpointNotFound"))
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestSelfIssuedTokenErrors, 1L);
					ULS.SendExceptionTag(36762368u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
				}
				throw;
			}
			catch (Exception ex2)
			{
				if (!(ex2 is ThreadAbortException))
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestSelfIssuedTokenErrors, 1L);
					ULS.SendExceptionTag(2185026u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex2);
				}
				throw;
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2185027u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "RSTR: {0}", rstr.ToString());
		}
		ULS.SendTraceTag(2185028u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Self-issued token request for '{0}' succeeded.", rst.AppliesTo);
		return rstr;
	}

	internal static byte[] DecryptProofKeyClaimValue(string proofKey)
	{
		if (proofKey == null)
		{
			throw new ArgumentNullException("proofKey");
		}
		ULS.SendTraceTag(18473613u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Proof Key value '{0}'.", proofKey);
		byte[] rstr = null;
		using (new SPMonitoredScope("Decrypt Proof Key"))
		{
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					IChannel internalAppStsChannel = GetInternalAppStsChannel();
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
					ULS.SendExceptionTag(18473614u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
				}
				throw;
			}
		}
		return rstr;
	}

	private static IChannel GetInternalAppStsChannel()
	{
		if (s_AppChannelFactory == null)
		{
			lock (s_AppChannelFactoryLockObject)
			{
				if (s_AppChannelFactory == null)
				{
					ChannelFactory<IApplicationSecurityTokenServiceContract> channelFactory = SPSecurityTokenServiceApplication.CreateApplicationStsChannelFactory();
					SPServiceContextBehavior.Attach(channelFactory);
					s_AppChannelFactory = channelFactory;
				}
			}
		}
		return (IChannel)s_AppChannelFactory.CreateChannel();
	}
}
