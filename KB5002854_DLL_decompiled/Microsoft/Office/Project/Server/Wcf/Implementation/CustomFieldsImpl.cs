using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "CustomFields")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/", Name = "CustomFields", Description = "Contains the CustomFields web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class CustomFieldsImpl : BusinessObjectWrapperBase, ICustomFields
{
	internal CustomFieldsImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "CustomFields", errorConversionDelegate)
	{
	}

	internal CustomFieldsImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "CustomFields", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutCustomFields(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutCustomFields", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.CheckOutCustomFields(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInCustomFields(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInCustomFields", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.CheckInCustomFields(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFields(string xmlFilter, bool autoCheckOut)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFields(xmlFilter, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFieldsByMdPropUids", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ViewResourcePlan, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManagePrioritizations, PSSecurityGlobalPermission.ManagePortfolioAnalyses, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFieldsByMdPropUids(md_prop_uids, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFieldsByEntity(Guid entityUid)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFieldsByEntity", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFieldsByEntity(entityUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateCustomFields", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.CreateCustomFields(cfds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCustomFields", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.UpdateCustomFields(cfds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteCustomFields(Guid[] CustomFieldIDs)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteCustomFields", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.DeleteCustomFields(CustomFieldIDs);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateCustomFields2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.CreateCustomFields2(cfds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCustomFields2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.UpdateCustomFields2(cfds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFields2(string xmlFilter, bool autoCheckOut)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFields2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFields2(xmlFilter, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] md_prop_uids, bool autoCheckOut)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFieldsByMdPropUids2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ViewResourcePlan, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFieldsByMdPropUids2(md_prop_uids, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFieldsByEntity2(Guid entityUid)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFieldsByEntity2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ViewResourceCenter, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.NewProject, PSSecurityGlobalPermission.ManagePortfolioAnalyses, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFieldsByEntity2(entityUid);
			}
		});
		return retval;
	}
}
