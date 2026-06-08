using System;

namespace Microsoft.FileServices.PathTranslation;

internal class AddMePathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (state.MeExisted)
		{
			state.Segments.AddFirst("me");
		}
	}
}
