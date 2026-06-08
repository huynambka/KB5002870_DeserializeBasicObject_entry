using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

internal class AssetLibraryThumbnailGenerationWorkItem : IUpgradeWorkItem
{
	public void PerformUpgrade(SPWeb web, string data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPDocumentLibrary val = (SPDocumentLibrary)web.Lists[new Guid(data)];
		ULS.SendTraceTag(1680958820u, ULSCat.msoulscat_CMS_AssetLibrary, ULSTraceLevel.Medium, "Generating thumbnails for image library {0} on web {1}", ((SPList)val).Title, web.ServerRelativeUrl);
		CacheManagerFactory.GetManager(web.Site);
		AssetLibrary.AccessAllFileStreams(null, val, "portalsuperreader");
		ULS.SendTraceTag(1680958821u, ULSCat.msoulscat_CMS_AssetLibrary, ULSTraceLevel.Verbose, "Generated thumbnails for image library {0} on web {1}", ((SPList)val).Title, web.ServerRelativeUrl);
	}
}
