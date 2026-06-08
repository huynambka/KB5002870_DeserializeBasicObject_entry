namespace Microsoft.Office.Project.Server.Database;

public interface IDefaultConstraint : IConstraint
{
	string DefaultExpression { get; }
}
