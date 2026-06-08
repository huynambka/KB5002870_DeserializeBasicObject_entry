using System;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices.PathTranslation;

internal class Force303PathTranslationStep : PathTranslationStep
{
	public override void Translate(PathTranslatorState state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		string b = state.QueryString["force303"];
		if (string.Equals("1", b, StringComparison.Ordinal))
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.Request != null)
			{
				state.QueryString.Remove("force303");
				string uri = SPUrlUtility.CombineUrl(current.Request.Url.GetLeftPart(UriPartial.Authority), current.Request.RawUrl);
				UriBuilder uriBuilder = new UriBuilder(uri);
				uriBuilder.Query = state.QueryString.ToString();
				state.Segments.Clear();
				state.Segments.AddFirst("internal/force303(" + ODataUtility.EncodeLiteral(uriBuilder.ToString()) + ")");
			}
		}
	}
}
