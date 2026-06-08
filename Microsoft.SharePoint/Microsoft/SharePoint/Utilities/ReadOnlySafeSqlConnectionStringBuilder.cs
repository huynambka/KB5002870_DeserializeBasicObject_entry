using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200270A RID: 9994
	internal class ReadOnlySafeSqlConnectionStringBuilder
	{
		// Token: 0x0601816D RID: 98669 RVA: 0x0091ACA4 File Offset: 0x00918EA4
		public ReadOnlySafeSqlConnectionStringBuilder(SafeSqlConnectionStringBuilder builder)
		{
			this.m_builder = builder;
		}

		// Token: 0x17007437 RID: 29751
		// (get) Token: 0x0601816E RID: 98670 RVA: 0x0091ACB3 File Offset: 0x00918EB3
		public string InitialCatalog
		{
			get
			{
				return this.m_builder.InitialCatalog;
			}
		}

		// Token: 0x17007438 RID: 29752
		// (get) Token: 0x0601816F RID: 98671 RVA: 0x0091ACC0 File Offset: 0x00918EC0
		public string DataSource
		{
			get
			{
				return this.m_builder.DataSource;
			}
		}

		// Token: 0x17007439 RID: 29753
		// (get) Token: 0x06018170 RID: 98672 RVA: 0x0091ACCD File Offset: 0x00918ECD
		public bool IntegratedSecurity
		{
			get
			{
				return this.m_builder.IntegratedSecurity;
			}
		}

		// Token: 0x1700743A RID: 29754
		// (get) Token: 0x06018171 RID: 98673 RVA: 0x0091ACDA File Offset: 0x00918EDA
		public int ConnectTimeout
		{
			get
			{
				return this.m_builder.ConnectTimeout;
			}
		}

		// Token: 0x1700743B RID: 29755
		// (get) Token: 0x06018172 RID: 98674 RVA: 0x0091ACE7 File Offset: 0x00918EE7
		public bool AsynchronousProcessing
		{
			get
			{
				return this.m_builder.AsynchronousProcessing;
			}
		}

		// Token: 0x1700743C RID: 29756
		// (get) Token: 0x06018173 RID: 98675 RVA: 0x0091ACF4 File Offset: 0x00918EF4
		public string UserID
		{
			get
			{
				return this.m_builder.UserID;
			}
		}

		// Token: 0x1700743D RID: 29757
		// (get) Token: 0x06018174 RID: 98676 RVA: 0x0091AD01 File Offset: 0x00918F01
		public string Password
		{
			get
			{
				return this.m_builder.Password;
			}
		}

		// Token: 0x0400F547 RID: 62791
		private SafeSqlConnectionStringBuilder m_builder;
	}
}
