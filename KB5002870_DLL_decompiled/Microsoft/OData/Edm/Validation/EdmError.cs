using System;
using System.Globalization;

namespace Microsoft.OData.Edm.Validation;

public class EdmError
{
	public EdmLocation ErrorLocation { get; private set; }

	public EdmErrorCode ErrorCode { get; private set; }

	public string ErrorMessage { get; private set; }

	public EdmError(EdmLocation errorLocation, EdmErrorCode errorCode, string errorMessage)
	{
		ErrorLocation = errorLocation;
		ErrorCode = errorCode;
		ErrorMessage = errorMessage;
	}

	public override string ToString()
	{
		if (ErrorLocation != null && !(ErrorLocation is ObjectLocation))
		{
			return Convert.ToString(ErrorCode, CultureInfo.InvariantCulture) + " : " + ErrorMessage + " : " + ErrorLocation.ToString();
		}
		return Convert.ToString(ErrorCode, CultureInfo.InvariantCulture) + " : " + ErrorMessage;
	}
}
