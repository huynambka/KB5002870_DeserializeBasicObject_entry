using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017AC RID: 6060
	internal sealed class SPLoggerObject
	{
		// Token: 0x0600FB9A RID: 64410 RVA: 0x006328F0 File Offset: 0x00630AF0
		public SPLoggerObject(string type, string name)
		{
			this.m_Name = name;
			this.m_Type = type;
		}

		// Token: 0x17004D57 RID: 19799
		// (get) Token: 0x0600FB9B RID: 64411 RVA: 0x00632906 File Offset: 0x00630B06
		// (set) Token: 0x0600FB9C RID: 64412 RVA: 0x0063290E File Offset: 0x00630B0E
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17004D58 RID: 19800
		// (get) Token: 0x0600FB9D RID: 64413 RVA: 0x00632917 File Offset: 0x00630B17
		// (set) Token: 0x0600FB9E RID: 64414 RVA: 0x0063291F File Offset: 0x00630B1F
		public string Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x17004D59 RID: 19801
		// (get) Token: 0x0600FB9F RID: 64415 RVA: 0x00632928 File Offset: 0x00630B28
		// (set) Token: 0x0600FBA0 RID: 64416 RVA: 0x00632930 File Offset: 0x00630B30
		public ushort Indention
		{
			get
			{
				return this.m_Indention;
			}
			set
			{
				this.m_Indention = value;
			}
		}

		// Token: 0x17004D5A RID: 19802
		// (get) Token: 0x0600FBA1 RID: 64417 RVA: 0x00632939 File Offset: 0x00630B39
		// (set) Token: 0x0600FBA2 RID: 64418 RVA: 0x00632941 File Offset: 0x00630B41
		public SPImportObject DeploymentObject
		{
			get
			{
				return this.m_DeplObject;
			}
			set
			{
				this.m_DeplObject = value;
			}
		}

		// Token: 0x04009B4B RID: 39755
		private string m_Name;

		// Token: 0x04009B4C RID: 39756
		private string m_Type;

		// Token: 0x04009B4D RID: 39757
		private ushort m_Indention;

		// Token: 0x04009B4E RID: 39758
		private SPImportObject m_DeplObject;
	}
}
