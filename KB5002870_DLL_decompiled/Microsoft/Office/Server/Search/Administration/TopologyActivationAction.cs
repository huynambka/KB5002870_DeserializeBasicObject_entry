using System;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class TopologyActivationAction
{
	private TopologyActivationActionCollection collection;

	private int id;

	private string name;

	private Guid topologyId;

	private TopologyActivationActionState state;

	private DateTime? startedTime;

	private DateTime? finishedTime;

	private RefactoringTaskCollection refactoringTasks;

	public int Id => id;

	public string Name => name;

	public Guid TopologyId => topologyId;

	public TopologyActivationActionState State
	{
		get
		{
			collection.EnsureRefresh();
			return state;
		}
		set
		{
			SearchApi settingsSearchApi = collection.SearchApplication.SettingsSearchApi;
			settingsSearchApi.UpdateTopologyActivationAction(Id, (SearchApi.TopologyActivationActionState)value);
			state = value;
		}
	}

	public bool Finished => State == TopologyActivationActionState.Finished;

	public RefactoringTaskCollection RefactoringTasks
	{
		get
		{
			if (refactoringTasks == null)
			{
				refactoringTasks = new RefactoringTaskCollection(collection.SearchApplication, id);
			}
			return refactoringTasks;
		}
	}

	internal TopologyActivationAction(TopologyActivationActionCollection collection, SearchApi.TopologyActivationActionInfo source)
	{
		this.collection = collection;
		refactoringTasks = null;
		Refresh(source);
	}

	public void Delete()
	{
		collection.SearchApplication.SettingsSearchApi.DeleteTopologyActivationAction(Id);
		collection.ForceRefresh();
	}

	public void Start()
	{
		if (State == TopologyActivationActionState.NotStarted)
		{
			State = TopologyActivationActionState.InProgress;
		}
	}

	public void Finish()
	{
		if (State == TopologyActivationActionState.InProgress)
		{
			State = TopologyActivationActionState.Finished;
		}
	}

	public void Abort()
	{
		if (State != TopologyActivationActionState.Finished && State != TopologyActivationActionState.Aborted)
		{
			State = TopologyActivationActionState.Aborted;
		}
	}

	internal void Refresh(SearchApi.TopologyActivationActionInfo source)
	{
		id = source.id;
		name = source.name;
		topologyId = source.topologyId;
		state = (TopologyActivationActionState)source.state;
		startedTime = source.startedTime;
		finishedTime = source.finishedTime;
	}
}
