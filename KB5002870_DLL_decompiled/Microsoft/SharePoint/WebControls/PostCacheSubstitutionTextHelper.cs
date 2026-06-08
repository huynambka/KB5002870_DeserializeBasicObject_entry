using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class PostCacheSubstitutionTextHelper : IDisposable
{
	private PostCacheSubstitutionText helperControl;

	private bool disposed;

	public PostCacheSubstitutionTextHelper(PostCacheSubstitutionText controlToCopyFrom)
	{
		helperControl = new PostCacheSubstitutionText(controlToCopyFrom, PostCacheSubstitutionText.IsUsedForPostCacheSubstitution);
	}

	internal void RenderAndRegisterSubstitutionCallbackHandler(HttpContext context)
	{
		HttpResponseSubstitutionCallback callback = SubstitutionCallbackHandler;
		context.Response.WriteSubstitution(callback);
	}

	internal string SubstitutionCallbackHandler(HttpContext context)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = SPUtility.CreateHtmlTextWriter(context, stringWriter);
		helperControl.RenderControl(htmlTextWriter);
		string result = stringWriter.ToString();
		htmlTextWriter.Close();
		htmlTextWriter = null;
		stringWriter.Close();
		stringWriter = null;
		return result;
	}

	private void Dispose(bool disposing)
	{
		if (!disposed && disposing)
		{
			if (helperControl != null)
			{
				helperControl.Dispose();
			}
			disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
