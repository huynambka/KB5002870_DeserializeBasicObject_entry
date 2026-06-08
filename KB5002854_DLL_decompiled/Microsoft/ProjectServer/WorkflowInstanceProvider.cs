using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.WorkflowServices;

namespace Microsoft.ProjectServer;

internal class WorkflowInstanceProvider
{
	private Dictionary<Guid, Lazy<WorkflowInstance>> _instanceInitializers;

	private HashSet<Guid> _retrieved = new HashSet<Guid>();

	internal WorkflowInstanceProvider(IEnumerable<Guid> instanceUids)
	{
		_instanceInitializers = (from g in instanceUids.ToSet()
			where g != Guid.Empty
			select g).ToDictionary((Guid id) => id, (Guid id) => CreateWorkflowInstanceInitializer(id));
	}

	private static Lazy<WorkflowInstance> CreateWorkflowInstanceInitializer(Guid workflowInstanceId)
	{
		return new Lazy<WorkflowInstance>(() => (!(workflowInstanceId != Guid.Empty) || WorkflowInstanceService.Current == null) ? null : WorkflowInstanceService.Current.GetInstance(workflowInstanceId));
	}

	internal WorkflowInstance GetByGuid(Guid uid)
	{
		if (_retrieved.Count == 1 && !_retrieved.Contains(uid) && _instanceInitializers.Count > 20)
		{
			throw new PJClientCallableException($"Too many WorkflowInstances: {_instanceInitializers.Count}. You cannot load WorkflowInstances for more than {20} ProjectWorkflowInstances. Use a filter to restrict your query.");
		}
		_retrieved.Add(uid);
		if (_instanceInitializers.TryGetValue(uid, out var value) && value != null)
		{
			return value.Value;
		}
		return null;
	}

	internal WorkflowInstance ReinitializeForInstance(Guid workflowInstanceId)
	{
		Lazy<WorkflowInstance> lazy = (_instanceInitializers[workflowInstanceId] = CreateWorkflowInstanceInitializer(workflowInstanceId));
		return lazy.Value;
	}
}
