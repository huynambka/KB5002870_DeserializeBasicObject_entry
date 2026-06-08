using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.SharedClient;

namespace Microsoft.Office.Access.Services.Data;

internal class FilterInfoEx : FilterInfo
{
	public IEnumerable<FieldInfo> FieldsInfo { get; private set; }

	public FilterInfoEx(FilterInfo filterInfo, AccessObjectSchema objectSchema)
		: base(filterInfo.Expression, filterInfo.Text, filterInfo.Fields, filterInfo.Culture)
	{
		FieldsInfo = objectSchema.GetFieldInfos((base.Fields != null) ? base.Fields.List : null);
	}
}
