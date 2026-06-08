using System.Data;
using System.Data.Common;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

public interface IDbSchema
{
	DbConnection DbConnection { get; set; }

	DataTable GetSchema();

	DataTable GetSchema(string collectionName);

	DataTable GetSchema(string collectionName, string[] restrictionValues);

	void Dispose();
}
