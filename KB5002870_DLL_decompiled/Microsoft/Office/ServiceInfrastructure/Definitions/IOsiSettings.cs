using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public interface IOsiSettings
{
	IEnumerable<OsiSettingDefinition> DefinedSettings { get; }
}
