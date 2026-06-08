using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Design;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DesignHttpModule : IHttpModule
{
	internal const string translateHttpHeader = "Translate";

	internal const string translateWebDavHttpValue = "f";

	internal const string masterpageGalleryFolder = "/_catalogs/masterpage/";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Init(HttpApplication app)
	{
		if (app != null)
		{
			app.PostAuthorizeRequest += PostAuthorizeRequestHandler;
		}
	}

	private void PostAuthorizeRequestHandler(object sender, EventArgs e)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		HttpApplication httpApplication = (HttpApplication)sender;
		HttpContext context = httpApplication.Context;
		HttpRequest request = context.Request;
		if (CommonUtilities.CurrentUri == null || CommonUtilities.CurrentUri.LocalPath == null || (request.HttpMethod != "GET" && request.HttpMethod != "HEAD" && request.HttpMethod != "POST"))
		{
			return;
		}
		string text = request.Headers["Translate"];
		if (text != null && text.Equals("f", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string localPath = CommonUtilities.CurrentUri.LocalPath;
		if ((!localPath.EndsWith(".htm", StringComparison.OrdinalIgnoreCase) && !localPath.EndsWith(".html", StringComparison.OrdinalIgnoreCase) && !localPath.EndsWith(".master", StringComparison.OrdinalIgnoreCase)) || localPath.IndexOf("/_catalogs/masterpage/", StringComparison.OrdinalIgnoreCase) == -1 || !HttpUrlBuilder.TryCreate(CommonUtilities.CurrentUri, out var builder))
		{
			return;
		}
		string text2 = builder.ToString();
		SPSite val = new SPSite(text2);
		checked
		{
			try
			{
				SPWeb val2 = val.OpenWeb(text2);
				try
				{
					if (!localPath.StartsWith(val.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
					{
						return;
					}
					localPath = (val.ServerRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase) ? localPath.Substring(val.ServerRelativeUrl.Length - 1) : localPath.Substring(val.ServerRelativeUrl.Length));
					if (!localPath.StartsWith("/_catalogs/masterpage/", StringComparison.OrdinalIgnoreCase))
					{
						return;
					}
					if (localPath.EndsWith(".master", StringComparison.OrdinalIgnoreCase))
					{
						string text3 = SPContext.Current.Web.ServerRelativeUrl;
						if (text3 != null && text3.EndsWith("/", StringComparison.OrdinalIgnoreCase))
						{
							text3 = text3.Remove(text3.Length - 1);
						}
						DesignUtilities.ShowPreviewWithMaster(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text3, localPath }));
					}
					else
					{
						SPListItem fileAtUrlIfExist = DesignUtilities.GetFileAtUrlIfExist(val2, text2);
						SPContentTypeId contentTypeId = fileAtUrlIfExist.ContentTypeId;
						if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.HtmlMasterPage) || ((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.HtmlPageLayout))
						{
							DesignUtilities.ShowPreviewWithStatus(localPath);
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
	}
}
