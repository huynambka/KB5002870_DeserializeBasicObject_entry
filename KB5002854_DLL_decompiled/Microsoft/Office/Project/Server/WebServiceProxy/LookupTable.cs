using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class LookupTable : WcfWorkflowProxyBase<ILookupTable>
{
	private IPlatformContext _context;

	private ILookupTable Impl => new LookupTableImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void CheckOutLookupTables(Guid[] array)
	{
		Impl.CheckOutLookupTables(array);
	}

	public void CheckInLookupTables(Guid[] array, bool force)
	{
		Impl.CheckInLookupTables(array, force);
	}

	public LookupTableMultiLangDataSet ReadLookupTablesMultiLang(string xmlFilter, bool autoCheckOut)
	{
		return Impl.ReadLookupTablesMultiLang(xmlFilter, autoCheckOut);
	}

	public void CreateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		Impl.CreateLookupTablesMultiLang(ltds, validateOnly, autoCheckIn);
	}

	public void DeleteLookupTables(Guid[] ltGuids)
	{
		Impl.DeleteLookupTables(ltGuids);
	}

	public void UpdateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		Impl.UpdateLookupTablesMultiLang(ltds, validateOnly, autoCheckIn);
	}

	public LookupTableDataSet ReadLookupTables(string xmlFilter, bool autoCheckOut, int language)
	{
		return Impl.ReadLookupTables(xmlFilter, autoCheckOut, language);
	}

	public LookupTableDataSet ReadLookupTablesByUids(Guid[] ltUidList, bool autoCheckOut, int language)
	{
		return Impl.ReadLookupTablesByUids(ltUidList, autoCheckOut, language);
	}

	public LookupTableMultiLangDataSet ReadLookupTablesMultiLangByUids(Guid[] ltUidList, bool autoCheckOut)
	{
		return Impl.ReadLookupTablesMultiLangByUids(ltUidList, autoCheckOut);
	}

	public void CreateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		Impl.CreateLookupTables(ltds, validateOnly, autoCheckIn);
	}

	public void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language)
	{
		Impl.UpdateLookupTables(ltds, validateOnly, autoCheckIn, language);
	}

	internal LookupTable(IPlatformContext context)
	{
		_context = context;
	}
}
