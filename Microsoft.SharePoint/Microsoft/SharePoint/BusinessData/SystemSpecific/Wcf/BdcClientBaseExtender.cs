using System;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Description;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037A4 RID: 14244
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class BdcClientBaseExtender : IBdcClientBaseExtender
	{
		// Token: 0x06020FCA RID: 135114 RVA: 0x00B6ECC8 File Offset: 0x00B6CEC8
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		public TChannel CreateChannel<TChannel>(ChannelFactory<TChannel> factory)
		{
			if (!(factory.Endpoint.Behaviors.Find<ClientCredentials>() is FederatedClientCredentials))
			{
				ULS.SendTraceTag(1718838834U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BdcClientBaseExtender.CreateChannel - Calling ConfigureChannelFactory to set up the FederatedClientCredentials");
				factory.ConfigureChannelFactory<TChannel>();
				factory.Credentials.SupportInteractive = false;
				ULS.SendTraceTag(1718838835U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BdcClientBaseExtender.CreateChannel - ConfigureChannelFactory succeded");
			}
			TChannel tchannel;
			try
			{
				ULS.SendTraceTag(1735275826U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BdcClientBaseExtender.CreateChannel - Creating the channel with the issued token from STS");
				tchannel = factory.CreateChannelActingAsLoggedOnUser<TChannel>(factory.Endpoint.Address);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718838836U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CreateChannelWithIssuedToken failed with the following exception:  '{0}'", new object[] { ex.ToString() });
				throw;
			}
			return tchannel;
		}
	}
}
