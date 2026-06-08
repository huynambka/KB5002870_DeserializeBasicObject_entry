using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal class OfficeGraphStatusSharePointOm : IOfficeGraphTenantUserStatusInfo
{
	private const string GraphEnabledName = "GraphEnabled";

	public bool IsOfficeGraphFlightEnabled()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-DelveEnabled-OfficeGraphFlightStatus", TaggingUtilities.ReserveTag(7444551u), TaggingUtilities.ReserveTag(7444552u), TaggingUtilities.ReserveTag(7444553u), (SPLogType)0);
		if (SPContext.Current == null)
		{
			MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "Unable to obtain current SPContext.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444554u), ex);
			throw ex;
		}
		bool result = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GraphQueryEnabled);
		sPReliabilityMonitor.Success();
		return result;
	}

	public bool IsOfficeGraphOptedOutByTenantAdmin()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-DelveEnabled-TenantOptOutStatus", TaggingUtilities.ReserveTag(7444555u), TaggingUtilities.ReserveTag(7444556u), TaggingUtilities.ReserveTag(7444557u), (SPLogType)0);
		if (SPContext.Current == null)
		{
			MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledTenantStoreError, "Unable to obtain current SPContext.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444558u), ex);
			throw ex;
		}
		if (SPContext.Current.SiteSubscription == null)
		{
			MiddleTierInternalServerErrorException ex2 = new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledTenantStoreError, "Unable to obtain SiteSubscription.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444559u), ex2);
			throw ex2;
		}
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPContext.Current.SiteSubscription);
		if (settings == null)
		{
			MiddleTierInternalServerErrorException ex3 = new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledTenantStoreError, "Unable to obtain SPSiteSubscriptionSettings to read property status.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444560u), ex3);
			throw ex3;
		}
		bool flag = default(bool);
		if (!settings.TryGetProperty("GraphEnabled", ref flag))
		{
			flag = true;
		}
		sPReliabilityMonitor.Success();
		return !flag;
	}

	public bool IsOfficeGraphDisabledInUserSettings()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-DelveEnabled-UserOptOutStatus", TaggingUtilities.ReserveTag(7444561u), TaggingUtilities.ReserveTag(7444562u), TaggingUtilities.ReserveTag(7444563u), (SPLogType)0);
		SPServiceContext current = SPServiceContext.Current;
		if ((SPServiceContext)null == current)
		{
			MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledUpaError, "Unable to obtain SPServiceContext.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444564u), ex);
			throw ex;
		}
		UserProfile userProfile = ProfileLoader.GetProfileLoader(current).GetUserProfile();
		if (userProfile == null)
		{
			MiddleTierInternalServerErrorException ex2 = new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledUpaError, "Cannot load current user profile.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7444565u), ex2);
			throw ex2;
		}
		ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("OfficeGraphEnabled");
		sPReliabilityMonitor.Success();
		if (profileValueCollection != null && profileValueCollection.Count > 0 && profileValueCollection[0] != null)
		{
			return !(bool)profileValueCollection[0];
		}
		return false;
	}
}
