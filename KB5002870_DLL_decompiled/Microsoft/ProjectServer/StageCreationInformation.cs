using System;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "9f32eaa1-0131-41fe-bf60-7063fdd7c288", ValueObject = true)]
public class StageCreationInformation
{
	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Description { get; set; }

	[ClientCallableProperty]
	public string SubmitDescription { get; set; }

	[ClientCallableProperty]
	public ReadOnlyCollection<StageDetailPageCreationInformation> ProjectDetailPages { get; set; }

	[ClientCallableProperty]
	public ReadOnlyCollection<StageCustomFieldCreationInformation> CustomFields { get; set; }

	[ClientCallableProperty]
	public Guid PhaseId { get; set; }

	[ClientCallableProperty]
	public Guid WorkflowStatusPageId { get; set; }

	[ClientCallableProperty]
	public StrategicImpactBehavior Behavior { get; set; }

	[ClientCallableProperty]
	public bool CheckInRequired { get; set; }
}
