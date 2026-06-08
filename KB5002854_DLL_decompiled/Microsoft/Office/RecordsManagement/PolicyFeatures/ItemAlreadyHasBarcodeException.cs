using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ItemAlreadyHasBarcodeException : Exception
{
	public ItemAlreadyHasBarcodeException()
	{
	}

	public ItemAlreadyHasBarcodeException(string message)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionBarcodeAlreadySet, message))
	{
	}

	public ItemAlreadyHasBarcodeException(string message, Exception inner)
		: base(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionBarcodeAlreadySet, message), inner)
	{
	}

	public ItemAlreadyHasBarcodeException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
