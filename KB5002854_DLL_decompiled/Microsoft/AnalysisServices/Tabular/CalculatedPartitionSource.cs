using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public class CalculatedPartitionSource : PartitionSource
{
	private string standaloneExpression;

	internal override PartitionSourceType Type => PartitionSourceType.Calculated;

	public string Expression
	{
		get
		{
			if (base.Partition != null)
			{
				return base.Partition.body.QueryDefinition;
			}
			return standaloneExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(Expression, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(base.Partition, "Source.Expression", typeof(string), Expression, value);
				string expression = Expression;
				if (base.Partition != null)
				{
					base.Partition.body.QueryDefinition = value;
				}
				else
				{
					standaloneExpression = value;
				}
				ObjectChangeTracker.RegisterPropertyChanged(base.Partition, "Source.Expression", typeof(string), expression, value);
			}
		}
	}

	internal override void MoveDataToPartition(Partition partition)
	{
		partition.body.QueryDefinition = standaloneExpression;
		standaloneExpression = null;
	}

	internal override void LoadDataFromPartition(Partition partition)
	{
		standaloneExpression = partition.body.QueryDefinition;
	}

	internal override IEnumerable<CustomizedPropertyName> GetCustomizedPropertyNames()
	{
		yield return new CustomizedPropertyName("QueryDefinition", "Source.Expression");
	}
}
