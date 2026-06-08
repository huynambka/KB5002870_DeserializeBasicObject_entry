using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.Internal;

internal static class DocumentSetCommonConstants
{
	internal const string ControlsViewStateListItemIdKey = "DocSetID";

	internal const string ControlsViewStateListIdKey = "DocSetListID";

	internal const string DocSetPropertiesWebPartId = "idDocSetPropertiesWebPart";

	internal const string DocSetContentsWebPartId = "idDocSetContentsWebPart";

	internal const string MediaPlayerWebPartId = "idPageMediaPlayer";

	internal const string AdditionalContentsWebPartId = "idAdditionalContentsWebPart";

	internal const string VideoPlayerAndSocialWebPartZoneId = "WebPartZone_PlayerAndSocial";

	internal const string VideoRelatedWebPartZoneId = "WebPartZone_Related";

	internal const string VideoNewFormQueryParam = "NewVS";

	internal const string IsDialogQueryParameter = "IsDlg";

	internal const string DocsetItemUpdatedEventReceiver = "DocumentSet ItemUpdated";

	internal const string DocsetItemAddedEvenetReceiver = "DocumentSet ItemAdded";

	internal const string DocsetItemAddingEventReceiver = "DocumentSet ItemAdding";

	internal const string DocsetItemUpdatingEventReceiver = "DocumentSet ItemUpdating";

	internal static readonly Dictionary<SPContentTypeId, string> WelcomePageNames = new Dictionary<SPContentTypeId, string>
	{
		{
			DlcContentTypeIds.DocumentSet,
			"docsethomepage.aspx"
		},
		{
			DlcContentTypeIds.VideoSet,
			"videoplayerpage.aspx"
		}
	};
}
