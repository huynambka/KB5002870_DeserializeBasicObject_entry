using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.DocumentManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DocumentSetTemplateUpdateJobDefinition : SPWorkItemJobDefinition
{
	internal const string ContentTypeOperationString = "CT";

	internal const string SharedFieldOperationString = "SF";

	internal const string AllOperationString = "ALL";

	internal const int TimeToWaitInMinutes = 10;

	private WorkItemTimerJobState m_timerJobState;

	internal static Guid DocumentSetTemplateUpdateWorkItemGuid = new Guid("9D80DFEF-4729-420F-9855-022C28530E1E");

	internal static string DefaultTimerJobName => "DocumentSetTemplateUpdate";

	public override string DisplayName => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetTemplate_WorkitemJobName, CultureInfo.CurrentUICulture);

	public override string Description => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetTemplate_WorkitemJobDescription, CultureInfo.CurrentUICulture);

	public override bool EnableBackup => true;

	public DocumentSetTemplateUpdateJobDefinition()
	{
	}

	public DocumentSetTemplateUpdateJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return DocumentSetTemplateUpdateWorkItemGuid;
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
		TimerJobUtility timerJobUtility = new TimerJobUtility("Document Set Template Update Job", jobState);
		m_timerJobState.OnNextWorkItem(workItem);
		if (DocumentSet.ShouldSkipWorkItemTimerJob(m_timerJobState.Web, 10))
		{
			ULS.SendTraceTag(99657u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet ProcessWorkItem (template update): Skipping work item because site is not fully provisioned yet");
			return false;
		}
		return timerJobUtility.ProcessWorkItem(workItems, workItem, m_timerJobState, ProcessWorkItemCore);
	}

	private void ProcessWorkItemCore(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		SPWeb web = timerJobState.Web;
		if (web == null)
		{
			ULS.SendTraceTag(2368913u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet ProcessWorkItem (template update): the web with id {0} is null", (workItem != null) ? workItem.WebId.ToString() : string.Empty);
			return;
		}
		SPSite site = timerJobState.Site;
		if (site.CompatibilityLevel < 15)
		{
			return;
		}
		string[] array = workItem.TextPayload.Split(':');
		string operation = array[0];
		bool pushDown = bool.Parse(array[1]);
		string ctid = array[2];
		Guid guid = new Guid(array[3]);
		if (guid != Guid.Empty)
		{
			SPList val = web.Lists[guid];
			if (val != null)
			{
				ContentIterator.EnsureFieldIndexedEx(val, val.Fields[SPBuiltInFieldId.ContentTypeId], deferIndexCreation: false);
				ProcessList(val, pushDown, ctid, operation);
			}
			return;
		}
		SPSite site2 = timerJobState.Site;
		for (int i = 0; i < ((SPBaseCollection)site2.AllWebs).Count; i++)
		{
			SPWeb val2 = site2.AllWebs[i];
			try
			{
				ContentIterator contentIterator = new ContentIterator("DocsetTemplateListIterator");
				contentIterator.ProcessLists(val2.GetListsOfType((SPBaseType)1), delegate(SPList list)
				{
					try
					{
						SPField val3 = list.Fields[SPBuiltInFieldId.ContentTypeId];
						if (!ShouldSkipList(list, val3, ctid))
						{
							ContentIterator.EnsureFieldIndexedEx(list, val3, deferIndexCreation: false);
							if (ContentIterator.ListHasItemsOfContentTypeOrChild(list, ctid, null, fRecursive: true))
							{
								ProcessList(list, pushDown, ctid, operation);
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1630694251u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProcessWorkItem (template update): " + ex.Message);
					}
				}, null);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	private static void ProcessList(SPList list, bool pushDown, string ctid, string operation)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ContentIterator contentIterator = new ContentIterator("DocsetTemplateItemIterator");
		string strQuery = (pushDown ? ContentIterator.ItemsOfContentTypeOrChildQuery(ctid) : ContentIterator.ItemsOfContentTypeIdQuery(ctid));
		SPContentTypeId val = default(SPContentTypeId);
		((SPContentTypeId)(ref val))._002Ector(ctid);
		SPContentType val2 = list.ContentTypes[list.ContentTypes.BestMatch(val)];
		if (val2 != null)
		{
			DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(val2);
			DocumentSet.ProvisionListForDocSet(list, documentSetTemplate);
		}
		uint processedItems = 0u;
		DateTime now = DateTime.Now;
		if (operation.Equals("CT"))
		{
			contentIterator.ProcessListItems(list, strQuery, fRecursive: true, delegate(SPListItemCollection items)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Expected O, but got Unknown
				foreach (SPListItem item in (SPBaseCollection)items)
				{
					SPListItem val3 = item;
					try
					{
						processedItems++;
						DocumentSet.GetDocumentSet(val3.Folder).RefreshInstance();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1832284263u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProcessWorkItem (template update instance refresh): " + ex.Message);
					}
				}
			}, null);
		}
		else if (operation.Equals("SF"))
		{
			contentIterator.ProcessListItems(list, strQuery, fRecursive: true, delegate(SPListItemCollection items)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Expected O, but got Unknown
				foreach (SPListItem item2 in (SPBaseCollection)items)
				{
					SPListItem val3 = item2;
					try
					{
						processedItems++;
						DocumentSet documentSet = DocumentSet.GetDocumentSet(val3.Folder);
						DocumentSet.SyncMetadataCore(documentSet);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1832284264u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProcessWorkItem (template update metadata sync): " + ex.Message);
					}
				}
			}, null);
		}
		else if (operation.Equals("ALL"))
		{
			contentIterator.ProcessListItems(list, strQuery, fRecursive: true, delegate(SPListItemCollection items)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Expected O, but got Unknown
				foreach (SPListItem item3 in (SPBaseCollection)items)
				{
					SPListItem val3 = item3;
					try
					{
						processedItems++;
						DocumentSet documentSet = DocumentSet.GetDocumentSet(val3.Folder);
						documentSet.RefreshInstance();
						DocumentSet.SyncMetadataCore(documentSet);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1832284265u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProcessWorkItem (template update all): " + ex.Message);
					}
				}
			}, null);
		}
		DateTime now2 = DateTime.Now;
		TimeSpan timeSpan = now2 - now;
		double num = ((timeSpan.TotalSeconds > 0.0) ? ((double)processedItems / timeSpan.TotalSeconds) : 0.0);
		ULS.SendTraceTag(299158u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "DocumentSet ProcessWorkItem (updated {0} items in {1} seconds for a rate of {2} items/second)", new object[3] { processedItems, timeSpan.TotalSeconds, num }));
	}

	private static bool ShouldSkipList(SPList list, SPField contentTypeIdField, string ctid)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if ((int)list.BaseTemplate == 850)
		{
			result = true;
		}
		else if (!contentTypeIdField.Indexed)
		{
			result = true;
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(ctid);
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val2 = item;
				SPContentTypeId id = val2.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(val) || val2.Id == val)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}
}
