using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Cab;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionExporter
{
	private enum FileLevel
	{
		Published = 1,
		Draft
	}

	public enum ExportMode
	{
		FullReuse,
		FullPortability
	}

	private class ExportPropertyBag : Dictionary<string, object>
	{
		public string ParentType;

		public bool IncludeItem;

		public int ListItemIndex;

		public bool IsRootWebOnly;

		public ExportPropertyBag(Hashtable properties, string _parentType, bool _includeItem, bool _isRootWebOnly)
		{
			foreach (DictionaryEntry property in properties)
			{
				Add(property.Key.ToString(), property.Value);
			}
			ParentType = _parentType;
			IncludeItem = _includeItem;
			ListItemIndex = -1;
			IsRootWebOnly = _isRootWebOnly;
		}

		public ExportPropertyBag(Hashtable properties, string _parentType, bool _includeItem, int _listItemIndex, bool _isRootWebOnly)
		{
			foreach (DictionaryEntry property in properties)
			{
				Add(property.Key.ToString(), property.Value);
			}
			ParentType = _parentType;
			IncludeItem = _includeItem;
			ListItemIndex = _listItemIndex;
			IsRootWebOnly = _isRootWebOnly;
		}
	}

	private class ListItemExportSummaryInfo
	{
		public int ItemIndex;

		public string Url;

		public bool isFolder;

		public bool IsRootWebOnly;
	}

	private class ListExportSummaryInfo
	{
		public string Title;

		public string Description;

		public Guid TemplateFeatureId;

		public Guid ID;

		public SPListTemplateType BaseTemplate;

		public string RootFolderUrl;

		public string SchemaFilePath;

		public int ItemCountExported;

		public string SerializeXml;

		public string DataSourceXml;

		public SortedList<string, ListFormOrViewFileExportSummaryInfo> FormPartitionRelativeFilePaths = new SortedList<string, ListFormOrViewFileExportSummaryInfo>();

		public SortedList<Guid, ListFormOrViewFileExportSummaryInfo> ViewPartitionRelativeFilePaths = new SortedList<Guid, ListFormOrViewFileExportSummaryInfo>();

		public SortedList<string, WorkflowAssociationExportSummaryInfo> WorkflowAssociationSummaryInfoEntries = new SortedList<string, WorkflowAssociationExportSummaryInfo>();

		public SortedList<string, ListItemExportSummaryInfo> ListItemSummaryInfoEntries = new SortedList<string, ListItemExportSummaryInfo>();

		public bool IsRootWebOnly;

		public List<EventReceiver> eventReceivers;
	}

	private class ListFormOrViewFileExportSummaryInfo
	{
		public Guid Id;

		public string PartitionRelativeFilePath;

		public string PartitionedRelativeFilePath;

		public string formUrl;

		public string viewUrl;

		public bool WasExported;
	}

	private class FeatureExportSummaryInfo
	{
		public Guid FeatureId = Guid.NewGuid();

		public string FeatureFileRelativePath;
	}

	private class ListInstancesExportSummaryInfo : FeatureExportSummaryInfo
	{
		public int TotalWorkflowAssociations;

		public SortedList<string, ListExportSummaryInfo> ListExportSummaryInfoEntries = new SortedList<string, ListExportSummaryInfo>();
	}

	private class WorkflowContentType
	{
		public SortedList<string, string> FieldRefs = new SortedList<string, string>();

		public string ContentTypeName;

		public string ContentTypeId;

		public string ContentTypeDescription;

		public string ContentTypeSchema;
	}

	private class EventReceiver
	{
		public string Name;

		public SPEventReceiverSynchronization EventReceiverSynchronization;

		public SPEventReceiverType Type;

		public int SequenceNumber;

		public string Url;

		public string Assembly;

		public string Class;

		public string Data;

		public string Filter;

		public Guid SolutionId;

		public byte[] SourceId;

		public int SourceType;
	}

	private class WebEventSummaryInfo : FeatureExportSummaryInfo
	{
	}

	private class WorkflowAssociationExportSummaryInfo
	{
		public string Name;

		public string Description;

		public Guid Id;

		public Guid BaseId;

		public string ParentContentType;

		public string ParentListUrl;

		public bool HasParentWeb;

		public string TaskListUrl;

		public string TaskListTitle;

		public string HistoryListUrl;

		public string HistoryListTitle;

		public bool StatusColumnShown;

		public string InternalNameStatusField;

		public SPBasePermissions PermissionsManual;

		public string AssociationData;

		public bool IsRootWebOnly;

		public string ContentTypeName;

		public string ContentTypeId;

		public int Configuration;

		public string SortedName => Name + "_" + Id;
	}

	private class WorkflowExportSummaryInfo : FeatureExportSummaryInfo
	{
		public SortedList<string, WorkflowAssociationExportSummaryInfo> WebWorkflowAssociationSummaryInfoEntries = new SortedList<string, WorkflowAssociationExportSummaryInfo>();
	}

	private class CustomActionExportSummaryInfo : FeatureExportSummaryInfo
	{
	}

	private class WebWebPart
	{
		public Guid Id;

		public Guid? ListId;

		public Guid? WebId;

		public byte? Type;

		public int? Flags;

		public string DisplayName;

		public int? Version;

		public string Url;

		public int? PartOrder;

		public string ZoneId;

		public bool IsIncluded;

		public int FrameSet;

		public string Assembly;

		public string Class;

		public string Source;

		public byte[] View;

		public Guid? WebpartTypeId;

		public Guid? SolutionId;

		public byte[] AllUsersProperties;

		public byte[] PerUserProperties;

		public string WebPartIdProperty;
	}

	private class FileListGuid
	{
		public Guid ListGuid;

		public string ListUrl;
	}

	[Flags]
	private enum ExportFileFlags
	{
		Min = 0,
		None = 0,
		SuppressIfExists = 1,
		SuppressIfNotCustomized = 2,
		KeepInNotExportedCollectionIfContainsNonViewWebParts = 4,
		Max = 7
	}

	private class ModuleFileExportSummaryInfo
	{
		public string FeatureRelativePath;

		public SPFileInfo FileInfo;
	}

	private class ModuleFolderExportSummaryInfo
	{
		public string RelativeUrl;

		public string RelativePath;

		public string SetupPath;

		public bool IncludeHyperlinkBaseUrl;

		public SortedList<string, ModuleFileExportSummaryInfo> CustomizedFileSummaryInfoEntries = new SortedList<string, ModuleFileExportSummaryInfo>();

		public SortedList<string, ModuleFileExportSummaryInfo> UncustomizedFileSummaryInfoEntries = new SortedList<string, ModuleFileExportSummaryInfo>();

		public bool IsRootWebOnly;
	}

	private class ModuleExportSummaryInfo : FeatureExportSummaryInfo
	{
		public SortedList<string, ModuleFolderExportSummaryInfo> FolderSummaryInfoEntries = new SortedList<string, ModuleFolderExportSummaryInfo>();

		public void AddFile(SPFileInfo fileInfo, string fileFeatureRelativePath)
		{
			ModuleFileExportSummaryInfo moduleFileExportSummaryInfo = new ModuleFileExportSummaryInfo();
			moduleFileExportSummaryInfo.FeatureRelativePath = fileFeatureRelativePath;
			moduleFileExportSummaryInfo.FileInfo = fileInfo;
			string text = string.Empty;
			if (!string.IsNullOrEmpty(moduleFileExportSummaryInfo.FileInfo.SetupPath))
			{
				text = Path.GetDirectoryName(moduleFileExportSummaryInfo.FileInfo.SetupPath);
			}
			ModuleFolderExportSummaryInfo value = null;
			if (!FolderSummaryInfoEntries.TryGetValue(fileInfo.FolderUrl + "nah" + text, out value))
			{
				value = new ModuleFolderExportSummaryInfo();
				value.RelativeUrl = fileInfo.FolderUrl;
				value.RelativePath = ConvertWebRelativeUrlToRelativePath(value.RelativeUrl);
				value.SetupPath = fileInfo.SetupPath;
				if (!FolderSummaryInfoEntries.ContainsKey(value.RelativeUrl + "nah" + text))
				{
					FolderSummaryInfoEntries.Add(value.RelativeUrl + "nah" + text, value);
				}
			}
			if (fileInfo.HasFowardLinks || fileInfo.HasFileWithBlobWebPart)
			{
				value.IncludeHyperlinkBaseUrl = true;
			}
			if (!value.IsRootWebOnly)
			{
				value.IsRootWebOnly = fileInfo.IsRootWebOnly;
			}
			if (fileInfo.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
			{
				value.UncustomizedFileSummaryInfoEntries.Add(moduleFileExportSummaryInfo.FileInfo.Url.Trim().ToLower(CultureInfo.InvariantCulture) + "nah" + text, moduleFileExportSummaryInfo);
			}
			else
			{
				value.CustomizedFileSummaryInfoEntries.Add(moduleFileExportSummaryInfo.FileInfo.Url.Trim().ToLower(CultureInfo.InvariantCulture) + "nah" + text, moduleFileExportSummaryInfo);
			}
		}
	}

	private class ListViewWebpartSummaryInfo
	{
		public object DisplayName;

		public bool DefaultView;

		public object BaseViewID;

		public object viewType;

		public string viewContentType;

		public string WebPartZoneID;

		public int WebPartOrder;

		public object Hidden;

		public object List;

		public string viewUrl;

		public SPView View;
	}

	private class WebPartSummaryInfo
	{
		public Guid WebpartStorageKey;

		public string WebPartID;

		public int ZoneIndex;

		public string ZoneId;

		public string SerializedXml;

		public bool IsView;

		public bool DoEmitBlob;

		public bool EmitInSchema;

		public Guid ViewID;

		public ListViewWebpartSummaryInfo ViewWebPart;

		public WebWebPart BlobWebpart;

		public string FileUrl;

		public bool HasAttachedOrNonPersonalized;
	}

	private class SPFileInfo
	{
		public string FileName;

		public string OldFileName;

		public bool InDocumentLibrary;

		public bool IsDocumentTemplate;

		public long Length;

		public string Url;

		public string OldUrl;

		public string FolderUrl;

		public string SetupPath;

		public SPCustomizedPageStatus CustomizedPageStatus;

		public bool IsFormOrViewForList;

		public bool FileHasItem;

		public bool DidGuidFixUp;

		public bool ShouldExcludePhysicalFile;

		public bool HasFowardLinks;

		public bool HasFileWithBlobWebPart;

		public bool SkipFile;

		public SortedList<string, WebPartSummaryInfo> WebParts = new SortedList<string, WebPartSummaryInfo>();

		public Guid ListId;

		public ExportPropertyBag FileProperties;

		public bool IsRootWebOnly;
	}

	private class ContentTypesExportSummaryInfo : FeatureExportSummaryInfo
	{
		public SortedList<string, ContentTypeExportSummaryInfo> ContentTypeExportSummaryInfoEntries = new SortedList<string, ContentTypeExportSummaryInfo>();
	}

	private class ContentTypeExportSummaryInfo
	{
		public SPContentTypeId Id;

		public string Name;

		public string SchemaXml;

		public string SortedName => Name + "_" + Id.ToString();
	}

	private class FieldsExportSummaryInfo : FeatureExportSummaryInfo
	{
		public SortedList<string, FieldExportSummaryInfo> FieldExportSummaryInfoEntries = new SortedList<string, FieldExportSummaryInfo>();
	}

	private class FieldExportSummaryInfo
	{
		public Guid Id;

		public string Name;

		public string SchemaXml;

		public string SortedName => Name + "_" + Id.ToString();
	}

	private class SiteTemplateExportSummaryInfo : FeatureExportSummaryInfo
	{
	}

	internal delegate Guid SolutionExportMethod(string temporaryFile, SolutionExporterTemporaryDirectory stagingArea);

	[Flags]
	private enum UrlComparison
	{
		ExactRoot = 1,
		Exact = 2,
		Prefix = 4
	}

	private const string PartitionedFilesSubDirectoryName = "Files";

	private const string GeneratedBySaveAsTemplate = "GeneratedBySaveAsTemplate";

	private const int MaxListItemsToExport = 10000;

	private const int MaxListItemsInQueryPage = 1000;

	private const string SharePointDefaultNamespaceUri = "http://schemas.microsoft.com/sharepoint/";

	private const string SharePointContentTypeFormsNamespacePrefix = "spctf";

	private const string SharePointContentTypeFormsNamespaceUri = "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms";

	private const string SharePointWorkflowNamespaceUri = "http://schemas.microsoft.com/sharepoint/v4/workflow/forms";

	private const string OwsNamespacePrefix = "ows";

	private const string OwsNamespaceUri = "Microsoft SharePoint";

	private const string FeatureFileName = "Feature.xml";

	private const string FeatureManifestFileName = "Elements.xml";

	private const string FieldsElementsFileName = "ElementsFields.xml";

	private const string contentTypeFileName = "ElementsContentType.xml";

	private const string SiteDefinitionFileName = "ONet.xml";

	private const string ListSchemaFileName = "Schema.xml";

	private const string SolutionManifestFileName = "manifest.xml";

	private const string ReceiverAssemblyName = "ReceiverAssembly";

	private const string ReceiverClassName = "ReceiverClass";

	private const string WorkflowServiceStoreFeature = "WorkflowServiceStoreFeature";

	private const string WorkflowStoreListTemplate = "WorkflowStoreListTemplate";

	private const string WorkflowStoreListTitle = "WorkflowStoreListTitle";

	private const int VtiLevelPublished = 1;

	private const int VtiLevelDraft = 2;

	private static Guid useDecodedUrlbKillSwitch = new Guid("BC1BF687-17FC-49A8-9B2B-658A46A6DDCA");

	private static Guid useDecodedOldUrlbKillSwitch = new Guid("8F1920F6-3763-4C05-BB4C-B2468EA61A7C");

	private static Guid workflowSecurityIssueKillSwitch = new Guid("7DADE5EA-9AC3-43E4-8981-790E9B4E2A42");

	private string ListInstancesPartitionName = "ListInstances";

	private string ListInstancesFilesPartitionName;

	private string WorkflowsPartitionName = "Workflows";

	private string ContentTypesPartitionName = "ContentTypes";

	private string CustomActionPartitionName = "CustomActions";

	private string FieldsPartitionName = "Fields";

	private string SiteDefinitionPartitionName = "WebTemplate";

	private string ModulesPartitionName = "Modules";

	private string PropertyBagPartitionName = "PropertyBags";

	private string WebEventsPartitionName = "WebEventReceivers";

	private string SiteWorkflowsPartitionName = "SiteWorkflows";

	private string[] FileExtensionsToFixGuid = new string[5] { ".xml", ".aspx", ".xoml", ".rules", ".xaml" };

	private Hashtable ExcludeFiles = new Hashtable();

	private SortedList WebPartsInSchema = new SortedList();

	private List<string> ExcludeFolders = new List<string>();

	private XmlWriterSettings standardXmlWriterSettings;

	private SPWeb web;

	private string solutionFilePath;

	private string solutionTitle;

	private string solutionName;

	private string originalSolutionName;

	private string solutionDescription;

	private string solutionWorkflowTemplateName;

	private ExportMode exportMode;

	private bool includeWebContent;

	private string stagingDirectoryRoot;

	private SortedList<string, SPFileInfo> filesNotExportedYet;

	private SortedList<string, string> activationDependencies;

	private Dictionary<string, string> CleanedPaths = new Dictionary<string, string>();

	private SortedList<string, List<WebWebPart>> WebWebParts;

	private SortedList<string, List<FileListGuid>> BlobListGuids;

	private string ThemeAppliedInWeb;

	private SolutionExporterTemporaryDirectory stagingArea;

	private SortedList<string, ExportPropertyBag> propertiesOfFolders;

	private Dictionary<Guid, string> listUrlByGuid;

	private List<string> filesGuidFixed;

	private SortedList<string, string> WorkFlowFields;

	private int MakeUnique = 1;

	private Action<string> SolutionPostProcessor;

	private static string xomlVersion = "XomlVersion=\"V1.0\"";

	private static string rulesVersion = "RulesVersion = \"V1.0\"";

	private static string workflowFormVersion = "WorkflowFormVersion = \"V0.0\"";

	private static string workflowInstantiationVersion = "Instantiation_FormURI Version= \"V0.0\"";

	private static string workflowAssociationVersion = "Association_FormURN Version= \"V0.0\"";

	private static string versionWFMatchExp = "XomlVersion=\"V\\d+\\.\\d{1}\"";

	private static string versionWFRulesExp = "RulesVersion=\"V\\d+\\.\\d{1}\"";

	private static string versionWFFormVersionExp = "WorkflowFormVersion=\"V\\d+\\.\\d{1}\"";

	private static string versionWFInstantiationExp = "Instantiation_FormURI Version=\"V\\d+\\.\\d{1}\"";

	private static string versionWFAssociationExp = "Association_FormURN Version=\"V\\d+\\.\\d{1}\"";

	internal static Regex rgWFVersion = new Regex(versionWFMatchExp);

	private static Regex rgWFRulesVersion = new Regex(versionWFRulesExp);

	private static Regex rgWFFormVersion = new Regex(versionWFFormVersionExp);

	private static Regex rgWFInstantiationVersion = new Regex(versionWFInstantiationExp);

	private static Regex rgWFAssociationVersion = new Regex(versionWFAssociationExp);

	private bool addWorkflowReceivers;

	private bool isExportingWorkflowServiceFolder;

	private Dictionary<string, string> workflowServiceFolderConfiguration;

	private string searchSettingsStatus = string.Empty;

	private bool searchSettingsListExists;

	private static string SolutionPostProcessorNameTemplate = "Method Name: {0}, AssemblyQualifiedName: {1}";

	private static readonly Guid AvoidNullReferenceExceptionKillSwitch = new Guid("3DFED809-EB32-4C66-A974-8EC1BD811910");

	private static readonly string[] s_excludedUrls = new string[3] { "_catalogs/lt", "_catalogs/solutions", "_vti_pvt" };

	private static string[] s_excludedUrlRoots;

	private static string[] s_excludedUrlPrefixes;

	public static int MaxSolutionFileSize
	{
		get
		{
			SPWebService contentService = SPWebService.ContentService;
			return contentService.MaxTemplateDocumentSize;
		}
	}

	internal static int MaxSolutionGalleryFileCopies => 1000;

	private bool WorkflowExportModeIsEnabled => !string.IsNullOrEmpty(solutionWorkflowTemplateName);

	private string SolutionPostProcessorName => string.Format(CultureInfo.InvariantCulture, SolutionPostProcessorNameTemplate, new object[2]
	{
		SolutionPostProcessor.Method.Name,
		SolutionPostProcessor.Method.ReflectedType.AssemblyQualifiedName
	});

	private SPSolutionExporter(SPWeb web, string solutionFilePath, string title, string description, ExportMode exportMode, bool includeContent, string workflowTemplateName, string stagingDirectoryRoot)
	{
		Verify.ArgumentNotNullTag(893774u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotEmptyTag(893775u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
		Verify.ArgumentNotNullTag(893776u, ULSCat.msoulscat_WSS_SolutionExporter, title, "title");
		Verify.ArgumentNotNullTag(893777u, ULSCat.msoulscat_WSS_SolutionExporter, description, "description");
		this.web = web;
		this.solutionFilePath = solutionFilePath.Trim();
		solutionName = Path.GetFileNameWithoutExtension(solutionFilePath);
		originalSolutionName = solutionName;
		if (!string.IsNullOrEmpty(solutionName))
		{
			solutionName = SPUtility.SanitizeFilenameAndTruncate(solutionName, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH + 1, allowPoundPercent: false);
			bool cleaned = false;
			solutionName = CleanFileName(solutionName, unique: true, out cleaned);
			string oldValue = Path.GetFileNameWithoutExtension(solutionFilePath) + ".wsp";
			string text = this.solutionFilePath.Replace(oldValue, solutionName + ".wsp");
			this.solutionFilePath = text;
		}
		solutionTitle = ((title == null) ? string.Empty : title.Trim());
		solutionDescription = ((description == null) ? string.Empty : description.Trim());
		this.exportMode = exportMode;
		includeWebContent = includeContent;
		this.stagingDirectoryRoot = (string.IsNullOrEmpty(stagingDirectoryRoot) ? Path.GetTempPath() : stagingDirectoryRoot.Trim());
		solutionWorkflowTemplateName = workflowTemplateName;
		if (WorkflowExportModeIsEnabled)
		{
			solutionWorkflowTemplateName = solutionWorkflowTemplateName.Trim();
			addWorkflowReceivers = true;
			Verify.NotEmptyTag(893778u, ULSCat.msoulscat_WSS_SolutionExporter, solutionWorkflowTemplateName, "solutionWorkflowTemplateName");
		}
		standardXmlWriterSettings = new XmlWriterSettings();
		standardXmlWriterSettings.Encoding = Encoding.UTF8;
		standardXmlWriterSettings.Indent = true;
		standardXmlWriterSettings.IndentChars = "\t";
		standardXmlWriterSettings.ConformanceLevel = ConformanceLevel.Auto;
		ListInstancesPartitionName = solutionName + ListInstancesPartitionName;
		ListInstancesFilesPartitionName = PathCombine(ListInstancesPartitionName, "Files");
		WorkflowsPartitionName = solutionName + WorkflowsPartitionName;
		ContentTypesPartitionName = solutionName + ContentTypesPartitionName;
		CustomActionPartitionName = solutionName + CustomActionPartitionName;
		SiteDefinitionPartitionName = solutionName + SiteDefinitionPartitionName;
		ModulesPartitionName = solutionName + ModulesPartitionName;
		SiteWorkflowsPartitionName = solutionName + SiteWorkflowsPartitionName;
		FieldsPartitionName = solutionName + FieldsPartitionName;
		WebEventsPartitionName = solutionName + WebEventsPartitionName;
		PropertyBagPartitionName = solutionName + PropertyBagPartitionName;
	}

	public static string ExportWorkflowToList(SPWeb web, string solutionFileName, string title, string description, string workflowTemplateName, string destinationListUrl)
	{
		Verify.ArgumentNotEmptyTag(893779u, ULSCat.msoulscat_WSS_SolutionExporter, workflowTemplateName, "workflowTemplateName");
		Verify.ArgumentNotEmptyTag(893780u, ULSCat.msoulscat_WSS_SolutionExporter, destinationListUrl, "destinationListUrl");
		return ExportWebToGallery(web, solutionFileName, title, description, ExportMode.FullReuse, includeContent: true, workflowTemplateName, destinationListUrl);
	}

	public static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, ExportMode exportMode, bool includeContent)
	{
		return ExportWebToGallery(web, solutionFileName, title, description, exportMode, includeContent, null, null, null, activateSolution: true);
	}

	public static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, ExportMode exportMode, bool includeContent, Action<string> solutionPostProcessor, bool activateSolution)
	{
		return ExportWebToGallery(web, solutionFileName, title, description, exportMode, includeContent, null, null, solutionPostProcessor, activateSolution);
	}

	internal static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, ExportMode exportMode, bool includeContent, string workflowTemplateName, string destinationListUrl)
	{
		return ExportWebToGallery(web, solutionFileName, title, description, exportMode, includeContent, workflowTemplateName, destinationListUrl, null, activateSolution: true);
	}

	private static string ExportWebToGallery(SPWeb web, string solutionFileName, string title, string description, ExportMode exportMode, bool includeContent, string workflowTemplateName, string destinationListUrl, Action<string> solutionPostProcessor, bool activateSolution)
	{
		Verify.ArgumentNotNullTag(893781u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotEmptyTag(893782u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFileName, "solutionFileName");
		string fileName = Path.GetFileName(solutionFileName);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		string extension = Path.GetExtension(fileName);
		string format = fileNameWithoutExtension + "{0}" + extension;
		TemporaryDirectory solutionFileDirectory = null;
		string text = null;
		try
		{
			solutionFileDirectory = new TemporaryDirectory();
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				solutionFileDirectory = new TemporaryDirectory();
			});
		}
		try
		{
			using (solutionFileDirectory)
			{
				try
				{
					solutionFileDirectory.EnsureDirectoryExists();
				}
				catch (Exception ex2)
				{
					string message = SPResource.GetString("SitePackaging_ErrorCreatingTemporaryDirectoryForStagingFiles");
					ULS.SendTraceTag(893783u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex2.ToString());
					throw new InvalidOperationException(message);
				}
				string solutionFileFullPath = PathCombine(solutionFileDirectory.FullPath, fileName);
				SPSolutionExporter sPSolutionExporter = new SPSolutionExporter(web, solutionFileFullPath, title, description, exportMode, includeContent, workflowTemplateName, solutionFileDirectory.FullPath);
				SPList sPList;
				if (sPSolutionExporter.WorkflowExportModeIsEnabled)
				{
					string text2 = null;
					try
					{
						sPList = web.GetList(destinationListUrl);
						if (sPList.BaseTemplate != SPListTemplateType.DocumentLibrary)
						{
							text2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateDestinationListNotDocumentLibrary"), new object[2] { workflowTemplateName, destinationListUrl });
							ULS.SendTraceTag(893784u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2);
							throw new InvalidOperationException(text2);
						}
					}
					catch (FileNotFoundException ex3)
					{
						text2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateDestinationListNotFound"), new object[2] { workflowTemplateName, destinationListUrl });
						ULS.SendTraceTag(893785u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex3.ToString());
						throw new InvalidOperationException(text2);
					}
				}
				else
				{
					sPList = web.Site.GetCatalog(SPListTemplateType.SolutionCatalog);
				}
				SPFolder rootFolder = sPList.RootFolder;
				string text3 = web.Site.MakeFullUrl(sPList.RootFolderUrl);
				int num = 1;
				bool flag = false;
				SPFile sPFile = null;
				while (!flag)
				{
					string text4 = null;
					text4 = ((num != 1) ? string.Format(CultureInfo.InvariantCulture, format, new object[1] { num }) : fileName);
					Verify.NotEmptyTag(893786u, ULSCat.msoulscat_WSS_SolutionExporter, text4, "Error generating file name.");
					string text5 = SPUrlUtility.CombineUrl(rootFolder.Url, text4);
					try
					{
						sPFile = rootFolder.Files.GetFileByUrlNoThrow(text4);
						if (sPFile == null)
						{
							flag = true;
							text = text5;
							break;
						}
						sPFile = null;
					}
					catch (Exception ex4)
					{
						string text6 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorDeterminingFileNameForExportedSolution"), new object[1] { rootFolder.Url });
						ULS.SendTraceTag(893787u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text6 + ", exception=" + ex4.ToString());
						throw new InvalidOperationException(text6);
					}
					num++;
					if (num > MaxSolutionGalleryFileCopies)
					{
						string text7 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorMaximumSolutionCountReached"), new object[2] { MaxSolutionGalleryFileCopies, rootFolder.Url });
						ULS.SendTraceTag(893788u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text7);
						throw new InvalidOperationException(text7);
					}
				}
				sPSolutionExporter.SolutionPostProcessor = solutionPostProcessor;
				solutionFileFullPath = sPSolutionExporter.ExportWebAsSolution();
				SecurityContext.RunAsProcess(delegate
				{
					if (!File.Exists(solutionFileFullPath))
					{
						throw new FileNotFoundException(SPResource.GetString("SitePackaging_ErrorNoSolutionFileToSaveToGallery"), solutionFileFullPath);
					}
				});
				FileStream solutionFileInputStream = null;
				try
				{
					solutionFileInputStream = new FileStream(solutionFileFullPath, FileMode.Open);
				}
				catch (UnauthorizedAccessException)
				{
					SecurityContext.RunAsProcess(delegate
					{
						solutionFileInputStream = new FileStream(solutionFileFullPath, FileMode.Open);
					});
				}
				using (solutionFileInputStream)
				{
					try
					{
						Hashtable hashtable = new Hashtable();
						if (!string.IsNullOrEmpty(title))
						{
							hashtable["SolutionTitle"] = title;
						}
						if (!string.IsNullOrEmpty(description))
						{
							hashtable["SolutionDescription"] = description;
						}
						ULS.SendTraceTag(2168918u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Adding solution {0} to solution gallery {1}.", text, text3);
						sPFile = rootFolder.Files.Add(text, solutionFileInputStream, hashtable);
						ULS.SendTraceTag(2168919u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Added solution {0} to solution gallery {1}.", text, text3);
						if (sPList.BaseTemplate == SPListTemplateType.SolutionCatalog && activateSolution)
						{
							SPUserSolution sPUserSolution = web.Site.Solutions.Add(sPFile.Item.ID);
							if (sPUserSolution == null)
							{
								ULS.SendTraceTag(2168920u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Unexpected, "The solution {0} could not be added to solution gallery {1}.", text, text3);
								SPUtility.ThrowArgumentExceptionWithTraceTag(2168921u, ULSCat.msoulscat_WSS_SolutionExporter, "solution", typeof(ArgumentNullException));
							}
							ULS.SendTraceTag(2168922u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Activating site collection scoped features for solution {0}.", text);
							web.Site.Solutions.EnsureSiteCollectionFeaturesActivated(sPUserSolution);
							ULS.SendTraceTag(2168923u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Activated site collection scoped features for solution {0}", text);
						}
					}
					catch (Exception ex6)
					{
						string message2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorCopyingTemporarySolutionFileToSolutionsGallery"), new object[1] { text });
						ULS.SendTraceTag(893789u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex6.ToString());
						throw new InvalidOperationException(message2);
					}
				}
				return text;
			}
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				solutionFileDirectory.Dispose();
			});
			return text;
		}
	}

	private static string GenerateGalleryFileName(SPFolder rootGalleryFolder, string originalFileName)
	{
		int i = 1;
		string text = originalFileName;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
		string extension = Path.GetExtension(originalFileName);
		string format = fileNameWithoutExtension + "{0}" + extension;
		SPWeb parentWeb = rootGalleryFolder.ParentWeb;
		string text2;
		for (; i <= MaxSolutionGalleryFileCopies; i++)
		{
			if (i > 1)
			{
				text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { i });
			}
			try
			{
				if (rootGalleryFolder.Files.GetFileByUrlNoThrow(text) == null)
				{
					return text;
				}
			}
			catch (Exception ex)
			{
				text2 = string.Format(parentWeb.UICulture, SPResource.GetString("SitePackaging_ErrorDeterminingFileNameForExportedSolution"), new object[1] { rootGalleryFolder.Url });
				ULS.SendTraceTag(1401634u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2 + ", exception=" + ex.ToString());
				throw new InvalidOperationException(text2);
			}
		}
		text2 = string.Format(parentWeb.UICulture, SPResource.GetString("SitePackaging_ErrorMaximumSolutionCountReached"), new object[2] { MaxSolutionGalleryFileCopies, rootGalleryFolder.Url });
		ULS.SendTraceTag(1401635u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2);
		throw new InvalidOperationException(text2);
	}

	private static FileStream OpenTemporaryFile(string filePath)
	{
		FileStream fs = null;
		try
		{
			return new FileStream(filePath, FileMode.Open);
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				if (!File.Exists(filePath))
				{
					throw new FileNotFoundException(SPResource.GetString("SitePackaging_ErrorNoSolutionFileToSaveToGallery"), filePath);
				}
				fs = new FileStream(filePath, FileMode.Open);
			});
		}
		return fs;
	}

	internal static string ExportToGallery(SPWeb web, SPList solutionList, string solutionFileName, string solutionTitle, string solutionDescription, SolutionExportMethod exportMethod)
	{
		Verify.ArgumentNotNullTag(1401664u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotEmptyTag(1401665u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFileName, "solutionFileName");
		Verify.ArgumentNotNullTag(1401666u, ULSCat.msoulscat_WSS_SolutionExporter, solutionList, "solutionList");
		TemporaryDirectory solutionFileDirectory = null;
		try
		{
			solutionFileDirectory = new TemporaryDirectory();
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				solutionFileDirectory = new TemporaryDirectory();
			});
		}
		try
		{
			using (solutionFileDirectory)
			{
				using SolutionExporterTemporaryDirectory solutionExporterTemporaryDirectory = new SolutionExporterTemporaryDirectory(Path.GetTempPath());
				try
				{
					solutionFileDirectory.EnsureDirectoryExists();
				}
				catch (Exception ex2)
				{
					string message = SPResource.GetString("SitePackaging_ErrorCreatingTemporaryDirectoryForStagingFiles");
					ULS.SendTraceTag(1401667u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex2.ToString());
					throw new InvalidOperationException(message);
				}
				solutionList.CheckPermissions(SPBasePermissions.AddListItems | SPBasePermissions.ManageLists);
				string text = GenerateGalleryFileName(solutionList.RootFolder, Path.GetFileName(solutionFileName));
				string text2 = PathCombine(solutionFileDirectory.FullPath, text);
				Guid guid = exportMethod(text2, solutionExporterTemporaryDirectory);
				string text3 = SPUrlUtility.CombineUrl(solutionList.RootFolderUrl, text);
				using (FileStream file = OpenTemporaryFile(text2))
				{
					try
					{
						Hashtable hashtable = new Hashtable();
						if (!string.IsNullOrEmpty(solutionTitle))
						{
							hashtable["SolutionTitle"] = solutionTitle;
						}
						if (!string.IsNullOrEmpty(solutionDescription))
						{
							hashtable["SolutionDescription"] = solutionDescription;
						}
						hashtable["SolutionId"] = guid.ToString("B");
						SPFile sPFile = solutionList.RootFolder.Files.Add(text3, file, hashtable);
						if (SPListTemplateType.SolutionCatalog == solutionList.BaseTemplate)
						{
							web.Site.Solutions.EnsureSiteCollectionFeaturesActivated(web.Site.Solutions.Add(sPFile.Item.ID));
						}
					}
					catch (Exception ex3)
					{
						string message2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorCopyingTemporarySolutionFileToSolutionsGallery"), new object[1] { text3 });
						ULS.SendTraceTag(1401668u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex3.ToString());
						throw new InvalidOperationException(message2);
					}
				}
				return text3;
			}
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				solutionFileDirectory.Dispose();
			});
			return null;
		}
	}

	public static void ExportWeb(SPWeb web, string solutionFilePath, string title, string description, ExportMode exportMode, bool includeContent)
	{
		Verify.ArgumentNotNullTag(893790u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotEmptyTag(893791u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
		SPSolutionExporter sPSolutionExporter = new SPSolutionExporter(web, solutionFilePath, title, description, exportMode, includeContent, null, null);
		sPSolutionExporter.ExportWebAsSolution();
	}

	internal static void ExportWeb(SPWeb web, string solutionFilePath, string title, string description, ExportMode exportMode, bool includeContent, string stagingDirectoryRoot)
	{
		Verify.ArgumentNotNullTag(893792u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotEmptyTag(893793u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
		SPSolutionExporter sPSolutionExporter = new SPSolutionExporter(web, solutionFilePath, title, description, exportMode, includeContent, null, stagingDirectoryRoot);
		sPSolutionExporter.ExportWebAsSolution();
	}

	public static void ExportWorkFlowTemplate(SPWeb web, string solutionFilePath, string title, string description, string workflowTemplateName)
	{
		Verify.ArgumentNotNullTag(893794u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotNullTag(893795u, ULSCat.msoulscat_WSS_SolutionExporter, workflowTemplateName, "workflowTemplateName");
		Verify.ArgumentNotEmptyTag(893824u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "solutionFilePath");
		SPSolutionExporter sPSolutionExporter = new SPSolutionExporter(web, solutionFilePath, title, description, ExportMode.FullReuse, includeContent: false, workflowTemplateName, null);
		sPSolutionExporter.ExportWebAsSolution();
	}

	internal static string ExportWorkflowServiceFolderToList(SPFolder folder, string solutionFileName, string title, string description, SPList solutionList, Dictionary<string, string> configuration)
	{
		return ExportToGallery(folder.ParentWeb, solutionList, solutionFileName, title, description, delegate(string temporaryFile, SolutionExporterTemporaryDirectory stagingArea)
		{
			Guid guid = Guid.NewGuid();
			SPWeb parentWeb = folder.ParentWeb;
			SPSolutionExporter exportRun = new SPSolutionExporter(parentWeb, temporaryFile, title, description, ExportMode.FullReuse, includeContent: true, null, null);
			exportRun.listUrlByGuid = exportRun.GenerateGuidList();
			exportRun.isExportingWorkflowServiceFolder = true;
			exportRun.workflowServiceFolderConfiguration = configuration;
			exportRun.stagingArea = stagingArea;
			exportRun.propertiesOfFolders = new SortedList<string, ExportPropertyBag>();
			exportRun.filesNotExportedYet = new SortedList<string, SPFileInfo>();
			exportRun.WebWebParts = new SortedList<string, List<WebWebPart>>();
			exportRun.GetFilesInFolderTree(folder, exportRun.filesNotExportedYet, null);
			long num = 0L;
			foreach (KeyValuePair<string, SPFileInfo> item in exportRun.filesNotExportedYet)
			{
				num += item.Value.Length;
			}
			if (num > MaxSolutionFileSize)
			{
				string text = string.Format(parentWeb.UICulture, SPResource.GetString("SitePackaging_ErrorFileContentTooLarge"), new object[1] { MaxSolutionFileSize });
				ULS.SendTraceTag(1401669u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text + ", totalFileSizeEstimate = " + num.ToString(CultureInfo.InvariantCulture));
				throw new SPException(text);
			}
			exportRun.solutionWorkflowTemplateName = "-";
			ListInstancesExportSummaryInfo featureExportSummaryInfo = exportRun.ExportListsSingle();
			exportRun.solutionWorkflowTemplateName = null;
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(exportRun.CreateXmlWriterInStagingArea("manifest.xml"), "manifest.xml"))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Solution", "http://schemas.microsoft.com/sharepoint/"))
				{
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, guid);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SharePointProductVersion", null, SPVersion.FullBuildVersion);
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FeatureManifests", null))
					{
						AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, featureExportSummaryInfo);
					}
					if (exportRun.activationDependencies != null && exportRun.activationDependencies.Count > 0)
					{
						using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependencies", null))
						{
							foreach (KeyValuePair<string, string> activationDependency in exportRun.activationDependencies)
							{
								using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependency", null))
								{
									WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, activationDependency.Key);
									WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionName", null, activationDependency.Value);
								}
							}
						}
					}
				}
			}
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(stagingArea.FullPath);
				exportRun.PerformGuidFixupOnDirectory(directoryInfo);
			}
			catch (Exception ex)
			{
				string message = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
				ULS.SendTraceTag(1705744u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
				throw new InvalidOperationException(message);
			}
			try
			{
				exportRun.GenerateCabinetFileFromStagingArea(temporaryFile);
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					exportRun.GenerateCabinetFileFromStagingArea(temporaryFile);
				});
			}
			return guid;
		});
	}

	internal static void ThrowIfCantExportSite(SPWeb web)
	{
		ThrowIfCantExportSite(web, workflowExportModeIsEnabled: false);
	}

	internal static void ThrowIfCantExportSite(SPWeb web, bool workflowExportModeIsEnabled)
	{
		if (!web.SaveSiteAsTemplateEnabled && !workflowExportModeIsEnabled)
		{
			string text = string.Format(web.UICulture, SPResource.GetString("SitePackaging_SaveSiteAsTemplateDisabled"));
			ULS.SendTraceTag(2375815u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
			throw new SPException(text);
		}
	}

	private string ExportWebAsSolution()
	{
		Verify.NotNullTag(893825u, ULSCat.msoulscat_WSS_SolutionExporter, web, "The member variable this.web cannot be null at this point.");
		Verify.NotEmptyTag(893826u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFilePath, "The member variable this.solutionFilePath cannot be empty at this point.");
		Verify.NotNullTag(893827u, ULSCat.msoulscat_WSS_SolutionExporter, solutionTitle, "The member variable this.solutionTitle cannot be null at this point.");
		Verify.NotNullTag(893828u, ULSCat.msoulscat_WSS_SolutionExporter, solutionDescription, "The member variable this.solutionDescription cannot be null at this point.");
		Verify.NotEmptyTag(893829u, ULSCat.msoulscat_WSS_SolutionExporter, stagingDirectoryRoot, "The member variable this.stagingDirectoryRoot cannot be empty at this point.");
		ULS.SendTraceTag(893830u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "SolutionExporter.ExportSite() was entered, web.ServerRelativeUrl='{0}', solutionFileName='{1}', stagingDirectoryRoot='{2}'", web.ServerRelativeUrl, solutionFilePath, stagingDirectoryRoot);
		ThrowIfCantExportSite(web, WorkflowExportModeIsEnabled);
		if (web.IsAppWeb)
		{
			string text = SPResource.GetString("Apps_FunctionalityNotSupported");
			ULS.SendTraceTag(2376992u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, text);
			throw new InvalidOperationException(text);
		}
		if (!WorkflowExportModeIsEnabled && SolutionPostProcessor == null)
		{
			IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(web);
			if (appInstances.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPAppInstance item in appInstances)
				{
					stringBuilder.AppendLine();
					stringBuilder.Append(item.Title);
				}
				stringBuilder.AppendLine();
				ULS.SendTraceTag(2475855u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Cannot export web because it has apps installed on it. List of apps: {0}", stringBuilder.ToString());
				throw new SPException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ContainsApps"), new object[1] { stringBuilder.ToString() }));
			}
		}
		SecurityContext.RunAsProcess(delegate
		{
			Verify.IsTrueTag(893831u, ULSCat.msoulscat_WSS_SolutionExporter, Directory.Exists(stagingDirectoryRoot), typeof(DirectoryNotFoundException), "The specified staging directory root does not exist.");
		});
		web.GetCatalog(SPListTemplateType.SolutionCatalog)?.CheckPermissions(SPBasePermissions.AddListItems | SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages);
		string cleanedSolutionPath = null;
		string solutionFileDirectory = Path.GetDirectoryName(solutionFilePath);
		SecurityContext.RunAsProcess(delegate
		{
			if (!string.IsNullOrEmpty(solutionFileDirectory) && !Directory.Exists(solutionFileDirectory))
			{
				string text3 = SPResource.GetString("SitePackaging_SolutionFileDirectoryNotValid");
				ULS.SendTraceTag(893832u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text3);
				throw new InvalidOperationException(text3);
			}
		});
		try
		{
			using (stagingArea = new SolutionExporterTemporaryDirectory(stagingDirectoryRoot))
			{
				try
				{
					stagingArea.EnsureDirectoryExists();
				}
				catch (Exception ex)
				{
					string message = SPResource.GetString("SitePackaging_ErrorCreatingTemporaryDirectoryForStagingFiles");
					ULS.SendTraceTag(893833u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
					throw new InvalidOperationException(message);
				}
				try
				{
					listUrlByGuid = GenerateGuidList();
				}
				catch (Exception ex2)
				{
					string message2 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
					ULS.SendTraceTag(893834u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex2.ToString());
					throw new InvalidOperationException(message2);
				}
				try
				{
					GenerateSolutionFiles();
				}
				catch (SPException ex3)
				{
					ULS.SendTraceTag(893835u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex3.ToString());
					throw;
				}
				catch (FileNotFoundException ex4)
				{
					ULS.SendTraceTag(893836u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex4.ToString());
					throw;
				}
				catch (PathTooLongException)
				{
					string text2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_FileNameTooLong"));
					ULS.SendTraceTag(893837u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2);
					throw new SPException(text2);
				}
				catch (Exception ex6)
				{
					string message3 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
					ULS.SendTraceTag(893838u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex6.ToString());
					throw new InvalidOperationException(message3);
				}
				try
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(stagingArea.FullPath);
					PerformGuidFixupOnDirectory(directoryInfo);
				}
				catch (Exception ex7)
				{
					string message4 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
					ULS.SendTraceTag(893839u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex7.ToString());
					throw new InvalidOperationException(message4);
				}
				if (SolutionPostProcessor != null)
				{
					string solutionPostProcessorName = SolutionPostProcessorName;
					ULS.SendTraceTag(1411213u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Start of solution post processing. Web: '{0}', Solution Name: '{1}', Solution Post-Processor: {2}.", web.ServerRelativeUrl, solutionName, solutionPostProcessorName);
					try
					{
						SolutionPostProcessor(stagingArea.FullPath);
					}
					catch (Exception ex8)
					{
						ULS.SendTraceTag(1411214u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "Exception thrown during solution post processing. Web: '{0}', Solution Name: '{1}', Solution Post-Processor: {2}. Exception: {3}", web.ServerRelativeUrl, solutionName, solutionPostProcessorName, ex8.ToString());
						throw;
					}
					ULS.SendTraceTag(1411215u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "End of solution post processing. Web: '{0}', Solution Name: '{1}', Solution Post-Processor: {2}.", web.ServerRelativeUrl, solutionName, solutionPostProcessorName);
				}
				EnsureTotalFileSizeIsInLimit();
				try
				{
					cleanedSolutionPath = GenerateCabinetFileFromStagingArea(solutionFilePath);
				}
				catch (UnauthorizedAccessException)
				{
					SecurityContext.RunAsProcess(delegate
					{
						cleanedSolutionPath = GenerateCabinetFileFromStagingArea(solutionFilePath);
					});
				}
				catch (Exception ex10)
				{
					string message5 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorGeneratingCABFileFromStagingArea"), new object[1] { solutionFilePath });
					ULS.SendTraceTag(893840u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex10.ToString());
					throw new InvalidOperationException(message5);
				}
				SecurityContext.RunAsProcess(delegate
				{
					Verify.IsTrueTag(893841u, ULSCat.msoulscat_WSS_SolutionExporter, File.Exists(solutionFilePath), "Generation of the CAB file '{0}' did not throw an exception yet the file does not exist.", solutionFilePath);
				});
			}
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				stagingArea.Dispose();
			});
		}
		stagingArea = null;
		ULS.SendTraceTag(893842u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "SolutionExporter.ExportWeb() was left cleanly");
		return cleanedSolutionPath;
	}

	private void GenerateSolutionFiles()
	{
		propertiesOfFolders = new SortedList<string, ExportPropertyBag>();
		if (!WorkflowExportModeIsEnabled)
		{
			ExportWebWebParts();
		}
		searchSettingsListExists = VerifySearchConfigListExists(web);
		filesNotExportedYet = GetFilesInWeb(solutionWorkflowTemplateName);
		WebEventSummaryInfo webEventSummaryInfo = ExportWebEvents();
		ListInstancesExportSummaryInfo listInstancesExportSummaryInfo = ExportLists();
		WorkflowExportSummaryInfo workflowExportSummaryInfo = ExportWebWorkflows(listInstancesExportSummaryInfo);
		ModuleExportSummaryInfo moduleExportSummaryInfo = ExportModules();
		CustomActionExportSummaryInfo customActionExportSummaryInfo = ExportUserCustomActions(listInstancesExportSummaryInfo);
		WorkflowExportSummaryInfo workflowExportSummaryInfo2 = null;
		if (exportMode == ExportMode.FullPortability)
		{
			workflowExportSummaryInfo2 = ExportSiteWorkflows();
		}
		Guid guid = Guid.NewGuid();
		string text = null;
		if (!WorkflowExportModeIsEnabled)
		{
			text = ExportPropertyBags(guid);
		}
		BuildFeatureGuid_Comments(out var featureGuids, out var comments, listInstancesExportSummaryInfo, moduleExportSummaryInfo, customActionExportSummaryInfo, workflowExportSummaryInfo2, workflowExportSummaryInfo, webEventSummaryInfo, text, guid);
		SiteTemplateExportSummaryInfo featureExportSummaryInfo = null;
		if (!WorkflowExportModeIsEnabled)
		{
			featureExportSummaryInfo = ExportSiteDefinition(featureGuids, comments);
		}
		ULS.SendTraceTag(893844u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating solution manifest file '{0}'", "manifest.xml");
		using ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea("manifest.xml"), "manifest.xml");
		using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Solution", "http://schemas.microsoft.com/sharepoint/"))
		{
			Guid guid2 = Guid.NewGuid();
			WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, guid2);
			WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SharePointProductVersion", null, SPVersion.FullBuildVersion);
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FeatureManifests", null))
			{
				AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, listInstancesExportSummaryInfo);
				AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, moduleExportSummaryInfo);
				AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, workflowExportSummaryInfo);
				AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, featureExportSummaryInfo);
				if (customActionExportSummaryInfo != null)
				{
					AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, customActionExportSummaryInfo);
				}
				if (webEventSummaryInfo != null)
				{
					AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, webEventSummaryInfo);
				}
				if (exportMode == ExportMode.FullPortability && workflowExportSummaryInfo2 != null)
				{
					AddFeatureManifestElementIfNotNull(scopedXmlWriter.Value, workflowExportSummaryInfo2);
				}
				if (text != null)
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FeatureManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Location", null, text);
					}
				}
			}
			if (activationDependencies == null || activationDependencies.Count <= 0)
			{
				return;
			}
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependencies", null))
			{
				foreach (KeyValuePair<string, string> activationDependency in activationDependencies)
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ActivationDependency", null))
					{
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionId", null, activationDependency.Key);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SolutionName", null, activationDependency.Value);
					}
				}
			}
		}
	}

	private void EnsureTotalFileSizeIsInLimit()
	{
		long totalFileSize = stagingArea.GetTotalFileSize();
		if (totalFileSize > MaxSolutionFileSize)
		{
			string text = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorFileContentTooLarge"), new object[1] { MaxSolutionFileSize });
			ULS.SendTraceTag(893845u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text, ", totalFileSize = " + totalFileSize.ToString(CultureInfo.InvariantCulture));
			throw new SPException(text);
		}
		ULS.SendTraceTag(893846u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Allowing CAB generation with totalFileSize = {0}", totalFileSize);
	}

	private void BuildFeatureGuid_Comments(out Guid[] featureGuids, out string[] comments, ListInstancesExportSummaryInfo listInstancesExportSummaryInfo, ModuleExportSummaryInfo moduleExportSummaryInfo, CustomActionExportSummaryInfo customActionExportSummaryInfo, WorkflowExportSummaryInfo siteWorkflowExportSummaryInfo, WorkflowExportSummaryInfo webWorkflowExportSummaryInfo, WebEventSummaryInfo webEventSummaryInfo, string propBagFeaturePath, Guid propertyBagFeatureId)
	{
		comments = new string[7];
		featureGuids = new Guid[7];
		int num = 0;
		if (listInstancesExportSummaryInfo != null)
		{
			ref Guid reference = ref featureGuids[num];
			reference = listInstancesExportSummaryInfo.FeatureId;
			comments[num] = "List Feature";
			num++;
		}
		if (moduleExportSummaryInfo != null)
		{
			ref Guid reference2 = ref featureGuids[num];
			reference2 = moduleExportSummaryInfo.FeatureId;
			comments[num] = "Module Feature";
			num++;
		}
		if (webWorkflowExportSummaryInfo != null)
		{
			ref Guid reference3 = ref featureGuids[num];
			reference3 = webWorkflowExportSummaryInfo.FeatureId;
			comments[num] = "Web Workflow Feature";
			num++;
		}
		if (webEventSummaryInfo != null)
		{
			ref Guid reference4 = ref featureGuids[num];
			reference4 = webEventSummaryInfo.FeatureId;
			comments[num] = "Web EventReceivers Feature";
			num++;
		}
		if (siteWorkflowExportSummaryInfo != null && exportMode == ExportMode.FullPortability)
		{
			ref Guid reference5 = ref featureGuids[num];
			reference5 = siteWorkflowExportSummaryInfo.FeatureId;
			comments[num] = "Site WorkFlow Feature";
			num++;
		}
		if (customActionExportSummaryInfo != null)
		{
			ref Guid reference6 = ref featureGuids[num];
			reference6 = customActionExportSummaryInfo.FeatureId;
			comments[num] = "CustomAction Feature";
			num++;
		}
		if (propBagFeaturePath != null)
		{
			featureGuids[num] = propertyBagFeatureId;
			comments[num] = "Property Bag Feature";
			num++;
		}
	}

	private static void AddFeatureManifestElementIfNotNull(XmlWriter writer, FeatureExportSummaryInfo featureExportSummaryInfo)
	{
		if (featureExportSummaryInfo != null)
		{
			using (new ScopedXmlWriterElement(writer, string.Empty, "FeatureManifest", null))
			{
				WriteXmlAttribute(writer, string.Empty, "Location", null, featureExportSummaryInfo.FeatureFileRelativePath);
			}
		}
	}

	private SortedList<string, SPFileInfo> GetFilesInWeb(string workflowTemplateName)
	{
		Verify.ArgumentNotNullTag(893847u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.IsTrueTag(893848u, ULSCat.msoulscat_WSS_SolutionExporter, web.Exists, "The specified SPWeb instance does not exist.");
		SortedList<string, SPFileInfo> sortedList = new SortedList<string, SPFileInfo>();
		List<Guid> list = new List<Guid>();
		foreach (SPList list2 in web.Lists)
		{
			if (list2 == null || !ShouldExportUrl(list2.RootFolderUrl, UrlComparison.ExactRoot))
			{
				continue;
			}
			foreach (SPView view in list2.Views)
			{
				list.Add(view.ID);
			}
		}
		if (!string.IsNullOrEmpty(workflowTemplateName))
		{
			GetFilesForWorkflow(workflowTemplateName, sortedList);
			return sortedList;
		}
		GetFilesInFolderTree(web.RootFolder, sortedList, list);
		if (web.ThemedCssFolderUrl != null)
		{
			try
			{
				SPFolder folder = web.GetFolder(web.ThemedCssFolderUrl);
				if (folder.Files.Count > 0)
				{
					ThemeAppliedInWeb = folder.Url;
					if (!propertiesOfFolders.ContainsKey(folder.Url) && !propertiesOfFolders.ContainsKey(folder.Url))
					{
						propertiesOfFolders.Add(folder.Url, new ExportPropertyBag(folder.Properties, "Folder", _includeItem: false, _isRootWebOnly: false));
					}
				}
				foreach (SPFile file in folder.Files)
				{
					SPFileInfo fileInfo = GetFileInfo(file, folder.Url, getFileListId: false);
					if (fileInfo != null && !sortedList.ContainsKey(fileInfo.OldUrl))
					{
						sortedList.Add(fileInfo.OldUrl, fileInfo);
					}
				}
			}
			catch (ArgumentException ex)
			{
				ThemeAppliedInWeb = web.ThemedCssFolderUrl;
				ULS.SendTraceTag(893849u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInWeb failed for getting folder {0}", web.ThemedCssFolderUrl + ex.ToString());
				return sortedList;
			}
		}
		return sortedList;
	}

	private SPFileInfo GetFileInfo(SPFile file, string folderUrl, bool getFileListId)
	{
		SPFileInfo sPFileInfo = new SPFileInfo();
		bool cleaned = false;
		sPFileInfo.CustomizedPageStatus = file.CustomizedPageStatus;
		sPFileInfo.OldFileName = file.Name;
		sPFileInfo.OldUrl = file.Url;
		sPFileInfo.FolderUrl = folderUrl;
		if (file.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
		{
			sPFileInfo.FileName = file.Name;
			sPFileInfo.Url = file.Url;
		}
		else
		{
			sPFileInfo.FileName = CleanFileName(file.Name, unique: true, out cleaned);
			if (file.Url.Contains(file.Name))
			{
				sPFileInfo.Url = file.Url.Replace(file.Name, sPFileInfo.FileName);
			}
			if (sPFileInfo.Url.Contains("/"))
			{
				string url = sPFileInfo.Url;
				string text = url.Substring(url.LastIndexOf('/'), url.Length - url.LastIndexOf('/'));
				sPFileInfo.Url = CleanPathName(sPFileInfo.Url.Replace(text, string.Empty), '/') + text;
			}
		}
		SPList containingList = file.GetContainingList();
		if (containingList != null)
		{
			if (0 != (containingList.Flags & 0x4000))
			{
				sPFileInfo.IsRootWebOnly = true;
			}
			else
			{
				sPFileInfo.IsRootWebOnly = false;
			}
		}
		if (file.InDocumentLibrary)
		{
			if (file.Item == null)
			{
				sPFileInfo.FileHasItem = false;
			}
			else
			{
				sPFileInfo.FileHasItem = true;
				if (containingList == null)
				{
					containingList = file.GetContainingList();
				}
				if (containingList != null)
				{
					bool flag = IsSearchConfigurationList(containingList);
					if (ShouldAlwaysIncludeContentForList(containingList) && !flag)
					{
						sPFileInfo.SkipFile = false;
					}
					else if ((!includeWebContent && containingList.BaseTemplate != SPListTemplateType.NoCodeWorkflows) || (containingList.Flags & 0x2000) != 0 || flag)
					{
						sPFileInfo.SkipFile = true;
					}
				}
			}
		}
		else
		{
			sPFileInfo.FileHasItem = false;
		}
		sPFileInfo.InDocumentLibrary = file.InDocumentLibrary;
		if (file.Properties["DontSaveInTemplate"] != null)
		{
			string text2 = file.Properties["DontSaveInTemplate"].ToString();
			if (text2.Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				sPFileInfo.SkipFile = true;
			}
		}
		if (containingList != null && !ShouldExportUrl(containingList.RootFolderUrl, UrlComparison.ExactRoot))
		{
			sPFileInfo.SkipFile = true;
		}
		if (file.Properties.Count > 0 && !sPFileInfo.SkipFile)
		{
			sPFileInfo.FileProperties = new ExportPropertyBag(file.Properties, "File", _includeItem: false, sPFileInfo.IsRootWebOnly);
			if (!propertiesOfFolders.ContainsKey(sPFileInfo.OldUrl))
			{
				propertiesOfFolders.Add(sPFileInfo.OldUrl, new ExportPropertyBag(file.Properties, "File", _includeItem: false, sPFileInfo.IsRootWebOnly));
			}
		}
		sPFileInfo.Length = file.Length;
		sPFileInfo.SetupPath = file.SetupPath;
		sPFileInfo.HasFowardLinks = false;
		if (file.ForwardLinks != null && file.ForwardLinks.Count > 0)
		{
			sPFileInfo.HasFowardLinks = true;
		}
		if (getFileListId)
		{
			try
			{
				sPFileInfo.ListId = ((file.ListItemAllFields != null) ? file.ListItemAllFields.ParentList.ID : Guid.Empty);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(893851u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "Error in getting List Id of a file: " + ex.ToString());
			}
		}
		return sPFileInfo;
	}

	private string CleanPathName(string pathname, char splitOn)
	{
		string[] array = pathname.Split(splitOn);
		bool cleaned = false;
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			if (CleanedPaths.ContainsKey(array[i]))
			{
				array[i] = CleanedPaths[array[i]];
			}
			else
			{
				string key = array[i];
				array[i] = CleanFileName(array[i], unique: true, out cleaned);
				if (cleaned)
				{
					CleanedPaths.Add(key, array[i]);
				}
			}
			text = (string.IsNullOrEmpty(text) ? array[i] : (text + splitOn + array[i]));
		}
		return text;
	}

	private string CleanFileName(string filename, bool unique, out bool cleaned)
	{
		cleaned = false;
		if (!string.IsNullOrEmpty(filename))
		{
			for (int i = 0; i < filename.Length; i++)
			{
				if ((!char.IsLetterOrDigit(filename[i]) && filename[i] != '-' && filename[i] != '_' && filename[i] != '.' && filename[i] != '\\' && filename[i] != ' ') || filename[i] > '\u007f')
				{
					filename = filename.Replace(filename[i].ToString(), " ");
					cleaned = true;
				}
			}
			if (cleaned && unique)
			{
				filename = filename.Replace(" ", string.Empty);
				while (filename.IndexOf("..") >= 0)
				{
					filename = filename.Replace("..", ".");
				}
				filename = MakeUnique + filename;
				MakeUnique++;
			}
			return filename;
		}
		return string.Empty;
	}

	private void GetFilesForWorkflow(string workflowTemplateName, SortedList<string, SPFileInfo> filesInFolder)
	{
		Verify.ArgumentNotNullTag(893852u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotEmptyTag(893853u, ULSCat.msoulscat_WSS_SolutionExporter, workflowTemplateName, "workflowTemplateName");
		Verify.ArgumentNotNullTag(893854u, ULSCat.msoulscat_WSS_SolutionExporter, filesInFolder, "filesInFolder");
		ULS.SendTraceTag(893855u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesForWorkflow() looking at folder: '{0}'", workflowTemplateName);
		SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.NoCodeWorkflows);
		SPListCollection listsOfTemplate2 = web.GetListsOfTemplate(SPListTemplateType.NoCodePublic);
		List<SPList> list = new List<SPList>();
		foreach (SPList item3 in listsOfTemplate)
		{
			list.Add(item3);
		}
		foreach (SPList item4 in listsOfTemplate2)
		{
			list.Add(item4);
		}
		if (list.Count <= 0)
		{
			string text = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateWorkflowFolderNotFound"), new object[1] { workflowTemplateName });
			ULS.SendTraceTag(893856u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
			throw new SPException(text);
		}
		SPFolder sPFolder = null;
		bool isRootWebOnly = false;
		foreach (SPList item5 in list)
		{
			SPFolder rootFolder = item5.RootFolder;
			string strUrl = rootFolder.ServerRelativeUrl + "/" + workflowTemplateName;
			SPFolder folder = web.GetFolder(strUrl);
			if (!folder.Exists)
			{
				ULS.SendTraceTag(893857u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "The folder at url '{1}' does not have a workflow template named '{0}', will skip this folder.", workflowTemplateName, rootFolder.ServerRelativeUrl);
			}
			else if (sPFolder == null)
			{
				sPFolder = folder;
				if (0 != (item5.Flags & 0x4000))
				{
					isRootWebOnly = true;
				}
				ULS.SendTraceTag(893858u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Will export '{0}' workflow template from folder at url '{1}'", workflowTemplateName, rootFolder.ServerRelativeUrl);
			}
			else
			{
				ULS.SendTraceTag(893859u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "The folder at url '{1}' does have a workflow template named '{0}', but will export the previous workflow found.", workflowTemplateName, rootFolder.ServerRelativeUrl);
			}
		}
		if (sPFolder == null)
		{
			string text = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingWorkflowTemplateFolderNotFound"), new object[1] { workflowTemplateName });
			ULS.SendTraceTag(893888u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
			throw new SPException(text);
		}
		if (!propertiesOfFolders.ContainsKey(sPFolder.Url))
		{
			propertiesOfFolders.Add(sPFolder.Url, new ExportPropertyBag(sPFolder.Properties, "Folder", _includeItem: false, isRootWebOnly));
		}
		foreach (SPFile file in sPFolder.Files)
		{
			SPFileInfo fileInfo = GetFileInfo(file, sPFolder.Url, getFileListId: true);
			if (fileInfo != null)
			{
				filesInFolder.Add(fileInfo.OldUrl, fileInfo);
			}
			ULS.SendTraceTag(893889u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesForWorkFlow() found file: '{0}' with {1} web parts", fileInfo.Url, fileInfo.WebParts.Count);
		}
	}

	private static bool IsDontSaveInTemplate(SPFolder folder)
	{
		if (IsDontSaveInTemplate(folder.Properties))
		{
			return true;
		}
		SPList parentListNoThrow = folder.ParentListNoThrow;
		if (parentListNoThrow != null && parentListNoThrow.BaseType != SPBaseType.DocumentLibrary && parentListNoThrow.BaseType != SPBaseType.Survey)
		{
			string serverRelativeUrl = folder.ServerRelativeUrl;
			string rootFolderUrl = parentListNoThrow.RootFolderUrl;
			if (serverRelativeUrl.StartsWith(rootFolderUrl + "/attachments/", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsDontSaveInTemplate(Hashtable properties)
	{
		bool result = false;
		object obj = properties["DontSaveInTemplate"];
		if (obj != null)
		{
			result = (obj.ToString().Equals("true", StringComparison.OrdinalIgnoreCase) ? true : false);
		}
		return result;
	}

	private void GetFilesInFolderTree(SPFolder folder, SortedList<string, SPFileInfo> filesInFolder, List<Guid> webViews)
	{
		Verify.ArgumentNotNullTag(893890u, ULSCat.msoulscat_WSS_SolutionExporter, web, "web");
		Verify.ArgumentNotNullTag(893891u, ULSCat.msoulscat_WSS_SolutionExporter, folder, "folder");
		Verify.ArgumentNotNullTag(893892u, ULSCat.msoulscat_WSS_SolutionExporter, filesInFolder, "filesInFolder");
		ULS.SendTraceTag(893893u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() looking at folder: '{0}'", folder.Url);
		int num = 0;
		bool flag = false;
		bool flag2 = IsDontSaveInTemplate(folder);
		if (flag2)
		{
			ExcludeFolders.Add(SPUtility.ConcatUrls(folder.Url, string.Empty));
			return;
		}
		if (folder.Url != null && !ShouldExportUrl(folder.Url, UrlComparison.Exact | UrlComparison.Prefix))
		{
			flag = true;
		}
		if (!propertiesOfFolders.ContainsKey(folder.Url) && !flag2)
		{
			bool isRootWebOnly = false;
			SPList parentListNoThrow = folder.ParentListNoThrow;
			if (parentListNoThrow != null)
			{
				if (0 != (parentListNoThrow.Flags & 0x4000))
				{
					isRootWebOnly = true;
				}
				if (((parentListNoThrow.Flags & 0x2000) == 0 || string.Compare(folder.ServerRelativeUrl, parentListNoThrow.RootFolderUrl, StringComparison.OrdinalIgnoreCase) == 0 || folder.Item == null) && !flag)
				{
					propertiesOfFolders.Add(folder.Url, new ExportPropertyBag(folder.Properties, "Folder", _includeItem: false, isRootWebOnly));
				}
			}
			else if (!flag)
			{
				propertiesOfFolders.Add(folder.Url, new ExportPropertyBag(folder.Properties, "Folder", _includeItem: false, isRootWebOnly));
			}
		}
		foreach (SPFile file in folder.Files)
		{
			if (string.Compare(Path.GetExtension(file.Name), ".dwt", StringComparison.OrdinalIgnoreCase) == 0)
			{
				continue;
			}
			SPFileInfo fileInfo = GetFileInfo(file, folder.Url, getFileListId: false);
			if (string.Compare(Path.GetExtension(file.Name), ".aspx", StringComparison.OrdinalIgnoreCase) == 0)
			{
				List<WebWebPart> list = new List<WebWebPart>();
				if (WebWebParts.ContainsKey(file.ServerRelativeUrl))
				{
					list = WebWebParts[file.ServerRelativeUrl];
				}
				try
				{
					SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
					using (limitedWebPartManager)
					{
						SPAttachedProperties attachedProperties = limitedWebPartManager.WebPartManager.AttachedProperties;
						foreach (object webPart2 in limitedWebPartManager.WebParts)
						{
							if (webPart2 is System.Web.UI.WebControls.WebParts.WebPart webPart)
							{
								SPAttachedProperty hasAttachedOrNonPersonalized = attachedProperties.Get(webPart2, "ExportToWspAsBlob");
								WebPartSummaryInfo webPartSummaryInfo = new WebPartSummaryInfo();
								webPartSummaryInfo.HasAttachedOrNonPersonalized = WebpartAttachedProperty(hasAttachedOrNonPersonalized);
								Guid storageKey = WSSProps.GetStorageKey(webPart, limitedWebPartManager.WebPartManager.AttachedProperties);
								for (int i = 0; i < list.Count; i++)
								{
									WebWebPart webWebPart = list[i];
									if (webWebPart.Id == storageKey)
									{
										webPartSummaryInfo.WebpartStorageKey = storageKey;
										webPartSummaryInfo.BlobWebpart = webWebPart;
										webPartSummaryInfo.FileUrl = file.ServerRelativeUrl;
										break;
									}
								}
								if (webPartSummaryInfo.BlobWebpart != null && webPart2 is BaseXsltListWebPart baseXsltListWebPart)
								{
									webPartSummaryInfo.BlobWebpart.WebId = baseXsltListWebPart.WebId;
								}
								webPartSummaryInfo.WebPartID = webPart.ID;
								webPartSummaryInfo.ZoneIndex = webPart.ZoneIndex;
								try
								{
									webPartSummaryInfo.ZoneId = limitedWebPartManager.GetZoneID(webPart);
									webPart.ExportMode = WebPartExportMode.All;
									XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
									xmlWriterSettings.OmitXmlDeclaration = true;
									StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
									XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
									xmlTextWriter.Formatting = Formatting.Indented;
									limitedWebPartManager.ExportWebPart(webPart, xmlTextWriter);
									webPartSummaryInfo.SerializedXml = stringWriter.ToString();
									if (!string.IsNullOrEmpty(webPartSummaryInfo.SerializedXml))
									{
										string oldValue = web.ID.ToString("D");
										string newValue = Guid.Empty.ToString("D");
										webPartSummaryInfo.SerializedXml = webPartSummaryInfo.SerializedXml.Replace(oldValue, newValue);
									}
									if (webPartSummaryInfo.SerializedXml.Contains("<![CDATA["))
									{
										webPartSummaryInfo.DoEmitBlob = true;
										webPartSummaryInfo.SerializedXml = string.Empty;
										fileInfo.HasFileWithBlobWebPart = true;
										ULS.SendTraceTag(893894u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "CDATA inside CDATA blob");
									}
									Type type = webPart.GetType();
									if (type == typeof(SPUserCodeWebPart))
									{
										webPartSummaryInfo.DoEmitBlob = true;
										webPartSummaryInfo.SerializedXml = string.Empty;
										fileInfo.HasFileWithBlobWebPart = true;
									}
									ListViewWebPart listViewWebPart = webPart as ListViewWebPart;
									XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
									if (listViewWebPart != null)
									{
										webPartSummaryInfo.IsView = webViews.Contains(listViewWebPart.View.ID);
										webPartSummaryInfo.ViewID = listViewWebPart.View.ID;
									}
									else if (xsltListViewWebPart != null)
									{
										webPartSummaryInfo.IsView = webViews.Contains(xsltListViewWebPart.view.ID);
										webPartSummaryInfo.ViewID = xsltListViewWebPart.view.ID;
									}
									else
									{
										webPartSummaryInfo.IsView = false;
									}
								}
								catch (WebPartPageUserException ex)
								{
									webPartSummaryInfo.DoEmitBlob = true;
									fileInfo.HasFileWithBlobWebPart = true;
									webPartSummaryInfo.SerializedXml = string.Empty;
									ULS.SendTraceTag(893895u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
								}
								try
								{
									string key = Convert.ToString(num, CultureInfo.InvariantCulture) + "-" + webPartSummaryInfo.ZoneId + "-" + webPartSummaryInfo.ZoneIndex.ToString(CultureInfo.InvariantCulture);
									fileInfo.WebParts.Add(key, webPartSummaryInfo);
									num++;
									if (!fileInfo.HasFileWithBlobWebPart)
									{
										fileInfo.HasFileWithBlobWebPart = EmitBlob(web, webPartSummaryInfo);
									}
								}
								catch (Exception ex2)
								{
									string output = ex2.ToString();
									string strMessage = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
									ULS.SendTraceTag(893896u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, output);
									throw new SPException(strMessage);
								}
								continue;
							}
							string strMessage2 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
							throw new SPException(strMessage2);
						}
					}
				}
				catch (FileNotFoundException ex3)
				{
					ULS.SendTraceTag(893897u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex3.ToString());
					fileInfo.SkipFile = true;
				}
			}
			if (fileInfo != null)
			{
				filesInFolder.Add(fileInfo.OldUrl, fileInfo);
			}
			ULS.SendTraceTag(893898u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() found file: '{0}' with {1} web parts", fileInfo.Url, fileInfo.WebParts.Count);
		}
		foreach (SPFolder subFolder in folder.SubFolders)
		{
			ULS.SendTraceTag(893899u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() found sub-folder: '{0}'", subFolder.Url);
			if (!web.IsRootWeb && !ShouldExportFolder(subFolder))
			{
				ULS.SendTraceTag(893900u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetFilesInFolderTree() is ignoring sub-folder: '{0}'", subFolder.Url);
				continue;
			}
			if (subFolder.ParentListNoThrow != null && subFolder.ParentList.BaseTemplate == SPListTemplateType.AccessRequest)
			{
				subFolder.Properties["DontSaveInTemplate"] = true;
			}
			GetFilesInFolderTree(subFolder, filesInFolder, webViews);
		}
	}

	private static bool WebpartAttachedProperty(SPAttachedProperty HasAttachedOrNonPersonalized)
	{
		if (HasAttachedOrNonPersonalized != null)
		{
			return true;
		}
		return false;
	}

	private object CheckForDbNull(object sqlValue)
	{
		if (sqlValue is DBNull)
		{
			sqlValue = null;
		}
		return sqlValue;
	}

	private void ExportWebWebParts()
	{
		if (web == null || web.Site == null)
		{
			ULS.SendTraceTag(893901u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ExportWebPart method has web or site equal null");
			return;
		}
		SqlSession sqlSession = null;
		SPSqlCommand sPSqlCommand = null;
		sqlSession = web.Site.SqlSession;
		using (sPSqlCommand = SPStoredProceduresContent.proc_EnumerateWebPartsForWeb(web.Site.SiteId, web.ID, false))
		{
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			WebWebParts = new SortedList<string, List<WebWebPart>>();
			BlobListGuids = new SortedList<string, List<FileListGuid>>();
			while (sqlDataReader.Read())
			{
				try
				{
					List<WebWebPart> list = new List<WebWebPart>();
					List<FileListGuid> list2 = new List<FileListGuid>();
					WebWebPart webWebPart = new WebWebPart();
					FileListGuid fileListGuid = new FileListGuid();
					webWebPart.Id = (Guid)sqlDataReader["tp_ID"];
					webWebPart.ListId = (Guid?)CheckForDbNull(sqlDataReader["tp_ListId"]);
					webWebPart.Type = (byte?)CheckForDbNull(sqlDataReader["tp_Type"]);
					webWebPart.Flags = (int?)CheckForDbNull(sqlDataReader["tp_Flags"]);
					webWebPart.DisplayName = (string)CheckForDbNull(sqlDataReader["tp_DisplayName"]);
					webWebPart.Version = (int?)CheckForDbNull(sqlDataReader["tp_Version"]);
					webWebPart.Url = "/" + sqlDataReader[6].ToString();
					webWebPart.PartOrder = (int?)CheckForDbNull(sqlDataReader["tp_PartOrder"]);
					webWebPart.ZoneId = (string)CheckForDbNull(sqlDataReader["tp_ZoneID"]);
					webWebPart.IsIncluded = (bool)sqlDataReader["tp_IsIncluded"];
					webWebPart.FrameSet = (byte)sqlDataReader["tp_FrameState"];
					webWebPart.WebpartTypeId = (Guid?)CheckForDbNull(sqlDataReader["tp_WebPartTypeId"]);
					webWebPart.SolutionId = (Guid?)CheckForDbNull(sqlDataReader["tp_SolutionId"]);
					webWebPart.AllUsersProperties = (byte[])CheckForDbNull(sqlDataReader["tp_AllUsersProperties"]);
					webWebPart.PerUserProperties = (byte[])CheckForDbNull(sqlDataReader["tp_PerUserProperties"]);
					webWebPart.WebPartIdProperty = (string)CheckForDbNull(sqlDataReader["tp_WebPartIdProperty"]);
					webWebPart.Source = (string)CheckForDbNull(sqlDataReader["tp_Source"]);
					webWebPart.View = (byte[])CheckForDbNull(sqlDataReader["tp_View"]);
					webWebPart.Assembly = (string)CheckForDbNull(sqlDataReader["tp_Assembly"]);
					webWebPart.Class = (string)CheckForDbNull(sqlDataReader["tp_Class"]);
					if (webWebPart.ListId.HasValue)
					{
						SPList listById = web.Lists.GetListById(webWebPart.ListId.Value, bThrowException: false);
						if (listById != null)
						{
							fileListGuid.ListGuid = webWebPart.ListId.Value;
							fileListGuid.ListUrl = listById.RootFolderUrl;
						}
					}
					if (WebWebParts.ContainsKey(webWebPart.Url))
					{
						list = WebWebParts[webWebPart.Url];
						list.Add(webWebPart);
						WebWebParts[webWebPart.Url] = list;
						list2 = BlobListGuids[webWebPart.Url];
						list2.Add(fileListGuid);
						BlobListGuids[webWebPart.Url] = list2;
					}
					else
					{
						list.Add(webWebPart);
						WebWebParts.Add(webWebPart.Url, list);
						list2.Add(fileListGuid);
						BlobListGuids.Add(webWebPart.Url, list2);
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(893902u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "ExportWebWebParts failed with error:" + ex.ToString());
				}
			}
			sqlDataReader.Close();
		}
	}

	private Dictionary<Guid, string> GenerateGuidList()
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		foreach (SPList list in web.Lists)
		{
			if (!dictionary.ContainsKey(list.ID))
			{
				dictionary.Add(list.ID, list.RootFolder.Url);
			}
		}
		filesGuidFixed = new List<string>();
		return dictionary;
	}

	private void PerformGuidFixupOnDirectory(DirectoryInfo directoryInfo)
	{
		SecurityContext.RunAsProcess(delegate
		{
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				PerformGuidFixupOnDirectory(directoryInfo2);
			}
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				if (ArrayContainsValue(FileExtensionsToFixGuid, fileInfo.Extension, StringComparison.OrdinalIgnoreCase) && !filesGuidFixed.Contains(fileInfo.FullName))
				{
					PerformContentFixupOnFile(fileInfo.FullName);
				}
			}
		});
	}

	private bool PerformContentFixupOnFile(string fileFullPath)
	{
		string originalFileContents = null;
		string modifiedFileContents = null;
		SecurityContext.RunAsProcess(delegate
		{
			using TextReader textReader = new StreamReader(fileFullPath);
			originalFileContents = textReader.ReadToEnd();
			modifiedFileContents = originalFileContents;
		});
		if (fileFullPath.IndexOf(".xoml.wfconfig.xml", StringComparison.Ordinal) > 0)
		{
			modifiedFileContents = rgWFVersion.Replace(modifiedFileContents, xomlVersion);
			modifiedFileContents = rgWFRulesVersion.Replace(modifiedFileContents, rulesVersion);
			modifiedFileContents = rgWFFormVersion.Replace(modifiedFileContents, workflowFormVersion);
			modifiedFileContents = rgWFInstantiationVersion.Replace(modifiedFileContents, workflowInstantiationVersion);
			modifiedFileContents = rgWFAssociationVersion.Replace(modifiedFileContents, workflowAssociationVersion);
		}
		foreach (KeyValuePair<Guid, string> item in listUrlByGuid)
		{
			string text = item.Key.ToString();
			string value = item.Value;
			string newValue = string.Format(CultureInfo.InvariantCulture, "$ListId:{0};", new object[1] { value.Replace(";", "%3b") });
			modifiedFileContents = modifiedFileContents.Replace(text.ToLowerInvariant(), newValue);
			modifiedFileContents = modifiedFileContents.Replace(text.ToUpperInvariant(), newValue);
		}
		if (string.Compare(originalFileContents, modifiedFileContents, StringComparison.Ordinal) != 0)
		{
			try
			{
				using TextWriter textWriter = new StreamWriter(fileFullPath);
				textWriter.Write(modifiedFileContents);
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					using TextWriter textWriter2 = new StreamWriter(fileFullPath);
					textWriter2.Write(modifiedFileContents);
				});
			}
			return true;
		}
		return false;
	}

	private ListInstancesExportSummaryInfo ExportLists()
	{
		ModuleExportSummaryInfo moduleExportSummaryInfo = null;
		ListInstancesExportSummaryInfo listInstancesExportSummaryInfo = new ListInstancesExportSummaryInfo();
		foreach (SPList list in web.Lists)
		{
			if (!ShouldExportUrl(list.RootFolderUrl, UrlComparison.ExactRoot) || IsDontSaveInTemplate(list.RootFolder) || list.BaseTemplate == SPListTemplateType.AccessRequest)
			{
				continue;
			}
			SPList sPList2 = list;
			if (WorkflowExportModeIsEnabled)
			{
				Guid listId = filesNotExportedYet.Values[0].ListId;
				sPList2 = web.Lists[listId];
			}
			string title = sPList2.Title;
			string url = sPList2.RootFolder.Url;
			try
			{
				if (!web.IsRootWeb && !ShouldExportList(sPList2))
				{
					string output = string.Format(web.UICulture, "Skipping export of list '{0}' with root folder '{1}' in web '{2}'", new object[3]
					{
						list.Title,
						list.RootFolder.Url,
						web.Url
					});
					ULS.SendTraceTag(893903u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, output);
					continue;
				}
				ListExportSummaryInfo listExportSummaryInfo = ExportList(sPList2);
				listInstancesExportSummaryInfo.ListExportSummaryInfoEntries.Add(listExportSummaryInfo.RootFolderUrl, listExportSummaryInfo);
				listInstancesExportSummaryInfo.TotalWorkflowAssociations += listExportSummaryInfo.WorkflowAssociationSummaryInfoEntries.Count;
				if (WorkflowExportModeIsEnabled)
				{
					break;
				}
			}
			catch (Exception ex)
			{
				string strMessage = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingList"), new object[2] { title, url });
				ULS.SendTraceTag(893904u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
				throw new SPException(strMessage);
			}
		}
		string workFlowXmlFile = null;
		List<WorkflowContentType> workflowContentTypes = null;
		string workflowForm = null;
		string serverRelativeworkflowForm = null;
		if (WorkflowExportModeIsEnabled)
		{
			moduleExportSummaryInfo = new ModuleExportSummaryInfo();
			ExportModuleFiles(moduleExportSummaryInfo, exportToListFolder: true, out workFlowXmlFile);
			SecurityContext.RunAsProcess(delegate
			{
				workflowContentTypes = ParseWorkflowXml(workFlowXmlFile, out workflowForm);
			});
			if (!string.IsNullOrEmpty(workflowForm) && !workflowForm.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				serverRelativeworkflowForm = "/" + workflowForm;
			}
		}
		ExportListsManifest(listInstancesExportSummaryInfo, moduleExportSummaryInfo, workflowContentTypes, workflowForm, serverRelativeworkflowForm);
		GenerateEmptyFeatureResxFile(ListInstancesPartitionName);
		ULS.SendTraceTag(893907u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} lists.", listInstancesExportSummaryInfo.ListExportSummaryInfoEntries.Count);
		return listInstancesExportSummaryInfo;
	}

	private void ExportListsManifest(ListInstancesExportSummaryInfo exportSummary, ModuleExportSummaryInfo moduleExportSummary, List<WorkflowContentType> workflowContentTypes, string workflowForm, string serverRelativeworkflowForm)
	{
		string featureManifestFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", ListInstancesPartitionName);
		ULS.SendTraceTag(893905u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating list instances feature manifest file '{0}'", featureManifestFileRelativePath);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(featureManifestFileRelativePath), featureManifestFileRelativePath))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				if (WorkflowExportModeIsEnabled)
				{
					if (WorkFlowFields != null && WorkFlowFields.Count > 0)
					{
						foreach (string key in WorkFlowFields.Keys)
						{
							WriteXmlToWriter(scopedXmlWriter.Value, WorkFlowFields[key].ToString());
						}
					}
					if (workflowContentTypes != null && workflowContentTypes.Count > 0)
					{
						foreach (WorkflowContentType workflowContentType in workflowContentTypes)
						{
							if (!string.IsNullOrEmpty(workflowContentType.ContentTypeSchema))
							{
								if (!workflowContentType.ContentTypeSchema.Contains(serverRelativeworkflowForm) && workflowContentType.ContentTypeSchema.Contains(workflowForm))
								{
									workflowContentType.ContentTypeSchema = workflowContentType.ContentTypeSchema.Replace(workflowForm, serverRelativeworkflowForm);
								}
								WriteXmlToWriter(scopedXmlWriter.Value, workflowContentType.ContentTypeSchema);
								continue;
							}
							using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ContentType", null))
							{
								WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Name", null, workflowContentType.ContentTypeName);
								WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ID", null, workflowContentType.ContentTypeId);
								WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Description", null, workflowContentType.ContentTypeDescription);
								using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FieldRefs", null))
								{
									foreach (KeyValuePair<string, string> fieldRef in workflowContentType.FieldRefs)
									{
										using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "FieldRef", null))
										{
											WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ID", null, fieldRef.Key);
											WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Name", null, fieldRef.Value);
										}
									}
								}
								WriteWFDocuments(scopedXmlWriter.Value, serverRelativeworkflowForm);
							}
						}
					}
				}
				bool flag = false;
				foreach (KeyValuePair<string, ListExportSummaryInfo> listExportSummaryInfoEntry in exportSummary.ListExportSummaryInfoEntries)
				{
					ListExportSummaryInfo value = listExportSummaryInfoEntry.Value;
					if (value.eventReceivers.Count > 0 && !isExportingWorkflowServiceFolder)
					{
						flag = true;
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ListInstance", null))
					{
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "FeatureId", null, value.TemplateFeatureId);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "TemplateType", null, (int)value.BaseTemplate);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Title", null, value.Title);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Description", null, value.Description);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Url", null, value.RootFolderUrl);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "CustomSchema", null, value.SchemaFilePath);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "HyperlinkBaseUrl", null, web.Url);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "RootWebOnly", null, value.IsRootWebOnly);
						if (!string.IsNullOrEmpty(value.DataSourceXml))
						{
							WriteXmlToWriter(scopedXmlWriter.Value, value.DataSourceXml);
						}
						SPList listById = web.Lists.GetListById(value.ID, bThrowException: false);
						if (listById == null)
						{
							continue;
						}
						SPDocumentLibrary sPDocumentLibrary = listById as SPDocumentLibrary;
						SPPictureLibrary sPPictureLibrary = listById as SPPictureLibrary;
						if (IsSearchConfigurationList(listById))
						{
							ExportListItems(listById, scopedXmlWriter.Value, value, ExportOnlyFolders: true, emitToXml: true);
						}
						else if ((includeWebContent && !listById.ExcludeFromTemplate) || ShouldAlwaysIncludeContentForList(listById))
						{
							if (sPDocumentLibrary == null && sPPictureLibrary == null)
							{
								ExportListItems(listById, scopedXmlWriter.Value, value, ExportOnlyFolders: false, emitToXml: true);
							}
							else
							{
								ExportListItems(listById, scopedXmlWriter.Value, value, ExportOnlyFolders: true, emitToXml: true);
							}
						}
						else if ((!includeWebContent || listById.ExcludeFromTemplate) && sPDocumentLibrary == null && sPPictureLibrary == null)
						{
							ExportListItems(listById, scopedXmlWriter.Value, value, ExportOnlyFolders: false, emitToXml: false);
						}
					}
				}
				if (isExportingWorkflowServiceFolder && workflowServiceFolderConfiguration.ContainsKey("WorkflowServiceStoreFeature") && workflowServiceFolderConfiguration.ContainsKey("WorkflowStoreListTemplate") && workflowServiceFolderConfiguration.ContainsKey("WorkflowStoreListTitle"))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "ListInstance", null))
					{
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "FeatureId", null, workflowServiceFolderConfiguration["WorkflowServiceStoreFeature"]);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "TemplateType", null, workflowServiceFolderConfiguration["WorkflowStoreListTemplate"]);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Title", null, workflowServiceFolderConfiguration["WorkflowStoreListTitle"]);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Description", null, string.Empty);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Url", null, workflowServiceFolderConfiguration["WorkflowStoreListTitle"]);
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "RootWebOnly", null, "FALSE");
					}
				}
				if (flag)
				{
					WriteEventReceivers(exportSummary.ListExportSummaryInfoEntries, scopedXmlWriter.Value);
				}
				if (WorkflowExportModeIsEnabled)
				{
					WriteModuleInnerElementsOfElements(moduleExportSummary, scopedXmlWriter);
				}
				if (WorkflowExportModeIsEnabled && !isExportingWorkflowServiceFolder)
				{
					WritePropertyElementBag(scopedXmlWriter.Value);
				}
			}
		}
		if (!WorkflowExportModeIsEnabled)
		{
			ExportFields(web.AvailableFields, ListInstancesPartitionName);
			ExportContentTypes(web.AvailableContentTypes, ListInstancesPartitionName);
		}
		string text = (exportSummary.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", ListInstancesPartitionName));
		ULS.SendTraceTag(893906u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating list instances feature file '{0}'", text);
		ScopedXmlWriter scopedFeatureWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text);
		try
		{
			using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Id", null, exportSummary.FeatureId);
				if (!WorkflowExportModeIsEnabled)
				{
					string unencodedAttributeValue = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ListInstanceFeatureTitle"), new object[1] { web.Title });
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Title", null, unencodedAttributeValue);
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Hidden", null, true);
				}
				else
				{
					string unencodedAttributeValue2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_WorkflowTemplateFeatureTitle"), new object[2] { originalSolutionName, web.Title });
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Title", null, unencodedAttributeValue2);
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Hidden", null, false);
				}
				WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Scope", null, "Web");
				if (!isExportingWorkflowServiceFolder)
				{
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "RequireResources", null, true);
				}
				if (addWorkflowReceivers)
				{
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverAssembly", null, typeof(SPDeclarativeWorkflowProvisioningFeatureReceiver).Assembly.FullName);
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverClass", null, typeof(SPDeclarativeWorkflowProvisioningFeatureReceiver).FullName);
				}
				else if (isExportingWorkflowServiceFolder && workflowServiceFolderConfiguration != null && workflowServiceFolderConfiguration.ContainsKey("ReceiverAssembly") && workflowServiceFolderConfiguration.ContainsKey("ReceiverClass"))
				{
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverAssembly", null, workflowServiceFolderConfiguration["ReceiverAssembly"]);
					WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "ReceiverClass", null, workflowServiceFolderConfiguration["ReceiverClass"]);
				}
				using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifest", null))
					{
						try
						{
							WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(featureManifestFileRelativePath));
						}
						catch (UnauthorizedAccessException)
						{
							SecurityContext.RunAsProcess(delegate
							{
								WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(featureManifestFileRelativePath));
							});
						}
					}
					if (!WorkflowExportModeIsEnabled)
					{
						using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifest", null))
						{
							try
							{
								WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(ConvertWebRelativeUrlToPartitionedRelativePath("ElementsFields.xml", ListInstancesPartitionName)));
							}
							catch (UnauthorizedAccessException)
							{
								SecurityContext.RunAsProcess(delegate
								{
									WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(ConvertWebRelativeUrlToPartitionedRelativePath("ElementsFields.xml", ListInstancesPartitionName)));
								});
							}
						}
						using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementManifest", null))
						{
							try
							{
								WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(ConvertWebRelativeUrlToPartitionedRelativePath("ElementsContentType.xml", ListInstancesPartitionName)));
							}
							catch (UnauthorizedAccessException)
							{
								SecurityContext.RunAsProcess(delegate
								{
									WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, Path.GetFileName(ConvertWebRelativeUrlToPartitionedRelativePath("ElementsContentType.xml", ListInstancesPartitionName)));
								});
							}
						}
					}
					if (!isExportingWorkflowServiceFolder)
					{
						using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
						{
							WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[1] { web.UICulture.Name }));
						}
					}
					foreach (KeyValuePair<string, ListExportSummaryInfo> listExportSummaryInfoEntry2 in exportSummary.ListExportSummaryInfoEntries)
					{
						ListExportSummaryInfo value2 = listExportSummaryInfoEntry2.Value;
						using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
						{
							WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, value2.SchemaFilePath);
						}
						foreach (KeyValuePair<string, ListFormOrViewFileExportSummaryInfo> formPartitionRelativeFilePath in value2.FormPartitionRelativeFilePaths)
						{
							ListFormOrViewFileExportSummaryInfo value3 = formPartitionRelativeFilePath.Value;
							if (value3.WasExported)
							{
								using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
								{
									WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, value3.PartitionRelativeFilePath);
									CopyFileIntoStagingArea(value3.formUrl, value3.PartitionedRelativeFilePath, null, ExportFileFlags.SuppressIfExists | ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts, null);
								}
							}
						}
						foreach (KeyValuePair<Guid, ListFormOrViewFileExportSummaryInfo> viewPartitionRelativeFilePath in value2.ViewPartitionRelativeFilePaths)
						{
							ListFormOrViewFileExportSummaryInfo value4 = viewPartitionRelativeFilePath.Value;
							if (value4.WasExported)
							{
								using (new ScopedXmlWriterElement(scopedFeatureWriter.Value, string.Empty, "ElementFile", null))
								{
									WriteXmlAttribute(scopedFeatureWriter.Value, string.Empty, "Location", null, value4.PartitionRelativeFilePath);
									CopyFileIntoStagingArea(value4.viewUrl, value4.PartitionedRelativeFilePath, null, ExportFileFlags.SuppressIfExists | ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts, null);
								}
							}
						}
					}
					if (WorkflowExportModeIsEnabled)
					{
						WriteModuleInnerElementsOfElementManifests(moduleExportSummary, scopedFeatureWriter);
					}
				}
			}
		}
		finally
		{
			if (scopedFeatureWriter != null)
			{
				((IDisposable)scopedFeatureWriter).Dispose();
			}
		}
	}

	private ListInstancesExportSummaryInfo ExportListsSingle()
	{
		ListInstancesExportSummaryInfo listInstancesExportSummaryInfo = new ListInstancesExportSummaryInfo();
		string workflowXmlFile = null;
		ModuleExportSummaryInfo moduleExportSummaryInfo = new ModuleExportSummaryInfo();
		ExportModuleFiles(moduleExportSummaryInfo, exportToListFolder: true, out workflowXmlFile);
		ExportListsManifest(listInstancesExportSummaryInfo, moduleExportSummaryInfo, null, null, null);
		ULS.SendTraceTag(1401672u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} lists.", listInstancesExportSummaryInfo.ListExportSummaryInfoEntries.Count);
		return listInstancesExportSummaryInfo;
	}

	private void WriteWFDocuments(XmlWriter wfDoc, string workflowForm)
	{
		using (new ScopedXmlWriterElement(wfDoc, string.Empty, "XmlDocuments", null))
		{
			using (new ScopedXmlWriterElement(wfDoc, string.Empty, "XmlDocument", null))
			{
				WriteXmlAttribute(wfDoc, string.Empty, "NamespaceURI", null, "http://schemas.microsoft.com/sharepoint/v4/workflow/forms");
				using (new ScopedXmlWriterElement(wfDoc, string.Empty, "WorkflowForm", null))
				{
					WriteXmlAttribute(wfDoc, string.Empty, "NamespaceURI", null, "http://schemas.microsoft.com/sharepoint/v4/workflow/forms");
					WriteXmlValue(wfDoc, workflowForm);
				}
			}
		}
	}

	private void WriteEventReceivers(SortedList<string, ListExportSummaryInfo> ListExportSummaryInfoEntries, XmlWriter eventElementWriter)
	{
		foreach (KeyValuePair<string, ListExportSummaryInfo> ListExportSummaryInfoEntry in ListExportSummaryInfoEntries)
		{
			ListExportSummaryInfo value = ListExportSummaryInfoEntry.Value;
			if (value.eventReceivers == null || value.eventReceivers.Count <= 0)
			{
				continue;
			}
			using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Receivers", null))
			{
				if (value.IsRootWebOnly)
				{
					WriteXmlAttribute(eventElementWriter, null, "RootWebOnly", null, value.IsRootWebOnly);
				}
				WriteXmlAttributeIfNotDefault(eventElementWriter, null, "ListUrl", null, value.RootFolderUrl, string.Empty);
				WriteXmlAttribute(eventElementWriter, string.Empty, "Scope", null, "Web");
				WriteEventReceiver(value.eventReceivers, eventElementWriter);
			}
		}
	}

	private void WriteEventReceiver(List<EventReceiver> recDefColl, XmlWriter eventElementWriter)
	{
		foreach (EventReceiver item in recDefColl)
		{
			using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Receiver", null))
			{
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Name", null))
				{
					WriteXmlValue(eventElementWriter, item.Name);
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Synchronization", null))
				{
					WriteXmlValue(eventElementWriter, item.EventReceiverSynchronization.ToString());
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Type", null))
				{
					WriteXmlValue(eventElementWriter, item.Type.ToString());
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SequenceNumber", null))
				{
					WriteXmlValue(eventElementWriter, item.SequenceNumber.ToString(CultureInfo.InvariantCulture));
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Url", null))
				{
					WriteXmlValue(eventElementWriter, (item.Url == null) ? "" : item.Url);
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Assembly", null))
				{
					WriteXmlValue(eventElementWriter, (item.Assembly == null) ? "" : item.Assembly);
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Class", null))
				{
					WriteXmlValue(eventElementWriter, (item.Class == null) ? "" : item.Class);
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Data", null))
				{
					WriteXmlValue(eventElementWriter, item.Data);
				}
				using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "Filter", null))
				{
					WriteXmlValue(eventElementWriter, item.Filter);
				}
				if (item.SolutionId != Guid.Empty)
				{
					_ = item.SolutionId;
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SolutionId", null))
					{
						WriteXmlValue(eventElementWriter, FormatValueAsString(item.SolutionId));
					}
				}
				if (item.SourceId != null)
				{
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SourceId", null))
					{
						string unencodedValue = SPUtility.HexStringFromBytes(item.SourceId);
						WriteXmlValue(eventElementWriter, unencodedValue);
					}
					using (new ScopedXmlWriterElement(eventElementWriter, string.Empty, "SourceType", null))
					{
						WriteXmlValue(eventElementWriter, FormatValueAsString(item.SourceType));
					}
				}
			}
		}
	}

	private ListExportSummaryInfo ExportList(SPList list)
	{
		Verify.ArgumentNotNullTag(893908u, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
		ULS.SendTraceTag(893909u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting list '{0}' with root folder '{1}'.", list.Title, list.RootFolder.Url);
		ListExportSummaryInfo listExportSummaryInfo = new ListExportSummaryInfo();
		listExportSummaryInfo.Title = list.Title;
		listExportSummaryInfo.Description = list.Description;
		listExportSummaryInfo.TemplateFeatureId = list.TemplateFeatureId;
		listExportSummaryInfo.BaseTemplate = list.BaseTemplate;
		listExportSummaryInfo.RootFolderUrl = list.RootFolder.Url;
		listExportSummaryInfo.ID = list.ID;
		if (0 != (list.Flags & 0x4000))
		{
			listExportSummaryInfo.IsRootWebOnly = true;
		}
		else
		{
			listExportSummaryInfo.IsRootWebOnly = false;
		}
		if (!propertiesOfFolders.ContainsKey(list.RootFolder.Url))
		{
			propertiesOfFolders.Add(list.RootFolder.Url, new ExportPropertyBag(list.RootFolder.Properties, "Folder", _includeItem: false, listExportSummaryInfo.IsRootWebOnly));
		}
		listExportSummaryInfo.eventReceivers = new List<EventReceiver>();
		if (list.DataSource != null)
		{
			listExportSummaryInfo.DataSourceXml = list.DataSource.ToXml();
		}
		ExportWorkflowAssociations(list.WorkflowAssociations, listExportSummaryInfo.WorkflowAssociationSummaryInfoEntries, null);
		ExportEventReceivers(list.EventReceivers, listExportSummaryInfo.eventReceivers);
		SPDocumentLibrary sPDocumentLibrary = list as SPDocumentLibrary;
		if (sPDocumentLibrary != null && !string.IsNullOrEmpty(sPDocumentLibrary.DocumentTemplateUrl))
		{
			string webRelativeUrl = GetWebRelativeUrl(list.ParentWeb.Url, sPDocumentLibrary.DocumentTemplateUrl);
			if (webRelativeUrl != null)
			{
				SPFileInfo sPFileInfo = filesNotExportedYet[webRelativeUrl];
				sPFileInfo.IsDocumentTemplate = true;
				Verify.NotNullTag(893910u, ULSCat.msoulscat_WSS_SolutionExporter, sPFileInfo, "Unable to find template file in collection: {0}", webRelativeUrl);
				ULS.SendTraceTag(893911u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Marked file as template file for list: {0}", sPFileInfo.Url);
			}
		}
		string path = ConvertWebRelativeUrlToPartitionedRelativePath(listExportSummaryInfo.RootFolderUrl, "Files");
		string pathname = PathCombine(path, "Schema.xml");
		pathname = (listExportSummaryInfo.SchemaFilePath = CleanPathName(pathname, '\\'));
		ULS.SendTraceTag(893912u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating schema file for list '{0}' from '{1}' at staging area path '{2}'", list.Title, listExportSummaryInfo.RootFolderUrl, Path.Combine(ListInstancesPartitionName, pathname));
		using ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(Path.Combine(ListInstancesPartitionName, pathname)), Path.Combine(ListInstancesPartitionName, pathname));
		using (new ScopedXmlWriterElement(scopedXmlWriter.Value, null, "List", "http://schemas.microsoft.com/sharepoint/"))
		{
			WriteXmlAttribute(scopedXmlWriter.Value, null, "Title", null, list.Title);
			WriteXmlAttribute(scopedXmlWriter.Value, null, "Direction", null, list.Direction);
			WriteXmlAttribute(scopedXmlWriter.Value, null, "Url", null, listExportSummaryInfo.RootFolderUrl);
			WriteXmlAttribute(scopedXmlWriter.Value, null, "BaseType", null, (int)list.BaseType);
			WriteXmlAttribute(scopedXmlWriter.Value, null, "Type", null, (int)list.BaseTemplate);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "AllowDeletion", null, list.AllowDeletion, true);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "MultipleDataList", null, list.MultipleDataList, true);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EmailAssignTo", null, list.EnableAssignToEmail, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "SuppressNameDisplay", null, !list.ShowUser, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DontSaveInTemplate", null, list.ExcludeFromTemplate, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "AllowEveryoneViewItems", null, list.AllowEveryoneViewItems, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisableGridEditing", null, list.DisableGridEditing, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "RestrictedTemplate", null, list.RestrictedTemplateList, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "CacheSchema", null, list.EnableSchemaCaching, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "NoCrawl", null, list.NoCrawl, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ParserDisabled", null, list.ParserDisabled, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "CrawlNonDefaultViews", null, list.CrawlNonDefaultViews, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "Followable", null, list.Followable, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisallowContentTypes", null, !list.AllowContentTypes, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ExcludeFromOfflineClient", null, list.ExcludeFromOfflineClient, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ReadOnlyUI", null, list.ReadOnlyUI, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "RestrictUserUpdates", null, list.RestrictUserUpdates, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "FileSavePostProcessingEnabled", null, list.FileSavePostProcessingEnabled, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ExemptFromBlockDownloadOfNonViewableFiles", null, list.ExemptFromBlockDownloadOfNonViewableFiles, false);
			if (list.ListExperienceOptions == SPListExperience.NewExperience)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "Experience", null, "New");
			}
			else if (list.ListExperienceOptions == SPListExperience.ClassicExperience)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "Experience", null, "Classic");
			}
			WriteXmlAttribute(scopedXmlWriter.Value, null, "BrowserFileHandling", null, list.BrowserFileHandling.ToString().ToLowerInvariant());
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "NavigateForFormsPages", null, list.NavigateForFormsPages, true);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "NeedUpdateSiteClientTag", null, list.NeedUpdateSiteClientTag, false);
			if ((list.Flags & 2) != 0)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "PublicList", null, true);
			}
			if ((list.Flags & 0x800) != 0)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "AllowMultiVote", null, true);
			}
			if ((list.Flags & 0x8000) != 0)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "MustSaveRootFiles", null, true);
			}
			if ((list.Flags & 0x8000000) != 0)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "DisableDeployWithDependentList", null, true);
			}
			if ((list.Flags & 0x2000000000000000L) != 0)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "IncludedInMyFilesScope", null, true);
			}
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "IsApplicationList", null, list.IsApplicationList, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "HiddenList", null, list.Hidden, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableContentTypes", null, list.ContentTypesEnabled, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableMinorVersions", null, list.EnableMinorVersions, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "FolderCreation", null, list.EnableFolderCreation, true);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisableAttachments", null, !list.EnableAttachments, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ForceDefaultContentType", null, list.ForceDefaultContentType, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "FetchPropertyBagForListView", null, list.FetchPropertyBagForListView, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ModeratedList", null, list.EnableModeration, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EventSinkClass", null, list.EventSinkClass, string.Empty);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EventSinkData", null, list.EventSinkData, string.Empty);
			if (0 != (list.Flags & 0x10))
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "Catalog", null, true);
			}
			else
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "Catalog", null, false);
			}
			if (sPDocumentLibrary != null)
			{
				WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableThumbnails", null, sPDocumentLibrary.ThumbnailsEnabled, false);
				WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ThumbnailSize", null, sPDocumentLibrary.ThumbnailSize, 0);
				WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "WebImageHeight", null, sPDocumentLibrary.WebImageHeight, 0);
				WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "WebImageWidth", null, sPDocumentLibrary.WebImageWidth, 0);
			}
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableResourceSelector", null, list.EnableResourceSelector, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnablePeopleSelector", null, list.EnablePeopleSelector, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "OrderedList", null, list.Ordered, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DraftVersionVisibility", null, (int)list.DraftVersionVisibility, 0);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "VersioningEnabled", null, list.EnableVersioning, false);
			if (list.DefaultItemOpenUseListSetting)
			{
				WriteXmlAttribute(scopedXmlWriter.Value, null, "DefaultItemOpen", null, (int)list.DefaultItemOpen);
				WriteXmlAttribute(scopedXmlWriter.Value, null, "DefaultItemOpenUseListSetting", null, list.DefaultItemOpenUseListSetting);
			}
			if ((list.Flags & 0x1000000000L) != 0)
			{
				WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "AlwaysIncludeContent", null, true, false);
			}
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "DisableAutoIndex", null, !list.EnableManagedIndexes, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "SendToLocation", null, list.CalculateCompositeSendToLocation(), string.Empty);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "PrivateList", null, (list.Flags & 0x20000) != 0, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "Default", null, list.HasUniqueScopes ? "UNIQUE" : null, null);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnforceDataValidation", null, list.EnforceDataValidation, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "PreserveEmptyValues", null, (list.Flags & 0x800000000000L) != 0, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "StrictTypeCoercion", null, (list.Flags & 0x100000000000000L) != 0, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "ImageUrl", null, list.ImageUrl, null);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "EnableModeration", null, list.EnableModeration, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "MajorVersionLimit", null, list.MajorVersionLimit, 0);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "MajorWithMinorVersionsLimit", null, list.MajorWithMinorVersionsLimit, 0);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "ForceCheckout", null, list.ForceCheckout, false);
			WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, null, "SecurityBits", null, list.ReadSecurity.ToString(CultureInfo.InvariantCulture) + list.WriteSecurity.ToString(CultureInfo.InvariantCulture), "11");
			WriteXmlAttribute(scopedXmlWriter.Value, "xmlns", "ows", null, "Microsoft SharePoint");
			WriteXmlAttribute(scopedXmlWriter.Value, "xmlns", "spctf", null, "http://schemas.microsoft.com/sharepoint/v3/contenttype/forms");
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "MetaData", null))
			{
				ExportListContentTypes(list, scopedXmlWriter.Value, listExportSummaryInfo);
				ExportListFields(list, web, scopedXmlWriter.Value, listExportSummaryInfo);
				ExportListForms(list, scopedXmlWriter.Value, listExportSummaryInfo);
				ExportListViews(list, scopedXmlWriter.Value, listExportSummaryInfo);
				ExportListDataValidationInfo(list, scopedXmlWriter.Value);
				SPUserCustomActionCollection userCustomActions = list.UserCustomActions;
				ExportCustomActionCollection(userCustomActions, listExportSummaryInfo, list.Lists.Web.UICulture);
				return listExportSummaryInfo;
			}
		}
	}

	private void ExportListContentTypes(SPList list, XmlWriter schemaWriter, ListExportSummaryInfo summaryInfo)
	{
		Verify.ArgumentNotNullTag(893913u, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
		Verify.ArgumentNotNullTag(893914u, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
		Verify.ArgumentNotNullTag(893915u, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
		if (!list.AllowContentTypes)
		{
			return;
		}
		using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "ContentTypes", null))
		{
			foreach (SPContentType contentType in list.ContentTypes)
			{
				ULS.SendTraceTag(893916u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting content type '{0}' from list '{1}'", contentType.Name, list.Title);
				StringWriter stringWriter = new StringWriter();
				XmlTextWriter xwtr;
				using (xwtr = new XmlTextWriter(stringWriter))
				{
					contentType.Serialize(xwtr, needsFields: false, isForDb: false, useParentContentTypeIdForList: true, includeOverwriteAttribute: false, includeVersionAttribute: false, tokenizeTemplatePath: false);
				}
				WriteXmlToWriter(schemaWriter, stringWriter.ToString());
				if (contentType.WorkflowAssociations != null && contentType.WorkflowAssociations.Count > 0)
				{
					ExportWorkflowAssociations(contentType.WorkflowAssociations, summaryInfo.WorkflowAssociationSummaryInfoEntries, contentType.Name);
				}
			}
		}
	}

	private static void ExportListFields(SPList list, SPWeb web, XmlWriter schemaWriter, ListExportSummaryInfo summaryInfo)
	{
		Verify.ArgumentNotNullTag(893917u, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
		Verify.ArgumentNotNullTag(893918u, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
		Verify.ArgumentNotNullTag(893919u, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
		using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Fields", null))
		{
			foreach (SPField field in list.Fields)
			{
				bool removeSealedAttribute = false;
				ULS.SendTraceTag(893920u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting field '{0}' from list '{1}'", field.Title, list.Title);
				if (field.Sealed && field is SPFieldLookup)
				{
					SPField fieldById = web.AvailableFields.GetFieldById(field.Id, bThrowException: false);
					if (fieldById != null && fieldById is SPFieldLookup && fieldById.Sealed)
					{
						removeSealedAttribute = true;
					}
				}
				WriteXmlToWriter(schemaWriter, GetFieldSchemaXml(field, web, isFieldFromWeb: false, removeSealedAttribute));
			}
		}
	}

	private void ExportListForms(SPList list, XmlWriter schemaWriter, ListExportSummaryInfo summaryInfo)
	{
		Verify.ArgumentNotNullTag(893921u, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
		Verify.ArgumentNotNullTag(893922u, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
		Verify.ArgumentNotNullTag(893923u, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
		using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Forms", null))
		{
			_ = string.Empty;
			foreach (SPForm form in list.Forms)
			{
				ULS.SendTraceTag(893952u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting form with server-relative URL '{0}' from list '{1}'", form.ServerRelativeUrl, list.Title);
				if (form.Url.StartsWith("_layouts/", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(893953u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Unable to export form with server-relative URL '{0}' from list '{1}' because it exists in '_layouts' and not in Web.", form.ServerRelativeUrl, list.Title);
					continue;
				}
				string webRelativeUrl = GetWebRelativeUrl(list.ParentWeb.Url, form.Url);
				if (webRelativeUrl == null)
				{
					ULS.SendTraceTag(893954u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Unable to export form with server-relative URL '{0}' from list '{1}' because it exists outside of the web of the list '{2}'.", form.ServerRelativeUrl, list.Title, list.ParentWebUrl);
					continue;
				}
				string path = ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
				ListFormOrViewFileExportSummaryInfo listFormOrViewFileExportSummaryInfo = new ListFormOrViewFileExportSummaryInfo();
				listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath = PathCombine("Files", path);
				listFormOrViewFileExportSummaryInfo.PartitionedRelativeFilePath = PathCombine(ListInstancesPartitionName, listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath);
				listFormOrViewFileExportSummaryInfo.formUrl = form.Url;
				if (filesNotExportedYet.TryGetValue(form.Url, out var value))
				{
					value.IsFormOrViewForList = true;
					ULS.SendTraceTag(893955u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Marked file as form or view for list: {0}", value.Url);
				}
				bool emitInViewForm = true;
				bool isErrorThrown = false;
				GetWebPartZoneIdAndOrderOfViewWebPart(form, out var _, out var _, out emitInViewForm, out isErrorThrown);
				if (!isErrorThrown)
				{
					listFormOrViewFileExportSummaryInfo.WasExported = CopyFileIntoStagingArea(webRelativeUrl, null, ListInstancesFilesPartitionName, ExportFileFlags.Max, null);
					summaryInfo.FormPartitionRelativeFilePaths.Add(listFormOrViewFileExportSummaryInfo.PartitionedRelativeFilePath, listFormOrViewFileExportSummaryInfo);
				}
			}
		}
	}

	private void ExportListViews(SPList list, XmlWriter schemaWriter, ListExportSummaryInfo summaryInfo)
	{
		Verify.ArgumentNotNullTag(893956u, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
		Verify.ArgumentNotNullTag(893957u, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
		Verify.ArgumentNotNullTag(893958u, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
		using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Views", null))
		{
			foreach (SPView view in list.Views)
			{
				ULS.SendTraceTag(893959u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting view '{0}' with server-relative URL '{1}' from list '{2}'", view.Title, view.ServerRelativeUrl, list.Title);
				string webRelativeUrl = GetWebRelativeUrl(list.ParentWeb.Url, view.Url);
				if (webRelativeUrl == null || view.PersonalView)
				{
					ULS.SendTraceTag(893960u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Unable to export view '{0}' with server-relative URL '{1}' from list '{2}' because it exists outside of the web of the list '{3}'.", view.Title, view.ServerRelativeUrl, list.Title, list.ParentWebUrl);
					continue;
				}
				bool emitInViewForm = true;
				bool isErrorThrown = false;
				GetWebPartZoneIdAndOrderOfViewWebPart(view, out var webPartZoneId, out var webPartOrder, out emitInViewForm, out isErrorThrown);
				if (isErrorThrown)
				{
					continue;
				}
				string path = ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
				ListFormOrViewFileExportSummaryInfo listFormOrViewFileExportSummaryInfo = new ListFormOrViewFileExportSummaryInfo();
				listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath = PathCombine("Files", path);
				listFormOrViewFileExportSummaryInfo.PartitionedRelativeFilePath = PathCombine(ListInstancesPartitionName, listFormOrViewFileExportSummaryInfo.PartitionRelativeFilePath);
				listFormOrViewFileExportSummaryInfo.viewUrl = view.Url;
				listFormOrViewFileExportSummaryInfo.Id = view.ID;
				if (filesNotExportedYet.TryGetValue(view.Url, out var value))
				{
					value.IsFormOrViewForList = true;
					ULS.SendTraceTag(893961u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Marked file as form or view for list: {0}", value.Url);
				}
				WebPartSummaryInfo webPartSummaryInfo = null;
				if (value != null && value.WebParts != null)
				{
					foreach (WebPartSummaryInfo value2 in value.WebParts.Values)
					{
						if (value2.ViewID == view.ID)
						{
							webPartSummaryInfo = value2;
							break;
						}
					}
				}
				string text = "0x";
				text = ((!(view.ContentTypeId == SPBuiltInContentTypeId.RootOfList)) ? view.ContentTypeId.Parent.ToString() : view.ContentTypeId.ToString());
				string text2 = null;
				if (emitInViewForm)
				{
					using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "View", null))
					{
						WriteXmlAttribute(schemaWriter, string.Empty, "DisplayName", null, view.Title);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "DefaultView", null, view.DefaultView, false);
						WriteXmlAttribute(schemaWriter, string.Empty, "BaseViewID", null, string.IsNullOrEmpty(view.BaseViewID) ? "0" : view.BaseViewID);
						WriteXmlAttribute(schemaWriter, string.Empty, "Type", null, view.Type);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "MobileView", null, view.MobileView, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "RecurrenceRowset", null, view.RecurrenceRowset, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "OrderedView", null, view.OrderedView, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "MobileDefaultView", null, view.MobileDefaultView, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ImageUrl", null, view.ImageUrl, null);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "Hidden", null, view.Hidden, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ModerationType", null, view.ModerationType, null);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ContentTypeID", null, text, "0x");
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "IncludeRootFolder", null, view.IncludeRootFolder, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "CssStyleSheet", null, view.CssStyleSheet, null);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "DefaultViewForContentType", null, view.DefaultViewForContentType, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "ToolbarTemplate", null, view.ToolbarTemplateName, null);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "RequiresClientIntegration", null, view.RequiresClientIntegration, false);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "XslLink", null, view.XslLink, null);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "Xsl", null, view.Xsl, null);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "TabularView", null, view.TabularView, true);
						WriteXmlAttributeIfNotDefault(schemaWriter, string.Empty, "Scope", null, SPView.ConvertViewScopeToExportableString(view.Scope), "");
						WriteXmlAttribute(schemaWriter, string.Empty, "WebPartZoneID", null, webPartZoneId);
						WriteXmlAttribute(schemaWriter, string.Empty, "WebPartOrder", null, webPartOrder);
						text2 = GetListRelativeViewUrl(view);
						if (!string.IsNullOrEmpty(text2))
						{
							WriteXmlAttribute(schemaWriter, string.Empty, "Url", null, text2);
							if (webPartSummaryInfo != null)
							{
								webPartSummaryInfo.EmitInSchema = true;
							}
							SPFile file = web.GetFile(view.Url);
							if (file.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
							{
								WriteXmlAttribute(schemaWriter, string.Empty, "SetupPath", null, file.SetupPath);
							}
							else
							{
								listFormOrViewFileExportSummaryInfo.WasExported = CopyFileIntoStagingArea(webRelativeUrl, null, ListInstancesFilesPartitionName, ExportFileFlags.SuppressIfExists | ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts, null);
								WriteXmlAttribute(schemaWriter, string.Empty, "Path", null, PathCombine("Files", ConvertWebRelativeUrlToRelativePath(webRelativeUrl)));
							}
							goto IL_05fe;
						}
						if (string.IsNullOrEmpty(view.Url) || value != null)
						{
							goto IL_05fe;
						}
						goto end_IL_02a4;
						IL_05fe:
						if (!string.IsNullOrEmpty(view.XslLink))
						{
							schemaWriter.WriteStartElement("XslLink");
							schemaWriter.WriteString(view.XslLink);
							schemaWriter.WriteEndElement();
						}
						if (!string.IsNullOrEmpty(view.JSLink))
						{
							schemaWriter.WriteStartElement("JSLink");
							schemaWriter.WriteString(view.JSLink);
							schemaWriter.WriteEndElement();
						}
						if (!string.IsNullOrEmpty(view.JS))
						{
							schemaWriter.WriteStartElement("JS");
							schemaWriter.WriteString(view.JS);
							schemaWriter.WriteEndElement();
						}
						WriteXmlToWriter(schemaWriter, view.SchemaXml, skipDocumentElement: true, addCdata: false);
						goto IL_0698;
						end_IL_02a4:;
					}
					continue;
				}
				goto IL_0698;
				IL_0698:
				if (webPartSummaryInfo != null)
				{
					webPartSummaryInfo.ViewWebPart = new ListViewWebpartSummaryInfo
					{
						DisplayName = view.Title,
						DefaultView = view.DefaultView,
						BaseViewID = view.BaseViewID,
						viewType = view.Type,
						viewContentType = text,
						WebPartOrder = webPartOrder,
						WebPartZoneID = webPartZoneId,
						Hidden = view.Hidden,
						List = view.ParentList.RootFolder.Url,
						viewUrl = text2,
						View = view
					};
					summaryInfo.ViewPartitionRelativeFilePaths.Add(listFormOrViewFileExportSummaryInfo.Id, listFormOrViewFileExportSummaryInfo);
				}
			}
		}
	}

	private void ExportListDataValidationInfo(SPList list, XmlWriter schemaWriter)
	{
		Verify.ArgumentNotNullTag(893962u, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
		Verify.ArgumentNotNullTag(893963u, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
		string validationFormulaWithFieldInternalNames = list.ValidationFormulaWithFieldInternalNames;
		string validationMessage = list.ValidationMessage;
		if (string.IsNullOrEmpty(validationFormulaWithFieldInternalNames) && string.IsNullOrEmpty(validationMessage))
		{
			return;
		}
		using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Validation", null))
		{
			if (!string.IsNullOrEmpty(validationMessage))
			{
				WriteXmlAttribute(schemaWriter, string.Empty, "Message", null, validationMessage);
			}
			if (!string.IsNullOrEmpty(validationFormulaWithFieldInternalNames))
			{
				WriteXmlValue(schemaWriter, validationFormulaWithFieldInternalNames);
			}
		}
	}

	private void ExportCustomActionCollection(SPUserCustomActionCollection userCustomActionCollection, ListExportSummaryInfo summaryInfo, CultureInfo culture)
	{
		Verify.ArgumentNotNullTag(893964u, ULSCat.msoulscat_WSS_SolutionExporter, userCustomActionCollection, "userCustomActionCollection");
		if (userCustomActionCollection.Count > 0)
		{
			summaryInfo.SerializeXml = userCustomActionCollection.SerializeActionsToXml(culture, summaryInfo.IsRootWebOnly);
		}
	}

	private WebEventSummaryInfo ExportWebEvents()
	{
		List<EventReceiver> list = new List<EventReceiver>();
		ExportEventReceivers(web.EventReceivers, list);
		if (list.Count > 0)
		{
			WebEventSummaryInfo webEventSummaryInfo = new WebEventSummaryInfo();
			string text = ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", WebEventsPartitionName);
			ULS.SendTraceTag(893965u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating field feature manifest file '{0}'", text);
			using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Receivers", null))
					{
						WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Scope", null, "Web");
						WriteEventReceiver(list, scopedXmlWriter.Value);
					}
				}
			}
			string text2 = (webEventSummaryInfo.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", WebEventsPartitionName));
			ULS.SendTraceTag(893966u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating web events feature file '{0}'", text2);
			using ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2);
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, webEventSummaryInfo.FeatureId);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Web Events feature of exported web template \"" + web.Title + "\"");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
						return webEventSummaryInfo;
					}
				}
			}
		}
		return null;
	}

	private void GetWebPartZoneIdAndOrderOfViewWebPart(object viewOrform, out string webPartZoneId, out int webPartOrder, out bool emitInViewForm, out bool isErrorThrown)
	{
		SPView sPView = viewOrform as SPView;
		SPForm sPForm = viewOrform as SPForm;
		string empty = string.Empty;
		string empty2 = string.Empty;
		webPartZoneId = null;
		webPartOrder = 0;
		emitInViewForm = true;
		isErrorThrown = false;
		Guid iD;
		if (sPView == null)
		{
			if (sPForm == null)
			{
				return;
			}
			empty = sPForm.Url;
			empty2 = sPForm.ServerRelativeUrl;
			iD = sPForm.ID;
		}
		else
		{
			empty = sPView.Url;
			empty2 = sPView.ServerRelativeUrl;
			iD = sPView.ID;
		}
		if (sPView != null && !sPView.PersonalView)
		{
			try
			{
				SPLimitedWebPartManager limitedWebPartManager;
				using (limitedWebPartManager = web.GetLimitedWebPartManager(empty, PersonalizationScope.User))
				{
					SPAttachedProperties attachedProperties = limitedWebPartManager.WebPartManager.AttachedProperties;
					foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in limitedWebPartManager.WebParts)
					{
						Guid storageKey = WSSProps.GetStorageKey(webPart, limitedWebPartManager.WebPartManager.AttachedProperties);
						if (storageKey == iD)
						{
							webPartZoneId = limitedWebPartManager.GetZoneID(webPart);
							webPartOrder = webPart.ZoneIndex;
							SPAttachedProperty sPAttachedProperty = attachedProperties.Get(webPart, "ExportToWspAsBlob");
							if (sPAttachedProperty != null)
							{
								emitInViewForm = false;
							}
							return;
						}
					}
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(893967u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
				isErrorThrown = true;
			}
		}
		try
		{
			SPFileInfo sPFileInfo = filesNotExportedYet[empty];
			foreach (WebPartSummaryInfo value in sPFileInfo.WebParts.Values)
			{
				if (!(value.WebpartStorageKey == iD))
				{
					continue;
				}
				webPartZoneId = value.ZoneId;
				webPartOrder = value.ZoneIndex;
				if (value.IsView)
				{
					if (value.HasAttachedOrNonPersonalized)
					{
						emitInViewForm = false;
					}
					break;
				}
				WebPartSummaryInfo webPartSummaryInfo = new WebPartSummaryInfo();
				webPartSummaryInfo.HasAttachedOrNonPersonalized = value.HasAttachedOrNonPersonalized;
				webPartSummaryInfo.WebpartStorageKey = value.WebpartStorageKey;
				webPartSummaryInfo.BlobWebpart = value.BlobWebpart;
				webPartSummaryInfo.FileUrl = empty2;
			}
		}
		catch (KeyNotFoundException ex2)
		{
			ULS.SendTraceTag(893968u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Retreiving FileInfo is failing in GetWebpartZoneIdAndOrderOfViewWebpart error:" + ex2.ToString());
		}
	}

	private void ExportListItems(SPList list, XmlWriter schemaWriter, ListExportSummaryInfo summaryInfo, bool ExportOnlyFolders, bool emitToXml)
	{
		Verify.ArgumentNotNullTag(893969u, ULSCat.msoulscat_WSS_SolutionExporter, list, "list");
		Verify.ArgumentNotNullTag(893970u, ULSCat.msoulscat_WSS_SolutionExporter, schemaWriter, "schemaWriter");
		Verify.ArgumentNotNullTag(893971u, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
		if (list.DataSource != null)
		{
			return;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where>";
		if (ExportOnlyFolders)
		{
			sPQuery.Query += "<Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">1</Value></Eq>";
		}
		else
		{
			sPQuery.Query += "<Or><Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">0</Value></Eq><Eq><FieldRef Name=\"FSObjType\" /><Value Type=\"Integer\">1</Value></Eq></Or>";
		}
		sPQuery.Query += "</Where><OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>";
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		sPQuery.RowLimit = 1000u;
		sPQuery.DatesInUtc = true;
		SPListItemCollection items = list.GetItems(sPQuery);
		if (items.Count <= 0)
		{
			return;
		}
		if (!emitToXml)
		{
			foreach (SPListItem item in items)
			{
				BuildExcludeFiles(item);
			}
			return;
		}
		int num = 0;
		using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Data", null))
		{
			using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Rows", null))
			{
				while (num < 10000)
				{
					if (num != 0)
					{
						items = list.GetItems(sPQuery);
					}
					ULS.SendTraceTag(893972u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting page with list items '{0}' through '{1}' from list '{1}'", num, num + items.Count, list.Title);
					foreach (SPListItem item2 in items)
					{
						BuildExcludeFiles(item2);
						if (!SPUtility.ObjectToGuid(item2.Fields.GetFieldById(SPBuiltInFieldId.WorkflowInstanceID, bThrowException: false)).Equals(Guid.Empty))
						{
							continue;
						}
						_ = item2.ContentTypeId;
						if (item2.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask) || (item2.Url != null && IsUnderAnExcludeFolder(item2.Url)))
						{
							continue;
						}
						ULS.SendTraceTag(893973u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting list item with URL '{0}' from list '{1}'", item2.Url, list.Title);
						if (item2.Properties.Count > 0)
						{
							ListItemExportSummaryInfo listItemExportSummaryInfo = new ListItemExportSummaryInfo();
							listItemExportSummaryInfo.ItemIndex = item2.ID;
							listItemExportSummaryInfo.Url = item2.Url;
							listItemExportSummaryInfo.isFolder = 1 == int.Parse(item2["FSObjType"].ToString(), CultureInfo.InvariantCulture);
							if (0 != (list.Flags & 0x4000))
							{
								listItemExportSummaryInfo.IsRootWebOnly = true;
							}
							else
							{
								listItemExportSummaryInfo.IsRootWebOnly = false;
							}
							if (listItemExportSummaryInfo.isFolder && !propertiesOfFolders.ContainsKey(item2.Url))
							{
								propertiesOfFolders.Add(item2.Url, new ExportPropertyBag(item2.Properties, "Folder", _includeItem: false, listItemExportSummaryInfo.IsRootWebOnly));
							}
							else if (!propertiesOfFolders.ContainsKey(item2.Url))
							{
								propertiesOfFolders.Add(item2.Url, new ExportPropertyBag(item2.Properties, "ListItem", _includeItem: true, listItemExportSummaryInfo.ItemIndex, listItemExportSummaryInfo.IsRootWebOnly));
							}
							summaryInfo.ListItemSummaryInfoEntries.Add(listItemExportSummaryInfo.Url, listItemExportSummaryInfo);
						}
						using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Row", null))
						{
							Dictionary<string, string> dictionary = new Dictionary<string, string>(item2.Fields.Count);
							foreach (SPField field in item2.Fields)
							{
								string value = null;
								Exception exception = null;
								if (!ShouldExportField(field, WorkflowExportModeIsEnabled) && field.Type != SPFieldType.ContentTypeId)
								{
									ULS.SendTraceTag(893974u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' while exporting list item '{1}' because ShouldExportField() said 'no'.", field.Title, item2.Url);
								}
								else if (field is SPFieldComputed || field.Type == SPFieldType.Attachments)
								{
									ULS.SendTraceTag(893975u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' while exporting list item '{1}' because it is a computed field or attachment field.", field.Title, item2.Url);
								}
								else if (dictionary.ContainsKey(field.InternalName))
								{
									ULS.SendTraceTag(893976u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' while exporting list item '{1}' because we have already exported it once for this list item.", field.Title, item2.Url);
								}
								else if (field is SPBusinessDataField { RelatedField: var relatedField } sPBusinessDataField)
								{
									SPField fieldByInternalName = list.Fields.GetFieldByInternalName(relatedField);
									string[] array = null;
									string property = sPBusinessDataField.GetProperty("SecondaryFieldWssNames");
									if (!string.IsNullOrEmpty(property))
									{
										array = BdcClientUtil.SplitStrings(property);
									}
									if (!TryGetListItemFieldValueAsString(field, list, item2, out value, out exception))
									{
										continue;
									}
									using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
									{
										WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, field.InternalName);
										WriteXmlValue(schemaWriter, value);
									}
									dictionary.Add(field.InternalName, field.InternalName);
									if (TryGetListItemFieldValueAsString(fieldByInternalName, list, item2, out value, out exception))
									{
										using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
										{
											WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, fieldByInternalName.InternalName);
											WriteXmlValue(schemaWriter, value);
										}
										dictionary.Add(fieldByInternalName.InternalName, fieldByInternalName.InternalName);
									}
									string[] array2 = array;
									foreach (string strName in array2)
									{
										SPField fieldByInternalName2 = list.Fields.GetFieldByInternalName(strName);
										if (TryGetListItemFieldValueAsString(fieldByInternalName2, list, item2, out value, out exception))
										{
											using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
											{
												WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, fieldByInternalName2.InternalName);
												WriteXmlValue(schemaWriter, value);
											}
											dictionary.Add(fieldByInternalName2.InternalName, fieldByInternalName2.InternalName);
										}
									}
								}
								else if (TryGetListItemFieldValueAsString(field, list, item2, out value, out exception))
								{
									using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
									{
										WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, field.InternalName);
										WriteXmlValue(schemaWriter, value);
									}
									dictionary.Add(field.InternalName, field.InternalName);
								}
							}
							if (item2.FileSystemObjectType == SPFileSystemObjectType.Folder && item2.SortType == SPFileSystemObjectType.File)
							{
								using (new ScopedXmlWriterElement(schemaWriter, string.Empty, "Field", null))
								{
									WriteXmlAttribute(schemaWriter, string.Empty, "Name", null, "SortType");
									WriteXmlValue(schemaWriter, item2.SortType.ToString("d"));
								}
							}
						}
						num++;
						if (num >= 10000)
						{
							ULS.SendTraceTag(893977u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Warning: Only the first '{0}' items of list '{1}' were exported because its the preset maximum. ", num, list.Title);
							break;
						}
					}
					if (items.Count >= 1000)
					{
						sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
						continue;
					}
					break;
				}
			}
		}
		summaryInfo.ItemCountExported = num;
		ULS.SendTraceTag(893978u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} items for list '{1}'", summaryInfo.ItemCountExported, list.Title);
	}

	private void BuildExcludeFiles(SPListItem listItem)
	{
		try
		{
			if (listItem.Attachments.Count <= 0)
			{
				return;
			}
			SPAttachmentCollection attachments = listItem.Attachments;
			string webRelativeUrl = GetWebRelativeUrl(web.Url, attachments.UrlPrefix);
			webRelativeUrl = (webRelativeUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase) ? webRelativeUrl.Substring(1, webRelativeUrl.Length - 1) : webRelativeUrl);
			string text = null;
			for (int i = 0; i < attachments.Count; i++)
			{
				if (!ExcludeFiles.ContainsKey(webRelativeUrl + attachments[i]))
				{
					ExcludeFiles.Add(webRelativeUrl + attachments[i], string.Empty);
					propertiesOfFolders.Remove(webRelativeUrl + attachments[i]);
					text = (webRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? webRelativeUrl.Substring(0, webRelativeUrl.Length - 1) : webRelativeUrl);
					propertiesOfFolders.Remove(text);
				}
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(893979u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "The attachments column does not exist for list Id {0}, list name {1}. Exception throw is: {2}", listItem.ParentList.ID, listItem.ParentList.Title, ex.ToString());
		}
	}

	private WorkflowExportSummaryInfo ExportWebWorkflows(ListInstancesExportSummaryInfo listInstancesExportSummaryInfo)
	{
		return ExportWorkflows(web.WorkflowAssociations, WorkflowsPartitionName, listInstancesExportSummaryInfo);
	}

	private WorkflowExportSummaryInfo ExportSiteWorkflows()
	{
		return ExportWorkflows(web.Site.RootWeb.WorkflowAssociations, SiteWorkflowsPartitionName, null);
	}

	private WorkflowExportSummaryInfo ExportWorkflows(SPWorkflowAssociationCollection workflowAssociations, string partitionName, ListInstancesExportSummaryInfo listInstancesExportSummaryInfo)
	{
		if (WorkflowExportModeIsEnabled || (workflowAssociations.Count <= 0 && (listInstancesExportSummaryInfo == null || (listInstancesExportSummaryInfo != null && listInstancesExportSummaryInfo.TotalWorkflowAssociations <= 0))))
		{
			ULS.SendTraceTag(893980u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "There are no content types to export for partition \"{0}\" so the feature will not be included in this solution.", partitionName);
			return null;
		}
		WorkflowExportSummaryInfo workflowExportSummaryInfo = new WorkflowExportSummaryInfo();
		ExportWorkflowAssociations(workflowAssociations, workflowExportSummaryInfo.WebWorkflowAssociationSummaryInfoEntries, null);
		string text = ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", partitionName);
		ULS.SendTraceTag(893981u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating workflow feature manifest file '{0}'", text);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteWorkflowAssociationsElementsIntoFeature(scopedXmlWriter.Value, workflowExportSummaryInfo.WebWorkflowAssociationSummaryInfoEntries);
				if (listInstancesExportSummaryInfo != null)
				{
					WriteWorkflowAssociationsElementsIntoFeature(scopedXmlWriter.Value, listInstancesExportSummaryInfo.ListExportSummaryInfoEntries);
				}
			}
		}
		string text2 = (workflowExportSummaryInfo.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", partitionName));
		ULS.SendTraceTag(893982u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating workflow feature file '{0}'", text2);
		using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, workflowExportSummaryInfo.FeatureId);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Workflows feature of exported web template " + web.Title);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[1] { web.UICulture.Name }));
					}
				}
			}
		}
		GenerateEmptyFeatureResxFile(partitionName);
		ULS.SendTraceTag(893983u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} workflow associations into partition \"{1}\".", workflowExportSummaryInfo.WebWorkflowAssociationSummaryInfoEntries.Count, partitionName);
		return workflowExportSummaryInfo;
	}

	private void ExportWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, SortedList<string, WorkflowAssociationExportSummaryInfo> summaryInfo, string contentTypeName)
	{
		Verify.ArgumentNotNullTag(893984u, ULSCat.msoulscat_WSS_SolutionExporter, workflowAssociations, "workflowAssociations");
		Verify.ArgumentNotNullTag(893985u, ULSCat.msoulscat_WSS_SolutionExporter, summaryInfo, "summaryInfo");
		foreach (SPWorkflowAssociation workflowAssociation in workflowAssociations)
		{
			try
			{
				WorkflowAssociationExportSummaryInfo workflowAssociationExportSummaryInfo = ExportWorkflowAssociation(workflowAssociation, contentTypeName);
				summaryInfo.Add(workflowAssociationExportSummaryInfo.SortedName, workflowAssociationExportSummaryInfo);
			}
			catch (Exception ex)
			{
				string strMessage = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExporingWorkflowAssociation"), new object[2] { workflowAssociation.Name, web.Url });
				ULS.SendTraceTag(893986u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
				throw new SPException(strMessage);
			}
		}
	}

	private WorkflowAssociationExportSummaryInfo ExportWorkflowAssociation(SPWorkflowAssociation workflowAssociation, string contentTypeName)
	{
		Verify.ArgumentNotNullTag(893987u, ULSCat.msoulscat_WSS_SolutionExporter, workflowAssociation, "workflowAssociation");
		ULS.SendTraceTag(894016u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting workflow association '{0}' for list '{1}'.", workflowAssociation.Name, workflowAssociation.ListId);
		bool flag = workflowAssociation.ParentList != null && workflowAssociation.ParentList.RootWebOnly;
		WorkflowAssociationExportSummaryInfo workflowAssociationExportSummaryInfo = new WorkflowAssociationExportSummaryInfo();
		workflowAssociationExportSummaryInfo.Name = workflowAssociation.Name;
		workflowAssociationExportSummaryInfo.Description = workflowAssociation.Description;
		workflowAssociationExportSummaryInfo.Id = workflowAssociation.Id;
		workflowAssociationExportSummaryInfo.BaseId = workflowAssociation.BaseId;
		_ = workflowAssociation.ContentTypeId;
		workflowAssociationExportSummaryInfo.ContentTypeId = workflowAssociation.ContentTypeId.ToString();
		workflowAssociationExportSummaryInfo.ContentTypeName = contentTypeName;
		workflowAssociationExportSummaryInfo.ParentContentType = workflowAssociation.ParentCollection.CollectionType.ToString();
		workflowAssociationExportSummaryInfo.ParentListUrl = ((workflowAssociation.ParentList == null) ? null : workflowAssociation.ParentList.RootFolder.Url);
		workflowAssociationExportSummaryInfo.HasParentWeb = workflowAssociation.ParentWeb != null;
		if (!workflowAssociation.TaskListId.Equals(Guid.Empty))
		{
			SPList listById = web.Lists.GetListById(workflowAssociation.TaskListId, bThrowException: false);
			if (listById != null)
			{
				workflowAssociationExportSummaryInfo.TaskListUrl = listById.RootFolder.Url;
				flag |= listById.RootWebOnly;
			}
		}
		if (!workflowAssociation.HistoryListId.Equals(Guid.Empty))
		{
			SPList listById2 = web.Lists.GetListById(workflowAssociation.HistoryListId, bThrowException: false);
			if (listById2 != null)
			{
				workflowAssociationExportSummaryInfo.HistoryListUrl = listById2.RootFolder.Url;
				flag |= listById2.RootWebOnly;
			}
		}
		workflowAssociationExportSummaryInfo.Configuration = workflowAssociation.ConfigurationForWSP;
		workflowAssociationExportSummaryInfo.PermissionsManual = workflowAssociation.PermissionsManual;
		workflowAssociationExportSummaryInfo.AssociationData = workflowAssociation.AssociationData;
		workflowAssociationExportSummaryInfo.StatusColumnShown = workflowAssociation.StatusColumnShown;
		workflowAssociationExportSummaryInfo.InternalNameStatusField = workflowAssociation.InternalNameStatusField;
		workflowAssociationExportSummaryInfo.TaskListTitle = workflowAssociation.TaskListTitle;
		workflowAssociationExportSummaryInfo.HistoryListTitle = workflowAssociation.HistoryListTitle;
		workflowAssociationExportSummaryInfo.IsRootWebOnly = flag;
		return workflowAssociationExportSummaryInfo;
	}

	private static void WriteWorkflowAssociationsElementsIntoFeature(XmlWriter featureWriter, SortedList<string, ListExportSummaryInfo> listSummaryInfoEntries)
	{
		foreach (KeyValuePair<string, ListExportSummaryInfo> listSummaryInfoEntry in listSummaryInfoEntries)
		{
			ListExportSummaryInfo value = listSummaryInfoEntry.Value;
			WriteWorkflowAssociationsElementsIntoFeature(featureWriter, value.WorkflowAssociationSummaryInfoEntries);
		}
	}

	private static void WriteWorkflowAssociationsElementsIntoFeature(XmlWriter featureWriter, SortedList<string, WorkflowAssociationExportSummaryInfo> summaryInfoEntries)
	{
		foreach (KeyValuePair<string, WorkflowAssociationExportSummaryInfo> summaryInfoEntry in summaryInfoEntries)
		{
			WorkflowAssociationExportSummaryInfo value = summaryInfoEntry.Value;
			WriteWorkflowAssociationElementsIntoFeature(featureWriter, value);
		}
	}

	private static void WriteWorkflowAssociationElementsIntoFeature(XmlWriter featureWriter, WorkflowAssociationExportSummaryInfo summaryInfo)
	{
		using (new ScopedXmlWriterElement(featureWriter, string.Empty, "WorkflowAssociation", null))
		{
			WriteXmlAttribute(featureWriter, string.Empty, "Name", null, summaryInfo.Name);
			WriteXmlAttribute(featureWriter, string.Empty, "Description", null, summaryInfo.Description);
			WriteXmlAttribute(featureWriter, string.Empty, "Id", null, summaryInfo.Id);
			WriteXmlAttribute(featureWriter, string.Empty, "BaseTemplateId", null, summaryInfo.BaseId);
			WriteXmlAttribute(featureWriter, string.Empty, "ParentContentType", null, summaryInfo.ParentContentType);
			WriteXmlAttribute(featureWriter, string.Empty, "ParentList", null, summaryInfo.ParentListUrl);
			WriteXmlAttribute(featureWriter, string.Empty, "ParentWeb", null, summaryInfo.HasParentWeb);
			WriteXmlAttribute(featureWriter, string.Empty, "TaskList", null, summaryInfo.TaskListUrl);
			WriteXmlAttribute(featureWriter, string.Empty, "TaskListTitle", null, summaryInfo.TaskListTitle);
			WriteXmlAttribute(featureWriter, string.Empty, "HistoryList", null, summaryInfo.HistoryListUrl);
			WriteXmlAttribute(featureWriter, string.Empty, "HistoryListTitle", null, summaryInfo.HistoryListTitle);
			WriteXmlAttribute(featureWriter, string.Empty, "StatusColumnShown", null, summaryInfo.StatusColumnShown);
			WriteXmlAttribute(featureWriter, string.Empty, "InternalNameStatusField", null, summaryInfo.InternalNameStatusField);
			WriteXmlAttribute(featureWriter, string.Empty, "RequireManagePermission", null, summaryInfo.PermissionsManual);
			WriteXmlAttribute(featureWriter, string.Empty, "Configuration", null, summaryInfo.Configuration);
			WriteXmlAttribute(featureWriter, string.Empty, "AssociationData", null, summaryInfo.AssociationData);
			if (summaryInfo.IsRootWebOnly)
			{
				WriteXmlAttribute(featureWriter, string.Empty, "RootWebOnly", null, summaryInfo.IsRootWebOnly);
			}
			WriteXmlAttribute(featureWriter, string.Empty, "ContentTypeName", null, summaryInfo.ContentTypeName);
			WriteXmlAttribute(featureWriter, string.Empty, "ContentTypeId", null, summaryInfo.ContentTypeId);
		}
	}

	private void ExportEventReceivers(SPEventReceiverDefinitionCollection listEventReceiver, List<EventReceiver> summaryInfo)
	{
		if (listEventReceiver == null || listEventReceiver.Count < 1 || (listEventReceiver.HostType == SPEventHostType.List && listEventReceiver.Host is SPList { HasExternalDataSource: not false }))
		{
			return;
		}
		foreach (SPEventReceiverDefinition item in listEventReceiver)
		{
			if (item.HostType != SPEventHostType.Workflow && item.HostType != SPEventHostType.WorkflowList && string.IsNullOrEmpty(item.Url))
			{
				EventReceiver eventReceiver = new EventReceiver();
				eventReceiver.Name = item.Name;
				eventReceiver.Type = item.Type;
				eventReceiver.EventReceiverSynchronization = item.Synchronization;
				eventReceiver.Filter = item.Filter;
				eventReceiver.SequenceNumber = item.SequenceNumber;
				eventReceiver.Url = item.Url;
				eventReceiver.Assembly = item.Assembly;
				eventReceiver.Class = item.Class;
				eventReceiver.Data = item.Data;
				eventReceiver.SourceId = item.SourceId;
				eventReceiver.SourceType = (int)item.SourceType;
				if (item.SolutionIdInWsp != Guid.Empty)
				{
					_ = item.SolutionIdInWsp;
					eventReceiver.SolutionId = item.SolutionIdInWsp;
				}
				summaryInfo.Add(eventReceiver);
			}
		}
	}

	private ModuleExportSummaryInfo ExportModules()
	{
		if (WorkflowExportModeIsEnabled)
		{
			return null;
		}
		ModuleExportSummaryInfo moduleExportSummaryInfo = new ModuleExportSummaryInfo();
		ExportModuleFiles(moduleExportSummaryInfo);
		if (searchSettingsListExists)
		{
			ExportModuleSearchConfigFile(moduleExportSummaryInfo);
		}
		string text = ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", ModulesPartitionName);
		ULS.SendTraceTag(894017u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating module feature manifest file '{0}'", text);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteModuleInnerElementsOfElements(moduleExportSummaryInfo, scopedXmlWriter);
			}
		}
		string text2 = (moduleExportSummaryInfo.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", ModulesPartitionName));
		ULS.SendTraceTag(894018u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating modules feature file '{0}'", text2);
		int num = 0;
		using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, moduleExportSummaryInfo.FeatureId);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Modules feature of exported web template \"" + web.Title + "\"");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
				if (addWorkflowReceivers)
				{
					WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ReceiverAssembly", null, typeof(SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver).Assembly.FullName);
					WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "ReceiverClass", null, typeof(SPDeclarativeWorkflowProvisioningFullTrustOnlyFeatureReceiver).FullName);
				}
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[1] { web.UICulture.Name }));
					}
					num = WriteModuleInnerElementsOfElementManifests(moduleExportSummaryInfo, scopedXmlWriter2);
				}
			}
		}
		GenerateEmptyFeatureResxFile(ModulesPartitionName);
		ULS.SendTraceTag(894019u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} folders and {1} files for customized and uncustomized.", moduleExportSummaryInfo.FolderSummaryInfoEntries.Count, num);
		return moduleExportSummaryInfo;
	}

	private void WriteModuleInnerElementsOfElements(ModuleExportSummaryInfo exportSummary, ScopedXmlWriter scopedFeatureManifestWriter)
	{
		foreach (KeyValuePair<string, ModuleFolderExportSummaryInfo> folderSummaryInfoEntry in exportSummary.FolderSummaryInfoEntries)
		{
			ModuleFolderExportSummaryInfo value = folderSummaryInfoEntry.Value;
			WriteModuleElementIntoFeatureManifest(scopedFeatureManifestWriter.Value, value, value.CustomizedFileSummaryInfoEntries, isCustomized: true);
			WriteModuleElementIntoFeatureManifest(scopedFeatureManifestWriter.Value, value, value.UncustomizedFileSummaryInfoEntries, isCustomized: false);
		}
	}

	private int WriteModuleInnerElementsOfElementManifests(ModuleExportSummaryInfo exportSummary, ScopedXmlWriter scopedFeatureWriter)
	{
		int num = 0;
		foreach (KeyValuePair<string, ModuleFolderExportSummaryInfo> folderSummaryInfoEntry in exportSummary.FolderSummaryInfoEntries)
		{
			ModuleFolderExportSummaryInfo value = folderSummaryInfoEntry.Value;
			num += WriteModuleElementFileElementsIntoFeature(scopedFeatureWriter.Value, value.CustomizedFileSummaryInfoEntries);
		}
		return num;
	}

	private void ExportModuleFiles(ModuleExportSummaryInfo exportSummary)
	{
		string workflowXmlFile = null;
		ExportModuleFiles(exportSummary, exportToListFolder: false, out workflowXmlFile);
	}

	private void ExportModuleFiles(ModuleExportSummaryInfo exportSummary, bool exportToListFolder, out string workflowXmlFile)
	{
		int num = filesNotExportedYet.Count;
		workflowXmlFile = null;
		while (num > 0)
		{
			SPFileInfo sPFileInfo = filesNotExportedYet[filesNotExportedYet.Keys[0]];
			string url = sPFileInfo.Url;
			try
			{
				if (ExcludeFiles.ContainsKey(sPFileInfo.OldUrl) || sPFileInfo.SkipFile)
				{
					filesNotExportedYet.Remove(filesNotExportedYet.Keys[0]);
					num--;
					continue;
				}
				string text = ConvertWebRelativeUrlToPartitionedRelativePath(sPFileInfo.Url, "Files");
				string text2 = PathCombine(exportToListFolder ? ListInstancesPartitionName : ModulesPartitionName, text);
				if (sPFileInfo.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
				{
					ULS.SendTraceTag(894020u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet it is unghosted", sPFileInfo.Url);
					if (!sPFileInfo.ShouldExcludePhysicalFile)
					{
						sPFileInfo.ShouldExcludePhysicalFile = true;
					}
				}
				if (CopyFileIntoStagingArea(sPFileInfo.Url, text2, sPFileInfo.OldUrl))
				{
					num--;
					if (!sPFileInfo.ShouldExcludePhysicalFile)
					{
						string text3 = stagingArea.ConvertRelativePathToFullPath(text2);
						if (ArrayContainsValue(FileExtensionsToFixGuid, Path.GetExtension(text3), StringComparison.OrdinalIgnoreCase))
						{
							sPFileInfo.DidGuidFixUp = PerformContentFixupOnFile(text3);
							filesGuidFixed.Add(text3);
						}
					}
					exportSummary.AddFile(sPFileInfo, text);
					if (WorkflowExportModeIsEnabled && sPFileInfo.OldFileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
					{
						workflowXmlFile = stagingArea.ConvertRelativePathToFullPath(text2);
					}
				}
				else if (!filesNotExportedYet.ContainsKey(sPFileInfo.Url))
				{
					num--;
				}
			}
			catch (SPException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				string strMessage = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingModuleFile"), new object[1] { url });
				ULS.SendTraceTag(894021u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex2.ToString());
				throw new SPException(strMessage);
			}
		}
		Verify.IsTrueTag(894022u, ULSCat.msoulscat_WSS_SolutionExporter, num == 0, "The filesNotExportedYet collection failed in exporting files. It currently has {0} entries in it.", filesNotExportedYet.Count);
	}

	private void ExportModuleSearchConfigFile(ModuleExportSummaryInfo exportSummary)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SearchSettingsExporter val = new SearchSettingsExporter(web.Site);
		string text = "Lists/SearchConfig/SearchSettings.xml";
		string searchSettings = string.Empty;
		try
		{
			searchSettings = val.ExportSearchConfiguration(web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2122718u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, ex.ToString());
			searchSettingsStatus = ex.Message;
		}
		string text2 = ConvertWebRelativeUrlToPartitionedRelativePath(text, "Files");
		string outputFileRelativeName = PathCombine(ModulesPartitionName, text2);
		WriteSearchSettingsFile(outputFileRelativeName, searchSettings);
		SPFileInfo sPFileInfo = new SPFileInfo();
		string text3 = (sPFileInfo.OldFileName = (sPFileInfo.FileName = "SearchSettings.xml"));
		sPFileInfo.InDocumentLibrary = true;
		string itemUrl = string.Format(CultureInfo.CurrentCulture, "{0}/{1}", new object[2] { web.Url, text });
		string webRelativeUrl = GetWebRelativeUrl(web.Url, itemUrl);
		webRelativeUrl = (sPFileInfo.OldUrl = (sPFileInfo.Url = webRelativeUrl.TrimStart('/')));
		sPFileInfo.FolderUrl = webRelativeUrl.Substring(0, webRelativeUrl.Length - text3.Length - 1);
		sPFileInfo.SetupPath = null;
		sPFileInfo.FileHasItem = true;
		sPFileInfo.DidGuidFixUp = false;
		sPFileInfo.ShouldExcludePhysicalFile = false;
		sPFileInfo.HasFowardLinks = false;
		sPFileInfo.HasFileWithBlobWebPart = false;
		sPFileInfo.SkipFile = false;
		exportSummary.AddFile(sPFileInfo, text2);
	}

	private string NormalizeFieldId(Guid id)
	{
		return id.ToString("", CultureInfo.InvariantCulture);
	}

	private string NormalizeFieldId(string id)
	{
		string result = id;
		try
		{
			result = NormalizeFieldId(new Guid(id));
		}
		catch (ArgumentNullException)
		{
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		return result;
	}

	private List<WorkflowContentType> ParseWorkflowXml(string fileName, out string workflowForm)
	{
		workflowForm = null;
		if (string.IsNullOrEmpty(fileName))
		{
			string message = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
			ULS.SendTraceTag(894023u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Workflow xml file does not exist. We can not export the workflow");
			throw new InvalidOperationException(message);
		}
		if (!File.Exists(fileName))
		{
			string message2 = SPResource.GetString("SitePackaging_ErrorGeneratingSolutionFiles");
			ULS.SendTraceTag(894024u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Workflow xml file us not in staging area. We can not export the workflow");
			throw new InvalidOperationException(message2);
		}
		List<WorkflowContentType> list = new List<WorkflowContentType>();
		WorkFlowFields = new SortedList<string, string>();
		XmlTextReader xmlTextReader = new XmlTextReader(fileName);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
		using (xmlTextReader)
		{
			bool flag = false;
			bool flag2 = false;
			WorkflowContentType workflowContentType = new WorkflowContentType();
			while (xmlTextReader.Read())
			{
				switch (xmlTextReader.NodeType)
				{
				case XmlNodeType.Element:
					if (xmlTextReader.Name.Equals("ContentType"))
					{
						workflowContentType.ContentTypeName = xmlTextReader.GetAttribute("Name");
						workflowContentType.ContentTypeId = xmlTextReader.GetAttribute("ContentTypeID");
						workflowContentType.ContentTypeDescription = xmlTextReader.GetAttribute("Description");
						SPContentType sPContentType = web.AvailableContentTypes[workflowContentType.ContentTypeName];
						if (sPContentType != null)
						{
							StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
							XmlTextWriter xwtr = new XmlTextWriter(stringWriter);
							sPContentType.Serialize(xwtr, needsFields: false, isForDb: false, useParentContentTypeIdForList: true, includeOverwriteAttribute: false, includeVersionAttribute: false, tokenizeTemplatePath: false);
							workflowContentType.ContentTypeSchema = stringWriter.ToString();
							foreach (SPField field in sPContentType.Fields)
							{
								string key = NormalizeFieldId(field.Id);
								if (!WorkFlowFields.ContainsKey(key))
								{
									WorkFlowFields.Add(key, field.SchemaXml);
								}
							}
						}
					}
					if (xmlTextReader.Name.Equals("Extended"))
					{
						flag = true;
					}
					if (xmlTextReader.Name.Equals("Field"))
					{
						if (flag)
						{
							if (SPUtility.TryParseGuid(xmlTextReader.GetAttribute("ID"), out var guid))
							{
								SPField fieldById = web.Fields.GetFieldById(guid, bThrowException: false);
								if (fieldById != null)
								{
									string key2 = NormalizeFieldId(xmlTextReader.GetAttribute("ID"));
									if (!WorkFlowFields.ContainsKey(key2))
									{
										WorkFlowFields.Add(key2, fieldById.SchemaXml);
									}
								}
							}
						}
						else if (!flag2)
						{
							string key3 = NormalizeFieldId(xmlTextReader.GetAttribute("ID"));
							if (!workflowContentType.FieldRefs.ContainsKey(key3))
							{
								workflowContentType.FieldRefs.Add(key3, xmlTextReader.GetAttribute("Name"));
							}
							if (!WorkFlowFields.ContainsKey(key3))
							{
								WorkFlowFields.Add(key3, xmlTextReader.ReadOuterXml());
							}
						}
					}
					if (xmlTextReader.Name.Equals("Initiation"))
					{
						flag2 = true;
						workflowForm = xmlTextReader.GetAttribute("URL");
					}
					break;
				case XmlNodeType.EndElement:
					if (xmlTextReader.Name.Equals("Extended"))
					{
						flag = false;
					}
					if (xmlTextReader.Name.Equals("Initiation"))
					{
						flag2 = false;
					}
					if (xmlTextReader.Name.Equals("ContentType") && workflowContentType != null)
					{
						list.Add(workflowContentType);
						workflowContentType = new WorkflowContentType();
					}
					break;
				}
			}
			return list;
		}
	}

	private void AddViewElementAndAttributes(XmlWriter featureManifestWriter, WebPartSummaryInfo webPartSummaryInfo)
	{
		using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "View", null))
		{
			WriteXmlAttribute(featureManifestWriter, string.Empty, "List", null, webPartSummaryInfo.ViewWebPart.List);
			WriteXmlAttribute(featureManifestWriter, string.Empty, "DisplayName", null, webPartSummaryInfo.ViewWebPart.DisplayName);
			WriteXmlAttribute(featureManifestWriter, string.Empty, "Url", null, webPartSummaryInfo.ViewWebPart.viewUrl);
			WriteXmlAttribute(featureManifestWriter, string.Empty, "DefaultView", null, webPartSummaryInfo.ViewWebPart.DefaultView);
			if (!SPKillSwitch.IsActivated(AvoidNullReferenceExceptionKillSwitch, "12/01/2017", "Avoid a null reference expcetion in AddViewElementAndAttributes"))
			{
				string text = null;
				if (webPartSummaryInfo.ViewWebPart.BaseViewID != null)
				{
					text = webPartSummaryInfo.ViewWebPart.BaseViewID.ToString();
				}
				if (string.IsNullOrEmpty(text))
				{
					text = "0";
				}
				WriteXmlAttribute(featureManifestWriter, string.Empty, "BaseViewID", null, text);
			}
			else
			{
				WriteXmlAttribute(featureManifestWriter, string.Empty, "BaseViewID", null, string.IsNullOrEmpty(webPartSummaryInfo.ViewWebPart.BaseViewID.ToString()) ? "0" : webPartSummaryInfo.ViewWebPart.BaseViewID);
			}
			WriteXmlAttribute(featureManifestWriter, string.Empty, "Type", null, webPartSummaryInfo.ViewWebPart.viewType);
			WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartOrder", null, webPartSummaryInfo.ViewWebPart.WebPartOrder);
			string text2 = webPartSummaryInfo.ViewWebPart.WebPartZoneID;
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartZoneID", null, text2);
			WriteXmlAttribute(featureManifestWriter, string.Empty, "ContentTypeID", null, webPartSummaryInfo.ViewWebPart.viewContentType);
			if (!string.IsNullOrEmpty(webPartSummaryInfo.WebPartID))
			{
				WriteXmlAttribute(featureManifestWriter, string.Empty, "ID", null, webPartSummaryInfo.WebPartID);
			}
			WriteXmlAttribute(featureManifestWriter, string.Empty, "Hidden", null, webPartSummaryInfo.ViewWebPart.Hidden);
			SPView view = webPartSummaryInfo.ViewWebPart.View;
			WriteXmlAttributeIfNotDefault(featureManifestWriter, string.Empty, "RecurrenceRowset", null, view.RecurrenceRowset, false);
			WriteXmlAttributeIfNotDefault(featureManifestWriter, string.Empty, "OrderedView", null, view.OrderedView, false);
			EmitAllUsersWebpart(featureManifestWriter, webPartSummaryInfo, emitInView: true);
		}
	}

	private void WriteModuleElementIntoFeatureManifest(XmlWriter featureManifestWriter, ModuleFolderExportSummaryInfo folderExportSummaryInfoEntry, SortedList<string, ModuleFileExportSummaryInfo> fileExportSummaryInfoEntries, bool isCustomized)
	{
		Verify.ArgumentNotNullTag(894025u, ULSCat.msoulscat_WSS_SolutionExporter, featureManifestWriter, "featureManifestWriter");
		Verify.ArgumentNotNullTag(894026u, ULSCat.msoulscat_WSS_SolutionExporter, fileExportSummaryInfoEntries, "fileExportSummaryInfoEntries");
		List<SPFileInfo> list = new List<SPFileInfo>();
		if (fileExportSummaryInfoEntries.Count <= 0)
		{
			return;
		}
		SortedList<string, ModuleFileExportSummaryInfo> sortedList = new SortedList<string, ModuleFileExportSummaryInfo>();
		foreach (KeyValuePair<string, ModuleFileExportSummaryInfo> fileExportSummaryInfoEntry in fileExportSummaryInfoEntries)
		{
			if (!ShouldExportUrl(fileExportSummaryInfoEntry.Value.FileInfo.FolderUrl, UrlComparison.Prefix))
			{
				continue;
			}
			if (!fileExportSummaryInfoEntry.Value.FileInfo.FileHasItem && fileExportSummaryInfoEntry.Value.FileInfo.IsFormOrViewForList)
			{
				foreach (KeyValuePair<string, WebPartSummaryInfo> webPart in fileExportSummaryInfoEntry.Value.FileInfo.WebParts)
				{
					if (!webPart.Value.EmitInSchema && (!webPart.Value.IsView || webPart.Value.ViewWebPart != null || webPart.Value.HasAttachedOrNonPersonalized) && !ExcludeFiles.ContainsKey(fileExportSummaryInfoEntry.Value.FileInfo.OldUrl))
					{
						try
						{
							sortedList.Add(fileExportSummaryInfoEntry.Key + webPart.Key, fileExportSummaryInfoEntry.Value);
						}
						catch (Exception ex)
						{
							string message = "Failure in Method WriteModuleElementIntoFeatureManifest. The exception is " + ex.ToString();
							ULS.SendTraceTag(894027u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, ex.ToString());
							throw new InvalidOperationException(message);
						}
						break;
					}
				}
			}
			else if (!ExcludeFiles.ContainsKey(fileExportSummaryInfoEntry.Value.FileInfo.OldUrl))
			{
				sortedList.Add(fileExportSummaryInfoEntry.Key, fileExportSummaryInfoEntry.Value);
			}
		}
		if (sortedList.Count <= 0)
		{
			return;
		}
		string text = string.Empty;
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(folderExportSummaryInfoEntry.SetupPath))
		{
			text = Path.GetDirectoryName(folderExportSummaryInfoEntry.SetupPath);
		}
		using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Module", null))
		{
			string text2 = folderExportSummaryInfoEntry.RelativeUrl.Replace("/", string.Empty) + "_" + text;
			WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, (text2.Length <= 0) ? "Default" : text2);
			if (folderExportSummaryInfoEntry.IncludeHyperlinkBaseUrl)
			{
				WriteXmlAttribute(featureManifestWriter, string.Empty, "HyperlinkBaseUrl", null, web.Url);
			}
			WriteXmlAttribute(featureManifestWriter, string.Empty, "Url", null, folderExportSummaryInfoEntry.RelativeUrl);
			if (!isCustomized && !string.IsNullOrEmpty(text))
			{
				WriteXmlAttribute(featureManifestWriter, string.Empty, "SetupPath", null, text);
			}
			WriteXmlAttribute(featureManifestWriter, null, "RootWebOnly", null, folderExportSummaryInfoEntry.IsRootWebOnly);
			bool flag = false;
			foreach (KeyValuePair<string, ModuleFileExportSummaryInfo> item in sortedList)
			{
				ModuleFileExportSummaryInfo value = item.Value;
				if (!flag)
				{
					if (value.FileInfo.Url.Contains("/"))
					{
						string text3 = value.FileInfo.Url.Replace('/', '\\');
						string oldValue = text3.Substring(text3.LastIndexOf('\\'), text3.Length - text3.LastIndexOf('\\'));
						WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, Path.Combine("Files", CleanPathName(text3.Replace(oldValue, string.Empty), '\\')));
					}
					else
					{
						WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, Path.Combine("Files", folderExportSummaryInfoEntry.RelativePath));
					}
					flag = true;
				}
				using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "File", null))
				{
					WriteXmlAttribute(featureManifestWriter, string.Empty, "Url", null, value.FileInfo.OldFileName);
					if (value.FileInfo.IsDocumentTemplate)
					{
						WriteXmlAttribute(featureManifestWriter, string.Empty, "DocumentTemplateForList", null, value.FileInfo.FolderUrl);
					}
					if (value.FileInfo.DidGuidFixUp)
					{
						WriteXmlAttribute(featureManifestWriter, string.Empty, "DoGUIDFixUp", null, "true");
					}
					if (value.FileInfo.FileHasItem)
					{
						WriteXmlAttribute(featureManifestWriter, string.Empty, "Type", null, "GhostableInLibrary");
					}
					else if (value.FileInfo.CustomizedPageStatus == SPCustomizedPageStatus.Uncustomized)
					{
						WriteXmlAttribute(featureManifestWriter, string.Empty, "Type", null, "Ghostable");
					}
					if (WorkflowExportModeIsEnabled)
					{
						WriteXmlAttribute(featureManifestWriter, string.Empty, "IgnoreIfAlreadyExists", null, "false");
						WriteXmlAttribute(featureManifestWriter, string.Empty, "ReplaceContent", null, "true");
					}
					if (value.FileInfo.FileProperties != null && value.FileInfo.FileProperties["vti_level"] != null)
					{
						if (value.FileInfo.FileProperties["vti_level"].Equals(1))
						{
							WriteXmlAttribute(featureManifestWriter, string.Empty, "Level", null, "Published");
						}
						else if (value.FileInfo.FileProperties["vti_level"].Equals(2))
						{
							WriteXmlAttribute(featureManifestWriter, string.Empty, "Level", null, "Draft");
						}
					}
					if (!isCustomized)
					{
						if (!string.IsNullOrEmpty(value.FileInfo.SetupPath))
						{
							empty = Path.GetFileName(value.FileInfo.SetupPath);
							WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, empty);
						}
					}
					else
					{
						WriteXmlAttribute(featureManifestWriter, string.Empty, "Path", null, value.FileInfo.FileName);
					}
					foreach (KeyValuePair<string, WebPartSummaryInfo> webPart2 in value.FileInfo.WebParts)
					{
						WebPartSummaryInfo value2 = webPart2.Value;
						if (webPart2.Value.IsView)
						{
							if (!SPKillSwitch.IsActivated(AvoidNullReferenceExceptionKillSwitch, "12/01/2017", "Avoid a null reference expcetion in AddViewElementAndAttributes") && webPart2.Value.ViewWebPart == null)
							{
								ULS.SendTraceTag(33595419u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "Export of web part was skipped: {0}.", webPart2.Key);
							}
							else if ((webPart2.Value.ViewWebPart != null || webPart2.Value.HasAttachedOrNonPersonalized) && !webPart2.Value.EmitInSchema)
							{
								AddViewElementAndAttributes(featureManifestWriter, value2);
							}
						}
						else
						{
							EmitAllUsersWebpart(featureManifestWriter, value2, emitInView: false);
						}
					}
					if (value.FileInfo.InDocumentLibrary && value.FileInfo.FileHasItem)
					{
						if (folderExportSummaryInfoEntry.RelativeUrl.Contains("Lists/SearchConfig"))
						{
							using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
							{
								WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "FileLeafRef");
								WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, value.FileInfo.FileName);
							}
							using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
							{
								WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "ContentType");
								WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, "Search Config Content Type");
							}
							using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
							{
								WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "ConfigNotes");
								WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, searchSettingsStatus);
							}
							using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
							{
								WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, "Scope");
								if (web.IsRootWeb)
								{
									WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, "SPSite");
								}
								else
								{
									WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, "SPWeb");
								}
							}
						}
						else
						{
							SPListItem sPListItem = null;
							sPListItem = (SPKillSwitch.IsActivated(useDecodedOldUrlbKillSwitch, "8/12/2016", "Use SPCopy API for cross-web and cross-site move and copy operations") ? web.GetItem(value.FileInfo.OldUrl, true, false, true) : web.GetItem(SPResourcePath.FromDecodedUrl(value.FileInfo.OldUrl), true, false, true));
							if (sPListItem != null)
							{
								ULS.SendTraceTag(894028u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting field values for file '{0}'.", value.FileInfo.Url);
								foreach (SPField field in sPListItem.Fields)
								{
									if (!ShouldExportField(field, WorkflowExportModeIsEnabled))
									{
										ULS.SendTraceTag(894029u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Skipping export of field '{0}' on file '{1}'.", field.Title, value.FileInfo.Url);
										continue;
									}
									string value3 = null;
									Exception exception = null;
									if (TryGetListItemFieldValueAsString(field, null, sPListItem, out value3, out exception))
									{
										using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "Property", null))
										{
											WriteXmlAttribute(featureManifestWriter, string.Empty, "Name", null, field.InternalName);
											WriteXmlAttribute(featureManifestWriter, string.Empty, "Value", null, value3);
										}
									}
								}
							}
						}
					}
					if (value.FileInfo.FileProperties != null && value.FileInfo.FileProperties.Count > 0 && !value.FileInfo.SkipFile)
					{
						list.Add(value.FileInfo);
					}
				}
			}
		}
	}

	private void EmitAllUsersWebpart(XmlWriter featureManifestWriter, WebPartSummaryInfo webPartSummaryInfo, bool emitInView)
	{
		if (WebPartsInSchema.ContainsKey(webPartSummaryInfo.WebpartStorageKey))
		{
			return;
		}
		bool flag = false;
		flag = webPartSummaryInfo.DoEmitBlob || EmitBlob(web, webPartSummaryInfo);
		if (!emitInView)
		{
			if (flag)
			{
				WriteBlobWebpart(featureManifestWriter, webPartSummaryInfo.BlobWebpart, webPartSummaryInfo.FileUrl);
			}
			else if (!string.IsNullOrEmpty(webPartSummaryInfo.SerializedXml))
			{
				using (new ScopedXmlWriterElement(featureManifestWriter, string.Empty, "AllUsersWebPart", null))
				{
					WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartOrder", null, webPartSummaryInfo.ZoneIndex);
					string unencodedAttributeValue = ((webPartSummaryInfo.ZoneId == null) ? string.Empty : webPartSummaryInfo.ZoneId);
					WriteXmlAttribute(featureManifestWriter, string.Empty, "WebPartZoneID", null, unencodedAttributeValue);
					WriteXmlAttribute(featureManifestWriter, string.Empty, "ID", null, webPartSummaryInfo.WebPartID);
					WriteXmlToWriter(featureManifestWriter, webPartSummaryInfo.SerializedXml, skipDocumentElement: false, addCdata: true);
				}
			}
		}
		else if (flag)
		{
			WriteBlobWebpart(featureManifestWriter, webPartSummaryInfo.BlobWebpart, webPartSummaryInfo.FileUrl);
		}
		else
		{
			WriteXmlToWriter(featureManifestWriter, webPartSummaryInfo.SerializedXml, skipDocumentElement: false, addCdata: true);
		}
	}

	private static bool EmitBlob(SPWeb web, WebPartSummaryInfo currentWebPartSummary)
	{
		WebWebPart blobWebpart = currentWebPartSummary.BlobWebpart;
		if (blobWebpart == null)
		{
			return false;
		}
		if (blobWebpart.SolutionId.HasValue && !Guid.Empty.Equals(blobWebpart.SolutionId))
		{
			return true;
		}
		SafeControls safeControls = web.SafeControls;
		if (safeControls == null)
		{
			return true;
		}
		Type typeFromGuid = safeControls.GetTypeFromGuid(web.IsAppWeb, blobWebpart.WebpartTypeId.HasValue ? blobWebpart.WebpartTypeId.Value : Guid.Empty, blobWebpart.SolutionId.HasValue ? blobWebpart.SolutionId.Value : Guid.Empty, null, blobWebpart.Assembly, blobWebpart.Class, throwIfNotSafe: false);
		if (typeFromGuid == null)
		{
			return true;
		}
		if ((!blobWebpart.SolutionId.HasValue || Guid.Empty.Equals(blobWebpart.SolutionId)) && currentWebPartSummary.HasAttachedOrNonPersonalized)
		{
			return true;
		}
		if (blobWebpart.View != null)
		{
			return true;
		}
		return false;
	}

	private void WriteBlobWebpart(XmlWriter output, WebWebPart wp, string fileUrl)
	{
		if (wp == null)
		{
			return;
		}
		using (new ScopedXmlWriterElement(output, string.Empty, "BinarySerializedWebPart", null))
		{
			if (!string.IsNullOrEmpty(fileUrl) && BlobListGuids.ContainsKey(fileUrl))
			{
				using (new ScopedXmlWriterElement(output, string.Empty, "GUIDMap", null))
				{
					List<FileListGuid> list = BlobListGuids[fileUrl];
					foreach (FileListGuid item in list)
					{
						if (item.ListGuid == Guid.Empty && string.IsNullOrEmpty(item.ListUrl))
						{
							continue;
						}
						using (new ScopedXmlWriterElement(output, string.Empty, "GUID", null))
						{
							string text = item.ListGuid.ToString();
							if (!string.IsNullOrEmpty(text))
							{
								text = text.Replace("-", "_");
							}
							WriteXmlAttribute(output, string.Empty, "Id", null, text);
							string unencodedAttributeValue = string.Empty;
							if (item.ListUrl != null)
							{
								unencodedAttributeValue = GetWebRelativeUrl(web.Url, item.ListUrl);
								if (unencodedAttributeValue == null)
								{
									unencodedAttributeValue = item.ListUrl;
								}
								unencodedAttributeValue = (unencodedAttributeValue.StartsWith("/", StringComparison.OrdinalIgnoreCase) ? unencodedAttributeValue.Substring(1, unencodedAttributeValue.Length - 1) : unencodedAttributeValue);
							}
							WriteXmlAttribute(output, string.Empty, "ListUrl", null, unencodedAttributeValue);
						}
					}
				}
			}
			using (new ScopedXmlWriterElement(output, string.Empty, "WebPart", null))
			{
				WriteXmlAttribute(output, string.Empty, "ID", null, wp.Id);
				WriteXmlAttributeIfNotNull(output, string.Empty, "WebPartIdProperty", null, wp.WebPartIdProperty);
				if (wp.WebId.HasValue)
				{
					WriteXmlAttribute(output, string.Empty, "WebId", null, wp.WebId.Value.ToString("D"));
				}
				WriteXmlAttributeIfNotNull(output, string.Empty, "List", null, wp.ListId);
				WriteXmlAttributeIfNotNull(output, string.Empty, "Type", null, wp.Type);
				WriteXmlAttributeIfNotNull(output, string.Empty, "Flags", null, wp.Flags);
				WriteXmlAttributeIfNotNull(output, string.Empty, "DisplayName", null, wp.DisplayName);
				WriteXmlAttributeIfNotNull(output, string.Empty, "Version", null, wp.Version);
				WriteXmlAttribute(output, string.Empty, "Url", null, wp.Url);
				WriteXmlAttributeIfNotNull(output, string.Empty, "WebPartOrder", null, wp.PartOrder);
				WriteXmlAttributeIfNotNull(output, string.Empty, "WebPartZoneID", null, wp.ZoneId);
				WriteXmlAttribute(output, string.Empty, "IsIncluded", null, wp.IsIncluded.ToString(CultureInfo.InvariantCulture));
				WriteXmlAttribute(output, string.Empty, "FrameState", null, wp.FrameSet);
				WriteXmlAttributeIfNotNull(output, string.Empty, "WPTypeId", null, wp.WebpartTypeId);
				WriteXmlAttributeIfNotNull(output, string.Empty, "SolutionId", null, wp.SolutionId);
				WriteXmlAttributeIfNotNull(output, string.Empty, "Assembly", null, wp.Assembly);
				WriteXmlAttributeIfNotNull(output, string.Empty, "Class", null, wp.Class);
				WriteXmlAttributeIfNotNull(output, string.Empty, "Src", null, wp.Source);
				if (wp.AllUsersProperties != null)
				{
					output.WriteStartAttribute("AllUsers");
					output.WriteBase64(wp.AllUsersProperties, 0, wp.AllUsersProperties.Length);
					output.WriteEndAttribute();
				}
				if (wp.PerUserProperties != null)
				{
					output.WriteStartAttribute("PerUser");
					output.WriteBase64(wp.PerUserProperties, 0, wp.PerUserProperties.Length);
					output.WriteEndAttribute();
				}
				if (wp.View != null)
				{
					output.WriteStartAttribute("View");
					output.WriteBase64(wp.View, 0, wp.View.Length);
					output.WriteEndAttribute();
				}
			}
		}
	}

	private static int WriteModuleElementFileElementsIntoFeature(XmlWriter featureWriter, SortedList<string, ModuleFileExportSummaryInfo> fileExportSummaryInfoEntries)
	{
		if (fileExportSummaryInfoEntries.Count <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<string, ModuleFileExportSummaryInfo> fileExportSummaryInfoEntry in fileExportSummaryInfoEntries)
		{
			ModuleFileExportSummaryInfo value = fileExportSummaryInfoEntry.Value;
			using (new ScopedXmlWriterElement(featureWriter, string.Empty, "ElementFile", null))
			{
				WriteXmlAttribute(featureWriter, string.Empty, "Location", null, value.FeatureRelativePath);
				num++;
			}
		}
		return num;
	}

	private void ExportContentTypes(SPContentTypeCollection contentTypes, string partitionName)
	{
		if (contentTypes.Count <= 0 || WorkflowExportModeIsEnabled)
		{
			ULS.SendTraceTag(894030u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "There are no content types to export for partition \"{0}\" so the feature will not be included in this solution.", partitionName);
			return;
		}
		ContentTypesExportSummaryInfo contentTypesExportSummaryInfo = new ContentTypesExportSummaryInfo();
		foreach (SPContentType contentType in contentTypes)
		{
			string name = contentType.Name;
			try
			{
				ContentTypeExportSummaryInfo contentTypeExportSummaryInfo = ExportContentType(contentType);
				if (!contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries.ContainsKey(contentTypeExportSummaryInfo.SortedName))
				{
					contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries.Add(contentTypeExportSummaryInfo.SortedName, contentTypeExportSummaryInfo);
				}
			}
			catch (Exception ex)
			{
				string strMessage = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingContentType"), new object[1] { name });
				ULS.SendTraceTag(894031u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
				throw new SPException(strMessage);
			}
		}
		string text = ConvertWebRelativeUrlToPartitionedRelativePath("ElementsContentType.xml", partitionName);
		ULS.SendTraceTag(894032u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating content type feature manifest file '{0}'", text);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				foreach (KeyValuePair<string, ContentTypeExportSummaryInfo> contentTypeExportSummaryInfoEntry in contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries)
				{
					ContentTypeExportSummaryInfo value = contentTypeExportSummaryInfoEntry.Value;
					WriteXmlToWriter(scopedXmlWriter.Value, value.SchemaXml);
				}
			}
		}
		string text2 = (contentTypesExportSummaryInfo.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", partitionName));
		ULS.SendTraceTag(894033u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating content types feature file '{0}'", text2);
		using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, contentTypesExportSummaryInfo.FeatureId);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Content Types feature of exported web template \"" + web.Title + "\"");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[1] { web.UICulture.Name }));
					}
				}
			}
		}
		GenerateEmptyFeatureResxFile(partitionName);
		ULS.SendTraceTag(894034u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} content types into partition \"{1}\".", contentTypesExportSummaryInfo.ContentTypeExportSummaryInfoEntries.Count, partitionName);
	}

	private ContentTypeExportSummaryInfo ExportContentType(SPContentType contentType)
	{
		ContentTypeExportSummaryInfo contentTypeExportSummaryInfo = new ContentTypeExportSummaryInfo();
		contentTypeExportSummaryInfo.Id = contentType.Id;
		contentTypeExportSummaryInfo.Name = contentType.Name;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlTextWriter xwtr = new XmlTextWriter(stringWriter))
		{
			if (web.ID.CompareTo(contentType.Web.ID) == 0)
			{
				contentType.Serialize(xwtr, needsFields: false, isForDb: false, useParentContentTypeIdForList: true, includeOverwriteAttribute: true, includeVersionAttribute: false, tokenizeTemplatePath: true);
			}
			else
			{
				contentType.Serialize(xwtr, needsFields: false, isForDb: false, useParentContentTypeIdForList: true, includeOverwriteAttribute: true, includeVersionAttribute: false, tokenizeTemplatePath: false);
			}
		}
		contentTypeExportSummaryInfo.SchemaXml = stringWriter.ToString();
		return contentTypeExportSummaryInfo;
	}

	private void ExportFields(SPFieldCollection fields, string partitionName)
	{
		if (fields.Count <= 0 || WorkflowExportModeIsEnabled)
		{
			ULS.SendTraceTag(894035u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "There are no fields to export for partition \"{0}\" so the feature will not be included in this solution.", partitionName);
			return;
		}
		FieldsExportSummaryInfo fieldsExportSummaryInfo = new FieldsExportSummaryInfo();
		foreach (SPField field in fields)
		{
			string title = field.Title;
			try
			{
				FieldExportSummaryInfo fieldExportSummaryInfo = ExportField(field, web);
				if (!fieldsExportSummaryInfo.FieldExportSummaryInfoEntries.ContainsKey(fieldExportSummaryInfo.SortedName))
				{
					fieldsExportSummaryInfo.FieldExportSummaryInfoEntries.Add(fieldExportSummaryInfo.SortedName, fieldExportSummaryInfo);
				}
			}
			catch (Exception ex)
			{
				string strMessage = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingField"), new object[1] { title });
				ULS.SendTraceTag(894036u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString());
				throw new SPException(strMessage);
			}
		}
		string text = ConvertWebRelativeUrlToPartitionedRelativePath("ElementsFields.xml", partitionName);
		ULS.SendTraceTag(894037u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating field feature manifest file '{0}'", text);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				foreach (KeyValuePair<string, FieldExportSummaryInfo> fieldExportSummaryInfoEntry in fieldsExportSummaryInfo.FieldExportSummaryInfoEntries)
				{
					try
					{
						FieldExportSummaryInfo value = fieldExportSummaryInfoEntry.Value;
						WriteXmlToWriter(scopedXmlWriter.Value, value.SchemaXml);
					}
					catch (SPException ex2)
					{
						ULS.SendTraceTag(6682636u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "An SPException was thrown while exporting the field template {0} with error {1}", fieldExportSummaryInfoEntry.Value.SchemaXml, ex2);
						throw;
					}
				}
			}
		}
		string text2 = (fieldsExportSummaryInfo.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", partitionName));
		ULS.SendTraceTag(894038u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating fields feature file '{0}'", text2);
		using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, fieldsExportSummaryInfo.FeatureId);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Fields feature of exported web template \"" + web.Title + "\"");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
					}
				}
			}
		}
		ULS.SendTraceTag(894039u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} fields into partition \"{1}\".", fieldsExportSummaryInfo.FieldExportSummaryInfoEntries.Count, partitionName);
	}

	private static FieldExportSummaryInfo ExportField(SPField field, SPWeb web)
	{
		FieldExportSummaryInfo fieldExportSummaryInfo = new FieldExportSummaryInfo();
		fieldExportSummaryInfo.Id = field.Id;
		fieldExportSummaryInfo.Name = field.Title;
		fieldExportSummaryInfo.SchemaXml = GetFieldSchemaXml(field, web, isFieldFromWeb: true, removeSealedAttribute: false);
		return fieldExportSummaryInfo;
	}

	private static string GetFieldSchemaXml(SPField field, SPWeb web, bool isFieldFromWeb, bool removeSealedAttribute)
	{
		string text = field.GenerateSchemaXmlForExport(isFieldFromWeb, removeSealedAttribute);
		if (!(field is SPFieldLookup))
		{
			return text;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlAttributeCollection attributes = documentElement.Attributes;
		XmlAttribute xmlAttribute = null;
		XmlAttribute xmlAttribute2 = null;
		string text2 = null;
		if (attributes == null)
		{
			return text;
		}
		xmlAttribute = attributes["List"];
		if (xmlAttribute == null)
		{
			return text;
		}
		text2 = xmlAttribute.Value;
		if (string.IsNullOrEmpty(text2) || SPUtility.IsReservedListName(text2))
		{
			return text;
		}
		xmlAttribute2 = attributes["WebId"];
		SPList sPList = null;
		if (!Guid.TryParse(text2, out var result))
		{
			sPList = web.TryGetListByUrl(text2);
			if (sPList != null)
			{
				result = sPList.ID;
			}
		}
		else
		{
			sPList = web.Lists.GetListById(result, bThrowException: false);
		}
		if (!isFieldFromWeb)
		{
			if (sPList != null)
			{
				if (xmlAttribute2 != null)
				{
					xmlAttribute2.Value = "";
				}
				xmlAttribute.Value = sPList.RootFolder.Url;
				text = documentElement.OuterXml;
			}
		}
		else if (sPList != null && 0 != (sPList.Flags & 0x4000))
		{
			if (xmlAttribute2 != null)
			{
				xmlAttribute2.Value = "~sitecollection";
			}
			else
			{
				xmlAttribute2 = xmlDocument.CreateAttribute("WebId");
				xmlAttribute2.Value = "~sitecollection";
				documentElement.SetAttributeNode(xmlAttribute2);
			}
			xmlAttribute.Value = sPList.RootFolder.Url;
			text = documentElement.OuterXml;
		}
		else if (sPList != null)
		{
			if (xmlAttribute2 != null)
			{
				xmlAttribute2.Value = "";
			}
			else
			{
				xmlAttribute2 = xmlDocument.CreateAttribute("WebId");
				xmlAttribute2.Value = "";
				documentElement.SetAttributeNode(xmlAttribute2);
			}
			xmlAttribute.Value = sPList.RootFolder.Url;
			text = documentElement.OuterXml;
		}
		else if (sPList == null && !web.IsRootWeb)
		{
			SPList sPList2 = null;
			sPList2 = ((!result.Equals(Guid.Empty)) ? web.Site.RootWeb.Lists.GetListById(result, bThrowException: false) : web.Site.RootWeb.TryGetListByUrl(text2));
			if (sPList2 != null)
			{
				if (xmlAttribute2 != null)
				{
					xmlAttribute2.Value = "~sitecollection";
				}
				else
				{
					xmlAttribute2 = xmlDocument.CreateAttribute("WebId");
					xmlAttribute2.Value = "~sitecollection";
					documentElement.SetAttributeNode(xmlAttribute2);
				}
				xmlAttribute.Value = sPList2.RootFolder.Url;
				text = documentElement.OuterXml;
			}
		}
		return text;
	}

	private string ExportPropertyBags(Guid featureId)
	{
		if (propertiesOfFolders == null)
		{
			return null;
		}
		if (!propertiesOfFolders.ContainsKey(web.Url))
		{
			Hashtable hashtable = (Hashtable)web.AllProperties.Clone();
			hashtable.Remove(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID);
			hashtable.Remove(SPAccessRequestsUtility._VTI_ACCREQ_PENDINVVWID);
			hashtable.Remove(SPAccessRequestsUtility._VTI_ACCREQ_OLDREQVWID);
			hashtable.Remove("_VTI_ACCESSREQUESTSLISTID");
			if (!SPKillSwitch.IsActivated(workflowSecurityIssueKillSwitch, "4/13/2018", "Fix a security issue when workflow 2010 is present and sites are saved as templates"))
			{
				hashtable.Remove("vti_workflowusergroup");
			}
			propertiesOfFolders.Add(web.Url, new ExportPropertyBag(hashtable, "Web", _includeItem: false, _isRootWebOnly: false));
		}
		if (propertiesOfFolders.Count <= 0)
		{
			return null;
		}
		string text = ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", PropertyBagPartitionName);
		ULS.SendTraceTag(894040u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating PropertyBag feature manifest file '{0}'", text);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				WritePropertyElementBag(scopedXmlWriter.Value);
			}
		}
		string text2 = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", PropertyBagPartitionName);
		ULS.SendTraceTag(894041u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating Property Bag feature file '{0}'", text2);
		using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, featureId);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "PropertyBag feature of exported web template \"" + web.Title + "\"");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, true);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, string.Format(CultureInfo.InvariantCulture, "resources\\resources.{0}.resx", new object[1] { web.UICulture.Name }));
					}
				}
			}
		}
		GenerateEmptyFeatureResxFile(PropertyBagPartitionName);
		ULS.SendTraceTag(894042u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exported {0} property bags into partition \"{1}\".", propertiesOfFolders.Count, PropertyBagPartitionName);
		return text2;
	}

	private bool IsUnderAnExcludeFolder(string url)
	{
		url = SPUtility.ConcatUrls(url, string.Empty);
		return ExcludeFolders.Any((string excludeFolderUrl) => url.StartsWith(excludeFolderUrl, StringComparison.OrdinalIgnoreCase));
	}

	private void WritePropertyElementBag(XmlWriter writer)
	{
		foreach (KeyValuePair<string, ExportPropertyBag> propertiesOfFolder in propertiesOfFolders)
		{
			ExportPropertyBag value = propertiesOfFolder.Value;
			if (propertiesOfFolder.Key != null && IsUnderAnExcludeFolder(propertiesOfFolder.Key))
			{
				continue;
			}
			using (new ScopedXmlWriterElement(writer, "", "PropertyBag", "http://schemas.microsoft.com/sharepoint/"))
			{
				if (propertiesOfFolder.Key != null)
				{
					WriteXmlAttribute(writer, string.Empty, "Url", null, propertiesOfFolder.Key);
				}
				WriteXmlAttribute(writer, string.Empty, "ParentType", null, value.ParentType);
				if (value.IncludeItem)
				{
					WriteXmlAttribute(writer, string.Empty, "ItemIndex", null, value.ListItemIndex);
				}
				WriteXmlAttribute(writer, null, "RootWebOnly", null, value.IsRootWebOnly);
				if (value.ParentType.Equals("File", StringComparison.OrdinalIgnoreCase))
				{
					WriteXmlAttribute(writer, string.Empty, "HyperlinkBaseUrl", null, web.Url);
				}
				WriteXmlAttribute(writer, string.Empty, "AlwaysCreateFolder", null, true);
				foreach (KeyValuePair<string, object> item in propertiesOfFolders[propertiesOfFolder.Key])
				{
					using (new ScopedXmlWriterElement(writer, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
					{
						WriteXmlAttribute(writer, string.Empty, "Name", null, item.Key);
						WriteXmlAttribute(writer, string.Empty, "Value", null, item.Value);
						WriteXmlAttribute(writer, string.Empty, "Type", null, GetPropertyType(item.Value.GetType()));
					}
				}
			}
		}
	}

	private string GetPropertyType(Type propertyType)
	{
		if (propertyType.Equals(typeof(int)))
		{
			return "int";
		}
		if (propertyType.Equals(typeof(DateTime)))
		{
			return "DateTime";
		}
		if (propertyType.Equals(typeof(string)))
		{
			return "string";
		}
		return null;
	}

	private List<Guid> SiteTemplateExportDocElemAndAttrs(Guid[] featureGuids, string[] comments, ScopedXmlWriter scopedSiteDefinitionWriter)
	{
		using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Project", "http://schemas.microsoft.com/sharepoint/"))
		{
			WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Title", null, solutionTitle);
			WriteXmlAttributeIfNotDefault(scopedSiteDefinitionWriter.Value, string.Empty, "Description", null, solutionDescription, string.Empty);
			WriteXmlAttributeIfNotDefault(scopedSiteDefinitionWriter.Value, string.Empty, "AlternateCSS", null, web.AlternateCssUrl, string.Empty);
			WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Revision", null, "0");
			WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "EnableMinimalDownload", null, web.EnableMinimalDownload ? "TRUE" : "FALSE");
			WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "UIVersion", null, web.UIVersion);
			WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SiteLogoUrl", null, web.SiteLogoUrl);
			WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SiteLogoDescription", null, web.SiteLogoDescription);
			WriteNavBarsIntoOnet(scopedSiteDefinitionWriter.Value);
			using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Configurations", "http://schemas.microsoft.com/sharepoint/"))
			{
				using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Configuration", "http://schemas.microsoft.com/sharepoint/"))
				{
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, web.Configuration);
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, "Default");
					string text = ((web.Site.CompatibilityLevel < 15) ? "_catalogs/masterpage/v4.master" : "_catalogs/masterpage/seattle.master");
					string partialRelativeUrl = GetPartialRelativeUrl(web.ServerRelativeUrl, web.MasterUrl);
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "MasterUrl", null, partialRelativeUrl ?? text);
					if (!string.IsNullOrEmpty(web.CustomMasterUrl))
					{
						string partialRelativeUrl2 = GetPartialRelativeUrl(web.ServerRelativeUrl, web.CustomMasterUrl);
						WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "CustomMasterUrl", null, partialRelativeUrl2);
					}
					if (string.IsNullOrEmpty(web.ThemedCssFolderUrl))
					{
						scopedSiteDefinitionWriter.Value.WriteAttributeString(string.Empty, "ThemedCssFolderUrl", null, null);
					}
					else
					{
						WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ThemedCssFolderUrl", null, ThemeAppliedInWeb);
					}
					Dictionary<Guid, SPFeature> dictionary = new Dictionary<Guid, SPFeature>(web.Site.Features.Count);
					Hashtable hashtable = new Hashtable();
					foreach (SPFeature item in (IEnumerable<SPFeature>)web.Site.Features)
					{
						dictionary.Add(item.DefinitionId, item);
						hashtable.Add(item.DefinitionId, false);
					}
					AddSiteFeatures(dictionary, hashtable, scopedSiteDefinitionWriter);
					AddWebFeatures(scopedSiteDefinitionWriter, dictionary, comments, featureGuids, out var siteFeaturesDependencies);
					return siteFeaturesDependencies;
				}
			}
		}
	}

	private SiteTemplateExportSummaryInfo ExportSiteDefinition(Guid[] featureGuids, string[] comments)
	{
		SiteTemplateExportSummaryInfo siteTemplateExportSummaryInfo = new SiteTemplateExportSummaryInfo();
		string text = PathCombine(solutionName, "ONet.xml");
		string text2 = ConvertWebRelativeUrlToPartitionedRelativePath(text, SiteDefinitionPartitionName);
		ULS.SendTraceTag(894043u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating site definition file '{0}'", text2);
		List<Guid> list;
		using (ScopedXmlWriter scopedSiteDefinitionWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2))
		{
			list = SiteTemplateExportDocElemAndAttrs(featureGuids, comments, scopedSiteDefinitionWriter);
		}
		string text3 = ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", SiteDefinitionPartitionName);
		ULS.SendTraceTag(894044u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating site template feature manifest file '{0}'", text3);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text3), text3))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "WebTemplate", "http://schemas.microsoft.com/sharepoint/"))
				{
					SPRegionalSettings regionalSettings = web.RegionalSettings;
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "AdjustHijriDays", null, regionalSettings.AdjustHijriDays);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "AlternateCssUrl", null, web.AlternateCssUrl);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "AlternateHeader", null, web.AlternateHeader);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "BaseTemplateID", null, web.WebTemplateId);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "BaseTemplateName", null, web.WebTemplate);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "BaseConfigurationID", null, web.Configuration);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "CalendarType", null, regionalSettings.CalendarType);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Collation", null, regionalSettings.Collation);
					WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "CommentsOnSitePagesDisabled", null, web.CommentsOnSitePagesDisabled, false);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ContainsDefaultLists", null, true);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "CustomizedCssFiles", null, web.BuildCustomizedCssFileListForExport());
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "CustomJSUrl", null, web.CustomJSUrl);
					WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "Description", null, solutionDescription, string.Empty);
					WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "DesignPackageId", null, web.DesignPackageId, Guid.Empty);
					if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
					{
						WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "HorizontalQuickLaunch", null, web.HorizontalQuickLaunch, false);
					}
					if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
					{
						WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "HasPendingWebTemplateExtension", null, web.HasPendingWebTemplateExtension, false);
					}
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "DisableAppViews", null, web.InternalDisableAppViews);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "DisableFlows", null, web.InternalDisableFlows);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ExcludeFromOfflineClient", null, web.ExcludeFromOfflineClient);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Locale", null, regionalSettings.LocaleId);
					WriteXmlAttributeIfNotDefault(scopedXmlWriter.Value, string.Empty, "Name", null, solutionName, string.Empty);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ParserEnabled", null, web.ParserEnabled);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "PortalName", null, web.Site.PortalName);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "PortalUrl", null, web.Site.PortalUrl);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "PresenceEnabled", null, web.PresenceEnabled);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "ProductVersion", null, 16);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "QuickLaunchEnabled", null, web.QuickLaunchEnabled);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "HideSiteContentsLink", null, web.HideSiteContentsLink);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "EnableMinimalDownload", null, web.EnableMinimalDownload);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Subweb", null, !web.IsRootWeb);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "SyndicationEnabled", null, web.SyndicationEnabled);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Time24", null, regionalSettings.Time24);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "TimeZone", null, regionalSettings.TimeZone.ID);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "Title", null, solutionTitle);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "TreeViewEnabled", null, web.TreeViewEnabled);
					WriteXmlAttribute(scopedXmlWriter.Value, string.Empty, "UIVersionConfigurationEnabled", null, web.UIVersionConfigurationEnabled);
				}
			}
		}
		string text4 = (siteTemplateExportSummaryInfo.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", SiteDefinitionPartitionName));
		ULS.SendTraceTag(894045u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating site definition feature file '{0}'", text4);
		using (ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text4), text4))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, siteTemplateExportSummaryInfo.FeatureId);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Web Template feature of exported web template " + web.Title);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Site");
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, false);
				WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, true);
				if (list != null && list.Count > 0)
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ActivationDependencies", null))
					{
						foreach (Guid item in list)
						{
							using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ActivationDependency", null))
							{
								WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "FeatureId", null, item);
							}
						}
					}
				}
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text3));
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, "resources\\" + string.Format(CultureInfo.InvariantCulture, "resources.{0}.resx", new object[1] { web.UICulture.Name }));
					}
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementFile", null))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, text);
					}
				}
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
				{
					using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
					{
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Key", null, "GeneratedBySaveAsTemplate");
						WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Value", null, "1");
					}
				}
			}
		}
		GenerateEmptyFeatureResxFile(SiteDefinitionPartitionName);
		return siteTemplateExportSummaryInfo;
	}

	internal static bool ContainsGeneratedBySaveAsTemplateProperty(SPFeature feature)
	{
		bool result = false;
		SPFeaturePropertyCollection properties = feature.Properties;
		if (properties != null && properties.Count > 0)
		{
			SPFeatureProperty sPFeatureProperty = properties["GeneratedBySaveAsTemplate"];
			if (sPFeatureProperty != null && sPFeatureProperty.Name == "GeneratedBySaveAsTemplate" && sPFeatureProperty.Value == "1")
			{
				result = true;
			}
		}
		return result;
	}

	private void AddWebFeatures(ScopedXmlWriter scopedSiteDefinitionWriter, Dictionary<Guid, SPFeature> siteFeaturesToExport, string[] comments, Guid[] featureGuids, out List<Guid> siteFeaturesDependencies)
	{
		int num = 0;
		siteFeaturesDependencies = new List<Guid>();
		using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "WebFeatures", "http://schemas.microsoft.com/sharepoint/"))
		{
			Dictionary<Guid, SPFeature> dictionary = new Dictionary<Guid, SPFeature>(web.Features.Count);
			BuildExportWebFeature(dictionary);
			if (activationDependencies == null)
			{
				activationDependencies = new SortedList<string, string>();
			}
			siteFeaturesDependencies = new List<Guid>();
			foreach (SPFeature item in (IEnumerable<SPFeature>)web.Features)
			{
				if (!(item.Definition != null))
				{
					continue;
				}
				if (!Guid.Empty.Equals(item.SolutionId) && !activationDependencies.ContainsKey(item.SolutionId.ToString()))
				{
					SPFeaturePropertyCollection properties = item.Properties;
					if (properties != null && properties.Count > 0)
					{
						SPFeatureProperty sPFeatureProperty = properties["GeneratedBySaveAsTemplate"];
						if (sPFeatureProperty != null && sPFeatureProperty.Name == "GeneratedBySaveAsTemplate" && sPFeatureProperty.Value == "1")
						{
							continue;
						}
					}
					AddActivationDependencies(item.SolutionId);
				}
				foreach (SPFeatureDependency activationDependency in item.Definition.ActivationDependencies)
				{
					if (siteFeaturesToExport.ContainsKey(activationDependency.FeatureId))
					{
						siteFeaturesDependencies.Add(activationDependency.FeatureId);
					}
				}
			}
			SPFeaturePropertyCollection sPFeaturePropertyCollection = null;
			foreach (KeyValuePair<Guid, SPFeature> item2 in dictionary)
			{
				SPFeature value = item2.Value;
				if (!(value.Definition != null))
				{
					continue;
				}
				scopedSiteDefinitionWriter.Value.WriteComment(string.Format(CultureInfo.InvariantCulture, "{0} Feature", new object[1] { value.Definition.DisplayName }));
				using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, value.Definition.Id);
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, value.Definition.Name);
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SourceVersion", null, value.Version.ToString());
					sPFeaturePropertyCollection = value.Properties;
					if (sPFeaturePropertyCollection != null && sPFeaturePropertyCollection.Count > 0)
					{
						using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
						{
							foreach (SPFeatureProperty item3 in sPFeaturePropertyCollection)
							{
								using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
								{
									WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, item3.Name);
									WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, item3.Value);
								}
							}
						}
					}
					num++;
				}
			}
			int num2 = 0;
			foreach (Guid guid in featureGuids)
			{
				if (guid != Guid.Empty)
				{
					scopedSiteDefinitionWriter.Value.WriteComment(comments[num2]);
					using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
					{
						WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, guid);
						WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, comments[num2]);
						using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
						{
							using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
							{
								WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, "GeneratedBySaveAsTemplate");
								WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, "1");
							}
						}
					}
				}
				num2++;
			}
		}
	}

	private void BuildExportWebFeature(Dictionary<Guid, SPFeature> featuresToExport)
	{
		foreach (SPFeature item in (IEnumerable<SPFeature>)web.Features)
		{
			SPFeaturePropertyCollection properties = item.Properties;
			if (properties != null && properties.Count > 0)
			{
				SPFeatureProperty sPFeatureProperty = properties["GeneratedBySaveAsTemplate"];
				if (sPFeatureProperty != null && sPFeatureProperty.Name == "GeneratedBySaveAsTemplate" && sPFeatureProperty.Value == "1")
				{
					continue;
				}
			}
			featuresToExport.Add(item.DefinitionId, item);
		}
	}

	private Dictionary<Guid, SPFeature> BuildSiteFeatures(Dictionary<Guid, SPFeature> siteFeatures, Hashtable visitedSiteFeatures)
	{
		Dictionary<Guid, SPFeature> exportedSiteFeatures = new Dictionary<Guid, SPFeature>();
		int num = siteFeatures.Count;
		while (num > 0)
		{
			bool flag = false;
			IEnumerator enumerator = siteFeatures.Values.GetEnumerator();
			enumerator.MoveNext();
			SPFeature sPFeature = enumerator.Current as SPFeature;
			if (sPFeature.Definition == null)
			{
				siteFeatures.Remove(sPFeature.DefinitionId);
				num--;
				continue;
			}
			SPFeature sPFeature2 = sPFeature;
			SPFeature sPFeature3 = sPFeature;
			while (sPFeature2 != null && sPFeature2.Definition.ActivationDependencies.Count > 0)
			{
				bool flag2 = false;
				if (!exportedSiteFeatures.ContainsKey(sPFeature2.DefinitionId))
				{
					if (!(bool)visitedSiteFeatures[sPFeature2.DefinitionId])
					{
						visitedSiteFeatures[sPFeature2.DefinitionId] = true;
						sPFeature3 = sPFeature2;
						sPFeature2 = web.Site.Features[(sPFeature2.Definition.ActivationDependencies.ItemAtIndex(0) as SPFeatureDependency).FeatureId];
						continue;
					}
					int num2 = 0;
					int count = sPFeature2.Definition.ActivationDependencies.Count;
					SPFeatureDependencyCollection sPFeatureDependencyCollection = sPFeature2.Definition.ActivationDependencies;
					while (num2 < count)
					{
						sPFeature2 = web.Site.Features[(sPFeatureDependencyCollection.ItemAtIndex(num2) as SPFeatureDependency).FeatureId];
						if (exportedSiteFeatures.ContainsKey(sPFeature2.DefinitionId))
						{
							int indexOfItemInDict = GetIndexOfItemInDict(exportedSiteFeatures, sPFeature2.DefinitionId);
							int indexOfItemInDict2 = GetIndexOfItemInDict(exportedSiteFeatures, (sPFeature3.Definition.ActivationDependencies.ItemAtIndex(0) as SPFeatureDependency).FeatureId);
							if (indexOfItemInDict != -1 && indexOfItemInDict2 != -1 && indexOfItemInDict < indexOfItemInDict2)
							{
								ReIndexDictionary(ref exportedSiteFeatures, sPFeature2.DefinitionId, indexOfItemInDict);
							}
							num2++;
						}
						else
						{
							if (!exportedSiteFeatures.ContainsKey(sPFeature2.DefinitionId))
							{
								flag2 = true;
								break;
							}
							num2++;
						}
					}
					if (!flag2)
					{
						if (!exportedSiteFeatures.ContainsKey(sPFeature2.DefinitionId))
						{
							exportedSiteFeatures.Add(sPFeature2.DefinitionId, sPFeature2);
							siteFeatures.Remove(sPFeature2.DefinitionId);
							num--;
							break;
						}
						if (num2 == sPFeature3.Definition.ActivationDependencies.Count)
						{
							sPFeature2 = sPFeature3;
							break;
						}
					}
					continue;
				}
				bool flag3 = false;
				foreach (SPFeatureDependency activationDependency in sPFeature3.Definition.ActivationDependencies)
				{
					if (!exportedSiteFeatures.ContainsKey(activationDependency.FeatureId))
					{
						sPFeature2 = web.Site.Features[activationDependency.FeatureId];
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					continue;
				}
				exportedSiteFeatures.Add(sPFeature3.DefinitionId, sPFeature3);
				siteFeatures.Remove(sPFeature3.DefinitionId);
				num--;
				break;
			}
			if (sPFeature2 == null)
			{
				siteFeatures.Remove(sPFeature.DefinitionId);
				num--;
				continue;
			}
			if (!exportedSiteFeatures.ContainsKey(sPFeature2.DefinitionId))
			{
				exportedSiteFeatures.Add(sPFeature2.DefinitionId, sPFeature2);
				siteFeatures.Remove(sPFeature2.DefinitionId);
				num--;
			}
			else if (sPFeature3.Definition.ActivationDependencies.Count == 1)
			{
				exportedSiteFeatures.Add(sPFeature3.DefinitionId, sPFeature3);
				siteFeatures.Remove(sPFeature3.DefinitionId);
				num--;
			}
			else
			{
				flag = true;
			}
			Hashtable hashtable = new Hashtable();
			foreach (Guid key in visitedSiteFeatures.Keys)
			{
				if (flag && key == sPFeature3.DefinitionId && !hashtable.Contains(key))
				{
					hashtable.Add(key, true);
				}
				if (!exportedSiteFeatures.ContainsKey(key))
				{
					if (!hashtable.Contains(key))
					{
						hashtable.Add(key, false);
					}
				}
				else if (!hashtable.Contains(key))
				{
					hashtable.Add(key, true);
				}
			}
			visitedSiteFeatures = hashtable;
		}
		return exportedSiteFeatures;
	}

	private void ReIndexDictionary(ref Dictionary<Guid, SPFeature> exportedSiteFeatures, Guid keyValue, int myItemIndex)
	{
		if (!exportedSiteFeatures.ContainsKey(keyValue))
		{
			return;
		}
		SPFeature sPFeature = exportedSiteFeatures[keyValue];
		SortedList<int, Guid> featureDependees = GetFeatureDependees(myItemIndex, exportedSiteFeatures, keyValue);
		Dictionary<Guid, SPFeature> dictionary = new Dictionary<Guid, SPFeature>();
		Dictionary<Guid, SPFeature> dictionary2 = new Dictionary<Guid, SPFeature>();
		dictionary2.Add(keyValue, exportedSiteFeatures[keyValue]);
		exportedSiteFeatures.Remove(keyValue);
		foreach (int key in featureDependees.Keys)
		{
			dictionary2.Add(featureDependees[key], web.Site.Features[featureDependees[key]]);
			exportedSiteFeatures.Remove(featureDependees[key]);
		}
		SPFeaturePropertyCollection properties = sPFeature.Properties;
		foreach (SPFeatureProperty item in properties)
		{
			string value = item.Value.Trim().ToLowerInvariant();
			if (!(item.Name.Trim() == "DeclarativeWorkflowFeatures"))
			{
				continue;
			}
			foreach (Guid key2 in exportedSiteFeatures.Keys)
			{
				if (key2.ToString().ToLowerInvariant().StartsWith(value, StringComparison.Ordinal))
				{
					SPFeature sPFeature2 = web.Site.Features[key2];
					if (sPFeature2 != null)
					{
						dictionary2.Add(key2, sPFeature2);
						exportedSiteFeatures.Remove(key2);
					}
					break;
				}
			}
			break;
		}
		foreach (Guid key3 in exportedSiteFeatures.Keys)
		{
			dictionary.Add(key3, exportedSiteFeatures[key3]);
		}
		foreach (Guid key4 in dictionary2.Keys)
		{
			dictionary.Add(key4, dictionary2[key4]);
		}
		exportedSiteFeatures = dictionary;
	}

	private int GetIndexOfItemInDict(Dictionary<Guid, SPFeature> exportedSiteFeatures, Guid keyValue)
	{
		int num = 0;
		foreach (Guid key in exportedSiteFeatures.Keys)
		{
			if (key == keyValue)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	private void AddSiteFeatures(Dictionary<Guid, SPFeature> siteFeaturesToExport, Hashtable visitedSiteFeatures, ScopedXmlWriter scopedSiteDefinitionWriter)
	{
		Dictionary<Guid, SPFeature> dictionary = siteFeaturesToExport;
		if (!web.IsRootWeb)
		{
			try
			{
				dictionary = BuildSiteFeatures(siteFeaturesToExport, visitedSiteFeatures);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(894046u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "Error in BuildSiteFeatures:", ex.ToString());
			}
		}
		SPFeature sPFeature = null;
		using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "SiteFeatures", "http://schemas.microsoft.com/sharepoint/"))
		{
			SPFeaturePropertyCollection sPFeaturePropertyCollection = null;
			foreach (KeyValuePair<Guid, SPFeature> item in dictionary)
			{
				SPFeature value = item.Value;
				if (!(value.Definition != null))
				{
					continue;
				}
				SPFeaturePropertyCollection properties = value.Properties;
				if (properties != null && properties.Count > 0)
				{
					SPFeatureProperty sPFeatureProperty = properties["GeneratedBySaveAsTemplate"];
					if (sPFeatureProperty != null && sPFeatureProperty.Name == "GeneratedBySaveAsTemplate" && sPFeatureProperty.Value == "1")
					{
						continue;
					}
					if (properties["DeclarativeWorkflows"] != null)
					{
						sPFeature = value;
						continue;
					}
				}
				if (activationDependencies == null)
				{
					activationDependencies = new SortedList<string, string>();
				}
				if (!Guid.Empty.Equals(value.SolutionId) && !activationDependencies.ContainsKey(value.SolutionId.ToString()))
				{
					AddActivationDependencies(value.SolutionId);
				}
				scopedSiteDefinitionWriter.Value.WriteComment(string.Format(CultureInfo.InvariantCulture, "{0} Feature", new object[1] { value.Definition.DisplayName }));
				using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
				{
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, value.Definition.Id);
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, value.Definition.Name);
					if (web.IsRootWeb)
					{
						WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SourceVersion", null, value.Version.ToString());
					}
					sPFeaturePropertyCollection = value.Properties;
					if (sPFeaturePropertyCollection == null || sPFeaturePropertyCollection.Count <= 0)
					{
						continue;
					}
					using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
					{
						foreach (SPFeatureProperty item2 in sPFeaturePropertyCollection)
						{
							using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
							{
								WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, item2.Name);
								WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, item2.Value);
							}
						}
					}
				}
			}
			if (sPFeature == null)
			{
				return;
			}
			using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
			{
				WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "ID", null, sPFeature.Definition.Id);
				WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Name", null, sPFeature.Definition.Name);
				if (web.IsRootWeb)
				{
					WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "SourceVersion", null, sPFeature.Version.ToString());
				}
				sPFeaturePropertyCollection = sPFeature.Properties;
				if (sPFeaturePropertyCollection == null || sPFeaturePropertyCollection.Count <= 0)
				{
					return;
				}
				using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Properties", "http://schemas.microsoft.com/sharepoint/"))
				{
					foreach (SPFeatureProperty item3 in sPFeaturePropertyCollection)
					{
						using (new ScopedXmlWriterElement(scopedSiteDefinitionWriter.Value, "", "Property", "http://schemas.microsoft.com/sharepoint/"))
						{
							WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Key", null, item3.Name);
							WriteXmlAttribute(scopedSiteDefinitionWriter.Value, string.Empty, "Value", null, item3.Value);
						}
					}
				}
			}
		}
	}

	private SortedList<int, Guid> GetFeatureDependees(int myIndex, Dictionary<Guid, SPFeature> exportedSiteFeature, Guid myKey)
	{
		Guid[] array = new Guid[exportedSiteFeature.Keys.Count];
		SortedList<int, Guid> sortedList = new SortedList<int, Guid>();
		exportedSiteFeature.Keys.CopyTo(array, 0);
		for (int i = myIndex + 1; i < array.Length; i++)
		{
			SPFeature sPFeature = web.Site.Features[array[i]];
			foreach (SPFeatureDependency activationDependency in sPFeature.Definition.ActivationDependencies)
			{
				if (activationDependency.FeatureId == myKey)
				{
					int indexOfItemInDict = GetIndexOfItemInDict(exportedSiteFeature, sPFeature.Definition.Id);
					if (indexOfItemInDict != -1)
					{
						sortedList.Add(indexOfItemInDict, sPFeature.Definition.Id);
					}
				}
			}
		}
		return sortedList;
	}

	private void AddActivationDependencies(Guid guidSolution)
	{
		if (Guid.Empty.Equals(guidSolution))
		{
			ULS.SendTraceTag(894047u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Error in parsing the SolutionId '{0}'", guidSolution.ToString());
		}
		SPUserSolution sPUserSolution = web.Site.Solutions[guidSolution];
		if (sPUserSolution != null)
		{
			activationDependencies.Add(guidSolution.ToString(), sPUserSolution.Name);
			return;
		}
		SPSolution sPSolution = SPFarm.Local.Solutions[guidSolution];
		if (sPSolution != null)
		{
			activationDependencies.Add(guidSolution.ToString(), sPSolution.Name);
		}
		else
		{
			activationDependencies.Add(guidSolution.ToString(), string.Empty);
		}
	}

	private void WriteNavBarsIntoOnet(XmlWriter xmlWriter)
	{
		using (new ScopedXmlWriterElement(xmlWriter, "", "NavBars", "http://schemas.microsoft.com/sharepoint/"))
		{
			SPNavigationNode nodeById = web.Navigation.GetNodeById(1002);
			if (nodeById != null)
			{
				WriteNavBarIntoOnet(xmlWriter, nodeById.Children, nodeById.Title, nodeById.Id.ToString(CultureInfo.InvariantCulture), nodeById.Url, web.Url, nodeById.Id > 1000 && nodeById.Id < 2001);
			}
			foreach (SPNavigationNode item in web.Navigation.QuickLaunch)
			{
				WriteNavBarIntoOnet(xmlWriter, item.Children, item.Title, item.Id.ToString(CultureInfo.InvariantCulture), item.Url, web.Url, item.Id > 1000 && item.Id < 2001);
			}
		}
	}

	private void WriteNavBarIntoOnet(XmlWriter xmlWriter, SPNavigationNodeCollection navigationNodes, string name, string id, string url, string webUrl, bool bReservedId)
	{
		Verify.ArgumentNotNullTag(894048u, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
		Verify.ArgumentNotNullTag(894049u, ULSCat.msoulscat_WSS_SolutionExporter, navigationNodes, "navigationNodes");
		using (new ScopedXmlWriterElement(xmlWriter, "", "NavBar", "http://schemas.microsoft.com/sharepoint/"))
		{
			WriteXmlAttribute(xmlWriter, string.Empty, "Name", null, name);
			string text = string.Empty;
			if (!string.IsNullOrEmpty(url))
			{
				text = GetWebRelativeUrl(webUrl, url, isThrow: false);
			}
			if (SPWOPIHost.IsWopiFrameOrDurableLinkUrl(text) && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SolutionExporterWOPIFrameFix, SPContext.Current, web))
			{
				string wopiSourceDocumentFromQuery = SPWOPIHost.GetWopiSourceDocumentFromQuery(text);
				if (!string.IsNullOrEmpty(wopiSourceDocumentFromQuery))
				{
					string text2 = SPHttpUtility.UrlKeyValueDecode(wopiSourceDocumentFromQuery);
					string text3 = text2;
					string text4 = null;
					string text5 = null;
					if (text2.StartsWith("w", StringComparison.OrdinalIgnoreCase))
					{
						text4 = "&Web=1";
					}
					else if (text2.StartsWith("{", StringComparison.InvariantCulture))
					{
						text5 = text2;
					}
					if (!string.IsNullOrEmpty(text5))
					{
						if (Guid.TryParse(text5, out var result))
						{
							string serverRelativeUrlFromUniqueId = web.GetServerRelativeUrlFromUniqueId(result);
							if (!string.IsNullOrEmpty(serverRelativeUrlFromUniqueId))
							{
								text3 = GetWebRelativeUrl(webUrl, serverRelativeUrlFromUniqueId, isThrow: false);
							}
						}
					}
					else
					{
						text3 = GetWebRelativeUrl(webUrl, text2, isThrow: false);
					}
					int num = text.IndexOf("?", StringComparison.InvariantCulture);
					if (text3 != null && string.IsNullOrEmpty(text4))
					{
						if (text3.StartsWith("/", StringComparison.InvariantCulture))
						{
							text3 = text3.Substring(1);
						}
						text4 = SPHttpUtility.UrlKeyValueEncode(text3);
					}
					if (text4 != null && !wopiSourceDocumentFromQuery.Equals(text4, StringComparison.OrdinalIgnoreCase))
					{
						text = text.Substring(0, num) + text.Substring(num).Replace(wopiSourceDocumentFromQuery, text4);
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = url;
			}
			else if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(1, text.Length - 1);
			}
			WriteXmlAttribute(xmlWriter, string.Empty, "Url", null, text);
			if (bReservedId)
			{
				WriteXmlAttribute(xmlWriter, string.Empty, "ID", null, id);
			}
			if (id.Equals("1026"))
			{
				return;
			}
			foreach (SPNavigationNode navigationNode in navigationNodes)
			{
				using (new ScopedXmlWriterElement(xmlWriter, "", navigationNode.IsExternal ? "NavBarLink" : "NavBarPage", "http://schemas.microsoft.com/sharepoint/"))
				{
					WriteXmlAttribute(xmlWriter, string.Empty, "Name", null, navigationNode.Title);
					string text6 = string.Empty;
					if (!string.IsNullOrEmpty(navigationNode.Url))
					{
						text6 = GetWebRelativeUrl(webUrl, navigationNode.Url, isThrow: false);
					}
					if (string.IsNullOrEmpty(text6) && !string.IsNullOrEmpty(navigationNode.Url))
					{
						if (navigationNode.Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || navigationNode.Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
						{
							text6 = navigationNode.Url;
						}
					}
					else if (text6.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						text6 = text6.Substring(1, text6.Length - 1);
					}
					if (text6 == null)
					{
						text6 = navigationNode.Url;
					}
					if (navigationNode.IsExternal)
					{
						WriteXmlAttribute(xmlWriter, string.Empty, "ID", null, navigationNode.Id);
					}
					else if (navigationNode.Id <= 2000)
					{
						WriteXmlAttribute(xmlWriter, string.Empty, "ID", null, navigationNode.Id);
					}
					WriteXmlAttribute(xmlWriter, string.Empty, "Url", null, text6);
				}
			}
		}
	}

	private CustomActionExportSummaryInfo ExportUserCustomActions(ListInstancesExportSummaryInfo exportSummaryInfo)
	{
		if (WorkflowExportModeIsEnabled)
		{
			return null;
		}
		Verify.ArgumentNotNullTag(894050u, ULSCat.msoulscat_WSS_SolutionExporter, exportSummaryInfo, "exportSummaryInfo");
		ULS.SendTraceTag(894051u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Exporting UserCuctom Actions for all lists and web.");
		bool flag = true;
		foreach (KeyValuePair<string, ListExportSummaryInfo> listExportSummaryInfoEntry in exportSummaryInfo.ListExportSummaryInfoEntries)
		{
			ListExportSummaryInfo value = listExportSummaryInfoEntry.Value;
			if (!string.IsNullOrEmpty(value.SerializeXml))
			{
				flag = false;
			}
		}
		if (flag && web.UserCustomActions.Count <= 0)
		{
			return null;
		}
		CustomActionExportSummaryInfo customActionExportSummaryInfo = new CustomActionExportSummaryInfo();
		string text = ConvertWebRelativeUrlToPartitionedRelativePath("Elements.xml", CustomActionPartitionName);
		ULS.SendTraceTag(894080u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating user custom actions manifest file '{0}'", text);
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text), text))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, "", "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				if (!flag)
				{
					foreach (KeyValuePair<string, ListExportSummaryInfo> listExportSummaryInfoEntry2 in exportSummaryInfo.ListExportSummaryInfoEntries)
					{
						ListExportSummaryInfo value2 = listExportSummaryInfoEntry2.Value;
						if (!string.IsNullOrEmpty(value2.SerializeXml))
						{
							WriteXmlToWriter(scopedXmlWriter.Value, value2.SerializeXml, skipDocumentElement: true, addCdata: false);
						}
					}
				}
				if (web.UserCustomActions.Count > 0)
				{
					WriteXmlToWriter(scopedXmlWriter.Value, web.UserCustomActions.SerializeActionsToXml(web.UICulture, isRootWebOnly: false), skipDocumentElement: true, addCdata: false);
				}
			}
		}
		string text2 = (customActionExportSummaryInfo.FeatureFileRelativePath = ConvertWebRelativeUrlToPartitionedRelativePath("Feature.xml", CustomActionPartitionName));
		ULS.SendTraceTag(894081u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating customaction feature file '{0}'", text2);
		using ScopedXmlWriter scopedXmlWriter2 = new ScopedXmlWriter(CreateXmlWriterInStagingArea(text2), text2);
		using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, "", "Feature", "http://schemas.microsoft.com/sharepoint/"))
		{
			WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Id", null, FormatValueAsString(customActionExportSummaryInfo.FeatureId));
			WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Title", null, "Exported User Custom Actions of web template\"" + web.Title + "\"");
			WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Description", null, "Exported User Custom Actions \"" + web.Description + "\"");
			WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Version", null, "1.0.0.0");
			WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Scope", null, "Web");
			WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Hidden", null, FormatValueAsString(true));
			WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "RequireResources", null, FormatValueAsString(true));
			using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifests", null))
			{
				using (new ScopedXmlWriterElement(scopedXmlWriter2.Value, string.Empty, "ElementManifest", null))
				{
					WriteXmlAttribute(scopedXmlWriter2.Value, string.Empty, "Location", null, Path.GetFileName(text));
					return customActionExportSummaryInfo;
				}
			}
		}
	}

	private static bool TryGetListItemFieldValueAsString(SPField field, SPList list, SPListItem listItem, out string value, out Exception exception)
	{
		value = null;
		exception = null;
		try
		{
			object rawValue = listItem.GetRawValue(field);
			if (rawValue == null)
			{
				return false;
			}
			switch (field.Type)
			{
			case SPFieldType.DateTime:
				value = listItem.GetRawValue(field).ToString();
				break;
			case SPFieldType.Note:
				if ((field as SPFieldMultiLineText).RichText)
				{
					value = field.GetFieldValueAsHtml(rawValue);
				}
				else
				{
					value = rawValue.ToString();
				}
				break;
			case SPFieldType.Boolean:
			case SPFieldType.Recurrence:
			case SPFieldType.AllDayEvent:
			{
				string text3 = rawValue as string;
				value = ((text3 == "0") ? "FALSE" : "TRUE");
				break;
			}
			case SPFieldType.URL:
			{
				SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(rawValue.ToString());
				value = sPFieldUrlValue.ToString();
				break;
			}
			case SPFieldType.Lookup:
			case SPFieldType.File:
			{
				if (string.Compare(field.InternalName, "FSObjType", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(field.InternalName, "FileLeafRef", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(field.InternalName, "FileDirRef", StringComparison.OrdinalIgnoreCase) == 0)
				{
					SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(rawValue.ToString());
					value = sPFieldLookupValue.LookupValue;
				}
				else
				{
					value = rawValue.ToString();
				}
				if (list == null || string.Compare(field.InternalName, "FileDirRef", StringComparison.OrdinalIgnoreCase) != 0)
				{
					break;
				}
				string text = list.RootFolder.ServerRelativeUrl.Substring(1);
				string text2 = value;
				if (string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) == 0)
				{
					value = null;
					return false;
				}
				if (text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					value = text2.Substring(text.Length);
					if (SPUtilityInternal.StsStartsWith(value, "/"))
					{
						value = value.Substring(1);
					}
				}
				break;
			}
			case SPFieldType.Number:
			case SPFieldType.Currency:
			case SPFieldType.MultiChoice:
			case SPFieldType.User:
				value = rawValue.ToString();
				break;
			default:
				if (field is RelatedItemsField relatedItemsField)
				{
					value = relatedItemsField.GetFieldValueForExport(rawValue);
				}
				else if (string.Compare(field.InternalName, "Facilities", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(field.InternalName, "_ModerationStatus", StringComparison.OrdinalIgnoreCase) == 0 || field is SPFieldMultiColumn)
				{
					value = rawValue.ToString();
				}
				else
				{
					value = field.GetFieldValueAsText(rawValue);
				}
				break;
			}
		}
		catch (Exception ex)
		{
			value = null;
			exception = ex;
			return false;
		}
		return true;
	}

	private static bool ShouldExportUrl(string url, UrlComparison comparison)
	{
		if (s_excludedUrlRoots == null)
		{
			string[] value = s_excludedUrls.Select((string u) => "/" + u).ToArray();
			Interlocked.CompareExchange(ref s_excludedUrlRoots, value, null);
		}
		if (s_excludedUrlPrefixes == null)
		{
			string[] value2 = s_excludedUrls.Select((string u) => u + "/").ToArray();
			Interlocked.CompareExchange(ref s_excludedUrlPrefixes, value2, null);
		}
		url = url.ToLowerInvariant();
		if ((comparison & UrlComparison.ExactRoot) == UrlComparison.ExactRoot && s_excludedUrlRoots.FirstOrDefault((string u) => url.Equals(u, StringComparison.Ordinal)) != null)
		{
			return false;
		}
		if ((comparison & UrlComparison.Exact) == UrlComparison.Exact && s_excludedUrls.FirstOrDefault((string u) => url.Equals(u, StringComparison.Ordinal)) != null)
		{
			return false;
		}
		if ((comparison & UrlComparison.Prefix) == UrlComparison.Prefix && s_excludedUrlPrefixes.FirstOrDefault((string u) => url.StartsWith(u, StringComparison.Ordinal)) != null)
		{
			return false;
		}
		return true;
	}

	private static bool ShouldExportFolder(SPFolder folder)
	{
		string[] array = new string[2] { "_t", "_w" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.Compare(Path.GetFileName(folder.Url), text, StringComparison.OrdinalIgnoreCase) == 0)
			{
				ULS.SendTraceTag(894083u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportFolder() is ignoring folder '{0}' because it was a match for folderToSkip='{1}'", folder.Url, text);
				return false;
			}
		}
		if (folder.ParentListNoThrow != null && !ShouldExportList(folder.ParentList))
		{
			ULS.SendTraceTag(894084u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportFolder() is ignoring folder '{0}' because its parent list will not be exported.", folder.Url);
			return false;
		}
		ULS.SendTraceTag(894085u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportFolder() is allowing export of folder '{0}'", folder.Url);
		return true;
	}

	private static bool IsSearchConfigurationList(SPList list)
	{
		if (string.Compare(list.Title, "Search Config List", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ULS.SendTraceTag(1974741u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "IsSearchConfigurationList() is true for list '{0}' ", list.Title);
			return true;
		}
		ULS.SendTraceTag(1974742u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "IsSearchConfigurationList() is false for list '{0}'", list.Title);
		return false;
	}

	private static bool VerifySearchConfigListExists(SPWeb web)
	{
		Guid featureId = new Guid("ACB15743-F07B-4C83-8AF3-FFCFDF354965");
		SPFeatureCollection features = web.Features;
		if (features[featureId] == null)
		{
			ULS.SendTraceTag(2230039u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Search config list does not exist in the web. Ignoring search settings for export.");
			return false;
		}
		ULS.SendTraceTag(2230040u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Medium, "Search config list exists in the web at {0}/Lists/SearchConfig. Including search settings during export.", web.Url);
		return true;
	}

	private static bool ShouldExportList(SPList list)
	{
		if (0 != (list.Flags & 0x4000))
		{
			ULS.SendTraceTag(894086u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportList() is ignoring list with root folder '{0}'", list.RootFolder.Url);
			return false;
		}
		ULS.SendTraceTag(894087u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportList() is allowing export of list with root folder '{0}'", list.RootFolder.Url);
		return true;
	}

	private static bool ShouldExportField(SPField field, bool workflowExportMode)
	{
		if (field is SPFieldUser)
		{
			return false;
		}
		if (field.ReadOnlyField)
		{
			if (string.Compare(field.InternalName, "ID", StringComparison.Ordinal) == 0 && !workflowExportMode)
			{
				ULS.SendTraceTag(894088u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it allows lookup columns to function correctly.", field.Title);
				return true;
			}
			if (string.Compare(field.InternalName, "FSObjType", StringComparison.Ordinal) == 0)
			{
				ULS.SendTraceTag(894089u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it allows the import of folders in a list.", field.Title);
				return true;
			}
			if (string.Compare(field.InternalName, "_ModerationStatus", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "ContentTypeId", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "Ordering", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "ThreadID", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "DiscussionLastUpdated", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "IsCurrent", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "IssueID", StringComparison.Ordinal) == 0 || string.Compare(field.InternalName, "RelatedID", StringComparison.Ordinal) == 0)
			{
				ULS.SendTraceTag(894090u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it allows the import blog sites and other scenarios", field.Title);
				return true;
			}
			if (string.Compare(field.InternalName, "FileDirRef", StringComparison.Ordinal) == 0)
			{
				ULS.SendTraceTag(894091u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}' although its read-only because it specifies the folder hierarchy", field.Title);
				return true;
			}
			ULS.SendTraceTag(894092u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is ignoring field '{0}' because it is read-only.", field.Title);
			return false;
		}
		ULS.SendTraceTag(894093u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "ShouldExportField() is allowing export of field '{0}'.", field.Title);
		return true;
	}

	private static void WriteXmlAttribute(XmlWriter xmlWriter, string prefix, string localName, string ns, string unencodedAttributeValue)
	{
		Verify.ArgumentNotNullTag(894094u, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
		Verify.ArgumentNotEmptyTag(894095u, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
		xmlWriter.WriteAttributeString(prefix, localName, ns, (unencodedAttributeValue == null) ? string.Empty : unencodedAttributeValue);
	}

	private static void WriteXmlAttribute(XmlWriter xmlWriter, string prefix, string localName, string ns, object unencodedAttributeValue)
	{
		Verify.ArgumentNotNullTag(894096u, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
		Verify.ArgumentNotEmptyTag(894097u, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
		string text = null;
		text = ((unencodedAttributeValue != null) ? FormatValueAsString(unencodedAttributeValue) : string.Empty);
		Verify.NotNullTag(894098u, ULSCat.msoulscat_WSS_SolutionExporter, text, "Failed to properly format the object into a string.");
		WriteXmlAttribute(xmlWriter, prefix, localName, ns, text);
	}

	private static void WriteXmlAttributeIfNotDefault(XmlWriter xmlWriter, string prefix, string localName, string ns, object unencodedAttributeValue, object defaultValue)
	{
		Verify.ArgumentNotNullTag(894099u, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
		Verify.ArgumentNotEmptyTag(894100u, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
		string text = FormatValueAsString(unencodedAttributeValue);
		string strB = FormatValueAsString(defaultValue);
		if (string.Compare(text, strB, StringComparison.Ordinal) != 0)
		{
			WriteXmlAttribute(xmlWriter, prefix, localName, ns, text);
		}
	}

	private static void WriteXmlAttributeIfNotNull(XmlWriter xmlWriter, string prefix, string localName, string ns, object unencodedAttributeValue)
	{
		Verify.ArgumentNotNullTag(1864862u, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
		Verify.ArgumentNotEmptyTag(1864863u, ULSCat.msoulscat_WSS_SolutionExporter, localName, "localName");
		if (unencodedAttributeValue != null)
		{
			WriteXmlAttribute(xmlWriter, prefix, localName, ns, unencodedAttributeValue);
		}
	}

	private static string FormatValueAsString(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		Type type = value.GetType();
		string text = null;
		if (type == typeof(bool))
		{
			text = (((bool)value) ? "TRUE" : "FALSE");
		}
		else if (type == typeof(string) || type == typeof(short) || type == typeof(int) || type == typeof(long) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(float) || type == typeof(double) || type == typeof(byte) || type == typeof(SPContentTypeId) || type == typeof(SPListTemplateType) || type == typeof(SPBasePermissions))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value });
		}
		else if (type == typeof(Guid))
		{
			Guid guid = (Guid)value;
			text = string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { guid });
		}
		else
		{
			if (!(type == typeof(DateTime)))
			{
				throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "The data type '{0}' is not yet supported.", new object[1] { type.FullName }));
			}
			DateTime dtValue = (DateTime)value;
			text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue);
		}
		Verify.NotNullTag(894101u, ULSCat.msoulscat_WSS_SolutionExporter, text, "The value formattedValue should not be null if the data type conversion block executed correctly.");
		return text;
	}

	private static void WriteXmlValue(XmlWriter xmlWriter, string unencodedValue)
	{
		Verify.ArgumentNotNullTag(894102u, ULSCat.msoulscat_WSS_SolutionExporter, xmlWriter, "xmlWriter");
		Verify.ArgumentNotNullTag(894103u, ULSCat.msoulscat_WSS_SolutionExporter, unencodedValue, "unencodedValue");
		if (unencodedValue.Length > 0)
		{
			xmlWriter.WriteValue(unencodedValue);
		}
	}

	private bool EnsureDirectoryExists(string directoryRelativeName)
	{
		Verify.ArgumentNotEmptyTag(894104u, ULSCat.msoulscat_WSS_SolutionExporter, directoryRelativeName, "directoryRelativeName");
		string directoryFullName = stagingArea.ConvertRelativePathToFullPath(directoryRelativeName);
		bool directoryCreated = false;
		SecurityContext.RunAsProcess(delegate
		{
			if (!Directory.Exists(directoryFullName))
			{
				ULS.SendTraceTag(894105u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "EnsureDirectoryExists() - Directory '{0}' does not exist so it will be created.", directoryFullName);
				Directory.CreateDirectory(directoryFullName);
				directoryCreated = true;
			}
		});
		return directoryCreated;
	}

	private bool EnsureDirectoryExistsForFile(string fileRelativeName)
	{
		Verify.ArgumentNotEmptyTag(894106u, ULSCat.msoulscat_WSS_SolutionExporter, fileRelativeName, "fileRelativeName");
		string directoryName = Path.GetDirectoryName(fileRelativeName);
		if (directoryName.Length <= 0)
		{
			return false;
		}
		return EnsureDirectoryExists(directoryName);
	}

	private XmlWriter CreateXmlWriterInStagingArea(string xmlFileRelativeName)
	{
		Verify.ArgumentNotEmptyTag(894107u, ULSCat.msoulscat_WSS_SolutionExporter, xmlFileRelativeName, "xmlFileRelativeName");
		EnsureDirectoryExistsForFile(xmlFileRelativeName);
		string xmlFileFullName = stagingArea.ConvertRelativePathToFullPath(xmlFileRelativeName);
		ULS.SendTraceTag(894108u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Creating output stream for XML file at '{0}'", xmlFileFullName);
		try
		{
			return XmlWriter.Create(xmlFileFullName, standardXmlWriterSettings);
		}
		catch (UnauthorizedAccessException)
		{
			XmlWriter xmlWriter = null;
			SecurityContext.RunAsProcess(delegate
			{
				xmlWriter = XmlWriter.Create(xmlFileFullName, standardXmlWriterSettings);
			});
			return xmlWriter;
		}
	}

	private bool CopyFileIntoStagingArea(string webRelativeUrl, string outputFileRelativeName, string fileOldUrl)
	{
		return CopyFileIntoStagingArea(webRelativeUrl, outputFileRelativeName, null, ExportFileFlags.Min, fileOldUrl);
	}

	private bool CopyFileIntoStagingArea(string webRelativeUrl, string outputFileRelativeName, string partitionName, ExportFileFlags exportFileFlags, string fileOldUrl)
	{
		Verify.ArgumentNotEmptyTag(894109u, ULSCat.msoulscat_WSS_SolutionExporter, webRelativeUrl, "webRelativeUrl");
		Verify.IsTrueTag(894110u, ULSCat.msoulscat_WSS_SolutionExporter, outputFileRelativeName == null || outputFileRelativeName.Length > 0, "The outputFileRelativeName parameter value cannot be an empty string.");
		Verify.IsTrueTag(894111u, ULSCat.msoulscat_WSS_SolutionExporter, partitionName == null || partitionName.Length > 0, "The partitionName parameter value cannot be an empty string.");
		Verify.ArgumentWithinRangeTag(0u, ULSCat.msoulscat_WSS_SolutionExporter, exportFileFlags, "exportFileFlags", ExportFileFlags.Min, ExportFileFlags.Max);
		if (outputFileRelativeName == null)
		{
			outputFileRelativeName = ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
		}
		if (!string.IsNullOrEmpty(partitionName))
		{
			outputFileRelativeName = PathCombine(partitionName, outputFileRelativeName);
		}
		Verify.NotEmptyTag(894112u, ULSCat.msoulscat_WSS_SolutionExporter, outputFileRelativeName, "At this point, the outputFileRelativeName should not be null or empty.");
		string outputFileFullName = stagingArea.ConvertRelativePathToFullPath(outputFileRelativeName);
		if (!string.IsNullOrEmpty(partitionName))
		{
			EnsureDirectoryExists(partitionName);
		}
		bool retVal = true;
		SecurityContext.RunAsProcess(delegate
		{
			if (File.Exists(outputFileFullName) && (exportFileFlags & ExportFileFlags.SuppressIfExists) != ExportFileFlags.Min)
			{
				ULS.SendTraceTag(894113u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Did not need to export file '{0}' because it already existed in the staging area at '{1}'.", webRelativeUrl, outputFileFullName);
				retVal = false;
			}
		});
		if (!retVal)
		{
			return false;
		}
		bool skipVerifyExported = false;
		try
		{
			SPFileInfo sPFileInfo = ((fileOldUrl != null) ? filesNotExportedYet[fileOldUrl] : filesNotExportedYet[webRelativeUrl]);
			SPFile sPFile = null;
			SPWeb tempWeb = web;
			sPFile = (SPKillSwitch.IsActivated(useDecodedUrlbKillSwitch, "8/12/2016", "Use SPCopy API for cross-web and cross-site move and copy operations") ? GetSourceFile(tempWeb, SPResourcePath.FromNonCanonicalUrl(fileOldUrl), webRelativeUrl) : GetSourceFile(tempWeb, SPResourcePath.FromDecodedUrl(fileOldUrl), webRelativeUrl));
			if (!sPFile.Exists)
			{
				string text = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingFile_NotFoundInContentDB"), new object[1] { webRelativeUrl });
				ULS.SendTraceTag(894114u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
				throw new FileNotFoundException(text);
			}
			if ((sPFile.CustomizedPageStatus & SPCustomizedPageStatus.Customized) == 0 && (exportFileFlags & ExportFileFlags.SuppressIfNotCustomized) != ExportFileFlags.Min)
			{
				ULS.SendTraceTag(894115u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Did not need to export file '{0}' because it has not been unghosted.", webRelativeUrl);
				return false;
			}
			CopyPhysicalFile(sPFileInfo.ShouldExcludePhysicalFile, outputFileRelativeName, outputFileFullName, sPFile);
			string key = (string.IsNullOrEmpty(fileOldUrl) ? webRelativeUrl : fileOldUrl);
			if (filesNotExportedYet.ContainsKey(key))
			{
				bool nonViewWebPartWasFound = false;
				if ((exportFileFlags & ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts) == ExportFileFlags.KeepInNotExportedCollectionIfContainsNonViewWebParts)
				{
					foreach (KeyValuePair<string, WebPartSummaryInfo> webPart in sPFileInfo.WebParts)
					{
						WebPartSummaryInfo value = webPart.Value;
						if (!value.IsView)
						{
							nonViewWebPartWasFound = true;
							break;
						}
					}
				}
				RemoveFileFromList(nonViewWebPartWasFound, fileOldUrl, webRelativeUrl, outputFileRelativeName);
			}
			if (sPFileInfo.ShouldExcludePhysicalFile)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			if (ex is FileNotFoundException)
			{
				string text2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingFileToStagingAreaFileNotFound"), new object[1] { webRelativeUrl });
				ULS.SendTraceTag(894144u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2 + ", outputFileRelativeName=" + outputFileRelativeName);
				string key2 = (string.IsNullOrEmpty(fileOldUrl) ? webRelativeUrl : fileOldUrl);
				if (filesNotExportedYet.ContainsKey(key2))
				{
					ULS.SendTraceTag(894145u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet after exception FileNotFound.", webRelativeUrl);
					filesNotExportedYet.Remove(webRelativeUrl);
				}
				skipVerifyExported = true;
			}
			else
			{
				if (!(ex is SPException))
				{
					if (ex is PathTooLongException)
					{
						ULS.SendTraceTag(2232526u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString() + ", outputFileFullName=" + outputFileFullName);
						string strMessage = string.Format(web.UICulture, SPResource.GetString("SitePackaging_FileNameTooLong2"), new object[1] { outputFileRelativeName });
						throw new SPException(strMessage);
					}
					string strMessage2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorExportingFileToStagingArea"), new object[1] { webRelativeUrl });
					ULS.SendTraceTag(894147u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, ex.ToString() + ", outputFileRelativeName=" + outputFileRelativeName);
					throw new SPException(strMessage2);
				}
				ULS.SendTraceTag(894146u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Copy File Into Staging Area Failed:", ex.ToString());
				filesNotExportedYet.Remove(webRelativeUrl);
				skipVerifyExported = true;
			}
		}
		retVal = false;
		SecurityContext.RunAsProcess(delegate
		{
			if (!skipVerifyExported)
			{
				Verify.IsTrueTag(894148u, ULSCat.msoulscat_WSS_SolutionExporter, File.Exists(outputFileFullName), "The file at URL '{0}' was not properly exported to '{1}'. No exception was thrown yet the file does not exist.", webRelativeUrl, outputFileFullName);
				retVal = true;
			}
		});
		return retVal;
	}

	private void RemoveFileFromList(bool nonViewWebPartWasFound, string fileOldUrl, string webRelativeUrl, string outputFileRelativeName)
	{
		if (nonViewWebPartWasFound)
		{
			ULS.SendTraceTag(894149u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Did not remove file '{0}' from this.filesNotExportedYet after exporting it to path '{1}' becuase it contained at least one non-view web part.", webRelativeUrl, outputFileRelativeName);
		}
		else if (!string.IsNullOrEmpty(fileOldUrl))
		{
			ULS.SendTraceTag(894150u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet after exporting it to path '{1}'.", webRelativeUrl, outputFileRelativeName);
			filesNotExportedYet.Remove(fileOldUrl);
		}
		else
		{
			ULS.SendTraceTag(894151u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Removing file '{0}' from this.filesNotExportedYet after exporting it to path '{1}'.", webRelativeUrl, outputFileRelativeName);
			filesNotExportedYet.Remove(webRelativeUrl);
		}
	}

	private void CopyPhysicalFile(bool excludePhysicalFile, string outputFileRelativeName, string outputFileFullName, SPFile sourceFile)
	{
		if (excludePhysicalFile)
		{
			return;
		}
		EnsureDirectoryExistsForFile(outputFileRelativeName);
		Stream sourceFileStream = null;
		try
		{
			sourceFileStream = sourceFile.OpenBinaryStream();
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				sourceFileStream = sourceFile.OpenBinaryStream();
			});
		}
		using (sourceFileStream)
		{
			Stream outputFileStream = null;
			try
			{
				outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
			}
			catch (UnauthorizedAccessException)
			{
				SecurityContext.RunAsProcess(delegate
				{
					outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
				});
			}
			using (outputFileStream)
			{
				long num = sourceFileStream.Length;
				byte[] buffer = new byte[Math.Min(num, 1048576L)];
				while (num > 0)
				{
					int num2 = (int)Math.Min(num, 1048576L);
					sourceFileStream.Read(buffer, 0, num2);
					outputFileStream.Write(buffer, 0, num2);
					num -= num2;
				}
				outputFileStream.Flush();
			}
		}
	}

	private void WriteSearchSettingsFile(string outputFileRelativeName, string searchSettings)
	{
		Verify.NotEmptyTag(1974745u, ULSCat.msoulscat_WSS_SolutionExporter, outputFileRelativeName, "At this point, the outputFileRelativeName should not be null or empty.");
		EnsureDirectoryExistsForFile(outputFileRelativeName);
		string outputFileFullName = stagingArea.ConvertRelativePathToFullPath(outputFileRelativeName);
		FileStream outputFileStream = null;
		try
		{
			outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				outputFileStream = new FileStream(outputFileFullName, FileMode.CreateNew, FileAccess.Write, FileShare.None);
			});
		}
		using (outputFileStream)
		{
			byte[] bytes = new UTF8Encoding().GetBytes(searchSettings);
			outputFileStream.Write(bytes, 0, bytes.Length);
			outputFileStream.Flush();
		}
	}

	private SPFile GetSourceFile(SPWeb tempWeb, SPResourcePath fileOldPath, string webRelativeUrl)
	{
		SPFile sPFile = null;
		if (!SPResourcePath.IsNullOrEmpty(fileOldPath))
		{
			return tempWeb.GetFile(fileOldPath);
		}
		return tempWeb.GetFile(SPResourcePath.FromDecodedUrl(webRelativeUrl));
	}

	private string GenerateCabinetFileFromStagingArea(string solutionFileName)
	{
		Verify.ArgumentNotEmptyTag(894152u, ULSCat.msoulscat_WSS_SolutionExporter, solutionFileName, "solutionFileName");
		CabinetInfo cabinetInfo = new CabinetInfo(solutionFileName);
		cabinetInfo.CompressDirectory(stagingArea.FullPath, includeSubdirectories: true, CabinetCompressionLevel.MsZip, null);
		Verify.IsTrueTag(894153u, ULSCat.msoulscat_WSS_SolutionExporter, File.Exists(solutionFileName), "The file '{0}' was not properly created by the CabinetInfo.CompressDirectory method. No exception was thrown yet the file does not exist.", solutionFileName);
		return solutionFileName;
	}

	public static string PathCombine(string path1, string path2)
	{
		Verify.ArgumentNotEmptyTag(894154u, ULSCat.msoulscat_WSS_SolutionExporter, path1, "path1");
		Verify.ArgumentNotEmptyTag(894155u, ULSCat.msoulscat_WSS_SolutionExporter, path2, "path2");
		if (path2.StartsWith("\\", StringComparison.Ordinal))
		{
			path2 = path2.Substring(1);
		}
		return Path.Combine(path1, path2);
	}

	private static string GetWebRelativeUrl(string webUrl, string itemUrl)
	{
		return GetWebRelativeUrl(webUrl, itemUrl, isThrow: true);
	}

	internal static bool IsGeneratedBySaveAsTemplate(SPFeaturePropertyCollection props)
	{
		if (props == null || props.Count <= 0)
		{
			return false;
		}
		SPFeatureProperty sPFeatureProperty = props["GeneratedBySaveAsTemplate"];
		if (sPFeatureProperty == null)
		{
			return false;
		}
		if (sPFeatureProperty.Name == "GeneratedBySaveAsTemplate" && sPFeatureProperty.Value == "1")
		{
			return true;
		}
		return false;
	}

	private static string GetWebRelativeUrl(string webUrl, string itemUrl, bool isThrow)
	{
		Verify.ArgumentNotEmptyTag(894156u, ULSCat.msoulscat_WSS_SolutionExporter, webUrl, "webUrl");
		Verify.ArgumentNotEmptyTag(894157u, ULSCat.msoulscat_WSS_SolutionExporter, itemUrl, "itemUrl");
		string text = null;
		int num = webUrl.IndexOf("//", StringComparison.Ordinal);
		if (num >= 0)
		{
			int num2 = webUrl.IndexOf("/", num + 2, StringComparison.Ordinal);
			text = ((num2 < 0) ? "/" : webUrl.Substring(num2));
		}
		else
		{
			if (!webUrl.StartsWith("/", StringComparison.Ordinal))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ErrorWebRelativeUrlIsInvalid"), new object[1] { webUrl });
				ULS.SendTraceTag(894158u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2);
				throw new SPException(text2);
			}
			text = webUrl;
		}
		Verify.NotEmptyTag(894159u, ULSCat.msoulscat_WSS_SolutionExporter, text, "serverRelativeWebUrl can't be null here");
		string text3 = null;
		num = itemUrl.IndexOf("//", StringComparison.Ordinal);
		if (num >= 0)
		{
			int num3 = itemUrl.IndexOf("/", num + 2, StringComparison.Ordinal);
			if (num3 < 0)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ErrorCannotFindItem"), new object[2] { itemUrl, webUrl });
				ULS.SendTraceTag(894160u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text4);
				if (!isThrow)
				{
					return itemUrl;
				}
				throw new SPException(text4);
			}
			text3 = itemUrl.Substring(num3);
		}
		else
		{
			if (!itemUrl.StartsWith("/", StringComparison.Ordinal))
			{
				return itemUrl;
			}
			text3 = itemUrl;
		}
		Verify.NotEmptyTag(894161u, ULSCat.msoulscat_WSS_SolutionExporter, text3, "serverRelativeItemUrl can't be null here");
		Verify.IsTrueTag(894162u, ULSCat.msoulscat_WSS_SolutionExporter, text.StartsWith("/", StringComparison.OrdinalIgnoreCase), "serverRelativeWebUrl is invalid - it must start with a slash.");
		Verify.IsTrueTag(894163u, ULSCat.msoulscat_WSS_SolutionExporter, text3.StartsWith("/", StringComparison.OrdinalIgnoreCase), "serverRelativeItemUrl is invalid - it must start with a slash.");
		if (!text3.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(894164u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetWebRelativeUrl('{0}', '{1}') returned null because the specified itemUrl does not exist within the specified webUrl.", webUrl, itemUrl);
			return null;
		}
		string text5 = text3.Substring(text.Length);
		ULS.SendTraceTag(894165u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "GetWebRelativeUrl('{0}', '{1}') returned '{2}'", webUrl, itemUrl, text5);
		return text5;
	}

	private static string GetPartialRelativeUrl(string removeUrl, string fullUrl)
	{
		string empty = string.Empty;
		Verify.NotEmptyTag(894166u, ULSCat.msoulscat_WSS_SolutionExporter, removeUrl, "removeUrl can't be null here");
		Verify.NotEmptyTag(894167u, ULSCat.msoulscat_WSS_SolutionExporter, fullUrl, "fullUrl can't be null here");
		if (removeUrl.Equals("/", StringComparison.OrdinalIgnoreCase))
		{
			return fullUrl.Substring(1);
		}
		if (fullUrl.IndexOf(removeUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return null;
		}
		empty = fullUrl.Substring(removeUrl.Length + 1);
		if (empty.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			empty = empty.Substring(1);
		}
		return empty;
	}

	private static string ConvertWebRelativeUrlToRelativePath(string webRelativeUrl)
	{
		Verify.ArgumentNotNullTag(894168u, ULSCat.msoulscat_WSS_SolutionExporter, webRelativeUrl, "webRelativeUrl");
		return webRelativeUrl.Replace('/', '\\');
	}

	private static string GetListRelativeViewUrl(SPView view)
	{
		Verify.ArgumentNotNullTag(894169u, ULSCat.msoulscat_WSS_SolutionExporter, view, "view");
		string url = view.Url;
		string url2 = view.ParentList.RootFolder.Url;
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		if (url.StartsWith(url2, StringComparison.Ordinal))
		{
			return url.Substring(url2.Length + 1);
		}
		return null;
	}

	private static string ConvertWebRelativeUrlToPartitionedRelativePath(string webRelativeUrl, string partitionName)
	{
		Verify.ArgumentNotEmptyTag(894170u, ULSCat.msoulscat_WSS_SolutionExporter, webRelativeUrl, "webRelativeUrl");
		Verify.ArgumentNotEmptyTag(894171u, ULSCat.msoulscat_WSS_SolutionExporter, partitionName, "partitionName");
		string path = ConvertWebRelativeUrlToRelativePath(webRelativeUrl);
		return PathCombine(partitionName, path);
	}

	private static void WriteXmlToWriter(XmlWriter output, string xml)
	{
		WriteXmlToWriter(output, xml, skipDocumentElement: false, addCdata: false);
	}

	private static void WriteXmlToWriter(XmlWriter output, string xml, bool skipDocumentElement, bool addCdata)
	{
		Verify.ArgumentNotEmptyTag(894172u, ULSCat.msoulscat_WSS_SolutionExporter, xml, "xml");
		Verify.ArgumentNotNullTag(894173u, ULSCat.msoulscat_WSS_SolutionExporter, output, "output");
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlReaderSettings settings = new XmlReaderSettings();
		XmlReader xmlReader = XmlReader.Create(xmlTextReader, settings);
		Verify.NotNullTag(894174u, ULSCat.msoulscat_WSS_SolutionExporter, xmlReader, "XmlReader.Create() returned null whenit should have thrown an exception");
		bool flag = false;
		int num = 0;
		while (xmlReader.Read())
		{
			if (addCdata)
			{
				xmlReader.MoveToContent();
				output.WriteCData(xmlReader.ReadOuterXml());
				break;
			}
			switch (xmlReader.NodeType)
			{
			case XmlNodeType.Element:
				if (skipDocumentElement && !flag)
				{
					flag = true;
					break;
				}
				if (!xmlReader.IsEmptyElement)
				{
					num++;
				}
				if (string.IsNullOrEmpty(xmlReader.NamespaceURI))
				{
					output.WriteStartElement(xmlReader.Name);
				}
				else
				{
					output.WriteStartElement(xmlReader.Prefix, xmlReader.LocalName, xmlReader.NamespaceURI);
				}
				try
				{
					output.WriteAttributes(xmlReader, defattr: false);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5326166u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, "Error writing out Attributes, exception = " + ex.ToString());
					throw;
				}
				if (xmlReader.IsEmptyElement)
				{
					output.WriteEndElement();
				}
				break;
			case XmlNodeType.EndElement:
				if (!skipDocumentElement || num != 0)
				{
					num--;
					if (num < 0)
					{
						ULS.SendTraceTag(17649875u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.High, "Error close out XMLWriter, xml is" + xml);
					}
					else
					{
						output.WriteEndElement();
					}
				}
				break;
			case XmlNodeType.Text:
				output.WriteValue(xmlReader.Value);
				break;
			case XmlNodeType.CDATA:
				output.WriteCData(xmlReader.Value);
				break;
			case XmlNodeType.Comment:
				output.WriteComment(xmlReader.Value);
				break;
			default:
			{
				string text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("SitePackaging_ErrorUnknownNodeTypeEncountered"), new object[1] { xmlReader.NodeType });
				ULS.SendTraceTag(894175u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text);
				throw new SPException(text);
			}
			case XmlNodeType.Whitespace:
			case XmlNodeType.XmlDeclaration:
				break;
			}
		}
		xmlReader.Close();
		xmlReader = null;
		xmlTextReader.Close();
		xmlTextReader = null;
	}

	private static bool ArrayContainsValue(string[] array, string value, StringComparison stringComparison)
	{
		foreach (string strA in array)
		{
			if (string.Compare(strA, value, stringComparison) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private void GenerateEmptyFeatureResxFile(string partitionName)
	{
		Verify.ArgumentNotEmptyTag(894176u, ULSCat.msoulscat_WSS_SolutionExporter, partitionName, "partitionName");
		string relativePath = ConvertWebRelativeUrlToPartitionedRelativePath("resources", partitionName);
		string resourcesDirectoryFullPath = stagingArea.ConvertRelativePathToFullPath(relativePath);
		string path = string.Format(CultureInfo.InvariantCulture, "resources.{0}.resx", new object[1] { web.UICulture.Name });
		string resourcesFileFullPath = PathCombine(resourcesDirectoryFullPath, path);
		SecurityContext.RunAsProcess(delegate
		{
			if (!Directory.Exists(resourcesDirectoryFullPath))
			{
				try
				{
					Directory.CreateDirectory(resourcesDirectoryFullPath);
				}
				catch (Exception ex3)
				{
					string text2 = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorCreatingFeatureResourcesFile"), new object[1] { partitionName });
					ULS.SendTraceTag(894177u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text2 + ", exception = " + ex3.ToString());
					throw new SPException(text2);
				}
			}
		});
		try
		{
			using (File.Create(resourcesFileFullPath))
			{
			}
		}
		catch (UnauthorizedAccessException)
		{
			SecurityContext.RunAsProcess(delegate
			{
				using (File.Create(resourcesFileFullPath))
				{
				}
			});
		}
		catch (Exception ex2)
		{
			string text = string.Format(web.UICulture, SPResource.GetString("SitePackaging_ErrorCreatingFeatureResourcesFile"), new object[1] { partitionName });
			ULS.SendTraceTag(894178u, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Monitorable, text + ", exception = " + ex2.ToString());
			throw new SPException(text);
		}
	}

	private static bool ShouldAlwaysIncludeContentForList(SPList list)
	{
		if (list == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2885663u, ULSCat.msoulscat_WSS_SolutionExporter, "list", typeof(ArgumentNullException));
		}
		if (0 != (list.Flags & 0x1000000000L))
		{
			return true;
		}
		string value = "/" + "SitePages";
		if (list.TemplateFeatureId.Equals(FeatureIds.WebPageLibrary) && list.BaseTemplate == SPListTemplateType.WebPageLibrary && (list.RootFolderUrl.EndsWith(value, StringComparison.OrdinalIgnoreCase) || list.RootFolderUrl.Equals("SitePages", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}
}
