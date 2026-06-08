using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.DocumentManagement.Internal;

[Guid("2218CBCA-5F53-4399-BD8A-4183FADCC426")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocIdWorkItemJobDefinition : SPWorkItemJobDefinition
{
	internal const string WorkitemSchedule = "daily between 22:00:00 and 22:30:00";

	private WorkItemTimerJobState m_timerJobState;

	public override string DisplayName => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_WorkitemJobName, CultureInfo.CurrentUICulture);

	public override string Description => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_WorkitemJobDescription, CultureInfo.CurrentUICulture);

	public override bool EnableBackup => true;

	public static Guid DocIdWIType => new Guid("A83644F5-78DB-4F95-9A9D-25238862048C");

	public static string DocIdWorkItemJobName => "DocIdAssignment";

	internal static void Register(SPWebApplication webApp)
	{
		DocIdWorkItemJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<DocIdWorkItemJobDefinition>(DocIdWorkItemJobName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			DocIdWorkItemJobDefinition docIdWorkItemJobDefinition = new DocIdWorkItemJobDefinition(webApp);
			((SPJobDefinition)docIdWorkItemJobDefinition).Schedule = SPSchedule.FromString("daily between 22:00:00 and 22:30:00");
			((SPPersistedObject)docIdWorkItemJobDefinition).Update();
			ULS.SendTraceTag(926446193u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "'Document ID Assignment' Job definition created", null);
		}
		else
		{
			ULS.SendTraceTag(926446194u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "'Document ID Assignment' Job definition already exists", null);
		}
	}

	public DocIdWorkItemJobDefinition()
	{
	}

	public DocIdWorkItemJobDefinition(SPWebApplication webApplication)
		: base(DocIdWorkItemJobName, webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return DocIdWIType;
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(913011572u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "'Document ID Assignment' Timer Job has started");
		m_timerJobState = new WorkItemTimerJobState(fetchWeb: true);
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		finally
		{
			m_timerJobState.Dispose();
			m_timerJobState = null;
		}
		ULS.SendTraceTag(1664104298u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "'Document ID Assignment' Timer Job has finished");
	}

	protected override bool ProcessWorkItem(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		Crawler crawler = new Crawler(jobState);
		crawler.CancellationGranularity = IterationGranularity.Item;
		crawler.ResumeGranularity = IterationGranularity.List;
		crawler.DisableEventFiring = true;
		return crawler.ProcessWorkItem(workItems, workItem, m_timerJobState, crawler.ProcessSingleWorkItem);
	}
}
