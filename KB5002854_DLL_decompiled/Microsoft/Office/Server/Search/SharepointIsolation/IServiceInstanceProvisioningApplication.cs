using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.SharepointIsolation;

internal interface IServiceInstanceProvisioningApplication
{
	Guid Id { get; }

	SPService Service { get; }

	string Name { get; }

	void ProvisionLocal(SPServiceInstance serviceInstance);
}
