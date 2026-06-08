using System;
using Microsoft.FileServices.Exceptions;

namespace Microsoft.FileServices.PathTranslation;

internal class BlockODataValueOptionPathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (object.ReferenceEquals(state.Segments.Last, PathTranslationStep.FindSegmentsInReverse(state.Segments.Last, PathTranslationStep.Match_IsODataValueOption)))
		{
			throw new InvalidRequestFileServiceException(null, exposeMessageToClient: false, isExpected: true, new Exception("ODataOption $value is not supported"));
		}
	}
}
