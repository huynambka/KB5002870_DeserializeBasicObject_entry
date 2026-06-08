using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[Serializable]
public class DocumentRoutingFeatureNotActiveException : SPException
{
	public DocumentRoutingFeatureNotActiveException()
		: base(PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRouting_ErrorMessage_RoutingNotEnabled, CultureInfo.InstalledUICulture))
	{
	}

	public DocumentRoutingFeatureNotActiveException(string message)
		: base(message)
	{
	}

	public DocumentRoutingFeatureNotActiveException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected DocumentRoutingFeatureNotActiveException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
