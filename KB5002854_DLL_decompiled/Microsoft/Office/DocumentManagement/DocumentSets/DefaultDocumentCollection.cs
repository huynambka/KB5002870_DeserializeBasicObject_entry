using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[ClientCallableType(ServerTypeId = "36D215C9-7F02-426F-9689-E08BEA511D74", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, CollectionChildItemType = typeof(DefaultDocument))]
public class DefaultDocumentCollection : IEnumerable<DefaultDocument>, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private IEnumerator m_htEnumerator;

		object IEnumerator.Current => ((KeyValuePair<int, DefaultDocument>)m_htEnumerator.Current).Value;

		internal Enumerator(SortedList<int, DefaultDocument> sl)
		{
			m_htEnumerator = sl.GetEnumerator();
		}

		bool IEnumerator.MoveNext()
		{
			return m_htEnumerator.MoveNext();
		}

		void IEnumerator.Reset()
		{
			m_htEnumerator.Reset();
		}
	}

	private string m_strXml = string.Empty;

	private bool m_bDirty;

	private SPContentType m_ct;

	private DocumentSetTemplate m_docsetT;

	private SortedList<int, DefaultDocument> m_slDefDocs;

	private DateTime m_LastModified = DateTime.MinValue;

	private bool m_AddSetName = true;

	private int iNextKey;

	private static Guid s_guidUseSPResourcePath = new Guid("{E13EBC93-65E1-413B-B304-33E905B983CC}");

	public bool AddSetName
	{
		get
		{
			return m_AddSetName;
		}
		set
		{
			m_AddSetName = value;
			m_bDirty = true;
		}
	}

	public DateTime LastModified => m_LastModified;

	internal bool IsDirty => m_bDirty;

	public int Count => m_slDefDocs.Count;

	internal DefaultDocumentCollection(DocumentSetTemplate docsetT, SPContentType ctDocSet)
	{
		m_slDefDocs = new SortedList<int, DefaultDocument>();
		m_ct = ctDocSet;
		m_docsetT = docsetT;
		m_strXml = ctDocSet.XmlDocuments["http://schemas.microsoft.com/office/documentsets/defaultdocuments"];
		FetchCollection();
	}

	private void FetchCollection()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(m_strXml))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_strXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		DateTime.TryParse(documentElement.Attributes["LastModified"].Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out m_LastModified);
		if (!bool.TryParse(documentElement.Attributes["AddSetName"].Value, out m_AddSetName))
		{
			m_AddSetName = true;
		}
		SPContentTypeId ctId = default(SPContentTypeId);
		foreach (XmlNode childNode in documentElement.ChildNodes)
		{
			string value = childNode.Attributes["idContentType"].Value;
			((SPContentTypeId)(ref ctId))._002Ector(value);
			string value2 = childNode.Attributes["name"].Value;
			DefaultDocument value3 = new DefaultDocument(m_ct, value2, ctId);
			m_slDefDocs.Add(iNextKey++, value3);
		}
	}

	private bool FCanDefaultDocumentBeAdded(SPContentTypeId ctIdToBeAdded)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AllowedContentTypeCollection allowedContentTypes = m_docsetT.AllowedContentTypes;
		foreach (SPContentTypeId item in allowedContentTypes)
		{
			if (ctIdToBeAdded == item)
			{
				return true;
			}
		}
		return false;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[PoundPercentUnsafe("Use Add(SPResourcePath documentPath, SPContentTypeId ctId, byte[] content) instead", "b81cd8bc-d211-473c-ad19-50b77d66bca2")]
	public DefaultDocument Add(string name, SPContentTypeId ctId, byte[] content)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath documentPath = SPResourcePath.FromLegacyUrl(name);
		return Add(documentPath, ctId, content);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[SuppressPoundPercentUnsafeRef(new string[] { "54f8f5ef-a689-4fe9-a51c-15d08dab5377", "0ddeba9e-e53e-456c-a84f-9d371e2b5958" })]
	public DefaultDocument Add(SPResourcePath documentPath, SPContentTypeId ctId, byte[] content)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		DefaultDocument defaultDocument = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DefaultDocumentCollection.AddKillSwitchId")) ? new DefaultDocument(m_ct, documentPath.DecodedUrl, ctId) : new DefaultDocument(m_ct, documentPath, ctId));
		if (!FCanDefaultDocumentBeAdded(ctId))
		{
			throw new InvalidOperationException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetTemplateException_CTNotOnTheAllowedList, CultureInfo.CurrentUICulture));
		}
		if (!m_slDefDocs.ContainsValue(defaultDocument))
		{
			SPFolder resourceFolder = m_ct.ResourceFolder;
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DefaultDocumentCollection.AddKillSwitchId"))
				{
					SPFileCollectionAddParameters val2 = new SPFileCollectionAddParameters();
					val2.Overwrite = true;
					resourceFolder.Files.Add(defaultDocument.DocumentPath, content, val2);
				}
				else
				{
					resourceFolder.Files.Add(defaultDocument.Name, content, true);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			m_slDefDocs.Add(iNextKey++, defaultDocument);
			m_bDirty = true;
			return defaultDocument;
		}
		throw new InvalidOperationException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetTemplateException_DefaultDocumentWithTheSameName, CultureInfo.CurrentUICulture));
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[PoundPercentUnsafe("Use ChangeContentTypeForDocument(string name, SPContentTypeId contentTypeId) instead", "7aacec2e-9c79-4dbd-a56d-dd6ced70cb47")]
	public bool ChangeContentTypeForDocument(string name, SPContentTypeId contentTypeId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		SPResourcePath documentPath = SPResourcePath.FromLegacyUrl(name);
		return ChangeContentTypeForDocument(documentPath, contentTypeId);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool ChangeContentTypeForDocument(SPResourcePath documentPath, SPContentTypeId contentTypeId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (SPResourcePath.IsNullOrEmpty(documentPath))
		{
			throw new ArgumentNullException("documentPath");
		}
		for (int i = 0; i < m_slDefDocs.Count; i++)
		{
			if (m_slDefDocs.Values[i].DocumentPath.Equals(documentPath))
			{
				if (m_slDefDocs.Values[i].ContentTypeId == contentTypeId)
				{
					return false;
				}
				m_slDefDocs.Values[i].ContentTypeId = contentTypeId;
				m_bDirty = true;
				return true;
			}
		}
		throw new ArgumentOutOfRangeException("documentPath");
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	[PoundPercentUnsafe("Use Remove(string name) instead", "63f06bab-cd87-4ed0-aca8-33c5cb8c55ce")]
	public void Remove(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		SPResourcePath documentPath = SPResourcePath.FromLegacyUrl(name);
		Remove(documentPath);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Remove(SPResourcePath documentPath)
	{
		//IL_0082: Expected O, but got Unknown
		if (documentPath == (SPResourcePath)null)
		{
			throw new ArgumentNullException("documentPath");
		}
		for (int i = 0; i < m_slDefDocs.Count; i++)
		{
			if (SPResourcePath.Equals(m_slDefDocs.Values[i].DocumentPath, documentPath))
			{
				SPFolder resourceFolder = m_ct.ResourceFolder;
				try
				{
					SPFile val = resourceFolder.Files[documentPath.DecodedUrl];
					val.Delete();
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(8914914u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.High, "DefaultDocumentCollection Remove can't find default document for a content type. Content type definition corrupted. Remove reference to file.");
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendTraceTag(926366074u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "DefaultDocumentCollection Remove {0} throws exception: {1}. Stacktrace: {2}.", documentPath.DecodedUrl, ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
					throw;
				}
				catch (Exception ex4)
				{
					ULS.ShipAssertTag(926376240u, ULSCat.msoulscat_DLC_DocumentSets, true, "DefaultDocumentCollection Remove {0} throws unexpected exception: {1}. Stacktrace: {2}.", documentPath.DecodedUrl, ex4.Message, ex4.StackTrace);
					throw;
				}
				m_slDefDocs.RemoveAt(i);
				m_bDirty = true;
				break;
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "54f8f5ef-a689-4fe9-a51c-15d08dab5377" })]
	internal void Save()
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		string strXml = "<dd:DefaultDocuments xmlns:dd='http://schemas.microsoft.com/office/documentsets/defaultdocuments' />";
		XmlDocument xmlDocument = new XmlDocument();
		CommonUtility.LoadXmlString(xmlDocument, strXml);
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("LastModified");
		documentElement.Attributes.Append(xmlAttribute);
		m_LastModified = DateTime.UtcNow;
		xmlAttribute.Value = m_LastModified.ToString(CultureInfo.InvariantCulture);
		XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("AddSetName");
		documentElement.Attributes.Append(xmlAttribute2);
		xmlAttribute2.Value = AddSetName.ToString();
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				DefaultDocument defaultDocument = (DefaultDocument)enumerator.Current;
				XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "DefaultDocument", null);
				documentElement.AppendChild(xmlNode);
				XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("name");
				xmlNode.Attributes.Append(xmlAttribute3);
				xmlAttribute3.Value = defaultDocument.FolderPath.DecodedUrl + defaultDocument.Name;
				XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("idContentType");
				xmlNode.Attributes.Append(xmlAttribute4);
				xmlAttribute4.Value = ((object)defaultDocument.ContentTypeId/*cast due to .constrained prefix*/).ToString();
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		m_ct.XmlDocuments.Delete("http://schemas.microsoft.com/office/documentsets/defaultdocuments");
		m_ct.XmlDocuments.Add(xmlDocument);
	}

	public IEnumerator GetEnumerator()
	{
		return new Enumerator(m_slDefDocs);
	}

	IEnumerator<DefaultDocument> IEnumerable<DefaultDocument>.GetEnumerator()
	{
		return GetEnumerator() as IEnumerator<DefaultDocument>;
	}
}
