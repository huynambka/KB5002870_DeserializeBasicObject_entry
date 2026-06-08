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
public sealed class Archive : WcfWorkflowProxyBase<IArchive>
{
	private IPlatformContext _context;

	private IArchive Impl => new ArchiveImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void QueueArchiveProjects()
	{
		Impl.QueueArchiveProjects();
	}

	public Guid QueueArchiveProject(Guid jobUID, Guid projectUID, Guid archivedProjectUID, string versionDescription, int retentionPolicy, bool permanentArchive)
	{
		return Impl.QueueArchiveProject(jobUID, projectUID, archivedProjectUID, versionDescription, retentionPolicy, permanentArchive);
	}

	public void QueueRestoreProject(Guid jobUID, Guid projectUID, Guid versionUID)
	{
		Impl.QueueRestoreProject(jobUID, projectUID, versionUID);
	}

	public void QueueDeleteArchivedProject(Guid jobUID, Guid projectUID, Guid archiveUID)
	{
		Impl.QueueDeleteArchivedProject(jobUID, projectUID, archiveUID);
	}

	public ArchivedProjectsDataSet ReadArchivedProjectsList()
	{
		return Impl.ReadArchivedProjectsList();
	}

	public ProjectArchiveRetentionDataSet ReadProjectArchiveRetentionSetting()
	{
		return Impl.ReadProjectArchiveRetentionSetting();
	}

	public ArchiveScheduleDataSet ReadArchiveSchedule()
	{
		return Impl.ReadArchiveSchedule();
	}

	public void UpdateArchiveSchedule(ArchiveScheduleDataSet scheduleDataSet)
	{
		Impl.UpdateArchiveSchedule(scheduleDataSet);
	}

	public void QueueArchiveResources(Guid jobUID)
	{
		Impl.QueueArchiveResources(jobUID);
	}

	public void QueueRestoreResources(Guid jobUID)
	{
		Impl.QueueRestoreResources(jobUID);
	}

	public void QueueArchiveCustomFields(Guid jobUID)
	{
		Impl.QueueArchiveCustomFields(jobUID);
	}

	public void QueueRestoreCustomFields(Guid jobUID)
	{
		Impl.QueueRestoreCustomFields(jobUID);
	}

	public void QueueArchiveSystemSettings(Guid jobUID)
	{
		Impl.QueueArchiveSystemSettings(jobUID);
	}

	public void QueueRestoreSystemSettings(Guid jobUID)
	{
		Impl.QueueRestoreSystemSettings(jobUID);
	}

	public void QueueArchiveCategories(Guid jobUID)
	{
		Impl.QueueArchiveCategories(jobUID);
	}

	public void QueueRestoreCategories(Guid jobUID)
	{
		Impl.QueueRestoreCategories(jobUID);
	}

	public void QueueArchiveViews(Guid jobUID)
	{
		Impl.QueueArchiveViews(jobUID);
	}

	public void QueueRestoreViews(Guid jobUID)
	{
		Impl.QueueRestoreViews(jobUID);
	}

	public void QueueArchiveGlobalProject(Guid jobUID)
	{
		Impl.QueueArchiveGlobalProject(jobUID);
	}

	public void QueueRestoreGlobalProject(Guid jobUID)
	{
		Impl.QueueRestoreGlobalProject(jobUID);
	}

	public void QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode opCode)
	{
		Impl.QueueScheduleArchives(opCode);
	}

	internal Archive(IPlatformContext context)
	{
		_context = context;
	}
}
