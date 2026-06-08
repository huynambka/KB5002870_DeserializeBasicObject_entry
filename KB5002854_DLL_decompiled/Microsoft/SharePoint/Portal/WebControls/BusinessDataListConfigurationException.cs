using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BusinessDataListConfigurationException : BusinessDataException
{
	public BusinessDataListConfigurationException()
	{
	}

	public BusinessDataListConfigurationException(string message)
		: base(message)
	{
	}

	public BusinessDataListConfigurationException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected BusinessDataListConfigurationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
