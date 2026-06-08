using System.Runtime.InteropServices;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.TranslationServices;

[ActionBaseType(typeof(QueueDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.0.0")]
[Guid("316cd238-856f-4c4c-b983-622ce6f3130c")]
[TargetSchemaVersion("16.0.1.1")]
[TargetUpgradableObject(typeof(QueueDatabase))]
internal sealed class QueueDatabaseSequence : SPDatabaseSequence
{
	protected override string DatabaseConnectionString => ((SPDatabase)(QueueDatabase)((SPSequence)this).UpgradableObject).DatabaseConnectionString;

	internal string ConnectionStringInternal => ((SPDatabaseSequence)this).DatabaseConnectionString;

	public override void Upgrade()
	{
		((SPDatabaseSequence)this).Upgrade();
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("Template\\sql\\TranslationQueue.sql");
		SqlSession session = SqlSession.GetSession(((SPDatabaseSequence)this).DatabaseConnectionString);
		session.ExecuteScript(currentGenericSetupPath);
	}
}
