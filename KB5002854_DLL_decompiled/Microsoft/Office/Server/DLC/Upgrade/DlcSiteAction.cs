using System;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Upgrade;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal class DlcSiteAction : SiteAction
{
	public static bool IsRecordCenterWeb(SPWeb web)
	{
		return RecordsRepositoryCommon.IsRecordCenterWeb(web);
	}

	public static bool IsBlankSiteWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.WebTemplateId == 1)
		{
			return web.Configuration == 1;
		}
		return false;
	}
}
