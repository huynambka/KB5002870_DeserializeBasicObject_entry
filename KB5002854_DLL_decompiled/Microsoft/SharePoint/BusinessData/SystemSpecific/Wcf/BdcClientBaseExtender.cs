using System;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Description;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class BdcClientBaseExtender : IBdcClientBaseExtender
{
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public TChannel CreateChannel<TChannel>(ChannelFactory<TChannel> factory)
	{
		if (!(factory.Endpoint.Behaviors.Find<ClientCredentials>() is FederatedClientCredentials))
		{
			ULS.SendTraceTag(1718838834u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BdcClientBaseExtender.CreateChannel - Calling ConfigureChannelFactory to set up the FederatedClientCredentials");
			ChannelFactoryOperations.ConfigureChannelFactory<TChannel>(factory);
			factory.Credentials.SupportInteractive = false;
			ULS.SendTraceTag(1718838835u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BdcClientBaseExtender.CreateChannel - ConfigureChannelFactory succeded");
		}
		try
		{
			ULS.SendTraceTag(1735275826u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BdcClientBaseExtender.CreateChannel - Creating the channel with the issued token from STS");
			return factory.CreateChannelActingAsLoggedOnUser(factory.Endpoint.Address);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718838836u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CreateChannelWithIssuedToken failed with the following exception:  '{0}'", ex.ToString());
			throw;
		}
	}
}
