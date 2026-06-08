using System;
using System.Xml;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

internal class DeletePreviousVersionsExpirationAction : BaseExpirationAction
{
	protected override ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		try
		{
			Records.DeleteAllPreviousVersionsOfListItem(item, deleteMajorVersions: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963145063u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to delete previous versions of item {0}. Exception: {1}:\n\n{2}", item.Url, ex.Message, ex.StackTrace);
			throw;
		}
		return BaseExpirationAction.GetDefaultExpirationPostActions(item);
	}
}
