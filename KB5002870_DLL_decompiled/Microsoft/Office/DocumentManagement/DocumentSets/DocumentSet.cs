using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.VideoSets;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[ClientCallableType(ServerTypeId = "E32A87F7-B866-407D-971D-027ED940D50F", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class DocumentSet
{
	private const uint s_MAXITEMSTOSYNC = 10u;

	private const int BYTES_PER_MB = 1048576;

	private const int BYTES_PER_GB = 1073741824;

	private const long MAXPACKAGESIZE = 2147483648L;

	private const long MAXSPOPACKAGESIZE = 52428800L;

	private const string strFolderProp_LastModifiedSFs = "LastModifiedSFs";

	private const string strFolderProp_LastModifiedACTs = "LastModifiedACTs";

	private const string strFolderProp_LastModifiedDDs = "LastModifiedDDs";

	private const string OfficialFileLinkOverlay = "linkoverlay.gif";

	private const string LgOfficialFileLinkOverlay = "lg_linkoverlay.png";

	internal const string LinkStub = "linkstub.aspx";

	internal const string strDocSetProp_LastRefresh = "docset_LastRefresh";

	internal const string strDocSetProp_SkipProvision = "docset_SkipProvision";

	internal const string strDocSetProp_ProgId = "HTML_x0020_File_x0020_Type";

	private const string strRootFolderProp_EventReceiversProvisioned = "EventReceiversProvisioned";

	private const string relationship_DocSet_Properties = "http://microsoft.com/docset/MainProperties";

	private const string relationship_DocSet_File = "http://microsoft.com/docset/File";

	private const string relationship_DocSet_Folder = "http://microsoft.com/docset/Folder";

	private const string relationship_DocSet_FileNameMapping = "http://microsoft.com/docset/FileNameMapping";

	private const string relationship_DocSet_File_Properties = "http://microsoft.com/docset/FileProperties";

	internal const string KeepDocIdForItems = "_dlc_KeepDocIdForItems";

	private const string nsShadowLink = "http://schemas.microsoft.com/office/documentsets/shadowlink";

	private const string nsShadowBackLink = "http://schemas.microsoft.com/office/documentsets/shadowbacklink";

	private const string attrShadowID = "ShadowID";

	private const string attrDocSetID = "DocSetID";

	private SPFolder m_folder;

	private SPListItem m_item;

	private DocumentSetVersionCollection m_snapshotCollection;

	private DocumentSetTemplate m_docsetTemplate;

	private static Guid s_guidUseSPResourcePath = new Guid("{EA5F2741-B709-4FC1-B659-A96BBD56E0F0}");

	private static Guid AvoidUnnecessaryUpdatesKillSwitch = new Guid("{DD6229A4-E25B-4BF6-A6D2-DF6C79E42484}");

	private static Guid UseStreamWriterKillSwitch = new Guid("90D0F941-034C-46CB-AAF9-A8F1552E27CC");

	internal static string ProgressHtml = "<span id=\"lroProgressText\"></span><br /><br />";

	private static string[] _charsDecoded = new string[4] { "[", "]", "^", "`" };

	private static string[] _charsEncoded = new string[4] { "%5B", "%5D", "%5E", "%60" };

	private static string[] _charsOverDecoded = new string[1] { "'" };

	private static string[] _charsOverEncoded = new string[1] { "%27" };

	internal static SPResourcePath LinkStubPath => SPResourcePath.FromDecodedUrl("linkstub.aspx");

	public SPFolder Folder => m_folder;

	public SPListItem Item
	{
		get
		{
			if (m_item == null)
			{
				m_item = m_folder.Item;
			}
			return m_item;
		}
	}

	public SPList ParentList => Item.ParentList;

	public SPFolder ParentFolder => m_folder.ParentFolder;

	public SPContentType ContentType => Item.ContentType;

	public DocumentSetTemplate ContentTypeTemplate
	{
		get
		{
			if (m_docsetTemplate == null)
			{
				m_docsetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(ContentType);
			}
			return m_docsetTemplate;
		}
	}

	public virtual string WelcomePageUrl => GetWelcomePageUrl();

	public DocumentSetVersionCollection VersionCollection
	{
		get
		{
			if (m_snapshotCollection == null)
			{
				m_snapshotCollection = new DocumentSetVersionCollection(m_folder);
			}
			return m_snapshotCollection;
		}
	}

	[PoundPercentUnsafe("Use SubmissionServerRelativePath instead", "3b0737ac-5940-48ea-98bb-3bbee0e349a1")]
	internal string SubmissionServerRelativeUrl => Folder.ServerRelativeUrl + ".zip";

	[SuppressPoundPercentUnsafeRef(new string[] { "3b0737ac-5940-48ea-98bb-3bbee0e349a1" })]
	internal SPResourcePath SubmissionServerRelativePath => SPResourcePath.FromDecodedUrl(SubmissionServerRelativeUrl);

	[SuppressPoundPercentUnsafeRef(new string[] { "3b0737ac-5940-48ea-98bb-3bbee0e349a1" })]
	private SPResourcePath SubmissionPath
	{
		get
		{
			string text = SPUrlUtility.CombineUrl(Folder.ParentWeb.Url, SubmissionServerRelativeUrl);
			return SPResourcePath.FromDecodedUrl(text);
		}
	}

	private static bool ShouldUseStreamWriterKillSwitch()
	{
		return !SPKillSwitch.IsActivated(UseStreamWriterKillSwitch, "0/31/2018", "UseStreamWriterKillSwitch");
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static DocumentSet GetDocumentSet([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFolder folder)
	{
		return new DocumentSet(folder);
	}

	internal static DocumentSet GetDocumentSet(SPFolder folder, SPListItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		DocumentSet documentSet = null;
		if (item != null)
		{
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.VideoSet))
			{
				return VideoSet.GetVideoSet(folder, item);
			}
		}
		return new DocumentSet(folder, item);
	}

	protected DocumentSet(SPFolder folder)
	{
		m_folder = folder;
	}

	protected DocumentSet(SPFolder folder, SPListItem item)
	{
		m_folder = folder;
		m_item = item;
	}

	internal string GetWelcomePageUrl(string rootFolderUrl = null)
	{
		SPResourcePath rootFolderPath = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.GetWelcomePageUrlKillSwitch")) ? SPResourcePath.FromLegacyUrl(rootFolderUrl) : SPResourcePath.FromDecodedUrl(rootFolderUrl));
		SPResourcePath path = null;
		GetWelcomePagePath(rootFolderPath, out path, out var queryParam);
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.GetWelcomePageUrlKillSwitch"))
		{
			return SPHttpUtility.UrlPathEncode(path.DecodedUrl, false) + queryParam;
		}
		return path.DecodedUrl + queryParam;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	internal void GetWelcomePagePath(SPResourcePath rootFolderPath, out SPResourcePath path, out string queryParam)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath val = ((rootFolderPath == (SPResourcePath)null) ? Folder.ServerRelativePath : rootFolderPath);
		SPResourcePath welcomePagePath = DocumentSetTemplate.GetWelcomePagePath(Item.ContentTypeId);
		SPResourcePath path2 = ContentType.ResourceFolder.Path;
		StringBuilder stringBuilder = new StringBuilder(ParentList.ParentWeb.Url);
		if (stringBuilder[stringBuilder.Length - 1] != '/')
		{
			stringBuilder.Append("/");
		}
		string text = stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { path2.DecodedUrl, welcomePagePath.DecodedUrl }).ToString();
		queryParam = string.Format(CultureInfo.InvariantCulture, "?ID={0}&FolderCTID={1}&List={2}&RootFolder={3}&RecSrc={4}", ((SPItem)Item).ID, ((object)Item.ContentTypeId/*cast due to .constrained prefix*/).ToString(), ParentList.ID.ToString(), SPHttpUtility.UrlKeyValueEncode(val.DecodedUrl), SPHttpUtility.UrlKeyValueEncode(Folder.ServerRelativeUrl)).ToString();
		path = SPResourcePath.FromDecodedUrl(text);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal static bool ProvisionListForDocSet(SPList list, DocumentSetTemplate docSetTemplate)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeCollection contentTypes = list.ContentTypes;
		SPFolder rootFolder = list.RootFolder;
		AllowedContentTypeCollection allowedContentTypes = docSetTemplate.AllowedContentTypes;
		bool flag = true;
		try
		{
			string text = (string)rootFolder.Properties["LastModifiedACTs_" + ((object)docSetTemplate.m_ct.Id/*cast due to .constrained prefix*/).ToString()];
			if (!string.IsNullOrEmpty(text))
			{
				DateTime dateTime = DateTime.Parse(text, CultureInfo.InvariantCulture);
				if (allowedContentTypes.LastModified < dateTime)
				{
					flag = false;
				}
			}
		}
		catch (FormatException)
		{
			flag = true;
		}
		if (flag)
		{
			try
			{
				List<SPContentType> list2 = null;
				bool flag2 = false;
				foreach (SPContentTypeId item in allowedContentTypes)
				{
					bool flag3 = false;
					foreach (SPContentType item2 in (SPBaseCollection)contentTypes)
					{
						SPContentType val2 = item2;
						SPContentTypeId id = val2.Id;
						if (((SPContentTypeId)(ref id)).Parent == item)
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						if (list2 == null)
						{
							list2 = new List<SPContentType>(rootFolder.ContentTypeOrder);
						}
						SPContentType val3 = list.ParentWeb.AvailableContentTypes[item];
						contentTypes.Add(val3);
						flag2 = true;
					}
				}
				if (flag2)
				{
					list = list.ParentWeb.Lists[list.ID];
					rootFolder = list.RootFolder;
					rootFolder.UniqueContentTypeOrder = list2;
					rootFolder.Update();
					list = list.ParentWeb.Lists[list.ID];
				}
				rootFolder.Properties["LastModifiedACTs_" + ((object)docSetTemplate.m_ct.Id/*cast due to .constrained prefix*/).ToString()] = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(964126310u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionListForDocSet ProvisionAllowedContentTypes for list {0} ({1}): throws exception: {2}. Stacktrace: {3}.", list.RootFolder.Url, list.ID.ToString(), ex2.Message, ex2.StackTrace);
				throw;
			}
		}
		flag |= ProvisionEventReceivers(list);
		flag |= ProvisionSharedFields(list, docSetTemplate);
		if (flag)
		{
			rootFolder.Update();
		}
		return flag;
	}

	internal bool NeedsRefresh()
	{
		AllowedContentTypeCollection allowedContentTypes = ContentTypeTemplate.AllowedContentTypes;
		bool result = true;
		try
		{
			string text = (string)Item.Properties["docset_LastRefresh"];
			if (!string.IsNullOrEmpty(text))
			{
				DateTime dateTime = DateTime.Parse(text, CultureInfo.InvariantCulture);
				if (allowedContentTypes.LastModified < dateTime)
				{
					result = false;
				}
			}
		}
		catch (FormatException)
		{
			result = true;
		}
		return result;
	}

	internal void RefreshInstance()
	{
		Provision(bProvisionDefaultContent: false, null);
	}

	internal static void ProvisionCTEventReceivers(SPContentType contentType)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (contentType == null)
			{
				return;
			}
			bool flag = false;
			SPEventReceiverDefinition val = null;
			SPEventReceiverDefinition val2 = null;
			SPEventReceiverDefinitionCollection eventReceivers = contentType.EventReceivers;
			while (eventReceivers == null)
			{
				if (contentType.Parent != null)
				{
					contentType = contentType.Parent;
					eventReceivers = contentType.EventReceivers;
					continue;
				}
				return;
			}
			SPWeb parentWeb = contentType.ParentWeb;
			contentType = parentWeb.ContentTypes[contentType.Id];
			val = CommonUtility.GetEventHandler(contentType.EventReceivers, "DocumentSet ItemUpdated", (SPEventReceiverType)10002);
			val2 = CommonUtility.GetEventHandler(contentType.EventReceivers, "DocumentSet ItemAdded", (SPEventReceiverType)10001);
			if (val == null)
			{
				CommonUtility.AddEventHandler(contentType, "DocumentSet ItemUpdated", typeof(DocumentSetEventReceiver), (SPEventReceiverType)10002, 100, (SPEventReceiverSynchronization)1);
				flag = true;
			}
			if (val2 == null)
			{
				CommonUtility.AddEventHandler(contentType, "DocumentSet ItemAdded", typeof(DocumentSetItemsEventReceiver), (SPEventReceiverType)10001, 100, (SPEventReceiverSynchronization)1);
				flag = true;
			}
			if (flag)
			{
				contentType.UpdateIncludingSealedAndReadOnly(true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2103203u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionCTEventReceivers ProvisionEventReceivers for ct {0} ({1}): throws exception: {2}. Stacktrace: {3}.", contentType.Name, ((object)contentType.Id/*cast due to .constrained prefix*/).ToString(), ex.Message, ex.StackTrace);
			throw;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal static bool ProvisionEventReceivers(SPList list)
	{
		bool flag = true;
		try
		{
			string value = (string)list.RootFolder.Properties["EventReceiversProvisioned"];
			if (!string.IsNullOrEmpty(value))
			{
				bool flag2 = bool.Parse(value);
				flag = !flag2;
			}
			SPEventReceiverDefinition eventHandler = CommonUtility.GetEventHandler(list.EventReceivers, "DocSetItemsEventReceiver ItemAdding", (SPEventReceiverType)1);
			if (eventHandler != null)
			{
				flag = false;
			}
		}
		catch (FormatException)
		{
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(845379939u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionEventReceivers for list {0} ({1}): start", list.RootFolder.Url, list.ID.ToString());
			try
			{
				bool flag3 = false;
				SPList list2 = null;
				if (EcmCommonUrls.TryGetList(list.ParentWeb, EcmCommonUrls.Id.DropOffZone, out list2) && list2 != null && list2.ID == list.ID)
				{
					flag3 = true;
				}
				if (!flag3)
				{
					CommonUtility.AddEventHandler(list, "DocSetItemsEventReceiver ItemAdding", typeof(DocumentSetItemsEventReceiver), (SPEventReceiverType)1, 100);
					CommonUtility.AddEventHandler(list, "DocSetItemsEventReceiver ItemUpdating", typeof(DocumentSetItemsEventReceiver), (SPEventReceiverType)2, 100);
				}
				list.RootFolder.Properties["EventReceiversProvisioned"] = bool.TrueString;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(845379940u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionEventReceivers for list {0} ({1}): throws exception: {2}. Stacktrace: {3}.", list.RootFolder.Url, list.ID.ToString(), ex2.Message, ex2.StackTrace);
				throw;
			}
			ULS.SendTraceTag(845379941u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionEventReceivers for list {0} ({1}): end", list.RootFolder.Url, list.ID.ToString());
		}
		return flag;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal static bool ProvisionSharedFields(SPList list, DocumentSetTemplate docSetTemplate)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		SharedFieldCollection sharedFields = docSetTemplate.SharedFields;
		bool flag = true;
		try
		{
			string text = (string)list.RootFolder.Properties["LastModifiedSFs_" + ((object)docSetTemplate.m_ct.Id/*cast due to .constrained prefix*/).ToString()];
			if (!string.IsNullOrEmpty(text))
			{
				DateTime dateTime = DateTime.Parse(text, CultureInfo.InvariantCulture);
				if (sharedFields.LastModified < dateTime)
				{
					flag = false;
				}
			}
		}
		catch (FormatException)
		{
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(845379942u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionSharedFields for list {0} ({1}): start", list.RootFolder.Url, list.ID.ToString());
			try
			{
				SPContentTypeCollection contentTypes = list.ContentTypes;
				AllowedContentTypeCollection allowedContentTypes = docSetTemplate.AllowedContentTypes;
				foreach (SPContentTypeId item in allowedContentTypes)
				{
					SPContentType val2 = null;
					foreach (SPContentType item2 in (SPBaseCollection)contentTypes)
					{
						SPContentType val3 = item2;
						SPContentTypeId id = val3.Id;
						if (((SPContentTypeId)(ref id)).Parent == item)
						{
							val2 = val3;
							break;
						}
					}
					if (val2 != null)
					{
						bool flag2 = false;
						foreach (SPField item3 in sharedFields)
						{
							SPField val4 = item3;
							SPFieldLink val5 = null;
							try
							{
								val5 = val2.FieldLinks[val4.Id];
							}
							catch
							{
								val5 = null;
							}
							if (val5 == null)
							{
								val5 = new SPFieldLink(val4);
								val2.FieldLinks.Add(val5);
								flag2 = true;
								val5 = val2.FieldLinks[val4.Id];
							}
							if (!val5.ReadOnly && !val5.ShowInDisplayForm)
							{
								val5.ShowInDisplayForm = true;
								flag2 = true;
							}
						}
						if (!flag2)
						{
							continue;
						}
						bool readOnly = val2.ReadOnly;
						try
						{
							if (readOnly)
							{
								val2.ReadOnly = false;
							}
							val2.Update(false);
						}
						finally
						{
							if (readOnly)
							{
								val2.ReadOnly = true;
								val2.Update(false);
							}
						}
						ULS.SendTraceTag(845379943u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionSharedFields for list {0} ({1}): content type ({2}) update", list.RootFolder.Url, list.ID.ToString(), val2.Name);
					}
					else
					{
						ULS.SendTraceTag(845379944u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionSharedFields for list {0} ({1}): expected content type ({2}) not found on the list", list.RootFolder.Url, list.ID.ToString(), ((object)item/*cast due to .constrained prefix*/).ToString());
					}
				}
				list.RootFolder.Properties["LastModifiedSFs_" + ((object)docSetTemplate.m_ct.Id/*cast due to .constrained prefix*/).ToString()] = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(845379945u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionSharedFields for list {0} ({1}): throws exception: {2}. Stacktrace: {3}.", list.RootFolder.Url, list.ID.ToString(), ex2.Message, ex2.StackTrace);
				throw;
			}
			ULS.SendTraceTag(845379946u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionSharedFields for list {0} ({1}): end", list.RootFolder.Url, list.ID.ToString());
		}
		return flag;
	}

	internal static void UpdateProgressText(SPLongOperationState state, string statusText)
	{
		string status = "<script>\r\n                                    lroMarkerSpan = document.getElementById('lroProgressText');\r\n                                    if (lroMarkerSpan != null)\r\n                                    {\r\n                                        lroProgressSpan = lroMarkerSpan.parentNode;\r\n                                        if (lroProgressSpan != null)\r\n                                        {\r\n                                            lroProgressSpan.innerHTML = '" + SPEncode.ScriptEncode(ProgressHtml + statusText) + "';\r\n                                        }\r\n                                    }\r\n                        </script>";
		state.Status = status;
	}

	internal static bool ShouldSkipWorkItemTimerJob(SPWeb web, int timeToWaitInMinutes)
	{
		bool result = false;
		if (web != null)
		{
			TimeSpan timeSpan = DateTime.UtcNow - web.Created;
			result = !web.Provisioned || timeSpan.TotalMinutes < (double)timeToWaitInMinutes;
		}
		return result;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "37849ab3-cb4c-41d7-9972-fc8caa3318bf", "d874fd62-9113-478a-8779-38c4cd6387de", "22043be5-0b23-42c4-9b61-1f72e3ee76d0", "54f8f5ef-a689-4fe9-a51c-15d08dab5377" })]
	private void ProvisionDefaultDocuments(SPLongOperationState longOperationState)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Invalid comparison between Unknown and I4
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Expected O, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("DocumentSet: ProvisionDefaultDocuments", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			ULS.SendTraceTag(845379947u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionDefaultDocuments for docset {0}: start", m_folder.Url);
			try
			{
				DefaultDocumentCollection defaultDocuments = ContentTypeTemplate.DefaultDocuments;
				SharedFieldCollection sharedFields = ContentTypeTemplate.SharedFields;
				SPListItem item = Item;
				bool addSetName = defaultDocuments.AddSetName;
				SPFolder resourceFolder = ContentType.ResourceFolder;
				int num = 0;
				foreach (DefaultDocument item3 in defaultDocuments)
				{
					SPMonitoredScope val2 = new SPMonitoredScope("DocumentSet: ProvisionDocument - " + item3.Name, 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
					try
					{
						num++;
						ULS.SendTraceTag(845379948u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionDefaultDocuments for docset {0}: provision doc {1}", m_folder.Url, item3.Name);
						SPFile val3 = null;
						try
						{
							val3 = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "ContentIterator.ProvisionDefaultDocuments")) ? ContentIterator.GetFileInFolder(resourceFolder, item3.Name) : ContentIterator.GetFileInFolder(resourceFolder, item3.DocumentPath));
						}
						catch (ArgumentOutOfRangeException innerException)
						{
							throw new ArgumentOutOfRangeException(string.Format(CultureInfo.CurrentUICulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetDefaultContentFileNotFound, CultureInfo.CurrentUICulture), new object[1] { item3.Name }), innerException);
						}
						catch
						{
							throw;
						}
						string text = (addSetName ? (Folder.Name + " - ") : string.Empty) + item3.Name;
						string statusText = string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetCreateProgress_ProvisioningFile, CultureInfo.CurrentUICulture), new object[3]
						{
							text,
							num.ToString(CultureInfo.InvariantCulture),
							defaultDocuments.Count
						});
						if (longOperationState != null)
						{
							UpdateProgressText(longOperationState, statusText);
						}
						string[] array = item3.FolderPath.DecodedUrl.Split('/');
						SPFolder val4 = m_folder;
						if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ProvisionDefaultDocumentsKillSwitchId"))
						{
							string[] array2 = array;
							foreach (string text2 in array2)
							{
								if (!string.IsNullOrEmpty(text2))
								{
									SPResourcePath val5 = SPResourcePath.FromDecodedUrl(text2);
									SPResourcePath path = val4.Path;
									SPResourcePath val6 = SPUrlUtility.CombineUrl(path, val5);
									SPFolder val7 = null;
									try
									{
										val7 = val4.SubFolders[val6];
									}
									catch (ArgumentException)
									{
										val7 = val4.SubFolders.Add(val5, new SPFolderCreationInformation());
										val7.Update();
									}
									val4 = val4.SubFolders[val6];
								}
							}
						}
						else
						{
							string[] array3 = array;
							foreach (string text3 in array3)
							{
								if (!string.IsNullOrEmpty(text3))
								{
									SPFolder val8 = null;
									try
									{
										val8 = val4.SubFolders[val4.Url + "/" + text3];
									}
									catch (ArgumentException)
									{
										val8 = val4.SubFolders.Add(text3);
										val8.Update();
									}
									val4 = val4.SubFolders[val4.Url + "/" + text3];
								}
							}
						}
						SPFile val9 = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ProvisionDefaultDocumentsKillSwitchId")) ? val4.Files.Add(text, val3.OpenBinary()) : val4.Files.Add(SPResourcePath.FromDecodedUrl(text), val3.OpenBinary(), new SPFileCollectionAddParameters()));
						if (val9 != null && (int)val9.CheckOutType != 2)
						{
							val9.CheckIn(string.Empty, (SPCheckinType)0);
						}
						SPListItem item2 = val9.Item;
						foreach (SPField item4 in sharedFields)
						{
							SPField field = item4;
							CopyFieldValue(item2, item, field);
						}
						item2[SPBuiltInFieldId.Title] = text;
						item2.Properties["_docset_NoMedatataSyncRequired"] = bool.TrueString;
						item2[SPBuiltInFieldId.ContentTypeId] = ParentList.ContentTypes.BestMatch(item3.ContentTypeId);
						item2.SystemUpdate();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(845379949u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionDefaultDocuments for docset {0}: throws exception: {1}. Stacktrace: {2}.", m_folder.Url, ex3.Message, ex3.StackTrace);
				throw;
			}
			ULS.SendTraceTag(845379950u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionDefaultDocuments for docset {0}: end", m_folder.Url);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void CopyFieldValue(SPListItem destinationItem, SPListItem sourceItem, SPField field)
	{
		SetFieldValue(destinationItem, sourceItem[field.Id], field);
	}

	internal static void SetFieldValue(SPListItem item, object fieldValue, SPField field)
	{
		if (CommonUtilities.IsTaxonomyField(field))
		{
			if (field is TaxonomyField taxonomyField)
			{
				if (fieldValue is TaxonomyFieldValue taxValue)
				{
					taxonomyField.SetFieldValue(item, taxValue);
				}
				else if (fieldValue is TaxonomyFieldValueCollection taxValueCollection)
				{
					taxonomyField.SetFieldValue(item, taxValueCollection);
				}
				else if (taxonomyField.IsKeyword)
				{
					item[((SPField)taxonomyField).Id] = fieldValue;
					item[taxonomyField.TextField] = fieldValue;
				}
				else
				{
					((SPItem)item)[((SPField)taxonomyField).InternalName] = ((SPField)taxonomyField).GetValidatedString(fieldValue);
					((SPItem)item)[((SPItem)item).Fields[taxonomyField.TextField].InternalName] = null;
				}
			}
		}
		else
		{
			item[field.Id] = fieldValue;
		}
	}

	internal static string GetUnescapedInternalName(string internalName)
	{
		Regex regex = new Regex("_x([A-Fa-f0-9]{4}|[A-Fa-f0-9]{8})_");
		MatchCollection matchCollection = regex.Matches(internalName);
		foreach (Match item in matchCollection)
		{
			if (item.Success)
			{
				try
				{
					string newValue = char.ConvertFromUtf32(int.Parse(item.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture));
					internalName = internalName.Replace(item.Groups[0].Value, newValue);
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
		}
		return internalName;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal void ProvisionAllowedContentTypes()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		if (ContentTypeTemplate == null)
		{
			ULS.SendTraceTag(9039880u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionAllowedContentTypes: content type template is null");
		}
		AllowedContentTypeCollection allowedContentTypes = ContentTypeTemplate.AllowedContentTypes;
		SPList parentList = ParentList;
		if (parentList == null || parentList.RootFolder == null)
		{
			ULS.SendTraceTag(9039881u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionAllowedContentTypes: list or root folder is null");
		}
		ULS.SendTraceTag(845379951u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionAllowedContentTypes for list {0} ({1}): start", parentList.RootFolder.Url, parentList.ID.ToString());
		try
		{
			SPContentTypeCollection contentTypes = parentList.ContentTypes;
			List<SPContentType> list = new List<SPContentType>();
			foreach (SPContentTypeId item in allowedContentTypes)
			{
				foreach (SPContentType item2 in (SPBaseCollection)contentTypes)
				{
					SPContentType val2 = item2;
					SPContentTypeId id = val2.Id;
					if (((SPContentTypeId)(ref id)).Parent == item)
					{
						list.Add(val2);
						break;
					}
				}
			}
			if (list.Count > 0)
			{
				m_folder.UniqueContentTypeOrder = list;
			}
			else
			{
				List<SPContentType> list2 = new List<SPContentType>(parentList.RootFolder.ContentTypeOrder);
				foreach (SPContentType item3 in list2)
				{
					SPContentTypeId id2 = item3.Id;
					if (!((SPContentTypeId)(ref id2)).IsChildOf(DlcContentTypeIds.DocumentSet))
					{
						list.Add(item3);
					}
				}
				if (list.Count > 0)
				{
					m_folder.UniqueContentTypeOrder = list;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(845379952u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ProvisionAllowedContentTypes for list {0} ({1}): throws exception: {2}. Stacktrace: {3}.", parentList.RootFolder.Url, parentList.ID.ToString(), ex.Message, ex.StackTrace);
			throw;
		}
		ULS.SendTraceTag(845379953u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet ProvisionAllowedContentTypes for list {0} ({1}): end", parentList.RootFolder.Url, parentList.ID.ToString());
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal void SyncMetadata()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (m_folder == null)
		{
			ULS.SendTraceTag(2372123u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet SyncMetadata failed because folder is null");
			return;
		}
		ULS.SendTraceTag(845379954u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet SyncMetadata for {0}: start", m_folder.Url);
		try
		{
			SharedFieldCollection sharedFields = ContentTypeTemplate.SharedFields;
			if (sharedFields.Count <= 0)
			{
				return;
			}
			SPQuery val2 = new SPQuery();
			val2.Query = ContentIterator.ItemEnumerationOrderByPath;
			val2.Folder = m_folder;
			val2.RowLimit = 12u;
			val2.ViewAttributes = "Scope=\"Recursive\"";
			SPListItemCollection items = ParentList.GetItems(val2);
			if ((long)((SPBaseCollection)items).Count < 10L)
			{
				SyncMetadataFromFolder(sharedFields, m_folder, items);
				return;
			}
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_001d: Expected O, but got Unknown
					SPWeb parentWeb = m_folder.ParentWeb;
					SPSite val3 = new SPSite(parentWeb.Site.ID);
					ULS.SendTraceTag(845379955u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet SyncMetadata for {0}: add work item", m_folder.Url);
					val3.AddWorkItem(Guid.Empty, DateTime.Now.ToUniversalTime(), DocumentSetMetadataSyncJobDefinition.DocumentSetMetadataSyncWorkItemGuid, parentWeb.ID, ParentList.ID, ((SPItem)Item).ID, false, Guid.Empty, Guid.Empty, ((SPMember)parentWeb.CurrentUser).ID, (byte[])null, m_folder.Url, Guid.Empty);
					val3.Close();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(845379956u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet SyncMetadata for {0} : throws exception: {1}. Stacktrace: {2}.", m_folder.Url, ex.Message, ex.StackTrace);
			throw;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private static void SyncMetadataFromFolder(SharedFieldCollection fields, SPFolder folder, SPListItemCollection items)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSet.SyncMetadataFromFolder", TaggingUtilities.ReserveTag(5619874u), TaggingUtilities.ReserveTag(5619875u), TaggingUtilities.ReserveTag(5619904u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			try
			{
				SPListItem item = folder.Item;
				ULS.SendTraceTag(845379957u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet SyncMetadataFromFolder for {0}: start", folder.Url);
				foreach (SPListItem item2 in (SPBaseCollection)items)
				{
					SPListItem val2 = item2;
					if (ShouldSkipItem(val2))
					{
						continue;
					}
					try
					{
						SPListItem itemByIdAllFields = val2.ParentList.GetItemByIdAllFields(((SPItem)val2).ID);
						bool flag = false;
						foreach (SPField field in fields)
						{
							SPField val3 = field;
							bool flag2 = (SPKillSwitch.IsActivated(AvoidUnnecessaryUpdatesKillSwitch, "10/31/2017", "Avoid Unnecessary Updates kill switch") ? (itemByIdAllFields[val3.Id] == null || item[val3.Id] == null || itemByIdAllFields[val3.Id].Equals(item[val3.Id])) : (itemByIdAllFields[val3.Id] != null && item[val3.Id] != null && itemByIdAllFields[val3.Id].Equals(item[val3.Id])));
							if ((itemByIdAllFields[val3.Id] != null || item[val3.Id] != null) && !flag2)
							{
								flag = true;
							}
							CopyFieldValue(itemByIdAllFields, item, val3);
						}
						if (flag)
						{
							itemByIdAllFields.Properties["_docset_NoMedatataSyncRequired"] = bool.TrueString;
							itemByIdAllFields.SystemUpdate();
							ULS.SendTraceTag(1717729848u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet SyncMetadataFromFolder: item {0} updated", val2.Name);
						}
					}
					catch
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5619905u), "Null Parent Folder", (Dictionary<string, object>)null);
						ULS.SendTraceTag(1717729849u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet SyncMetadataFromFolder: item {0} failed to update", val2.Name);
					}
				}
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				ULS.SendTraceTag(845379958u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet SyncMetadataFromFolder for {0} : throws exception: {1}. Stacktrace: {2}.", folder.Url, ex.Message, ex.StackTrace);
				throw;
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(845379959u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet SyncMetadataFromFolder for {0}: end", folder.Url);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal static void SyncMetadataCore(DocumentSet docset)
	{
		SPContentType contentType = docset.Item.ContentType;
		ULS.SendTraceTag(845379960u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet SyncMetadataCore for {0}: start", docset.Folder.Url);
		try
		{
			DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(contentType);
			SharedFieldCollection sharedFields = documentSetTemplate.SharedFields;
			if (sharedFields.Count > 0)
			{
				SPListItem item = docset.Item;
				SPFolder docsetFolder = docset.Folder;
				SPList parentList = item.ParentList;
				ContentIterator contentIterator = new ContentIterator();
				contentIterator.ProcessListItems(parentList, ContentIterator.ItemEnumerationOrderByPath, 200u, fRecursive: true, docsetFolder, delegate(SPListItemCollection items)
				{
					SyncMetadataFromFolder(sharedFields, docsetFolder, items);
				}, null);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(845379961u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet SyncMetadataCore for {0} : throws exception: {1}. Stacktrace: {2}.", docset.Folder.Url, ex.Message, ex.StackTrace);
			throw;
		}
	}

	internal static bool ShouldSkipItem(string itemFileName)
	{
		bool result = false;
		int num = itemFileName.LastIndexOf('.');
		if (num >= 0)
		{
			switch (itemFileName.Substring(num))
			{
			case ".one":
			case ".onetoc":
			case ".onetoc2":
			case ".onebin":
			case ".onetemp":
			case ".onecache":
			case ".onesrvcache":
				result = true;
				break;
			default:
				result = false;
				break;
			}
		}
		return result;
	}

	internal static bool ShouldSkipItem(SPListItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPContentTypeId folder = SPBuiltInContentTypeId.Folder;
		if (((SPContentTypeId)(ref folder)).IsParentOf(item.ContentTypeId))
		{
			return true;
		}
		return ShouldSkipItem(item.File.Name);
	}

	public void Provision()
	{
		Provision(bProvisionDefaultContent: true);
	}

	public void Provision(bool bProvisionDefaultContent)
	{
		Provision(bProvisionDefaultContent, null);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "1cb8dc53-eb83-4633-9407-6403ec8b74a7", "c107c912-d595-4308-8b62-c898a2a31345" })]
	private void Provision(bool bProvisionDefaultContent, SPLongOperationState longOperationState)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(845379962u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet Provision for {0}: start", m_folder.Url);
		SPWeb web = m_folder.ParentWeb;
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					//IL_0070: Unknown result type (might be due to invalid IL or missing references)
					SPSite val2 = new SPSite(web.Site.ID);
					try
					{
						SPWeb val3 = val2.OpenWeb(web.ID);
						try
						{
							if (web.ValidateFormDigest())
							{
								val2.AllowUnsafeUpdates = true;
								val3.AllowUnsafeUpdates = true;
							}
							SPList val4 = val3.Lists[ParentList.ID];
							SPContentType contentType = val4.ContentTypes[ContentType.Id];
							ProvisionListForDocSet(val4, ContentTypeTemplate);
							ProvisionCTEventReceivers(contentType);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			web = web.Site.OpenWeb(web.ID);
			m_item = null;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ProvisionKillSwitchId"))
			{
				m_folder = web.GetFolder(m_folder.Path);
			}
			else
			{
				m_folder = web.GetFolder(m_folder.Url);
			}
			ProvisionAllowedContentTypes();
			m_folder.Properties["docset_LastRefresh"] = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
			m_folder.Update();
		}
		if (bProvisionDefaultContent)
		{
			ProvisionDefaultDocuments(longOperationState);
		}
		ULS.SendTraceTag(845380144u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet Provision for {0}: end", m_folder.Url);
		web.Close();
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3", "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	public static DocumentSet FindParentDocumentSet(SPListItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		while (item != null)
		{
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DocumentSetTemplate.Id))
			{
				break;
			}
			string url = item.Url;
			int num = url.LastIndexOf('/');
			if (num <= 0)
			{
				item = null;
				continue;
			}
			string text = url.Substring(0, num);
			SPFolder val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.FindParentDocumentSetKillSwitchId")) ? item.ParentList.ParentWeb.GetFolder(text) : item.ParentList.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(text)));
			item = ((val == null) ? null : val.Item);
		}
		if (item != null)
		{
			return new DocumentSet(item.Folder);
		}
		return null;
	}

	[PoundPercentUnsafe("Use Create(SPFolder parentFolder, string name, SPContentTypeId ctid, Hashtable properties) instead", "995d4c9e-ae15-4e01-9fd2-20fb85117f91")]
	public static DocumentSet Create(SPFolder parentFolder, string name, SPContentTypeId ctid, Hashtable properties)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath path = SPResourcePath.FromLegacyUrl(name);
		return Create(parentFolder, path, ctid, properties, bProvisionDefaultContent: true, null);
	}

	public static DocumentSet Create(SPFolder parentFolder, SPResourcePath path, SPContentTypeId ctid, Hashtable properties)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Create(parentFolder, path, ctid, properties, bProvisionDefaultContent: true, null);
	}

	[ClientCallableExceptionConstraint(FixedId = "InvalidOperationException", ErrorType = typeof(InvalidOperationException), Condition = "Cannot create document set because another file or folder with this name already exists.")]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static string Create([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFolder parentFolder, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string name, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentTypeId ctid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		DocumentSet documentSet = Create(parentFolder, name, ctid, null, bProvisionDefaultContent: true, null);
		return documentSet.ParentList.ParentWeb.Site.MakeFullUrl(documentSet.Folder.ServerRelativeUrl);
	}

	[PoundPercentUnsafe("Use Create(SPFolder parentFolder, string name, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent) instead", "995d4c9e-ae15-4e01-9fd2-20fb85117f91")]
	public static DocumentSet Create(SPFolder parentFolder, string name, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath path = SPResourcePath.FromLegacyUrl(name);
		return Create(parentFolder, path, ctid, properties, bProvisionDefaultContent, null, null);
	}

	public static DocumentSet Create(SPFolder parentFolder, SPResourcePath path, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Create(parentFolder, path, ctid, properties, bProvisionDefaultContent, null, null);
	}

	[PoundPercentUnsafe("Use Create(SPFolder parentFolder, SPResourcePath path, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent, SPUser user) instead", "995d4c9e-ae15-4e01-9fd2-20fb85117f91")]
	public static DocumentSet Create(SPFolder parentFolder, string name, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent, SPUser user)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath path = SPResourcePath.FromLegacyUrl(name);
		return Create(parentFolder, path, ctid, properties, bProvisionDefaultContent, user, null);
	}

	public static DocumentSet Create(SPFolder parentFolder, SPResourcePath path, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent, SPUser user)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Create(parentFolder, path, ctid, properties, bProvisionDefaultContent, user, null);
	}

	[PoundPercentUnsafe("Use Create(SPFolder parentFolder, SPResourcePath path, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent, SPUser user, SPLongOperationState longOperationState) instead", "995d4c9e-ae15-4e01-9fd2-20fb85117f91")]
	internal static DocumentSet Create(SPFolder parentFolder, string name, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent, SPUser user, SPLongOperationState longOperationState)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath path = SPResourcePath.FromLegacyUrl(name);
		return Create(parentFolder, path, ctid, properties, bProvisionDefaultContent, user, longOperationState);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "a81cecf6-6c7c-4f8f-a264-382ff21c03ef" })]
	internal static DocumentSet Create(SPFolder parentFolder, SPResourcePath path, SPContentTypeId ctid, Hashtable properties, bool bProvisionDefaultContent, SPUser user, SPLongOperationState longOperationState)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSet.Create", TaggingUtilities.ReserveTag(5619906u), TaggingUtilities.ReserveTag(5619907u), TaggingUtilities.ReserveTag(5619908u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (parentFolder == null)
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5619909u), "Null Parent Folder", (Dictionary<string, object>)null);
				throw new ArgumentNullException("parentFolder");
			}
			DocumentSet result = null;
			SPMonitoredScope val2 = new SPMonitoredScope("DocumentSet: Creating " + path.DecodedUrl + " ( " + parentFolder.ServerRelativeUrl + " )", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				ULS.SendTraceTag(845380145u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet Create {0} in {1}: start", parentFolder.Url, path.DecodedUrl);
				try
				{
					string statusText = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetCreateProgress_Create, CultureInfo.CurrentUICulture);
					if (longOperationState != null)
					{
						longOperationState.Status = string.Empty;
						UpdateProgressText(longOperationState, statusText);
					}
					SPListItem val3 = CreateListItem(parentFolder, path, properties, ctid, user);
					if (val3 != null)
					{
						result = Provision(bProvisionDefaultContent, longOperationState, val3);
					}
				}
				catch (Exception ex)
				{
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
					ULS.SendTraceTag(19962074u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet Create {0} in {1} : throws exception: {2}. Stacktrace: {3}.", parentFolder.Url, path.DecodedUrl, ex.Message, ex.StackTrace);
					if (ex.GetType() == typeof(SPListDataValidationException))
					{
						SPListDataValidationException ex2 = (SPListDataValidationException)(object)((ex is SPListDataValidationException) ? ex : null);
						StringBuilder stringBuilder = new StringBuilder();
						if (ex2.ItemFailure != null)
						{
							stringBuilder.AppendLine(ex2.ItemFailure.Message);
						}
						if (ex2.FieldFailures != null)
						{
							foreach (SPFailure fieldFailure in ex2.FieldFailures)
							{
								stringBuilder.AppendLine(fieldFailure.Message);
							}
						}
						string text = SPEncode.UrlEncode(stringBuilder.ToString());
						string text2 = null;
						if (text.Length > 1500)
						{
							text2 = text.Substring(0, 1500);
							text2 = HttpUtility.UrlDecode(text2);
						}
						else
						{
							text2 = stringBuilder.ToString();
						}
						throw new Exception(text2);
					}
					ULS.SendTraceTag(19962074u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet Create {0} in {1} : throws exception: {2}. Stacktrace: {3}.", parentFolder.Url, path.DecodedUrl, ex.Message, ex.StackTrace);
					throw;
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	internal static DocumentSet Provision(bool provisionDefaultContent, SPLongOperationState longOperationState, SPListItem item)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSet.Provision", TaggingUtilities.ReserveTag(8950620u), TaggingUtilities.ReserveTag(8950621u), TaggingUtilities.ReserveTag(8950622u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			DocumentSet documentSet = null;
			try
			{
				documentSet = GetDocumentSet(item.Folder, item);
				documentSet.Provision(provisionDefaultContent, longOperationState);
				string statusText = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetCreateProgress_Redirecting, CultureInfo.CurrentUICulture);
				if (longOperationState != null)
				{
					UpdateProgressText(longOperationState, statusText);
				}
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				ULS.SendTraceTag(8950623u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet Provision {0} in {1} : throws exception: {2}. Stacktrace: {3}.", item.Folder.Url, item.Name, ex.Message, ex.StackTrace);
				throw;
			}
			return documentSet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[PoundPercentUnsafe("Use CreateListItem(SPFolder parentFolder, SPResourcePath leafPath, Hashtable properties, SPContentTypeId ctid, SPUser user) instead", "d902f930-f788-4518-8148-c0694f42b4f8")]
	internal static SPListItem CreateListItem(SPFolder parentFolder, string name, Hashtable properties, SPContentTypeId ctid, SPUser user)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath leafPath = SPResourcePath.FromLegacyUrl(name);
		return CreateListItem(parentFolder, leafPath, properties, ctid, user);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "d9eb95cd-79ea-4582-bf2f-5bed580ed3b6", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", "9ce3745c-a049-4e2f-86ca-14ed4cfedc03", "5f4bc141-6227-4bd5-b29a-4b5abcfd581d" })]
	internal static SPListItem CreateListItem(SPFolder parentFolder, SPResourcePath leafPath, Hashtable properties, SPContentTypeId ctid, SPUser user)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Invalid comparison between Unknown and I4
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSet.CreateCreateListItem", TaggingUtilities.ReserveTag(8950624u), TaggingUtilities.ReserveTag(8950625u), TaggingUtilities.ReserveTag(8950626u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.CreateListItemKillSwitchId")) ? (SPFolderHierarchy.GetSubFolder(parentFolder, leafPath.DecodedUrl, fEnsure: false) != null) : (SPFolderHierarchy.GetSubFolder(parentFolder, leafPath, fEnsure: false) != null))
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(8950627u), "Folder already exists.", (Dictionary<string, object>)null);
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetException_DocWithSameName, CultureInfo.CurrentUICulture), new object[1] { leafPath.DecodedUrl }));
			}
			SPListItem val2 = null;
			try
			{
				SPList list;
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.CreateListItemKillSwitchId"))
				{
					list = parentFolder.ParentWeb.GetList(parentFolder.ServerRelativePath);
					val2 = list.AddItem(parentFolder.ServerRelativePath, (SPFileSystemObjectType)1, leafPath);
				}
				else
				{
					list = parentFolder.ParentWeb.GetList(parentFolder.ServerRelativeUrl);
					val2 = list.AddItem(parentFolder.ServerRelativeUrl, (SPFileSystemObjectType)1, leafPath.DecodedUrl);
				}
				if (list.Fields != null)
				{
					foreach (SPField item in (SPBaseCollection)list.Fields)
					{
						SPField val3 = item;
						string staticName = val3.StaticName;
						if (properties != null && properties.ContainsKey(staticName))
						{
							object obj = properties[staticName];
							if (CommonUtilities.IsTaxonomyField(val3))
							{
								SetFieldValue(val2, obj, val3);
							}
							else if ((int)val3.Type == 4 && obj is string)
							{
								string s = obj as string;
								if (DateTime.TryParse(s, list.ParentWeb.Locale, DateTimeStyles.AssumeLocal, out var result))
								{
									val2[val3.Id] = result;
								}
								else
								{
									val2[val3.Id] = obj;
								}
							}
							else
							{
								val2[val3.Id] = obj;
							}
							continue;
						}
						SPContentType val4 = list.ContentTypes[ctid];
						if ((val4 == null || val4.Fields.Contains(val3.Id)) && CommonUtilities.IsTaxonomyField(val3) && val3.DefaultValueTyped != null)
						{
							try
							{
								SetFieldValue(val2, val3.DefaultValueTyped, val3);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(8271063u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "CreateListItem can't set default value: throws exception: {0}. Stacktrace: {1}.", ex.Message, ex.StackTrace);
							}
						}
					}
				}
				val2[SPBuiltInFieldId.ContentTypeId] = ctid;
				val2.Properties["docset_SkipProvision"] = bool.TrueString;
				val2.SortType = (SPFileSystemObjectType)0;
				if (user != null)
				{
					((SPItem)val2)["Author"] = user;
					((SPItem)val2)["Editor"] = user;
				}
				((SPItem)val2).Update();
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex2)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
				ULS.SendTraceTag(8950656u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "CreateListItem failed: throws exception: {0}. Stacktrace: {1}.", ex2.Message, ex2.StackTrace);
				throw;
			}
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string MetroEncode(string urlToEncode)
	{
		string text = SPHttpUtility.UrlPathEncode(urlToEncode, false, true);
		for (int i = 0; i < _charsOverEncoded.Length; i++)
		{
			text = text.Replace(_charsOverEncoded[i], _charsOverDecoded[i]);
		}
		for (int j = 0; j < _charsDecoded.Length; j++)
		{
			text = text.Replace(_charsDecoded[j], _charsEncoded[j]);
		}
		return text;
	}

	private static string MetroDecode(string urlToDecode)
	{
		return SPHttpUtility.UrlPathDecode(urlToDecode, false);
	}

	private static string AddFileNameToMapping(XmlDocument xmldocMapping, string fileName)
	{
		string text = "__File__" + fileName.GetHashCode();
		XmlElement xmlElement = xmldocMapping.CreateElement(text);
		xmldocMapping.DocumentElement.AppendChild(xmlElement);
		XmlAttribute xmlAttribute = xmldocMapping.CreateAttribute("originalFileName");
		xmlElement.Attributes.Append(xmlAttribute);
		xmlAttribute.Value = fileName;
		return text;
	}

	private static string GetOriginalNameFromMapping(XmlDocument xmldocMapping, string mappedName)
	{
		XmlNodeList elementsByTagName = xmldocMapping.GetElementsByTagName(mappedName);
		if (elementsByTagName.Count > 0)
		{
			return elementsByTagName[0].Attributes["originalFileName"].Value;
		}
		return null;
	}

	public byte[] Export()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		SPUser nonElevatedUser = Item.Web.CurrentUser;
		byte[] bytes = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			using MemoryStream memoryStream = new MemoryStream();
			using Package package = Package.Open(memoryStream, FileMode.OpenOrCreate);
			ExportInternal(package, 0u, nonElevatedUser);
			bytes = new byte[memoryStream.Length];
			memoryStream.Position = 0L;
			memoryStream.Read(bytes, 0, (int)memoryStream.Length);
		});
		return bytes;
	}

	[ClientCallableMethod(Name = "ExportDocumentSet", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Stream ExportDocumentSet()
	{
		Stream stream = ExportInternal(0u);
		stream.Seek(0L, SeekOrigin.Begin);
		return stream;
	}

	public void Export(Stream stream)
	{
		Export(stream, 0u);
	}

	public void Export(Stream stream, uint maxMBDocSet)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		using MemoryStream memoryStream = ExportInternal(maxMBDocSet);
		stream.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}

	internal MemoryStream ExportInternal(uint maxMBDocSet)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			using Package package = Package.Open(memoryStream, FileMode.OpenOrCreate);
			ExportInternal(package, maxMBDocSet, Item.Web.CurrentUser);
			return memoryStream;
		}
		catch (Exception)
		{
			memoryStream.Dispose();
			memoryStream = null;
			throw;
		}
	}

	private static long GetMaxPackageSize(uint maxMBDocSet)
	{
		SPFarm local = SPFarm.Local;
		bool flag = false;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && (SPPersistedObject)(object)local.FeatureDefinitions[DlcFeatureIds.SPOMarker] != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(2623244u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "Running in SPO, setting max export size to 50mb");
			flag = true;
		}
		if (flag)
		{
			return 52428800L;
		}
		if (maxMBDocSet != 0 && (long)maxMBDocSet <= 2048L)
		{
			return maxMBDocSet * 1048576;
		}
		return 2147483648L;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3", "c107c912-d595-4308-8b62-c898a2a31345" })]
	private void ExportInternal(Package package, uint maxMBDocSet, SPUser nonElevatedUser)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("DocumentSet: Export " + Item.Url, 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			long maxPackageSize = GetMaxPackageSize(maxMBDocSet);
			try
			{
				PackagePart packagePart = package.CreatePart(new Uri("/Resources/Properties.xml", UriKind.Relative), "text/xml");
				package.CreateRelationship(packagePart.Uri, TargetMode.Internal, "http://microsoft.com/docset/MainProperties");
				UTF8Encoding encoding = new UTF8Encoding();
				CommonUtility.EnsureSiteUsers(Item);
				byte[] bytes = encoding.GetBytes(ExportProperties(Item));
				packagePart.GetStream().Write(bytes, 0, bytes.Length);
				long packageSize = 0L;
				XmlDocument xmldocMapping = null;
				SPSite val2 = new SPSite(Item.Web.Site.ID);
				try
				{
					SPWeb val3 = val2.OpenWeb(Item.Web.ID);
					SPListItem itemById = val3.Lists[ParentList.ID].GetItemById(((SPItem)Item).ID);
					ContentIterator contentIterator = new ContentIterator();
					contentIterator.ProcessItemsInFolder(itemById.ParentList, itemById.Folder, fRecursive: true, fIncludeFolderItems: true, delegate(SPListItem item)
					{
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0021: Unknown result type (might be due to invalid IL or missing references)
						//IL_0024: Unknown result type (might be due to invalid IL or missing references)
						if (!item.DoesUserHavePermissions(nonElevatedUser, (SPBasePermissions)1))
						{
							throw new UnauthorizedAccessException();
						}
						SPContentTypeId contentTypeId = item.ContentTypeId;
						if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Folder))
						{
							ExportProcessFolder(item.Folder, ref package, ref xmldocMapping, encoding);
						}
						else
						{
							ExportProcessItem(item, ref packageSize, ref package, maxPackageSize, ref xmldocMapping, encoding);
						}
					}, null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				if (xmldocMapping != null)
				{
					PackagePart packagePart2 = package.CreatePart(new Uri("/Resources/FileNameMapping.xml", UriKind.Relative), "text/xml");
					package.CreateRelationship(packagePart2.Uri, TargetMode.Internal, "http://microsoft.com/docset/FileNameMapping");
					byte[] bytes2 = encoding.GetBytes(xmldocMapping.OuterXml);
					packagePart2.GetStream().Write(bytes2, 0, bytes2.Length);
				}
				package.Flush();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943092322u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet Export for {0} : throws exception: {1}. Stacktrace: {2}.", Folder.Url, ex.Message, ex.StackTrace);
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	private string GetPathAndSaveFolders(SPFolder currentFolder, SPFolder docsetFolder, ref Package package, UTF8Encoding encoding)
	{
		SPListItem item = currentFolder.Item;
		string text = string.Empty;
		if (currentFolder.ServerRelativeUrl != docsetFolder.ServerRelativeUrl)
		{
			text = GetPathAndSaveFolders(currentFolder.ParentFolder, docsetFolder, ref package, encoding) + currentFolder.Name + "/";
			string uriString = MetroEncode("/FolderProps/" + text + "_Properties.xml");
			Uri uri = new Uri(uriString, UriKind.Relative);
			if (!package.PartExists(uri))
			{
				PackagePart packagePart = package.CreatePart(uri, "text/xml");
				byte[] bytes = encoding.GetBytes(ExportProperties(item));
				packagePart.GetStream().Write(bytes, 0, bytes.Length);
				package.CreateRelationship(uri, TargetMode.Internal, "http://microsoft.com/docset/Folder");
			}
		}
		return text;
	}

	private void ExportProcessFolder(SPFolder folder, ref Package package, ref XmlDocument xmldocMapping, UTF8Encoding encoding)
	{
		GetPathAndSaveFolders(folder, Folder, ref package, encoding);
	}

	private void ExportProcessItem(SPListItem item, ref long packageSize, ref Package package, long maxPackageSizeInBytes, ref XmlDocument xmldocMapping, UTF8Encoding encoding)
	{
		SPFile file = item.File;
		if (file == null)
		{
			return;
		}
		byte[] array = file.OpenBinary((SPOpenBinaryOptions)2);
		packageSize += array.Length;
		if (packageSize > maxPackageSizeInBytes)
		{
			throw new DocSetTooBigForExportException(string.Empty);
		}
		string text = "";
		SPFolder parentFolder = file.ParentFolder;
		text = GetPathAndSaveFolders(parentFolder, Folder, ref package, encoding);
		string text2 = MetroEncode(text + file.Name);
		if (text2.Length > 200)
		{
			if (xmldocMapping == null)
			{
				xmldocMapping = new XmlDocument();
				CommonUtility.LoadXmlString(xmldocMapping, "<Files />");
			}
			text2 = AddFileNameToMapping(xmldocMapping, file.Name);
		}
		PackagePart packagePart = package.CreatePart(new Uri("/" + text2, UriKind.Relative), "application/octet-stream");
		packagePart.GetStream().Write(array, 0, array.Length);
		package.CreateRelationship(packagePart.Uri, TargetMode.Internal, "http://microsoft.com/docset/File");
		PackagePart packagePart2 = package.CreatePart(new Uri("/Resources/" + text2 + "_Properties.xml", UriKind.Relative), "text/xml");
		packagePart.CreateRelationship(packagePart2.Uri, TargetMode.Internal, "http://microsoft.com/docset/FileProperties");
		byte[] bytes = encoding.GetBytes(ExportProperties(item));
		packagePart2.GetStream().Write(bytes, 0, bytes.Length);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private static string ExportProperties(SPListItem item)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Invalid comparison between Unknown and I4
		item = item.ParentList.GetItemByIdAllFields(((SPItem)item).ID);
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, "<Properties />");
		XmlElement xmlElement = xmlDocument.CreateElement("ContentType");
		xmlDocument.DocumentElement.AppendChild(xmlElement);
		xmlElement.InnerText = ((object)item.ContentTypeId/*cast due to .constrained prefix*/).ToString();
		XmlElement xmlElement2 = xmlDocument.CreateElement("ContentTypeName");
		xmlDocument.DocumentElement.AppendChild(xmlElement2);
		xmlElement2.InnerText = item.ContentType.Name;
		SPFieldCollection fields = ((SPItem)item).Fields;
		for (int i = 0; i < ((SPBaseCollection)fields).Count; i++)
		{
			XmlElement xmlElement3 = xmlDocument.CreateElement("Property");
			XmlElement xmlElement4 = xmlDocument.CreateElement("Name");
			xmlElement3.AppendChild(xmlElement4);
			xmlElement4.InnerText = fields[i].InternalName;
			XmlElement xmlElement5 = xmlDocument.CreateElement("Value");
			xmlElement3.AppendChild(xmlElement5);
			xmlElement5.InnerText = string.Empty;
			try
			{
				SPField val = fields[i];
				if (item[val.Id] != null)
				{
					if (val.FieldValueType == typeof(DateTime))
					{
						xmlElement5.InnerText = SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.SpecifyKind((DateTime)item[val.Id], DateTimeKind.Local).ToUniversalTime());
					}
					else if ((int)val.Type == 20)
					{
						xmlElement5.InnerText = CommonUtility.GetUserFieldValueByLoginName(val, item, dropSharePointGroups: true);
					}
					else
					{
						xmlElement5.InnerText = val.GetValidatedString(item[val.Id]);
					}
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1668966708u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "DocumentSet ExportProperties for {0} throws exception: {1}. Stacktrace: {2}.", item.Url, ex.Message, ex.StackTrace);
			}
			XmlElement xmlElement6 = xmlDocument.CreateElement("Type");
			xmlElement3.AppendChild(xmlElement6);
			xmlElement6.InnerText = fields[i].TypeAsString;
			xmlDocument.DocumentElement.AppendChild(xmlElement3);
		}
		return xmlDocument.OuterXml;
	}

	internal static SPContentTypeId ContentTypeMatch(SPContentTypeCollection col, string name, SPContentTypeId ctId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = SPContentTypeId.Empty;
		if (!string.IsNullOrEmpty(name) && col[name] != null)
		{
			val = col[name].Id;
		}
		if (val == SPContentTypeId.Empty)
		{
			val = col.BestMatch(ctId);
		}
		return val;
	}

	public static DocumentSet Import(byte[] archiveData, string archiveName, SPFolder parentFolder)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return Import(archiveData, archiveName, parentFolder, SPBuiltInContentTypeId.System, null, null);
	}

	public static DocumentSet Import(byte[] archiveData, string archiveName, SPFolder parentFolder, SPContentTypeId docsetContentTypeId, Hashtable properties, SPUser user)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		using MemoryStream archiveStream = new MemoryStream(archiveData);
		return Import(archiveStream, archiveName, parentFolder, docsetContentTypeId, properties, user);
	}

	public static DocumentSet Import(byte[] archiveData, string archiveName, SPFolder parentFolder, SPContentTypeId docsetContentTypeId, SPUser user)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return Import(archiveData, archiveName, parentFolder, docsetContentTypeId, null, user);
	}

	[ClientCallableMethod(Name = "ImportDocumentSet", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static DocumentSet Import([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Stream archiveStream, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string archiveName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPFolder parentFolder, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentTypeId docsetContentTypeId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return Import(archiveStream, archiveName, parentFolder, docsetContentTypeId, null, null, routing: false);
	}

	public static DocumentSet Import(Stream archiveStream, string archiveName, SPFolder parentFolder, SPContentTypeId docsetContentTypeId, Hashtable properties, SPUser user)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return Import(archiveStream, archiveName, parentFolder, docsetContentTypeId, properties, user, routing: true);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", "995d4c9e-ae15-4e01-9fd2-20fb85117f91", "c107c912-d595-4308-8b62-c898a2a31345", "1cb8dc53-eb83-4633-9407-6403ec8b74a7", "bf217e6e-5f10-48d3-8027-d90262c941c3", "5f4bc141-6227-4bd5-b29a-4b5abcfd581d" })]
	private static DocumentSet Import(Stream archiveStream, string archiveName, SPFolder parentFolder, SPContentTypeId docsetContentTypeId, Hashtable properties, SPUser user, bool routing)
	{
		//IL_0286: Expected O, but got Unknown
		//IL_0923: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Expected O, but got Unknown
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Expected O, but got Unknown
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Expected O, but got Unknown
		if (archiveStream == null)
		{
			throw new ArgumentNullException("archiveStream");
		}
		SPMonitoredScope val = new SPMonitoredScope("DocumentSet: Import " + archiveName + " ( " + parentFolder.ServerRelativeUrl + " )", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			DocumentSet documentSet = null;
			SPChunkedStream sPChunkedStream = null;
			if (!archiveStream.CanSeek)
			{
				sPChunkedStream = new SPChunkedStream();
				archiveStream.CopyTo(sPChunkedStream);
				sPChunkedStream.Seek(0L, SeekOrigin.Begin);
				archiveStream = sPChunkedStream;
			}
			using (Package package = Package.Open(archiveStream, FileMode.Open))
			{
				PackageRelationshipCollection relationshipsByType = package.GetRelationshipsByType("http://microsoft.com/docset/MainProperties");
				PackagePart packagePart = null;
				using (IEnumerator<PackageRelationship> enumerator = relationshipsByType.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						PackageRelationship current = enumerator.Current;
						packagePart = package.GetPart(current.TargetUri);
					}
				}
				if (packagePart == null)
				{
					throw new InvalidOperationException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetException_Import_BadPackage, CultureInfo.CurrentUICulture));
				}
				XmlDocument xmlDocument = new XmlDocument();
				CommonUtility.LoadXmlStream(xmlDocument, packagePart.GetStream());
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("ContentType");
				if (elementsByTagName.Count <= 0)
				{
					throw new InvalidOperationException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetException_Import_BadPackage, CultureInfo.CurrentUICulture));
				}
				string innerText = elementsByTagName[0].InnerText;
				SPContentTypeId val2 = default(SPContentTypeId);
				((SPContentTypeId)(ref val2))._002Ector(innerText);
				SPList val3 = parentFolder.ParentWeb.Lists[parentFolder.ParentListId];
				SPContentTypeId ctid = val3.ContentTypes.BestMatch((docsetContentTypeId == SPBuiltInContentTypeId.System) ? val2 : docsetContentTypeId);
				if (!((SPContentTypeId)(ref ctid)).IsChildOf(DlcContentTypeIds.DocumentSet))
				{
					return null;
				}
				XmlDocument xmlDocument2 = null;
				PackageRelationshipCollection relationshipsByType2 = package.GetRelationshipsByType("http://microsoft.com/docset/FileNameMapping");
				foreach (PackageRelationship item2 in relationshipsByType2)
				{
					PackagePart part = package.GetPart(item2.TargetUri);
					if (part == null)
					{
						throw new InvalidOperationException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetException_Import_BadPackage, CultureInfo.CurrentUICulture));
					}
					xmlDocument2 = new XmlDocument();
					CommonUtility.LoadXmlStream(xmlDocument2, part.GetStream());
				}
				try
				{
					documentSet = Create(parentFolder, archiveName, ctid, properties, bProvisionDefaultContent: false, user);
					val3 = documentSet.ParentList;
					ImportProperties(documentSet.Folder.Item, xmlDocument, properties, bKeepDocId: false, parentFolder.ParentWeb.Site.WebApplication.UseClaimsAuthentication);
					using (EventReceiverUtility.GetDisabledEventFiringScope())
					{
						if (user != null)
						{
							((SPItem)documentSet.Folder.Item)["Editor"] = user;
						}
						try
						{
							((SPItem)documentSet.Folder.Item).Update();
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							if (ex2.ErrorCode == -2130575276)
							{
								string empty = string.Empty;
								string text = documentSet.Folder.ParentWeb.Site.MakeFullUrl(SPUrlUtility.CombineUrl(documentSet.Folder.ServerRelativeUrl, archiveName));
								ULS.SendMappedEventTag(1735157049u, ULSEvent.eventDlcPolUserFieldResolveFailed_ss, empty, text);
							}
							throw;
						}
					}
					documentSet = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ImportKillSwitchId")) ? GetDocumentSet(val3.ParentWeb.GetFolder(documentSet.Folder.Url)) : GetDocumentSet(val3.ParentWeb.GetFolder(documentSet.Folder.Path)));
					bool bKeepDocId = false;
					if (properties != null && properties["_dlc_KeepDocIdForItems"] is string && properties["_dlc_KeepDocIdForItems"] as string == bool.TrueString)
					{
						bKeepDocId = true;
					}
					PackageRelationshipCollection relationshipsByType3 = package.GetRelationshipsByType("http://microsoft.com/docset/Folder");
					foreach (PackageRelationship item3 in relationshipsByType3)
					{
						SPMonitoredScope val4 = new SPMonitoredScope("DocumentSet: Import Docset Folder " + item3.TargetUri.ToString(), 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
						try
						{
							PackagePart part2 = package.GetPart(item3.TargetUri);
							string text2 = MetroDecode(item3.TargetUri.ToString());
							string[] array = text2.Split('/');
							string text3 = documentSet.Folder.ServerRelativeUrl;
							if (array.Length > 3)
							{
								for (int i = 2; i < array.Length - 2; i++)
								{
									text3 = text3 + "/" + array[i];
								}
							}
							string text4 = array[array.Length - 2];
							SPListItem val5 = val3.AddItem(text3, (SPFileSystemObjectType)1, text4);
							XmlDocument xmlDocument3 = new XmlDocument();
							CommonUtility.LoadXmlStream(xmlDocument3, part2.GetStream());
							ImportProperties(val5, xmlDocument3, null, bKeepDocId, parentFolder.ParentWeb.Site.WebApplication.UseClaimsAuthentication);
							((SPItem)val5).Update();
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					documentSet = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ImportKillSwitchId")) ? GetDocumentSet(val3.ParentWeb.GetFolder(documentSet.Folder.Url)) : GetDocumentSet(val3.ParentWeb.GetFolder(documentSet.Folder.Path)));
					PackageRelationshipCollection relationshipsByType4 = package.GetRelationshipsByType("http://microsoft.com/docset/File");
					SPContentTypeId val7 = default(SPContentTypeId);
					foreach (PackageRelationship item4 in relationshipsByType4)
					{
						SPMonitoredScope val6 = new SPMonitoredScope("DocumentSet: Import DocSet File " + item4.TargetUri.ToString(), 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
						try
						{
							PackagePart part3 = package.GetPart(item4.TargetUri);
							string text5 = item4.TargetUri.ToString();
							string[] array2 = text5.Split('/');
							text5 = text5.Substring(text5.LastIndexOf('/') + 1, text5.Length - text5.LastIndexOf('/') - 1);
							string text6 = null;
							if (xmlDocument2 != null)
							{
								text6 = GetOriginalNameFromMapping(xmlDocument2, text5);
							}
							text5 = (string.IsNullOrEmpty(text6) ? MetroDecode(text5) : text6);
							PackageRelationshipCollection relationshipsByType5 = part3.GetRelationshipsByType("http://microsoft.com/docset/FileProperties");
							using IEnumerator<PackageRelationship> enumerator2 = relationshipsByType5.GetEnumerator();
							if (!enumerator2.MoveNext())
							{
								continue;
							}
							PackageRelationship current5 = enumerator2.Current;
							PackagePart part4 = package.GetPart(current5.TargetUri);
							XmlDocument xmlDocument4 = new XmlDocument();
							CommonUtility.LoadXmlStream(xmlDocument4, part4.GetStream());
							Hashtable hashtable = new Hashtable();
							XmlNodeList elementsByTagName2 = xmlDocument4.GetElementsByTagName("ContentType");
							if (elementsByTagName.Count > 0)
							{
								string innerText2 = elementsByTagName2[0].InnerText;
								((SPContentTypeId)(ref val7))._002Ector(innerText2);
								hashtable["ContentTypeId"] = ((object)val3.ContentTypes.BestMatch(val7)/*cast due to .constrained prefix*/).ToString();
							}
							SPFile val10;
							using (EventReceiverUtility.GetDisabledEventFiringScope())
							{
								SPFolder val8 = documentSet.Folder;
								string text7 = string.Empty;
								for (int j = 0; j < array2.Length - 1; j++)
								{
									string text8 = array2[j];
									if (string.IsNullOrEmpty(text8))
									{
										continue;
									}
									try
									{
										text7 += UrlUtility.EnsureTrailingSlash(text8);
										val8 = val8.SubFolders[text8];
									}
									catch (ArgumentException)
									{
										string text9 = MetroDecode(text8);
										SPListItem val9 = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ImportKillSwitchId")) ? val3.AddItem(val8.ServerRelativeUrl, (SPFileSystemObjectType)1, text9) : val3.AddItem(val8.ServerRelativePath, (SPFileSystemObjectType)1, SPResourcePath.FromDecodedUrl(text9)));
										Uri uri = new Uri("/FolderProps/" + text7.Replace('/', '_') + "_Properties.xml", UriKind.Relative);
										if (package.PartExists(uri))
										{
											PackagePart part5 = package.GetPart(uri);
											XmlDocument xmlDocument5 = new XmlDocument();
											CommonUtility.LoadXmlStream(xmlDocument5, part5.GetStream());
											ImportProperties(val9, xmlDocument5, null, bKeepDocId, parentFolder.ParentWeb.Site.WebApplication.UseClaimsAuthentication);
										}
										else
										{
											ULS.SendTraceTag(562070u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet ImportDocset Part for folder doesn't exist: {0}", uri.ToString());
										}
										((SPItem)val9).Update();
										val8 = val9.Folder;
										documentSet = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.ImportKillSwitchId")) ? GetDocumentSet(val3.ParentWeb.GetFolder(documentSet.Folder.Url)) : GetDocumentSet(val3.ParentWeb.GetFolder(documentSet.Folder.Path)));
									}
								}
								val10 = ((!routing) ? val8.Files.Add(text5, part3.GetStream(), hashtable, true) : val8.Files.Add(text5, part3.GetStream(), hashtable, user ?? SPContext.Current.Web.CurrentUser, user ?? SPContext.Current.Web.CurrentUser, DateTime.Now, DateTime.Now, (string)null, true));
							}
							if (val10 == null || val10.Item == null)
							{
								continue;
							}
							SPListItem item = val10.Item;
							try
							{
								ImportProperties(item, xmlDocument4, null, bKeepDocId, parentFolder.ParentWeb.Site.WebApplication.UseClaimsAuthentication);
								item.SystemUpdate();
							}
							catch (SPException ex4)
							{
								SPException ex5 = ex4;
								if (ex5.ErrorCode == -2130575276)
								{
									string empty2 = string.Empty;
									string text10 = item.Web.Site.MakeFullUrl(SPUrlUtility.CombineUrl(val10.ParentFolder.ServerRelativeUrl, text5));
									ULS.SendMappedEventTag(1735157296u, ULSEvent.eventDlcPolUserFieldResolveFailed_ss, empty2, text10);
								}
								throw;
							}
						}
						finally
						{
							((IDisposable)val6)?.Dispose();
						}
					}
					if (documentSet.Item.ProgId.Equals("Sharepoint.VideoSet", StringComparison.Ordinal))
					{
						VideoSet videoSet = VideoSet.GetVideoSet(documentSet.Folder);
						videoSet.FixUp();
					}
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(943092323u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet Import for {0} in folder {1} throws exception: {2}. Stacktrace: {3}.", archiveName, parentFolder, ex6.Message, ex6.StackTrace);
					if (documentSet != null)
					{
						((SPItem)documentSet.Item).Delete();
					}
					ULS.SendTraceTag(943092324u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet Import. Succsessfully cleaned up after previous exception.");
					throw;
				}
			}
			return documentSet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void ImportProperties(SPListItem item, XmlDocument xmlDoc, Hashtable properties, bool bKeepDocId, bool isDestWebAppClaims)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected O, but got Unknown
		XmlNodeList elementsByTagName = xmlDoc.GetElementsByTagName("Property");
		XmlNodeList elementsByTagName2 = xmlDoc.GetElementsByTagName("ContentType");
		XmlNodeList elementsByTagName3 = xmlDoc.GetElementsByTagName("ContentTypeName");
		SPContentTypeId empty = SPContentTypeId.Empty;
		SPContentTypeId val = SPContentTypeId.Empty;
		string text = null;
		if (elementsByTagName2 != null && elementsByTagName2.Count > 0)
		{
			((SPContentTypeId)(ref empty))._002Ector(elementsByTagName2[0].InnerText);
		}
		if (elementsByTagName3 != null && elementsByTagName3.Count > 0)
		{
			text = elementsByTagName3[0].InnerText;
		}
		if (empty != SPContentTypeId.Empty && !string.IsNullOrEmpty(text))
		{
			val = ContentTypeMatch(item.ParentList.ContentTypes, text, empty);
			item[SPBuiltInFieldId.ContentTypeId] = ContentTypeMatch(item.ParentList.ContentTypes, text, empty);
		}
		SPFieldCollection fields = item.ContentType.Fields;
		fields = ((properties == null) ? item.ParentList.ContentTypes[val].Fields : item.ContentType.Fields);
		foreach (XmlNode item2 in elementsByTagName)
		{
			XmlNode xmlNode2 = item2.SelectSingleNode("./Name");
			XmlNode xmlNode3 = item2.SelectSingleNode("./Value");
			XmlNode xmlNode4 = item2.SelectSingleNode("./Type");
			string innerText = xmlNode2.InnerText;
			switch (innerText)
			{
			case "HTML_x0020_File_x0020_Type":
				((SPItem)item)["HTML_x0020_File_x0020_Type"] = xmlNode3.InnerText;
				break;
			case "ContentTypeId":
			case "FileLeafRef":
			case "SelectFilename":
			case "_dlc_DocIdUrl":
			case "FolderChildCount":
			case "ItemChildCount":
			case "Author":
			case "Editor":
			case "Created":
			case "Modified":
				continue;
			}
			if (bKeepDocId || !(innerText == "_dlc_DocId"))
			{
				SPField val2 = null;
				try
				{
					val2 = fields.GetFieldByInternalName(innerText);
				}
				catch (ArgumentException)
				{
					continue;
				}
				string innerText2 = xmlNode4.InnerText;
				string innerText3 = xmlNode3.InnerText;
				if (!string.IsNullOrEmpty(innerText3) && val2.TypeAsString == innerText2)
				{
					CommonUtility.SetFieldValueOnItem(item, val2, innerText3, isDestWebAppClaims);
				}
			}
		}
		if (bKeepDocId)
		{
			try
			{
				((SPItem)item)["_dlc_DocIdPersistId"] = true;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1731343161u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.High, "DocumentSet Import. Field '_dlc_DocIdPersistId' not found.");
			}
			try
			{
				((SPItem)item)["_dlc_DocIdIsMove"] = true;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(9039883u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.High, "DocumentSet Import. Field '_dlc_DocIdIsMove' not found.");
			}
		}
		else
		{
			try
			{
				DocumentIdProvider provider = DocumentId.GetProvider(item.Web);
				((SPItem)item)["_dlc_DocId"] = provider.GenerateDocumentId(item);
			}
			catch (InvalidOperationException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		if (properties == null)
		{
			return;
		}
		foreach (SPField item3 in (SPBaseCollection)item.ContentType.Fields)
		{
			SPField val3 = item3;
			if (val3.InternalName == "FileLeafRef" || val3.InternalName == "ContentTypeId" || val3.InternalName == "SelectFilename")
			{
				continue;
			}
			SPFieldLookup val4 = (SPFieldLookup)(object)((val3 is SPFieldLookup) ? val3 : null);
			if (val4 == null || !val4.IsDependentLookup)
			{
				object obj = properties[val3.Id];
				if (obj != null)
				{
					item[val3.Id] = obj;
				}
			}
		}
	}

	internal static Tuple<OfficialFileResult, string> PrepareForSubmission(SPOfficialFileHost targetHost)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		OfficialFileResult item = (OfficialFileResult)0;
		string item2 = null;
		Uri uri = ((targetHost == null) ? null : targetHost.OfficialFileUrl);
		if (uri == null || string.IsNullOrEmpty(uri.AbsoluteUri))
		{
			item = (OfficialFileResult)4;
			item2 = SPResource.GetString(CultureInfo.CurrentCulture, "OfficialFileSubmissionTargetEmpty", new object[0]);
		}
		return new Tuple<OfficialFileResult, string>(item, item2);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	internal OfficialFileResult HandleSubmissionPostProcessing(XmlDocument xmlDataResponse, SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode submissionMode, string submitter, out string strTempAdditionalInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between Unknown and I4
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		OfficialFileResult val = (OfficialFileResult)6;
		string text = string.Empty;
		XmlNode xmlNode = xmlDataResponse.SelectSingleNode("//ResultUrl");
		if (xmlNode != null)
		{
			text = HttpUtility.HtmlDecode(xmlNode.InnerText);
		}
		XmlNode xmlNode2 = xmlDataResponse.SelectSingleNode("//ResultCode");
		switch (xmlNode2.InnerText.ToUpperInvariant())
		{
		case "SUCCESS":
			val = (OfficialFileResult)0;
			break;
		case "MOREINFORMATION":
			text = GetDocumentUrl(text);
			val = (string.IsNullOrEmpty(text) ? ((OfficialFileResult)6) : ((OfficialFileResult)1));
			break;
		default:
			val = (OfficialFileResult)6;
			break;
		}
		SPAuditEventType val2 = (SPAuditEventType)(((object)targetHost.Action).Equals((object)(SPOfficialFileAction)0) ? 12 : 13);
		Item.Audit.WriteAuditEvent(val2, GetSubmissionModeString(submissionMode, submitter), "<SubmitFile><DocLocation>" + text + "</DocLocation><Explanation>" + targetHost.Explanation + "</Explanation></SubmitFile>");
		strTempAdditionalInfo = "<Info>";
		if ((int)val == 0 || (int)val == 1)
		{
			OfficialFileResult val3 = OfficialFilePostSubmitAction(targetHost, submissionMode, submitter, text);
			if ((int)val3 != 0)
			{
				string text2 = "<Error>" + (((object)targetHost.Action).Equals((object)(SPOfficialFileAction)1) ? SPResource.GetString(CultureInfo.CurrentCulture, "SendToOfficialFilePostSubmissionMoveError", new object[0]) : SPResource.GetString(CultureInfo.CurrentCulture, "SendToOfficialFilePostSubmissionLinkError", new object[0])) + "</Error>";
				ULS.SendTraceTag(2195649u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Post-submission action failed for docset {0}. Error:\n{1}", Folder.ServerRelativeUrl, text2);
				strTempAdditionalInfo += text2;
			}
		}
		strTempAdditionalInfo = strTempAdditionalInfo + "<Url>" + HttpUtility.HtmlEncode(text) + "</Url></Info>";
		return val;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	internal Tuple<OfficialFileResult, string> HandleSubmissionError(Exception e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		OfficialFileResult item = (OfficialFileResult)6;
		string item2 = null;
		if (e is DocSetTooBigForExportException)
		{
			item = (OfficialFileResult)4;
			item2 = SPResource.GetString(CultureInfo.CurrentCulture, "OfficialFileSubmissionTooBig", new object[0]);
		}
		else if (e is UnauthorizedAccessException)
		{
			item = (OfficialFileResult)11;
			item2 = SPResource.GetString(CultureInfo.CurrentCulture, "RequestAccessMessage1", new object[0]);
		}
		else
		{
			ULS.SendTraceTag(1344268u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Submission failed for docset {0}. Exception:\n{1}", Folder.ServerRelativeUrl, e.ToString());
		}
		return new Tuple<OfficialFileResult, string>(item, item2);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	public OfficialFileResult SendToOfficialFile(string strRecordSeries, out string strAdditionalInfo, SPOfficialFileHost targetHost, string submitter, SPOfficialFileSubmissionMode submissionMode)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("DocumentSet: SendToOfficialFile " + Item.Url, 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			return SendToOfficialFile(targetHost, submissionMode, submitter, strRecordSeries, null, out strAdditionalInfo);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal OfficialFileResult SendToOfficialFile(SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode submissionMode, string submitter, string strRecordSeries, List<RecordsRepositoryProperty> rgofp, out string strAdditionalInfo)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Invalid comparison between Unknown and I4
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between Unknown and I4
		SPWeb parentWeb = Folder.ParentWeb;
		Uri uri = new Uri(SubmissionPath.DecodedUrl, UriKind.Absolute);
		Tuple<OfficialFileResult, string> tuple = PrepareForSubmission(targetHost);
		OfficialFileResult val = tuple.Item1;
		strAdditionalInfo = tuple.Item2;
		if ((int)val == 0)
		{
			try
			{
				if (rgofp == null)
				{
					rgofp = RgofpFromListItem(Item, targetHost.Action);
				}
				OfficialFileResult tempResult = (OfficialFileResult)6;
				string strTempAdditionalInfo = string.Empty;
				val = SPFile.SendToOfficialFile(parentWeb, uri, Export(), rgofp?.ToArray(), strRecordSeries, targetHost.OfficialFileUrl, submitter, submissionMode, (CustomFileSubmissionPostProcessing)delegate(XmlDocument xmlDataResponse)
				{
					//IL_001e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0034: Unknown result type (might be due to invalid IL or missing references)
					//IL_0039: Unknown result type (might be due to invalid IL or missing references)
					tempResult = HandleSubmissionPostProcessing(xmlDataResponse, targetHost, submissionMode, submitter, out strTempAdditionalInfo);
				}, ref strAdditionalInfo);
				if ((int)val == 0 || (int)val == 1)
				{
					val = tempResult;
					if (!string.IsNullOrEmpty(strTempAdditionalInfo) && (int)val != 1)
					{
						strAdditionalInfo = strTempAdditionalInfo;
					}
				}
			}
			catch (Exception e)
			{
				Tuple<OfficialFileResult, string> tuple2 = HandleSubmissionError(e);
				val = tuple2.Item1;
				strAdditionalInfo = tuple2.Item2;
			}
		}
		return val;
	}

	internal static List<RecordsRepositoryProperty> RgofpFromListItem(SPListItem item, SPOfficialFileAction action)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		List<RecordsRepositoryProperty> propertiesForSubmission = SPOfficialFileHost.GetPropertiesForSubmission(item, action, true, (bool?)false);
		RecordsRepositoryProperty val = new RecordsRepositoryProperty();
		val.Name = "_ecm_IsDocSet";
		val.Value = "true";
		val.Type = "OfficialFileCustomType";
		val.Other = "";
		propertiesForSubmission.Add(val);
		return propertiesForSubmission;
	}

	private OfficialFileResult OfficialFilePostSubmitAction(SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode sMode, string userName, string documentUrl)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SPOfficialFileAction action = targetHost.Action;
		return (OfficialFileResult)((action - 1) switch
		{
			0 => OfficialFilePostSubmitMoveAction(), 
			1 => OfficialFilePostSubmitLinkAction(targetHost, sMode, userName, documentUrl), 
			_ => 0, 
		});
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private OfficialFileResult OfficialFilePostSubmitMoveAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		OfficialFileResult result = (OfficialFileResult)10;
		string url = Folder.Url;
		try
		{
			Folder.Delete();
			result = (OfficialFileResult)0;
		}
		catch (Exception ex)
		{
			if (ex is SPException)
			{
				ULS.SendTraceTag(943092328u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. SPException {1} on post submit move action", url, ex.Message);
			}
			else if (ex is UnauthorizedAccessException)
			{
				result = (OfficialFileResult)11;
				ULS.SendTraceTag(943092329u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. Access denied exception {1} on post submit move action", url, ex.Message);
			}
			else
			{
				ULS.SendTraceTag(943092330u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. Unknown Exception {1} on post submit move action", url, ex.Message);
			}
		}
		return result;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "10e61772-10a9-4c2b-b860-1db26934497c" })]
	private OfficialFileResult OfficialFilePostSubmitLinkAction(SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode sMode, string userName, string documentUrl)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		OfficialFileResult result = (OfficialFileResult)12;
		string url = Folder.Url;
		if (string.IsNullOrEmpty(documentUrl))
		{
			ULS.SendTraceTag(943092333u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. Stub could not be generated during 'move and link' action", url);
			return result;
		}
		string title = ParentList.Title;
		try
		{
			string text = GenerateStubFileContent(ParentList.ParentWeb, title, url, documentUrl, targetHost.Explanation, DateTime.Now.ToString(CultureInfo.CurrentCulture), sMode, userName);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(943092334u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. Stub could not be generated for static url {1} during 'move and link' action", url, documentUrl);
				return result;
			}
			try
			{
				ContentIterator contentIterator = new ContentIterator();
				contentIterator.ProcessItemsInFolder(Item.ParentList, Folder, fRecursive: false, fIncludeFolderItems: false, fIterateInReverseOrder: true, delegate(SPListItem item)
				{
					((SPItem)item).Delete();
				}, null);
				Item.IconOverlay = "linkoverlay.gif";
				Item.Properties[CommonUtility.StubPropertyKey] = bool.TrueString;
				((SPItem)Item).Update();
				SPFileCollectionAddParameters val = new SPFileCollectionAddParameters();
				val.RequireWebFilePermissions = false;
				if (ShouldUseStreamWriterKillSwitch())
				{
					using MemoryStream memoryStream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
					streamWriter.Write(text);
					streamWriter.Flush();
					Folder.Files.Add("linkstub.aspx", (Stream)memoryStream, val);
				}
				else
				{
					Folder.Files.Add("linkstub.aspx", Encoding.UTF8.GetBytes(text), val);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943092335u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. Stub could not be generated during 'move and link' action because of exception {1}", url, ex.Message);
			}
			result = (OfficialFileResult)0;
			ULS.SendTraceTag(943092336u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet {0} was successfully submitted and then replaced with a stub", url);
		}
		catch (Exception ex2)
		{
			result = (OfficialFileResult)12;
			if (ex2 is SPException)
			{
				ULS.SendTraceTag(943092337u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. SPException {1} on post submit 'move and link' action", url, ex2.Message);
			}
			else if (ex2 is UnauthorizedAccessException)
			{
				result = (OfficialFileResult)11;
				ULS.SendTraceTag(943092338u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. Access denied exception {1} on post submit 'move and link' action", url, ex2.Message);
			}
			else
			{
				ULS.SendTraceTag(943092339u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSet {0} was successfully submitted. Unknown Exception {1} on post submit 'move and link' action", url, ex2.Message);
			}
		}
		return result;
	}

	private static string GetSubmissionModeString(SPOfficialFileSubmissionMode sMode, string userName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return (int)sMode switch
		{
			1 => SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModePolicy;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), 
			2 => SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeWorkflow;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), 
			0 => string.Format(Thread.CurrentThread.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeManual;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), new object[1] { userName }), 
			_ => string.Empty, 
		};
	}

	internal static SPContentType GetShadowFromDocSetContentType(SPWeb web, SPContentType ctDocSet)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		string text = ctDocSet.XmlDocuments["http://schemas.microsoft.com/office/documentsets/shadowlink" + ((object)ctDocSet.Id/*cast due to .constrained prefix*/).ToString()];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, text);
		XmlElement documentElement = xmlDocument.DocumentElement;
		string value = documentElement.Attributes["ShadowID"].Value;
		SPContentType val = null;
		return web.AvailableContentTypes[new SPContentTypeId(value)];
	}

	internal static bool IsShadowContentType(SPContentType ct)
	{
		string value = ct.XmlDocuments["http://schemas.microsoft.com/office/documentsets/shadowbacklink"];
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		return true;
	}

	internal static SPContentType GetDocSetContentTypeFromShadow(SPWeb web, SPContentType ctShadow)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		string text = ctShadow.XmlDocuments["http://schemas.microsoft.com/office/documentsets/shadowbacklink"];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, text);
		XmlElement documentElement = xmlDocument.DocumentElement;
		string value = documentElement.Attributes["DocSetID"].Value;
		SPContentType val = null;
		return web.AvailableContentTypes[new SPContentTypeId(value)];
	}

	internal static SPContentType CreateDocSetShadowContentType(SPWeb web, SPContentType ctDocSet)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = web.AvailableContentTypes[SPBuiltInContentTypeId.Document];
		ctDocSet = web.AvailableContentTypes[ctDocSet.Id];
		ctDocSet = ctDocSet.ParentWeb.ContentTypes[ctDocSet.Id];
		SPContentType val2 = null;
		string text = string.Format(web.Locale, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetShadow_Name, web.Locale), new object[1] { ctDocSet.Name });
		val2 = web.ContentTypes[text];
		if (val2 == null)
		{
			val2 = web.ContentTypes.Add(new SPContentType(val, web.ContentTypes, text));
			val2.Group = "_Hidden";
		}
		SyncShadowContentType(ctDocSet, val2);
		string strXml = string.Concat("<sl:ShadowLink xmlns:sl='http://schemas.microsoft.com/office/documentsets/shadowlink", ((object)ctDocSet.Id/*cast due to .constrained prefix*/).ToString(), "' ShadowID='", val2.Id, "' />");
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, strXml);
		bool readOnly = ctDocSet.ReadOnly;
		try
		{
			if (readOnly)
			{
				ctDocSet.ReadOnly = false;
			}
			ctDocSet.XmlDocuments.Delete("http://schemas.microsoft.com/office/documentsets/shadowlink" + ((object)ctDocSet.Id/*cast due to .constrained prefix*/).ToString());
			ctDocSet.XmlDocuments.Add(xmlDocument);
			ctDocSet.Update(false);
		}
		finally
		{
			if (readOnly)
			{
				ctDocSet.ReadOnly = true;
				ctDocSet.Update(false);
			}
		}
		strXml = string.Concat("<sl:ShadowBackLink xmlns:sl='http://schemas.microsoft.com/office/documentsets/shadowbacklink' DocSetID='", ctDocSet.Id, "' />");
		xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, strXml);
		val2.XmlDocuments.Delete("http://schemas.microsoft.com/office/documentsets/shadowbacklink");
		val2.XmlDocuments.Add(xmlDocument);
		val2.Description = string.Format(web.Locale, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetShadow_Description, web.Locale), new object[1] { ctDocSet.Name });
		val2.Update();
		return val2;
	}

	internal static void SyncShadowContentType(SPContentType source, SPContentType target)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		bool flag = false;
		foreach (SPField item in (SPBaseCollection)source.Fields)
		{
			SPField val = item;
			if (val.ReadOnlyField)
			{
				continue;
			}
			SPFieldLink val2 = null;
			val2 = target.FieldLinks[val.Id];
			if (val2 == null)
			{
				val2 = new SPFieldLink(val);
				target.FieldLinks.Add(val2);
				flag = true;
				ULS.SendTraceTag(1717776432u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet RecordCenter ContentType sync. FieldLink {0} added to Content Type {1} on the DropOff list of web {2}", val.InternalName, target.Name, target.ParentWeb.Url);
				continue;
			}
			if (val.Required != val2.Required)
			{
				val2.Required = val.Required;
				flag = true;
			}
			if (val.Hidden != val2.Hidden)
			{
				val2.Hidden = val.Hidden;
				flag = true;
			}
		}
		foreach (SPField item2 in (SPBaseCollection)target.Fields)
		{
			SPField val3 = item2;
			if (!val3.ReadOnlyField)
			{
				SPFieldLink val4 = null;
				val4 = source.FieldLinks[val3.Id];
				if (val4 == null)
				{
					target.FieldLinks.Delete(val3.Id);
					flag = true;
					ULS.SendTraceTag(1717776433u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet RecordCenter ContentType sync. FieldLink {0} removed from Content Type {1} on the DropOff list of web {2}", val3.InternalName, target.Name, target.ParentWeb.Url);
				}
			}
		}
		if (flag)
		{
			target.Update(true);
			ULS.SendTraceTag(1667970417u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet RecordCenter ContentType sync. Content Type {0} from the DropOff list of web {1} was updated", target.Name, target.ParentWeb.Url);
		}
	}

	private static string GenerateStubFileContent(SPWeb web, string listname, string fileName, string documentUrl, string moveExplanation, string moveDate, SPOfficialFileSubmissionMode submissionMode, string userName)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Uri result = null;
		if (string.IsNullOrEmpty(documentUrl))
		{
			return string.Empty;
		}
		if (!Uri.TryCreate(documentUrl, UriKind.RelativeOrAbsolute, out result))
		{
			ULS.SendTraceTag(943092340u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "Incorrect Static url {0} on post submit 'move and link' action", documentUrl);
			return string.Empty;
		}
		string submissionModeString = GetSubmissionModeString(submissionMode, userName);
		string format = "<%@ Page Language=\"C#\" MasterPageFile=\"~masterurl/default.master\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"InputFormSection\" src=\"~/_controltemplates{7}/InputFormSection.ascx\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"InputFormControl\" src=\"~/_controltemplates{7}/InputFormControl.ascx\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"ButtonSection\" src=\"~/_controltemplates{7}/ButtonSection.ascx\" %>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageImage\" runat=\"server\">\r\n                                <IMG SRC=\"/_layouts{7}/images/blank.gif\" width=1 height=1 alt=\"\">\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderLeftNavBar\" runat=\"server\"/>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageTitle\" runat=\"server\">{0}-{1}</asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageTitleInTitleArea\" runat=\"server\">{0}:{1}</asp:Content>\r\n                            <asp:content contentplaceholderid=\"PlaceHolderMain\" runat=\"server\">\r\n                                <table>\r\n                                  <tr>\r\n                                    <td><img src=\"/_layouts{7}/images/{2}\" alt=\"\"/></td><td align=\"center\" valign=\"middle\"><h3 class=\"ms-standardheader\"><asp:Literal Text=\"<%$Resources:wss,OfficialFile_StubHeader%>\" runat=server/></h3></td>\r\n                                  </tr>\r\n                                </table>\r\n                                <table width=\"100%\" class=\"propertysheet\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\">\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldLocation%>\">\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\"><a href=\"{3}\">{3}</a></td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldReason%>\" >\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{4}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldMoveDate%>\" >\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{5}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldMoveInitiator%>\" >\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{6}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                </TABLE>\r\n                            </asp:content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleLeftBorder\" runat=\"server\">\r\n                            <table cellpadding=0 height=100% width=100% cellspacing=0>\r\n                             <tr><td class=\"ms-areaseparatorleft\"><IMG SRC=\"/_layouts{7}/images/blank.gif\" width=1 height=1 alt=\"\"></td></tr>\r\n                            </table>\r\n                            </asp:Content><asp:Content ContentPlaceHolderId=\"PlaceHolderBodyAreaClass\" runat=\"server\">\r\n                            <style type=\"text/css\">\r\n                            .ms-bodyareaframe {{\r\n                                padding: 8px;\r\n                                border: none;\r\n                            }}\r\n                            </style>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderBodyLeftBorder\" runat=\"server\">\r\n                            <div class='ms-areaseparatorleft'><IMG SRC=\"/_layouts{7}/images/blank.gif\" width=8 height=100% alt=\"\"></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleRightMargin\" runat=\"server\">\r\n                            <div class='ms-areaseparatorright'><IMG SRC=\"/_layouts{7}/images/blank.gif\" width=8 height=100% alt=\"\"></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderBodyRightMargin\" runat=\"server\">\r\n                            <div class='ms-areaseparatorright'><IMG SRC=\"/_layouts{7}/images/blank.gif\" width=8 height=100% alt=\"\"></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleAreaSeparator\" runat=\"server\"/> ";
		object[] args = new object[8]
		{
			listname,
			fileName,
			"lg_linkoverlay.png",
			result.AbsoluteUri,
			SPHttpUtility.HtmlEncode(moveExplanation),
			moveDate,
			SPHttpUtility.HtmlEncode(submissionModeString),
			(web.Site.CompatibilityLevel >= 15) ? ("/" + web.Site.CompatibilityLevel.ToString(CultureInfo.InvariantCulture)) : string.Empty
		};
		return string.Format(CultureInfo.InvariantCulture, format, args);
	}

	private static string GetDocumentUrl(string resultUrl)
	{
		string result = resultUrl;
		if (string.IsNullOrEmpty(resultUrl))
		{
			return result;
		}
		if (!Uri.TryCreate(resultUrl, UriKind.Absolute, out var result2))
		{
			return result;
		}
		string query = result2.Query;
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
		string text = nameValueCollection.Get("Lnk");
		if (string.IsNullOrEmpty(text))
		{
			nameValueCollection.Get("Fnl");
		}
		if (!string.IsNullOrEmpty(text) && Uri.TryCreate(text, UriKind.Absolute, out result2))
		{
			result = result2.AbsoluteUri;
		}
		return result;
	}
}
