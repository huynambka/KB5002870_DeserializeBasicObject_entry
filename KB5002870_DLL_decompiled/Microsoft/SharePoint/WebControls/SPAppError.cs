using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class SPAppError : Control
{
	private SPWeb m_web;

	private Panel m_errorPageTitlePanel;

	public SPAppError(SPWeb web, Panel errrorPageTitlePanel)
	{
		m_web = web;
		m_errorPageTitlePanel = errrorPageTitlePanel;
	}

	private HtmlGenericControl CreateAppSupportControl()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		string text = string.Empty;
		string empty = string.Empty;
		string text2 = string.Empty;
		HtmlGenericControl htmlGenericControl = null;
		if (m_web != null)
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				SPAppInstance appInstanceForAppWeb = SPAppCatalog.GetAppInstanceForAppWeb(m_web);
				if (appInstanceForAppWeb != null)
				{
					text2 = appInstanceForAppWeb.Title;
					SPApp app = appInstanceForAppWeb.App;
					if (app != null)
					{
						Guid appProductId = app.ProductId;
						if (appProductId != Guid.Empty)
						{
							CodeToRunElevated val2 = null;
							CodeToRunElevated val3 = null;
							SPAppMetadataDetail appMetadata = null;
							if ((int)app.Source == 2)
							{
								if (val2 == null)
								{
									val2 = (CodeToRunElevated)delegate
									{
										//IL_000b: Unknown result type (might be due to invalid IL or missing references)
										//IL_0011: Expected O, but got Unknown
										SPTenantCorporateCatalogAccessor val4 = new SPTenantCorporateCatalogAccessor(m_web);
										try
										{
											appMetadata = ((SPCorporateCatalogAccessorBase)val4).GetAppDetailsByProductID(appProductId);
										}
										finally
										{
											((IDisposable)val4)?.Dispose();
										}
									};
								}
								SPSecurity.RunWithElevatedPrivileges(val2);
							}
							else if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && (int)app.Source == 6)
							{
								if (val3 == null)
								{
									val3 = (CodeToRunElevated)delegate
									{
										//IL_000b: Unknown result type (might be due to invalid IL or missing references)
										//IL_0011: Expected O, but got Unknown
										SPSiteCollectionCorporateCatalogAccessor val4 = new SPSiteCollectionCorporateCatalogAccessor(m_web);
										try
										{
											appMetadata = ((SPCorporateCatalogAccessorBase)val4).GetAppDetailsByProductID(appProductId);
										}
										finally
										{
											((IDisposable)val4)?.Dispose();
										}
									};
								}
								SPSecurity.RunWithElevatedPrivileges(val3);
							}
							else if ((int)app.Source == 1)
							{
								OfficeProxy.GetAppDetails((string)null, app.ContentMarket, app.AssetId, ref appMetadata);
							}
							if (appMetadata != null)
							{
								text = appMetadata.SupportUrl;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(3465243u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "error.aspx: There was an error trying to get the app details from app web with id:{0}." + ex.ToString(), new object[1] { m_web.ID });
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (string.IsNullOrEmpty(text2))
			{
				empty = (string)HttpContext.GetGlobalResourceObject("wss", "error_app_pagetitle");
			}
			else
			{
				empty = (string)HttpContext.GetGlobalResourceObject("wss", "error_app_pagetitle_appname");
				empty = string.Format(CultureInfo.InvariantCulture, empty, new object[1] { text2 });
			}
			Literal literal = new Literal();
			literal.Text = SPHttpUtility.HtmlEncode(empty);
			if (m_errorPageTitlePanel != null)
			{
				m_errorPageTitlePanel.Controls.Add(literal);
			}
			htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.ID = "app-error-link";
			htmlGenericControl.Style.Add("padding-bottom", "42px");
			string empty2 = string.Empty;
			if (string.IsNullOrEmpty(text) || !SPUrlUtility.IsProtocolAllowed(text))
			{
				empty2 = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "error_app_subtitle"));
			}
			else
			{
				string format = SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject("wss", "error_app_subtitle_supporturl"));
				string text3 = "<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(text) + "\">" + SPHttpUtility.HtmlEncode(text) + "</a>";
				empty2 = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text3 });
			}
			htmlGenericControl.InnerHtml = empty2;
		}
		return htmlGenericControl;
	}

	protected override void CreateChildControls()
	{
		Controls.Add(CreateAppSupportControl());
	}
}
