using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal abstract class SPSQLDiagnosticDataProvider : SPDiagnosticDataProvider
{
	protected SPDatabase m_Database;

	public SPSQLDiagnosticDataProvider(SPDatabase database)
	{
		m_Database = database;
	}
}
