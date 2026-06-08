using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class Corrections
{
	private Corrections()
	{
	}

	public static string ConditionallyCorrectConnectionString(string connectionString)
	{
		if (ExposureControl.IsExcelDesktop() && ExposureControl.IsOutOfProcessEnabled())
		{
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(connectionString);
			if (oleDbConnectionStringBuilder.ContainsKey("Location"))
			{
				oleDbConnectionStringBuilder.Remove("Location");
			}
			return oleDbConnectionStringBuilder.ToString();
		}
		return connectionString;
	}
}
