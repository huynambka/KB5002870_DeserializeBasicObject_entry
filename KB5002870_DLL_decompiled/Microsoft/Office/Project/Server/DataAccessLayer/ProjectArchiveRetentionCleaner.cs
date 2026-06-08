using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class ProjectArchiveRetentionCleaner : ProjectArchiver
{
	private int _retentionPolicy;

	private ProjectArchiveRetentionCleaner(IPlatformContext context, Guid projUid, int retentionPolicy)
		: base(context, projUid, PSUtility.NewSequentialUid())
	{
		_projectUid = projUid;
		_retentionPolicy = retentionPolicy;
	}

	public static ProjectArchiveRetentionCleaner GetInstance(IPlatformContext context, Guid projUid, int retentionPolicy)
	{
		return new ProjectArchiveRetentionCleaner(context, projUid, retentionPolicy);
	}

	protected override void AddOperationMethodsToBatch()
	{
		_projectDal.FlagProjectForRetentionDelete(_batchRequest, _projectUid, _retentionPolicy);
		_projectDal.UpdateProjectRetentionPolicy(_batchRequest, _projectUid, _retentionPolicy);
		List<EntityArchiver> source = _entityOperations.OrderByDescending((EntityArchiver po) => po.TopologicalOrder).ToList();
		source.Where((EntityArchiver pso) => pso.DeleteOldVersionsMethod != null).Apply(delegate(EntityArchiver pso)
		{
			pso.DeleteOldVersionsMethod(_batchRequest, _projectUid);
		});
	}
}
