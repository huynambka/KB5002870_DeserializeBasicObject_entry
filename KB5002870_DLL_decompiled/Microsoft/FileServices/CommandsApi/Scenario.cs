using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.CommandsApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", RequiredRight = ResourceRight.None, ServerTypeId = "800B2F50-FB2E-4076-A651-5637C6916BF1", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Scenario
{
	[ClientCallableProperty(Name = "deliveryMechanisms", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public List<string> DeliveryMechanisms { get; set; }

	[ClientCallableProperty(Name = "notificationActions", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public List<string> NotificationActions { get; set; }

	[ClientCallableProperty(Name = "name", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None)]
	public string Name { get; set; }

	internal Scenario(string name, List<string> deliveryMechanisms, List<string> notificationActions)
	{
		Name = name;
		DeliveryMechanisms = deliveryMechanisms;
		NotificationActions = notificationActions;
	}
}
