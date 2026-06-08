using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022F8 RID: 8952
	internal class PostCacheSubstitutionTextHelper : IDisposable
	{
		// Token: 0x06015FB8 RID: 90040 RVA: 0x00868B2D File Offset: 0x00866D2D
		public PostCacheSubstitutionTextHelper(PostCacheSubstitutionText controlToCopyFrom)
		{
			this.helperControl = new PostCacheSubstitutionText(controlToCopyFrom, PostCacheSubstitutionText.IsUsedForPostCacheSubstitution);
		}

		// Token: 0x06015FB9 RID: 90041 RVA: 0x00868B48 File Offset: 0x00866D48
		internal void RenderAndRegisterSubstitutionCallbackHandler(HttpContext context)
		{
			HttpResponseSubstitutionCallback httpResponseSubstitutionCallback = new HttpResponseSubstitutionCallback(this.SubstitutionCallbackHandler);
			context.Response.WriteSubstitution(httpResponseSubstitutionCallback);
		}

		// Token: 0x06015FBA RID: 90042 RVA: 0x00868B70 File Offset: 0x00866D70
		internal string SubstitutionCallbackHandler(HttpContext context)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = SPUtility.CreateHtmlTextWriter(context, stringWriter);
			this.helperControl.RenderControl(htmlTextWriter);
			string text = stringWriter.ToString();
			htmlTextWriter.Close();
			stringWriter.Close();
			return text;
		}

		// Token: 0x06015FBB RID: 90043 RVA: 0x00868BB4 File Offset: 0x00866DB4
		private void Dispose(bool disposing)
		{
			if (!this.disposed && disposing)
			{
				if (this.helperControl != null)
				{
					this.helperControl.Dispose();
				}
				this.disposed = true;
			}
		}

		// Token: 0x06015FBC RID: 90044 RVA: 0x00868BDB File Offset: 0x00866DDB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400E162 RID: 57698
		private PostCacheSubstitutionText helperControl;

		// Token: 0x0400E163 RID: 57699
		private bool disposed;
	}
}
