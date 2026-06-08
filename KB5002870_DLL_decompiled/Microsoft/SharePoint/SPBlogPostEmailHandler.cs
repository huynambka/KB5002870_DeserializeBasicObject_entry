using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPBlogPostEmailHandler : SPEmailHandler
{
	private SPList m_List;

	public SPBlogPostEmailHandler(SPList list)
	{
		m_List = list;
	}

	public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
	{
		SPBasePermissions acutalPermission = SPBasePermissions.EmptyMask;
		SPUser user = SPEmailHandler.EnsureUserAndCheckPermissions(m_List, null, m_List.ParentWeb, message.Sender, SPBasePermissions.AddListItems, out acutalPermission);
		SPQuery trivialQuery = SPQuery.TrivialQuery;
		trivialQuery.DatesInUtc = true;
		SPListItem sPListItem = m_List.GetItems(trivialQuery).Add();
		SPEmailHandler.SetUserIdFields(message.Sender, user, sPListItem);
		SPEmailHandler.SetStandardHeaderFields(message, sPListItem);
		sPListItem["PublishedDate"] = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
		sPListItem["Title"] = message.Headers["subject"];
		Dictionary<string, string> cidMap = new Dictionary<string, string>();
		try
		{
			sPListItem["Body"] = message.GetHtmlBodyAndInlineImageCids(cidMap);
		}
		catch (ArgumentException)
		{
		}
		SPEmailHandler.ProcessAttachmentsAndUpdateItem(message, sPListItem, cidMap, 0 == (acutalPermission & SPBasePermissions.AddAndCustomizePages));
		object obj = m_List.RootFolder.Properties["vti_emailautoapprove"];
		if (obj != null && 1 == (int)obj && m_List.EnableModeration && m_List.DoesUserHavePermissions(user, SPBasePermissions.ApproveItems))
		{
			sPListItem["_ModerationStatus"] = 0;
		}
		sPListItem.SystemUpdate();
		return SPEmailHandlerResult.DeleteMessageNow;
	}

	public override void FinishBatch()
	{
	}

	public override void LogSuccess()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEBLOG);
	}

	public override void LogFailure()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNBLOG);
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
}
