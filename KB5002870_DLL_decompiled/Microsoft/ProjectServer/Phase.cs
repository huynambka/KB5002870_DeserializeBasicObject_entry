using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F1AECAB1-0373-45A4-A703-4CD9E8C33997", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(PhaseObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Phases('{phaseid}')")]
public class Phase : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Phases('{phaseid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<StageCollection> _stages;

	internal WorkflowDataSet PhaseData { get; set; }

	internal WorkflowDataSet.WorkflowPhaseRow PhaseRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return PhaseRow.PHASE_NAME;
		}
		set
		{
			PhaseRow.PHASE_NAME = value;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			return PhaseRow.GetValue<string>("PHASE_DESCRIPTION");
		}
		set
		{
			PhaseRow.PHASE_DESCRIPTION = value;
		}
	}

	[ClientCallableProperty]
	public StageCollection Stages => _stages.Value;

	internal Phase()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/Phases", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_stages = new Lazy<StageCollection>(() => StageCollection.CreatePhaseFilteredCollection(base.ClientId));
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify phases.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		PhaseCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify phases.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (PhaseCollection.Instance.Remove(this))
		{
			Update();
		}
	}
}
