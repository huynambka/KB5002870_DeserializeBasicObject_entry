using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public class CalculatedTableColumn : Column
{
	public new bool IsNameInferred
	{
		get
		{
			return base.IsNameInferred;
		}
		set
		{
			base.IsNameInferred = value;
		}
	}

	public new bool IsDataTypeInferred
	{
		get
		{
			return base.IsDataTypeInferred;
		}
		set
		{
			base.IsDataTypeInferred = value;
		}
	}

	public new string SourceColumn
	{
		get
		{
			return base.SourceColumn;
		}
		set
		{
			base.SourceColumn = value;
		}
	}

	public new Column ColumnOrigin => base.ColumnOrigin;

	private void OnAfterConstructor()
	{
		base.Type = ColumnType.CalculatedTableColumn;
	}

	public CalculatedTableColumn()
	{
		OnAfterConstructor();
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new CalculatedTableColumn();
	}

	internal override IEnumerable<CustomizedPropertyName> GetCustomizedPropertyNames()
	{
		yield return new CustomizedPropertyName("InferredName", "IsNameInferred");
		yield return new CustomizedPropertyName("InferredDataType", "IsDataTypeInferred");
	}
}
