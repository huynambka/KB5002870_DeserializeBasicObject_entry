namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class CallTrackingAlertHandler : IAlertUpdateHandler
{
	public bool PostUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
	{
		return true;
	}

	public bool PreUpdate(SPAlert a, SPWeb web, bool newAlert, string properties)
	{
		a.Filter = "<Query><Eq><FieldRef Name=\"Confidential/New\" /><Value type=\"Boolean\">0</Value></Eq></Query>";
		return true;
	}
}
