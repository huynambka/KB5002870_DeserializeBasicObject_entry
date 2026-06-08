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

namespace Microsoft.SharePoint
{
	// Token: 0x0200160A RID: 5642
	[ClientCallableType(Name = "RoleDefinitionBindingCollection", ServerTypeId = "{07bf1941-6953-4761-b114-58374b4aaf57}", CollectionIndexerMethodClientName = "GetById", CollectionChildItemType = typeof(SPRoleDefinition), SampleUrl = "{apiroot}/web/RoleAssignments({principalid})/RoleDefinitionBindings")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRoleDefinitionBindingCollection : SPBaseCollection
	{
		// Token: 0x1700463A RID: 17978
		// (get) Token: 0x0600E5F3 RID: 58867 RVA: 0x005A5C6F File Offset: 0x005A3E6F
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_arrRoles.Count;
			}
		}

		// Token: 0x1700463B RID: 17979
		public SPRoleDefinition this[int index]
		{
			get
			{
				if (this.m_web == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.m_web.RoleDefinitions.GetById((int)this.m_arrRoles[index]);
			}
		}

		// Token: 0x1700463C RID: 17980
		// (get) Token: 0x0600E5F5 RID: 58869 RVA: 0x005A5CB0 File Offset: 0x005A3EB0
		public string Xml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600E5F6 RID: 58870 RVA: 0x005A5D14 File Offset: 0x005A3F14
		internal void GetXml(XmlTextWriter w)
		{
			this.Undirty();
			w.WriteStartElement("Roles");
			for (int i = 0; i < this.Count; i++)
			{
				this[i].GetXml(w);
			}
			w.WriteEndElement();
		}

		// Token: 0x0600E5F7 RID: 58871 RVA: 0x005A5D56 File Offset: 0x005A3F56
		[ClientCallable]
		public SPRoleDefinitionBindingCollection()
		{
		}

		// Token: 0x0600E5F8 RID: 58872 RVA: 0x005A5D6C File Offset: 0x005A3F6C
		internal void AddInternal(SPRoleDefinition roleDefinition)
		{
			if (roleDefinition.ParentWeb == null)
			{
				throw new SPException(SPResource.GetString("CannotAddOrphanedRoleDefinition", new object[0]));
			}
			if (this.m_web == null)
			{
				this.m_web = roleDefinition.ParentWeb;
				this.m_guidRoleDefinitionWebId = roleDefinition.ParentWeb.RoleDefinitions.WebId;
			}
			else if (this.m_guidRoleDefinitionWebId != roleDefinition.ParentWeb.RoleDefinitions.WebId)
			{
				throw new SPException(SPResource.GetString("CannotAddRoleDefinitionFromAnotherWeb", new object[0]));
			}
			for (int i = 0; i < this.m_arrRoles.Count; i++)
			{
				SPRoleDefinition byId = this.m_web.RoleDefinitions.GetById((int)this.m_arrRoles[i]);
				if (byId.Order > roleDefinition.Order)
				{
					this.m_arrRoles.Insert(i, roleDefinition.Id);
					return;
				}
				if (byId.Order == roleDefinition.Order)
				{
					if (byId.Type < roleDefinition.Type)
					{
						this.m_arrRoles.Insert(i, roleDefinition.Id);
						return;
					}
					if (byId.Id == roleDefinition.Id)
					{
						throw new SPException(SPResource.GetString("RoleDefinitionAlreadyAdded", new object[0]));
					}
				}
			}
			this.m_arrRoles.Add(roleDefinition.Id);
		}

		// Token: 0x0600E5F9 RID: 58873 RVA: 0x005A5EC9 File Offset: 0x005A40C9
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600E5FA RID: 58874 RVA: 0x005A5ED2 File Offset: 0x005A40D2
		internal override void Undirty()
		{
		}

		// Token: 0x1700463D RID: 17981
		// (get) Token: 0x0600E5FB RID: 58875 RVA: 0x005A5ED4 File Offset: 0x005A40D4
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E5FC RID: 58876 RVA: 0x005A5ED8 File Offset: 0x005A40D8
		internal string GetStringNoThrow()
		{
			string text = string.Empty;
			if (this.Count <= 0)
			{
				return text;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (object obj in this)
				{
					SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
					if (sproleDefinition != null)
					{
						if (flag)
						{
							stringBuilder.Append(sproleDefinition.Name);
							flag = false;
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[] { sproleDefinition.Name });
						}
					}
				}
				text = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18374803U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPRoleDefinitionBindingCollection.GetStringNoThrow: Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600E5FD RID: 58877 RVA: 0x005A5FC8 File Offset: 0x005A41C8
		public bool Contains(SPRoleDefinition roleDefinition)
		{
			bool flag = false;
			if (this.m_arrRoles.Contains(roleDefinition.Id) && this.m_guidRoleDefinitionWebId == roleDefinition.ParentWeb.RoleDefinitions.WebId)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600E5FE RID: 58878 RVA: 0x005A600F File Offset: 0x005A420F
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "AddChild({0});")]
		public void Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinition roleDefinition)
		{
			if (roleDefinition.Type == SPRoleType.Guest)
			{
				throw new SPException(SPResource.GetString("CannotAddUserToGuests", new object[0]));
			}
			this.AddInternal(roleDefinition);
		}

		// Token: 0x0600E5FF RID: 58879 RVA: 0x005A6037 File Offset: 0x005A4237
		[ClientCallableMethod(ReturnObjectIdentity = true, OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$1", ErrorType = typeof(ArgumentException), ErrorCode = 0, Condition = "The role definition does not exist in the collection at the given scope")]
		internal SPRoleDefinition GetById(int id)
		{
			if (this.m_web == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.m_web.RoleDefinitions.GetById(id);
		}

		// Token: 0x0600E600 RID: 58880 RVA: 0x005A6058 File Offset: 0x005A4258
		public void Remove(int index)
		{
			this.m_arrRoles.RemoveAt(index);
		}

		// Token: 0x0600E601 RID: 58881 RVA: 0x005A6066 File Offset: 0x005A4266
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful, RemoveParameterFromCollection = 0)]
		public void Remove([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinition roleDefinition)
		{
			if (this.m_web != null && this.m_guidRoleDefinitionWebId == roleDefinition.ParentWeb.RoleDefinitions.WebId)
			{
				this.m_arrRoles.Remove(roleDefinition.Id);
			}
		}

		// Token: 0x0600E602 RID: 58882 RVA: 0x005A60A3 File Offset: 0x005A42A3
		[ClientCallableMethod(ClientMethodEndCodeSnippet = "OnRemoveAll();")]
		public void RemoveAll()
		{
			this.m_arrRoles.Clear();
		}

		// Token: 0x0400909D RID: 37021
		private ArrayList m_arrRoles = new ArrayList();

		// Token: 0x0400909E RID: 37022
		private SPWeb m_web;

		// Token: 0x0400909F RID: 37023
		private Guid m_guidRoleDefinitionWebId;
	}
}
