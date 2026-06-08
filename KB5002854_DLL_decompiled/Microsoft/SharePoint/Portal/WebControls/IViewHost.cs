using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("This page is deprecated.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class IViewHost : Page
{
	private SAPProducer producer;

	private string iviewUrl;

	private string errorMessage;

	private string LoginSubmit
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(base.Request, "login_submit");
			if (string.IsNullOrEmpty(text))
			{
				text = "on";
			}
			return text;
		}
	}

	private string LoginDoRedirect
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(base.Request, "login_do_redirect");
			if (string.IsNullOrEmpty(text))
			{
				text = "1";
			}
			return text;
		}
	}

	private string NoCertStoring
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(base.Request, "no_cert_storing");
			if (string.IsNullOrEmpty(text))
			{
				text = "on";
			}
			return text;
		}
	}

	private string JAuthScheme
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(base.Request, "j_authscheme");
			if (string.IsNullOrEmpty(text))
			{
				text = "default";
			}
			return text;
		}
	}

	private string UidPasswordLogon
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(base.Request, "uidPasswordLogon");
			if (string.IsNullOrEmpty(text))
			{
				text = "Log+on";
			}
			return text;
		}
	}

	private SAPProducer Producer
	{
		get
		{
			if (producer == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "SAPHostName");
				if (value == null)
				{
					throw new ArgumentException("SAPHostName must be specified");
				}
				Dictionary<string, SAPProducer> producers = IViewConfigurationToolPart.Producers;
				if (!string.IsNullOrEmpty(IViewConfigurationToolPart.ConfigurationFileError))
				{
					throw new ArgumentException(IViewConfigurationToolPart.ConfigurationFileError);
				}
				if (!producers.ContainsKey(value))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6556), new object[1] { SPHttpUtility.HtmlEncode(value) }));
				}
				producer = producers[value];
			}
			return producer;
		}
	}

	private string IViewUrl
	{
		get
		{
			if (iviewUrl == null)
			{
				iviewUrl = SPRequestParameterUtility.GetValue<string>(base.Request, "IViewUrl");
				if (string.IsNullOrEmpty(iviewUrl))
				{
					throw new ArgumentException("IViewUrl must be specified");
				}
			}
			return iviewUrl;
		}
	}

	private string SSOApplicationName => Producer.SsoApplicationName;

	protected override void OnLoad(EventArgs args)
	{
		//IL_00f7: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected I4, but got Unknown
		string text = string.Empty;
		string text2 = string.Empty;
		try
		{
			if (!string.IsNullOrEmpty(SSOApplicationName))
			{
				ISecureStoreProvider val = SecureStoreProviderFactory.Create();
				try
				{
					SecureStoreCredentialCollection credentials = val.GetCredentials(SSOApplicationName);
					try
					{
						SecureString secureString = null;
						SecureString secureString2 = null;
						if (credentials != null)
						{
							foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)credentials)
							{
								if (item == null)
								{
									continue;
								}
								SecureStoreCredentialType credentialType = item.CredentialType;
								switch ((int)credentialType)
								{
								case 0:
								case 5:
									if (secureString == null)
									{
										secureString = item.Credential;
									}
									break;
								case 1:
								case 6:
									if (secureString2 == null)
									{
										secureString2 = item.Credential;
									}
									break;
								}
								if (secureString2 != null && secureString != null)
								{
									break;
								}
							}
							if (secureString != null)
							{
								text = IViewUtility.GetStringFromSecureString(secureString);
							}
							if (secureString2 != null)
							{
								text2 = IViewUtility.GetStringFromSecureString(secureString2);
							}
						}
					}
					finally
					{
						((IDisposable)credentials)?.Dispose();
					}
				}
				catch (SecureStoreTargetApplicationNotFoundException)
				{
					errorMessage = IViewDisplayStrings.SsoApplicationNotFound;
				}
				catch (SecureStoreCredentialsNotFoundException ex2)
				{
					SecureStoreCredentialsNotFoundException ex3 = ex2;
					string text3 = ((ex3.CredentialManagementUrl != null) ? ex3.CredentialManagementUrl.ToString() : string.Empty);
					string text4 = IViewUtility.Format("<{0} {1}=\"javascript:var ssoWindow= window.open('{2}')\">{3}{4}{5}</{0}>", HtmlConstants.A, HtmlConstants.HRef, WCUtil.EcmaText(text3), HtmlConstants.BTagStart, IViewDisplayStrings.Link, HtmlConstants.BTagEnd);
					errorMessage = string.Format(CultureInfo.CurrentCulture, IViewDisplayStrings.SetSsoCredentials, new object[1] { text4 });
				}
				catch (SecureStoreException)
				{
					errorMessage = IViewDisplayStrings.SsoError;
				}
			}
			base.OnLoad(args);
			SPPageContentManager.RegisterHiddenField((Page)this, "login_submit", LoginSubmit);
			SPPageContentManager.RegisterHiddenField((Page)this, "login_do_redirect", LoginDoRedirect);
			SPPageContentManager.RegisterHiddenField((Page)this, "no_cert_storing", NoCertStoring);
			SPPageContentManager.RegisterHiddenField((Page)this, "j_authscheme", JAuthScheme);
			SPPageContentManager.RegisterHiddenField((Page)this, "j_user", text);
			SPPageContentManager.RegisterHiddenField((Page)this, "j_password", text2);
			SPPageContentManager.RegisterHiddenField((Page)this, "uidPasswordLogon", UidPasswordLogon);
			SPPageContentManager.RegisterHiddenField((Page)this, "SubmitURL", GetSubmitUrl());
		}
		catch (ArgumentException ex5)
		{
			IViewUtility.LogException(ex5, "IViewHost.OnLoad");
			errorMessage = ex5.Message;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(errorMessage))
		{
			writer.Write("<link rel=\"stylesheet\" type=\"text/css\" href=\"/_layouts/" + CultureInfo.CurrentCulture.LCID + "/styles/core.css\"/>");
			writer.Write("<html>\n<body class=\"ms-WPBody\">");
			MessagePanel messagePanel = new MessagePanel();
			Controls.Add(messagePanel);
			messagePanel.AddMessage(MessageKind.Error, htmlEncode: false, errorMessage);
			messagePanel.RenderControl(writer);
			Controls.Remove(messagePanel);
			writer.Write("\n</body>\n</html>");
		}
		else
		{
			base.Render(writer);
		}
	}

	private string GetSubmitUrl()
	{
		string text = IViewUrl.Trim();
		if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase) && !Producer.ServerUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = "/" + text;
		}
		return Producer.ServerUrl + text;
	}
}
