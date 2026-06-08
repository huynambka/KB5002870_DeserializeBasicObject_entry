using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "98dde87f-08af-4914-87ec-877e499711a2", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, Name = "DraftProject", ETagPropertyName = "ETag", ObjectUrlPathPropertyName = "UrlPath", ExpandoFieldsPropertyName = "ChangedProperties", GetExpandoFieldValueMethodName = "GetExpandoFieldValues")]
public class ChangedProject : ChangedEntity
{
	private ChangedTaskCollection tasks;

	private ChangedAssignmentCollection assignments;

	private ChangedProjectResourceCollection resources;

	private ChangedTaskLinkCollection links;

	private string revisionToken;

	private List<IChange> changeList;

	private bool testDataOnly;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public override Guid Id => base.ClientId;

	internal override Uri UrlPath => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')/{2}", new object[3] { "ProjectServer/Projects", base.ClientId, "Draft" }), UriKind.Relative);

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public ChangedTaskCollection Tasks => tasks;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public ChangedAssignmentCollection Assignments => assignments;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public ChangedProjectResourceCollection ProjectResources => resources;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public ChangedTaskLinkCollection TaskLinks => links;

	internal string ETag
	{
		get
		{
			string version = string.Empty;
			if (base.Change != null)
			{
				version = ((IRevisionTrackedEntity)base.Change).Revision;
			}
			else if (changeList.Any())
			{
				version = ((IRevisionTrackedEntity)changeList.First()).Revision;
			}
			return EncodeEtag("", version);
		}
	}

	private ChangedProject()
	{
		tasks = new ChangedTaskCollection();
		assignments = new ChangedAssignmentCollection();
		resources = new ChangedProjectResourceCollection();
		links = new ChangedTaskLinkCollection();
		changeList = new List<IChange>();
	}

	public ChangedProject(Guid projectId, string token)
		: this(projectId, token, useTestData: false)
	{
	}

	public ChangedProject(Guid projectId, string token, bool useTestData)
		: this()
	{
		testDataOnly = useTestData;
		base.ClientId = projectId;
		if (TryGetRevisionToken(token, out revisionToken))
		{
			SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("Initializing Scheduling Change data");
			try
			{
				InitializeChanges();
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		throw new InvalidTokenException();
	}

	private void InitializeChanges()
	{
		if (!testDataOnly)
		{
			changeList.AddRange(ChangesDataProvider.GetChanges(base.ClientId, revisionToken));
		}
		else
		{
			changeList.AddRange(ChangesDataProvider.GetMockChanges(base.ClientId));
		}
		base.Change = changeList.Where((IChange c) => ((IChangeBase)c).EntityType == typeof(IProject)).FirstOrDefault();
		tasks.AddRange(from c in changeList
			where ((IChangeBase)c).EntityType == typeof(ITask)
			select (ChangedTask)CreateChangedObject(c));
		assignments.AddRange(from c in changeList
			where ((IChangeBase)c).EntityType == typeof(IAssignment)
			select (ChangedAssignment)CreateChangedObject(c));
		resources.AddRange(from c in changeList
			where ((IChangeBase)c).EntityType == typeof(IProjectResource)
			select (ChangedProjectResource)CreateChangedObject(c));
		links.AddRange(from c in changeList
			where ((IChangeBase)c).EntityType == typeof(IDependency)
			select (ChangedTaskLink)CreateChangedObject(c));
		ULS.SendTraceTag(21547017u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "{0} tasks changed", tasks.Count());
		ULS.SendTraceTag(21547018u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "{0} assignments changed", assignments.Count());
		ULS.SendTraceTag(21547019u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "{0} resources changed", resources.Count());
		ULS.SendTraceTag(21547020u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "{0} task links changed", links.Count());
	}

	private ChangedEntity CreateChangedObject(IChange change)
	{
		ChangedEntity changedEntity = ((IChangeBase)change).EntityType.Name switch
		{
			"IAssignment" => new ChangedAssignment(), 
			"IDependency" => new ChangedTaskLink(), 
			"IProjectResource" => new ChangedProjectResource(), 
			"IProject" => new ChangedProject(), 
			"ITask" => new ChangedTask(), 
			_ => throw new ArgumentException("Invalid change type"), 
		};
		changedEntity.Change = change;
		changedEntity.ClientId = ((IChangeBase)change).Id;
		changedEntity.ProjectId = ((IChangeBase)change).ProjectId;
		return changedEntity;
	}
}
