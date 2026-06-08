namespace Microsoft.Office.Project.Server.Database;

internal class DataType : IDataType
{
	public string Name { get; private set; }

	public DataType(string name)
	{
		Name = name;
	}
}
