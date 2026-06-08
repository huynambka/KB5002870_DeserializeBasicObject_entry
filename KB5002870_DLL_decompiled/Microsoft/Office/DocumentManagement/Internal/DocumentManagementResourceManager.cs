using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Office.DocumentManagement.Internal;

public sealed class DocumentManagementResourceManager
{
	public enum Ids
	{
		IDS_Null,
		DocId_ProviderExceptionString,
		DocId_ColumnName_Value,
		DocId_ColumnDescription_Value,
		DocId_ColumnName_URL,
		DocId_ColumnDescription_URL,
		DocId_ColumnName_PersistId,
		DocId_ColumnDescription_PersistId,
		DocId_MissingProps,
		DocId_WorkitemJobName,
		DocId_WorkitemJobDescription,
		DocId_EnableWorkitemJobName,
		DocId_EnableWorkitemJobDescription,
		DocSetSync_WorkitemJobName,
		DocSetSync_WorkitemJobDescription,
		DocIdLookupWebpart_Tooltip,
		DocIdLookupWebpart_AlternateText,
		DocIdLookupWebpart_AccessKey,
		DocIdLookupWebpart_InputEmptyPopup,
		DocSetNew_Title,
		DocSetHomepage_DocSetInformation,
		DocSetHomepage_DocSetContent,
		DocSetSettings_Title,
		docsetsettings_welcomepage_description_list,
		docsetsettings_welcomepage_pushdown_error,
		DocSet_DocSetCTInUse,
		DocSet_PropertiesWP_DocumentSet,
		DocSet_PropertiesWP_Usage,
		DocSet_PropertiesWP_Property,
		DocSet_PropertiesWP_PropertyValue,
		DocSet_ContentsWP_Usage,
		DocSet_PropertiesWP_ViewProperties,
		DocSet_PropertiesWP_EditProperties,
		DocSetCreateProgress_Create,
		DocSetCreateProgress_ProvisioningFile,
		DocSetCreateProgress_Redirecting,
		DocSetWP_WarningOnEdit,
		DocSetRefresh_Description,
		DocSetRefresh_Action,
		DocSetException_Import_BadPackage,
		DocSetException_Export_TooBig,
		DocSetException_CannotCreateFolder,
		DocSetException_CannotUpgradeToDocumentSet,
		DocSetException_CreateOnlyInDocLib,
		DocSetException_DontCreateInPages,
		DocSetException_DocWithSameName,
		DocSetException_FieldWithStaticNameNotFound,
		NewDocSetInforBar_TitleWithColon,
		NewDocSetInforBar_RoutingWarning,
		DocSetTemplateException_CTNotOnTheAllowedList,
		DocSetTemplateException_DefaultDocumentWithTheSameName,
		DocSetTemplateException_DefaultDocumentWithTheCT,
		DocSetVersion_FolderNotItemException,
		DocSetVersion_ParentListNullException,
		DocSetVersion_MajorVersioningOffException,
		DocSetVersion_MinorVersioningOffException,
		DocSetVersion_CommentsLengthException,
		DocSetVersion_DuplicateSnapshotException,
		DocSetVersion_VersionLabelNotExistsException,
		DocSetVersion_CheckedOutItemsRestoreException,
		DocSetVersion_NoPermissionsRestoreException,
		DocSetVersion_VersionNonAvailableRestoreException,
		DocSetVersion_ItemNonAvailableRestoreException,
		DocSetShadow_Group,
		DocSetShadow_Name,
		DocSetShadow_Description,
		DocSetDeleteConfirmation,
		ColumnFilterDisabled_KeyFilter,
		ColumnFilterDisabled_Tree,
		KeyFilters_ApplyFilter,
		KeyFilters_ClearFilter,
		KeyFilters_NoConfiguredFilters,
		KeyFilters_NoFilterFormContainerInTemplate,
		KeyFilterRangeOperation_DateEq,
		KeyFilterRangeOperation_DateGeq,
		KeyFilterRangeOperation_DateLeq,
		KeyFilterRangeOperation_NumberEq,
		KeyFilterRangeOperation_NumberGeq,
		KeyFilterRangeOperation_NumberLeq,
		ListQueryExecution_FallbackMessage_ActionsHeader,
		ListQueryExecution_FallbackMessage_FolderActionsHeader,
		ListQueryExecution_FallbackMessage_Action_NavigateToOtherFolder,
		ListQueryExecution_FallbackMessage_Action_NoDescendents,
		ListQueryExecution_FallbackMessage_Action_AddFilter,
		ListQueryExecution_FallbackMessage_Action_AddFilterSiteHierarchyOnly,
		ListQueryExecution_FallbackMessage_Action_ChangeFilter,
		MetadataNav_NodeFieldLabelToolTip,
		MetadataNav_NodeFoldersToolTip,
		MetadataNav_FieldTypeNotSupportedError,
		MetadataNav_FoldersTreeLabel,
		MetadataNav_ConfigureViewsForThisLocation,
		LargeListContextOperationInfoPanel_CannotPerformOperation,
		LargeListContextOperationInfoPanel_LargeListOperationWarning,
		LargeListContextOperationInfoPanel_listedit_largelist,
		Routing_SiteSubmissions,
		KeyFiltersKeywordsCatchAll_AllTags,
		MetadataDefaults_ListNull,
		MetadataDefaults_FolderNull,
		MetadataDefaults_URLInvalid,
		MetadataDefaults_FieldNameInvalid,
		MetadataDefaults_NoFormsFolder,
		MetadataDefaults_NoValue,
		MyLinks_Notification_Added,
		MyLinks_Notification_AlreadyAdded,
		MyLinks_Notification_TooManyDupes,
		MyLinks_Notification_Removed,
		MyLinks_Notification_AlreadyRemoved,
		DocConv_OutputDirFailed,
		DocConv_MutexFailed,
		DocConv_ProtectedEventFailed,
		DocConv_InvalidConfig,
		DocConv_CreateAccountError,
		DocConv_RemoveAccountError,
		DocSetVersion_RestoreProgressStatus,
		DocSetTemplate_WorkitemJobName,
		DocSetTemplate_WorkitemJobDescription,
		DocSet_ContentsWP_AdditionalContentTitle,
		VideoAndRichMedia_VideoSetCTInUse,
		VideoSetSettings_Title,
		VideoSet_Rendition_DefaultLabel,
		UploadVideo_ErrorMessage_Duplicate,
		VideoPlayerPage_DownloadLink,
		VideoPlayerPage_ShareLink,
		NewVideoSet_ErrorMessage_MissingFile,
		NewVideoSet_ErrorMessage_MissingLink,
		NewVideoSet_ErrorMessage_MissingName,
		NewVideoSet_ErrorMessage_MissingCode,
		NewVideoSet_ErrorMessage_SourceNotAllowed,
		NewVideoSet_ErrorMessage_InvalidFileName,
		NewVideoSet_ErrorMessage_InvalidUNCFileExtension,
		NewVideoSet_ErrorMessage_NonVideoFile,
		NewDocSet_ErrorMessage_SetAlreadyExists,
		EditVideoSet_ErrorMessage_MissingFile,
		EditVideoSet_ErrorMessage_InvalidFileName,
		EditVideoSet_ErrorMessage_MissingLink,
		EditVideoSet_ErrorMessage_NonImageFile,
		ManageVideoRenditions_DefaultRenditionSelection_Title,
		EditVideoSet_ChangeDefaultRendition_Link,
		VideoDefaultThumbnailRendition,
		VideoProcessingTimerJobTitle,
		VideoRefreshTimerJobTitle,
		VideoSchedulerTimerJobTitle,
		VideoServiceMessageProcessingJobTitle,
		BindCategoryForChannel_MissingCategoryField,
		CloudVideoPreviewDisplayTemplateName,
		DocSetDefaultContentFileNotFound,
		VideoEmailNotificationSubjectTemplate,
		VideoEmailNotificationIntro,
		VideoEmailNotificationUploadedOnTemplate,
		VideoMigrationTimerJobTitle
	}

	private const string s_wzAssemblyName = "Microsoft.Office.DocumentManagement.Intl";

	private const string s_wzAssemblyStrongName = "Microsoft.Office.DocumentManagement.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static readonly ResourceManager s_rm;

	private static readonly string[] s_rgstrIds;

	private static readonly int s_cIds;

	public static ResourceManager ResourceManager => s_rm;

	private DocumentManagementResourceManager()
	{
	}

	static DocumentManagementResourceManager()
	{
		try
		{
			s_rm = new ResourceManager("Microsoft.Office.DocumentManagement.Intl", Assembly.Load("Microsoft.Office.DocumentManagement.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"));
			s_rgstrIds = Enum.GetNames(typeof(Ids));
			s_cIds = s_rgstrIds.Length;
		}
		catch
		{
			s_rm = null;
			s_rgstrIds = null;
			s_cIds = 0;
		}
	}

	public static bool FInited()
	{
		if (s_rm != null)
		{
			return s_rgstrIds != null;
		}
		return false;
	}

	public static string GetString(string wzid)
	{
		string result = null;
		if (FInited() && !string.IsNullOrEmpty(wzid))
		{
			result = s_rm.GetString(wzid);
		}
		return result;
	}

	public static string GetString(string wzid, CultureInfo culture)
	{
		string result = null;
		if (FInited() && !string.IsNullOrEmpty(wzid))
		{
			result = s_rm.GetString(wzid, culture);
		}
		return result;
	}

	public static string GetString(Ids eid)
	{
		string result = null;
		if (FInited())
		{
			string text = WzIdsToString(eid);
			if (!string.IsNullOrEmpty(text))
			{
				result = s_rm.GetString(text);
			}
		}
		return result;
	}

	public static string GetString(Ids eid, CultureInfo culture)
	{
		string result = null;
		if (FInited())
		{
			string text = WzIdsToString(eid);
			if (!string.IsNullOrEmpty(text))
			{
				result = s_rm.GetString(text, culture);
			}
		}
		return result;
	}

	public static string WzIdsToString(Ids eid)
	{
		string result = null;
		if (FInited())
		{
			if (eid >= Ids.IDS_Null && (int)eid < s_cIds)
			{
				result = s_rgstrIds[(int)eid];
			}
		}
		return result;
	}

	[Obsolete("The ResourceManager is statically initialized.")]
	public static void Init()
	{
	}

	[Obsolete("The ResourceManager is statically initialized.")]
	public static bool Init(string strResourceFile)
	{
		return FInited();
	}

	[Obsolete("The ResourceManager is statically initialized.")]
	public static bool Init(string strResourceFile, string strResourceAssembly)
	{
		return FInited();
	}
}
