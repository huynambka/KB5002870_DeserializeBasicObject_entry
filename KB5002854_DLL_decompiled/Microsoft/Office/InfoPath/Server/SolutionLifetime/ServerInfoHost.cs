using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ServerInfoHost : ServerInfo
{
	public override Uri SharePointServerRootUrl
	{
		get
		{
			Uri sharePointServerRootUrl = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				if (mainDocument.ServerUrl.Length > 0)
				{
					sharePointServerRootUrl = new Uri(UrlUtils.EnsureTrailingSlash(mainDocument.ServerUrl));
				}
			});
			return sharePointServerRootUrl;
		}
	}

	public override Uri SharePointSiteUrl
	{
		get
		{
			Uri sharePointSiteUrl = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				if (mainDocument.WebUrl.Length > 0)
				{
					sharePointSiteUrl = new Uri(UrlUtils.EnsureTrailingSlash(mainDocument.WebUrl));
				}
			});
			return sharePointSiteUrl;
		}
	}

	public override Uri SharePointListUrl
	{
		get
		{
			Uri sharePointListUrl = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			string sharePointListUrlString = "";
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				if (mainDocument.ListUrl == null)
				{
					sharePointListUrlString = ExtensionServerInfoObjectForXsltCommand.GetSharePointListUrlInternal();
				}
				else
				{
					sharePointListUrlString = mainDocument.ListUrl;
				}
				if (sharePointListUrlString.Length > 0)
				{
					sharePointListUrl = new Uri(sharePointListUrlString);
				}
			});
			return sharePointListUrl;
		}
	}

	public override Uri SharePointSiteCollectionUrl
	{
		get
		{
			Uri sharePointSiteCollectionUrl = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				sharePointSiteCollectionUrl = new Uri(ExtensionServerInfoObjectForXsltCommand.GetSharePointSiteCollectionUrlInternal());
			});
			return sharePointSiteCollectionUrl;
		}
	}

	internal ServerInfoHost()
	{
	}
}
