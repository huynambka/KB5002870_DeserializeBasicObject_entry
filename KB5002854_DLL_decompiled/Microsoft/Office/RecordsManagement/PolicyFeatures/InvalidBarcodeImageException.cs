using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InvalidBarcodeImageException : Exception
{
	public InvalidBarcodeImageException()
	{
	}

	public InvalidBarcodeImageException(string message)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidBarcodeImage, message))
	{
	}

	public InvalidBarcodeImageException(string message, Exception inner)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidBarcodeImage, message), inner)
	{
	}

	public InvalidBarcodeImageException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
