using System.Data;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerDefault : ColumnToSPFieldHandlerBase
{
	internal ColumnToSPFieldHandlerDefault(DataTableIdentifier tableIdentifier, DataColumn dataColumn)
		: base(tableIdentifier, dataColumn, (SPFieldType)3)
	{
	}
}
