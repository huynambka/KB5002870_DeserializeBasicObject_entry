namespace Microsoft.OData;

public static class ODataMessageExtensions
{
	public static ODataVersion GetODataVersion(this IODataResponseMessage message, ODataVersion defaultVersion)
	{
		ODataMessage message2 = new ODataResponseMessage(message, writing: false, enableMessageStreamDisposal: false, long.MaxValue);
		return ODataUtilsInternal.GetODataVersion(message2, defaultVersion);
	}

	public static ODataVersion GetODataVersion(this IODataRequestMessage message, ODataVersion defaultVersion)
	{
		ODataMessage message2 = new ODataRequestMessage(message, writing: false, enableMessageStreamDisposal: false, long.MaxValue);
		return ODataUtilsInternal.GetODataVersion(message2, defaultVersion);
	}

	public static ODataPreferenceHeader PreferHeader(this IODataRequestMessage requestMessage)
	{
		ExceptionUtils.CheckArgumentNotNull(requestMessage, "requestMessage");
		return new ODataPreferenceHeader(requestMessage);
	}

	public static ODataPreferenceHeader PreferenceAppliedHeader(this IODataResponseMessage responseMessage)
	{
		ExceptionUtils.CheckArgumentNotNull(responseMessage, "responseMessage");
		return new ODataPreferenceHeader(responseMessage);
	}
}
