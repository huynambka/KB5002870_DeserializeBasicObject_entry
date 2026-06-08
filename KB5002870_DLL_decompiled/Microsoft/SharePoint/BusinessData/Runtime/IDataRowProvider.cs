using System.Data;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal interface IDataRowProvider
{
	DataRow EntityAsDataRow(DataTable tableToAddRowTo);

	DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo);
}
