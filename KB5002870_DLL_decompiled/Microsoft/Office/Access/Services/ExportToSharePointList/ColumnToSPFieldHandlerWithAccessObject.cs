using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerWithAccessObject : ColumnToSPFieldHandlerBase
{
	protected AccessProperties AccessObjectProperties;

	internal ColumnToSPFieldHandlerWithAccessObject(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties, SPFieldType fieldType)
		: base(tableIdentifier, dataColumn, fieldType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		AccessObjectProperties = accessProperties;
	}
}
