using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001261 RID: 4705
	internal class SPAnnouncementsEmailHandler : SPEmailHandler
	{
		// Token: 0x0600BA89 RID: 47753 RVA: 0x004BC023 File Offset: 0x004BA223
		public SPAnnouncementsEmailHandler(SPList list)
		{
			this.m_List = list;
		}

		// Token: 0x0600BA8A RID: 47754 RVA: 0x004BC034 File Offset: 0x004BA234
		public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
		{
			object obj = this.m_List.RootFolder.Properties["vti_emailsavemeetings"];
			if ((obj == null || 1 != (int)obj) && SPEmailHandler.IsMeetingInvitation(message))
			{
				return SPEmailHandlerResult.DeleteMessageNow;
			}
			SPBasePermissions spbasePermissions = SPBasePermissions.FullMask;
			SPUser spuser = SPEmailHandler.EnsureUserAndCheckPermissions(this.m_List, null, this.m_List.ParentWeb, message.Sender, SPBasePermissions.AddListItems, out spbasePermissions);
			SPListItem splistItem = this.m_List.GetItems(SPQuery.TrivialQuery).Add();
			SPEmailHandler.SetUserIdFields(message.Sender, spuser, splistItem);
			SPEmailHandler.SetStandardHeaderFields(message, splistItem);
			SPEmailHandler.SetHeaderField(message, "subject", splistItem, SPBuiltInFieldId.Title, true, false);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			try
			{
				splistItem["Body"] = message.GetHtmlBodyAndInlineImageCids(dictionary);
			}
			catch (ArgumentException)
			{
			}
			object obj2 = this.m_List.RootFolder.Properties["vti_emailsaveoriginal"];
			bool flag = obj2 != null && 0 != (int)obj2;
			if (flag)
			{
				SPEmailHandler.SaveOriginalMessageAsAttachment(message, splistItem);
			}
			SPEmailHandler.ProcessAttachmentsAndUpdateItem(message, splistItem, dictionary, SPBasePermissions.EmptyMask == (spbasePermissions & SPBasePermissions.AddAndCustomizePages));
			return SPEmailHandlerResult.DeleteMessageNow;
		}

		// Token: 0x0600BA8B RID: 47755 RVA: 0x004BC16C File Offset: 0x004BA36C
		public override void EnsureFields()
		{
			SPFieldCollection fields = this.m_List.Fields;
			foreach (Guid guid in SPEmailHandler.EmailFields)
			{
				SPEmailHandler.EnsureField(fields, guid);
			}
		}

		// Token: 0x0600BA8C RID: 47756 RVA: 0x004BC1AD File Offset: 0x004BA3AD
		public override void FinishBatch()
		{
		}

		// Token: 0x0600BA8D RID: 47757 RVA: 0x004BC1AF File Offset: 0x004BA3AF
		public override void LogSuccess()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEANNOUNCEMENTS);
		}

		// Token: 0x0600BA8E RID: 47758 RVA: 0x004BC1BB File Offset: 0x004BA3BB
		public override void LogFailure()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNANNOUNCEMENTS);
		}

		// Token: 0x04006DEE RID: 28142
		private SPList m_List;
	}
}
