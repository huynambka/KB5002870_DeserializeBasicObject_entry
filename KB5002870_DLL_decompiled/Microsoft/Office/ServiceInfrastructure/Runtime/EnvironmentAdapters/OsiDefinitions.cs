using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class OsiDefinitions
{
	public IEnumerable<Assembly> Assemblies { get; private set; }

	public IEnumerable<IOsiPerfCountersDefinition> PerfCounterDefinitions { get; private set; }

	public IEnumerable<Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings> SettingsDefinitions { get; private set; }

	public IEnumerable<IOsiUlsCategoriesDefinition> UlsCategoryDefinitions { get; private set; }

	public IEnumerable<IOsiActivitiesDefinition> ActivityDefinitions { get; private set; }

	public OsiDefinitions(IEnumerable<Assembly> assemblies, IEnumerable<IOsiPerfCountersDefinition> perfCounterDefinitions, IEnumerable<Microsoft.Office.ServiceInfrastructure.Runtime.Settings.IOsiSettings> settingsDefinitions, IEnumerable<IOsiUlsCategoriesDefinition> ulsCategoryDefinitions, IEnumerable<IOsiActivitiesDefinition> activityDefinitions)
	{
		Assemblies = assemblies;
		PerfCounterDefinitions = perfCounterDefinitions;
		SettingsDefinitions = settingsDefinitions;
		UlsCategoryDefinitions = ulsCategoryDefinitions;
		ActivityDefinitions = activityDefinitions;
	}
}
