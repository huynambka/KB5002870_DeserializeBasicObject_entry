using System.Data;
using System.Data.Common;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class DataReaderAdapter : DbDataAdapter
{
	public int FillFromReader(DataTable dataTable, IDataReader dataReader)
	{
		return Fill(dataTable, dataReader);
	}
}
