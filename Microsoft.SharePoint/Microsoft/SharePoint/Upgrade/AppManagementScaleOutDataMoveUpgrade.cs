using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030B8 RID: 12472
	[TargetSchemaVersion("15.0.1.0")]
	internal class AppManagementScaleOutDataMoveUpgrade : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B63 RID: 39779
		// (get) Token: 0x0601E3C6 RID: 123846 RVA: 0x00A779E4 File Offset: 0x00A75BE4
		public override string Description
		{
			get
			{
				return "Schema changes introduced by the scale out data move.";
			}
		}

		// Token: 0x0601E3C7 RID: 123847 RVA: 0x00A779EB File Offset: 0x00A75BEB
		public override void Upgrade()
		{
			base.Log.DebugTag(2458184U, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the scale out data move.", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n             ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      LowerSubRangePoint varbinary(33) NULL,\r\n                      LowerSubRangeMode tinyint NULL,\r\n                      UpperSubRangePoint varbinary(33) NULL,\r\n                      UpperSubRangeMode tinyint NULL\r\n            ");
		}

		// Token: 0x040192D7 RID: 103127
		private const string EnsureChangesSql = "\r\n             ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      LowerSubRangePoint varbinary(33) NULL,\r\n                      LowerSubRangeMode tinyint NULL,\r\n                      UpperSubRangePoint varbinary(33) NULL,\r\n                      UpperSubRangeMode tinyint NULL\r\n            ";
	}
}
