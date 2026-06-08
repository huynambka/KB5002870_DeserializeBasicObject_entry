namespace Microsoft.SharePoint;

internal class RegisterDirectiveData
{
	private string _tagPrefix;

	private RegisterDirectiveSuffix _registerDirectiveSuffix;

	public string TagPrefix => _tagPrefix;

	public RegisterDirectiveSuffix RegisterDirectiveSuffix => _registerDirectiveSuffix;

	public RegisterDirectiveData(string tagPrefix, RegisterDirectiveSuffix suffix)
	{
		_tagPrefix = tagPrefix;
		_registerDirectiveSuffix = suffix;
	}
}
