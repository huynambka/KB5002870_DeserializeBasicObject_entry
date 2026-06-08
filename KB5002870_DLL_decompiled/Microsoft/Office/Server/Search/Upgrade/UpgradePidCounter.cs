using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.8.0")]
internal class UpgradePidCounter : SearchAdminDatabaseAction
{
	public override string Description => "Changes the range of PIDs of user defined managed properties to start from 1000 instead of 400";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455553u, string.Format(CultureInfo.InvariantCulture, "User defined PID start at 1000 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql("\r\nDECLARE @lower int -- first possible user defined PID\r\nDECLARE @upper int -- last possible user defined PID\r\nDECLARE @lastPid int -- last actual user defined PID\r\nDECLARE @inc int -- amount to increase the space for OOTB PIDs\r\nSET @lower = 400\r\nSET @upper = 2000000000\r\nSET @inc = 600\r\nSELECT @lastPid = Pid FROM dbo.MSSSchemaHighLevelProps\r\n\r\n-- if there are user defined managed properties, we need to increase the PIDs for them with 600, \r\n-- as the the range 400-1000 is reserved for OOTB managed properties in O15\r\nIF EXISTS (SELECT * FROM dbo.MSSManagedProperties WHERE PID >= @lower AND PID <= @lastPid)\r\nBEGIN\r\n    BEGIN TRANSACTION\r\n    ALTER TABLE dbo.MSSSchemaPropertyMappings NOCHECK CONSTRAINT all\r\n    UPDATE dbo.MSSManagedProperties SET PID = PID + @inc WHERE PID >= @lower AND PID <= @upper\r\n    UPDATE dbo.MSSSchemaPropertyMappings SET PID = PID + @inc WHERE PID >= @lower AND PID <= @upper\r\n    UPDATE dbo.MSSSchemaPropertyMappingsPending SET PID = PID + @inc WHERE PID >= @lower AND PID <= @upper\r\n    UPDATE dbo.MSSManagedPropAliases SET PID = PID + @inc WHERE PID >= @lower AND PID <= @upper\r\n    UPDATE dbo.MSSSchemaHighLevelProps SET Pid = Pid + @inc\r\n    ALTER TABLE dbo.MSSSchemaPropertyMappings WITH CHECK CHECK CONSTRAINT all\r\n    COMMIT TRANSACTION\r\nEND\r\n\r\n-- If there were no MPs in the range 400-1000, we still need to update the PID counter.\r\n-- The counter started at 399 in O14, and starts at 1000 in O15.\r\nIF @lastPid >= @lower - 1 AND @lastPid < @lower + @inc\r\nBEGIN\r\n    UPDATE dbo.MSSSchemaHighLevelProps SET Pid = Pid + @inc + 1\r\nEND\r\nGO\r\n");
	}
}
