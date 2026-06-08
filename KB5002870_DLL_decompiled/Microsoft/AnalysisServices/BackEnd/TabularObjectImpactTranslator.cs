using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularObjectImpactTranslator
{
	public virtual ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		return null;
	}

	public virtual ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		return null;
	}

	public virtual ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		return null;
	}

	public virtual ObjectPathImpactItem GetMovedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		return null;
	}

	public virtual string GetProcessedTable(PropertyChangeEntry propertyChangeEntry)
	{
		return null;
	}
}
