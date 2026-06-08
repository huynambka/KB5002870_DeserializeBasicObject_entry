using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingMeasureDescription
{
	internal string Name { get; set; }

	internal string TableName { get; set; }

	internal string Formula { get; set; }

	internal FormatInformation FormatInformation { get; set; }

	internal bool CalculationPropertyVisible { get; set; }

	internal bool IsPrivate { get; set; }

	internal IDictionary<string, string> Annotations { get; set; }

	internal IList<MdxSupportMeasure> MdxSupportMeasures { get; set; }

	internal MdxSupportKpi MdxSupportKpi { get; set; }

	internal string Description { get; set; }

	internal bool IsSimple { get; set; }

	internal int? TableDetailPosition { get; set; }

	internal string DisplayFolder { get; set; }

	internal bool Visible { get; set; }

	internal string AggregatedColumnString { get; set; }

	internal DAXAggregation Aggregation { get; set; }

	public static bool operator ==(DataModelingMeasureDescription left, DataModelingMeasureDescription right)
	{
		if (left.Name == right.Name && left.TableName == right.TableName && left.Formula == right.Formula && left.Visible == right.Visible && left.Annotations == right.Annotations && left.MdxSupportMeasures == right.MdxSupportMeasures && left.MdxSupportKpi == right.MdxSupportKpi && left.Description == right.Description && left.AggregatedColumnString == right.AggregatedColumnString && left.Aggregation == right.Aggregation)
		{
			return left.DisplayFolder == right.DisplayFolder;
		}
		return false;
	}

	public static bool operator !=(DataModelingMeasureDescription left, DataModelingMeasureDescription right)
	{
		return !(left == right);
	}

	public bool Equals(DataModelingMeasureDescription right)
	{
		return this == right;
	}

	public override bool Equals(object obj)
	{
		DataModelingMeasureDescription dataModelingMeasureDescription = obj as DataModelingMeasureDescription;
		if (dataModelingMeasureDescription == null)
		{
			return false;
		}
		return Equals(dataModelingMeasureDescription);
	}

	public override int GetHashCode()
	{
		return Name.GetHashCode() / 3 + TableName.GetHashCode() / 3 + Formula.GetHashCode() / 3;
	}
}
