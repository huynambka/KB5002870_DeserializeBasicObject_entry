using System;
using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

internal class SkipStageExpirationAction : BaseExpirationAction
{
	protected override ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		return BaseExpirationAction.GetDefaultExpirationPostActions(item);
	}
}
