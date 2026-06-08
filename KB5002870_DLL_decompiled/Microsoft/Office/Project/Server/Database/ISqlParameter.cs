namespace Microsoft.Office.Project.Server.Database;

public interface ISqlParameter
{
	string Name { get; }

	string Type { get; }

	bool IsTableType { get; }
}
