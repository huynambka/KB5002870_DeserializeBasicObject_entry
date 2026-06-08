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

public class EditVisioServiceSettings : BasePage
{
	protected InputFormTextBox targetApplicationIdTextBox;

	protected InputFormTextBox maxDiagramSizeTextBox;

	protected InputFormTextBox maxRecalcDurationTextBox;

	protected InputFormTextBox maxCacheAgeTextBox;

	protected InputFormTextBox minCacheAgeTextBox;

	protected InputFormTextBox maxCacheSizeTextBox;

	protected InputFormRangeValidator maxCacheAgeRangeValidator;

	protected InputFormCustomValidator targetApplicationIdValidator;

	private Guid serviceApplicationId;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		((Page)(object)this).ViewStateUserKey = ((Page)(object)this).Session.SessionID;
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (((Page)(object)this).Request.QueryString.Count == 0 || ((Page)(object)this).Request.QueryString["appid"] == null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)0, HttpContext.Current);
		}
		serviceApplicationId = new Guid(((Page)(object)this).Request.QueryString["appid"].ToString());
		if (!((Control)(object)this).Page.IsPostBack)
		{
			Populate();
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (int.Parse(((TextBox)(object)minCacheAgeTextBox).Text, CultureInfo.InvariantCulture) > int.Parse(((TextBox)(object)maxCacheAgeTextBox).Text, CultureInfo.InvariantCulture))
		{
			((BaseValidator)(object)maxCacheAgeRangeValidator).IsValid = false;
		}
		if (((Control)(object)this).Page.IsValid)
		{
			ServiceSettings serviceSettings = GetServiceSettings();
			serviceSettings.MaxDiagramSize = checked(int.Parse(((TextBox)(object)maxDiagramSizeTextBox).Text, CultureInfo.InvariantCulture) * 1048576);
			serviceSettings.MaxRecalcDuration = int.Parse(((TextBox)(object)maxRecalcDurationTextBox).Text, CultureInfo.InvariantCulture);
			serviceSettings.MinDiagramCacheAge = int.Parse(((TextBox)(object)minCacheAgeTextBox).Text, CultureInfo.InvariantCulture);
			serviceSettings.MaxDiagramCacheAge = int.Parse(((TextBox)(object)maxCacheAgeTextBox).Text, CultureInfo.InvariantCulture);
			serviceSettings.MaxCacheSize = int.Parse(((TextBox)(object)maxCacheSizeTextBox).Text, CultureInfo.InvariantCulture);
			serviceSettings.DefaultSecureStoreTargetApplicationId = ((TextBox)(object)targetApplicationIdTextBox).Text;
			ConfigurationManagerContainer.Instance.ConfigurationManager[serviceApplicationId].SaveConfiguration();
			ConfigurationManagerContainer.Instance.ReInitialize();
			Redirect();
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		Redirect();
	}

	private void Redirect()
	{
		SPUtility.Redirect(string.Format(CultureInfo.InvariantCulture, "visioservicelanding.aspx?appid={0}", new object[1] { serviceApplicationId }), (SPRedirectFlags)0, HttpContext.Current);
	}

	private ServiceSettings GetServiceSettings()
	{
		ServiceSettings serviceSettings = ConfigurationManagerContainer.Instance.ConfigurationManager[serviceApplicationId].ServiceSettings;
		if (serviceSettings == null)
		{
			Redirect();
		}
		return serviceSettings;
	}

	private void Populate()
	{
		ServiceSettings serviceSettings = GetServiceSettings();
		((TextBox)(object)maxDiagramSizeTextBox).Text = (serviceSettings.MaxDiagramSize / 1048576).ToString(CultureInfo.InvariantCulture);
		((TextBox)(object)maxRecalcDurationTextBox).Text = serviceSettings.MaxRecalcDuration.ToString(CultureInfo.InvariantCulture);
		((TextBox)(object)minCacheAgeTextBox).Text = serviceSettings.MinDiagramCacheAge.ToString(CultureInfo.InvariantCulture);
		((TextBox)(object)maxCacheAgeTextBox).Text = serviceSettings.MaxDiagramCacheAge.ToString(CultureInfo.InvariantCulture);
		((TextBox)(object)maxCacheSizeTextBox).Text = serviceSettings.MaxCacheSize.ToString(CultureInfo.InvariantCulture);
		((TextBox)(object)targetApplicationIdTextBox).Text = serviceSettings.DefaultSecureStoreTargetApplicationId;
	}
}
