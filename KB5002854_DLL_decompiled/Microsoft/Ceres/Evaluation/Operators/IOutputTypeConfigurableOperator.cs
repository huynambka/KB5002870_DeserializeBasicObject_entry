using System.Collections.Generic;

namespace Microsoft.Ceres.Evaluation.Operators;

public interface IOutputTypeConfigurableOperator
{
	IEnumerable<FieldDefinition> Schema { get; set; }

	bool HasReadOnlySchema { get; }

	int SortedPrefix { get; set; }

	bool HasReadOnlySortedPrefix { get; }

	IEnumerable<string> PrimaryKeys { get; set; }
}
