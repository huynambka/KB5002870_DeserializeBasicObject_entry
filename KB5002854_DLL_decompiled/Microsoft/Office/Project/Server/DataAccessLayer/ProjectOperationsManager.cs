using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal abstract class ProjectOperationsManager<T> where T : EntityOperation
{
	protected Guid _projectUid;

	protected ISqlBatchRequest _batchRequest;

	private DAL _transactDal;

	protected ProjectDalBase _projectDal;

	[DAL.BuildVersionClassReference(typeof(TaskLinkingToPlanDatabaseUpgrade))]
	protected IProjectServerSqlSessionProvider ProjectServerSqlSessionProvider => _transactDal;

	protected abstract IEnumerable<T> _entityOperations { get; }

	internal IEnumerable<T> EntityOperations => _entityOperations;

	protected ProjectOperationsManager(IPlatformContext context, DataStoreEnum dataStore, Guid projectUid)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_transactDal = context.Dal;
		if (_transactDal == null)
		{
			throw new ArgumentException("Specified IPlatformContext has a null DAL", "context");
		}
		if (Guid.Empty == projectUid)
		{
			throw new ArgumentException("Invalid project", "projectUid");
		}
		_projectUid = projectUid;
		_batchRequest = context.Dal.GetSqlBatchRequest(GetType().Name);
		switch (dataStore)
		{
		case DataStoreEnum.PublishedStore:
			_projectDal = context.Dal.Operational.Project;
			break;
		case DataStoreEnum.WorkingStore:
			_projectDal = context.Dal.Working.Project;
			break;
		case DataStoreEnum.VersionsStore:
			_projectDal = context.Dal.Versions.Project;
			break;
		default:
			throw new ArgumentException("Invalid 'dataStore' specified for ProjectOperationsManager. Only PublishedStore/WorkingStore/VersionsStore are currently supported.", "dataStore");
		}
	}

	protected abstract void AddOperationMethodsToBatch();

	public void ExecuteRequest(Action failAction = null, bool instrumentBatchRequest = false)
	{
		ULS.SendTraceTag(8194258u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Building a batch request for project operations manager of type {0} containing operation entities of type {1}.", GetType().Name, typeof(T).Name);
		AddOperationMethodsToBatch();
		_transactDal.Transact(delegate
		{
			_batchRequest.ProcessRequests(instrumentBatchRequest);
		}, failAction);
	}
}
