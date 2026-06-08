using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class SecurityEventReceiver
{
	[Obsolete("Project Server no longer produces this type of event.")]
	public virtual void OnOrganizationalPermissionsUpdating(PSContextInfo contextInfo, OrganizationalPermissionsPreUpdateEventArgs e)
	{
	}

	[Obsolete("Project Server no longer produces this type of event.")]
	public virtual void OnOrganizationalPermissionsUpdated(PSContextInfo contextInfo, OrganizationalPermissionsPostUpdateEventArgs e)
	{
	}

	public virtual void OnGroupDeleting(PSContextInfo contextInfo, GroupDeletePreEventArgs e)
	{
	}

	public virtual void OnGroupDeleted(PSContextInfo contextInfo, GroupDeletePostEventArgs e)
	{
	}

	public virtual void OnGroupCreating(PSContextInfo contextInfo, GroupCreatePreEventArgs e)
	{
	}

	public virtual void OnGroupCreated(PSContextInfo contextInfo, GroupCreatePostEventArgs e)
	{
	}

	public virtual void OnGroupUpdating(PSContextInfo contextInfo, GroupSetPreEventArgs e)
	{
	}

	public virtual void OnGroupUpdated(PSContextInfo contextInfo, GroupSetPostEventArgs e)
	{
	}

	public virtual void OnCategoryDeleting(PSContextInfo contextInfo, CategoryDeletePreEventArgs e)
	{
	}

	public virtual void OnCategoryDeleted(PSContextInfo contextInfo, CategoryDeletePostEventArgs e)
	{
	}

	public virtual void OnCategoryCreating(PSContextInfo contextInfo, CategoryCreatePreEventArgs e)
	{
	}

	public virtual void OnCategoryCreated(PSContextInfo contextInfo, CategoryCreatePostEventArgs e)
	{
	}

	public virtual void OnCategoryUpdating(PSContextInfo contextInfo, CategorySetPreEventArgs e)
	{
	}

	public virtual void OnCategoryUpdated(PSContextInfo contextInfo, CategorySetPostEventArgs e)
	{
	}

	public virtual void OnTemplateCreating(PSContextInfo contextInfo, TemplateCreatePreEventArgs e)
	{
	}

	public virtual void OnTemplateCreated(PSContextInfo contextInfo, TemplateCreatePostEventArgs e)
	{
	}

	public virtual void OnTemplateUpdating(PSContextInfo contextInfo, TemplateSetPreEventArgs e)
	{
	}

	public virtual void OnTemplateUpdated(PSContextInfo contextInfo, TemplateSetPostEventArgs e)
	{
	}

	public virtual void OnTemplateDeleting(PSContextInfo contextInfo, TemplateDeletePreEventArgs e)
	{
	}

	public virtual void OnTemplateDeleted(PSContextInfo contextInfo, TemplateDeletePostEventArgs e)
	{
	}

	public virtual void OnProjectCategoryCreating(PSContextInfo contextInfo, ProjectCategoryCreatePreEventArgs e)
	{
	}

	public virtual void OnProjectCategoryCreated(PSContextInfo contextInfo, ProjectCategoryCreatePostEventArgs e)
	{
	}

	public virtual void OnProjectCategoryUpdating(PSContextInfo contextInfo, ProjectCategorySetPreEventArgs e)
	{
	}

	public virtual void OnProjectCategoryUpdated(PSContextInfo contextInfo, ProjectCategorySetPostEventArgs e)
	{
	}

	public virtual void OnProjectCategoryDeleting(PSContextInfo contextInfo, ProjectCategoryDeletePreEventArgs e)
	{
	}

	public virtual void OnProjectCategoryDeleted(PSContextInfo contextInfo, ProjectCategoryDeletePostEventArgs e)
	{
	}
}
