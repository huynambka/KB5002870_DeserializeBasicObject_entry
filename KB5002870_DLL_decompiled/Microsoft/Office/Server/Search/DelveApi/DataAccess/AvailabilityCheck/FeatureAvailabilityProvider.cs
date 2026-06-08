using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal class FeatureAvailabilityProvider
{
	private readonly IDelveApiContext apiContext;

	public FeatureAvailabilityProvider(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
	}

	public async Task<FeatureAvailability> GetFeatureAvailabilityStatuses(CancellationToken cancellationToken)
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
				ULS.SendTraceTag(17117709u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses start.");
				IOfficeGraphTenantUserStatusInfo officeGraphTenantUserStatusInfo = apiContext.DataAccessFactory.CreateOfficeGraphTenantUserStatusInfo();
				IList<IAvailabilityCheckDataSource> availabilityCheckDataSources = apiContext.DataAccessFactory.CreateAvailabilityCheckDataSources();
				bool tenantOptedOut = officeGraphTenantUserStatusInfo.IsOfficeGraphOptedOutByTenantAdmin();
				bool userDisabled = officeGraphTenantUserStatusInfo.IsOfficeGraphDisabledInUserSettings();
				Guid tenantId = apiContext.SiteSubscriptionId;
				availabilityCheckDataSources.ToList().ForEach(delegate(IAvailabilityCheckDataSource ds)
				{
					ds.PreFetchFeatureConfiguration();
				});
				IAadGraphQueryExecutor queryExecutor = apiContext.DataAccessFactory.CreateAadGraphQueryExecutor();
				IDictionary<AvailabilityCheckedFeature, ServiceAvailability> featureAvailabilities = new Dictionary<AvailabilityCheckedFeature, ServiceAvailability>();
				AadGraphUser user;
				try
				{
					user = await queryExecutor.GetUserProfileAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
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
					foreach (IAvailabilityCheckDataSource item in availabilityCheckDataSources.Where((IAvailabilityCheckDataSource availabilityCheckDataSource) => availabilityCheckDataSource.Feature == AvailabilityCheckedFeature.Delve))
					{
						KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> featureAvailability = item.GetFeatureAvailability(assignedLicense, assignedPlans, tenantOptedOut, userDisabled, tenantId);
						ULS.SendTraceTag(17885007u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses AAD auth failed. Assuming user has valid license and processing Delve feature check. Availability {0}", featureAvailability.Value.ToString());
						featureAvailabilities.Add(featureAvailability);
					}
					FeatureAvailability featureAvailability2 = new FeatureAvailability();
					featureAvailability2.Features = featureAvailabilities;
					return featureAvailability2;
				}
				if (user == null)
				{
					ULS.SendTraceTag(17117712u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses User object from Azure is null. This could be an external user.");
					FeatureAvailability featureAvailability3 = new FeatureAvailability();
					featureAvailability3.Features = availabilityCheckDataSources.ToDictionary((IAvailabilityCheckDataSource ds) => ds.Feature, (IAvailabilityCheckDataSource ds) => ServiceAvailability.NoLicense);
					return featureAvailability3;
				}
				foreach (IAvailabilityCheckDataSource item2 in availabilityCheckDataSources)
				{
					featureAvailabilities.Add(item2.GetFeatureAvailability(user.AssignedLicenses, user.AssignedPlans, tenantOptedOut, userDisabled, tenantId));
				}
				return new FeatureAvailability
				{
					Features = featureAvailabilities
				};
			}
			catch (OperationCanceledException ex2)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				ULS.SendTraceTag(17117713u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses Aborted. Exp:{0}", ex2);
				throw;
			}
			catch (MiddleTierException ex3)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				ULS.SendTraceTag(17117714u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses MiddleTier functionality Failed. Exp:{0}", ex3);
				throw;
			}
			catch (Exception ex4)
			{
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				ULS.SendTraceTag(17117715u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses Failed. Exp:{0}", ex4);
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "FeatureAvailabilityCheck check failed.");
			}
		}
		finally
		{
			ULS.SendTraceTag(17117716u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "FeatureAvailabilityProvider.GetFeatureAvailabilityStatuses Ended. RunningTime: [{0}]", stopwatch.ElapsedMilliseconds);
		}
	}
}
