namespace Microsoft.Office.Project.Server.Database;

internal class SqlParameter : ISqlParameter
{
	public string Name { get; private set; }

	public string Type { get; private set; }

	public bool IsTableType { get; private set; }

	public SqlParameter(string name, string type, bool isTableType)
	{
		Name = name;
		Type = type;
		IsTableType = isTableType;
	}
}
