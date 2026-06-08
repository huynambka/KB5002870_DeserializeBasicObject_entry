using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SystemSchemaUpgradeAction
{
	public enum UpgradeActionType
	{
		Light,
		Heavy,
		Free
	}

	public Version Version { get; private set; }

	public string ScrubFreeVersion { get; private set; }

	public Action<SecureSqlCommand, SystemSchemaUpgradeEntities, SystemSchemaUpgradeActions2.DeferredActions, IDatabaseConfiguration> Action { get; private set; }

	public UpgradeActionType ActionType { get; private set; }

	public SystemSchemaUpgradeAction(Version version, Action<SecureSqlCommand, SystemSchemaUpgradeEntities, SystemSchemaUpgradeActions2.DeferredActions, IDatabaseConfiguration> action, UpgradeActionType actionType = UpgradeActionType.Light)
	{
		Version = version;
		ScrubFreeVersion = StringUtilities.ToScrubFreeVersionString(version);
		Action = action;
		ActionType = actionType;
	}

	public static void DoNothing(SecureSqlCommand command, SystemSchemaUpgradeEntities entities, SystemSchemaUpgradeActions2.DeferredActions deferredActions, IDatabaseConfiguration dbConfig)
	{
	}

	public static void Fail(SecureSqlCommand command, SystemSchemaUpgradeEntities entities, SystemSchemaUpgradeActions2.DeferredActions deferredActions, IDatabaseConfiguration dbConfig)
	{
		ULS.SendTraceTag(6681569u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "The application's schema version is too old for us to know how to upgrade it.");
		throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
	}
}
