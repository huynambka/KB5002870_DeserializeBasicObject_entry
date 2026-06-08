using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("AA59ADDF-7B60-480a-91E3-0C0B031C06E4")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class ProjectEventService : ProjectServiceBase
{
	[Persisted]
	private Dictionary<string, int> _eventServiceSettings = s_defaultEventServiceSettings.ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);

	private static IReadOnlyDictionary<string, int> s_defaultEventServiceSettings = SettingDefinition.GetAllDefaultSettings<EventServiceSettingDefinition>().ToDictionary((KeyValuePair<string, EventServiceSettingDefinition> kvp) => kvp.Key, (KeyValuePair<string, EventServiceSettingDefinition> kvp) => kvp.Value.DefaultValue);

	public static ProjectEventService Local => PsiService.Local.EventService;

	public override string Description => PrjAdminResourceManager.GetLocalizedString("event_service_description");

	public override string DisplayName => PrjAdminResourceManager.GetLocalizedString("event_service_description");

	public override string TypeName => PrjAdminResourceManager.GetLocalizedString("event_service_typename");

	public override SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn => new SqlDatabaseRole[1] { ContentDatabaseRole.SPDataAccessRole };

	public EventServiceSettings Settings => new EventServiceSettings(_eventServiceSettings);

	public ProjectEventService()
	{
	}

	public ProjectEventService(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public void UpdateEventServiceSettings(IReadOnlyDictionary<string, int> newPartialSettings)
	{
		foreach (KeyValuePair<string, int> newPartialSetting in newPartialSettings)
		{
			_eventServiceSettings[newPartialSetting.Key] = newPartialSetting.Value;
		}
		EventServiceSettings eventServiceSettings = new EventServiceSettings(_eventServiceSettings);
		foreach (KeyValuePair<string, int> item in eventServiceSettings)
		{
			_eventServiceSettings[item.Key] = item.Value;
		}
		((SPPersistedObject)this).Update();
	}

	public void ResetEventServiceSettings()
	{
		_eventServiceSettings = s_defaultEventServiceSettings.ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);
		((SPPersistedObject)this).Update();
	}
}
