namespace Microsoft.Office.Project.Server.Utility.HighCharts;

public class Series
{
	public string name { get; set; }

	public string type { get; set; }

	public double[] data { get; set; }

	public string step { get; set; }

	public string stack { get; set; }

	public DataLabels dataLabels { get; set; }

	public Series(string name, double[] data, string type, string step, string stack, DataLabels dataLabels)
	{
		this.name = name;
		this.data = data;
		this.type = type;
		this.step = step;
		this.stack = stack;
		this.dataLabels = dataLabels;
	}

	internal Series Clone()
	{
		double[] array = new double[data.Length];
		data.CopyTo(array, 0);
		return new Series(name, array, type, step, stack, dataLabels.Clone());
	}
}
