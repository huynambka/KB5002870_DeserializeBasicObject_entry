using System;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal static class DiscoveryFederationConstants
{
	public static readonly int LocalSharepointFederationType = 1;

	public static readonly int ExchangeFederationType = 6;

	public static readonly Guid LocalFederationId = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");

	public static readonly Guid EmptyExternalFederationId = Guid.Empty;

	public static readonly string ExchangeErrorInfo = "SearchServiceApplication::ExchangeAdapter--Error when calling Exchange API {0}. Error Code : {1}. Error Message {2}";

	public static readonly string ErrorNullResultFromExchange = "SearchServiceApplication::ExchangeAdapter--Error when calling Exchange API {0}. Result object is NULL";

	public static readonly string ErrorNoResultFromExchange = "SearchServiceApplication::ExchangeAdapter--Error when calling Exchange API {0}. No Result object returned";

	public static readonly string ErrorServiceRequestExceptionFromExchange = "SearchServiceApplication::ExchangeAdapter--ServiceRequestException when calling Exchange API {0}. ErrorMessage: {1}. StackTrace: {2}";

	public static readonly string TargetSmtpAddress = "TargetSmtpAddress";

	public static readonly string InitiatorEmail = "InitiatorEmail";

	public static readonly string InitiatorUpn = "InitiatorUpn";

	public static readonly string PrimarySmtpAddress = "PrimarySmtpAddress";

	public static readonly string IsMembershipGroup = "IsMembershipGroup";

	public static readonly string ExternalEndPointUrl = "ExternalEndPointUrl";

	public static readonly string TargetRealm = "TargetRealm";

	public static readonly string AutodiscoverDomain = "AutodiscoverDomain";
}
