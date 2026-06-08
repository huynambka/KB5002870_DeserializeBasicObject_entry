using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal class ODBDelveAvailabilityCheck : BaseAvailabilityCheckDataSource
{
	private IOfficeGraphTenantUserStatusInfo officeGraphTenantUserStatusInfo;

	protected override IOfficeGraphTenantUserStatusInfo OfficeGraphTenantUserStatusInfo => officeGraphTenantUserStatusInfo ?? (officeGraphTenantUserStatusInfo = new OfficeGraphStatusSharePointOm());

	public override AvailabilityCheckedFeature Feature => AvailabilityCheckedFeature.OneDriveSharingMail;

	public override Task<ServiceAvailability> GetDelveAvailability(CancellationToken cancellationToken)
	{
		throw new NotImplementedException();
	}

	public override void PreFetchFeatureConfiguration()
	{
		throw new NotImplementedException();
	}

	public override KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> GetFeatureAvailability(IReadOnlyCollection<AadGraphAssignedLicense> assignedLicense, IReadOnlyCollection<AadGraphAssignedPlan> assignedPlans, bool isTenantOptedOut, bool isUserDisabled, Guid currentTenantId)
	{
		throw new NotImplementedException();
	}

	public HttpWebRequest PreFetchServiceTenantUserStateAndWebRequest(out bool availabilityCheckOff, out bool officeGraphFlightAndTenantEnabled)
	{
		availabilityCheckOff = false;
		officeGraphFlightAndTenantEnabled = OfficeGraphTenantUserStatusInfo.IsOfficeGraphFlightEnabled() && !OfficeGraphTenantUserStatusInfo.IsOfficeGraphOptedOutByTenantAdmin();
		AadGraphQueryExecutor aadGraphQueryExecutor = new AadGraphQueryExecutor(new AadGraphHttpClient());
		return aadGraphQueryExecutor.GetUserProfileWebRequest();
	}

	public async Task<Tuple<bool, Guid>> GetUserAvailabilityAndId(HttpWebRequest webRequest, bool availabilityCheckOff, bool officeGraphFlightAndTenantEnabled, Guid tenantId)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		Guid originalCorrelationId = ULS.CorrelationGet();
		bool officeGraphFlightEnabled = officeGraphFlightAndTenantEnabled;
		bool tenantOptedOut = !officeGraphFlightAndTenantEnabled;
		try
		{
			ULS.SendTraceTag(9052810u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailabilityCheck.GetUserAvailabilityandId start.");
			AadGraphQueryExecutor graphQueryExecutor;
			AadGraphUser user;
			if (availabilityCheckOff)
			{
				ULS.SendTraceTag(9052811u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailability.GetDelveAvailability IsDelveEnabled disabled. Returning 'Enabled' to all requests.");
				ULS.SendTraceTag(9052812u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailability.GetDelveAvailability IsDelveEnabled disabled. Trying to get AadGraphUser for userId.");
				graphQueryExecutor = new AadGraphQueryExecutor(new AadGraphHttpClient());
				user = await graphQueryExecutor.GetUserProfileAsync(webRequest).ConfigureAwait(continueOnCapturedContext: false);
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				if (user == null)
				{
					ULS.SendTraceTag(9052813u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailability.GetDelveAvailability IsDelveEnabled disabled. Attempt to obtain AadGraphUser failed.");
					throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledAadGraphQueryFailed, "Cannot retrieve user object.");
				}
				ULS.SendTraceTag(9052814u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailability.GetDelveAvailability IsDelveEnabled disabled. Obtained valid AadGraphUser object.");
				return new Tuple<bool, Guid>(item1: true, user.ObjectId);
			}
			graphQueryExecutor = new AadGraphQueryExecutor(new AadGraphHttpClient());
			user = await graphQueryExecutor.GetUserProfileAsync(webRequest).ConfigureAwait(continueOnCapturedContext: false);
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			if (user == null)
			{
				ULS.SendTraceTag(9052815u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailability.GetDelveAvailability User object from Azure is null.");
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledAadGraphQueryFailed, "Cannot retrieve user object.");
			}
			ServiceAvailability availability = AvailabilityCheck(user.AssignedLicenses, user.AssignedPlans, DelveSkuConstants.DelveEnabledSkus, DelveSkuConstants.SharePointServicePlans, officeGraphFlightEnabled, tenantOptedOut, isUserDisabled: false, tenantId);
			return new Tuple<bool, Guid>(availability == ServiceAvailability.Enabled, user.ObjectId);
		}
		catch (MiddleTierException ex)
		{
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			ULS.SendTraceTag(9052816u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailabilityCheck.GetUserAvailabilityandId MiddleTier functionality Failed. Exp:{0}", ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
			ULS.SendTraceTag(9052817u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailabilityCheck.GetUserAvailabilityandId Failed. Exp:{0}", ex2);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "User license availability check failed.");
		}
		finally
		{
			ULS.SendTraceTag(9052818u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "ODBDelveAvailabilityCheck.GetUserAvailabilityandId Ended. RunningTime: [{0}]", stopwatch.ElapsedMilliseconds);
		}
	}
}
