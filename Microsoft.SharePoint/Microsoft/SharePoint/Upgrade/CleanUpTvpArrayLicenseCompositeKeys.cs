using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030C6 RID: 12486
	[TargetSchemaVersion("15.0.15.0")]
	internal class CleanUpTvpArrayLicenseCompositeKeys : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B71 RID: 39793
		// (get) Token: 0x0601E3F7 RID: 123895 RVA: 0x00A77EC6 File Offset: 0x00A760C6
		public override string Description
		{
			get
			{
				return "Cleanup tvpArrayLicenseCompositeKeys";
			}
		}

		// Token: 0x0601E3F8 RID: 123896 RVA: 0x00A77ECD File Offset: 0x00A760CD
		public override void Upgrade()
		{
			base.Log.DebugTag(2458202U, string.Format(CultureInfo.InvariantCulture, "Running upgrade action to cleanup tvpArrayLicenseCompositeKeys", new object[0]));
			base.ExecuteDataDefinitionMethod(this.SqlSession, "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_AM_GetManageableAppLicensesForProductIds' + N']') AND type = 'P') \r\n                DROP PROCEDURE [dbo].[proc_AM_GetManageableAppLicensesForProductIds]\r\n\r\n            IF  EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'tvpArrayLicenseCompositeKeys' AND ss.name = N'dbo')\r\n                DROP TYPE [dbo].[tvpArrayLicenseCompositeKeys]\r\n            ");
		}

		// Token: 0x040192E5 RID: 103141
		private const string sqlstr = "\r\n            IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'proc_AM_GetManageableAppLicensesForProductIds' + N']') AND type = 'P') \r\n                DROP PROCEDURE [dbo].[proc_AM_GetManageableAppLicensesForProductIds]\r\n\r\n            IF  EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'tvpArrayLicenseCompositeKeys' AND ss.name = N'dbo')\r\n                DROP TYPE [dbo].[tvpArrayLicenseCompositeKeys]\r\n            ";
	}
}
