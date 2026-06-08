using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWorkflowModificationCollection : SPBaseCollection
{
	private SPWorkflow m_workflow;

	private Hashtable m_modTable;

	private bool m_fDirty;

	internal string Xml
	{
		get
		{
			if (!m_fDirty)
			{
				return m_workflow.ModificationXml;
			}
			EnsureInit();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Mods>");
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SPWorkflowModification sPWorkflowModification = (SPWorkflowModification)enumerator.Current;
					stringBuilder.Append(sPWorkflowModification.Xml);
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
			stringBuilder.Append("</Mods>");
			return stringBuilder.ToString();
		}
	}

	public SPWorkflowModification this[int index]
	{
		get
		{
			EnsureInit();
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			IDictionaryEnumerator enumerator = m_modTable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (index == 0)
				{
					return (SPWorkflowModification)enumerator.Value;
				}
				index--;
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public SPWorkflowModification this[Guid id]
	{
		get
		{
			EnsureInit();
			return (SPWorkflowModification)m_modTable[id];
		}
	}

	internal override bool IsDirty => m_fDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureInit();
			return m_modTable.Values.Count;
		}
	}

	internal SPWorkflowModificationCollection(SPWorkflow workflow)
	{
		m_workflow = workflow;
	}

	private void EnsureInit()
	{
		if (m_modTable != null)
		{
			return;
		}
		m_modTable = new Hashtable();
		if (m_workflow == null)
		{
			return;
		}
		string modificationXml = m_workflow.ModificationXml;
		if (string.IsNullOrEmpty(modificationXml))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(modificationXml);
		foreach (XmlNode item in xmlDocument.SelectNodes("/Mods/Mod"))
		{
			Guid subscriptionId = new Guid(item.SelectSingleNode("SubId").InnerText);
			Guid guid = new Guid(item.SelectSingleNode("Id").InnerText);
			Guid empty = Guid.Empty;
			XmlNode xmlNode2 = item.SelectSingleNode("TemplateId");
			empty = ((xmlNode2 == null) ? guid : new Guid(xmlNode2.InnerText));
			string contextData = string.Empty;
			XmlNode xmlNode3 = item.SelectSingleNode("Data");
			if (xmlNode3 != null)
			{
				contextData = xmlNode3.InnerText;
			}
			string nameFormatData = string.Empty;
			XmlNode xmlNode4 = item.SelectSingleNode("FormatData");
			if (xmlNode4 != null)
			{
				nameFormatData = xmlNode4.InnerText;
			}
			AddOrUpdate(new SPWorkflowModification(subscriptionId, guid, empty, contextData, nameFormatData));
		}
		m_fDirty = false;
	}

	internal void AddOrUpdate(SPWorkflowModification mod)
	{
		EnsureInit();
		SPWorkflowModification sPWorkflowModification = (SPWorkflowModification)m_modTable[mod.Id];
		m_fDirty = m_fDirty || sPWorkflowModification == null || sPWorkflowModification.SubscriptionId != mod.SubscriptionId || sPWorkflowModification.Id != mod.Id || sPWorkflowModification.ContextData != mod.ContextData;
		m_modTable[mod.Id] = mod;
	}

	internal bool DeleteInternal(Guid subscriptionId)
	{
		EnsureInit();
		SPWorkflowModification sPWorkflowModification = null;
		foreach (SPWorkflowModification value in m_modTable.Values)
		{
			if (value.SubscriptionId == subscriptionId)
			{
				sPWorkflowModification = value;
				break;
			}
		}
		if (sPWorkflowModification != null)
		{
			m_modTable.Remove(sPWorkflowModification.Id);
		}
		m_fDirty = m_fDirty || sPWorkflowModification != null;
		return sPWorkflowModification != null;
	}

	internal override void Undirty()
	{
		m_fDirty = false;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}
}
