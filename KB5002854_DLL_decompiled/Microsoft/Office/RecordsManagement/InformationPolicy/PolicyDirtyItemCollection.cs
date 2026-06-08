using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class PolicyDirtyItemCollection : ICollection, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private PolicyDirtyItemCollection m_Base;

		private int m_Index;

		object IEnumerator.Current => m_Base[m_Index];

		internal Enumerator(PolicyDirtyItemCollection policyDirtyItemCollection)
		{
			m_Base = policyDirtyItemCollection;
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

	private const string nsXmlPolicyChangesBag = "microsoft.office.server.policy.changes";

	private Policy m_policy;

	private SPContentType m_ct;

	private XmlDocument m_xmlDirtyItems;

	internal DirtyItemOp this[string policyFeatureId]
	{
		get
		{
			XmlNode policyFeatureNode = GetPolicyFeatureNode(policyFeatureId);
			if (policyFeatureNode == null)
			{
				return DirtyItemOp.None;
			}
			XmlAttribute xmlAttribute = policyFeatureNode.Attributes["op"];
			return (DirtyItemOp)Enum.Parse(typeof(DirtyItemOp), xmlAttribute.Value);
		}
	}

	internal string this[int index]
	{
		get
		{
			if (index < 0 || index >= m_xmlDirtyItems.DocumentElement.ChildNodes.Count)
			{
				return null;
			}
			XmlNode xmlNode = m_xmlDirtyItems.DocumentElement.ChildNodes[index];
			return xmlNode.Name;
		}
	}

	public int Count => m_xmlDirtyItems.DocumentElement.ChildNodes.Count;

	public bool IsDirty => false;

	public bool IsSynchronized => false;

	public object SyncRoot => this;

	internal PolicyDirtyItemCollection(Policy policy)
	{
		m_policy = policy;
		m_ct = policy.m_ct;
	}

	internal PolicyDirtyItemCollection(SPContentType ct)
	{
		m_ct = ct;
	}

	internal bool Init(bool bCreateIfEmpty)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		string text = "<PolicyDirtyBag xmlns='microsoft.office.server.policy.changes' />";
		if (m_ct == null)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			try
			{
				SPFile val = GetRootFolder(m_policy.Site).Files["PDB" + ((m_policy.m_ct == null) ? m_policy.Id : ((object)m_policy.m_ct.Id/*cast due to .constrained prefix*/).ToString())];
				string s = uTF8Encoding.GetString(val.OpenBinary());
				m_xmlDirtyItems = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				m_xmlDirtyItems.Load(xmlTextReader);
			}
			catch
			{
				if (bCreateIfEmpty)
				{
					SPFile val2 = GetRootFolder(m_policy.Site).Files.Add("PDB" + ((m_policy.m_ct == null) ? m_policy.Id : ((object)m_policy.m_ct.Id/*cast due to .constrained prefix*/).ToString()), uTF8Encoding.GetBytes(text), false);
					string s2 = uTF8Encoding.GetString(val2.OpenBinary());
					m_xmlDirtyItems = new XmlDocument();
					using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(s2)))
					{
						xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
						m_xmlDirtyItems.Load(xmlTextReader2);
					}
					return true;
				}
				return false;
			}
			return true;
		}
		string text2 = m_ct.XmlDocuments["microsoft.office.server.policy.changes"];
		if (string.IsNullOrEmpty(text2))
		{
			if (bCreateIfEmpty)
			{
				m_xmlDirtyItems = new XmlDocument();
				Microsoft.Office.DocumentManagement.CommonUtility.LoadXmlString(m_xmlDirtyItems, text);
				return true;
			}
			return false;
		}
		m_xmlDirtyItems = new XmlDocument();
		using (XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(text2)))
		{
			xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
			m_xmlDirtyItems.Load(xmlTextReader3);
		}
		return true;
	}

	internal void Update()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (m_ct == null)
		{
			if (Count != 0)
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				try
				{
					SPFile val = GetRootFolder(m_policy.Site).Files["PDB" + ((m_policy.m_ct == null) ? m_policy.Id : ((object)m_policy.m_ct.Id/*cast due to .constrained prefix*/).ToString())];
					val.SaveBinary(uTF8Encoding.GetBytes(m_xmlDirtyItems.OuterXml));
					return;
				}
				catch
				{
					return;
				}
			}
			GetRootFolder(m_policy.Site).Files.Delete("PDB" + ((m_policy.m_ct == null) ? m_policy.Id : ((object)m_policy.m_ct.Id/*cast due to .constrained prefix*/).ToString()));
		}
		else
		{
			m_ct.XmlDocuments.Delete("microsoft.office.server.policy.changes");
			if (Count != 0)
			{
				m_ct.XmlDocuments.Add(m_xmlDirtyItems);
			}
			m_ct.UpdateIncludingSealedAndReadOnly(false);
		}
	}

	private static SPFolder GetRootFolder(SPSite site)
	{
		return SPFolderHierarchy.GetSiteCollectionResourceFolder(site, "_PolicyInternalData", fEnsure: true);
	}

	private XmlNode GetPolicyFeatureNode(string policyFeatureId)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDirtyItems.NameTable);
		xmlNamespaceManager.AddNamespace("policy", "microsoft.office.server.policy.changes");
		XmlNode xmlNode = m_xmlDirtyItems.SelectSingleNode("//policy:" + policyFeatureId, xmlNamespaceManager);
		if (xmlNode == null)
		{
			xmlNode = m_xmlDirtyItems.SelectSingleNode("descendant::" + policyFeatureId);
		}
		return xmlNode;
	}

	internal void AddItem(string policyFeatureId, DirtyItemOp op)
	{
		XmlNode xmlNode = GetPolicyFeatureNode(policyFeatureId);
		if (xmlNode == null)
		{
			xmlNode = m_xmlDirtyItems.CreateNode(XmlNodeType.Element, policyFeatureId, "microsoft.office.server.policy.changes");
			m_xmlDirtyItems.DocumentElement.AppendChild(xmlNode);
		}
		XmlAttribute xmlAttribute = xmlNode.Attributes["op"];
		if (xmlAttribute == null)
		{
			xmlAttribute = m_xmlDirtyItems.CreateAttribute("op");
			xmlNode.Attributes.Append(xmlAttribute);
		}
		xmlAttribute.Value = op.ToString();
	}

	internal void DeleteItem(string policyFeatureId)
	{
		XmlNode policyFeatureNode = GetPolicyFeatureNode(policyFeatureId);
		if (policyFeatureNode != null)
		{
			m_xmlDirtyItems.DocumentElement.RemoveChild(policyFeatureNode);
		}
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
		return new Enumerator(this);
	}
}
