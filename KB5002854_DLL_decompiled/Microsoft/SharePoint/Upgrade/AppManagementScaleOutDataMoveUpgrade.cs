using System.Globalization;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class AppManagementScaleOutDataMoveUpgrade : AppManagementServiceDatabaseAction
{
	private const string EnsureChangesSql = "\r\n             ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      LowerSubRangePoint varbinary(33) NULL,\r\n                      LowerSubRangeMode tinyint NULL,\r\n                      UpperSubRangePoint varbinary(33) NULL,\r\n                      UpperSubRangeMode tinyint NULL\r\n            ";

	public override string Description => "Schema changes introduced by the scale out data move.";

	public override void Upgrade()
	{
		base.Log.DebugTag(2458184u, string.Format(CultureInfo.InvariantCulture, "Adding schema changes for the scale out data move."));
		ExecuteDataDefinitionMethod(SqlSession, "\r\n             ALTER TABLE [dbo].[DataRange]\r\n                  ADD\r\n                      LowerSubRangePoint varbinary(33) NULL,\r\n                      LowerSubRangeMode tinyint NULL,\r\n                      UpperSubRangePoint varbinary(33) NULL,\r\n                      UpperSubRangeMode tinyint NULL\r\n            ");
	}
}
