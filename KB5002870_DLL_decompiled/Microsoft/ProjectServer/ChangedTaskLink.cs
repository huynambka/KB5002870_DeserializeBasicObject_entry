using System;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "f81749ee-ddea-40ab-8c68-2ec1f208c7c5", Name = "DraftTaskLink", ExpandoFieldsPropertyName = "ChangedProperties", GetExpandoFieldValueMethodName = "GetExpandoFieldValues", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
public class ChangedTaskLink : ChangedEntity
{
	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public override Guid Id => base.ClientId;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public ChangedTask Start
	{
		get
		{
			IIntrinsicFieldChange val = base.Change.IntrinsicFieldChanges.FirstOrDefault((IIntrinsicFieldChange f) => f.Field.Name == "LinkPredecessorId");
			if (val == null)
			{
				return null;
			}
			ChangedTask changedTask = new ChangedTask();
			changedTask.ClientId = (Guid)val.Value;
			changedTask.ProjectId = ((IChangeBase)base.Change).ProjectId;
			return changedTask;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public ChangedTask End
	{
		get
		{
			IIntrinsicFieldChange val = base.Change.IntrinsicFieldChanges.FirstOrDefault((IIntrinsicFieldChange f) => f.Field.Name == "LinkSuccessorId");
			if (val == null)
			{
				return null;
			}
			ChangedTask changedTask = new ChangedTask();
			changedTask.ClientId = (Guid)val.Value;
			changedTask.ProjectId = ((IChangeBase)base.Change).ProjectId;
			return changedTask;
		}
	}

	internal override Uri UrlPath => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')/{2}/{3}('{4}')", "ProjectServer/Projects", base.ProjectId, "Draft", "TaskLinks", base.ClientId), UriKind.Relative);

	public override string[] ChangedProperties => base.ChangedProperties.Where((string s) => s != "LinkPredecessorId" && s != "LinkSuccessorId").ToArray();
}
