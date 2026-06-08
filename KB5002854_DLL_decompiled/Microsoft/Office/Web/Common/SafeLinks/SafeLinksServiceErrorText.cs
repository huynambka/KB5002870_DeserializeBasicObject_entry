namespace Microsoft.Office.Web.Common.SafeLinks;

public static class SafeLinksServiceErrorText
{
	public static string GenericErrorText = "SafeLinks service request failed.";

	public static string UnableToCreateHttpRequestErrorText = "Unable to create Http request to SafeLinks service.";

	public static string EmptyResponseErrorText = "Empty response received from the SafeLinks service.";

	public const string WebAffinitizedUrlMissingErrorText = "WebAffinitizedUrl value is missing from the response.";

	public const string GetPolicyDeserializationFailedErrorText = "Unable to deserialize response into a SafeLinksGetPolicyResponse object.";
}
