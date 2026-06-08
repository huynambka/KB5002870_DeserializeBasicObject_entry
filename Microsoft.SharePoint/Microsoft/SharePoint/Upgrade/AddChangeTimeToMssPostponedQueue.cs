using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032D1 RID: 13009
	[TargetSchemaVersion("16.0.22.0")]
	internal class AddChangeTimeToMssPostponedQueue : SPSearchDatabaseAction
	{
		// Token: 0x17009E6B RID: 40555
		// (get) Token: 0x0601EA9D RID: 125597 RVA: 0x00A89A34 File Offset: 0x00A87C34
		public override string Description
		{
			get
			{
				return "Add ChangeTime to MssPostponedQueue ";
			}
		}

		// Token: 0x0601EA9E RID: 125598 RVA: 0x00A89A3C File Offset: 0x00A87C3C
		public override void Upgrade()
		{
			string text = " IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID(N'[spsearch].[MSSPostponedQueue]') AND name = 'ChangeTime')  BEGIN     ALTER TABLE [spsearch].[MSSPostponedQueue] ADD ChangeTime datetime NULL  END";
			base.ExecuteSql(text, 0);
			string text2 = "IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF') EXEC sys.sp_refreshsqlmodule '[{0}].[{1}]'";
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSPostponedQueue_ProcessTime_Top1000"), 0);
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSPostponedQueue_DocID"), 0);
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSPostponedQueue_ProcessTime"), 0);
			base.ExecuteSql(string.Format(text2, "spsearch", "TVF_MSSPostponedQueue_CanIgnore"), 0);
		}
	}
}
