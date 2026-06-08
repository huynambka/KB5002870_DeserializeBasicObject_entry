using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InvalidBarcodeGeneratorException : Exception
{
	public InvalidBarcodeGeneratorException()
	{
	}

	public InvalidBarcodeGeneratorException(string message)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidBarcodeGenerator, message))
	{
	}

	public InvalidBarcodeGeneratorException(string message, Exception inner)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionInvalidBarcodeGenerator, message), inner)
	{
	}

	public InvalidBarcodeGeneratorException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
