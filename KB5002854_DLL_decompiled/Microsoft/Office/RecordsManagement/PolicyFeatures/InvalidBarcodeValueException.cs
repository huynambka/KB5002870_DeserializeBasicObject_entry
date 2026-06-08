using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InvalidBarcodeValueException : Exception
{
	public InvalidBarcodeValueException()
	{
	}

	public InvalidBarcodeValueException(string message)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidBarcodeValue, message))
	{
	}

	public InvalidBarcodeValueException(string message, Exception inner)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidBarcodeValue, message), inner)
	{
	}

	public InvalidBarcodeValueException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
