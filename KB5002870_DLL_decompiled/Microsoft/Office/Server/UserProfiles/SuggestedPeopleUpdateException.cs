using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
public class SuggestedPeopleUpdateException : Exception
{
	public SuggestedPeopleUpdateException()
	{
	}

	public SuggestedPeopleUpdateException(string message)
	{
	}

	public SuggestedPeopleUpdateException(string message, Exception inner)
	{
	}

	protected SuggestedPeopleUpdateException(SerializationInfo info, StreamingContext context)
	{
	}
}
