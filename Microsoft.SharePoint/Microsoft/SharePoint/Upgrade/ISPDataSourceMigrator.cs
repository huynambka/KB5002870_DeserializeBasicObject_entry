using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200336D RID: 13165
	internal interface ISPDataSourceMigrator
	{
		// Token: 0x17009FB1 RID: 40881
		// (get) Token: 0x0601EE14 RID: 126484
		// (set) Token: 0x0601EE15 RID: 126485
		string SourceConnectionString { get; set; }

		// Token: 0x17009FB2 RID: 40882
		// (get) Token: 0x0601EE16 RID: 126486
		// (set) Token: 0x0601EE17 RID: 126487
		string DestConnectionString { get; set; }

		// Token: 0x17009FB3 RID: 40883
		// (get) Token: 0x0601EE18 RID: 126488
		string SourceDatabaseName { get; }

		// Token: 0x17009FB4 RID: 40884
		// (get) Token: 0x0601EE19 RID: 126489
		string DestDatabaseName { get; }

		// Token: 0x17009FB5 RID: 40885
		// (get) Token: 0x0601EE1A RID: 126490
		SqlSession SourceSqlSessionSafe { get; }

		// Token: 0x17009FB6 RID: 40886
		// (get) Token: 0x0601EE1B RID: 126491
		SqlSession SourceSqlSession { get; }

		// Token: 0x17009FB7 RID: 40887
		// (get) Token: 0x0601EE1C RID: 126492
		SqlSession DestSqlSessionSafe { get; }

		// Token: 0x17009FB8 RID: 40888
		// (get) Token: 0x0601EE1D RID: 126493
		SqlSession DestSqlSession { get; }

		// Token: 0x0601EE1E RID: 126494
		bool Migrateable();

		// Token: 0x0601EE1F RID: 126495
		void PreDetach(string dataBaseName);

		// Token: 0x0601EE20 RID: 126496
		void PostAttach();
	}
}
