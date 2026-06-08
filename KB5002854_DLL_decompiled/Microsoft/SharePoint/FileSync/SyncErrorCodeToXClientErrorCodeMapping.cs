using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class SyncErrorCodeToXClientErrorCodeMapping
{
	private static Dictionary<int, string> mappingDictionary = new Dictionary<int, string>
	{
		{
			3018,
			SyncConstants.XClientErrorCodes.LibraryUnsupportedIRM.ToString()
		},
		{
			3019,
			SyncConstants.XClientErrorCodes.LibraryUnsupportedColumnValid.ToString()
		},
		{
			3020,
			SyncConstants.XClientErrorCodes.LibraryUnsupportedCheckout.ToString()
		},
		{
			3030,
			SyncConstants.XClientErrorCodes.DisableSync.ToString()
		},
		{
			3031,
			SyncConstants.XClientErrorCodes.MachineIsNotAllowedToSync.ToString()
		},
		{
			3032,
			SyncConstants.XClientErrorCodes.LibraryUnsupportedModeration.ToString()
		},
		{
			3034,
			SyncConstants.XClientErrorCodes.ParserNotSupported.ToString()
		},
		{
			3035,
			SyncConstants.XClientErrorCodes.UserNotSupported.ToString()
		},
		{
			3036,
			SyncConstants.XClientErrorCodes.SubscriptionCountExceeded.ToString()
		},
		{
			3038,
			SyncConstants.XClientErrorCodes.InvalidPerms.ToString()
		},
		{
			3040,
			SyncConstants.XClientErrorCodes.LibraryUnsupportedDraftItemSecurity.ToString()
		},
		{
			3041,
			SyncConstants.XClientErrorCodes.LibraryUnsupportedItemLevelPermissions.ToString()
		},
		{
			4023,
			SyncConstants.XClientErrorCodes.ScopeDoesNotExist.ToString()
		},
		{
			3044,
			SyncConstants.XClientErrorCodes.CannotSendNotification.ToString()
		},
		{
			3045,
			SyncConstants.XClientErrorCodes.WebPushNotSupported.ToString()
		}
	};

	public static string GetXClientErrorCode(int syncErrorCode)
	{
		string result = string.Empty;
		if (mappingDictionary.ContainsKey(syncErrorCode))
		{
			result = mappingDictionary[syncErrorCode];
		}
		return result;
	}
}
