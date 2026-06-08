using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPUserResourceCollection : SPBaseCollection
{
	private SPWeb m_Web;

	private Guid m_guidWebId;

	private SPList m_List;

	private SPResourceScope m_Scope;

	private Dictionary<string, SPUserResource> m_ResourceDict;

	private string[] m_arrResourceNames;

	private bool m_IsDataFetched;

	private bool m_IsDirty;

	public object Parent => m_Scope switch
	{
		SPResourceScope.Web => m_Web, 
		SPResourceScope.List => m_List, 
		_ => throw new NotImplementedException(), 
	};

	public SPUserResource this[string resourceName]
	{
		get
		{
			EnsureResourceSetData(force: false);
			if (m_ResourceDict.ContainsKey(resourceName))
			{
				return m_ResourceDict[resourceName];
			}
			return null;
		}
	}

	private SPUserResource this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return (SPUserResource)ItemAtIndex(index);
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureResourceSetData(force: false);
			return m_ResourceDict.Count;
		}
	}

	internal override bool IsDirty => m_IsDirty;

	internal SPUserResourceCollection(SPWeb web)
	{
		m_Web = web;
		m_guidWebId = web.ID;
		m_List = null;
		m_Scope = SPResourceScope.Web;
		m_ResourceDict = new Dictionary<string, SPUserResource>();
	}

	internal SPUserResourceCollection(Guid webId)
	{
		m_guidWebId = webId;
		m_Web = null;
		m_List = null;
		m_Scope = SPResourceScope.Web;
		m_ResourceDict = new Dictionary<string, SPUserResource>();
	}

	internal SPUserResourceCollection(SPList list)
	{
		m_Web = list.ParentWeb;
		m_guidWebId = m_Web.ID;
		m_List = list;
		m_Scope = SPResourceScope.List;
		m_ResourceDict = new Dictionary<string, SPUserResource>();
	}

	public void Add(SPUserResource resource)
	{
		if (resource == null)
		{
			throw new ArgumentNullException("resource");
		}
		resource.Parent = Parent;
		resource.Add();
		MarkAsDirty();
	}

	public void Add(string resourceName, string resourceValue, SPResourceType type)
	{
		SPUserResource resource = new SPUserResource(resourceName, resourceValue, type);
		Add(resource);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPUserResource[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (array.Rank != 1 || index >= array.Length || Count + index > array.Length)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < Count; i++)
		{
			array[index + i] = this[i];
		}
	}

	internal override object ItemAtIndex(int index)
	{
		EnsureResourceSetData(force: false);
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (m_arrResourceNames == null)
		{
			m_arrResourceNames = new string[m_ResourceDict.Count];
			m_ResourceDict.Keys.CopyTo(m_arrResourceNames, 0);
		}
		return m_ResourceDict[m_arrResourceNames[index]];
	}

	internal override void Undirty()
	{
		EnsureResourceSetData(force: true);
	}

	private void MarkAsDirty()
	{
		m_arrResourceNames = null;
		m_IsDirty = true;
	}

	private void EnsureResourceSetData(bool force)
	{
		if (m_IsDataFetched && !m_IsDirty && !force)
		{
			return;
		}
		SqlSession sqlSession = null;
		SPSite sPSite = null;
		if (m_Web != null)
		{
			sPSite = m_Web.Site;
			sqlSession = sPSite.SqlSession;
		}
		else if (SPContext.Current != null)
		{
			sPSite = SPContext.Current.Site;
			sqlSession = sPSite.SqlSession;
		}
		if (sqlSession != null)
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumResourcesAtScope(sPSite.ID, m_guidWebId, (m_List == null) ? Guid.Empty : m_List.ID, Thread.CurrentThread.CurrentUICulture.LCID);
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					if (!m_ResourceDict.ContainsKey(sqlDataReader[0].ToString()))
					{
						SPUserResource sPUserResource = new SPUserResource(sqlDataReader[0].ToString(), sqlDataReader[3].ToString(), sqlDataReader.GetBoolean(1) ? SPResourceType.MultiLine : SPResourceType.SingleLine, Parent, null, Thread.CurrentThread.CurrentUICulture);
						m_ResourceDict.Add(sPUserResource.Name, sPUserResource);
					}
				}
			}
		}
		m_IsDataFetched = true;
	}
}
