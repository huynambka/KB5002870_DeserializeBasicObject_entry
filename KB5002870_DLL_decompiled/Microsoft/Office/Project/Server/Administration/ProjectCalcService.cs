using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("5f7a889b-cf93-404a-87f2-47406740171f")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class ProjectCalcService : ProjectServiceBase
{
	[Persisted]
	private Dictionary<string, int> _calcServiceSettings = s_defaultCalcServiceSettings.ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);

	[Persisted]
	private Dictionary<Guid, int> _currentSessionsPerUser = new Dictionary<Guid, int>();

	private static IReadOnlyDictionary<string, int> s_defaultCalcServiceSettings = SettingDefinition.GetAllDefaultSettings<PCSSettingDefinition>().ToDictionary((KeyValuePair<string, PCSSettingDefinition> kvp) => kvp.Key, (KeyValuePair<string, PCSSettingDefinition> kvp) => kvp.Value.DefaultValue);

	public static ProjectCalcService Local => PsiService.Local.CalcService;

	public override string Description => PrjAdminResourceManager.GetLocalizedString("calc_service_description");

	public override string DisplayName => PrjAdminResourceManager.GetLocalizedString("calc_service_description");

	public override string TypeName => PrjAdminResourceManager.GetLocalizedString("calc_service_typename");

	public override SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn => new SqlDatabaseRole[1] { ContentDatabaseRole.SPDataAccessRole };

	public PCSSettings Settings => new PCSSettings(_calcServiceSettings);

	public IDictionary<Guid, int> CurrentSessionsPerUser => _currentSessionsPerUser;

	public static PCSSettings DefaultPCSSettings => new PCSSettings(s_defaultCalcServiceSettings);

	public ProjectCalcService()
	{
	}

	public ProjectCalcService(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public void UpdatePCSSettings(IReadOnlyDictionary<string, int> newPartialSettings)
	{
		foreach (KeyValuePair<string, int> newPartialSetting in newPartialSettings)
		{
			_calcServiceSettings[newPartialSetting.Key] = newPartialSetting.Value;
		}
		PCSSettings pCSSettings = new PCSSettings(_calcServiceSettings);
		foreach (KeyValuePair<string, int> item in pCSSettings)
		{
			_calcServiceSettings[item.Key] = item.Value;
		}
		((SPPersistedObject)this).Update();
	}

	public void ResetPCSSettings()
	{
		_calcServiceSettings = s_defaultCalcServiceSettings.ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);
		((SPPersistedObject)this).Update();
	}
}
