using System;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceApplicationConnectPopupPage : GlobalAdminPageBase
{
	protected EncodedLiteral PageTitleLabel;

	protected EncodedLiteral PageTitleInTitleLabel;

	protected Label TitleLabel;

	protected Label TextLabel;

	protected virtual string Description
	{
		get
		{
			string result = null;
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "text");
			string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "message");
			if (!string.IsNullOrEmpty(value))
			{
				result = (value.Equals("SuccessfulConnectNonDefaultAssociations", StringComparison.OrdinalIgnoreCase) ? SuccessfulConnectNonDefaultAssociations : (value.Equals("SuccessfulConnectDefaultAssociations", StringComparison.OrdinalIgnoreCase) ? SuccessfulConnectDefaultAssociations : ((!value.Equals("FailedConnect", StringComparison.OrdinalIgnoreCase)) ? SPResource.GetString(value, new object[0]) : FailedConnect)));
			}
			else if (!string.IsNullOrEmpty(value2))
			{
				result = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value2);
			}
			return result;
		}
	}

	private string SuccessfulConnectNonDefaultAssociations
	{
		get
		{
			string applicationNameFromQueryString = ApplicationNameFromQueryString;
			string propertiesUrlFromQueryString = PropertiesUrlFromQueryString;
			string relativeUrl = "/_admin/vsgeneralsettings.aspx";
			if (string.IsNullOrEmpty(propertiesUrlFromQueryString))
			{
				return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ConnectApplication_SuccessfulConnectNoManageUrlNonDefaultAssociations", new object[0]), new object[2]
				{
					UnorderedApplicationList(applicationNameFromQueryString),
					GenerateLink(relativeUrl)
				});
			}
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ConnectApplication_SuccessfulConnectNonDefaultAssociations", new object[0]), new object[3]
			{
				UnorderedApplicationList(applicationNameFromQueryString),
				propertiesUrlFromQueryString,
				GenerateLink(relativeUrl)
			});
		}
	}

	private string SuccessfulConnectDefaultAssociations
	{
		get
		{
			string applicationNameFromQueryString = ApplicationNameFromQueryString;
			string propertiesUrlFromQueryString = PropertiesUrlFromQueryString;
			if (string.IsNullOrEmpty(propertiesUrlFromQueryString))
			{
				return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ConnectApplication_SuccessfulConnectNoManageUrlDefaultAssociations", new object[0]), new object[1] { UnorderedApplicationList(applicationNameFromQueryString) });
			}
			return string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ConnectApplication_SuccessfulConnectDefaultAssociations", new object[0]), new object[2]
			{
				UnorderedApplicationList(applicationNameFromQueryString),
				GenerateLink(propertiesUrlFromQueryString)
			});
		}
	}

	private string FailedConnect => string.Format(CultureInfo.CurrentCulture, SPResource.GetString("ConnectApplication_FailedToConnect", new object[0]), new object[2]
	{
		UnorderedApplicationList(ApplicationNameFromQueryString),
		ErrorMessageFromQueryString
	});

	private string ApplicationNameFromQueryString
	{
		get
		{
			string result = string.Empty;
			if (SPRequestParameterUtility.GetValue<string>(base.Request, "applicationname") != null)
			{
				result = HttpUtility.HtmlEncode(HttpUtility.UrlDecode(SPRequestParameterUtility.GetValue<string>(base.Request, "applicationname")));
			}
			return result;
		}
	}

	private string PropertiesUrlFromQueryString
	{
		get
		{
			string result = string.Empty;
			try
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(base.Request, "proxyId");
				if (value.HasValue)
				{
					SPPersistedObject obj = SPFarm.Local.GetObject(value.Value);
					SPServiceApplicationProxy val = (SPServiceApplicationProxy)(object)((obj is SPServiceApplicationProxy) ? obj : null);
					if ((SPPersistedObject)null != (SPPersistedObject)(object)val && val.PropertiesLink != null && val.PropertiesLink.Url != null)
					{
						result = HttpUtility.HtmlEncode(val.PropertiesLink.Url);
					}
				}
			}
			catch (FormatException)
			{
			}
			return result;
		}
	}

	private string ErrorMessageFromQueryString
	{
		get
		{
			string result = string.Empty;
			if (SPRequestParameterUtility.GetValue<string>(base.Request, "error") != null)
			{
				result = HttpUtility.HtmlEncode(HttpUtility.UrlDecode(SPRequestParameterUtility.GetValue<string>(base.Request, "error")));
			}
			return result;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((DialogMaster)Page.Master).OkButton.Click += BtnOK_Click;
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "pagetitle");
		if (value != null)
		{
			((Literal)(object)PageTitleLabel).Text = SPHttpUtility.HtmlEncode(SPResource.GetString(value, new object[0]));
			((Literal)(object)PageTitleInTitleLabel).Text = SPHttpUtility.HtmlEncode(SPResource.GetString(value, new object[0]));
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "title");
		if (value2 != null)
		{
			TitleLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(value2, new object[0]));
		}
		if (Description != null)
		{
			TextLabel.Text = SPHttpUtility.NoEncode(Description);
		}
		((DialogMaster)Page.Master).OkButton.Attributes.Add("onclick", "window.frameElement.commitPopup();");
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "ClientCancelButtonSuppressor", "document.getElementById('CancelButton').style.display = 'none';var cancelButton = document.getElementById('CancelButton');var cancelButtonTd = cancelButton.parentElement;cancelButtonTd.style.display = 'none';");
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("/_admin/ServiceApplications.aspx", (SPRedirectFlags)17, Context);
	}

	private static string UnorderedApplicationList(string name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<ul>");
		if (!string.IsNullOrEmpty(name))
		{
			stringBuilder.Append("<li>");
			stringBuilder.Append(name);
			stringBuilder.Append("</li>");
		}
		stringBuilder.Append("</ul>");
		return stringBuilder.ToString();
	}

	private static string GenerateLink(string relativeUrl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			if (SPContext.Current.Web != null)
			{
				Uri baseUri = new Uri(SPContext.Current.Web.Site.Url);
				Uri uri = new Uri(baseUri, relativeUrl);
				stringBuilder.Append("<a href=\"");
				stringBuilder.Append(uri.ToString());
				if (SPContext.Current.IsPopUI)
				{
					stringBuilder.Append("\" onclick=\"javascript:window.frameElement.cancelPopUp(); window.open('");
					stringBuilder.Append(uri.ToString());
					stringBuilder.Append("');\">");
				}
				else
				{
					stringBuilder.Append("\">");
				}
				stringBuilder.Append(uri.ToString());
				stringBuilder.Append("</a>");
			}
		}
		catch (UriFormatException)
		{
			stringBuilder.Append(relativeUrl);
		}
		return stringBuilder.ToString();
	}
}
