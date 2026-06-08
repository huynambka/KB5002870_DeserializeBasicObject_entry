using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC.SPBDC;

public class SPBdcSecurityTrimmer : BdcSecurityTrimmer
{
	protected override void ParseUri(string crawlUri, out IEntity entity, out Identity identity, out ILobSystemInstance lsi, out string applicationProxyGroupName)
	{
		SPBdcUri sPBdcUri = new SPBdcUri(new Uri(crawlUri));
		sPBdcUri.DoOverrideBDCThrottlingLimits = false;
		entity = sPBdcUri.Entity;
		identity = sPBdcUri.Identity;
		lsi = sPBdcUri.LobSystemInstance;
		applicationProxyGroupName = sPBdcUri.ApplicationProxyGroupName;
	}
}
