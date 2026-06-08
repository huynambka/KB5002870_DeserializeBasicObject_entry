namespace Microsoft.AnalysisServices.Turtle;

public sealed class ColumnVariationCollection : NamedObjectCollection<Column, Variation>
{
	internal ColumnVariationCollection(Column parent)
		: base(parent)
	{
	}
}
