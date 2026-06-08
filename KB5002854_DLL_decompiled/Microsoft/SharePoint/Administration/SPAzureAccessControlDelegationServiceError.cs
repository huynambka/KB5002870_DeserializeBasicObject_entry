namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlDelegationServiceError
{
	private string m_Error;

	private string m_ErrorDescription;

	public string Error
	{
		get
		{
			return m_Error;
		}
		set
		{
			m_Error = value;
		}
	}

	public string Error_Description
	{
		get
		{
			return m_ErrorDescription;
		}
		set
		{
			m_ErrorDescription = value;
		}
	}
}
