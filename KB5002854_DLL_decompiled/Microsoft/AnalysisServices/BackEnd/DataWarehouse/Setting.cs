namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse;

public class Setting
{
	private string name;

	private object value;

	public string Name => name;

	public object Value => value;

	public Setting(string name, object value)
	{
		this.name = name;
		this.value = value;
	}
}
