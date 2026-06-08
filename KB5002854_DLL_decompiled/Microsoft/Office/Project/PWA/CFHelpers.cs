using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA;

internal abstract class CFHelpers
{
	protected PJContext pjContext;

	internal static CFHelpers GetInstance(PJContext pjContext)
	{
		if (pjContext.IsCentralAdmin)
		{
			return new CFInProcHelpers(pjContext);
		}
		return new CFPSIHelpers(pjContext);
	}

	internal abstract LookupTableDataSet ReadLookupTablesByUids(Guid[] lt, int lcid);

	internal abstract LookupTableDataSet ReadLookupTables();

	internal abstract ResourceDataSet ResourceUserGuidsToNames(Guid[] ug);

	internal abstract char? ReadServerListSeparator();

	internal abstract CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] cfs);

	internal abstract CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] cfs);

	internal abstract DepartmentsDataSet ReadDepartments(int lcid);

	internal abstract WebAdminDataSet.WebAdminDataTable AdminReadServerConfigSettings();

	internal abstract ViewFieldList ViewGetAllProjectFieldsAndTypesTyped(Guid view);

	internal abstract ViewFieldList ViewGetAllResRegFieldsAndTypesTyped();
}
