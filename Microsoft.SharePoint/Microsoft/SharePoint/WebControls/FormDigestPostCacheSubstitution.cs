using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002238 RID: 8760
	internal class FormDigestPostCacheSubstitution : IDisposable
	{
		// Token: 0x060157C8 RID: 88008 RVA: 0x0084186C File Offset: 0x0083FA6C
		public FormDigestPostCacheSubstitution(FormDigest controlToCopyFrom)
		{
			this.helperControl = new FormDigest(controlToCopyFrom, true);
		}

		// Token: 0x060157C9 RID: 88009 RVA: 0x00841884 File Offset: 0x0083FA84
		internal void RenderAndRegisterSubstitutionCallbackHandler(HttpContext context)
		{
			HttpResponseSubstitutionCallback httpResponseSubstitutionCallback = new HttpResponseSubstitutionCallback(this.SubstitutionCallbackHandler);
			context.Response.WriteSubstitution(httpResponseSubstitutionCallback);
		}

		// Token: 0x060157CA RID: 88010 RVA: 0x008418AC File Offset: 0x0083FAAC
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

		// Token: 0x060157CB RID: 88011 RVA: 0x008418F0 File Offset: 0x0083FAF0
		public void Dispose()
		{
			if (!this.disposed)
			{
				if (this.helperControl != null)
				{
					this.helperControl.Dispose();
				}
				this.disposed = true;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400DE6F RID: 56943
		private FormDigest helperControl;

		// Token: 0x0400DE70 RID: 56944
		private bool disposed;
	}
}
