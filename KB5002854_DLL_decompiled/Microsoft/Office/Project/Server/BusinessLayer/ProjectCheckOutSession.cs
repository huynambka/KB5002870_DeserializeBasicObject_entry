using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectCheckOutSession
{
	private readonly IPlatformContext _context;

	private readonly Guid _sessionUID;

	private readonly Guid _projectUID;

	private readonly bool _ignoreErrorsNotFatalToSynchronizer;

	internal Guid SessionUid => _sessionUID;

	public static bool TryCreateAndCheckOutAProject(IPlatformContext context, string sessionDescription, Guid projectUID, ProjectDataSet projectDataSet, bool ignoreErrorsNotFatalToSynchronizer, out ProjectCheckOutSession session)
	{
		ULS.SendTraceTag(1361688u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Trying to create and checkout a project [{0}] for tasklist import", projectUID);
		Project project = new Project(context);
		Guid jobUid = PSUtility.NewSequentialUid();
		Guid guid = PSUtility.NewSequentialUid();
		project.QueueCreateProjectAndCheckOut2_WithoutRequiredCF(jobUid, guid, sessionDescription, projectDataSet, validateOnly: false, publishProject: false);
		if (ProjectModeVisibility.GetErrorMessage(context, out var errorString))
		{
			ULS.SendTraceTag(1361689u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "Couldn't create and checkout a project so not creating an editing session: [{0}]", errorString);
			if (ignoreErrorsNotFatalToSynchronizer)
			{
				context.Error.ClearAllErrors();
			}
			session = null;
		}
		else
		{
			session = new ProjectCheckOutSession(context, guid, projectUID, ignoreErrorsNotFatalToSynchronizer);
		}
		return session != null;
	}

	public static bool TryCheckOutAProject(IPlatformContext context, string sessionDescription, Guid projectUID, bool ignoreErrorsNotFatalToSynchronizer, out ProjectCheckOutSession session)
	{
		ULS.SendTraceTag(1361690u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Trying to checkout project [{0}] for tasklist sync", projectUID);
		Project project = new Project(context);
		Guid guid = PSUtility.NewSequentialUid();
		project.CheckOutProject(projectUID, guid, sessionDescription, bypassOwnerValidation: true, ignoreDocLibMpps: true, ignoreExistence: true, Microsoft.Office.Project.Server.Library.Project.ProjectType.Void);
		if (ProjectModeVisibility.GetErrorMessage(context, out var errorString))
		{
			ULS.SendTraceTag(1361691u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "Skipping project {0}, because it is checked out. Errors: {1}", projectUID, errorString);
			if (ignoreErrorsNotFatalToSynchronizer)
			{
				context.Error.ClearAllErrors();
			}
			session = null;
		}
		else
		{
			session = new ProjectCheckOutSession(context, guid, projectUID, ignoreErrorsNotFatalToSynchronizer);
		}
		return session != null;
	}

	private ProjectCheckOutSession(IPlatformContext context, Guid sessionUID, Guid projectUID, bool ignoreErrorsNotFatalToSynchronizer)
	{
		_context = context;
		_sessionUID = sessionUID;
		_projectUID = projectUID;
		_ignoreErrorsNotFatalToSynchronizer = ignoreErrorsNotFatalToSynchronizer;
	}

	internal void CheckIn()
	{
		Project project = new Project(_context);
		project.QueueCheckInProject(PSUtility.NewSequentialUid(), _projectUID, force: false, _sessionUID, "");
		if (ProjectModeVisibility.GetErrorMessage(_context, out var errorString))
		{
			ULS.SendTraceTag(1361692u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Checkin operation failed. Errors: {0}", errorString);
			if (_ignoreErrorsNotFatalToSynchronizer)
			{
				_context.Error.ClearAllErrors();
			}
		}
	}
}
