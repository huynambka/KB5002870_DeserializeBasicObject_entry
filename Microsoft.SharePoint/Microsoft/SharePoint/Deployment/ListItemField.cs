using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A1 RID: 6049
	internal class ListItemField
	{
		// Token: 0x0600FB2C RID: 64300 RVA: 0x0062B71C File Offset: 0x0062991C
		public ListItemField()
			: this(string.Empty, string.Empty, 0)
		{
		}

		// Token: 0x0600FB2D RID: 64301 RVA: 0x0062B72F File Offset: 0x0062992F
		public ListItemField(string name, string sqlColumnName)
			: this(name, sqlColumnName, 0)
		{
		}

		// Token: 0x0600FB2E RID: 64302 RVA: 0x0062B73A File Offset: 0x0062993A
		public ListItemField(string name, string sqlColumnName, int row)
		{
			this.m_Name = name;
			this.m_SqlColumnName = sqlColumnName;
			this.m_Row = row;
			this.m_Row2 = this.m_Row;
		}

		// Token: 0x17004D4A RID: 19786
		// (get) Token: 0x0600FB2F RID: 64303 RVA: 0x0062B763 File Offset: 0x00629963
		// (set) Token: 0x0600FB30 RID: 64304 RVA: 0x0062B76B File Offset: 0x0062996B
		public int Row
		{
			get
			{
				return this.m_Row;
			}
			set
			{
				this.m_Row = value;
			}
		}

		// Token: 0x17004D4B RID: 19787
		// (get) Token: 0x0600FB31 RID: 64305 RVA: 0x0062B774 File Offset: 0x00629974
		// (set) Token: 0x0600FB32 RID: 64306 RVA: 0x0062B77C File Offset: 0x0062997C
		public int Row2
		{
			get
			{
				return this.m_Row2;
			}
			set
			{
				this.m_Row2 = value;
			}
		}

		// Token: 0x17004D4C RID: 19788
		// (get) Token: 0x0600FB33 RID: 64307 RVA: 0x0062B785 File Offset: 0x00629985
		// (set) Token: 0x0600FB34 RID: 64308 RVA: 0x0062B78D File Offset: 0x0062998D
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

		// Token: 0x17004D4D RID: 19789
		// (get) Token: 0x0600FB35 RID: 64309 RVA: 0x0062B796 File Offset: 0x00629996
		// (set) Token: 0x0600FB36 RID: 64310 RVA: 0x0062B79E File Offset: 0x0062999E
		public string SqlColumnName
		{
			get
			{
				return this.m_SqlColumnName;
			}
			set
			{
				this.m_SqlColumnName = value;
			}
		}

		// Token: 0x17004D4E RID: 19790
		// (get) Token: 0x0600FB37 RID: 64311 RVA: 0x0062B7A7 File Offset: 0x006299A7
		// (set) Token: 0x0600FB38 RID: 64312 RVA: 0x0062B7C3 File Offset: 0x006299C3
		public string SqlAlias
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Alias))
				{
					return this.SqlColumnName;
				}
				return this.m_Alias;
			}
			set
			{
				this.m_Alias = value;
			}
		}

		// Token: 0x17004D4F RID: 19791
		// (get) Token: 0x0600FB39 RID: 64313 RVA: 0x0062B7CC File Offset: 0x006299CC
		public bool HasSqlColumnName2
		{
			get
			{
				return !string.IsNullOrEmpty(this.SqlColumnName2);
			}
		}

		// Token: 0x17004D50 RID: 19792
		// (get) Token: 0x0600FB3A RID: 64314 RVA: 0x0062B7DC File Offset: 0x006299DC
		// (set) Token: 0x0600FB3B RID: 64315 RVA: 0x0062B7E4 File Offset: 0x006299E4
		public string SqlColumnName2
		{
			get
			{
				return this.m_SqlColumnName2;
			}
			set
			{
				this.m_SqlColumnName2 = value;
			}
		}

		// Token: 0x17004D51 RID: 19793
		// (get) Token: 0x0600FB3C RID: 64316 RVA: 0x0062B7ED File Offset: 0x006299ED
		// (set) Token: 0x0600FB3D RID: 64317 RVA: 0x0062B7F5 File Offset: 0x006299F5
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

		// Token: 0x04009B2D RID: 39725
		private int m_Row;

		// Token: 0x04009B2E RID: 39726
		private int m_Row2;

		// Token: 0x04009B2F RID: 39727
		private Guid m_Id;

		// Token: 0x04009B30 RID: 39728
		private string m_SqlColumnName;

		// Token: 0x04009B31 RID: 39729
		private string m_SqlColumnName2;

		// Token: 0x04009B32 RID: 39730
		private string m_Alias;

		// Token: 0x04009B33 RID: 39731
		private string m_Name;
	}
}
