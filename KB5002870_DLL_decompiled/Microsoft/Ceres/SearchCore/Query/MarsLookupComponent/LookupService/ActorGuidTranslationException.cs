using System;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

[Serializable]
public class ActorGuidTranslationException : Exception
{
	public ActorGuidTranslationException()
	{
	}

	public ActorGuidTranslationException(string message)
		: base(message)
	{
	}
}
