using System;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class ClientSideComponentException : Exception
{
	public enum ErrorType
	{
		InvalidContext = 1,
		InvalidComponentManifestList,
		ComponentIdNotFound,
		BuildIdNotFound,
		NoComponentId
	}

	public ErrorType Error { get; private set; }

	public ClientSideComponentException(ErrorType errorType, string message)
		: base(errorType.ToString() + " - " + message)
	{
		Error = errorType;
	}

	public ClientSideComponentException(ErrorType errorType)
		: base(errorType.ToString())
	{
		Error = errorType;
	}

	public ClientSideComponentException(ErrorType errorType, string message, Exception innerException)
		: base(errorType.ToString() + " - " + message, innerException)
	{
		Error = errorType;
	}
}
