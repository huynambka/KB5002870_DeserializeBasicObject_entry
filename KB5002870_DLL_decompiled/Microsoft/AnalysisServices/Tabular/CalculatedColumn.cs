using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public class CalculatedColumn : Column
{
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

	public new string Expression
	{
		get
		{
			return base.Expression;
		}
		set
		{
			base.Expression = value;
		}
	}

	private void OnAfterConstructor()
	{
		base.Type = ColumnType.Calculated;
	}

	public CalculatedColumn()
	{
		OnAfterConstructor();
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new CalculatedColumn();
	}

	internal override IEnumerable<CustomizedPropertyName> GetCustomizedPropertyNames()
	{
		yield return new CustomizedPropertyName("InferredDataType", "IsDataTypeInferred");
	}
}
