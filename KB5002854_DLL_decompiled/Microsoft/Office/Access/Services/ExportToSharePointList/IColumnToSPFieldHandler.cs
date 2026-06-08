using System.Data;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal interface IColumnToSPFieldHandler
{
	SPField PrepareField(SPList spList);

	bool TransferData(SPListItem spListItem, DataRow dataRow, bool callUpdate = false);

	void SetProgressLogManager(ExportToSharePointListSPProgressLogManager progressLogManager);
}
