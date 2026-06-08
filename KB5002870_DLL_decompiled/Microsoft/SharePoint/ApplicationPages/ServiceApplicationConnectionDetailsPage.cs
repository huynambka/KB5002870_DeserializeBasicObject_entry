using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceApplicationConnectionDetailsPage : GlobalAdminPageBase
{
	protected TextBox TxtConnectionName;

	protected InputFormRequiredFieldValidator NameRequiredValidator;

	protected InputFormCustomValidator ConnectionNameValidator;

	protected virtual void ValidateConnectionName(object sender, ServerValidateEventArgs e)
	{
		string errorMessage = string.Empty;
		bool isValid = true;
		string text = TxtConnectionName.Text.Trim();
		if (text.Length > 255)
		{
			errorMessage = SPResource.GetString("ServiceApplicationConnectionDetails_ConnectionNameTooLong", new object[0]);
			isValid = false;
		}
		e.IsValid = isValid;
		((BaseValidator)(object)ConnectionNameValidator).ErrorMessage = errorMessage;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((DialogMaster)Page.Master).OkButton.Click += BtnOK_Click;
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "proxyId")) || string.IsNullOrEmpty(SPRequestParameterUtility.GetValueCheckType<Guid>(base.Request, "typeId")))
		{
			ULS.SendTraceTag(1635084337u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "ServiceApplicationConnectionDetails.aspx: Query string parameters proxyId and/or typeId not specified. Unable to proceed.");
			return;
		}
		if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "url")) && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "applicationInfoUri")))
		{
			ULS.SendTraceTag(1635084338u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "ServiceApplicationConnectionDetails.aspx: Query string parameters url and/or applicationInfoUri not specified. Unable to proceed.");
			return;
		}
		string text = string.Empty;
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "applicationName")))
		{
			text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("ConnectionTo", new object[0]), new object[1] { SPRequestParameterUtility.GetValue<string>(base.Request, "applicationName") });
			if (text.Length > 255)
			{
				text = text.Substring(0, 255);
			}
		}
		TxtConnectionName.Text = text;
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		if (!base.IsValid)
		{
			return;
		}
		string text = TxtConnectionName.Text.Trim();
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "url");
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "applicationInfoUri");
		string text2 = SPRequestParameterUtility.GetValue<string>(base.Request, "applicationName");
		Guid value3 = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "proxyId").Value;
		Guid value4 = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "typeId").Value;
		Uri uri = null;
		if (!string.IsNullOrEmpty(value))
		{
			uri = new Uri(value);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = value;
			}
		}
		else if (!string.IsNullOrEmpty(value2))
		{
			uri = new Uri(HttpUtility.UrlDecode(value2));
		}
		bool value5 = SPRequestParameterUtility.GetValue<bool>(base.Request, "defaultConnections");
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			val.Begin();
			try
			{
				SPServiceApplicationProxy val2 = SPDiscoveryUtility.ConnectToRemoteApplication(uri, text2, text, value3, value4, value5);
				if ((SPPersistedObject)null != (SPPersistedObject)(object)val2)
				{
					((SPPersistedObject)val2).Provision();
					dictionary.Add("applicationname", HttpUtility.UrlEncode(text2));
					dictionary.Add("proxyId", ((SPPersistedObject)val2).Id.ToString());
					if (value5)
					{
						dictionary.Add("text", "SuccessfulConnectDefaultAssociations");
					}
					else
					{
						dictionary.Add("text", "SuccessfulConnectNonDefaultAssociations");
					}
				}
				else
				{
					ULS.SendTraceTag(1635084339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "ServiceApplicationConnectionDetails.aspx: The shared application '{0}' could not be connected to.", new object[1] { text2 });
					dictionary.Add("applicationname", HttpUtility.UrlEncode(text2));
					dictionary.Add("text", "FailedConnect");
					dictionary.Add("error", SPResource.GetString("ServiceApplicationConnectionDetails_ApplicationProxyNotCreated", new object[0]));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1635084340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)20, "ServiceApplicationConnectionDetails.aspx: The shared application '{0}' could not be connected to. Exception thrown was : {1}", new object[2]
				{
					text2,
					ex.ToString()
				});
				dictionary.Clear();
				dictionary.Add("applicationname", HttpUtility.UrlEncode(text2));
				dictionary.Add("text", "FailedConnect");
				dictionary.Add("error", ex.Message);
			}
			val.End("/_admin/ServiceApplicationConnectPopup.aspx", (SPRedirectFlags)17, Context, SPDiscoveryUtility.GetQueryString(dictionary));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
