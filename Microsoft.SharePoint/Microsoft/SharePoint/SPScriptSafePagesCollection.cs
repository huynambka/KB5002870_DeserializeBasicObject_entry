using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015CF RID: 5583
	[Guid("66B77939-43F1-43E3-BAA6-740E2649CD04")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPScriptSafePagesCollection : SPScriptSafeCollection
	{
		// Token: 0x0600E3DA RID: 58330 RVA: 0x00598EE1 File Offset: 0x005970E1
		internal SPScriptSafePagesCollection(SPSite site)
			: base(site, ScriptSafeRecordTypes.InternalPage)
		{
		}

		// Token: 0x0600E3DB RID: 58331 RVA: 0x00598EEB File Offset: 0x005970EB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Add(string pageUrl)
		{
			base.InternalAdd(pageUrl);
		}

		// Token: 0x0600E3DC RID: 58332 RVA: 0x00598EF4 File Offset: 0x005970F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Remove(string pageUrl)
		{
			base.InternalRemove(pageUrl);
		}

		// Token: 0x0600E3DD RID: 58333 RVA: 0x00598F00 File Offset: 0x00597100
		protected internal override string ValidateAndNormalizeValue(string item)
		{
			ULS.SendTraceTag(70925U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Validating page {0} as a script safe page", new object[] { item });
			string text = base.Site.Url;
			if (!text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text += "/";
			}
			text = text + SPUtility.GetLayoutsFolder(base.Site) + "/";
			Uri uri;
			try
			{
				uri = new Uri(text + item.TrimStart(new char[] { '/' }));
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(70926U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Page URI validation for {0} failed: {1}", new object[]
				{
					item,
					ex.ToString()
				});
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidPage", new object[0]), "item");
			}
			string text2 = SPScriptSafePagesCollection.NormalizeAbsoluteUri(uri, null);
			text = SPScriptSafePagesCollection.NormalizeAbsoluteUri(new Uri(text), null);
			if (!text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(70927U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Page validation for {0} failed", new object[] { item });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidPage", new object[0]), "item");
			}
			return text2.Substring(text.Length);
		}

		// Token: 0x0600E3DE RID: 58334 RVA: 0x00599064 File Offset: 0x00597264
		internal static string NormalizeAbsoluteUri(Uri uri, string host = null)
		{
			UriBuilder uriBuilder = new UriBuilder(uri);
			uriBuilder.Path = uriBuilder.Path.ToLower(CultureInfo.CurrentCulture);
			uriBuilder.Query = string.Empty;
			if ((uriBuilder.Scheme == Uri.UriSchemeHttp && uriBuilder.Port == 80) || (uriBuilder.Scheme == Uri.UriSchemeHttps && uriBuilder.Port == 433))
			{
				uriBuilder.Port = -1;
			}
			if (host != null)
			{
				uriBuilder.Host = host;
			}
			ULS.SendTraceTag(70928U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Url {0} with domain {1} was normalized to {2}", new object[]
			{
				uri.ToString(),
				host,
				uriBuilder.Uri.AbsoluteUri.ToString()
			});
			return uriBuilder.Uri.AbsoluteUri;
		}
	}
}
