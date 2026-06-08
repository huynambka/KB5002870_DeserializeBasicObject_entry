namespace Microsoft.AnalysisServices.BackEnd;

public interface IForeignKey
{
	string FKTableSchema { get; set; }

	string FKTableName { get; set; }

	string FKColumnName { get; set; }

	string PKTableSchema { get; set; }

	string PKTableName { get; set; }

	string PKColumnName { get; set; }
}
