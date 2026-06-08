using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal interface ISPDataSourceMigrator
{
	string SourceConnectionString { get; set; }

	string DestConnectionString { get; set; }

	string SourceDatabaseName { get; }

	string DestDatabaseName { get; }

	SqlSession SourceSqlSessionSafe { get; }

	SqlSession SourceSqlSession { get; }

	SqlSession DestSqlSessionSafe { get; }

	SqlSession DestSqlSession { get; }

	bool Migrateable();

	void PreDetach(string dataBaseName);

	void PostAttach();
}
