using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Security : WcfWorkflowProxyBase<ISecurity>
{
	private IPlatformContext _context;

	private ISecurity Impl => new SecurityImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool CheckUserGlobalPermission(Guid globalPermissionUid)
	{
		return Impl.CheckUserGlobalPermission(globalPermissionUid);
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool[] CheckUserGlobalPermissions(Guid[] globalPermissionUids)
	{
		return Impl.CheckUserGlobalPermissions(globalPermissionUids);
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool CheckUserObjectPermission(Guid objectUid, Guid objectTypeUid, Guid categoryPermissionUid)
	{
		return Impl.CheckUserObjectPermission(objectUid, objectTypeUid, categoryPermissionUid);
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool[] CheckUserObjectPermissions(Guid objectUid, Guid objectTypeUid, Guid[] categoryPermissionUids)
	{
		return Impl.CheckUserObjectPermissions(objectUid, objectTypeUid, categoryPermissionUids);
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool CheckUserProjectPermission(Guid projectUid, Guid categoryPermissionUid)
	{
		return Impl.CheckUserProjectPermission(projectUid, categoryPermissionUid);
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids)
	{
		return Impl.CheckUserProjectPermissions(projectUid, categoryPermissionUids);
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool CheckUserResourcePermission(Guid resourceUid, Guid categoryPermissionUid)
	{
		return Impl.CheckUserResourcePermission(resourceUid, categoryPermissionUid);
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	public bool[] CheckUserResourcePermissions(Guid resourceUid, Guid[] categoryPermissionUids)
	{
		return Impl.CheckUserResourcePermissions(resourceUid, categoryPermissionUids);
	}

	public void SetGroups(SecurityGroupsDataSet group)
	{
		Impl.SetGroups(group);
	}

	public void CreateGroups(SecurityGroupsDataSet groups)
	{
		Impl.CreateGroups(groups);
	}

	public SecurityGroupsDataSet ReadGroup(Guid groupUid)
	{
		return Impl.ReadGroup(groupUid);
	}

	public SecurityGroupsDataSet ReadGroupList()
	{
		return Impl.ReadGroupList();
	}

	public void DeleteGroups(Guid[] groupUids)
	{
		Impl.DeleteGroups(groupUids);
	}

	public void CreateCategories(SecurityCategoriesDataSet categories)
	{
		Impl.CreateCategories(categories);
	}

	public void SetCategories(SecurityCategoriesDataSet categories)
	{
		Impl.SetCategories(categories);
	}

	public SecurityCategoriesDataSet ReadCategory(Guid categoryUid)
	{
		return Impl.ReadCategory(categoryUid);
	}

	public SecurityCategoriesDataSet ReadCategoryList()
	{
		return Impl.ReadCategoryList();
	}

	public PermissionDataSet ReadGlobalPermissions()
	{
		return Impl.ReadGlobalPermissions();
	}

	public PermissionDataSet ReadCategoryPermissions()
	{
		return Impl.ReadCategoryPermissions();
	}

	public void DeleteCategories(Guid[] categoryUids)
	{
		Impl.DeleteCategories(categoryUids);
	}

	public void CreateProjectCategories(SecurityProjectCategoriesDataSet categories)
	{
		Impl.CreateProjectCategories(categories);
	}

	public void UpdateProjectCategories(SecurityProjectCategoriesDataSet categories)
	{
		Impl.UpdateProjectCategories(categories);
	}

	public void DeleteProjectCategories(Guid[] projUids)
	{
		Impl.DeleteProjectCategories(projUids);
	}

	public SecurityProjectCategoriesDataSet ReadProjectCategory(Guid projUid)
	{
		return Impl.ReadProjectCategory(projUid);
	}

	public PermissionDataSet ReadProjectCategoryPermissionsAll()
	{
		return Impl.ReadProjectCategoryPermissionsAll();
	}

	[Obsolete("Organizational permissions functionality has been removed.")]
	public SecurityOrganizationalPermissionsDataSet ReadOrganizationalPermissions()
	{
		return Impl.ReadOrganizationalPermissions();
	}

	[Obsolete("Organizational permissions functionality has been removed.")]
	public void UpdateOrganizationalPermissions(SecurityOrganizationalPermissionsDataSet permissions)
	{
		Impl.UpdateOrganizationalPermissions(permissions);
	}

	public SecurityTemplatesDataSet ReadTemplate(Guid templateUid)
	{
		return Impl.ReadTemplate(templateUid);
	}

	public SecurityTemplatesDataSet ReadTemplateList()
	{
		return Impl.ReadTemplateList();
	}

	public void SetTemplates(SecurityTemplatesDataSet templates)
	{
		Impl.SetTemplates(templates);
	}

	public void CreateTemplates(SecurityTemplatesDataSet templates)
	{
		Impl.CreateTemplates(templates);
	}

	public void DeleteTemplates(Guid[] templateUids)
	{
		Impl.DeleteTemplates(templateUids);
	}

	public Microsoft.Office.Project.Server.Library.Security.PermissionMode ReadPermissionMode()
	{
		return Impl.ReadPermissionMode();
	}

	internal Security(IPlatformContext context)
	{
		_context = context;
	}
}
