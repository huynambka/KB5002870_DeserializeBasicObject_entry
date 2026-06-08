using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Scheduling.ObjectModel.EngineTypes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.ProjectServer;

internal static class ChangesDataProvider
{
	internal static IEnumerable<IChange> GetChanges(Guid projectId, string changeToken)
	{
		List<IChange> list = new List<IChange>();
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("Getting changes from the worker");
		try
		{
			list.AddRange(ChangesProvider.GetChanges(new ContextInfoHeader(PJClientCallableContext.PJContext.ContextInfo), projectId, changeToken));
			ULS.SendTraceTag(21547021u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Got {0} changes for project {1}", list.Count, projectId);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		list.AddRange(GetMockChanges(projectId));
		return list;
	}

	internal static IEnumerable<IChange> GetMockChanges(Guid projectId)
	{
		List<IChange> list = new List<IChange>();
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(IProject), projectId, "dontCare:0").AddFieldChange(typeof(IProject).GetPropertyExtended("Name"), "A new name for the project").AddFieldChange(PSUtility.NewSequentialUid(), "Some new value for the custom string field").AddFieldChange(PSUtility.NewSequentialUid(), 12345, isLocalCustomField: true)
			.AddFieldChange(PSUtility.NewSequentialUid(), DateTime.UtcNow));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(ITask), PSUtility.NewSequentialUid()).AddFieldChange(typeof(ITask).GetPropertyExtended("Name"), "A new name for the task").AddFieldChange(typeof(ITask).GetPropertyExtended("Start"), DateTimeOffset.UtcNow).AddFieldChange(typeof(ITask).GetPropertyExtended("OutlineLevel"), 1));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(ITask), PSUtility.NewSequentialUid()).AddFieldChange(typeof(ITask).GetPropertyExtended("Start"), DateTimeOffset.UtcNow.AddDays(-1.0)).AddFieldChange(typeof(ITask).GetPropertyExtended("Finish"), DateTimeOffset.UtcNow).AddFieldChange(typeof(ITask).GetPropertyExtended("OutlineLevel"), 2));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)2, typeof(ITask), PSUtility.NewSequentialUid()));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(IAssignment), PSUtility.NewSequentialUid()).AddFieldChange(typeof(IAssignment).GetPropertyExtended("IsOverAllocated"), true).AddFieldChange(typeof(IAssignment).GetPropertyExtended("Start"), DateTimeOffset.UtcNow));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(IAssignment), PSUtility.NewSequentialUid()).AddFieldChange(typeof(IAssignment).GetPropertyExtended("Start"), DateTimeOffset.UtcNow.AddDays(-1.0)).AddFieldChange(typeof(IAssignment).GetPropertyExtended("Finish"), DateTimeOffset.UtcNow).AddFieldChange(typeof(IAssignment).GetPropertyExtended("Cost"), 2.0));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)2, typeof(IAssignment), PSUtility.NewSequentialUid()));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(IProjectResource), PSUtility.NewSequentialUid()).AddFieldChange(typeof(IProjectResource).GetPropertyExtended("Name"), "Just got married so call me Smith").AddFieldChange(typeof(IProjectResource).GetPropertyExtended("ActualCost"), 23.05));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(IProjectResource), PSUtility.NewSequentialUid()).AddFieldChange(typeof(IProjectResource).GetPropertyExtended("CostAccrual"), Resource.AccrueAt.Start).AddFieldChange(typeof(IProjectResource).GetPropertyExtended("Finish"), DateTimeOffset.UtcNow).AddFieldChange(typeof(IProjectResource).GetPropertyExtended("IsOverAllocated"), true));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)2, typeof(IProjectResource), PSUtility.NewSequentialUid()));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)1, typeof(IDependency), PSUtility.NewSequentialUid()).AddFieldChange(typeof(IDependency).GetPropertyExtended("LinkPredecessorId"), PSUtility.NewSequentialUid()).AddFieldChange(typeof(IDependency).GetPropertyExtended("LinkSuccessorId"), PSUtility.NewSequentialUid()).AddFieldChange(typeof(IDependency).GetPropertyExtended("LinkLag"), TimeSpan.FromDays(1.0))
			.AddFieldChange(typeof(IDependency).GetPropertyExtended("LinkType"), TaskLinkType.FinishStart));
		list.Add((IChange)(object)CreateChange(projectId, (ChangeType)2, typeof(IDependency), PSUtility.NewSequentialUid()));
		return list;
	}

	private static Change CreateChange(Guid projectId, ChangeType changeType, Type entityType, Guid entityId, string revision = "")
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Change change = new Change();
		change.ProjectId = projectId;
		change.ChangeType = changeType;
		change.EntityType = entityType;
		change.Id = entityId;
		change.Revision = revision;
		return change;
	}
}
