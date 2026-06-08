namespace Microsoft.SharePoint;

internal class SharingSettingValidationResult
{
	internal bool Succeed { get; set; }

	internal SharingSettingType FailureSetting { get; set; }

	internal string FailureMessage { get; set; }

	public SharingSettingValidationResult()
	{
		Succeed = true;
		FailureSetting = SharingSettingType.None;
		FailureMessage = string.Empty;
	}
}
