namespace Microsoft.Office.Web.Common;

public class BadCanaryConfigurationException : OfficeServiceException
{
	public BadCanaryConfigurationException()
	{
	}

	public BadCanaryConfigurationException(string message)
		: base(message)
	{
	}
}
