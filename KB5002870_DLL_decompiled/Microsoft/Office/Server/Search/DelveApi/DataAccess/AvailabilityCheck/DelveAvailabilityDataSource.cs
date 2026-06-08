using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal class DelveAvailabilityDataSource : BaseAvailabilityCheckDataSource
{
	private readonly IDelveApiContext apiContext;

	private bool officeGraphFlightEnabled;

	private IAadGraphQueryExecutor queryExecutor;

	private IOfficeGraphTenantUserStatusInfo officeGraphTenantUserStatusInfo;

	private IAadGraphQueryExecutor QueryExecutor => queryExecutor ?? (queryExecutor = apiContext.DataAccessFactory.CreateAadGraphQueryExecutor());

	protected override IOfficeGraphTenantUserStatusInfo OfficeGraphTenantUserStatusInfo => officeGraphTenantUserStatusInfo ?? (officeGraphTenantUserStatusInfo = apiContext.DataAccessFactory.CreateOfficeGraphTenantUserStatusInfo());

	public override AvailabilityCheckedFeature Feature => AvailabilityCheckedFeature.Delve;

	public DelveAvailabilityDataSource(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
	}

	public override async Task<ServiceAvailability> GetDelveAvailability(CancellationToken cancellationToken)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Guid originalCorrelationId = ULS.CorrelationGet();
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				ULS.SendTraceTag(7354182u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetDelveAvailability start.");
				officeGraphFlightEnabled = OfficeGraphTenantUserStatusInfo.IsOfficeGraphFlightEnabled();
				bool weveFeatureDisabled = apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.DelveApiDisableWeve);
				bool weveServicePlanCheck = apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.EnableWeveServicePlanCheck);
				bool tenantOptedOut = OfficeGraphTenantUserStatusInfo.IsOfficeGraphOptedOutByTenantAdmin();
				bool userDisabled = OfficeGraphTenantUserStatusInfo.IsOfficeGraphDisabledInUserSettings();
				Guid tenantId = apiContext.SiteSubscriptionId;
				ULS.SendTraceTag(17138398u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetDelveAvailability OfficeGraphFlightEnabled : {0}, TenantOptedOut : {1}, UserDisabled : {2}, TenantId : {3}.", officeGraphFlightEnabled, tenantOptedOut, userDisabled, tenantId.ToString("D"));
				AadGraphUser user;
				try
				{
					user = await QueryExecutor.GetUserProfileAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (AadUnexpectedException)
				{
					List<AadGraphAssignedLicense> list = new List<AadGraphAssignedLicense>();
					list.Add(new AadGraphAssignedLicense
					{
						SkuId = DelveSkuConstants.GetKnownDelveEnabledSku(),
						DisabledPlans = null
					});
					IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense = list;
					List<AadGraphAssignedPlan> list2 = new List<AadGraphAssignedPlan>();
					list2.Add(new AadGraphAssignedPlan
					{
						ServicePlanId = DelveSkuConstants.GetKnownSharePointServicePlan(),
						CapabilityStatus = "enabled"
					});
					IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans = list2;
					ServiceAvailability serviceAvailability = AvailabilityCheck(assignedLicense, assignedPlans, DelveSkuConstants.DelveEnabledSkus, DelveSkuConstants.SharePointServicePlans, officeGraphFlightEnabled, tenantOptedOut, userDisabled, tenantId);
					ULS.SendTraceTag(17885006u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "DelveAvailabilityDataSource.GetDelveAvailability AAD auth failed. Assuming user has valid license and processing Delve availbility check. Availability {0}", serviceAvailability.ToString());
					return serviceAvailability;
				}
				if (user == null)
				{
					ULS.SendTraceTag(7444548u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetDelveAvailability User object from Azure is null. This could be an external user.");
					return ServiceAvailability.NoLicense;
				}
				WeveLicenseCheck weveLicenseCheck = ((!weveFeatureDisabled) ? ((!weveServicePlanCheck) ? WeveLicenseCheck.CheckWithSpServicePlan : WeveLicenseCheck.CheckWithWeveServicePlan) : WeveLicenseCheck.Disabled);
				return AvailabilityCheck(user.AssignedLicenses, user.AssignedPlans, DelveSkuConstants.DelveEnabledSkus, DelveSkuConstants.SharePointServicePlans, officeGraphFlightEnabled, tenantOptedOut, userDisabled, tenantId, weveLicenseCheck);
			}
			catch (OperationCanceledException ex2)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				ULS.SendTraceTag(17044802u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetDelveAvailability Aborted. Exp:{0}", ex2);
				throw;
			}
			catch (MiddleTierException ex3)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				ULS.SendTraceTag(9052808u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetDelveAvailability MiddleTier functionality Failed. Exp:{0}", ex3);
				throw;
			}
			catch (Exception ex4)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				ULS.SendTraceTag(9052809u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetDelveAvailability Failed. Exp:{0}", ex4);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "DelveAvailability check failed.");
			}
		}
		finally
		{
			ULS.SendTraceTag(7354190u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetDelveAvailability Ended. RunningTime: [{0}]", stopwatch.ElapsedMilliseconds);
		}
	}

	public override void PreFetchFeatureConfiguration()
	{
		try
		{
			officeGraphFlightEnabled = apiContext.FlightConfiguration.IsFlightEnabled(ExpFeatureId.GraphQueryEnabled);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17138399u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.PreFetchFeatureConfiguration Failed. Exp:{0}", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "FeatureAvailability check failed.");
		}
	}

	public override KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> GetFeatureAvailability(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, bool isTenantOptedOut, bool isUserDisabled, Guid currentTenantId)
	{
		try
		{
			ULS.SendTraceTag(17117706u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetFeatureAvailability start. OfficeGraphFlightEnabled : {0}, TenantOptedOut : {1}, UserDisabled : {2}, TenantId : {3}.", officeGraphFlightEnabled, isTenantOptedOut, isUserDisabled, currentTenantId.ToString("D"));
			ServiceAvailability serviceAvailability = AvailabilityCheck(assignedLicense, assignedPlans, DelveSkuConstants.DelveEnabledSkus, DelveSkuConstants.SharePointServicePlans, officeGraphFlightEnabled, isTenantOptedOut, isUserDisabled, currentTenantId);
			ULS.SendTraceTag(17138400u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetFeatureAvailability Completed. DelveAvailabilityStatus: {0}", serviceAvailability.ToString());
			return new KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability>(Feature, serviceAvailability);
		}
		catch (MiddleTierException ex)
		{
			ULS.SendTraceTag(17117707u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetFeatureAvailability MiddleTier functionality Failed. Exp:{0}", ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17117708u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "DelveAvailabilityDataSource.GetFeatureAvailability failed. Exp:{0}", ex2);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "FeatureAvailability check failed.");
		}
	}
}
