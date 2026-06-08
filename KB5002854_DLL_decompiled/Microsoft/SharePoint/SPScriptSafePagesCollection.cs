using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Guid("66B77939-43F1-43E3-BAA6-740E2649CD04")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPScriptSafePagesCollection : SPScriptSafeCollection
{
	internal SPScriptSafePagesCollection(SPSite site)
		: base(site, ScriptSafeRecordTypes.InternalPage)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(string pageUrl)
	{
		InternalAdd(pageUrl);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Remove(string pageUrl)
	{
		InternalRemove(pageUrl);
	}

	protected internal override string ValidateAndNormalizeValue(string item)
	{
		ULS.SendTraceTag(70925u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Validating page {0} as a script safe page", item);
		string text = base.Site.Url;
		if (!text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text += "/";
		}
		text = text + SPUtility.GetLayoutsFolder(base.Site) + "/";
		Uri uri;
		try
		{
			uri = new Uri(text + item.TrimStart('/'));
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(70926u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Page URI validation for {0} failed: {1}", item, ex.ToString());
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidPage"), "item");
		}
		string text2 = NormalizeAbsoluteUri(uri);
		text = NormalizeAbsoluteUri(new Uri(text));
		if (!text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(70927u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Page validation for {0} failed", item);
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidPage"), "item");
		}
		return text2.Substring(text.Length);
	}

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
		ULS.SendTraceTag(70928u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Url {0} with domain {1} was normalized to {2}", uri.ToString(), host, uriBuilder.Uri.AbsoluteUri.ToString());
		return uriBuilder.Uri.AbsoluteUri;
	}
}
