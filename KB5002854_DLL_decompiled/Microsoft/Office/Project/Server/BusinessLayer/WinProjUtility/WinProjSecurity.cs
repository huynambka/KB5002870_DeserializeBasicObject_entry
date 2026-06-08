using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjSecurity
{
	private const string PermissionDeniedErrorName = "Permission Denied";

	private WinProjTraceContext _wpTraceContext;

	private Security _securityWorker;

	internal Security SecurityWorker => _securityWorker;

	internal WinProjSecurity(WinProjTraceContext wpTraceContext)
	{
		_wpTraceContext = wpTraceContext;
		_securityWorker = new Security(_wpTraceContext.Context);
	}

	internal bool CheckGlobalPermission(Guid permissionGuid)
	{
		return _securityWorker.CheckUserGlobalPermission(permissionGuid);
	}

	internal bool CheckOpenProjectTemplate()
	{
		return CheckGlobalPermission(PSSecurityGlobalPermission.OpenProjectTemplate);
	}

	internal void OpenProjectTemplate()
	{
		if (!CheckOpenProjectTemplate())
		{
			throw new WinProjException(_wpTraceContext, "Permission Denied", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	internal bool CheckSaveProjectTemplate()
	{
		return CheckGlobalPermission(PSSecurityGlobalPermission.SaveProjectTemplate);
	}

	internal void SaveProjectTemplate()
	{
		if (!CheckSaveProjectTemplate())
		{
			throw new WinProjException(_wpTraceContext, "Permission Denied", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	internal bool CheckCreateNewProject()
	{
		return CheckGlobalPermission(PSSecurityGlobalPermission.NewProject);
	}

	internal void CreateNewProject()
	{
		if (!CheckCreateNewProject())
		{
			throw new WinProjException(_wpTraceContext, "Permission Denied", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	internal bool CheckSaveEGlobalProject()
	{
		return CheckGlobalPermission(PSSecurityGlobalPermission.SaveEnterpriseGlobal);
	}

	internal void SaveEGlobalProject()
	{
		if (!CheckSaveEGlobalProject())
		{
			throw new WinProjException(_wpTraceContext, "Permission Denied", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	internal bool CheckOpenEGlobalProject()
	{
		return CheckGlobalPermission(PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
	}

	internal void OpenEGlobalProject()
	{
		if (!CheckOpenEGlobalProject())
		{
			throw new WinProjException(_wpTraceContext, "Permission Denied", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	internal bool CheckProjectPermission(Guid projGuid, Guid permissionGuid)
	{
		return _securityWorker.CheckUserObjectPermission(projGuid, PSSecurityObjectType.Project, permissionGuid);
	}

	internal bool CheckSaveProject(Guid projGuid)
	{
		return CheckProjectPermission(projGuid, PSSecurityCategoryPermission.SaveProject);
	}

	internal void SaveProject(Guid projGuid)
	{
		if (!CheckSaveProject(projGuid))
		{
			throw new WinProjException(_wpTraceContext, "Permission Denied", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	internal bool CheckOpenProject(Guid projGuid)
	{
		return CheckProjectPermission(projGuid, PSSecurityCategoryPermission.OpenProject);
	}

	internal void OpenProject(Guid projGuid)
	{
		if (!CheckOpenProject(projGuid))
		{
			throw new WinProjException(_wpTraceContext, "Permission Denied", PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	internal bool CheckBuildTeamOnProject(Guid projGuid)
	{
		return CheckProjectPermission(projGuid, PSSecurityCategoryPermission.BuildTeamOnProject);
	}
}
