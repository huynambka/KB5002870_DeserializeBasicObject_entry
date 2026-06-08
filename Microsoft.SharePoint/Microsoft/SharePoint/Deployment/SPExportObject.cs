using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001814 RID: 6164
	[XmlType("DeploymentObject")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPExportObject : SPDeploymentObject
	{
		// Token: 0x0600FE81 RID: 65153 RVA: 0x00641A14 File Offset: 0x0063FC14
		public SPExportObject()
		{
		}

		// Token: 0x0600FE82 RID: 65154 RVA: 0x00641A23 File Offset: 0x0063FC23
		public SPExportObject(Guid objId, SPDeploymentObjectType objType, Guid parentObjId, bool excludeChildren)
			: base(objId, objType, parentObjId)
		{
			this.ExcludeChildren = excludeChildren;
		}

		// Token: 0x0600FE83 RID: 65155 RVA: 0x00641A3D File Offset: 0x0063FC3D
		public SPExportObject(Guid objId, SPDeploymentObjectType objType, Guid parentObjId, SPIncludeDescendants includeDescendants)
			: base(objId, objType, parentObjId)
		{
			this.IncludeDescendants = includeDescendants;
		}

		// Token: 0x17004E0D RID: 19981
		// (get) Token: 0x0600FE84 RID: 65156 RVA: 0x00641A57 File Offset: 0x0063FC57
		// (set) Token: 0x0600FE85 RID: 65157 RVA: 0x00641A5F File Offset: 0x0063FC5F
		[XmlAttribute(AttributeName = "Url")]
		public string Url
		{
			get
			{
				return this.m_Url;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (value.StartsWith("http"))
					{
						value = SPUtilityInternal.GetServerRelUrlFromFullUrl(value);
					}
					if (!SPUtility.StsStartsWith(value, "/"))
					{
						value = "/" + value;
					}
				}
				this.m_Url = value;
			}
		}

		// Token: 0x17004E0E RID: 19982
		// (get) Token: 0x0600FE86 RID: 65158 RVA: 0x00641A9F File Offset: 0x0063FC9F
		// (set) Token: 0x0600FE87 RID: 65159 RVA: 0x00641AA7 File Offset: 0x0063FCA7
		[XmlAttribute(AttributeName = "ExcludeChildren")]
		public bool ExcludeChildren
		{
			get
			{
				return this.m_excludeChildren;
			}
			set
			{
				this.m_excludeChildren = value;
				this.m_includeDescendants = (this.m_excludeChildren ? SPIncludeDescendants.Content : SPIncludeDescendants.All);
			}
		}

		// Token: 0x17004E0F RID: 19983
		// (get) Token: 0x0600FE88 RID: 65160 RVA: 0x00641AC2 File Offset: 0x0063FCC2
		// (set) Token: 0x0600FE89 RID: 65161 RVA: 0x00641ACA File Offset: 0x0063FCCA
		[XmlAttribute(AttributeName = "IncludeDescendants")]
		public SPIncludeDescendants IncludeDescendants
		{
			get
			{
				return this.m_includeDescendants;
			}
			set
			{
				if (value < SPIncludeDescendants.None || value > SPIncludeDescendants.All)
				{
					throw new InvalidEnumArgumentException();
				}
				this.m_includeDescendants = value;
			}
		}

		// Token: 0x17004E10 RID: 19984
		// (get) Token: 0x0600FE8A RID: 65162 RVA: 0x00641AE1 File Offset: 0x0063FCE1
		// (set) Token: 0x0600FE8B RID: 65163 RVA: 0x00641AFE File Offset: 0x0063FCFE
		[XmlAttribute(AttributeName = "ExportChangeToken")]
		public string ExportChangeToken
		{
			get
			{
				if (!(this.m_exportChangeToken == null))
				{
					return this.m_exportChangeToken.ToString();
				}
				return null;
			}
			set
			{
				this.m_exportChangeToken = ((value != null) ? new SPChangeToken(value) : null);
			}
		}

		// Token: 0x0600FE8C RID: 65164 RVA: 0x00641B12 File Offset: 0x0063FD12
		internal void Validate()
		{
			if (base.Id == Guid.Empty && string.IsNullOrEmpty(this.Url))
			{
				throw new SPException(SPResource.GetString("InvalidExportObjectUrl", new object[0]));
			}
		}

		// Token: 0x04009D25 RID: 40229
		private string m_Url;

		// Token: 0x04009D26 RID: 40230
		private bool m_excludeChildren;

		// Token: 0x04009D27 RID: 40231
		private SPIncludeDescendants m_includeDescendants = SPIncludeDescendants.Content;

		// Token: 0x04009D28 RID: 40232
		private SPChangeToken m_exportChangeToken;
	}
}
