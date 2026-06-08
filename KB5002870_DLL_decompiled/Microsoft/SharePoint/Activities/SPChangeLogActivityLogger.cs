using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

internal class SPChangeLogActivityLogger : IActivityLogger
{
	public void LogHashtagActivity(SPListItem listItem, string hashtagValue)
	{
		AddToStore(listItem, SPChangeCollection.SPChangeTypeSQL.Activity, SPChangeCollection.SPChangeObjectType.Item, SPChangeActivityType.Hashtag, hashtagValue);
	}

	public void LogSpotlightActivity(SPListItem listItem)
	{
		AddToStore(listItem, SPChangeCollection.SPChangeTypeSQL.Activity, SPChangeCollection.SPChangeObjectType.Item, SPChangeActivityType.Spotlight, null);
	}

	public void LogCommentActivity(SPListItem listItem)
	{
		AddToStore(listItem, SPChangeCollection.SPChangeTypeSQL.Activity, SPChangeCollection.SPChangeObjectType.Item, SPChangeActivityType.Comment, null);
	}

	private void AddToStore(SPListItem listItem, SPChangeCollection.SPChangeTypeSQL changeType, SPChangeCollection.SPChangeObjectType objectType, SPChangeActivityType activityType, string activityData)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		SqlParameter NewEventId = null;
		SPSite site = listItem.Web.Site;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_LogChangeEx(site.ID, listItem.Web.ID, listItem.ParentList.ID, listItem.ID, listItem.UniqueId, null, null, (int)activityType, null, listItem.Url, listItem.Name, (int)changeType, (int)objectType, null, null, listItem.Web.CurrentUser.Name, null, null, out NewEventId, null, activityData, null, true, listItem.Web.CurrentUser.ID, false, null, null, null);
		if (!site.ContentDatabase.SupportsLogChangeExWithLogACL && sPSqlCommand.Parameters.Contains("@LogACL"))
		{
			sPSqlCommand.Parameters.RemoveAt("@LogACL");
		}
		if (!site.ContentDatabase.SupportsEventModifiedById && sPSqlCommand.Parameters.Contains("@ModifiedById"))
		{
			sPSqlCommand.Parameters.RemoveAt("@ModifiedById");
		}
		if (!site.ContentDatabase.SupportsActivities && sPSqlCommand.Parameters.Contains("@bLogActivity"))
		{
			sPSqlCommand.Parameters.RemoveAt("@bLogActivity");
		}
		if (!site.ContentDatabase.SupportsAclCache)
		{
			if (sPSqlCommand.Parameters.Contains("@AclScopeId"))
			{
				sPSqlCommand.Parameters.RemoveAt("@AclScopeId");
			}
			if (sPSqlCommand.Parameters.Contains("@AclVersion"))
			{
				sPSqlCommand.Parameters.RemoveAt("@AclVersion");
			}
		}
		if (!site.ContentDatabase.SupportsFolderComplianceTag && sPSqlCommand.Parameters.Contains("@Int2"))
		{
			sPSqlCommand.Parameters.RemoveAt("@Int2");
		}
		site.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}
}
