using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015FE RID: 5630
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUserResourceCollection : SPBaseCollection
	{
		// Token: 0x0600E54D RID: 58701 RVA: 0x005A13B8 File Offset: 0x0059F5B8
		internal SPUserResourceCollection(SPWeb web)
		{
			this.m_Web = web;
			this.m_guidWebId = web.ID;
			this.m_List = null;
			this.m_Scope = SPResourceScope.Web;
			this.m_ResourceDict = new Dictionary<string, SPUserResource>();
		}

		// Token: 0x0600E54E RID: 58702 RVA: 0x005A13EC File Offset: 0x0059F5EC
		internal SPUserResourceCollection(Guid webId)
		{
			this.m_guidWebId = webId;
			this.m_Web = null;
			this.m_List = null;
			this.m_Scope = SPResourceScope.Web;
			this.m_ResourceDict = new Dictionary<string, SPUserResource>();
		}

		// Token: 0x0600E54F RID: 58703 RVA: 0x005A141B File Offset: 0x0059F61B
		internal SPUserResourceCollection(SPList list)
		{
			this.m_Web = list.ParentWeb;
			this.m_guidWebId = this.m_Web.ID;
			this.m_List = list;
			this.m_Scope = SPResourceScope.List;
			this.m_ResourceDict = new Dictionary<string, SPUserResource>();
		}

		// Token: 0x1700460B RID: 17931
		// (get) Token: 0x0600E550 RID: 58704 RVA: 0x005A145C File Offset: 0x0059F65C
		public object Parent
		{
			get
			{
				switch (this.m_Scope)
				{
				case SPResourceScope.Web:
					return this.m_Web;
				case SPResourceScope.List:
					return this.m_List;
				default:
					throw new NotImplementedException();
				}
			}
		}

		// Token: 0x1700460C RID: 17932
		public SPUserResource this[string resourceName]
		{
			get
			{
				this.EnsureResourceSetData(false);
				if (this.m_ResourceDict.ContainsKey(resourceName))
				{
					return this.m_ResourceDict[resourceName];
				}
				return null;
			}
		}

		// Token: 0x1700460D RID: 17933
		private SPUserResource this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return (SPUserResource)this.ItemAtIndex(index);
			}
		}

		// Token: 0x0600E553 RID: 58707 RVA: 0x005A14D9 File Offset: 0x0059F6D9
		public void Add(SPUserResource resource)
		{
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			resource.Parent = this.Parent;
			resource.Add();
			this.MarkAsDirty();
		}

		// Token: 0x0600E554 RID: 58708 RVA: 0x005A1504 File Offset: 0x0059F704
		public void Add(string resourceName, string resourceValue, SPResourceType type)
		{
			SPUserResource spuserResource = new SPUserResource(resourceName, resourceValue, type);
			this.Add(spuserResource);
		}

		// Token: 0x1700460E RID: 17934
		// (get) Token: 0x0600E555 RID: 58709 RVA: 0x005A1521 File Offset: 0x0059F721
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureResourceSetData(false);
				return this.m_ResourceDict.Count;
			}
		}

		// Token: 0x0600E556 RID: 58710 RVA: 0x005A1538 File Offset: 0x0059F738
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
			if (array.Rank != 1 || index >= array.Length || this.Count + index > array.Length)
			{
				throw new ArgumentException();
			}
			for (int i = 0; i < this.Count; i++)
			{
				array[index + i] = this[i];
			}
		}

		// Token: 0x0600E557 RID: 58711 RVA: 0x005A1598 File Offset: 0x0059F798
		internal override object ItemAtIndex(int index)
		{
			this.EnsureResourceSetData(false);
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (this.m_arrResourceNames == null)
			{
				this.m_arrResourceNames = new string[this.m_ResourceDict.Count];
				this.m_ResourceDict.Keys.CopyTo(this.m_arrResourceNames, 0);
			}
			return this.m_ResourceDict[this.m_arrResourceNames[index]];
		}

		// Token: 0x0600E558 RID: 58712 RVA: 0x005A1609 File Offset: 0x0059F809
		internal override void Undirty()
		{
			this.EnsureResourceSetData(true);
		}

		// Token: 0x1700460F RID: 17935
		// (get) Token: 0x0600E559 RID: 58713 RVA: 0x005A1612 File Offset: 0x0059F812
		internal override bool IsDirty
		{
			get
			{
				return this.m_IsDirty;
			}
		}

		// Token: 0x0600E55A RID: 58714 RVA: 0x005A161A File Offset: 0x0059F81A
		private void MarkAsDirty()
		{
			this.m_arrResourceNames = null;
			this.m_IsDirty = true;
		}

		// Token: 0x0600E55B RID: 58715 RVA: 0x005A162C File Offset: 0x0059F82C
		private void EnsureResourceSetData(bool force)
		{
			if (!this.m_IsDataFetched || this.m_IsDirty || force)
			{
				SqlSession sqlSession = null;
				SPSite spsite = null;
				if (this.m_Web != null)
				{
					spsite = this.m_Web.Site;
					sqlSession = spsite.SqlSession;
				}
				else if (SPContext.Current != null)
				{
					spsite = SPContext.Current.Site;
					sqlSession = spsite.SqlSession;
				}
				if (sqlSession != null)
				{
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
					{
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumResourcesAtScope(new Guid?(spsite.ID), new Guid?(this.m_guidWebId), new Guid?((this.m_List == null) ? Guid.Empty : this.m_List.ID), new int?(Thread.CurrentThread.CurrentUICulture.LCID)))
						{
							using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
							{
								while (sqlDataReader.Read())
								{
									if (!this.m_ResourceDict.ContainsKey(sqlDataReader[0].ToString()))
									{
										SPUserResource spuserResource = new SPUserResource(sqlDataReader[0].ToString(), sqlDataReader[3].ToString(), sqlDataReader.GetBoolean(1) ? SPResourceType.MultiLine : SPResourceType.SingleLine, this.Parent, null, Thread.CurrentThread.CurrentUICulture, false);
										this.m_ResourceDict.Add(spuserResource.Name, spuserResource);
									}
								}
							}
						}
					}
				}
				this.m_IsDataFetched = true;
			}
		}

		// Token: 0x04009053 RID: 36947
		private SPWeb m_Web;

		// Token: 0x04009054 RID: 36948
		private Guid m_guidWebId;

		// Token: 0x04009055 RID: 36949
		private SPList m_List;

		// Token: 0x04009056 RID: 36950
		private SPResourceScope m_Scope;

		// Token: 0x04009057 RID: 36951
		private Dictionary<string, SPUserResource> m_ResourceDict;

		// Token: 0x04009058 RID: 36952
		private string[] m_arrResourceNames;

		// Token: 0x04009059 RID: 36953
		private bool m_IsDataFetched;

		// Token: 0x0400905A RID: 36954
		private bool m_IsDirty;
	}
}
