using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerBoolean : ColumnToSPFieldHandlerWithAccessObject
{
	internal ColumnToSPFieldHandlerBoolean(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)8)
	{
	}
}
