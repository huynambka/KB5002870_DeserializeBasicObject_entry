namespace Microsoft.Office.Audit.Schema;

public struct CsvDataInfo
{
	public readonly string Name;

	public readonly string Data;

	public CsvDataInfo(string name, string data)
	{
		Name = name;
		Data = data;
	}
}
