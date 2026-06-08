using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ILoggingProvider
{
	string TableName { get; }

	byte RetentionPeriod { get; set; }

	IList<SPColumnDefinition> Columns { get; }

	void OnProvisioning();

	void OnUnprovisioning();

	int ExecuteNonQuery(SqlCommand command);

	SqlDataReader ExecuteReader(SqlCommand command);

	void CreateTable(string tableName, IList<SPColumnDefinition> columnDefs);

	void WriteDataRowToServer(string tableName, IList<SPColumnDefinition> columns, DateTime logTime, string machineName, params object[] row);
}
