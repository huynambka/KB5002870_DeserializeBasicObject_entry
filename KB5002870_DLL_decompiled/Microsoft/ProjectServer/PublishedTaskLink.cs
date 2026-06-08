using System;
using Microsoft.Office.Project.Scheduling;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "9D43E6CB-EA49-439D-9E78-4CCF47CEF42F", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(PublishedTaskLinkObjectFactory), ObjectUrlPathPropertyName = "UrlPath", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/TaskLinks('{linkid}')")]
public class PublishedTaskLink : TaskLink
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/TaskLinks('{linkid}')";

	[ClientCallableProperty]
	public DependencyType DependencyType => base.DependencyTypeImpl;

	[ClientCallableProperty]
	public PublishedTask Start => ((PublishedProject)base.Collection.ProjectEntity).Tasks.GetByGuid(base.DependencyRow.LINK_PRED_UID);

	[ClientCallableProperty]
	public Guid PredecessorTaskId => base.DependencyRow.LINK_PRED_UID;

	[ClientCallableProperty]
	public PublishedTask End => ((PublishedProject)base.Collection.ProjectEntity).Tasks.GetByGuid(base.DependencyRow.LINK_SUCC_UID);

	[ClientCallableProperty]
	public Guid SuccessorTaskId => base.DependencyRow.LINK_SUCC_UID;

	[ClientCallableProperty]
	public string LinkLagDuration => base.LinkLagDurationImpl;

	[ClientCallableProperty]
	[Obsolete("Use LinkLagDuration.")]
	public int LinkLag
	{
		get
		{
			if (!base.DependencyRow.IsLINK_LAGNull())
			{
				return base.DependencyRow.LINK_LAG;
			}
			return 0;
		}
	}

	[ClientCallableProperty]
	[Obsolete("Use LinkLagDuration.")]
	public short LinkLagFmt
	{
		get
		{
			if (!base.DependencyRow.IsLINK_LAG_FMTNull())
			{
				return (short)base.DependencyRow.LINK_LAG_FMT;
			}
			return 0;
		}
	}

	[ClientCallableProperty]
	public Guid ProjUid => base.DependencyRow.PROJ_UID;

	internal PublishedTaskLink()
	{
	}
}
