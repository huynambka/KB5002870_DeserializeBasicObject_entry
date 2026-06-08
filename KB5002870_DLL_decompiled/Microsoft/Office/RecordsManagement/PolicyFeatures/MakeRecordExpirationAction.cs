using System;
using System.Xml;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

internal class MakeRecordExpirationAction : BaseExpirationAction
{
	protected override ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		SPWeb web = item.Web;
		SPSite site = web.Site;
		bool flag = Records.IsInPlaceRecordsEnabled(site) && !Records.IsRecord(item);
		ExpirationPostActions expirationPostActions = BaseExpirationAction.GetDefaultExpirationPostActions(item);
		if (flag)
		{
			ScheduleType currentItemRetentionSchedule = Expiration.GetCurrentItemRetentionSchedule(item);
			try
			{
				RecordRestrictions recordDefinitionForSite = Records.GetRecordDefinitionForSite(site);
				bool flag2 = Records.DeclareItemAsRecordAsSystem(item, web, recordDefinitionForSite, web.CurrentUser);
				currentItemRetentionSchedule = Expiration.GetCurrentItemRetentionSchedule(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930377325u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to make item {0} an in place record. Exception: {1}:\n\n{2}", item.Url, ex.Message, ex.StackTrace);
				throw;
			}
			expirationPostActions = ((currentItemRetentionSchedule != ScheduleType.Record) ? (expirationPostActions | (ExpirationPostActions.UndoCheckOutBeforeUpdate | ExpirationPostActions.KeepCheckedOutToSystem)) : ExpirationPostActions.Audit);
		}
		return expirationPostActions;
	}
}
