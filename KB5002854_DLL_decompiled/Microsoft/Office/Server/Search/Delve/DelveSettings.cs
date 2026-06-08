using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Search.Delve;

internal class DelveSettings
{
	[Flags]
	public enum Flag
	{
		FirstRunVideo = 1,
		FirstRunHomeBubbleSeen = 2,
		FirstRunSearchBoxBubbleSeen = 4,
		FirstRunMyWorkBubbleSeen = 8,
		FirstRunSharedWithMeBubbleSeen = 0x10,
		FirstRunPersonBubbleSeen = 0x20,
		PrivacyMessageDismissed = 0x40,
		FirstRunBoardAdded = 0x80,
		EmailDigestOptOut = 0x100,
		DelveAvailabilityNotFlighted = 0x200,
		DelveAvailabilityNoLicense = 0x400,
		DelveAvailabilityTenantOptedOut = 0x800,
		DelveAvailabilityUserOptedOut = 0x1000,
		FirstRunTagSectionSeen = 0x2000,
		IsMobileUser = 0x4000,
		HasDismissedMobileCardPromotion = 0x8000
	}

	private const string ULSPrefix = "DelveSettings::";

	public static void SaveFlags(UserProfile userProfile, int flags)
	{
		ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("DelveFlags");
		if (profileValueCollection != null)
		{
			profileValueCollection.Value = flags;
			userProfile.Commit();
		}
	}

	public static int GetFlags(UserProfile userProfile)
	{
		ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("DelveFlags");
		if (profileValueCollection != null && profileValueCollection.Value != null)
		{
			return (int)profileValueCollection.Value;
		}
		return 0;
	}

	public static void SetFlag(UserProfile userProfile, Flag flag, bool state)
	{
		if (userProfile != null)
		{
			ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("DelveFlags");
			if (profileValueCollection != null)
			{
				if (profileValueCollection.Value == null)
				{
					profileValueCollection.Value = 0;
				}
				ULS.SendTraceTag(7352730u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::Before: Flag {0}, value {1}", flag, profileValueCollection.Value);
				if (state)
				{
					profileValueCollection.Value = Convert.ToInt32(profileValueCollection.Value) | (int)flag;
				}
				else
				{
					profileValueCollection.Value = Convert.ToInt32(profileValueCollection.Value) & (int)(~flag);
				}
				userProfile.Commit();
				ULS.SendTraceTag(7352731u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::After: Flag {0}, value {1}", flag, profileValueCollection.Value);
			}
			else
			{
				ULS.SendTraceTag(7352732u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::Flag was null");
			}
		}
		else
		{
			ULS.SendTraceTag(7352733u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::User profile was null");
		}
	}

	public static bool GetFlag(UserProfile userProfile, Flag flag)
	{
		if (userProfile != null)
		{
			ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("DelveFlags");
			if (profileValueCollection != null)
			{
				if (profileValueCollection.Value == null)
				{
					ULS.SendTraceTag(7352734u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::Flag value is null for flag {0}", flag);
					profileValueCollection.Value = 0;
				}
				ULS.SendTraceTag(7352735u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::Flag {0}, value {1}", flag, profileValueCollection.Value);
				return ((uint)Convert.ToInt32(profileValueCollection.Value) & (uint)flag) == (uint)flag;
			}
			ULS.SendTraceTag(7352736u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::Flags was null");
		}
		else
		{
			ULS.SendTraceTag(7352737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DelveSettings::User profile was null");
		}
		return false;
	}

	public static void SavePulseMRUPeople(UserProfile userProfile, string pulseMRUPeople)
	{
		ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("PulseMRUPeople");
		if (profileValueCollection != null)
		{
			profileValueCollection.Value = pulseMRUPeople;
			userProfile.Commit();
		}
	}

	public static string GetPulseMRUPeople(UserProfile userProfile)
	{
		if (userProfile != null)
		{
			ProfileValueCollectionBase profileValueCollection = userProfile.GetProfileValueCollection("PulseMRUPeople");
			return (string)profileValueCollection.Value;
		}
		throw new ArgumentNullException("userProfile");
	}
}
