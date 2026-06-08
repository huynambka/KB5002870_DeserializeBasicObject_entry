using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA;

internal class CFInProcHelpers : CFHelpers
{
	internal CFInProcHelpers(PJContext pjContext)
	{
		base.pjContext = pjContext;
	}

	internal override LookupTableDataSet ReadLookupTablesByUids(Guid[] lt, int lcid)
	{
		return pjContext.InProc.LookupTable.ElevatedReadLookupTablesByUids(lt, autoCheckOut: false, lcid);
	}

	internal override LookupTableDataSet ReadLookupTables()
	{
		return pjContext.InProc.LookupTable.ElevatedReadLookupTables("", autoCheckOut: false, -1);
	}

	internal override ResourceDataSet ResourceUserGuidsToNames(Guid[] ug)
	{
		return pjContext.InProc.PWA.ElevatedResourceUserGuidsToNames(ug);
	}

	internal override char? ReadServerListSeparator()
	{
		return pjContext.InProc.Admin.ElevatedReadServerListSeparator();
	}

	internal override CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] cfs)
	{
		return pjContext.InProc.CustomFields.ElevatedReadCustomFieldsByMdPropUids2(cfs, autoCheckOut: false);
	}

	internal override CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] cfs)
	{
		return pjContext.InProc.CustomFields.ElevatedReadCustomFieldsByMdPropUids(cfs, autoCheckOut: false);
	}

	internal override DepartmentsDataSet ReadDepartments(int lcid)
	{
		return pjContext.InProc.Admin.ElevatedReadDepartments(lcid);
	}

	internal override WebAdminDataSet.WebAdminDataTable AdminReadServerConfigSettings()
	{
		return pjContext.InProc.PWA.ElevatedAdminReadServerConfigSettings().WebAdmin;
	}

	internal override ViewFieldList ViewGetAllProjectFieldsAndTypesTyped(Guid view)
	{
		return pjContext.InProc.PWA.ElevatedViewGetAllProjectFieldsAndTypesTyped2(view);
	}

	internal override ViewFieldList ViewGetAllResRegFieldsAndTypesTyped()
	{
		return pjContext.InProc.PWA.ElevatedViewGetAllResRegFieldsAndTypesTyped2();
	}
}
