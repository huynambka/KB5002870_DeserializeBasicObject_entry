using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AlertCreationInformation", ServerTypeId = "{f0c12e8e-54f5-4e31-b015-f4f824eea024}", ValueObject = true)]
internal class SPAlertCreationInformation
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string AlertTemplateName { get; set; }

	[ClientCallable]
	public string Filter { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPUser User { get; set; }

	[ClientCallable]
	public Dictionary<string, string> Properties { get; set; }

	[ClientCallable]
	public SPList List { get; set; }

	[ClientCallable]
	public SPListItem Item { get; set; }

	[ClientCallable]
	public bool AlwaysNotify { get; set; }

	[ClientCallable]
	public SPAlertDeliveryChannels DeliveryChannels { get; set; }

	[ClientCallable]
	public SPAlertType AlertType { get; set; }

	[ClientCallable]
	public SPEventType EventType { get; set; }

	[ClientCallable]
	public int EventTypeBitmask { get; set; }

	[ClientCallable]
	public SPAlertFrequency AlertFrequency { get; set; }

	[ClientCallable]
	public DateTime AlertTime { get; set; }

	[ClientCallable]
	public SPAlertStatus Status { get; set; }
}
