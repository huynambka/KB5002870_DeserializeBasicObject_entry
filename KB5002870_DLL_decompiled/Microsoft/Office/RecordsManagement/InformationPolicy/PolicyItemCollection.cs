using System;
using System.Collections;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyItemCollection : ICollection, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private PolicyItemCollection m_Base;

		private int m_Index;

		object IEnumerator.Current => m_Base[m_Index];

		internal Enumerator(PolicyItemCollection policyItemCollection)
		{
			m_Base = policyItemCollection;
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

	private bool m_IsDirty;

	private Policy m_policy;

	public PolicyItem this[string policyFeatureId]
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_policy.m_xmlPolicy.NameTable);
			xmlNamespaceManager.AddNamespace("p", "office.server.policy");
			XmlNode xmlNode = m_policy.m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItems/descendant::p:PolicyItem[@featureId='" + policyFeatureId + "']", xmlNamespaceManager);
			if (xmlNode == null)
			{
				return null;
			}
			return new PolicyItem(m_policy, xmlNode);
		}
	}

	public PolicyItem this[int index]
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_policy.m_xmlPolicy.NameTable);
			xmlNamespaceManager.AddNamespace("p", "office.server.policy");
			XmlNode xmlNode = m_policy.m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItems", xmlNamespaceManager);
			if (index < 0 || index >= xmlNode.ChildNodes.Count)
			{
				return null;
			}
			XmlNode xmlPolicyItem = xmlNode.ChildNodes[index];
			return new PolicyItem(m_policy, xmlPolicyItem);
		}
	}

	public int Count
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_policy.m_xmlPolicy.NameTable);
			xmlNamespaceManager.AddNamespace("p", "office.server.policy");
			return m_policy.m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItems", xmlNamespaceManager)?.ChildNodes.Count ?? 0;
		}
	}

	public bool IsDirty => m_IsDirty;

	public bool IsSynchronized => false;

	public object SyncRoot => this;

	internal PolicyItemCollection(Policy policy)
	{
		m_policy = policy;
	}

	public void Add(string policyFeatureId, string customData)
	{
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		if (m_policy.m_ct != null)
		{
			empty = empty + "Content Type: " + m_policy.m_ct.Name + ";";
			if (m_policy.m_ct.ParentList != null)
			{
				((SPSecurableObject)m_policy.m_ct.ParentList).CheckPermissions((SPBasePermissions)2048);
				empty = empty + "List Name: " + m_policy.m_ct.ParentList.Title + ";";
				empty = empty + "ParentWeb: " + m_policy.m_ct.ParentList.ParentWebUrl + ";";
			}
			else
			{
				((SPSecurableObject)m_policy.m_ct.ParentWeb).CheckPermissions((SPBasePermissions)1073741824);
				empty = empty + "ParentWeb: " + m_policy.m_ct.ParentWeb.Url + ";";
			}
		}
		else
		{
			if (!m_policy.Site.RootWeb.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException();
			}
			empty = empty + "SiteUrl: " + m_policy.Site.Url;
		}
		ULS.SendTraceTag(20046419u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "PolicyItemCollection.Add called with policyFeatureId:{0}; AdditionalInfo: {1}", policyFeatureId, empty);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_policy.m_xmlPolicy.NameTable);
		xmlNamespaceManager.AddNamespace("p", "office.server.policy");
		XmlNode xmlNode = m_policy.m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItems", xmlNamespaceManager);
		if (xmlNode == null)
		{
			xmlNode = m_policy.m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "PolicyItems", "office.server.policy");
			m_policy.m_xmlPolicy.DocumentElement.AppendChild(xmlNode);
		}
		XmlNode xmlNode2 = m_policy.m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItems/descendant::p:PolicyItem[@featureId='" + policyFeatureId + "']", xmlNamespaceManager);
		if (xmlNode2 != null)
		{
			throw new InvalidOperationException("There is another policy item with the same feature id.");
		}
		PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
		PolicyFeature policyFeature = featureList[policyFeatureId];
		if (policyFeature.State == PolicyFeatureState.Hidden)
		{
			throw new InvalidOperationException("The specified policy feature is hidden.");
		}
		xmlNode2 = m_policy.m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "PolicyItem", "office.server.policy");
		xmlNode.AppendChild(xmlNode2);
		XmlAttribute xmlAttribute = m_policy.m_xmlPolicy.CreateAttribute("featureId");
		xmlNode2.Attributes.Append(xmlAttribute);
		xmlAttribute.Value = policyFeatureId;
		if (m_policy.m_ct != null)
		{
			XmlAttribute xmlAttribute2 = m_policy.m_xmlPolicy.CreateAttribute("staticId");
			xmlNode2.Attributes.Append(xmlAttribute2);
			xmlAttribute2.Value = ((object)m_policy.m_ct.Id/*cast due to .constrained prefix*/).ToString();
			if (!string.IsNullOrEmpty(customData))
			{
				xmlAttribute2.Value = xmlAttribute2.Value + "|" + customData.GetHashCode();
			}
		}
		XmlNode xmlNode3 = m_policy.m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "Name", "office.server.policy");
		xmlNode2.AppendChild(xmlNode3);
		xmlNode3.InnerText = policyFeature.Name;
		xmlNode3 = m_policy.m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "Description", "office.server.policy");
		xmlNode2.AppendChild(xmlNode3);
		xmlNode3.InnerText = policyFeature.Description;
		xmlNode3 = m_policy.m_xmlPolicy.CreateNode(XmlNodeType.Element, "p", "CustomData", "office.server.policy");
		xmlNode2.AppendChild(xmlNode3);
		xmlNode3.InnerXml = ((!string.IsNullOrEmpty(customData)) ? customData : (string.IsNullOrEmpty(policyFeature.DefaultCustomData) ? "" : policyFeature.DefaultCustomData));
		DirtyItemOp op = DirtyItemOp.Add;
		if (m_policy.m_ct != null)
		{
			op = DirtyItemOp.Change;
			try
			{
				ULS.SendTraceTag(20046420u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Calling register for Policy {0} on content type: {1} web: {2}", policyFeatureId, m_policy.m_ct.Name, m_policy.Site.RootWeb.Url);
				policyFeature.Implementation.Register(m_policy.m_ct);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20046421u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed: Calling register for Policy {0} on content type: {1} web: {2} with exception: {3}", policyFeatureId, m_policy.m_ct.Name, m_policy.Site.RootWeb.Url, ex.ToString());
				ULSEvent.eventDlcPolCantAddFeature_ss.Send(policyFeatureId, ex.ToString());
				throw;
			}
		}
		PolicyItem policyItem = this[policyFeatureId];
		policyItem.Update(op);
		m_IsDirty = true;
	}

	public void Delete(string policyFeatureId)
	{
		if (m_policy.m_ct != null)
		{
			if (m_policy.m_ct.ParentList != null)
			{
				((SPSecurableObject)m_policy.m_ct.ParentList).CheckPermissions((SPBasePermissions)2048);
			}
			else
			{
				((SPSecurableObject)m_policy.m_ct.ParentWeb).CheckPermissions((SPBasePermissions)1073741824);
			}
		}
		else if (!m_policy.Site.RootWeb.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException();
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_policy.m_xmlPolicy.NameTable);
		xmlNamespaceManager.AddNamespace("p", "office.server.policy");
		XmlNode xmlNode = m_policy.m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItems/descendant::p:PolicyItem[@featureId='" + policyFeatureId + "']", xmlNamespaceManager);
		if (xmlNode == null)
		{
			throw new InvalidOperationException("No such policy item");
		}
		XmlNode xmlNode2 = m_policy.m_xmlPolicy.SelectSingleNode("descendant::p:PolicyItems", xmlNamespaceManager);
		xmlNode2.RemoveChild(xmlNode);
		if (m_policy.m_ct != null)
		{
			IPolicyFeature policyFeature = null;
			try
			{
				policyFeature = PolicyFeature.GetPolicyFeatureImplementation(policyFeatureId, out var _);
				policyFeature.UnRegister(m_policy.m_ct);
			}
			catch (Exception ex)
			{
				ULSEvent.eventDlcPolCantDelFeature_ss.Send(policyFeatureId, ex.ToString());
				throw;
			}
		}
		PolicyDirtyItemCollection policyDirtyItemCollection = new PolicyDirtyItemCollection(m_policy);
		policyDirtyItemCollection.Init(bCreateIfEmpty: true);
		policyDirtyItemCollection.AddItem(policyFeatureId, DirtyItemOp.Delete);
		policyDirtyItemCollection.Update();
		m_policy.Update();
		m_IsDirty = false;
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
			throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
		}
		return new Enumerator(this);
	}
}
