using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class FormDigestPostCacheSubstitution : IDisposable
{
	private FormDigest helperControl;

	private bool disposed;

	public FormDigestPostCacheSubstitution(FormDigest controlToCopyFrom)
	{
		helperControl = new FormDigest(controlToCopyFrom, isForPostCacheSubstitution: true);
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

	public void Dispose()
	{
		if (!disposed)
		{
			if (helperControl != null)
			{
				helperControl.Dispose();
			}
			disposed = true;
		}
		GC.SuppressFinalize(this);
	}
}
