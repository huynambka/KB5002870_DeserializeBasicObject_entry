using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[ClientCallableType(ServerTypeId = "1554AF8C-7213-418C-A4A8-B06E7603C68A", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class DocumentSetTemplate
{
	internal SPContentType m_ct;

	private SharedFieldCollection m_collectionSF;

	private AllowedContentTypeCollection m_collectionACT;

	private DefaultDocumentCollection m_collectionDD;

	private WelcomePageFieldCollection m_collectionWPF;

	private bool m_bWelcomePageViewChanged;

	public static SPContentTypeId Id => DlcContentTypeIds.DocumentSet;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SharedFieldCollection SharedFields
	{
		get
		{
			if (m_collectionSF == null)
			{
				m_collectionSF = new SharedFieldCollection(m_ct);
			}
			return m_collectionSF;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public AllowedContentTypeCollection AllowedContentTypes
	{
		get
		{
			if (m_collectionACT == null)
			{
				m_collectionACT = new AllowedContentTypeCollection(this, m_ct);
			}
			return m_collectionACT;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DefaultDocumentCollection DefaultDocuments
	{
		get
		{
			if (m_collectionDD == null)
			{
				m_collectionDD = new DefaultDocumentCollection(this, m_ct);
			}
			return m_collectionDD;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public WelcomePageFieldCollection WelcomePageFields
	{
		get
		{
			if (m_collectionWPF == null)
			{
				m_collectionWPF = new WelcomePageFieldCollection(m_ct);
			}
			return m_collectionWPF;
		}
	}

	public SPView WelcomePageView
	{
		get
		{
			if (m_ct.ParentList == null)
			{
				return null;
			}
			string text = m_ct.XmlDocuments["http://schemas.microsoft.com/office/documentsets/welcomepageview"];
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			string text2 = ((documentElement.Attributes["ViewId"] != null) ? documentElement.Attributes["ViewId"].Value : null);
			if (string.IsNullOrEmpty(text2))
			{
				return null;
			}
			try
			{
				Guid guid = new Guid(text2);
				return m_ct.ParentList.Views[guid];
			}
			catch
			{
				return null;
			}
		}
		set
		{
			if (value != null)
			{
				string strXml = "<wpv:WelcomePageView xmlns:wpv='http://schemas.microsoft.com/office/documentsets/welcomepageview' />";
				XmlDocument xmlDocument = new XmlDocument();
				CommonUtility.LoadXmlString(xmlDocument, strXml);
				XmlElement documentElement = xmlDocument.DocumentElement;
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("ViewId");
				documentElement.Attributes.Append(xmlAttribute);
				xmlAttribute.Value = value.ID.ToString();
				m_ct.XmlDocuments.Delete("http://schemas.microsoft.com/office/documentsets/welcomepageview");
				m_ct.XmlDocuments.Add(xmlDocument);
				m_bWelcomePageViewChanged = true;
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static SPContentTypeId GetContentTypeId()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return DlcContentTypeIds.DocumentSet;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static DocumentSetTemplate GetDocumentSetTemplate(SPContentType ct)
	{
		return new DocumentSetTemplate(ct);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static bool IsChildOfDocumentSetContentType(SPContentType ct)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (ct != null)
		{
			SPContentTypeId id = ct.Id;
			result = ((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.DocumentSet);
		}
		return result;
	}

	private DocumentSetTemplate(SPContentType ct)
	{
		m_ct = ct;
	}

	internal unsafe static void UpdateSyndicatedCt(SPSite site, SPContentTypeId ctid, bool updateChildren)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		SPWeb web = site.OpenWeb();
		string workItemPayload = null;
		Guid parentListId = Guid.Empty;
		string text = (updateChildren ? bool.TrueString : bool.FalseString);
		workItemPayload = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", "ALL", text, ((object)(*(SPContentTypeId*)(&ctid))/*cast due to .constrained prefix*/).ToString(), parentListId);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(site.ID);
			ULS.SendTraceTag(1835429429u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSet TemplateUpdate for {0}: add work item", ctid);
			val.AddWorkItem(Guid.Empty, DateTime.Now.ToUniversalTime(), DocumentSetTemplateUpdateJobDefinition.DocumentSetTemplateUpdateWorkItemGuid, web.ID, parentListId, 1, false, Guid.Empty, Guid.Empty, ((SPMember)web.CurrentUser).ID, (byte[])null, workItemPayload, Guid.Empty);
			val.Close();
		});
	}

	internal void ProvisionLists()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		CodeToRunElevated val = null;
		if (m_ct.ParentList != null)
		{
			return;
		}
		ULS.SendTraceTag(1630694253u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSetTemplate ProvisionLists on Update for {0}: start", ((object)m_ct.Id/*cast due to .constrained prefix*/).ToString());
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_001d: Expected O, but got Unknown
					//IL_003d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0042: Unknown result type (might be due to invalid IL or missing references)
					//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
					//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
					SPWeb parentWeb = m_ct.ParentWeb;
					SPSite val2 = new SPSite(parentWeb.Site.ID);
					ULS.SendTraceTag(1630694254u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSetTemplate ProvisionLists for {0} on {1}: add work item", ((object)m_ct.Id/*cast due to .constrained prefix*/).ToString(), parentWeb.Url);
					val2.AddWorkItem(Guid.Empty, DateTime.Now.ToUniversalTime(), DocumentSetMetadataSyncJobDefinition.DocumentSetMetadataSyncWorkItemGuid, parentWeb.ID, parentWeb.ID, -1, false, Guid.Empty, Guid.Empty, ((SPMember)parentWeb.CurrentUser).ID, (byte[])null, ((object)m_ct.Id/*cast due to .constrained prefix*/).ToString(), Guid.Empty);
					val2.Close();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1630694255u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DocumentSetTemplate ProvisionLists for {0} on {1} : throws exception: {2}. Stacktrace: {3}.", ((object)m_ct.Id/*cast due to .constrained prefix*/).ToString(), m_ct.ParentWeb.Url, ex.Message, ex.StackTrace);
			throw;
		}
		ULS.SendTraceTag(1630694256u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "DocumentSetTemplate ProvisionLists on Update for {0}: end", ((object)m_ct.Id/*cast due to .constrained prefix*/).ToString());
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Update(bool bPushDown)
	{
		bool flag = m_ct.ParentList == null;
		bool flag2 = false;
		if (AllowedContentTypes.IsDirty)
		{
			AllowedContentTypes.Save(bPushDown);
			flag2 = true;
		}
		if (SharedFields.IsDirty)
		{
			SharedFields.Save(bPushDown);
			flag2 = true;
		}
		if (DefaultDocuments.IsDirty)
		{
			DefaultDocuments.Save();
			flag2 = true;
		}
		if (WelcomePageFields.IsDirty)
		{
			WelcomePageFields.Save();
			flag2 = true;
		}
		if (flag2 | m_bWelcomePageViewChanged)
		{
			m_ct.Update(flag && bPushDown, false);
			if (flag && bPushDown)
			{
				ProvisionLists();
			}
		}
		else if (flag && bPushDown)
		{
			m_ct.Update(true, false);
		}
	}

	internal static string GetWelcomePageName(SPContentTypeId ctId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetWelcomePagePath(ctId).DecodedUrl;
	}

	internal static SPResourcePath GetWelcomePagePath(SPContentTypeId ctId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		string text = DocumentSetCommonConstants.WelcomePageNames[DlcContentTypeIds.DocumentSet];
		if (DocumentSetCommonConstants.WelcomePageNames.ContainsKey(ctId))
		{
			text = DocumentSetCommonConstants.WelcomePageNames[ctId];
		}
		else if (((SPContentTypeId)(ref ctId)).IsChildOf(DlcContentTypeIds.VideoSet))
		{
			text = DocumentSetCommonConstants.WelcomePageNames[DlcContentTypeIds.VideoSet];
		}
		return SPResourcePath.FromDecodedUrl(text);
	}
}
