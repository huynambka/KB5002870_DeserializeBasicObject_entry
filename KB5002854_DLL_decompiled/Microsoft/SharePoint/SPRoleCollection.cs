using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Obsolete("Use the SPRoleDefinitionCollection class instead")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRoleCollection : SPBaseCollection
{
	private SPWeb m_web;

	private SPRoleDefinitionCollection m_roleDefs;

	private SPRoleDefinitionBindingCollection m_roleBindings;

	internal override bool IsDirty
	{
		get
		{
			if (m_roleDefs != null)
			{
				return m_roleDefs.IsDirty;
			}
			return m_roleBindings.IsDirty;
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_roleDefs != null)
			{
				return m_roleDefs.Count;
			}
			return m_roleBindings.Count;
		}
	}

	public SPRole this[string name]
	{
		get
		{
			if (m_roleDefs != null)
			{
				return new SPRole(m_web, m_roleDefs[name].Name);
			}
			throw new ArgumentException();
		}
	}

	public SPRole this[int index]
	{
		get
		{
			if (m_roleDefs != null)
			{
				return new SPRole(m_web, m_roleDefs[index].Name);
			}
			return new SPRole(m_web, m_roleBindings[index].Name);
		}
	}

	public string Xml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				if (m_roleDefs != null)
				{
					m_roleDefs.GetXml(sPXmlTextWriter);
				}
				else
				{
					m_roleBindings.GetXml(sPXmlTextWriter);
				}
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	public SPWeb Web => m_web;

	internal SPRoleCollection(SPWeb web)
	{
		m_web = web;
		m_roleDefs = web.RoleDefinitions;
		SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOLLECTIONCOUNT);
	}

	internal SPRoleCollection(SPWeb web, SPRoleDefinitionCollection roleDefs)
	{
		m_web = web;
		m_roleDefs = roleDefs;
		SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOLLECTIONCOUNT);
	}

	internal SPRoleCollection(SPWeb web, SPRoleDefinitionBindingCollection roleBindings)
	{
		m_web = web;
		m_roleBindings = roleBindings;
		SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOLLECTIONCOUNT);
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		if (m_roleDefs != null)
		{
			m_roleDefs.Undirty();
		}
		else
		{
			m_roleBindings.Undirty();
		}
	}

	internal void GetXml(XmlTextWriter w)
	{
		Undirty();
		if (m_roleDefs != null)
		{
			m_roleDefs.GetXml(w);
		}
		else
		{
			m_roleBindings.GetXml(w);
		}
	}

	public SPRole GetByID(int id)
	{
		if (m_roleDefs != null)
		{
			return new SPRole(m_web, m_roleDefs.GetById(id).Name);
		}
		throw new ArgumentException();
	}

	public void Add(string name, string description, SPRights permissionMask)
	{
		if (m_roleDefs != null)
		{
			SPRoleDefinition sPRoleDefinition = new SPRoleDefinition();
			sPRoleDefinition.Name = name;
			sPRoleDefinition.Description = description;
			sPRoleDefinition.BasePermissions = SecurityUpgrade.ConvertSPRightsToSPBasePermissions(permissionMask, bDontRevoke: false);
			m_roleDefs.Add(sPRoleDefinition);
			return;
		}
		throw new ArgumentException();
	}

	public void Remove(string name)
	{
		if (m_roleDefs != null)
		{
			m_roleDefs.Delete(name);
			return;
		}
		throw new ArgumentException();
	}

	public void RemoveByID(int id)
	{
		if (m_roleDefs != null)
		{
			m_roleDefs.DeleteById(id);
			return;
		}
		throw new ArgumentException();
	}

	public void Remove(int index)
	{
		if (m_roleDefs != null)
		{
			m_roleDefs.Delete(index);
			return;
		}
		throw new ArgumentException();
	}

	public SPRoleCollection GetCollection(string[] names)
	{
		if (names == null)
		{
			throw new ArgumentException();
		}
		if (m_roleDefs == null)
		{
			throw new InvalidOperationException();
		}
		for (int i = 0; i < names.GetUpperBound(0) + 1; i++)
		{
			SPGlobal.FilterBlankSize(names[i], 255, "names");
		}
		SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
		foreach (string name in names)
		{
			try
			{
				sPRoleDefinitionBindingCollection.AddInternal(m_roleDefs[name]);
			}
			catch (SPException)
			{
			}
		}
		return new SPRoleCollection(m_web, sPRoleDefinitionBindingCollection);
	}

	public SPRole GetSpecialRole(SPRoleType roleType)
	{
		if (m_roleDefs != null)
		{
			return new SPRole(m_web, m_web.RoleDefinitions.GetByType(roleType).Name);
		}
		throw new ArgumentException();
	}
}
