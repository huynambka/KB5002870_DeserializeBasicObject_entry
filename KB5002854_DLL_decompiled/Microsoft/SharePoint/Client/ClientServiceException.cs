using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
public class ClientServiceException : Exception
{
	public ErrorInformation ErrorInformation { get; set; }

	public ClientServiceException()
	{
	}

	public ClientServiceException(string message)
		: base(message)
	{
	}

	public ClientServiceException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ClientServiceException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
		ErrorInformation = (ErrorInformation)si.GetValue("ErrorInformation", typeof(ErrorInformation));
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("ErrorInformation", ErrorInformation, typeof(ErrorInformation));
	}
}
