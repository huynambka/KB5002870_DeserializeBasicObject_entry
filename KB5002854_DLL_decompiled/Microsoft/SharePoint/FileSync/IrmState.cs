namespace Microsoft.SharePoint.FileSync;

internal class IrmState
{
	public bool Enabled { get; private set; }

	public bool Reject { get; private set; }

	public int DocumentAccessExpireDays { get; private set; }

	public int PolicyState { get; private set; }

	public IrmState(SPList list, SPEffectiveInformationRightsManagementSettings irmSettings)
	{
		Enabled = list.IrmEnabled;
		Reject = list.IrmReject;
		if (irmSettings.EnableDocumentAccessExpire)
		{
			DocumentAccessExpireDays = irmSettings.DocumentAccessExpireDays;
		}
		PolicyState = irmSettings.PolicySettingsVersion;
	}
}
