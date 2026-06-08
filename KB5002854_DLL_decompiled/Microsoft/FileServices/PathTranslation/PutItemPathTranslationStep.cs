using System;

namespace Microsoft.FileServices.PathTranslation;

internal class PutItemPathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		if (state.HttpMethod == "PUT" && object.ReferenceEquals(PathTranslationStep.FindSegments(state.Segments.Last, PathTranslationStep.Match_IsContent), state.Segments.Last))
		{
			state.Segments.Last.Value = "uploadContent";
			state.HttpMethod = "POST";
			state.Headers.Add("X-AllowPostToNewItem", "true");
		}
	}
}
