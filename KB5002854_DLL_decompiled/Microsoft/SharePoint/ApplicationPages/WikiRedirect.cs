using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class WikiRedirect : LayoutsPageBase
{
	protected override string MobilePageUrl => SPMobileUtility.AppendMobileQueryString(CreateWikiRedirectUrl(), true);

	private bool fullNavigate { get; set; }

	protected override void MobileRedirect()
	{
		SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).MobilePageUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
	}

	private string CreateWikiRedirectUrl()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Invalid comparison between I4 and Unknown
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Invalid comparison between I4 and Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Invalid comparison between I4 and Unknown
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Invalid comparison between I4 and Unknown
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Invalid comparison between I4 and Unknown
		SPReliabilityMonitorBase.WriteStartTag(4784595u, "Creating wiki redirection url", (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "url");
		if (string.IsNullOrEmpty(value))
		{
			string text = SPResource.GetString("NotInList", new object[0]);
			SPReliabilityMonitorBase.WriteFailureTag(4784596u, "CreateWikiRedirectUrl exception: " + text, (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
			ULS.SendTraceTag(4784597u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "CreateWikiRedirectUrl exception: {0}", new object[1] { text });
			throw new SPException(text);
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "keyword");
		value2 = SPHttpUtility.HtmlDecode(value2);
		bool flag = 0 == string.Compare(value2, "View", StringComparison.InvariantCultureIgnoreCase);
		string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		string value4 = SPHttpUtility.UrlKeyValueEncode(value3);
		SPList val = null;
		string text2 = value;
		SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			while (true)
			{
				try
				{
					SPWeb val3 = contextWeb.Site.OpenWeb();
					val = val3.GetList(text2);
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (Exception)
				{
					text2 = '/' + SPUtility.GetUrlDirectory(text2);
					if (text2.Equals("/"))
					{
						break;
					}
					continue;
				}
				break;
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (val == null)
		{
			string text3 = SPResource.GetString(SPResource.GetString("NotInList", new object[0]), new object[0]);
			SPReliabilityMonitorBase.WriteFailureTag(4784598u, "CreateWikiRedirectUrl exception: " + text3, (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
			ULS.SendTraceTag(4784599u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "CreateWikiRedirectUrl exception: {0}", new object[1] { text3 });
			throw new SPException(text3);
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (contextWeb.ID != val.ParentWeb.ID)
		{
			stringBuilder.Append(value);
			fullNavigate = true;
		}
		else
		{
			string text4 = contextWeb.ServerRelativeUrl;
			if (text4.EndsWith("/"))
			{
				text4 = text4.Substring(0, text4.Length - 1);
			}
			SPFile file;
			SPFolder folder;
			if (!SPKillSwitch.IsActivated(new Guid("979AEBED-1F48-4B57-8283-877BD4C86C17"), "09/05/2016", "Use SPResourcePath KillSwitch"))
			{
				file = contextWeb.GetFile(SPResourcePath.FromDecodedUrl(value));
				folder = contextWeb.GetFolder(SPResourcePath.FromDecodedUrl(value));
			}
			else
			{
				file = contextWeb.GetFile(value);
				folder = contextWeb.GetFolder(value);
			}
			if (!file.Exists && !folder.Exists)
			{
				int num = value.IndexOf('?');
				string text5 = ((num < 0) ? value : value.Substring(0, num));
				string text7 = default(string);
				string text6 = default(string);
				Utility.SplitUrl(text5, ref text6, ref text7);
				text6 = '/' + text6;
				if (flag)
				{
					string value5 = SPUtility.StripUrlFileExtension(text7);
					stringBuilder.Append(text4);
					stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/ViewType.aspx?List=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(val.ID));
					stringBuilder.Append("&viewname=");
					stringBuilder.Append(value5);
					if (!string.IsNullOrEmpty(value3))
					{
						stringBuilder.Append("&Source=");
						stringBuilder.Append(value4);
					}
					fullNavigate = true;
				}
				else if (1 == (int)val.BaseType)
				{
					string text8 = text7 + ((num >= 0) ? value.Substring(num, value.Length - num) : string.Empty);
					if (119 == (int)val.BaseTemplate)
					{
						string text9 = SPUtility.StripUrlFileExtension(text8);
						stringBuilder.Append(text4);
						stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/CreateWebPage.aspx?List=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(val.ID));
						stringBuilder.Append("&RootFolder=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text6));
						stringBuilder.Append("&Name=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text9));
						fullNavigate = false;
					}
					else
					{
						bool flag2 = false;
						SPContentTypeCollection contentTypes = val.ContentTypes;
						if (contentTypes != null && ((SPBaseCollection)contentTypes).Count >= 1)
						{
							SPContentType val4 = contentTypes[0];
							if (val4 != null)
							{
								string documentTemplateUrl = val4.DocumentTemplateUrl;
								if (!string.IsNullOrEmpty(documentTemplateUrl) && documentTemplateUrl.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase) && documentTemplateUrl.EndsWith(".aspx"))
								{
									stringBuilder.Append(text4);
									stringBuilder.Append(documentTemplateUrl);
									stringBuilder.Append("?List=");
									stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(val.ID));
									stringBuilder.Append("&RootFolder=");
									stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text6));
									stringBuilder.Append("&Name=");
									stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text8));
									stringBuilder.Append("&ValidateName=true");
									flag2 = true;
								}
							}
						}
						if (!flag2)
						{
							string text10 = "O14:38119 - There's nothing we can do in this situation, so just redirect to the original URL and have the server return a 404";
							SPReliabilityMonitorBase.WriteFailureTag(4784600u, "CreateWikiRedirectUrl error: " + text10, (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
							ULS.SendTraceTag(4784601u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "CreateWikiRedirectUrl error: {0}", new object[1] { text10 });
							stringBuilder.Append(value);
							fullNavigate = true;
						}
						else
						{
							fullNavigate = false;
						}
					}
				}
				else if (108 == (int)val.BaseTemplate)
				{
					stringBuilder.Append(val.Forms[(PAGETYPE)8].ServerRelativeUrl);
					stringBuilder.Append("?Title=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text7));
					if (!string.IsNullOrEmpty(value3))
					{
						stringBuilder.Append("&Source=");
						stringBuilder.Append(value4);
					}
					fullNavigate = false;
				}
				else
				{
					string value6 = SPHttpUtility.UrlKeyValueEncode(text7);
					stringBuilder.Append(val.Forms[(PAGETYPE)8].ServerRelativeUrl);
					stringBuilder.Append('?');
					stringBuilder.Append("Title");
					stringBuilder.Append('=');
					stringBuilder.Append(value6);
					stringBuilder.Append("&filename=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text5));
					stringBuilder.Append("&RootFolder=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text6));
					if (!string.IsNullOrEmpty(value3))
					{
						stringBuilder.Append("&Source=");
						stringBuilder.Append(value4);
					}
					fullNavigate = false;
				}
			}
			else if (flag || 1 == (int)val.BaseType || 108 == (int)val.BaseTemplate || string.Compare(value, val.RootFolder.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0 || folder.Exists)
			{
				stringBuilder.Append(value);
				fullNavigate = true;
			}
			else
			{
				if (!file.Exists)
				{
					string text11 = SPResource.GetString("UnknownError", new object[0]);
					SPReliabilityMonitorBase.WriteFailureTag(4784602u, "CreateWikiRedirectUrl exception: " + text11, (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
					ULS.SendTraceTag(4784603u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "CreateWikiRedirectUrl exception: {0}", new object[1] { text11 });
					throw new SPException(text11);
				}
				SPListItem item = file.Item;
				if (item == null)
				{
					throw new SPException(SPResource.GetString("ListItemNotFound", new object[0]));
				}
				int iD = ((SPItem)item).ID;
				stringBuilder.Append(val.Forms[(PAGETYPE)4].ServerRelativeUrl);
				stringBuilder.Append("?ID=");
				stringBuilder.Append(iD.ToString(CultureInfo.InvariantCulture));
				if (!string.IsNullOrEmpty(value3))
				{
					stringBuilder.Append("&Source=");
					stringBuilder.Append(value4);
				}
				fullNavigate = false;
			}
		}
		SPReliabilityMonitorBase.WriteSuccessTag(4784604u, "Creating wiki redirection url", (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
		return stringBuilder.ToString();
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		string text = CreateWikiRedirectUrl();
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "IsDlg")) && fullNavigate)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript'>");
			stringBuilder.Append("window.frameElement.navigateParent('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(text, false)));
			stringBuilder.Append("'); window.frameElement.cancelPopUp();");
			stringBuilder.Append("</script>");
			((Control)(object)this).Context.Response.Write(stringBuilder);
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(text, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}
}
