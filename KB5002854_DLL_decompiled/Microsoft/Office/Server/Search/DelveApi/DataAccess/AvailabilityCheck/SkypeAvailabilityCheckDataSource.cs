using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal class SkypeAvailabilityCheckDataSource : BaseAvailabilityCheckDataSource
{
	private readonly IDelveApiContext apiContext;

	private IOfficeGraphTenantUserStatusInfo officeGraphTenantUserStatusInfo;

	protected override IOfficeGraphTenantUserStatusInfo OfficeGraphTenantUserStatusInfo => officeGraphTenantUserStatusInfo ?? (officeGraphTenantUserStatusInfo = apiContext.DataAccessFactory.CreateOfficeGraphTenantUserStatusInfo());

	public override AvailabilityCheckedFeature Feature => AvailabilityCheckedFeature.SkypeForBusiness;

	public SkypeAvailabilityCheckDataSource(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
	}

	public override Task<ServiceAvailability> GetDelveAvailability(CancellationToken cancellationToken)
	{
		throw new NotImplementedException();
	}

	public override void PreFetchFeatureConfiguration()
	{
	}

	public override KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> GetFeatureAvailability(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, bool isTenantOptedOut, bool isUserDisabled, Guid currentTenantId)
	{
		try
		{
			ULS.SendTraceTag(17309729u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SkypeForBusinessAvailabilityCheckDataSource.GetFeatureAvailability start.");
			ServiceAvailability serviceAvailability = AvailabilityCheck(assignedLicense, assignedPlans, null, DelveSkuConstants.SkypeForBusinessServicePlan, isFlightEnabled: true, isTenantOptedOut: false, isUserDisabled: false, currentTenantId);
			ULS.SendTraceTag(17309730u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SkypeForBusinessAvailabilityCheckDataSource.GetFeatureAvailability Completed. SkypeForBusinessAvailabilityStatus: {0}", serviceAvailability.ToString());
			return new KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability>(Feature, serviceAvailability);
		}
		catch (MiddleTierException ex)
		{
			ULS.SendTraceTag(17309731u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SkypeForBusinessAvailabilityCheckDataSource.GetFeatureAvailability MiddleTier functionality failed. Exception type: {0}", ex.GetType());
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17309760u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "SkypeForBusinessAvailabilityCheckDataSource.GetFeatureAvailability failed. Exception type: {0}", ex2.GetType());
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "FeatureAvailability check failed.");
		}
	}
}
