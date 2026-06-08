using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISqlSession : IDisposable
{
	int ExecuteNonQuery(SqlCommand command);

	SqlDataReader ExecuteReader(SqlCommand command);

	SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior);

	void ExecuteScript(string path);

	void ExecuteScript(string path, int commandTimeout);

	void ExecuteScript(TextReader textReader, int commandTimeout);

	void Commit();

	void Rollback();

	void ChangeToOriginalDatabase();
}
