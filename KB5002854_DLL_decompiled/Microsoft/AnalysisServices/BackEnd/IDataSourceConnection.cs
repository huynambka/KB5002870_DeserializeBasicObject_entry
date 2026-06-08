using System.Collections.ObjectModel;
using System.Data.Common;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;
using Microsoft.Data.ConnectionUI;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataSourceConnection
{
	SqlSecureString ConnectionString { get; set; }

	SqlSecureString SecureConnectionString { get; set; }

	bool ConnectionStringUpdated { get; set; }

	string ConnectionName { get; set; }

	DataSourceType SourceType { get; set; }

	bool IsProviderManaged { get; set; }

	bool IsDataFeedConnection { get; set; }

	bool IsODataV1CompatibilityMode { get; set; }

	string CustomParameters { get; set; }

	ImpersonationInfo ImpersonationInfo { get; set; }

	string DataProvider { get; set; }

	DataProvider ConnectionUIDataProvider { get; }

	RDMSCartridge Cartridge { get; }

	ReadOnlyCollection<IDataTableLight> Tables { get; }

	ReadOnlyCollection<IDataTableLight> Views { get; }

	ReadOnlyCollection<string> Databases { get; }

	string ConnectionUISource { get; set; }

	string ServerVersion { get; }

	void Open(out string connectionIdentifier);

	void Open();

	void Close();

	void Close(string connectionIdentifier);

	DbCommand CreateCommand();
}
