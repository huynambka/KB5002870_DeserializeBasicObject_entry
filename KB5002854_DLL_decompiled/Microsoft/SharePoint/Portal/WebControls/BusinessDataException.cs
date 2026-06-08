using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BusinessDataException : Exception
{
	public BusinessDataException()
	{
	}

	public BusinessDataException(string message)
		: base(message)
	{
	}

	public BusinessDataException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected BusinessDataException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
