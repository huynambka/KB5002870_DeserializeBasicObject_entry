using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal abstract class BaseAvailabilityCheckDataSource : IAvailabilityCheckDataSource
{
	private static readonly Guid MsitTenantId = new Guid("ec63b09b-9748-47ba-9018-beeadd405204");

	private static readonly Guid EdogTenantId = new Guid("621b3b90-c0f0-4bd6-8eb6-615fb5730b38");

	protected abstract IOfficeGraphTenantUserStatusInfo OfficeGraphTenantUserStatusInfo { get; }

	public abstract AvailabilityCheckedFeature Feature { get; }

	public abstract void PreFetchFeatureConfiguration();

	public abstract Task<ServiceAvailability> GetDelveAvailability(CancellationToken cancellationToken);

	public abstract KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> GetFeatureAvailability(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, bool isTenantOptedOut, bool isUserDisabled, Guid currentTenantId);

	protected ServiceAvailability AvailabilityCheck(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, IDictionary<Guid, string> featureEnabledSkus, IDictionary<Guid, string> featureEnabledServicePlans, bool isFlightEnabled, bool isTenantOptedOut, bool isUserDisabled, Guid currentTenantId, WeveLicenseCheck weveCheck = WeveLicenseCheck.Disabled)
	{
		try
		{
			ULS.SendTraceTag(9052800u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.AvailabilityCheck start.");
			ServiceAvailability serviceAvailability;
			if (isFlightEnabled)
			{
				bool flag = IsValidLicense(assignedLicense, assignedPlans, featureEnabledSkus, featureEnabledServicePlans);
				ULS.SendTraceTag(9052801u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.AvailabilityCheck user has valid license: {0}", flag);
				serviceAvailability = ((!flag) ? ServiceAvailability.NoLicense : (isTenantOptedOut ? ServiceAvailability.TenantOptedOut : (isUserDisabled ? ServiceAvailability.UserOptedOut : ServiceAvailability.Enabled)));
			}
			else
			{
				serviceAvailability = ServiceAvailability.NotFlighted;
			}
			if (serviceAvailability == ServiceAvailability.Enabled && weveCheck != WeveLicenseCheck.Disabled && IsWeveUser(assignedPlans, weveCheck))
			{
				serviceAvailability = ServiceAvailability.EnabledWithWeve;
			}
			if (ServiceAvailability.NoLicense == serviceAvailability && (MsitTenantId == currentTenantId || EdogTenantId == currentTenantId))
			{
				serviceAvailability = ((!isUserDisabled) ? ((weveCheck != WeveLicenseCheck.Disabled) ? ServiceAvailability.EnabledWithWeve : ServiceAvailability.Enabled) : ServiceAvailability.UserOptedOut);
			}
			ULS.SendTraceTag(9052802u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.AvailabilityCheck AvailabilityStatus = {0}", serviceAvailability);
			return serviceAvailability;
		}
		finally
		{
			ULS.SendTraceTag(9052803u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.AvailabilityCheck Ended.");
		}
	}

	protected static bool IsValidLicense(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, IDictionary<Guid, string> featureEnabledSkus, IDictionary<Guid, string> featureEnabledServicePlans)
	{
		try
		{
			ULS.SendTraceTag(9052804u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.IsValidLicense start.");
			if (assignedLicense == null || assignedLicense.Count == 0)
			{
				ULS.SendTraceTag(9052805u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.IsValidLicense User AssignedLicense are null.");
				return false;
			}
			if (featureEnabledSkus != null && !assignedLicense.Any((AadGraphAssignedLicense license) => featureEnabledSkus.ContainsKey(license.SkuId)))
			{
				return false;
			}
			if (assignedPlans == null || assignedPlans.Count == 0)
			{
				ULS.SendTraceTag(9052806u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.IsValidLicense User AssignedPlans are null.");
				return false;
			}
			return assignedPlans.Any((AadGraphAssignedPlan plan) => featureEnabledServicePlans.ContainsKey(plan.ServicePlanId) && string.Compare("enabled", plan.CapabilityStatus, StringComparison.InvariantCultureIgnoreCase) == 0);
		}
		finally
		{
			ULS.SendTraceTag(9052807u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.IsValidLicense end.");
		}
	}

	private static bool IsWeveUser(IEnumerable<AadGraphAssignedPlan> assignedPlans, WeveLicenseCheck weveCheck)
	{
		try
		{
			ULS.SendTraceTag(17138396u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.IsWeveUser start.");
			if (assignedPlans == null)
			{
				ULS.SendTraceTag(17158172u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.IsWeveUser User AssignedPlans are null.");
				return false;
			}
			Dictionary<Guid, string> weveServicePlans;
			switch (weveCheck)
			{
			case WeveLicenseCheck.CheckWithSpServicePlan:
				weveServicePlans = DelveSkuConstants.SharePointEntServicePlan;
				break;
			case WeveLicenseCheck.CheckWithWeveServicePlan:
				weveServicePlans = DelveSkuConstants.WeveServicePlans;
				break;
			default:
				return false;
			}
			return assignedPlans.Any((AadGraphAssignedPlan plan) => weveServicePlans.ContainsKey(plan.ServicePlanId) && string.Compare("enabled", plan.CapabilityStatus, StringComparison.InvariantCultureIgnoreCase) == 0);
		}
		finally
		{
			ULS.SendTraceTag(17138397u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "BaseAvailabilityCheckDataSource.IsWeveUser end.");
		}
	}
}
