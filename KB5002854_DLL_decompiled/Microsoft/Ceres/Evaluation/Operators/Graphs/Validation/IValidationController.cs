namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

public interface IValidationController
{
	GraphStatusMessages ValidateGraph(OperatorGraph graph);

	GraphStatusMessages LocalValidateAndType(OperatorGraph graph);
}
