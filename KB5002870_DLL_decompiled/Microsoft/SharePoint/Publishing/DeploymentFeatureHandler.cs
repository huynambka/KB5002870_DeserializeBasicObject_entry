using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DeploymentFeatureHandler : SPFeatureReceiver
{
	private class FieldInfo
	{
		private string oldName;

		private string newName;

		private bool fieldRequired;

		private bool fieldReadOnly;

		private bool fieldSortable;

		private bool fieldSealed;

		private bool fieldHidden;

		private bool fieldIndexed;

		private SPFieldType fieldType;

		internal string OldName => oldName;

		internal string NewName => newName;

		internal SPFieldType FieldType => fieldType;

		internal bool FieldRequired => fieldRequired;

		internal bool FieldReadOnly => fieldReadOnly;

		internal bool FieldSortable => fieldSortable;

		internal bool FieldSealed => fieldSealed;

		internal bool FieldHidden => fieldHidden;

		internal bool FieldIndexed => fieldIndexed;

		internal FieldInfo(string inOldName, string inNewName, SPFieldType inFieldType, bool inFieldRequired, bool inFieldReadOnly, bool inFieldSortable, bool inFieldSealed, bool inFieldHidden, bool inFieldIndexed)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			oldName = inOldName;
			newName = inNewName;
			fieldType = inFieldType;
			fieldRequired = inFieldRequired;
			fieldReadOnly = inFieldReadOnly;
			fieldSortable = inFieldSortable;
			fieldSealed = inFieldSealed;
			fieldHidden = inFieldHidden;
			fieldIndexed = inFieldIndexed;
		}
	}

	private delegate T ConverterDelegate<T>(SPListItem item, string fieldName, SPLog log);

	internal const string PathsListUrl = "Lists/Content Deployment Paths";

	internal const string JobsListUrl = "Lists/Content Deployment Jobs";

	internal const string JobReportListUrl = "Lists/Job Reports";

	private static readonly FieldInfo PathsListIdField = new FieldInfo("ItemId", "ItemId_Guid", (SPFieldType)14, inFieldRequired: true, inFieldReadOnly: true, inFieldSortable: true, inFieldSealed: false, inFieldHidden: false, inFieldIndexed: true);

	private static readonly FieldInfo[] FieldsToUpdateForPathsList = new FieldInfo[1] { PathsListIdField };

	private static readonly FieldInfo JobsListIdField = new FieldInfo("ItemId", "ItemId_Guid", (SPFieldType)14, inFieldRequired: true, inFieldReadOnly: true, inFieldSortable: true, inFieldSealed: false, inFieldHidden: false, inFieldIndexed: true);

	private static readonly FieldInfo[] FieldsToUpdateForJobsList = new FieldInfo[1] { JobsListIdField };

	private static readonly FieldInfo ReportsListJobIdField = new FieldInfo("JobId", "JobId_Guid", (SPFieldType)14, inFieldRequired: true, inFieldReadOnly: true, inFieldSortable: true, inFieldSealed: false, inFieldHidden: false, inFieldIndexed: true);

	private static readonly FieldInfo[] FieldsToUpdateForReportsList = new FieldInfo[1] { ReportsListJobIdField };

	private static readonly FieldInfo PathsListNameField = new FieldInfo("Name", "Name", (SPFieldType)2, inFieldRequired: true, inFieldReadOnly: true, inFieldSortable: true, inFieldSealed: false, inFieldHidden: false, inFieldIndexed: false);

	private static readonly FieldInfo JobsListNameField = new FieldInfo("Name", "Name", (SPFieldType)2, inFieldRequired: true, inFieldReadOnly: true, inFieldSortable: true, inFieldSealed: false, inFieldHidden: false, inFieldIndexed: false);

	private static readonly FieldInfo JobsListPathIdField = new FieldInfo("PathId", "PathId", (SPFieldType)2, inFieldRequired: true, inFieldReadOnly: true, inFieldSortable: true, inFieldSealed: false, inFieldHidden: false, inFieldIndexed: false);

	private static readonly FieldInfo[] FieldsToUnIndexForPathsList = new FieldInfo[1] { PathsListNameField };

	private static readonly FieldInfo[] FieldsToUnIndexForJobsList = new FieldInfo[2] { JobsListNameField, JobsListPathIdField };

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		ULS.SendTraceTag(892565865u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeployment FeatureActivated: start");
		SPSite adminSite = Store.GetAdminSite();
		try
		{
			SPWeb rootWeb = adminSite.RootWeb;
			EnsureContentDeploymentPathsList(rootWeb);
			EnsureContentDeploymentJobList(rootWeb);
			EnsureJobReportList(rootWeb);
		}
		finally
		{
			((IDisposable)adminSite)?.Dispose();
		}
		ULS.SendTraceTag(892565866u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeployment FeatureActivated: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(892565867u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeployment FeatureDeactivating: start");
		SPSite adminSite = Store.GetAdminSite();
		try
		{
			SPWeb rootWeb = adminSite.RootWeb;
			bool allowUnsafeUpdates = false;
			try
			{
				allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
				rootWeb.AllowUnsafeUpdates = true;
				RemoveList(rootWeb, "Lists/Content Deployment Paths");
				RemoveList(rootWeb, "Lists/Content Deployment Jobs");
				RemoveList(rootWeb, "Lists/Job Reports");
			}
			catch
			{
				throw;
			}
			finally
			{
				rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		finally
		{
			((IDisposable)adminSite)?.Dispose();
		}
		ULS.SendTraceTag(892565868u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeployment FeatureDeactivating: end");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	internal static void EnsureFeatureEnabled()
	{
		bool flag = false;
		SPSite adminSite = Store.GetAdminSite();
		try
		{
			SPWeb rootWeb = adminSite.RootWeb;
			if (rootWeb != null)
			{
				flag = rootWeb.Features[FeatureIds.Deployment] != null;
			}
		}
		finally
		{
			((IDisposable)adminSite)?.Dispose();
		}
		if (!flag)
		{
			ULS.SendTraceTag(892565869u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeployment feature is not activated, excepting.");
			throw new ContentDeploymentException(Resources.GetString("CDErrorDeployNoFeatureActivated"));
		}
	}

	internal static void RemoveList(SPWeb rootWeb, string listUrl)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		CommonUtilities.ConfirmNotNull(listUrl, "listUrl");
		ULS.SendTraceTag(892565870u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "RemoveList: Start - removing '{0}' list", listUrl);
		SPList list = null;
		CommonUtilities.TryGetListByUrl(rootWeb, listUrl, out list);
		if (list != null && list.ItemCount == 0)
		{
			try
			{
				list.Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(879847014u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "List {0} cannot be removed by deactivating feature because of exception: {1}", listUrl, ex.Message);
			}
		}
		else if (list != null && list.ItemCount > 0)
		{
			ULS.SendTraceTag(879847015u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "List {0} cannot be removed by deactivating feature becaues it is not empty", listUrl);
		}
		ULS.SendTraceTag(892565871u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "RemoveList: end - Removed '{0}' list.", listUrl);
	}

	private static string getCmscoreResourceReference(string resId)
	{
		return string.Format(CultureInfo.InvariantCulture, "$Resources:cmscore,{0};", new object[1] { resId });
	}

	private static SPList CreateListIfDoesNotExist(SPWeb web, string listUrl, string listTitleResId, string listDescriptionResId)
	{
		SPList list = null;
		CmsSecurityUtilities.RunWithWebCulture(web, delegate
		{
			bool newListCreated = false;
			list = ProvisioningHelper.AddList(web.Lists, listUrl, getCmscoreResourceReference(listTitleResId), getCmscoreResourceReference(listDescriptionResId), WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			if (!newListCreated)
			{
				list = null;
			}
		});
		return list;
	}

	private static void EnsureContentDeploymentPathsList(SPWeb rootWeb)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		SPList val = CreateListIfDoesNotExist(rootWeb, "Lists/Content Deployment Paths", "CDPathsListName", "CDPathsListDescription");
		if (val == null)
		{
			ULS.SendTraceTag(1630626155u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureContentDeploymentPathsList(): ContentDeploymentPathsList already exists.");
			return;
		}
		ULS.SendTraceTag(879847017u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureContentDeploymentPathsList(): Created the Content Deployment Paths List.");
		SPFieldCollection fields = val.Fields;
		AddField(fields, PathsListNameField);
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("Description", "Description", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		AddField(fields, PathsListIdField);
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("IsPathEnabled", "IsPathEnabled", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("SourceServerUrl", "SourceServerUrl", (SPFieldType)2, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("SourceSiteCollection", "SourceSiteCollection", (SPFieldType)2, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("QuickDeployJobId", "QuickDeployJobId", (SPFieldType)2, isRequired: true, isReadOnly: true, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("DestinationAdminServerUrl", "DestinationAdminServerUrl", (SPFieldType)2, isRequired: true, isReadOnly: true, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("DestinationServerUrl", "DestinationServerUrl", (SPFieldType)2, isRequired: true, isReadOnly: true, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("DestinationSiteCollection", "DestinationSiteCollection", (SPFieldType)2, isRequired: true, isReadOnly: true, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("AuthenticationType", "AuthenticationType", (SPFieldType)2, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("CredentialId", "CredentialId", (SPFieldType)2, isRequired: true, isReadOnly: true, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("includeUserInfoDateTime", "includeUserInfoDateTime", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("IncludeSecurity", "IncludeSecurity", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("DeploymentStatus", "DeploymentStatus", (SPFieldType)3, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("KeepTemporaryFiles", "KeepTemporaryFiles", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("EnableEventReceivers", "EnableEventReceivers", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("EnableCompression", "EnableCompression", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		ULS.SendTraceTag(879847018u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureContentDeploymentPathsList(): End: Constructing the Content Deployment Paths List.");
	}

	private static void EnsureContentDeploymentJobList(SPWeb rootWeb)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		SPList val = CreateListIfDoesNotExist(rootWeb, "Lists/Content Deployment Jobs", "CDJobsListName", "CDJobsListDescription");
		if (val == null)
		{
			ULS.SendTraceTag(1630626156u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureContentDeploymentJobList(): ContentDeploymentJobList already exists.");
			return;
		}
		ULS.SendTraceTag(879847019u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureContentDeploymentJobList(): Created Content Deployment Jobs List.");
		SPFieldCollection fields = val.Fields;
		AddField(fields, JobsListNameField);
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("Description", "Description", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		AddField(fields, JobsListIdField);
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("Type", "Type", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ExportMethodType", "ExportMethodType", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ExportObjects", "ExportObjects", (SPFieldType)3, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastRunTime", "LastRunTime", (SPFieldType)4, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastStatus", "LastStatus", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastStatusMessage", "LastStatusMessage", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastReportId", "LastReportId", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: false, isHidden: false, isSealed: false, isIndexed: false, null, null));
		AddField(fields, JobsListPathIdField);
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("TimerJobId", "TimerJobId", (SPFieldType)2, isRequired: true, isReadOnly: true, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastSuccessfulDeployTime", "LastSuccessfulDeployTime", (SPFieldType)4, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("IsEnabled", "IsEnabled", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("IsQuickDeployJob", "IsQuickDeployJob", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("NotificationSettings", "NotificationSettings", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("NotificationEmailAddresses", "NotificationEmailAddresses", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("RemoteJobDestinationServerUrl", "RemoteJobDestinationServerUrl", (SPFieldType)2, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("RemoteJobDestinationSiteCollection", "RemoteJobDestinationSiteCollection", (SPFieldType)2, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("RemoteJobIncludeSecurity", "RemoteJobIncludeSecurity", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("RemoteJobIncludeUserInfoDateTime", "RemoteJobIncludeUserInfoDateTime", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastRemoteJobId", "LastRemoteJobId", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastExportChangeToken", "LastExportChangeToken", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("LastAsyncRunJobId", "LastAsyncRunJobId", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("RemoteEnableEventReceivers", "RemoteEnableEventReceivers", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		ULS.SendTraceTag(879847020u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureContentDeploymentJobList(): End.");
	}

	internal static void EnsureJobReportList(SPWeb rootWeb)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		SPList val = CreateListIfDoesNotExist(rootWeb, "Lists/Job Reports", "CDJobReportListName", "CDJobReportListDescription");
		if (val == null)
		{
			ULS.SendTraceTag(1630626157u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureJobReportList(): JobReportList already exists.");
			return;
		}
		ULS.SendTraceTag(879847021u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureJobReportList(): Created Jobs Report List.");
		SPFieldCollection fields = val.Fields;
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ReportType", "ReportType", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("StartTime", "StartTime", (SPFieldType)4, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("EndTime", "EndTime", (SPFieldType)4, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		AddField(fields, ReportsListJobIdField);
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("Status", "Status", (SPFieldType)1, isRequired: true, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("StatusMessage", "StatusMessage", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ErrorsAndWarnings", "ErrorsAndWarnings", (SPFieldType)3, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ExportedObjectCount", "ExportedObjectCount", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ImportedObjectCount", "ImportedObjectCount", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ContentSize", "ContentSize", (SPFieldType)2, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("UseCompression", "UseCompression", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("MessageCount", "MessageCount", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("WarningCount", "WarningCount", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		fields.AddFieldAsXml(CamlHelper.GetFieldXml("ErrorCount", "ErrorCount", (SPFieldType)1, isRequired: false, isReadOnly: false, isSortable: true, isHidden: false, isSealed: false, isIndexed: false, null, null));
		ULS.SendTraceTag(879847022u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "DeploymentFeatureHandler.EnsureJobReportList(): End");
	}

	internal static void UpgradeCDLists(SPWeb web, SPLog log)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		AlterIndexesForCDListsFields(web, log);
	}

	private static void AlterIndexesForCDListsFields(SPWeb web, SPLog log)
	{
		SPList list = null;
		if (CommonUtilities.TryGetListByUrl(web, "Lists/Content Deployment Paths", out list) && list != null)
		{
			ConvertFields(list, FieldsToUpdateForPathsList, GetGuidValue, log);
			AlterIndexesOnFields(list, FieldsToUnIndexForPathsList, log);
		}
		else
		{
			log.Info("DeploymentFeatureHandler.AlterIndexesForCDListsFields(): Paths list was not found skipping.");
		}
		SPList list2 = null;
		if (CommonUtilities.TryGetListByUrl(web, "Lists/Content Deployment Jobs", out list2) && list2 != null)
		{
			ConvertFields(list2, FieldsToUpdateForJobsList, GetGuidValue, log);
			AlterIndexesOnFields(list2, FieldsToUnIndexForJobsList, log);
		}
		else
		{
			log.Info("DeploymentFeatureHandler.AlterIndexesForCDListsFields(): Jobs list was not found skipping.");
		}
		SPList list3 = null;
		if (CommonUtilities.TryGetListByUrl(web, "Lists/Job Reports", out list3) && list3 != null)
		{
			ConvertFields(list3, FieldsToUpdateForReportsList, GetGuidValue, log);
		}
		else
		{
			log.Info("DeploymentFeatureHandler.AlterIndexesForCDListsFields(): Reports list was not found skipping.");
		}
	}

	private static void AddField(SPFieldCollection fields, FieldInfo fieldInfo)
	{
		AddField(fields, fieldInfo, forceChangeable: false);
	}

	private static void AddField(SPFieldCollection fields, FieldInfo fieldInfo, bool forceChangeable)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		fields.AddFieldAsXml(CamlHelper.GetFieldXml(fieldInfo.NewName, fieldInfo.NewName, fieldInfo.FieldType, !forceChangeable && fieldInfo.FieldRequired, !forceChangeable && fieldInfo.FieldReadOnly, fieldInfo.FieldSortable, fieldInfo.FieldHidden, fieldInfo.FieldSealed, !forceChangeable && fieldInfo.FieldIndexed, null, null));
	}

	private static void ConvertFields<T>(SPList list, IEnumerable<FieldInfo> fieldsToConvert, ConverterDelegate<T> converter, SPLog log)
	{
		log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Converting fields with old type to new one in the list: '{0}'.", new object[1] { list.Title });
		SPFieldCollection fields = list.Fields;
		Dictionary<string, bool> oldFieldsNotFound = new Dictionary<string, bool>();
		bool flag = list.ItemCount <= 0;
		foreach (FieldInfo item in fieldsToConvert)
		{
			if (!fields.ContainsField(item.NewName))
			{
				log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Creating field '{0}' in list '{1}'.", new object[2] { item.NewName, list.Title });
				AddField(fields, item, !flag);
			}
			else
			{
				log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Field '{0}' in list '{1}' already exists.", new object[2] { item.NewName, list.Title });
			}
			if (!fields.ContainsField(item.OldName))
			{
				log.Warning("DeploymentFeatureHandler.ConvertFields<T>(): Did not find field '{0}' in list '{1}'.", new object[2] { item.OldName, list.Title });
				oldFieldsNotFound[item.OldName] = true;
			}
		}
		if (!flag)
		{
			log.Info("DeploymentFeatureHandler.ConvertFields<T>(): looping through list items in list '{0}' to populate newly created fields.", new object[1] { list.Title });
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(list, delegate(SPListItem item)
			{
				foreach (FieldInfo item2 in fieldsToConvert)
				{
					if (!oldFieldsNotFound.ContainsKey(item2.OldName))
					{
						((SPItem)item)[item2.NewName] = converter(item, item2.OldName, log);
					}
					else
					{
						((SPItem)item)[item2.NewName] = converter(item, null, log);
					}
				}
				((SPItem)item).Update();
			}, delegate
			{
				log.Error("DeploymentFeatureHandler.ConvertFields<T>(): Exception encountered going through the list item in a list '{0}'. Exception:'{1}'.", new object[1] { list.Title });
				return true;
			});
			log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Done looping through list items in list '{0}' to populate newly created fields.", new object[1] { list.Title });
		}
		else
		{
			log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Existing list '{0}' is empty, no need to convert any values.", new object[1] { list.Title });
		}
		log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Updating newly added fields' settings if needed. Removing old fields in list '{0}'.", new object[1] { list.Title });
		SPField val = null;
		foreach (FieldInfo item3 in fieldsToConvert)
		{
			if (!flag)
			{
				val = TryGetField(fields, item3.NewName);
				if (val.Required != item3.FieldRequired || val.ReadOnlyField != item3.FieldReadOnly || val.Indexed != item3.FieldIndexed)
				{
					log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Updating field settings for field '{0}' in list '{1}'. ", new object[2] { item3.NewName, list.Title });
					val.Required = item3.FieldRequired;
					val.ReadOnlyField = item3.FieldReadOnly;
					val.Indexed = item3.FieldIndexed;
					val.Update();
				}
			}
			if (oldFieldsNotFound.ContainsKey(item3.OldName))
			{
				continue;
			}
			val = TryGetField(fields, item3.OldName);
			if (val != null)
			{
				log.Info("DeploymentFeatureHandler.ConvertFields<T>():Removing old field '{0}' in list '{1}'. ", new object[2] { item3.OldName, list.Title });
				if (val.Indexed || val.ReadOnlyField)
				{
					val.Indexed = false;
					val.ReadOnlyField = false;
					val.Update();
					val = TryGetField(fields, item3.OldName);
				}
				val.Delete();
			}
		}
		log.Info("DeploymentFeatureHandler.ConvertFields<T>(): Converted fields with old type to new one in the list: '{0}'.", new object[1] { list.Title });
	}

	private static Guid GetGuidValue(SPListItem item, string fieldName, SPLog log)
	{
		Guid empty = Guid.Empty;
		try
		{
			return (item != null && fieldName != null) ? new Guid(((SPItem)item)[fieldName] as string) : Guid.Empty;
		}
		catch (ArgumentNullException ex)
		{
			log.Error("DeploymentFeatureHandler.GetGuidValue(): Unable to convert the value '{0}' to : Guid. Exception: '{1}'.", new object[2]
			{
				(item != null) ? (((SPItem)item)[fieldName] as string) : null,
				ex.ToString()
			});
			return Guid.Empty;
		}
		catch (FormatException ex2)
		{
			log.Error("DeploymentFeatureHandler.GetGuidValue(): Unable to convert the value '{0}' to : Guid. Exception: '{1}'.", new object[2]
			{
				(item != null) ? (((SPItem)item)[fieldName] as string) : null,
				ex2.ToString()
			});
			return Guid.Empty;
		}
		catch (OverflowException ex3)
		{
			log.Error("DeploymentFeatureHandler.GetGuidValue(): Unable to convert the value '{0}' to : Guid. Exception: '{1}'.", new object[2]
			{
				(item != null) ? (((SPItem)item)[fieldName] as string) : null,
				ex3.ToString()
			});
			return Guid.Empty;
		}
	}

	private static void AlterIndexesOnFields(SPList list, IEnumerable<FieldInfo> fieldsToAlter, SPLog log)
	{
		log.Info("DeploymentFeatureHandler.AlterIndexesOnFields(): Altering index settings on fields in '{0}'.", new object[1] { list.Title });
		SPFieldCollection fields = list.Fields;
		SPField val = null;
		foreach (FieldInfo item in fieldsToAlter)
		{
			val = TryGetField(fields, item.NewName);
			if (val != null)
			{
				if (val.Indexed != item.FieldIndexed)
				{
					log.Info("DeploymentFeatureHandler.AlterIndexesOnFields(): Setting indexed='{0}', for field '{1}' in list '{2}'.", new object[3] { item.FieldIndexed, item.NewName, list.Title });
					if (item.FieldIndexed && !val.Indexable)
					{
						log.Warning("DeploymentFeatureHandler.AlterIndexesOnFields(): Field '{0}' in list '{1}' is un-indexable, skipping.", new object[2] { item.NewName, list.Title });
					}
					else
					{
						val.Indexed = item.FieldIndexed;
						val.Update();
					}
				}
				else
				{
					log.Info("DeploymentFeatureHandler.AlterIndexesOnFields(): Field '{0}' in list '{1}' has .Indexed='{2}'. No need to update the field.", new object[3] { item.NewName, list.Title, item.FieldIndexed });
				}
			}
			else
			{
				log.Warning("DeploymentFeatureHandler.AlterIndexesOnFields(): Did not find field '{0}' in list '{1}'.", new object[2] { item.NewName, list.Title });
			}
		}
		log.Info("DeploymentFeatureHandler.AlterIndexesOnFields(): Altered index settings on fields in '{0}'.", new object[1] { list.Title });
	}

	private static SPField TryGetField(SPFieldCollection collection, string fieldName)
	{
		SPField val = null;
		try
		{
			return collection.GetField(fieldName);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal static SPList GetCDPathList(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.GetList("Lists/Content Deployment Paths");
	}

	internal static SPList GetCDJobsList(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.GetList("Lists/Content Deployment Jobs");
	}

	internal static SPList GetCDReportsList(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.GetList("Lists/Job Reports");
	}

	internal static string GetReportsListName()
	{
		SPSite adminSite = Store.GetAdminSite();
		try
		{
			SPWeb rootWeb = adminSite.RootWeb;
			SPList list = GetCDReportsList(rootWeb);
			string listName = null;
			CmsSecurityUtilities.RunWithWebCulture(rootWeb, delegate
			{
				listName = list.Title;
			});
			return listName;
		}
		finally
		{
			((IDisposable)adminSite)?.Dispose();
		}
	}
}
