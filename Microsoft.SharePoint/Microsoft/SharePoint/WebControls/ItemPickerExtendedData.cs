using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003569 RID: 13673
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class ItemPickerExtendedData
	{
		// Token: 0x1700A36F RID: 41839
		// (get) Token: 0x0601FD17 RID: 130327 RVA: 0x00B06BDD File Offset: 0x00B04DDD
		// (set) Token: 0x0601FD18 RID: 130328 RVA: 0x00B06BE5 File Offset: 0x00B04DE5
		public string PrimaryColumnName
		{
			get
			{
				return this.primaryColumnName;
			}
			set
			{
				this.primaryColumnName = value;
			}
		}

		// Token: 0x1700A370 RID: 41840
		// (get) Token: 0x0601FD19 RID: 130329 RVA: 0x00B06BEE File Offset: 0x00B04DEE
		// (set) Token: 0x0601FD1A RID: 130330 RVA: 0x00B06BF6 File Offset: 0x00B04DF6
		public bool UsesFileBackedMetadataCatalog
		{
			get
			{
				return this.usesFileBackedMetadataCatalog;
			}
			set
			{
				this.usesFileBackedMetadataCatalog = value;
			}
		}

		// Token: 0x1700A371 RID: 41841
		// (get) Token: 0x0601FD1B RID: 130331 RVA: 0x00B06BFF File Offset: 0x00B04DFF
		// (set) Token: 0x0601FD1C RID: 130332 RVA: 0x00B06C07 File Offset: 0x00B04E07
		public string EntityName
		{
			get
			{
				return this.entityName;
			}
			set
			{
				this.entityName = value;
			}
		}

		// Token: 0x1700A372 RID: 41842
		// (get) Token: 0x0601FD1D RID: 130333 RVA: 0x00B06C10 File Offset: 0x00B04E10
		// (set) Token: 0x0601FD1E RID: 130334 RVA: 0x00B06C18 File Offset: 0x00B04E18
		public string EntityNamespace
		{
			get
			{
				return this.entityNamespace;
			}
			set
			{
				this.entityNamespace = value;
			}
		}

		// Token: 0x1700A373 RID: 41843
		// (get) Token: 0x0601FD1F RID: 130335 RVA: 0x00B06C21 File Offset: 0x00B04E21
		// (set) Token: 0x0601FD20 RID: 130336 RVA: 0x00B06C29 File Offset: 0x00B04E29
		public string SystemInstanceName
		{
			get
			{
				return this.systemInstanceName;
			}
			set
			{
				this.systemInstanceName = value;
			}
		}

		// Token: 0x1700A374 RID: 41844
		// (get) Token: 0x0601FD21 RID: 130337 RVA: 0x00B06C32 File Offset: 0x00B04E32
		// (set) Token: 0x0601FD22 RID: 130338 RVA: 0x00B06C3A File Offset: 0x00B04E3A
		public bool FillDefaultSecondaryColumns
		{
			get
			{
				return this.fillDefaultSecondaryColumns;
			}
			set
			{
				this.fillDefaultSecondaryColumns = value;
			}
		}

		// Token: 0x0601FD23 RID: 130339 RVA: 0x00B06C44 File Offset: 0x00B04E44
		public string[] GetSecondaryColumnNames()
		{
			if (this.secondaryColumnNames == null && this.fillDefaultSecondaryColumns)
			{
				IMetadataCatalog metadataCatalog = (this.usesFileBackedMetadataCatalog ? BdcClientUtil.GetFileBackedMetadataCatalog(SPContext.Current.Web, null) : BdcClientUtil.MetadataCatalog);
				IEntity entity = metadataCatalog.GetEntity(this.entityNamespace, this.entityName);
				IFieldCollection fields = entity.GetDefaultSpecificFinderView().Fields;
				this.secondaryColumnNames = new string[fields.Count];
				for (int i = 0; i < fields.Count; i++)
				{
					this.secondaryColumnNames[i] = fields[i].Name;
				}
			}
			return this.secondaryColumnNames;
		}

		// Token: 0x0601FD24 RID: 130340 RVA: 0x00B06CDC File Offset: 0x00B04EDC
		public void SetSecondaryColumnNames(string[] columnNames)
		{
			this.secondaryColumnNames = columnNames;
		}

		// Token: 0x04019F9E RID: 106398
		private string primaryColumnName;

		// Token: 0x04019F9F RID: 106399
		private bool usesFileBackedMetadataCatalog;

		// Token: 0x04019FA0 RID: 106400
		private string entityName;

		// Token: 0x04019FA1 RID: 106401
		private string entityNamespace;

		// Token: 0x04019FA2 RID: 106402
		private string systemInstanceName;

		// Token: 0x04019FA3 RID: 106403
		private bool fillDefaultSecondaryColumns;

		// Token: 0x04019FA4 RID: 106404
		private string[] secondaryColumnNames;
	}
}
