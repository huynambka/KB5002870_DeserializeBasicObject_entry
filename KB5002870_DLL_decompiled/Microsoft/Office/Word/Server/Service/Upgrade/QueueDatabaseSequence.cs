using System.Runtime.InteropServices;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Word.Server.Service.Upgrade;

[ActionBaseType(typeof(QueueDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.0.0")]
[Guid("DC915D52-DEBD-4326-81B2-C2997DC47CDD")]
[TargetSchemaVersion("16.0.1.1")]
[TargetUpgradableObject(typeof(QueueDatabase))]
internal sealed class QueueDatabaseSequence : SPDatabaseSequence
{
	protected override string DatabaseConnectionString => ((SPDatabase)QueueDatabase).DatabaseConnectionString;

	internal string ConnectionString => ((SPDatabaseSequence)this).DatabaseConnectionString;

	private QueueDatabase QueueDatabase => (QueueDatabase)((SPSequence)this).UpgradableObject;

	public override void Upgrade()
	{
		((SPDatabaseSequence)this).Upgrade();
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("Template\\sql\\WordServer.sql");
		SqlSession session = SqlSession.GetSession(((SPDatabaseSequence)this).DatabaseConnectionString);
		session.ExecuteScript(currentGenericSetupPath);
	}
}
