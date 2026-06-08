using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal interface IMergeable
{
	SWMListItemState ItemState { get; set; }

	DateTime ActionDateTime { get; }

	int SWMSourceFlag { get; set; }

	string GetCompositeKey();

	void GetMergableFieldValues(out Dictionary<string, string> mergableValueFields, out Dictionary<string, SharedWithMeViewListObject[]> mergableArrayFields);

	void MergeFields(IMergeable sourceItem);
}
