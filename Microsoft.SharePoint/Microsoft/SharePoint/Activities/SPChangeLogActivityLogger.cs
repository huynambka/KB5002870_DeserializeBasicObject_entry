using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200025E RID: 606
	internal class SPChangeLogActivityLogger : IActivityLogger
	{
		// Token: 0x06001EE9 RID: 7913 RVA: 0x001D239A File Offset: 0x001D059A
		public void LogHashtagActivity(SPListItem listItem, string hashtagValue)
		{
			this.AddToStore(listItem, SPChangeCollection.SPChangeTypeSQL.Activity, SPChangeCollection.SPChangeObjectType.Item, SPChangeActivityType.Hashtag, hashtagValue);
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x001D23AB File Offset: 0x001D05AB
		public void LogSpotlightActivity(SPListItem listItem)
		{
			this.AddToStore(listItem, SPChangeCollection.SPChangeTypeSQL.Activity, SPChangeCollection.SPChangeObjectType.Item, SPChangeActivityType.Spotlight, null);
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x001D23BC File Offset: 0x001D05BC
		public void LogCommentActivity(SPListItem listItem)
		{
			this.AddToStore(listItem, SPChangeCollection.SPChangeTypeSQL.Activity, SPChangeCollection.SPChangeObjectType.Item, SPChangeActivityType.Comment, null);
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x001D23D0 File Offset: 0x001D05D0
		private void AddToStore(SPListItem listItem, SPChangeCollection.SPChangeTypeSQL changeType, SPChangeCollection.SPChangeObjectType objectType, SPChangeActivityType activityType, string activityData)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			SqlParameter sqlParameter = null;
			SPSite site = listItem.Web.Site;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_LogChangeEx(new Guid?(site.ID), new Guid?(listItem.Web.ID), new Guid?(listItem.ParentList.ID), new int?(listItem.ID), new Guid?(listItem.UniqueId), null, null, new int?((int)activityType), null, listItem.Url, listItem.Name, new int?((int)changeType), new int?((int)objectType), null, null, listItem.Web.CurrentUser.Name, null, null, out sqlParameter, null, activityData, null, new bool?(true), new int?(listItem.Web.CurrentUser.ID), new bool?(false), null, null, null))
			{
				if (!site.ContentDatabase.SupportsLogChangeExWithLogACL && spsqlCommand.Parameters.Contains("@LogACL"))
				{
					spsqlCommand.Parameters.RemoveAt("@LogACL");
				}
				if (!site.ContentDatabase.SupportsEventModifiedById && spsqlCommand.Parameters.Contains("@ModifiedById"))
				{
					spsqlCommand.Parameters.RemoveAt("@ModifiedById");
				}
				if (!site.ContentDatabase.SupportsActivities && spsqlCommand.Parameters.Contains("@bLogActivity"))
				{
					spsqlCommand.Parameters.RemoveAt("@bLogActivity");
				}
				if (!site.ContentDatabase.SupportsAclCache)
				{
					if (spsqlCommand.Parameters.Contains("@AclScopeId"))
					{
						spsqlCommand.Parameters.RemoveAt("@AclScopeId");
					}
					if (spsqlCommand.Parameters.Contains("@AclVersion"))
					{
						spsqlCommand.Parameters.RemoveAt("@AclVersion");
					}
				}
				if (!site.ContentDatabase.SupportsFolderComplianceTag && spsqlCommand.Parameters.Contains("@Int2"))
				{
					spsqlCommand.Parameters.RemoveAt("@Int2");
				}
				site.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}
	}
}
