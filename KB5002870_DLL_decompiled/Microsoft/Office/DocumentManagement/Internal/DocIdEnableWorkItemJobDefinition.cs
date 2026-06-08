using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.DocumentManagement.Internal;

[Guid("35F12C29-BD7B-4735-91D7-345F620DCCB7")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocIdEnableWorkItemJobDefinition : SPWorkItemJobDefinition
{
	internal delegate void CodeToRunWithSaveConflictRetries(SPSite site);

	internal const string WorkitemSchedule = "daily between 21:30:00 and 21:50:00";

	private WorkItemTimerJobState m_timerJobState;

	public override string DisplayName => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_EnableWorkitemJobName, CultureInfo.CurrentUICulture);

	public override string Description => DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_EnableWorkitemJobDescription, CultureInfo.CurrentUICulture);

	public override bool EnableBackup => true;

	public static Guid DocIdEnableWIType => new Guid("749FED41-4F86-4277-8ECE-289FBF18884F");

	public static string DocIdEnableWorkItemJobName => "DocIdEnable";

	internal static void Register(SPWebApplication webApp)
	{
		DocIdEnableWorkItemJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<DocIdEnableWorkItemJobDefinition>(DocIdEnableWorkItemJobName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			DocIdEnableWorkItemJobDefinition docIdEnableWorkItemJobDefinition = new DocIdEnableWorkItemJobDefinition(webApp);
			((SPJobDefinition)docIdEnableWorkItemJobDefinition).Schedule = SPSchedule.FromString("daily between 21:30:00 and 21:50:00");
			((SPPersistedObject)docIdEnableWorkItemJobDefinition).Update();
			ULS.SendTraceTag(926446189u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "'Document ID Enable' Job definition created", null);
		}
		else
		{
			ULS.SendTraceTag(926446190u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "'Document ID Enable' Job definition already exists", null);
		}
	}

	public DocIdEnableWorkItemJobDefinition()
	{
	}

	public DocIdEnableWorkItemJobDefinition(SPWebApplication webApplication)
		: base(DocIdEnableWorkItemJobName, webApplication)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override Guid WorkItemType()
	{
		return DocIdEnableWIType;
	}

	private static void UpdateContentType(SPSite site, SPContentTypeId ctid, bool fEnable, bool forSyndication, bool updateChildren)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		string ctName = "_UNDEFINED_";
		bool flag = false;
		CodeToRunWithSaveConflictRetries codeToRunWithSaveConflictRetries = delegate(SPSite newSite)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			SPContentType val2 = newSite.RootWeb.ContentTypes[ctid];
			ctName = val2.Name;
			DocumentId.RegisterUnregisterFields(val2, fEnable);
			DocumentId.RegisterUnregisterEventHandlers(val2, fEnable);
			ULS.SendTraceTag(1668182322u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: Starting {0} CT Update; site='{1}'", ctName, site.Url);
			if (forSyndication)
			{
				val2.UpdateIncludingSealedAndReadOnly(updateChildren);
			}
			else
			{
				val2.UpdateIncludingSealedAndReadOnly(true);
			}
		};
		try
		{
			codeToRunWithSaveConflictRetries(site);
		}
		catch (Exception ex)
		{
			flag = ex is SPException;
			if (!EventReceiverUtility.IsVersionConflictException(ex))
			{
				ULS.SendTraceTag(1681011305u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Document ID Enable: Updating {0} CT FAILED; site='{1}', EXCEPTION '{2}', stack: {3}", ctName, site.Url, ex.Message, ex.StackTrace);
				if (!flag)
				{
					throw;
				}
			}
			if (!flag)
			{
				SPSite val = new SPSite(site.ID);
				try
				{
					codeToRunWithSaveConflictRetries(val);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(1714894193u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Document ID Enable: Updated {0} CT with ERRORS, proceeding anyway; site='{1}'", ctName, site.Url);
		}
		else
		{
			ULS.SendTraceTag(1668182323u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: Updated {0} CT OK; site='{1}'", ctName, site.Url);
		}
	}

	internal static void UpdateSyndicatedCt(SPSite site, SPContentTypeId ctid, bool assignmentEnabledOnSite, bool updateChildren)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UpdateContentType(site, ctid, assignmentEnabledOnSite, forSyndication: true, updateChildren);
	}

	internal static void EnableAssignment(SPSite site, string prefix, bool fEnable, bool fScheduleAssignment, bool fOverwriteExisting, bool fDocsetCtUpdateOnly)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1668182320u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: EnableAssignment - entering");
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.RootWeb == null || site.RootWeb.ContentTypes == null)
		{
			throw new ArgumentException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_MissingProps, CultureInfo.InvariantCulture));
		}
		if (fEnable && !fDocsetCtUpdateOnly && !DocumentId.IsFeatureEnabled(site))
		{
			throw new InvalidOperationException("Assignment cannot be enabled with the feature deactivated");
		}
		ULS.SendTraceTag(1668182321u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: EnableAssignment - params OK; site='{0}', fEnable={1}, fSchedule={2}, fOverwrite={3}, fDocsetsOnly={4}", site.Url, fEnable, fScheduleAssignment, fOverwriteExisting, fDocsetCtUpdateOnly);
		if (!fDocsetCtUpdateOnly)
		{
			UpdateContentType(site, SPBuiltInContentTypeId.Document, fEnable, forSyndication: false, updateChildren: true);
		}
		SPContentType val = null;
		try
		{
			val = site.RootWeb.ContentTypes[DlcContentTypeIds.DocumentSet];
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963535664u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Document ID EnableAssignment Document Set CT not found: {0}", ex.Message);
		}
		if (val != null && (!fDocsetCtUpdateOnly || DocumentId.IsAssignmentEnabled(site)))
		{
			UpdateContentType(site, DlcContentTypeIds.DocumentSet, fEnable, forSyndication: false, updateChildren: true);
		}
		if (!fDocsetCtUpdateOnly)
		{
			if (!string.IsNullOrEmpty(prefix))
			{
				OobProvider.SetSitePrefix(site, prefix);
			}
			else if (fEnable)
			{
				DocumentId.EnsureOobPrefix(site);
			}
			DocumentId.SetAssignmentProperty(site, fEnable);
			if (fEnable && fScheduleAssignment)
			{
				ULS.SendTraceTag(1668182325u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: scheduling an assignment work item; site='{0}'", site.Url);
				DocIdWorkitem.StartWorkitem(site, fOverwriteExisting);
			}
		}
		ULS.SendTraceTag(1668182326u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: leaving; site='{0}'", site.Url);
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
		ULS.SendTraceTag(1680892471u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ProcessWorkItem for site GUID {0}", workItem.SiteId.ToString());
		TimerJobUtility timerJobUtility = new TimerJobUtility("Document ID Enable/Disable Job", jobState);
		return timerJobUtility.ProcessWorkItem(workItems, workItem, m_timerJobState, ProcessWorkItemCore);
	}

	private void ProcessWorkItemCore(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		ULS.SendTraceTag(1668182327u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ProcessWorkItemCore enter");
		string url = timerJobState.Site.Url;
		try
		{
			DocIdEnableWorkitem docIdEnableWorkitem;
			using (StringReader textReader = new StringReader(workItem.TextPayload))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(DocIdEnableWorkitem));
				docIdEnableWorkitem = xmlSerializer.Deserialize(textReader) as DocIdEnableWorkitem;
			}
			ULS.SendTraceTag(1668182328u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ProcessWorkItemCore started for site {0}: prefix={1}, enable={2}, schedule={3}, overwrite={4}", url, docIdEnableWorkitem.prefix, docIdEnableWorkitem.fEnable, docIdEnableWorkitem.fScheduleAssignment, docIdEnableWorkitem.fOverwriteExisting);
			EnableAssignment(timerJobState.Site, docIdEnableWorkitem.prefix, docIdEnableWorkitem.fEnable, docIdEnableWorkitem.fScheduleAssignment, docIdEnableWorkitem.fOverwriteExisting, docIdEnableWorkitem.fDocsetCtUpdateOnly);
			ULS.SendTraceTag(1647933539u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ProcessWorkItemCore finished OK, site {0}", url);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926446192u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ProcessWorkItemCore !EXCEPTION!: site {0}, ex: {1}", url, ex);
		}
	}
}
