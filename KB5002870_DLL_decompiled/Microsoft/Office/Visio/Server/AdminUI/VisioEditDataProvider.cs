using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Visio.Server.AdminUI;

public class VisioEditDataProvider : BasePage
{
	protected InputFormTextBox dataProviderIdTextBox;

	protected InputFormTextBox dataProviderTypeTextBox;

	protected InputFormTextBox dataProviderTypeDescriptionTextBox;

	protected InputFormCustomValidator customDataProviderIDValidator;

	private Guid serviceApplicationId;

	private Guid dataproviderid;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		((Page)(object)this).ViewStateUserKey = ((Page)(object)this).Session.SessionID;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Page)(object)this).Request.QueryString.Count == 0 || ((Page)(object)this).Request.QueryString["appid"] == null || ((Page)(object)this).Request.QueryString["dpid"] == null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)0, HttpContext.Current);
		}
		serviceApplicationId = new Guid(((Page)(object)this).Request.QueryString["appid"].ToString());
		dataproviderid = new Guid(((Page)(object)this).Request.QueryString["dpid"].ToString());
		((WebControl)(object)dataProviderTypeTextBox).Enabled = false;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			Populate();
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		TrustedDataProvider dataProvider = GetDataProvider();
		dataProvider.DataProviderTypeDescription = ((TextBox)(object)dataProviderTypeDescriptionTextBox).Text;
		dataProvider.DataProviderType = int.Parse(((TextBox)(object)dataProviderTypeTextBox).Text, NumberStyles.Integer, CultureInfo.InvariantCulture);
		dataProvider.DataProviderId = ((TextBox)(object)dataProviderIdTextBox).Text;
		ConfigurationManagerContainer.Instance.ConfigurationManager[serviceApplicationId].SaveConfiguration();
		ConfigurationManagerContainer.Instance.ReInitialize();
		Redirect();
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		Redirect();
	}

	private void Redirect()
	{
		SPUtility.Redirect(string.Format(CultureInfo.InvariantCulture, "visiodataproviders.aspx?appid={0}", new object[1] { serviceApplicationId }), (SPRedirectFlags)0, HttpContext.Current);
	}

	private TrustedDataProvider GetDataProvider()
	{
		TrustedDataProvider trustedDataProvider = ConfigurationManagerContainer.Instance.ConfigurationManager[serviceApplicationId].TrustedDataProviders[dataproviderid];
		if (trustedDataProvider == null)
		{
			((BaseValidator)(object)customDataProviderIDValidator).IsValid = false;
			SPUtility.Redirect(string.Format(CultureInfo.InvariantCulture, "visiodataproviders.aspx?appid={0}", new object[1] { serviceApplicationId }), (SPRedirectFlags)0, HttpContext.Current);
		}
		return trustedDataProvider;
	}

	private void Populate()
	{
		TrustedDataProvider dataProvider = GetDataProvider();
		((TextBox)(object)dataProviderIdTextBox).Text = dataProvider.DataProviderId;
		((TextBox)(object)dataProviderTypeDescriptionTextBox).Text = dataProvider.DataProviderTypeDescription;
		((TextBox)(object)dataProviderTypeTextBox).Text = dataProvider.DataProviderType.ToString(CultureInfo.InvariantCulture);
	}
}
