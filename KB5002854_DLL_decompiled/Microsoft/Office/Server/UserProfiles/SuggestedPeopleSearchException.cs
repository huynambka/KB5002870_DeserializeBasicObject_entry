using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
public class SuggestedPeopleSearchException : Exception
{
	public SuggestedPeopleSearchException()
	{
	}

	public SuggestedPeopleSearchException(string message)
	{
	}

	public SuggestedPeopleSearchException(string message, Exception inner)
	{
	}

	protected SuggestedPeopleSearchException(SerializationInfo info, StreamingContext context)
	{
	}
}
