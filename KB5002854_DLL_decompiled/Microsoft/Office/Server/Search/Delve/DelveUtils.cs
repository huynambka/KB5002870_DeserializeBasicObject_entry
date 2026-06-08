using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Delve;

internal static class DelveUtils
{
	internal const int AvailabilityServiceErrorCode = -1;

	internal static Guid TenantId { get; set; }

	internal static bool IsValidEmail(string address)
	{
		if (string.IsNullOrEmpty(address))
		{
			return false;
		}
		MailAddress mailAddress = null;
		try
		{
			mailAddress = new MailAddress(address);
		}
		catch (FormatException)
		{
		}
		return mailAddress != null;
	}

	internal static UserProfileStatus TryLoadCurrentUserProfile(out UserProfile userProfile)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveUtils-TryLoadCurrentUserProfile", TaggingUtilities.ReserveTag(8261717u), TaggingUtilities.ReserveTag(8261718u), TaggingUtilities.ReserveTag(8261719u), (SPLogType)0);
		userProfile = null;
		try
		{
			userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		catch (UserNotFoundException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8261720u), ex);
			return UserProfileStatus.UserNotFound;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8261721u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Unable to load user profile for current user: {0}", ex2.GetType());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261722u), ex2);
			return UserProfileStatus.UnexpectedFailure;
		}
		sPReliabilityMonitor.Success();
		return UserProfileStatus.Success;
	}

	internal static bool TryGetAadObjectId(UserProfile userProfile, out Guid aadObjectId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveUtils-TryGetAadObjectId", TaggingUtilities.ReserveTag(8738766u), TaggingUtilities.ReserveTag(8738767u), TaggingUtilities.ReserveTag(8738768u), (SPLogType)0);
		ProfileValueCollectionBase profileValueCollectionBase = null;
		try
		{
			profileValueCollectionBase = userProfile.GetProfileValueCollection("msOnline-ObjectId");
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17609805u), $"Exception while getting MSOnlineObjectId value from current user profile: {ex}");
			ULS.SendTraceTag(8738769u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Exception while getting MSOnlineObjectId value from current user profile: {0}", ex.GetType());
		}
		aadObjectId = Guid.Empty;
		if (profileValueCollectionBase != null && profileValueCollectionBase.Count > 0 && profileValueCollectionBase[0] != null)
		{
			aadObjectId = (Guid)profileValueCollectionBase[0];
		}
		else
		{
			ULS.SendTraceTag(8738770u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "No value of MSOnlineObjectId in current user profile.");
		}
		if (!aadObjectId.Equals(Guid.Empty))
		{
			sPReliabilityMonitor.Success();
			return true;
		}
		sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17609806u), "MSOnlineObjectId property is an empty guid");
		return false;
	}

	internal static Guid GetDelveUserCrossPlatformId(Guid aadObjectId)
	{
		if (Guid.Empty.Equals(aadObjectId))
		{
			return Guid.Empty;
		}
		using SHA256 sHA = SHA256.Create();
		byte[] value = sHA.ComputeHash(Encoding.UTF8.GetBytes(aadObjectId.ToString()));
		byte[] bytes = BitConverter.GetBytes(BitConverter.ToInt64(value, 0) ^ BitConverter.ToInt64(value, 16));
		byte[] bytes2 = BitConverter.GetBytes(BitConverter.ToInt64(value, 8) ^ BitConverter.ToInt64(value, 24));
		Array.Reverse(bytes, 0, 4);
		Array.Reverse(bytes, 4, 2);
		Array.Reverse(bytes, 6, 2);
		byte[] array = new byte[16];
		Array.Copy(bytes, 0, array, 0, 8);
		Array.Copy(bytes2, 0, array, 8, 8);
		return new Guid(array);
	}

	internal static string GetUserName()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveUtils-GetUserName", TaggingUtilities.ReserveTag(8261723u), TaggingUtilities.ReserveTag(8261724u), TaggingUtilities.ReserveTag(8261725u), (SPLogType)0);
		string text = string.Empty;
		try
		{
			text = SPContext.Current.Web.CurrentUser.Email;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveUserNameFromProfile))
			{
				text = UserProfile.GetUserName(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName);
			}
			else
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
				{
					text = local.DecodeClaim(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName).Value;
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8746322u), "DelveUtils-GetUserName : ClaimProviderManager is null");
				}
			}
			if (!IsValidEmail(text))
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8746323u), "DelveUtils-GetUserName : Username is not in vaild email format");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261726u), ex);
			return text;
		}
		sPReliabilityMonitor.Success();
		return text;
	}

	internal static async Task<int> QueryForServiceAvailabilityAsync(MiddleTierApi middleTierApi, CancellationToken cancellationToken)
	{
		int serviceAvailability;
		using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveMeAspx-QueryForServiceAvailabilityAsync", TaggingUtilities.ReserveTag(8261727u), TaggingUtilities.ReserveTag(8261728u), TaggingUtilities.ReserveTag(8261729u), (SPLogType)0))
		{
			Guid mainThreadCorrelationId = ULS.CorrelationGet();
			if (middleTierApi == null)
			{
				ULS.SendTraceTag(8261730u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryForServiceAvailabilityAsync: Failed to check Delve ServiceAvailability. MiddleTierApi was null.");
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261731u), "QueryForServiceAvailabilityAsync: Failed to check Delve ServiceAvailability. MiddleTierApi was null.");
				return -1;
			}
			try
			{
				UserServiceAvailability apiResult = null;
				try
				{
					apiResult = await middleTierApi.GetDelveAvailabilityStatus(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					ULS.CorrelationCloseExistingAndStartNew(mainThreadCorrelationId);
				}
				if (apiResult == null)
				{
					ULS.SendTraceTag(8261760u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "UserServiceAvailability from IsDelveEnabled is null");
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261761u), "UserServiceAvailability from IsDelveEnabled is null");
					return -1;
				}
				serviceAvailability = apiResult.Status;
				ULS.SendTraceTag(8261762u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Received UserServiceAvailability from IsDelveEnabled");
			}
			catch (OperationCanceledException ex)
			{
				ULS.SendTraceTag(17044770u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryForServiceAvailabilityAsync: Aborted. Exp: [{0}]", ex.GetType());
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(17044771u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8261763u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "QueryForServiceAvailabilityAsync: {0}", ex2.GetType());
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261764u), ex2);
				return -1;
			}
			monitor.Success();
		}
		return serviceAvailability;
	}

	internal static async Task<IDictionary<AvailabilityCheckedFeature, int>> QueryForFeatureAvailabilityAsync(MiddleTierApi middleTierApi, CancellationToken cancellationToken)
	{
		IDictionary<AvailabilityCheckedFeature, int> result = null;
		using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveMeAspx-QueryForFeatureAvailabilityAsync", TaggingUtilities.ReserveTag(17117666u), TaggingUtilities.ReserveTag(17117667u), TaggingUtilities.ReserveTag(17117696u), (SPLogType)0))
		{
			Guid mainThreadCorrelationId = ULS.CorrelationGet();
			if (middleTierApi == null)
			{
				ULS.SendTraceTag(17117697u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "QueryForFeatureAvailabilityAsync: Failed to check feature service availability. MiddleTierApi was null.");
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17117698u), "QueryForFeatureAvailabilityAsync: Failed to check feature service availability. MiddleTierApi was null.");
				return GetFeatureAvailabilityErrorCodes();
			}
			try
			{
				FeatureAvailability featureAvailabilityResult = null;
				try
				{
					featureAvailabilityResult = await middleTierApi.GetFeatureAvailabilityStatuses(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					ULS.CorrelationCloseExistingAndStartNew(mainThreadCorrelationId);
				}
				if (featureAvailabilityResult == null)
				{
					ULS.SendTraceTag(17117699u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "FeatureAvailability from FeatureAvailabilityCheck is null");
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17117700u), "FeatureAvailability from FeatureAvailabilityCheck is null");
					return GetFeatureAvailabilityErrorCodes();
				}
				result = featureAvailabilityResult.Features.ToDictionary((KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> i) => i.Key, (KeyValuePair<AvailabilityCheckedFeature, ServiceAvailability> i) => (int)i.Value);
				ULS.SendTraceTag(17117701u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Received FeatureAvailability from FeatureAvailabilityCheck");
			}
			catch (OperationCanceledException ex)
			{
				ULS.SendTraceTag(17117702u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "QueryForFeatureAvailabilityAsync: Aborted. Exp: [{0}]", ex.GetType());
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(17117703u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17117704u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "QueryForFeatureAvailabilityAsync: Failed. Exp:[{0}]", ex2.GetType());
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17117705u), ex2);
				return GetFeatureAvailabilityErrorCodes();
			}
			monitor.Success();
		}
		return result;
	}

	internal static HttpWebRequest PrefetchServiceAvailability(out bool availabilityCheckOff, out bool officeGraphFlightAndTenantEnabled)
	{
		HttpWebRequest httpWebRequest = null;
		availabilityCheckOff = false;
		officeGraphFlightAndTenantEnabled = true;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveMeAspx-PrefetchServiceAvailability", TaggingUtilities.ReserveTag(8777827u), TaggingUtilities.ReserveTag(8777856u), TaggingUtilities.ReserveTag(8777857u), (SPLogType)0);
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			if (current != (SPServiceContext)null)
			{
				TenantId = current.SiteSubscriptionId.Id;
			}
			ODBDelveAvailabilityCheck oDBDelveAvailabilityCheck = new ODBDelveAvailabilityCheck();
			httpWebRequest = oDBDelveAvailabilityCheck.PreFetchServiceTenantUserStateAndWebRequest(out availabilityCheckOff, out officeGraphFlightAndTenantEnabled);
			if (httpWebRequest == null)
			{
				ULS.SendTraceTag(8777858u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Result from PrefetchServiceAvailability is null");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8777859u), "Result from PrefetchServiceAvailability is null");
				return null;
			}
			ULS.SendTraceTag(8777860u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Received result from PrefetchServiceAvailability");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8777861u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PrefetchServiceAvailability: {0}", ex.GetType());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8777862u), ex);
			return null;
		}
		sPReliabilityMonitor.Success();
		return httpWebRequest;
	}

	internal static async Task<Tuple<bool, Guid>> FetchServiceAvailabilityAsync(HttpWebRequest aadHttpWebRequest, bool availabilityCheckOff, bool officeGraphFlightAndTenantEnabled)
	{
		Tuple<bool, Guid> apiResult;
		using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveUtils-FetchServiceAvailabilityAsync", TaggingUtilities.ReserveTag(8777863u), TaggingUtilities.ReserveTag(8777864u), TaggingUtilities.ReserveTag(8777865u), (SPLogType)0))
		{
			Guid mainThreadCorrelationId = ULS.CorrelationGet();
			try
			{
				int num = default(int);
				_ = num;
				_ = 0;
				try
				{
					ODBDelveAvailabilityCheck availabilityCheck = new ODBDelveAvailabilityCheck();
					apiResult = await availabilityCheck.GetUserAvailabilityAndId(aadHttpWebRequest, availabilityCheckOff, officeGraphFlightAndTenantEnabled, TenantId);
					ULS.SendTraceTag(8777866u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Received result from ODBDelveAvailabilityCheck.GetUserAvailabilityandId");
					monitor.Success();
				}
				catch (Exception ex)
				{
					ULS.CorrelationCloseExistingAndStartNew(mainThreadCorrelationId);
					ULS.SendTraceTag(8777867u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "FetchServiceAvailabilityAsync failed. Exp: {0}", ex.GetType());
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8777868u), ex);
					return new Tuple<bool, Guid>(item1: false, Guid.Empty);
				}
			}
			finally
			{
				ULS.CorrelationCloseExistingAndStartNew(mainThreadCorrelationId);
			}
		}
		return apiResult;
	}

	internal static void SetULSCorrelationId(Guid correlationId)
	{
		Guid guid = ULS.CorrelationGet();
		if (guid != correlationId)
		{
			ULS.CorrelationStart(correlationId);
		}
	}

	internal static IDictionary<AvailabilityCheckedFeature, int> GetFeatureAvailabilityErrorCodes()
	{
		Dictionary<AvailabilityCheckedFeature, int> dictionary = new Dictionary<AvailabilityCheckedFeature, int>();
		dictionary.Add(AvailabilityCheckedFeature.Delve, -1);
		dictionary.Add(AvailabilityCheckedFeature.Weve, -1);
		return dictionary;
	}
}
