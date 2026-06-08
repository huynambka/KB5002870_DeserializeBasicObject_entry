using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyCollection : ICollection, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private PolicyCollection m_Base;

		private int m_Index;

		object IEnumerator.Current => m_Base[m_Index];

		internal Enumerator(PolicyCollection policyCollection)
		{
			m_Base = policyCollection;
			m_Index = -1;
		}

		bool IEnumerator.MoveNext()
		{
			m_Index++;
			if (m_Base.IsDirty)
			{
				throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
			}
			return m_Index < m_Base.Count;
		}

		void IEnumerator.Reset()
		{
			m_Index = -1;
		}
	}

	private SPSite m_site;

	private SPFolder m_folder;

	private int m_Count;

	private bool m_IsDirty;

	private Policy[] m_arrPolicy;

	private string[] m_arrPolicyId;

	public Policy this[string Id]
	{
		get
		{
			EnsureLatestData();
			if (m_arrPolicyId == null)
			{
				return null;
			}
			for (int i = 0; i < m_Count; i++)
			{
				if (m_arrPolicyId[i] == Id)
				{
					return this[i];
				}
			}
			return null;
		}
	}

	public Policy this[int index]
	{
		get
		{
			if (m_arrPolicy == null)
			{
				return null;
			}
			return m_arrPolicy[index];
		}
	}

	public int Count
	{
		get
		{
			EnsureLatestData();
			return m_Count;
		}
	}

	public bool IsDirty => m_IsDirty;

	public bool IsSynchronized => false;

	public object SyncRoot => this;

	private static SPFolder GetRootFolder(SPSite site, bool bCreate)
	{
		return SPFolderHierarchy.GetSiteCollectionResourceFolder(site, "_PolicyCatalog", bCreate);
	}

	internal PolicyCollection(SPSite site)
	{
		m_site = site;
		m_IsDirty = true;
		EnsureLatestData();
	}

	private void EnsureLatestData()
	{
		if (!m_IsDirty)
		{
			return;
		}
		m_folder = GetRootFolder(m_site, bCreate: false);
		m_Count = 0;
		m_arrPolicy = null;
		m_arrPolicyId = null;
		if (m_folder != null && m_folder.Files != null)
		{
			m_Count = ((SPBaseCollection)m_folder.Files).Count;
			m_arrPolicy = new Policy[m_Count];
			m_arrPolicyId = new string[m_Count];
			for (int i = 0; i < m_Count; i++)
			{
				SPFile val = m_folder.Files[i];
				m_arrPolicy[i] = new Policy(m_site, val, null);
				m_arrPolicy[i].SetLocal(bLocal: false);
				m_arrPolicyId[i] = val.Name;
			}
		}
		m_IsDirty = false;
	}

	public static void Add(SPSite site, string xmlManifest)
	{
		Policy.ValidateManifest(xmlManifest);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlManifest)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("p", "office.server.policy");
		string value = xmlDocument.SelectSingleNode("p:Policy", xmlNamespaceManager).Attributes["id"].Value;
		SPFolder rootFolder = GetRootFolder(site, bCreate: true);
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		rootFolder.Files.Add(value, uTF8Encoding.GetBytes(xmlManifest), false);
		Utility.WriteAuditEvent(site.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyTemplateCreated, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data>{0}</data>", new object[1] { xmlManifest }));
	}

	public static void Delete(SPSite site, string Id)
	{
		SPFolder rootFolder = GetRootFolder(site, bCreate: false);
		rootFolder.Files.Delete(Id);
		Utility.WriteAuditEvent(site.Audit, PolicyResourceManager.Ids.AuditEvent_PolicyTemplateDeleted, PolicyResourceManager.Ids.AuditSource_Policy, string.Format(CultureInfo.InvariantCulture, "<data>{0}</data>", new object[1] { Id }));
	}

	public void CopyTo(Array array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (array.Rank != 1 || Count + index > array.Length)
		{
			throw new ArgumentException("array");
		}
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public IEnumerator GetEnumerator()
	{
		if (m_IsDirty)
		{
			EnsureLatestData();
		}
		return new Enumerator(this);
	}
}
