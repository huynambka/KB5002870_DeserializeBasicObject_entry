using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class HtmlTransAdminPage : ApplicationsManagementPage
{
	protected const string strLoadBalancerObjName = "HtmlTrLoadBalancer";

	protected const int minFileSizeLimit = 0;

	protected const int maxFileSizeLimit = 9999;

	protected const int minCacheSizeLimit = 1;

	protected const int maxCacheSizeLimit = 100000;

	protected TextBox TxtHtmlTrLBPath;

	protected TextBox TxtHtmlTrMaxCacheSize;

	protected TextBox TxtHtmlTrMaxSize;

	protected TextBox TxtHtmlTrTimeout;

	protected CheckBox ChkHtmlTrOn;

	protected RequiredFieldValidator ReqValTranServPath;

	protected CustomValidator CusValTranServPath;

	protected CustomValidator CusValMaxSize;

	protected CustomValidator CusValMaxCacheSize;

	protected RequiredFieldValidator ReqValTimeout;

	protected CustomValidator CusValTimeout;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		try
		{
			SPHtmlTransformSettings htmlTransformSettings = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>().HtmlTransformSettings;
			TxtHtmlTrTimeout.Text = SPHttpUtility.NoEncode(htmlTransformSettings.Timeout.TotalSeconds.ToString(CultureInfo.InvariantCulture));
			TxtHtmlTrMaxSize.Text = SPHttpUtility.NoEncode(htmlTransformSettings.MaximumFileSize.ToString(CultureInfo.InvariantCulture));
			TxtHtmlTrMaxCacheSize.Text = SPHttpUtility.NoEncode(htmlTransformSettings.MaximumCacheSize.ToString(CultureInfo.InvariantCulture));
			ChkHtmlTrOn.Checked = htmlTransformSettings.Enabled;
			string text = htmlTransformSettings.ServerLocation;
			if (text.EndsWith("/HtmlTrLoadBalancer"))
			{
				text = text.Substring(0, text.Length - "HtmlTrLoadBalancer".Length - 1);
			}
			TxtHtmlTrLBPath.Text = SPHttpUtility.NoEncode(text);
		}
		catch
		{
			ChkHtmlTrOn.Checked = false;
		}
		SetRequiredFieldValidatorStates(ChkHtmlTrOn.Checked);
	}

	public override void Validate()
	{
		SetRequiredFieldValidatorStates(ChkHtmlTrOn.Checked);
		base.Validate();
	}

	private void SetRequiredFieldValidatorStates(bool fEnabled)
	{
		ReqValTranServPath.Enabled = fEnabled;
		ReqValTimeout.Enabled = fEnabled;
	}

	protected void CusValTranServPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		bool isValid = false;
		try
		{
			if (ChkHtmlTrOn.Checked)
			{
				string uriString = StandardizeTranServPath(TxtHtmlTrLBPath.Text);
				Uri uri = new Uri(uriString);
				if (uri.Scheme == "http" || uri.Scheme == "https")
				{
					isValid = true;
				}
			}
			else
			{
				isValid = true;
			}
		}
		catch
		{
		}
		e.IsValid = isValid;
	}

	protected void CusValMaxCacheSize_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		bool flag = false;
		try
		{
			if (ChkHtmlTrOn.Checked)
			{
				string s = TxtHtmlTrMaxCacheSize.Text.Trim();
				int num = int.Parse(s);
				if (num >= 1 && num <= 100000)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		catch
		{
		}
		if (!flag)
		{
			CusValMaxCacheSize.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("HtmltransadminErrorInvalidCacheSize", new object[2]
			{
				1.ToString("N0", base.Web.Locale.NumberFormat),
				100000.ToString("N0", base.Web.Locale.NumberFormat)
			}));
		}
		e.IsValid = flag;
	}

	protected void CusValMaxSize_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		bool flag = false;
		try
		{
			if (ChkHtmlTrOn.Checked)
			{
				string s = TxtHtmlTrMaxSize.Text.Trim();
				int num = int.Parse(s);
				if (num > 0 && num <= 9999)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		catch
		{
		}
		if (!flag)
		{
			CusValMaxSize.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("HtmltransadminErrorInvalidFileSize", new object[2]
			{
				0.ToString("N0", base.Web.Locale.NumberFormat),
				9999.ToString("N0", base.Web.Locale.NumberFormat)
			}));
		}
		e.IsValid = flag;
	}

	protected void CusValTimeout_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		bool isValid = false;
		try
		{
			if (ChkHtmlTrOn.Checked)
			{
				string s = TxtHtmlTrTimeout.Text.Trim();
				int num = int.Parse(s);
				if (num >= 3 && num <= 600)
				{
					isValid = true;
				}
			}
			else
			{
				isValid = true;
			}
		}
		catch
		{
		}
		e.IsValid = isValid;
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
			SPHtmlTransformSettings htmlTransformSettings = value.HtmlTransformSettings;
			string serverLocation = StandardizeTranServPath(TxtHtmlTrLBPath.Text);
			string s = TxtHtmlTrMaxCacheSize.Text.Trim();
			string s2 = TxtHtmlTrMaxSize.Text.Trim();
			string s3 = TxtHtmlTrTimeout.Text.Trim();
			bool flag = ChkHtmlTrOn.Checked;
			if (flag)
			{
				htmlTransformSettings.Timeout = new TimeSpan(0, 0, int.Parse(s3));
				htmlTransformSettings.ServerLocation = serverLocation;
				htmlTransformSettings.MaximumCacheSize = int.Parse(s);
				htmlTransformSettings.MaximumFileSize = int.Parse(s2);
			}
			htmlTransformSettings.Enabled = flag;
			((SPPersistedObject)value).Update();
			RedirectToApplicationManagementPage();
		}
	}

	private string StandardizeTranServPath(string strTranServPath)
	{
		string text = strTranServPath.Trim();
		Uri uri;
		try
		{
			uri = new Uri(text);
		}
		catch
		{
			if (text.StartsWith("http"))
			{
				return "";
			}
			text = "http://" + text;
			try
			{
				uri = new Uri(text);
			}
			catch
			{
				return "";
			}
		}
		if (uri.IsDefaultPort && text.IndexOf(uri.Host + ":" + uri.Port) < 0)
		{
			return uri.Scheme + "://" + uri.Host + ":8093" + uri.AbsolutePath.TrimEnd('/') + "/HtmlTrLoadBalancer";
		}
		return uri.Scheme + "://" + uri.Host + ":" + uri.Port + uri.AbsolutePath.TrimEnd('/') + "/HtmlTrLoadBalancer";
	}
}
