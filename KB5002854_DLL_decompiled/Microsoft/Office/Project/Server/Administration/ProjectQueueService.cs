using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("AE969B92-08E7-433a-B589-7C819178CA8F")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class ProjectQueueService : ProjectServiceBase
{
	[Persisted]
	private Dictionary<string, int> _queueServiceSettings = s_defaultQueueServiceSettings.ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);

	private static IReadOnlyDictionary<string, int> s_defaultQueueServiceSettings = SettingDefinition.GetAllDefaultSettings<QueueSettingDefinition>().ToDictionary((KeyValuePair<string, QueueSettingDefinition> kvp) => kvp.Key, (KeyValuePair<string, QueueSettingDefinition> kvp) => kvp.Value.DefaultValue);

	public static ProjectQueueService Local => PsiService.Local.QueueService;

	public override string Description => PrjAdminResourceManager.GetLocalizedString("queue_service_description");

	public override string DisplayName => PrjAdminResourceManager.GetLocalizedString("queue_service_description");

	public override string TypeName => PrjAdminResourceManager.GetLocalizedString("queue_service_typename");

	public override SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn => new SqlDatabaseRole[1] { ContentDatabaseRole.SPDataAccessRole };

	public QueueSettings Settings => new QueueSettings(_queueServiceSettings);

	public ProjectQueueService()
	{
	}

	public ProjectQueueService(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public void UpdateQueueSettings(IReadOnlyDictionary<string, int> newPartialSettings)
	{
		foreach (KeyValuePair<string, int> newPartialSetting in newPartialSettings)
		{
			_queueServiceSettings[newPartialSetting.Key] = newPartialSetting.Value;
		}
		QueueSettings queueSettings = new QueueSettings(_queueServiceSettings);
		foreach (KeyValuePair<string, int> item in queueSettings)
		{
			_queueServiceSettings[item.Key] = item.Value;
		}
		((SPPersistedObject)this).Update();
	}

	public void ResetQueueSettings()
	{
		_queueServiceSettings = s_defaultQueueServiceSettings.ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);
		((SPPersistedObject)this).Update();
	}
}
