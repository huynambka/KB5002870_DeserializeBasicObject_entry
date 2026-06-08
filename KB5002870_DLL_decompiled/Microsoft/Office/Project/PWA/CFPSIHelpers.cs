using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA;

internal class CFPSIHelpers : CFHelpers
{
	internal CFPSIHelpers(PJContext pjContext)
	{
		base.pjContext = pjContext;
	}

	internal override LookupTableDataSet ReadLookupTablesByUids(Guid[] lt, int lcid)
	{
		return pjContext.PSI.LookupTableWebService.ReadLookupTablesByUids(lt, autoCheckOut: false, lcid);
	}

	internal override LookupTableDataSet ReadLookupTables()
	{
		return pjContext.PSI.LookupTableWebService.ReadLookupTables("", autoCheckOut: false, -1);
	}

	internal override ResourceDataSet ResourceUserGuidsToNames(Guid[] ug)
	{
		return pjContext.PSI.PWAWebService.ResourceUserGuidsToNames(ug);
	}

	internal override char? ReadServerListSeparator()
	{
		return pjContext.PSI.AdminWebService.ReadServerListSeparator();
	}

	internal override CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] cfs)
	{
		return pjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids2(cfs, autoCheckOut: false);
	}

	internal override CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] cfs)
	{
		return pjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids(cfs, autoCheckOut: false);
	}

	internal override DepartmentsDataSet ReadDepartments(int lcid)
	{
		return pjContext.PSI.AdminWebService.ReadDepartments(lcid);
	}

	internal override WebAdminDataSet.WebAdminDataTable AdminReadServerConfigSettings()
	{
		return pjContext.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
	}

	internal override ViewFieldList ViewGetAllProjectFieldsAndTypesTyped(Guid view)
	{
		return pjContext.PSI.PWAWebService.ViewGetAllProjectFieldsAndTypesTyped2(view);
	}

	internal override ViewFieldList ViewGetAllResRegFieldsAndTypesTyped()
	{
		return pjContext.PSI.PWAWebService.ViewGetAllResRegFieldsAndTypesTyped2();
	}
}
