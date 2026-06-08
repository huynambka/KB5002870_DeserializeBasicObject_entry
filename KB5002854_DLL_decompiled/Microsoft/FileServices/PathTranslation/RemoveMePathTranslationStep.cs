using System;

namespace Microsoft.FileServices.PathTranslation;

internal class RemoveMePathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (object.ReferenceEquals(PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_IsMe, PathTranslationStep.Match_IsDrive), state.Segments.First) || object.ReferenceEquals(PathTranslationStep.FindSegments(state.Segments.First, PathTranslationStep.Match_IsMe, PathTranslationStep.Match_IsDrives), state.Segments.First))
		{
			state.MeExisted = true;
			state.Segments.RemoveFirst();
		}
	}
}
