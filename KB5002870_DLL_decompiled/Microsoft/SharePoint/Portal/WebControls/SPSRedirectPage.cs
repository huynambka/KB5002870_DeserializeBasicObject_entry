using System;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SPSRedirectPage : Page
{
	private const string redirectUrlParam = "bucketwebredir";

	protected override void OnInit(EventArgs e)
	{
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected O, but got Unknown
		base.OnInit(e);
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "noscript");
		if (value != null && value.Length > 0)
		{
			ULS.SendTraceTag(946288999u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "SPSRedirectPage -- Client does not support JScript");
			string text = StringResourceManager.GetString((LocStringId)7104);
			base.Response.Clear();
			base.Response.Write("<html><head></head><body>");
			base.Response.Write(SPHttpUtility.HtmlEncode(text));
			base.Response.Write("</body></html>");
			base.Response.End();
			return;
		}
		Uri uri = null;
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "oldUrl");
		try
		{
			uri = new Uri(value2, UriKind.Absolute);
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(946289000u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Request Url is null.  Aborting attempt to redirect: " + value2 + " " + ex.ToString());
			Send404();
			return;
		}
		catch (UriFormatException ex2)
		{
			ULS.SendTraceTag(946289001u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Request Url is not a valid url.  Aborting attempt to redirect: " + value2 + " " + ex2.ToString());
			Send404();
			return;
		}
		if (uri.Query.IndexOf("bucketwebredir=1", StringComparison.OrdinalIgnoreCase) != -1)
		{
			ULS.SendTraceTag(946289002u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.High, "SPSRedirectPage which redirects url for webs that were moved during upgrade is redirecting back to itself at \"{0}\".", SPAlternateUrl.ContextUri.AbsoluteUri);
			Send404();
			return;
		}
		CodeToRunElevated val = null;
		string requestedUrl = HttpEncodingUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(base.Request, "oldUrl"));
		if (string.IsNullOrEmpty(requestedUrl))
		{
			ULS.SendTraceTag(946289003u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Url which triggered 404 is empty or null.  Aborting attempt to redirect 404 url.");
			Send404();
			return;
		}
		SPList list = null;
		ULS.SendTraceTag(946289004u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "Searching for possible v3 matching url for request url: {0}", requestedUrl);
		string maxMatchedV2ServerRelativeUrl = string.Empty;
		string maxMatchedV3ServerRelativeUrl = string.Empty;
		int maxMatechedIndex = -1;
		Guid maxMatchedV3WebId = Guid.Empty;
		Guid siteId = SPContext.Current.Site.ID;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					//IL_0023: Unknown result type (might be due to invalid IL or missing references)
					//IL_0029: Expected O, but got Unknown
					//IL_0055: Unknown result type (might be due to invalid IL or missing references)
					//IL_005b: Expected O, but got Unknown
					SPSite val3 = new SPSite(siteId);
					try
					{
						list = SPSCategoryUtil.GetListByUrl(val3.RootWeb, "98d3057cd9024c27b2007643c1", isDocLib: false);
						SPQuery val4 = new SPQuery();
						val4.Query = "\r\n                                    <Where>\r\n                                        <Eq>\r\n                                            <FieldRef Name=\"ShouldRedirect\"/>\r\n                                            <Value Type=\"Boolean\">1</Value>\r\n                                        </Eq>\r\n                                    </Where>\r\n                                    <OrderBy>\r\n                                        <FieldRef Name=\"V2ServerRelativeUrlLength\" Ascending=\"FALSE\"></FieldRef>\r\n                                    </OrderBy>";
						SPListItemCollection items = list.GetItems(val4);
						foreach (SPListItem item in (SPBaseCollection)items)
						{
							SPListItem val5 = item;
							maxMatchedV2ServerRelativeUrl = ((SPItem)val5)["V2ServerRelativeUrl"] as string;
							if (!string.IsNullOrEmpty(maxMatchedV2ServerRelativeUrl))
							{
								maxMatechedIndex = requestedUrl.IndexOf(maxMatchedV2ServerRelativeUrl, StringComparison.CurrentCultureIgnoreCase);
								if (maxMatechedIndex != -1)
								{
									maxMatchedV3WebId = SPSCategoryUtil.ParseGuid(((SPItem)val5)["V3WebId"] as string);
									maxMatchedV3ServerRelativeUrl = ((SPItem)val5)["V3ServerRelativeUrl"] as string;
									ULS.SendTraceTag(946289005u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "Matching v3 url: {0}", maxMatchedV3ServerRelativeUrl);
									ULS.SendTraceTag(946289006u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "Matching v3 web id: {0}", maxMatchedV3WebId);
									break;
								}
							}
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex3)
		{
			if (ex3 is ThreadAbortException)
			{
				throw;
			}
			ULS.SendTraceTag(946289007u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Could not get Upgrade Area Url Mapping list.  Aborting attempt to redirect 404 url." + ex3.ToString());
			Send404();
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(maxMatchedV2ServerRelativeUrl) && maxMatechedIndex != -1)
			{
				CodeToRunElevated val2 = null;
				string v3ServerRelativeUrl = string.Empty;
				if (maxMatchedV3WebId != Guid.Empty)
				{
					try
					{
						siteId = SPContext.Current.Site.ID;
						if (val2 == null)
						{
							val2 = (CodeToRunElevated)delegate
							{
								//IL_000b: Unknown result type (might be due to invalid IL or missing references)
								//IL_0011: Expected O, but got Unknown
								SPSite val3 = new SPSite(siteId);
								try
								{
									SPWeb val4 = null;
									try
									{
										val4 = val3.OpenWeb(maxMatchedV3WebId);
										v3ServerRelativeUrl = val4.ServerRelativeUrl;
										ULS.SendTraceTag(946289008u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "Found matching v3 url \"{0}\" by web id", v3ServerRelativeUrl);
									}
									finally
									{
										if (val4 != null)
										{
											val4.Close();
										}
									}
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val2);
					}
					catch (Exception ex4)
					{
						if (string.IsNullOrEmpty(maxMatchedV3ServerRelativeUrl))
						{
							ULS.SendTraceTag(946289010u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Could not open web with Guid " + maxMatchedV3WebId.ToString() + ".  Aborting attempt to redirect 404 url. " + ex4.ToString());
							Send404();
							return;
						}
						ULS.SendTraceTag(946289009u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Could not open web with Guid " + maxMatchedV3WebId.ToString() + ".  Using V3ServerRelativeUrl to redirect 404 url. " + ex4.ToString());
						v3ServerRelativeUrl = maxMatchedV3ServerRelativeUrl;
					}
				}
				else
				{
					if (string.IsNullOrEmpty(maxMatchedV3ServerRelativeUrl))
					{
						ULS.SendTraceTag(946289012u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Could not open web with Guid " + maxMatchedV3WebId.ToString() + ".  Aborting attempt to redirect 404 url.");
						Send404();
						return;
					}
					ULS.SendTraceTag(946289011u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "V3WebId is empty.  Using V3ServerRelativeUrl to redirect 404 url.");
					v3ServerRelativeUrl = maxMatchedV3ServerRelativeUrl;
				}
				if (string.IsNullOrEmpty(v3ServerRelativeUrl))
				{
					Send404();
					return;
				}
				string urlToEncode = requestedUrl.Substring(0, maxMatechedIndex) + v3ServerRelativeUrl + requestedUrl.Substring(checked(maxMatechedIndex + maxMatchedV2ServerRelativeUrl.Length));
				urlToEncode = HttpEncodingUtility.UrlPathEncode(urlToEncode);
				string empty = string.Empty;
				empty = ((!urlToEncode.Contains("?")) ? (urlToEncode + "?") : (urlToEncode + "&"));
				empty += "bucketwebredir=1";
				ULS.SendTraceTag(946289013u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "SPSRedirectPage -- Redirecting Url is: {0}", empty);
				string text2 = StringResourceManager.GetString((LocStringId)7102);
				string text3 = StringResourceManager.GetString((LocStringId)7103);
				base.Response.Clear();
				base.Response.Write("<html><head>");
				base.Response.Write("<META http-equiv=\"REFRESH\" content=\"5; url=");
				base.Response.Write(HttpEncodingUtility.HtmlAttributeEncode(empty));
				base.Response.Write("\"/>");
				base.Response.Write("</head><body>");
				base.Response.Write(SPHttpUtility.HtmlEncode(text2));
				base.Response.Write("<br/>");
				base.Response.Write(SPHttpUtility.HtmlEncode(urlToEncode));
				base.Response.Write("<br/>");
				base.Response.Write("<a href=\"");
				base.Response.Write(SPHttpUtility.HtmlUrlAttributeEncode(empty));
				base.Response.Write("\">");
				base.Response.Write(SPHttpUtility.HtmlEncode(text3));
				base.Response.Write("</a></body></html>");
				base.Response.End();
			}
			else
			{
				Send404();
			}
		}
		catch (Exception ex5)
		{
			if (ex5 is ThreadAbortException)
			{
				throw;
			}
			ULS.SendTraceTag(946289014u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Unexpected, "Unexpected error happened while trying to redirect bucket web url.  Aborting attempt to redirect 404 url." + ex5.ToString());
			Send404();
		}
	}

	private void Send404()
	{
		base.Response.StatusCode = 404;
		base.Response.Clear();
		base.Response.End();
	}
}
