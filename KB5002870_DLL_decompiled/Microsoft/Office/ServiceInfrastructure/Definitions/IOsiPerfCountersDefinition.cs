using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public interface IOsiPerfCountersDefinition
{
	IEnumerable<OsiPerfCounterCategory> DefinedPerfCounterCategories { get; }
}
