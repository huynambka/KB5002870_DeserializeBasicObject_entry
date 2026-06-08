namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlCreateOrUpdateDelegationResponse
{
	private string m_Code;

	public string Code
	{
		get
		{
			return m_Code;
		}
		set
		{
			m_Code = value;
		}
	}
}
