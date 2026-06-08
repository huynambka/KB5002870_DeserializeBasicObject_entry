namespace Microsoft.Office.Project.Server.Utility.HighCharts;

public class DataLabels
{
	public bool enabled { get; set; }

	public DataLabels(bool enabled)
	{
		this.enabled = enabled;
	}

	internal DataLabels Clone()
	{
		return new DataLabels(enabled);
	}
}
