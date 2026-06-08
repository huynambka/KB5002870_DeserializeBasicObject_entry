using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Security")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Security/", Name = "Security", Description = "Contains the Security web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class SecurityImpl : BusinessObjectWrapperBase, ISecurity
{
	internal SecurityImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Security", errorConversionDelegate)
	{
	}

	internal SecurityImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Security", errorConversionDelegate)
	{
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool CheckUserGlobalPermission(Guid globalPermissionUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserGlobalPermission", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserGlobalPermission(globalPermissionUid);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool[] CheckUserGlobalPermissions(Guid[] globalPermissionUids)
	{
		bool[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserGlobalPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserGlobalPermissions(globalPermissionUids);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool CheckUserObjectPermission(Guid objectUid, Guid objectTypeUid, Guid categoryPermissionUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserObjectPermission", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserObjectPermission(objectUid, objectTypeUid, categoryPermissionUid);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool[] CheckUserObjectPermissions(Guid objectUid, Guid objectTypeUid, Guid[] categoryPermissionUids)
	{
		bool[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserObjectPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserObjectPermissions(objectUid, objectTypeUid, categoryPermissionUids);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool CheckUserProjectPermission(Guid projectUid, Guid categoryPermissionUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserProjectPermission", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserProjectPermission(projectUid, categoryPermissionUid);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids)
	{
		bool[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserProjectPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserProjectPermissions(projectUid, categoryPermissionUids);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool CheckUserResourcePermission(Guid resourceUid, Guid categoryPermissionUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserResourcePermission", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserResourcePermission(resourceUid, categoryPermissionUid);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool[] CheckUserResourcePermissions(Guid resourceUid, Guid[] categoryPermissionUids)
	{
		bool[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserResourcePermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserResourcePermissions(resourceUid, categoryPermissionUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetGroups(SecurityGroupsDataSet group)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetGroups", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.SetGroups(group);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateGroups(SecurityGroupsDataSet groups)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateGroups", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.CreateGroups(groups);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityGroupsDataSet ReadGroup(Guid groupUid)
	{
		SecurityGroupsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGroup", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadGroup(groupUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityGroupsDataSet ReadGroupList()
	{
		SecurityGroupsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGroupList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadGroupList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteGroups(Guid[] groupUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteGroups", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.DeleteGroups(groupUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateCategories(SecurityCategoriesDataSet categories)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateCategories", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.CreateCategories(categories);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SetCategories(SecurityCategoriesDataSet categories)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetCategories", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.SetCategories(categories);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityCategoriesDataSet ReadCategory(Guid categoryUid)
	{
		SecurityCategoriesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCategory", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadCategory(categoryUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityCategoriesDataSet ReadCategoryList()
	{
		SecurityCategoriesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCategoryList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadCategoryList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PermissionDataSet ReadGlobalPermissions()
	{
		PermissionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGlobalPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadGlobalPermissions();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PermissionDataSet ReadCategoryPermissions()
	{
		PermissionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCategoryPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadCategoryPermissions();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteCategories(Guid[] categoryUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteCategories", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.DeleteCategories(categoryUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateProjectCategories(SecurityProjectCategoriesDataSet categories)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateProjectCategories", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.CreateProjectCategories(categories);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectCategories(SecurityProjectCategoriesDataSet categories)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectCategories", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.UpdateProjectCategories(categories);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteProjectCategories(Guid[] projUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteProjectCategories", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.DeleteProjectCategories(projUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityProjectCategoriesDataSet ReadProjectCategory(Guid projUid)
	{
		SecurityProjectCategoriesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectCategory", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadProjectCategory(projUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PermissionDataSet ReadProjectCategoryPermissionsAll()
	{
		PermissionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectCategoryPermissionsAll", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadProjectCategoryPermissionsAll();
			}
		});
		return retval;
	}

	[Obsolete("Organizational permissions functionality has been removed.")]
	[OperationBehavior]
	[WebMethod]
	public SecurityOrganizationalPermissionsDataSet ReadOrganizationalPermissions()
	{
		SecurityOrganizationalPermissionsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOrganizationalPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageServerConfiguration, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadOrganizationalPermissions();
			}
		});
		return retval;
	}

	[Obsolete("Organizational permissions functionality has been removed.")]
	[OperationBehavior]
	[WebMethod]
	public void UpdateOrganizationalPermissions(SecurityOrganizationalPermissionsDataSet permissions)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateOrganizationalPermissions", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.UpdateOrganizationalPermissions(permissions);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityTemplatesDataSet ReadTemplate(Guid templateUid)
	{
		SecurityTemplatesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTemplate", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadTemplate(templateUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityTemplatesDataSet ReadTemplateList()
	{
		SecurityTemplatesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTemplateList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadTemplateList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetTemplates(SecurityTemplatesDataSet templates)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetTemplates", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.SetTemplates(templates);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateTemplates(SecurityTemplatesDataSet templates)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateTemplates", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.CreateTemplates(templates);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteTemplates(Guid[] templateUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteTemplates", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.DeleteTemplates(templateUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Microsoft.Office.Project.Server.Library.Security.PermissionMode ReadPermissionMode()
	{
		Microsoft.Office.Project.Server.Library.Security.PermissionMode retval = (Microsoft.Office.Project.Server.Library.Security.PermissionMode)0;
		base.Invoker.InvokeBusinessObjectMethod("ReadPermissionMode", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadPermissionMode();
			}
		});
		return retval;
	}
}
