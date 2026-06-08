using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.DocumentManagement;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class InvalidDocumentIdProviderException : Exception
{
	public InvalidDocumentIdProviderException()
	{
	}

	public InvalidDocumentIdProviderException(string message)
		: base(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocId_ProviderExceptionString, CultureInfo.CurrentUICulture) + message)
	{
	}

	protected InvalidDocumentIdProviderException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
