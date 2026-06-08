using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012B3 RID: 4787
	internal class SPBlogPostEmailHandler : SPEmailHandler
	{
		// Token: 0x0600BD7B RID: 48507 RVA: 0x004CBF92 File Offset: 0x004CA192
		public SPBlogPostEmailHandler(SPList list)
		{
			this.m_List = list;
		}

		// Token: 0x0600BD7C RID: 48508 RVA: 0x004CBFA4 File Offset: 0x004CA1A4
		public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			SPUser spuser = SPEmailHandler.EnsureUserAndCheckPermissions(this.m_List, null, this.m_List.ParentWeb, message.Sender, SPBasePermissions.AddListItems, out spbasePermissions);
			SPQuery trivialQuery = SPQuery.TrivialQuery;
			trivialQuery.DatesInUtc = true;
			SPListItem splistItem = this.m_List.GetItems(trivialQuery).Add();
			SPEmailHandler.SetUserIdFields(message.Sender, spuser, splistItem);
			SPEmailHandler.SetStandardHeaderFields(message, splistItem);
			splistItem["PublishedDate"] = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
			splistItem["Title"] = message.Headers["subject"];
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			try
			{
				splistItem["Body"] = message.GetHtmlBodyAndInlineImageCids(dictionary);
			}
			catch (ArgumentException)
			{
			}
			SPEmailHandler.ProcessAttachmentsAndUpdateItem(message, splistItem, dictionary, SPBasePermissions.EmptyMask == (spbasePermissions & SPBasePermissions.AddAndCustomizePages));
			object obj = this.m_List.RootFolder.Properties["vti_emailautoapprove"];
			bool flag = obj != null && 1 == (int)obj;
			if (flag && this.m_List.EnableModeration && this.m_List.DoesUserHavePermissions(spuser, SPBasePermissions.ApproveItems))
			{
				splistItem["_ModerationStatus"] = 0;
			}
			splistItem.SystemUpdate();
			return SPEmailHandlerResult.DeleteMessageNow;
		}

		// Token: 0x0600BD7D RID: 48509 RVA: 0x004CC0F0 File Offset: 0x004CA2F0
		public override void FinishBatch()
		{
		}

		// Token: 0x0600BD7E RID: 48510 RVA: 0x004CC0F2 File Offset: 0x004CA2F2
		public override void LogSuccess()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEBLOG);
		}

		// Token: 0x0600BD7F RID: 48511 RVA: 0x004CC0FE File Offset: 0x004CA2FE
		public override void LogFailure()
		{
			SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNBLOG);
		}

		// Token: 0x0600BD80 RID: 48512 RVA: 0x004CC10C File Offset: 0x004CA30C
		public override void EnsureFields()
		{
			SPFieldCollection fields = this.m_List.Fields;
			foreach (Guid guid in SPEmailHandler.EmailFields)
			{
				SPEmailHandler.EnsureField(fields, guid);
			}
		}

		// Token: 0x04006F81 RID: 28545
		private SPList m_List;
	}
}
