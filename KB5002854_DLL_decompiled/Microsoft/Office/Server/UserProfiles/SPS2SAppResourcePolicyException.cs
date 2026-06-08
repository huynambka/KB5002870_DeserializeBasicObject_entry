using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
public class SPS2SAppResourcePolicyException : SPException
{
	public SPS2SAppResourcePolicyException()
	{
	}

	protected SPS2SAppResourcePolicyException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public SPS2SAppResourcePolicyException(string errorMessage)
	{
	}

	public SPS2SAppResourcePolicyException(string errorMessage, Exception innerEx)
	{
	}
}
