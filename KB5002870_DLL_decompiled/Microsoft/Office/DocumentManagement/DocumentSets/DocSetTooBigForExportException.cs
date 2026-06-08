using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.DocumentManagement.DocumentSets;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocSetTooBigForExportException : Exception
{
	public DocSetTooBigForExportException()
	{
	}

	public DocSetTooBigForExportException(string message)
		: base(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetException_Export_TooBig, CultureInfo.CurrentUICulture) + message)
	{
	}

	protected DocSetTooBigForExportException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}
}
