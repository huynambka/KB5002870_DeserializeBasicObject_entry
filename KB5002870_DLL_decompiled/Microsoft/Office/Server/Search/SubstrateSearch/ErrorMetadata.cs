using Cil;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class ErrorMetadata
{
	private const string UnspecifiedDetailedCode = "Unspecified";

	internal string ErrorCode { get; private set; }

	internal string DetailedErrorCode { get; private set; }

	internal QosErrorType ErrorType { get; private set; }

	internal ErrorMetadata(QosErrorType errorType, string errorCode, string detailedErrorCode = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ErrorCode = errorCode;
		ErrorType = errorType;
		if (string.IsNullOrEmpty(detailedErrorCode))
		{
			DetailedErrorCode = "Unspecified";
		}
		else
		{
			DetailedErrorCode = detailedErrorCode;
		}
	}
}
