using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.DocumentManagement.Internal;

[Guid("422025DD-9BAB-4f49-A740-F27FC1746A05")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DocumentSetMetadataSyncJobDefinition : SPWorkItemJobDefinition
{
	internal const int TimeToWaitInMinutes = 10;

	private WorkItemTimerJobState m_timerJobState;

	private static Guid s_guidUseSPResourcePath = new Guid("{258DEC67-2CB4-4C0B-BF64-6D7B9EFCAC5F}");

	internal static Guid DocumentSetMetadataSyncWorkItemGuid => new Guid("FC4C2610-25F1-4fe8-8E90-D132E16C2D91");

	internal static string DefaultTimerJobName => "DocumentSetMetadataSync";

	public override string DisplayName => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetSync_WorkitemJobName, CultureInfo.CurrentUICulture);

	public override string Description => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetSync_WorkitemJobDescription, CultureInfo.CurrentUICulture);

	public override bool EnableBackup => true;

	public DocumentSetMetadataSyncJobDefinition()
	{
	}

	public DocumentSetMetadataSyncJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return DocumentSetMetadataSyncWorkItemGuid;
	}

	public override void Execute(SPJobState jobState)
	{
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
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		TimerJobUtility timerJobUtility = new TimerJobUtility("Document Set Metadata Sync Job", jobState);
		m_timerJobState.OnNextWorkItem(workItem);
		if (DocumentSet.ShouldSkipWorkItemTimerJob(m_timerJobState.Web, 10))
		{
			ULS.SendTraceTag(2214017u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet ProcessWorkItem (metadata sync): Skipping work item because site is not fully provisioned yet");
			return false;
		}
		return timerJobUtility.ProcessWorkItem(workItems, workItem, m_timerJobState, ProcessWorkItemCore);
	}

	private void ProcessWorkItemCore(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = timerJobState.Web;
		if (web != null)
		{
			if (workItem.TextPayload.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
			{
				SPContentTypeId val = default(SPContentTypeId);
				((SPContentTypeId)(ref val))._002Ector(workItem.TextPayload);
				SPContentType val2 = web.AvailableContentTypes[val];
				if (val2 != null)
				{
					IList<SPContentTypeUsage> usages = SPContentTypeUsage.GetUsages(val2);
					{
						foreach (SPContentTypeUsage item in usages)
						{
							if (item.IsUrlToList)
							{
								SPList val3 = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSetMetadataSyncJobDefinition.ProcessWorkItemCoreKillSwitchId")) ? web.GetList(item.Url) : web.GetList(SPResourcePath.FromDecodedUrl(item.Url)));
								SPContentType ct = val3.ContentTypes[item.Id];
								DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(ct);
								DocumentSet.ProvisionListForDocSet(val3, documentSetTemplate);
							}
						}
						return;
					}
				}
				ULS.SendTraceTag(1832284266u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProcessWorkItem (list-reprovisioning): Document Set content type missing.");
			}
			else
			{
				string textPayload = workItem.TextPayload;
				SPFolder folder = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "VideoPlayerPageControl.OnLoadKillSwitchId")) ? web.GetFolder(textPayload) : web.GetFolder(SPResourcePath.FromLegacyUrl(textPayload)));
				DocumentSet documentSet = DocumentSet.GetDocumentSet(folder);
				DocumentSet.SyncMetadataCore(documentSet);
			}
		}
		else
		{
			ULS.SendTraceTag(2368914u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet ProcessWorkItem (metadata sync): the web with id {0} is null", (workItem != null) ? workItem.WebId.ToString() : string.Empty);
		}
	}
}
