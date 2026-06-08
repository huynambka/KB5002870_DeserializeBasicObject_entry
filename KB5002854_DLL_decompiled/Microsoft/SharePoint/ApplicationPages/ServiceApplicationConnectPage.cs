using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceApplicationConnectPage : GlobalAdminPageBase
{
	protected InputFormControl ControlConnectApplication;

	protected TextBox TxtFarmOrServiceApplicationUrl;

	protected InputFormRequiredFieldValidator UrlRequiredValidator;

	protected InputFormCustomValidator UrlValidator;

	protected virtual void ValidateUrl(object sender, ServerValidateEventArgs e)
	{
		string errorMessage = string.Empty;
		bool isValid = false;
		string text = TxtFarmOrServiceApplicationUrl.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentNullException("url");
		}
		try
		{
			Uri uri = new Uri(text);
			if (!uri.IsAbsoluteUri)
			{
				errorMessage = SPResource.GetString("InvalidTopologyServiceUri", new object[0]);
			}
			else
			{
				isValid = true;
			}
		}
		catch (UriFormatException ex)
		{
			errorMessage = ex.Message;
		}
		e.IsValid = isValid;
		((BaseValidator)(object)UrlValidator).ErrorMessage = errorMessage;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((DialogMaster)Page.Master).OkButton.Click += BtnOK_Click;
		TxtFarmOrServiceApplicationUrl.Focus();
		base.OnInit(e);
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		if (!base.IsValid)
		{
			return;
		}
		string text = TxtFarmOrServiceApplicationUrl.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (Session["SharedApplicationInfo"] != null)
		{
			dictionary.Add("text", "ConnectApplication_SessionInUse");
			SPUtility.Redirect("/_admin/ServiceApplicationConnectPopup.aspx", (SPRedirectFlags)1, Context, SPDiscoveryUtility.GetQueryString(dictionary));
		}
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "proxyId");
		string valueCheckType2 = SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "typeId");
		List<SPSharedServiceApplicationInfo> list = null;
		try
		{
			list = SPDiscoveryUtility.RetrieveSharedServiceApplicationInfo(text);
			Session["SharedApplicationInfo"] = list;
		}
		catch (ActionNotSupportedException ex)
		{
			ULS.SendTraceTag(942957430u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "ServiceApplicationConnect.aspx: Url '{0}' is not a topology service url. Exception thrown was: {1}", new object[2]
			{
				text,
				ex.ToString()
			});
			if (!string.IsNullOrEmpty(valueCheckType) && !string.IsNullOrEmpty(valueCheckType2))
			{
				dictionary.Add("proxyId", valueCheckType);
				dictionary.Add("typeId", valueCheckType2);
				dictionary.Add("url", HttpUtility.UrlEncode(text));
				SPUtility.Redirect("/_admin/ServiceApplicationConnectionDetails.aspx", (SPRedirectFlags)1, Context, SPDiscoveryUtility.GetQueryString(dictionary));
			}
			else
			{
				dictionary.Add("text", "ConnectApplication_InvalidConnect");
				SPUtility.Redirect("/_admin/ServiceApplicationConnectPopup.aspx", (SPRedirectFlags)1, Context, SPDiscoveryUtility.GetQueryString(dictionary));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(942957432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "ServiceApplicationConnect.aspx: Unrecognized url. Exception: {0}", new object[1] { ex2.ToString() });
			dictionary.Add("text", "ConnectApplication_InvalidUrl");
			SPUtility.Redirect("/_admin/ServiceApplicationConnectPopup.aspx", (SPRedirectFlags)1, Context, SPDiscoveryUtility.GetQueryString(dictionary));
		}
		dictionary.Add("proxyId", valueCheckType);
		dictionary.Add("typeId", valueCheckType2);
		SPUtility.Redirect("/_admin/SelectApplication.aspx", (SPRedirectFlags)1, Context, SPDiscoveryUtility.GetQueryString(dictionary));
	}
}
