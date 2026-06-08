using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public interface IOsiActivitiesDefinition
{
	string EtwProviderName { get; }

	IEnumerable<IOsiActivityDefinition> DefinedActivities { get; }
}
