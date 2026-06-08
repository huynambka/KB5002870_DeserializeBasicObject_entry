using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001811 RID: 6161
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public abstract class SPDeploymentObject
	{
		// Token: 0x0600FE6C RID: 65132 RVA: 0x00641714 File Offset: 0x0063F914
		internal SPDeploymentObject()
		{
		}

		// Token: 0x0600FE6D RID: 65133 RVA: 0x0064171C File Offset: 0x0063F91C
		internal SPDeploymentObject(Guid objId, SPDeploymentObjectType objType, Guid parentObjId)
		{
			this.Id = objId;
			this.Type = objType;
			this.ParentId = parentObjId;
		}

		// Token: 0x17004E02 RID: 19970
		// (get) Token: 0x0600FE6E RID: 65134 RVA: 0x00641739 File Offset: 0x0063F939
		// (set) Token: 0x0600FE6F RID: 65135 RVA: 0x00641741 File Offset: 0x0063F941
		[XmlAttribute(AttributeName = "Id")]
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17004E03 RID: 19971
		// (get) Token: 0x0600FE70 RID: 65136 RVA: 0x0064174A File Offset: 0x0063F94A
		// (set) Token: 0x0600FE71 RID: 65137 RVA: 0x00641752 File Offset: 0x0063F952
		[XmlAttribute(AttributeName = "Type")]
		public SPDeploymentObjectType Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				if (value < SPDeploymentObjectType.Site || value > SPDeploymentObjectType.SharedWithObject)
				{
					throw new InvalidEnumArgumentException();
				}
				this.m_type = value;
			}
		}

		// Token: 0x17004E04 RID: 19972
		// (get) Token: 0x0600FE72 RID: 65138 RVA: 0x0064176A File Offset: 0x0063F96A
		// (set) Token: 0x0600FE73 RID: 65139 RVA: 0x00641772 File Offset: 0x0063F972
		[XmlAttribute(AttributeName = "ParentId")]
		public Guid ParentId
		{
			get
			{
				return this.m_parentId;
			}
			set
			{
				this.m_parentId = value;
			}
		}

		// Token: 0x04009D17 RID: 40215
		private Guid m_Id;

		// Token: 0x04009D18 RID: 40216
		private SPDeploymentObjectType m_type;

		// Token: 0x04009D19 RID: 40217
		private Guid m_parentId;
	}
}
