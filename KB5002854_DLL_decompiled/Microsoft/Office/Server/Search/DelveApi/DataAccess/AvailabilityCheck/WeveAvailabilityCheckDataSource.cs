using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal class WeveAvailabilityCheckDataSource : BaseAvailabilityCheckDataSource
{
	private readonly IDelveApiContext apiContext;

	private bool weveFeatureEnabled;

	private IOfficeGraphTenantUserStatusInfo officeGraphTenantUserStatusInfo;

	protected override IOfficeGraphTenantUserStatusInfo OfficeGraphTenantUserStatusInfo => officeGraphTenantUserStatusInfo ?? (officeGraphTenantUserStatusInfo = apiContext.DataAccessFactory.CreateOfficeGraphTenantUserStatusInfo());

	public override AvailabilityCheckedFeature Feature => AvailabilityCheckedFeature.Weve;

	public WeveAvailabilityCheckDataSource(IDelveApiContext apiContext)
	{
		weveFeatureEnabled = false;
		this.apiContext = apiContext;
	}

	public override Task<ServiceAvailability> GetDelveAvailability(CancellationToken cancellationToken)
	{
		throw new NotImplementedException();
	}

	public override void PreFetchFeatureConfiguration()
	{
		try
		{
			weveFeatureEnabled = !apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.DelveApiDisableWeve);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17138401u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "WeveAvailabilityCheckDataSource.PreFetchFeatureConfiguration Failed. Exp:{0}", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "FeatureAvailability check failed.");
		}
	}

	public override KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> GetFeatureAvailability(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, bool isTenantOptedOut, bool isUserDisabled, Guid currentTenantId)
	{
		try
		{
			ULS.SendTraceTag(17117717u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "WeveAvailabilityCheckDataSource.GetFeatureAvailability start. WeveFeatureFlightEnabled: {0}", weveFeatureEnabled);
			ServiceAvailability serviceAvailability = AvailabilityCheck(assignedLicense, assignedPlans, null, DelveSkuConstants.WeveServicePlans, weveFeatureEnabled, isTenantOptedOut: false, isUserDisabled: false, currentTenantId);
			ULS.SendTraceTag(17138402u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "WeveAvailabilityCheckDataSource.GetFeatureAvailability Completed. WeveAvailabilityStatus: {0}", serviceAvailability.ToString());
			return new KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability>(Feature, serviceAvailability);
		}
		catch (MiddleTierException ex)
		{
			ULS.SendTraceTag(17117718u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "WeveAvailabilityCheckDataSource.GetFeatureAvailability MiddleTier functionality failed. Exp:{0}", ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17117719u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "WeveAvailabilityCheckDataSource.GetFeatureAvailability failed. Exp:{0}", ex2);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "FeatureAvailability check failed.");
		}
	}
}
