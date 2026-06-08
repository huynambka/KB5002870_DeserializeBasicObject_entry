using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001606 RID: 5638
	[Obsolete("Use the SPRoleDefinitionCollection class instead")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPRoleCollection : SPBaseCollection
	{
		// Token: 0x0600E5A4 RID: 58788 RVA: 0x005A496A File Offset: 0x005A2B6A
		internal SPRoleCollection(SPWeb web)
		{
			this.m_web = web;
			this.m_roleDefs = web.RoleDefinitions;
			SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOLLECTIONCOUNT);
		}

		// Token: 0x0600E5A5 RID: 58789 RVA: 0x005A498F File Offset: 0x005A2B8F
		internal SPRoleCollection(SPWeb web, SPRoleDefinitionCollection roleDefs)
		{
			this.m_web = web;
			this.m_roleDefs = roleDefs;
			SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOLLECTIONCOUNT);
		}

		// Token: 0x0600E5A6 RID: 58790 RVA: 0x005A49AF File Offset: 0x005A2BAF
		internal SPRoleCollection(SPWeb web, SPRoleDefinitionBindingCollection roleBindings)
		{
			this.m_web = web;
			this.m_roleBindings = roleBindings;
			SQM.DpIncrementOne(SQMDP.DATAID_SPROLECOLLECTIONCOUNT);
		}

		// Token: 0x17004620 RID: 17952
		// (get) Token: 0x0600E5A7 RID: 58791 RVA: 0x005A49CF File Offset: 0x005A2BCF
		internal override bool IsDirty
		{
			get
			{
				if (this.m_roleDefs != null)
				{
					return this.m_roleDefs.IsDirty;
				}
				return this.m_roleBindings.IsDirty;
			}
		}

		// Token: 0x17004621 RID: 17953
		// (get) Token: 0x0600E5A8 RID: 58792 RVA: 0x005A49F0 File Offset: 0x005A2BF0
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_roleDefs != null)
				{
					return this.m_roleDefs.Count;
				}
				return this.m_roleBindings.Count;
			}
		}

		// Token: 0x17004622 RID: 17954
		public SPRole this[string name]
		{
			get
			{
				if (this.m_roleDefs != null)
				{
					return new SPRole(this.m_web, this.m_roleDefs[name].Name);
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x17004623 RID: 17955
		public SPRole this[int index]
		{
			get
			{
				if (this.m_roleDefs != null)
				{
					return new SPRole(this.m_web, this.m_roleDefs[index].Name);
				}
				return new SPRole(this.m_web, this.m_roleBindings[index].Name);
			}
		}

		// Token: 0x0600E5AB RID: 58795 RVA: 0x005A4A8E File Offset: 0x005A2C8E
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600E5AC RID: 58796 RVA: 0x005A4A97 File Offset: 0x005A2C97
		internal override void Undirty()
		{
			if (this.m_roleDefs != null)
			{
				this.m_roleDefs.Undirty();
				return;
			}
			this.m_roleBindings.Undirty();
		}

		// Token: 0x17004624 RID: 17956
		// (get) Token: 0x0600E5AD RID: 58797 RVA: 0x005A4AB8 File Offset: 0x005A2CB8
		public string Xml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						if (this.m_roleDefs != null)
						{
							this.m_roleDefs.GetXml(spxmlTextWriter);
						}
						else
						{
							this.m_roleBindings.GetXml(spxmlTextWriter);
						}
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600E5AE RID: 58798 RVA: 0x005A4B38 File Offset: 0x005A2D38
		internal void GetXml(XmlTextWriter w)
		{
			this.Undirty();
			if (this.m_roleDefs != null)
			{
				this.m_roleDefs.GetXml(w);
				return;
			}
			this.m_roleBindings.GetXml(w);
		}

		// Token: 0x17004625 RID: 17957
		// (get) Token: 0x0600E5AF RID: 58799 RVA: 0x005A4B61 File Offset: 0x005A2D61
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600E5B0 RID: 58800 RVA: 0x005A4B69 File Offset: 0x005A2D69
		public SPRole GetByID(int id)
		{
			if (this.m_roleDefs != null)
			{
				return new SPRole(this.m_web, this.m_roleDefs.GetById(id).Name);
			}
			throw new ArgumentException();
		}

		// Token: 0x0600E5B1 RID: 58801 RVA: 0x005A4B98 File Offset: 0x005A2D98
		public void Add(string name, string description, SPRights permissionMask)
		{
			if (this.m_roleDefs != null)
			{
				SPRoleDefinition sproleDefinition = new SPRoleDefinition();
				sproleDefinition.Name = name;
				sproleDefinition.Description = description;
				sproleDefinition.BasePermissions = SecurityUpgrade.ConvertSPRightsToSPBasePermissions(permissionMask, false);
				this.m_roleDefs.Add(sproleDefinition);
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600E5B2 RID: 58802 RVA: 0x005A4BE0 File Offset: 0x005A2DE0
		public void Remove(string name)
		{
			if (this.m_roleDefs != null)
			{
				this.m_roleDefs.Delete(name);
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600E5B3 RID: 58803 RVA: 0x005A4BFC File Offset: 0x005A2DFC
		public void RemoveByID(int id)
		{
			if (this.m_roleDefs != null)
			{
				this.m_roleDefs.DeleteById(id);
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600E5B4 RID: 58804 RVA: 0x005A4C18 File Offset: 0x005A2E18
		public void Remove(int index)
		{
			if (this.m_roleDefs != null)
			{
				this.m_roleDefs.Delete(index);
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600E5B5 RID: 58805 RVA: 0x005A4C34 File Offset: 0x005A2E34
		public SPRoleCollection GetCollection(string[] names)
		{
			if (names == null)
			{
				throw new ArgumentException();
			}
			if (this.m_roleDefs == null)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < names.GetUpperBound(0) + 1; i++)
			{
				SPGlobal.FilterBlankSize(names[i], 255, "names");
			}
			SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
			foreach (string text in names)
			{
				try
				{
					sproleDefinitionBindingCollection.AddInternal(this.m_roleDefs[text]);
				}
				catch (SPException)
				{
				}
			}
			return new SPRoleCollection(this.m_web, sproleDefinitionBindingCollection);
		}

		// Token: 0x0600E5B6 RID: 58806 RVA: 0x005A4CD0 File Offset: 0x005A2ED0
		public SPRole GetSpecialRole(SPRoleType roleType)
		{
			if (this.m_roleDefs != null)
			{
				return new SPRole(this.m_web, this.m_web.RoleDefinitions.GetByType(roleType).Name);
			}
			throw new ArgumentException();
		}

		// Token: 0x04009087 RID: 36999
		private SPWeb m_web;

		// Token: 0x04009088 RID: 37000
		private SPRoleDefinitionCollection m_roleDefs;

		// Token: 0x04009089 RID: 37001
		private SPRoleDefinitionBindingCollection m_roleBindings;
	}
}
