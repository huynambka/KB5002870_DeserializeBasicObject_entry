using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal interface IAvailabilityCheckDataSource
{
	AvailabilityCheckedFeature Feature { get; }

	Task<ServiceAvailability> GetDelveAvailability(CancellationToken cancellationToken);

	void PreFetchFeatureConfiguration();

	KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> GetFeatureAvailability(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, bool isTenantOptedOut, bool isUserDisabled, Guid currentTenantId);
}
