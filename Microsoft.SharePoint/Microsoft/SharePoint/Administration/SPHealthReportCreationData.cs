using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008FF RID: 2303
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHealthReportCreationData : SPAutoSerializingObject
	{
		// Token: 0x17001AC0 RID: 6848
		// (get) Token: 0x06005F92 RID: 24466 RVA: 0x002D8213 File Offset: 0x002D6413
		// (set) Token: 0x06005F93 RID: 24467 RVA: 0x002D821B File Offset: 0x002D641B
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

		// Token: 0x17001AC1 RID: 6849
		// (get) Token: 0x06005F94 RID: 24468 RVA: 0x002D8224 File Offset: 0x002D6424
		// (set) Token: 0x06005F95 RID: 24469 RVA: 0x002D822C File Offset: 0x002D642C
		public string Query
		{
			get
			{
				return this.m_Query;
			}
			set
			{
				this.m_Query = value;
			}
		}

		// Token: 0x17001AC2 RID: 6850
		// (get) Token: 0x06005F96 RID: 24470 RVA: 0x002D8235 File Offset: 0x002D6435
		// (set) Token: 0x06005F97 RID: 24471 RVA: 0x002D823D File Offset: 0x002D643D
		public bool IsStoreProcedure
		{
			get
			{
				return this.m_IsStoreProcedure;
			}
			set
			{
				this.m_IsStoreProcedure = value;
			}
		}

		// Token: 0x17001AC3 RID: 6851
		// (get) Token: 0x06005F98 RID: 24472 RVA: 0x002D8246 File Offset: 0x002D6446
		// (set) Token: 0x06005F99 RID: 24473 RVA: 0x002D824E File Offset: 0x002D644E
		public bool SupportSelectWebApplication
		{
			get
			{
				return this.m_SupportSelectWebApplication;
			}
			set
			{
				this.m_SupportSelectWebApplication = value;
			}
		}

		// Token: 0x17001AC4 RID: 6852
		// (get) Token: 0x06005F9A RID: 24474 RVA: 0x002D8257 File Offset: 0x002D6457
		// (set) Token: 0x06005F9B RID: 24475 RVA: 0x002D825F File Offset: 0x002D645F
		public bool SupportLogTime
		{
			get
			{
				return this.m_SupportLogTime;
			}
			set
			{
				this.m_SupportLogTime = value;
			}
		}

		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x06005F9C RID: 24476 RVA: 0x002D8268 File Offset: 0x002D6468
		// (set) Token: 0x06005F9D RID: 24477 RVA: 0x002D8270 File Offset: 0x002D6470
		public bool SupportMaxRows
		{
			get
			{
				return this.m_SupportMaxRows;
			}
			set
			{
				this.m_SupportMaxRows = value;
			}
		}

		// Token: 0x17001AC6 RID: 6854
		// (get) Token: 0x06005F9E RID: 24478 RVA: 0x002D8279 File Offset: 0x002D6479
		// (set) Token: 0x06005F9F RID: 24479 RVA: 0x002D8281 File Offset: 0x002D6481
		public int RowLimit
		{
			get
			{
				return this.m_RowLimit;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_RowLimit = value;
			}
		}

		// Token: 0x17001AC7 RID: 6855
		// (get) Token: 0x06005FA0 RID: 24480 RVA: 0x002D8299 File Offset: 0x002D6499
		// (set) Token: 0x06005FA1 RID: 24481 RVA: 0x002D82A1 File Offset: 0x002D64A1
		public bool SupportMachineName
		{
			get
			{
				return this.m_SupportMachineName;
			}
			set
			{
				this.m_SupportMachineName = value;
			}
		}

		// Token: 0x17001AC8 RID: 6856
		// (get) Token: 0x06005FA2 RID: 24482 RVA: 0x002D82AA File Offset: 0x002D64AA
		// (set) Token: 0x06005FA3 RID: 24483 RVA: 0x002D82B2 File Offset: 0x002D64B2
		public IList<string> ColumnNames
		{
			get
			{
				return this.m_ColumnNames;
			}
			set
			{
				this.m_ColumnNames = new List<string>(value);
			}
		}

		// Token: 0x06005FA4 RID: 24484 RVA: 0x002D82C0 File Offset: 0x002D64C0
		public SPHealthReportCreationData()
		{
		}

		// Token: 0x06005FA5 RID: 24485 RVA: 0x002D82D0 File Offset: 0x002D64D0
		public SPHealthReportCreationData(string name, string sql)
			: this(name, sql, false, false, false, false, false, null)
		{
		}

		// Token: 0x06005FA6 RID: 24486 RVA: 0x002D82EC File Offset: 0x002D64EC
		public SPHealthReportCreationData(string name, string sql, bool isStoreProcedure)
			: this(name, sql, isStoreProcedure, false, false, false, false, null)
		{
		}

		// Token: 0x06005FA7 RID: 24487 RVA: 0x002D8308 File Offset: 0x002D6508
		public SPHealthReportCreationData(string name, string sql, bool isStoreProcedure, bool supportSelectWebApplication, bool supportLogTime, bool supportMachineName, bool supportMaxRows)
			: this(name, sql, isStoreProcedure, supportSelectWebApplication, supportLogTime, supportMachineName, supportMaxRows, null)
		{
		}

		// Token: 0x06005FA8 RID: 24488 RVA: 0x002D8328 File Offset: 0x002D6528
		public SPHealthReportCreationData(string name, string sql, bool isStoreProcedure, bool supportSelectWebApplication, bool supportLogTime, bool supportMachineName, bool supportMaxRows, List<string> columnNames)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (sql == null)
			{
				throw new ArgumentNullException("sql");
			}
			this.m_Name = name;
			this.m_Query = sql;
			this.m_IsStoreProcedure = isStoreProcedure;
			this.m_SupportSelectWebApplication = supportSelectWebApplication;
			this.m_SupportLogTime = supportLogTime;
			this.m_SupportMaxRows = supportMaxRows;
			this.m_SupportMachineName = supportMachineName;
			this.m_ColumnNames = columnNames;
		}

		// Token: 0x0400396B RID: 14699
		[Persisted]
		private string m_Name;

		// Token: 0x0400396C RID: 14700
		[Persisted]
		private List<string> m_ColumnNames;

		// Token: 0x0400396D RID: 14701
		[Persisted]
		private string m_Query;

		// Token: 0x0400396E RID: 14702
		[Persisted]
		private bool m_IsStoreProcedure;

		// Token: 0x0400396F RID: 14703
		[Persisted]
		private bool m_SupportSelectWebApplication;

		// Token: 0x04003970 RID: 14704
		[Persisted]
		private bool m_SupportLogTime;

		// Token: 0x04003971 RID: 14705
		[Persisted]
		private bool m_SupportMachineName;

		// Token: 0x04003972 RID: 14706
		[Persisted]
		private bool m_SupportMaxRows;

		// Token: 0x04003973 RID: 14707
		[Persisted]
		private int m_RowLimit = 100;
	}
}
