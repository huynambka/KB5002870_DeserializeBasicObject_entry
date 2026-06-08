using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class UnsupportedConfigurationDatabaseException : ApplicationException
{
	private string m_Message;

	private string m_Server;

	private string m_Database;

	public string Server => m_Server;

	public string Database => m_Database;

	internal UnsupportedConfigurationDatabaseException(SqlConnectionString connectionString)
	{
		m_Server = null;
		m_Database = null;
		m_Message = "The specified database is not a valid SharePoint Portal Server configuration database.";
		if (connectionString != null)
		{
			m_Server = connectionString.Server;
			m_Database = connectionString.Database;
			m_Message += string.Format(CultureInfo.CurrentCulture, " ({0})", new object[1] { connectionString.ToString("s") });
		}
	}
}
