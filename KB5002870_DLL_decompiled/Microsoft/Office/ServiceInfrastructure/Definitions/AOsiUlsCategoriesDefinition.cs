using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public abstract class AOsiUlsCategoriesDefinition : AOsiSettings, IOsiUlsCategoriesDefinition
{
	public abstract IEnumerable<OsiUlsCategory> DefinedUlsCategories { get; }

	public override IEnumerable<IOsiSetting> DefinedSettings => DefinedUlsCategories.Select((OsiUlsCategory category) => category.TraceThresholdSetting).Union(DefinedUlsCategories.Select((OsiUlsCategory category) => category.EventThresholdSetting));
}
