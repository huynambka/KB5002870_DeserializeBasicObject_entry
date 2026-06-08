using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPAnnouncementsEmailHandler : SPEmailHandler
{
	private SPList m_List;

	public SPAnnouncementsEmailHandler(SPList list)
	{
		m_List = list;
	}

	public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
	{
		object obj = m_List.RootFolder.Properties["vti_emailsavemeetings"];
		if ((obj == null || 1 != (int)obj) && SPEmailHandler.IsMeetingInvitation(message))
		{
			return SPEmailHandlerResult.DeleteMessageNow;
		}
		SPBasePermissions acutalPermission = SPBasePermissions.FullMask;
		SPUser user = SPEmailHandler.EnsureUserAndCheckPermissions(m_List, null, m_List.ParentWeb, message.Sender, SPBasePermissions.AddListItems, out acutalPermission);
		SPListItem sPListItem = m_List.GetItems(SPQuery.TrivialQuery).Add();
		SPEmailHandler.SetUserIdFields(message.Sender, user, sPListItem);
		SPEmailHandler.SetStandardHeaderFields(message, sPListItem);
		SPEmailHandler.SetHeaderField(message, "subject", sPListItem, SPBuiltInFieldId.Title, truncate: true, htmlEncode: false);
		Dictionary<string, string> cidMap = new Dictionary<string, string>();
		try
		{
			sPListItem["Body"] = message.GetHtmlBodyAndInlineImageCids(cidMap);
		}
		catch (ArgumentException)
		{
		}
		object obj2 = m_List.RootFolder.Properties["vti_emailsaveoriginal"];
		if (obj2 != null && 0 != (int)obj2)
		{
			SPEmailHandler.SaveOriginalMessageAsAttachment(message, sPListItem);
		}
		SPEmailHandler.ProcessAttachmentsAndUpdateItem(message, sPListItem, cidMap, 0 == (acutalPermission & SPBasePermissions.AddAndCustomizePages));
		return SPEmailHandlerResult.DeleteMessageNow;
	}

	public override void EnsureFields()
	{
		SPFieldCollection fields = m_List.Fields;
		Guid[] emailFields = SPEmailHandler.EmailFields;
		foreach (Guid fieldGuid in emailFields)
		{
			SPEmailHandler.EnsureField(fields, fieldGuid);
		}
	}

	public override void FinishBatch()
	{
	}

	public override void LogSuccess()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEANNOUNCEMENTS);
	}

	public override void LogFailure()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNANNOUNCEMENTS);
	}
}
