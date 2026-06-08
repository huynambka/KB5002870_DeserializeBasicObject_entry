using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class SecurityEventManager
{
	public enum SecurityPostEventMethods
	{
		FireOrganizationalPermissionsUpdated,
		FireGroupDeleted,
		FireGroupCreated,
		FireGroupUpdated,
		FireCategoryDeleted,
		FireCategoryCreated,
		FireCategoryUpdated,
		FireTemplateCreated,
		FireTemplateUpdated,
		FireTemplateDeleted,
		FireProjectCategoryCreated,
		FireProjectCategoryUpdated,
		FireProjectCategoryDeleted
	}

	public class StorePostMethodsToFire
	{
		private List<SecurityPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private SecurityEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, SecurityEventManager em)
		{
			_alPostEventMethods = new List<SecurityPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(SecurityPostEventMethods method, PostEventArgs args)
		{
			_alPostEventMethods.Add(method);
			_alArgs.Add(args);
		}

		public void FireAllStoredPostMethods()
		{
			for (int i = 0; i < _alPostEventMethods.Count; i++)
			{
				_em.FirePostMethodByEnum(_alPostEventMethods[i], _context, _alArgs[i]);
			}
		}

		public SecurityPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public SecurityEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	[Obsolete("Project Server no longer produces this type of event.")]
	public OrganizationalPermissionsPreUpdateEventArgs FireOrganizationalPermissionsUpdating(IPlatformContext context, OrganizationalPermissionsPreUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityOrganizationalPermissionsUpdating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityOrganizationalPermissionsUpdating, "SecurityOrganizationalPermissionsUpdating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityOrganizationalPermissionsUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	[Obsolete("Project Server no longer produces this type of event.")]
	public void FireOrganizationalPermissionsUpdated(IPlatformContext context, OrganizationalPermissionsPostUpdateEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityOrganizationalPermissionsUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityOrganizationalPermissionsUpdated, "SecurityOrganizationalPermissionsUpdated");
		}
	}

	public GroupDeletePreEventArgs FireGroupDeleting(IPlatformContext context, GroupDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityGroupDeleting");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityGroupDeleting, "SecurityGroupDeleting");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityGroupDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireGroupDeleted(IPlatformContext context, GroupDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityGroupDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityGroupDeleted, "SecurityGroupDeleted");
		}
	}

	public GroupCreatePreEventArgs FireGroupCreating(IPlatformContext context, GroupCreatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityGroupCreating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityGroupCreating, "SecurityGroupCreating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityGroupCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireGroupCreated(IPlatformContext context, GroupCreatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityGroupCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityGroupCreated, "SecurityGroupCreated");
		}
	}

	public GroupSetPreEventArgs FireGroupUpdating(IPlatformContext context, GroupSetPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityGroupUpdating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityGroupUpdating, "SecurityGroupUpdating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityGroupUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireGroupUpdated(IPlatformContext context, GroupSetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityGroupUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityGroupUpdated, "SecurityGroupUpdated");
		}
	}

	public CategoryDeletePreEventArgs FireCategoryDeleting(IPlatformContext context, CategoryDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityCategoryDeleting");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityCategoryDeleting, "SecurityCategoryDeleting");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityCategoryDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCategoryDeleted(IPlatformContext context, CategoryDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityCategoryDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityCategoryDeleted, "SecurityCategoryDeleted");
		}
	}

	public CategoryCreatePreEventArgs FireCategoryCreating(IPlatformContext context, CategoryCreatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityCategoryCreating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityCategoryCreating, "SecurityCategoryCreating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityCategoryCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCategoryCreated(IPlatformContext context, CategoryCreatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityCategoryCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityCategoryCreated, "SecurityCategoryCreated");
		}
	}

	public CategorySetPreEventArgs FireCategoryUpdating(IPlatformContext context, CategorySetPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityCategoryUpdating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityCategoryUpdating, "SecurityCategoryUpdating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityCategoryUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCategoryUpdated(IPlatformContext context, CategorySetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityCategoryUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityCategoryUpdated, "SecurityCategoryUpdated");
		}
	}

	public TemplateCreatePreEventArgs FireTemplateCreating(IPlatformContext context, TemplateCreatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityTemplateCreating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityTemplateCreating, "SecurityTemplateCreating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityTemplateCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireTemplateCreated(IPlatformContext context, TemplateCreatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityTemplateCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityTemplateCreated, "SecurityTemplateCreated");
		}
	}

	public TemplateSetPreEventArgs FireTemplateUpdating(IPlatformContext context, TemplateSetPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityTemplateUpdating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityTemplateUpdating, "SecurityTemplateUpdating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityTemplateUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireTemplateUpdated(IPlatformContext context, TemplateSetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityTemplateUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityTemplateUpdated, "SecurityTemplateUpdated");
		}
	}

	public TemplateDeletePreEventArgs FireTemplateDeleting(IPlatformContext context, TemplateDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityTemplateDeleting");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityTemplateDeleting, "SecurityTemplateDeleting");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityTemplateDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireTemplateDeleted(IPlatformContext context, TemplateDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityTemplateDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityTemplateDeleted, "SecurityTemplateDeleted");
		}
	}

	public ProjectCategoryCreatePreEventArgs FireProjectCategoryCreating(IPlatformContext context, ProjectCategoryCreatePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityProjectCategoryCreating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityProjectCategoryCreating, "SecurityProjectCategoryCreating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityProjectCategoryCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireProjectCategoryCreated(IPlatformContext context, ProjectCategoryCreatePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityProjectCategoryCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityProjectCategoryCreated, "SecurityProjectCategoryCreated");
		}
	}

	public ProjectCategorySetPreEventArgs FireProjectCategoryUpdating(IPlatformContext context, ProjectCategorySetPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityProjectCategoryUpdating");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityProjectCategoryUpdating, "SecurityProjectCategoryUpdating");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityProjectCategoryUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireProjectCategoryUpdated(IPlatformContext context, ProjectCategorySetPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityProjectCategoryUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityProjectCategoryUpdated, "SecurityProjectCategoryUpdated");
		}
	}

	public ProjectCategoryDeletePreEventArgs FireProjectCategoryDeleting(IPlatformContext context, ProjectCategoryDeletePreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			if (context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: SecurityProjectCategoryDeleting");
				e = _manager.FireServerSidePreEvent(context, e, PSEventID.SecurityProjectCategoryDeleting, "SecurityProjectCategoryDeleting");
			}
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "SecurityProjectCategoryDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireProjectCategoryDeleted(IPlatformContext context, ProjectCategoryDeletePostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null && context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: SecurityProjectCategoryDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.SecurityProjectCategoryDeleted, "SecurityProjectCategoryDeleted");
		}
	}

	public void FirePostMethodByEnum(SecurityPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case SecurityPostEventMethods.FireOrganizationalPermissionsUpdated:
			FireOrganizationalPermissionsUpdated(context, (OrganizationalPermissionsPostUpdateEventArgs)args);
			break;
		case SecurityPostEventMethods.FireGroupDeleted:
			FireGroupDeleted(context, (GroupDeletePostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireGroupCreated:
			FireGroupCreated(context, (GroupCreatePostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireGroupUpdated:
			FireGroupUpdated(context, (GroupSetPostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireCategoryDeleted:
			FireCategoryDeleted(context, (CategoryDeletePostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireCategoryCreated:
			FireCategoryCreated(context, (CategoryCreatePostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireCategoryUpdated:
			FireCategoryUpdated(context, (CategorySetPostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireTemplateCreated:
			FireTemplateCreated(context, (TemplateCreatePostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireTemplateUpdated:
			FireTemplateUpdated(context, (TemplateSetPostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireTemplateDeleted:
			FireTemplateDeleted(context, (TemplateDeletePostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireProjectCategoryCreated:
			FireProjectCategoryCreated(context, (ProjectCategoryCreatePostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireProjectCategoryUpdated:
			FireProjectCategoryUpdated(context, (ProjectCategorySetPostEventArgs)args);
			break;
		case SecurityPostEventMethods.FireProjectCategoryDeleted:
			FireProjectCategoryDeleted(context, (ProjectCategoryDeletePostEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
