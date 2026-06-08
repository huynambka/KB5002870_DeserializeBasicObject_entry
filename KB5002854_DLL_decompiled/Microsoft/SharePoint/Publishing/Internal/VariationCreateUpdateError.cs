using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class VariationCreateUpdateError
{
	internal enum Type
	{
		NonVariationsException,
		SiteSpawnTargetVariationExists,
		SiteSpawnTargetSiteExists,
		SiteSpawnNotSourceSite,
		SiteSpawnRequestSameLabel,
		SiteSpawnNoVariantParentSite,
		SiteSpawnWelcomePageContentTypeMismatch,
		SiteSpawnFailActivateFeatures,
		SiteSpawnFailReuseNavigation,
		SiteSpawnJobFailedUnexpected,
		SiteSpawnTargetUnsupported,
		PageSpawnFailedCreateRelationship,
		PageSpawnRequestNotInSourceHierarchy,
		PageSpawnRequestSameLabel,
		PageSpawnTargetPageExists,
		PageSpawnTargetPageDeletedAndStopSpawn,
		PageSpawnNoTargetSite,
		PageSpawnFailedSendSuccessEmail,
		PageSpawnSourcePageOnHold,
		PageSpawnTargetPageOnHold,
		PageSpawnSourcePageIsRecord,
		PageSpawnTargetPageIsRecord,
		PageSpawnSourcePageIsCheckedOut,
		PageSpawnSourcePageIsUnpublished,
		PageSpawnSourcePageNotExists,
		PageSpawnTermMoveNamingConflict,
		PageSpawnTermPropagationNamingConflict,
		PageSpawnTermStoreOperationException,
		PageSpawnUnauthorizedAccess,
		PageSpawnUnknownException,
		PageSyncFailedGetTargetPage,
		PageSyncFailedToCheckinTarget,
		ListSpawnTargetListExists,
		ListSpawnTargetListNotFound,
		ListSpawnUnknownException,
		ListSpawnSourceNotFound,
		ListSpawnNoTargetSite,
		ListSpawnItemsCheckedOut,
		ListSpawnTargetListIncompatible,
		ItemSyncFailedGetTargetItem,
		ItemSyncUnknownException,
		ItemSpawnUnknownException,
		ItemSpawnFailedCreateRelationship
	}

	private struct ErrorToStringEntry
	{
		public string StringId;

		public bool has14Version;
	}

	private static readonly Dictionary<Type, ErrorToStringEntry> errorMap = new Dictionary<Type, ErrorToStringEntry>
	{
		{
			Type.SiteSpawnTargetVariationExists,
			new ErrorToStringEntry
			{
				StringId = "ErrorVariationNewSiteAlreadyExists",
				has14Version = true
			}
		},
		{
			Type.SiteSpawnTargetSiteExists,
			new ErrorToStringEntry
			{
				StringId = "ErrorVariationNewSiteAlreadyExists",
				has14Version = true
			}
		},
		{
			Type.SiteSpawnNoVariantParentSite,
			new ErrorToStringEntry
			{
				StringId = "ErrorVariationNewSiteParentNotDetermined",
				has14Version = true
			}
		},
		{
			Type.SiteSpawnFailActivateFeatures,
			new ErrorToStringEntry
			{
				StringId = "VariationFailedSiteActivateFeaturesText",
				has14Version = true
			}
		},
		{
			Type.SiteSpawnFailReuseNavigation,
			new ErrorToStringEntry
			{
				StringId = "ErrorTermSetReuseFailed15",
				has14Version = false
			}
		},
		{
			Type.SiteSpawnJobFailedUnexpected,
			new ErrorToStringEntry
			{
				StringId = "VariationsUnspecifiedSpawnCreateError15",
				has14Version = false
			}
		},
		{
			Type.SiteSpawnTargetUnsupported,
			new ErrorToStringEntry
			{
				StringId = "VariationsErrorUnsupportedSourceTemplate",
				has14Version = false
			}
		},
		{
			Type.PageSpawnFailedCreateRelationship,
			new ErrorToStringEntry
			{
				StringId = "VariationsErrorUnableToCreateRelationship15",
				has14Version = false
			}
		},
		{
			Type.PageSyncFailedGetTargetPage,
			new ErrorToStringEntry
			{
				StringId = "ErrorVariationsFailedGetTargetPage15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnTargetPageOnHold,
			new ErrorToStringEntry
			{
				StringId = "ErrorUpdateVariationPageTargetPageOnHold15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnTargetPageIsRecord,
			new ErrorToStringEntry
			{
				StringId = "ErrorUpdateVariationPageTargetPageIsRecord15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnRequestNotInSourceHierarchy,
			new ErrorToStringEntry
			{
				StringId = "ErrorCreateVariationPageNotSourceHierarchy15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnSourcePageIsCheckedOut,
			new ErrorToStringEntry
			{
				StringId = "ErrorCreateVariationPageSourcePageIsCheckedOut15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnSourcePageIsUnpublished,
			new ErrorToStringEntry
			{
				StringId = "ErrorCreateVariationPageSourcePageUnpublished15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnUnauthorizedAccess,
			new ErrorToStringEntry
			{
				StringId = "ErrorCreateVariationPageUnauthorizedAccess",
				has14Version = true
			}
		},
		{
			Type.PageSpawnSourcePageNotExists,
			new ErrorToStringEntry
			{
				StringId = "VariationFailedCreatePageSourcePageNotExist",
				has14Version = true
			}
		},
		{
			Type.PageSpawnUnknownException,
			new ErrorToStringEntry
			{
				StringId = "VariationsUnspecifiedPageCreateError15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnNoTargetSite,
			new ErrorToStringEntry
			{
				StringId = "VariationFailedPageCreationText",
				has14Version = true
			}
		},
		{
			Type.PageSpawnTargetPageExists,
			new ErrorToStringEntry
			{
				StringId = "ErrorVariationTargetPageExists",
				has14Version = true
			}
		},
		{
			Type.PageSpawnFailedSendSuccessEmail,
			new ErrorToStringEntry
			{
				StringId = "VariationFailedPageSendSuccessEmailText",
				has14Version = true
			}
		},
		{
			Type.PageSpawnSourcePageOnHold,
			new ErrorToStringEntry
			{
				StringId = "ErrorCreateVariationPageSourcePageOnHold15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnSourcePageIsRecord,
			new ErrorToStringEntry
			{
				StringId = "ErrorCreateVariationPageSourcePageIsRecord15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnRequestSameLabel,
			new ErrorToStringEntry
			{
				StringId = "ErrorCreateVariationPageSameLabel15",
				has14Version = false
			}
		},
		{
			Type.PageSyncFailedToCheckinTarget,
			new ErrorToStringEntry
			{
				StringId = "UpdateVariationsPagesCheckedOutError",
				has14Version = true
			}
		},
		{
			Type.PageSpawnTermMoveNamingConflict,
			new ErrorToStringEntry
			{
				StringId = "ErrorTermMoveNamingConflict15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnTermPropagationNamingConflict,
			new ErrorToStringEntry
			{
				StringId = "ErrorTermPropagationNamingConflict15",
				has14Version = false
			}
		},
		{
			Type.PageSpawnTermStoreOperationException,
			new ErrorToStringEntry
			{
				StringId = "ErrorTermStoreOperationException15",
				has14Version = false
			}
		},
		{
			Type.ListSpawnSourceNotFound,
			new ErrorToStringEntry
			{
				StringId = "VariationsSourceListNotFound15",
				has14Version = false
			}
		},
		{
			Type.ListSpawnNoTargetSite,
			new ErrorToStringEntry
			{
				StringId = "VariationsListTargetSiteNotFound15",
				has14Version = false
			}
		},
		{
			Type.ListSpawnUnknownException,
			new ErrorToStringEntry
			{
				StringId = "VariationsUnspecifiedListCreateError15",
				has14Version = false
			}
		},
		{
			Type.ListSpawnTargetListIncompatible,
			new ErrorToStringEntry
			{
				StringId = "VariationsTargetListIncompatibleError15",
				has14Version = false
			}
		},
		{
			Type.ItemSyncFailedGetTargetItem,
			new ErrorToStringEntry
			{
				StringId = "ItemSyncFailedGetTargetItem",
				has14Version = false
			}
		},
		{
			Type.ItemSyncUnknownException,
			new ErrorToStringEntry
			{
				StringId = "ItemSyncUnknownException",
				has14Version = false
			}
		},
		{
			Type.ItemSpawnUnknownException,
			new ErrorToStringEntry
			{
				StringId = "VariationsUnspecifiedItemSpawnError15",
				has14Version = false
			}
		},
		{
			Type.ItemSpawnFailedCreateRelationship,
			new ErrorToStringEntry
			{
				StringId = "VariationsErrorUnableToCreateItemRelationship15",
				has14Version = false
			}
		}
	};

	private Type errorType;

	private string errorMessage;

	internal Type ErrorType => errorType;

	internal string ErrorMessage
	{
		get
		{
			return errorMessage;
		}
		set
		{
			errorMessage = value;
		}
	}

	private static string getStringId(Type errorType, int siteCompatLevel)
	{
		string result = string.Empty;
		if (errorMap.ContainsKey(errorType))
		{
			ErrorToStringEntry errorToStringEntry = errorMap[errorType];
			result = ((!errorToStringEntry.has14Version) ? errorToStringEntry.StringId : ((siteCompatLevel >= 15) ? (errorToStringEntry.StringId + "15") : errorToStringEntry.StringId));
		}
		return result;
	}

	internal VariationCreateUpdateError(Type error, int siteCompatibilityLevel, params string[] parameters)
	{
		errorType = error;
		string stringId = getStringId(error, siteCompatibilityLevel);
		if (!string.IsNullOrEmpty(stringId))
		{
			errorMessage = Resources.GetFormattedString(stringId, parameters);
			return;
		}
		errorMessage = Resources.GetFormattedString("VariationsInternalError", error);
	}

	internal VariationCreateUpdateError(Type error)
	{
		errorType = error;
	}
}
