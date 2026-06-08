using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("D8940CF5-82DC-4ECA-B0BC-038C2C2F059C")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PolicyEventPurgingJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "PolicyEventsPurgingJob";

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.EventsPurgingJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.EventsPurgingJobTitleJobDescription);

	public PolicyEventPurgingJobDefinition()
	{
	}

	public PolicyEventPurgingJobDefinition(SPWebApplication webApp)
		: base("PolicyEventsPurgingJob", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(22110795u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Timer job started:" + ((SPPersistedObject)this).DisplayName);
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(22110796u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("Starting purging events");
		try
		{
			PurgeEvents(contentDatabase);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PurgeEvents(SPContentDatabase database)
	{
		IEnumerable<SPSiteInfo> policySites = SPComplianceUtility.GetPolicySites(database);
		SPComplianceUtility.ProcessPolicySites(policySites, "Purge compliance policy events", PurgeSiteEvents);
	}

	private void PurgeSiteEvents(SPSite site)
	{
		//IL_0076: Expected O, but got Unknown
		if (SPComplianceUtility.IsEventBasedRetentionFlightEnabled(site))
		{
			try
			{
				ULS.SendTraceTag(22110797u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Starting purging policy events for site {0}.", site.Url);
				DeleteEvents(site.RootWeb, DateTime.UtcNow.AddYears(-1));
				ULS.SendTraceTag(22110798u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Finish purging policy events for site {0}.", site.Url);
				return;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(22110799u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Failed to purge compliance policy events for site {0}. Exception: {1}", site.Url, ((object)ex2).ToString());
				return;
			}
		}
		ULS.SendTraceTag(22110800u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy event flight is not enable on this site {0}.", site.Url);
	}

	private void DeleteEvents(SPWeb web, DateTime beforeDate)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		SPList list = null;
		EcmCommonUrls.TryGetList(web, EcmCommonUrls.Id.PolicyEventList, out list);
		if (list == null)
		{
			ULS.SendTraceTag(22110801u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Policy event list doesn't exist in web {0}.", web.Url);
			return;
		}
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where> \r\n <Leq>\r\n  <FieldRef ID='{0}'/>\r\n  <Value IncludeTimeValue ='TRUE' Type ='DateTime'>{1}</Value>\r\n </Leq>\r\n</Where> <OrderBy Override='TRUE'><FieldRef Name='{0}' Ascending='TRUE'/></OrderBy>", new object[2]
		{
			"Created".ToString(),
			SPUtility.CreateISO8601DateTimeFromSystemDateTime(beforeDate)
		});
		do
		{
			SPListItemCollection items = list.GetItems(val);
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch>");
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val2 = item;
				num++;
				stringBuilder.Append("<Method>");
				stringBuilder.Append("<SetList Scope=\"Request\">" + Convert.ToString(val2.ParentList.ID) + "</SetList>");
				stringBuilder.Append("<SetVar Name=\"ID\">" + Convert.ToString(((SPItem)val2).ID) + "</SetVar>");
				stringBuilder.Append("<SetVar Name=\"Cmd\">Delete</SetVar>");
				stringBuilder.Append("</Method>");
				if (num == 500)
				{
					stringBuilder.Append("</Batch>");
					web.ProcessBatchData(stringBuilder.ToString());
					stringBuilder.Clear();
					stringBuilder.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch>");
					num = 0;
				}
			}
			stringBuilder.Append("</Batch>");
			web.ProcessBatchData(stringBuilder.ToString());
			val.ListItemCollectionPosition = items.ListItemCollectionPosition;
		}
		while (val.ListItemCollectionPosition != null);
	}
}
