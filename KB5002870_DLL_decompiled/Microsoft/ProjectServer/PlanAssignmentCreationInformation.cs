using System;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "DEFE6814-D00E-4EBF-B8BA-61B42701FBA4", ValueObject = true)]
public class PlanAssignmentCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public Guid ResourceId { get; set; }

	[ClientCallableProperty]
	public BookingType BookingType { get; set; }

	[ClientCallableProperty]
	public ReadOnlyCollection<PlanAssignmentIntervalCreationInformation> Intervals { get; set; }
}
