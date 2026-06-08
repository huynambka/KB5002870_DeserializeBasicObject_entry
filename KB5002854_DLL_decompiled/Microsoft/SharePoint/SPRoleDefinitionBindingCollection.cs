using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleDefinitionBindingCollection", ServerTypeId = "{07bf1941-6953-4761-b114-58374b4aaf57}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPRoleDefinition), SampleUrl = "{apiroot}/web/RoleAssignments({principalid})/RoleDefinitionBindings")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRoleDefinitionBindingCollection : SPBaseCollection
{
	private ArrayList m_arrRoles = new ArrayList();

	private SPWeb m_web;

	private Guid m_guidRoleDefinitionWebId;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_arrRoles.Count;
		}
	}

	public SPRoleDefinition this[int index]
	{
		get
		{
			if (m_web == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			return m_web.RoleDefinitions.GetById((int)m_arrRoles[index]);
		}
	}

	public string Xml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	internal override bool IsDirty => false;

	internal void GetXml(XmlTextWriter w)
	{
		Undirty();
		w.WriteStartElement("Roles");
		for (int i = 0; i < Count; i++)
		{
			this[i].GetXml(w);
		}
		w.WriteEndElement();
	}

	[ClientCallable]
	public SPRoleDefinitionBindingCollection()
	{
	}

	internal void AddInternal(SPRoleDefinition roleDefinition)
	{
		if (roleDefinition.ParentWeb == null)
		{
			throw new SPException(SPResource.GetString("CannotAddOrphanedRoleDefinition"));
		}
		if (m_web == null)
		{
			m_web = roleDefinition.ParentWeb;
			m_guidRoleDefinitionWebId = roleDefinition.ParentWeb.RoleDefinitions.WebId;
		}
		else if (m_guidRoleDefinitionWebId != roleDefinition.ParentWeb.RoleDefinitions.WebId)
		{
			throw new SPException(SPResource.GetString("CannotAddRoleDefinitionFromAnotherWeb"));
		}
		for (int i = 0; i < m_arrRoles.Count; i++)
		{
			SPRoleDefinition byId = m_web.RoleDefinitions.GetById((int)m_arrRoles[i]);
			if (byId.Order > roleDefinition.Order)
			{
				m_arrRoles.Insert(i, roleDefinition.Id);
				return;
			}
			if (byId.Order == roleDefinition.Order)
			{
				if (byId.Type < roleDefinition.Type)
				{
					m_arrRoles.Insert(i, roleDefinition.Id);
					return;
				}
				if (byId.Id == roleDefinition.Id)
				{
					throw new SPException(SPResource.GetString("RoleDefinitionAlreadyAdded"));
				}
			}
		}
		m_arrRoles.Add(roleDefinition.Id);
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
	}

	internal string GetStringNoThrow()
	{
		string result = string.Empty;
		if (Count <= 0)
		{
			return result;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SPRoleDefinition sPRoleDefinition = (SPRoleDefinition)enumerator.Current;
					if (sPRoleDefinition != null)
					{
						if (flag)
						{
							stringBuilder.Append(sPRoleDefinition.Name);
							flag = false;
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[1] { sPRoleDefinition.Name });
						}
					}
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
			result = stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18374803u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRoleDefinitionBindingCollection.GetStringNoThrow: Exception encountered: '{0}'.", ex.ToString());
		}
		return result;
	}

	public bool Contains(SPRoleDefinition roleDefinition)
	{
		bool result = false;
		if (m_arrRoles.Contains(roleDefinition.Id) && m_guidRoleDefinitionWebId == roleDefinition.ParentWeb.RoleDefinitions.WebId)
		{
			result = true;
		}
		return result;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "AddChild({0});")]
	public void Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinition roleDefinition)
	{
		if (roleDefinition.Type == SPRoleType.Guest)
		{
			throw new SPException(SPResource.GetString("CannotAddUserToGuests"));
		}
		AddInternal(roleDefinition);
	}

	[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$1", ErrorType = typeof(ArgumentException), ErrorCode = 0, Condition = "The role definition does not exist in the collection at the given scope")]
	[ClientCallableMethod(ReturnObjectIdentity = true, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPRoleDefinition GetById(int id)
	{
		if (m_web == null)
		{
			throw new ArgumentOutOfRangeException();
		}
		return m_web.RoleDefinitions.GetById(id);
	}

	public void Remove(int index)
	{
		m_arrRoles.RemoveAt(index);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, RemoveParameterFromCollection = 0)]
	public void Remove([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinition roleDefinition)
	{
		if (m_web != null && m_guidRoleDefinitionWebId == roleDefinition.ParentWeb.RoleDefinitions.WebId)
		{
			m_arrRoles.Remove(roleDefinition.Id);
		}
	}

	[ClientCallableMethod(ClientMethodEndCodeSnippet = "OnRemoveAll();")]
	public void RemoveAll()
	{
		m_arrRoles.Clear();
	}
}
