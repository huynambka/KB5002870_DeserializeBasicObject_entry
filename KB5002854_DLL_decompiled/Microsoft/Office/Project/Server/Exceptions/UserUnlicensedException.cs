using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.Server.Exceptions;

[Serializable]
internal class UserUnlicensedException : WebPartPageUserException
{
	public UserUnlicensedException()
		: base("The current user is not licensed for Project.")
	{
	}

	public UserUnlicensedException(string message)
		: base(message)
	{
	}

	public UserUnlicensedException(string message, Exception ex)
		: base(message, ex)
	{
	}

	protected UserUnlicensedException(SerializationInfo serInfo, StreamingContext strmCtx)
		: base(serInfo, strmCtx)
	{
	}
}
