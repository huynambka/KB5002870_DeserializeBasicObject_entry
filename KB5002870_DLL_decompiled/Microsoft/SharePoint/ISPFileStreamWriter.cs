using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal interface ISPFileStreamWriter : ISPFileStreamWriterInterop
{
	void BindSqlCommand(SqlCommand cmd, SqlSession session);
}
