using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.PathTranslation;

internal class AdjustQueryStringParametersTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		AdjustQueryStringParameters(state, "q", "token");
	}

	private static void AdjustQueryStringParameters(PathTranslatorState state, params string[] queryParameters)
	{
		foreach (string name in queryParameters)
		{
			string text = state.QueryString[name];
			if (!string.IsNullOrEmpty(text) && !text.StartsWith("'", StringComparison.OrdinalIgnoreCase) && !text.EndsWith("'", StringComparison.OrdinalIgnoreCase))
			{
				state.QueryString[name] = ODataUtility.EncodeLiteral(text);
			}
		}
	}
}
