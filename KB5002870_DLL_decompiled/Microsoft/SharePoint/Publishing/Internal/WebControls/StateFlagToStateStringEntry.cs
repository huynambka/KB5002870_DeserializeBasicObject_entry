using Microsoft.SharePoint.Publishing.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal struct StateFlagToStateStringEntry
{
	internal AuthoringStates stateFlag;

	internal string stateString;

	internal StateFlagToStateStringEntry(AuthoringStates flag, string s)
	{
		stateFlag = flag;
		stateString = s;
	}
}
