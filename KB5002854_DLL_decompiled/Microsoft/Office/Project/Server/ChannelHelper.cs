using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server;

internal static class ChannelHelper
{
	internal static string GetConfigurationName(EndpointAddress targetEndpoint)
	{
		return GetConfigurationName(targetEndpoint.Uri);
	}

	internal static string GetConfigurationName(Uri targetAddress)
	{
		return PsiServiceApplicationProxy.GetEndpointConfigurationName(targetAddress);
	}

	internal static TChannel GetChannel<TChannel>(EndpointAddress forwardDestination, bool isProcessIdentityRequired)
	{
		MessageVersion messageVersion;
		return GetChannel<TChannel>(forwardDestination, isProcessIdentityRequired, allowLocalBoxOptimization: false, localTarget: false, null, out messageVersion);
	}

	internal static TChannel GetChannel<TChannel>(EndpointAddress forwardDestination, bool isProcessIdentityRequired, Guid siteUid)
	{
		bool localTarget = false;
		MessageVersion messageVersion;
		return InternalGetChannel<TChannel>(forwardDestination, siteUid, localTarget, null, out messageVersion, !isProcessIdentityRequired);
	}

	internal static TChannel GetChannel<TChannel>(EndpointAddress forwardDestination, bool isProcessIdentityRequired, bool allowLocalBoxOptimization, bool localTarget)
	{
		MessageVersion messageVersion;
		return GetChannel<TChannel>(forwardDestination, isProcessIdentityRequired, allowLocalBoxOptimization, localTarget, null, out messageVersion);
	}

	internal static TChannel GetChannel<TChannel>(EndpointAddress forwardDestination, bool isProcessIdentityRequired, bool allowLocalBoxOptimization, bool localTarget, EnvelopeVersion incomingEnvelopeVersion, out MessageVersion messageVersion)
	{
		return InternalGetChannel<TChannel>(forwardDestination, Guid.Empty, localTarget, incomingEnvelopeVersion, out messageVersion, !isProcessIdentityRequired);
	}

	private static TChannel InternalGetChannel<TChannel>(EndpointAddress forwardDestination, Guid siteUid, bool localTarget, EnvelopeVersion incomingEnvelopeVersion, out MessageVersion messageVersion, bool allowUserIdentityChannel)
	{
		string text = GetConfigurationName(forwardDestination);
		if (string.Compare(text, "secure", StringComparison.OrdinalIgnoreCase) == 0)
		{
			Uri result = null;
			if (!Uri.TryCreate(new Uri(forwardDestination.Uri.ToString() + "/"), text, out result))
			{
				throw new InvalidOperationException("Could not create Uri for the backend");
			}
			forwardDestination = new EndpointAddress(result);
		}
		if (localTarget)
		{
			text = "namedpipe";
		}
		PsiServiceApplicationProxy psiServiceApplicationProxy = null;
		psiServiceApplicationProxy = ((!(siteUid == Guid.Empty)) ? ProjectApplicationHelper.GetApplicationProxyForSite(siteUid) : ProjectApplicationHelper.Proxy);
		ChannelFactory<TChannel> channelFactory = psiServiceApplicationProxy.CreateChannelFactory<TChannel>(text);
		messageVersion = channelFactory.Endpoint.Binding.MessageVersion;
		if (allowUserIdentityChannel)
		{
			return SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<TChannel>(channelFactory, forwardDestination);
		}
		return SPChannelFactoryOperations.CreateChannelAsProcess<TChannel>(channelFactory, forwardDestination);
	}

	public static void CloseChannelNoThrow(IChannel channel)
	{
		try
		{
			if (channel.State == CommunicationState.Faulted)
			{
				channel.Abort();
				ULS.SendTraceTag(4567307u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "CloseChannelNoThrow: channel state after Abort(): {0}", channel.State);
			}
			else
			{
				channel.Close();
				ULS.SendTraceTag(4567308u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "CloseChannelNoThrow: channel state after Close(): {0}", channel.State);
			}
		}
		catch (TimeoutException ex)
		{
			ULS.SendTraceTag(4567309u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "CloseChannelNoThrow: exception closing request channel, {0}", ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4567310u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "CloseChannelNoThrow: exception closing request channel, {0}", ex2);
		}
		finally
		{
			if (channel.State != CommunicationState.Closed)
			{
				ULS.SendTraceTag(4567311u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "CloseChannelNoThrow: aborting channel");
				channel.Abort();
			}
		}
	}
}
