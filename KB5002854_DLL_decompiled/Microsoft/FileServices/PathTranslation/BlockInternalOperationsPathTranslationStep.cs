using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.PathTranslation;

internal class BlockInternalOperationsPathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (object.ReferenceEquals(state.Segments.First, PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_IsInternal)))
		{
			throw new ApiBlockedException("Cannot invoke internal operations");
		}
	}
}
