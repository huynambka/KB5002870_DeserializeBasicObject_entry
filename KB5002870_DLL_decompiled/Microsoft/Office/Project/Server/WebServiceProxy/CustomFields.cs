using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CustomFields : WcfWorkflowProxyBase<ICustomFields>
{
	private IPlatformContext _context;

	private ICustomFields Impl => new CustomFieldsImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void CheckOutCustomFields(Guid[] array)
	{
		Impl.CheckOutCustomFields(array);
	}

	public void CheckInCustomFields(Guid[] array, bool force)
	{
		Impl.CheckInCustomFields(array, force);
	}

	public CustomFieldDataSet ReadCustomFields(string xmlFilter, bool autoCheckOut)
	{
		return Impl.ReadCustomFields(xmlFilter, autoCheckOut);
	}

	public CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut)
	{
		return Impl.ReadCustomFieldsByMdPropUids(md_prop_uids, autoCheckOut);
	}

	public CustomFieldDataSet ReadCustomFieldsByEntity(Guid entityUid)
	{
		return Impl.ReadCustomFieldsByEntity(entityUid);
	}

	public void CreateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		Impl.CreateCustomFields(cfds, validateOnly, autoCheckIn);
	}

	public void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		Impl.UpdateCustomFields(cfds, validateOnly, autoCheckIn);
	}

	public void DeleteCustomFields(Guid[] CustomFieldIDs)
	{
		Impl.DeleteCustomFields(CustomFieldIDs);
	}

	public void CreateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		Impl.CreateCustomFields2(cfds, validateOnly, autoCheckIn);
	}

	public void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		Impl.UpdateCustomFields2(cfds, validateOnly, autoCheckIn);
	}

	public CustomFieldDataSet ReadCustomFields2(string xmlFilter, bool autoCheckOut)
	{
		return Impl.ReadCustomFields2(xmlFilter, autoCheckOut);
	}

	public CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] md_prop_uids, bool autoCheckOut)
	{
		return Impl.ReadCustomFieldsByMdPropUids2(md_prop_uids, autoCheckOut);
	}

	public CustomFieldDataSet ReadCustomFieldsByEntity2(Guid entityUid)
	{
		return Impl.ReadCustomFieldsByEntity2(entityUid);
	}

	internal CustomFields(IPlatformContext context)
	{
		_context = context;
	}
}
