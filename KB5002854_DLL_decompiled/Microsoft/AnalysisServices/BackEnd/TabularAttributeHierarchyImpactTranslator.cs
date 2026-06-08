using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularAttributeHierarchyImpactTranslator : TabularObjectImpactTranslator
{
	public override string GetProcessedTable(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((NamedMetadataObject)((AttributeHierarchy)propertyChangeEntry.Object).Column.Table).Name;
	}
}
