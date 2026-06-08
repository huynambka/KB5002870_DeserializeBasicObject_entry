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

public class VisioAddDataProvider : BasePage
{
	protected InputFormTextBox dataProviderIdTextBox;

	protected InputFormTextBox dataProviderTypeTextBox;

	protected InputFormTextBox dataProviderTypeDescriptionTextBox;

	protected InputFormCustomValidator customDataProviderIDValidator;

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
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		bool flag = false;
		foreach (TrustedDataProvider value in ConfigurationManagerContainer.Instance.ConfigurationManager[serviceApplicationId].TrustedDataProviders.Values)
		{
			if (value.DataProviderType == int.Parse(((TextBox)(object)dataProviderTypeTextBox).Text, CultureInfo.InvariantCulture) && string.Compare(value.DataProviderId, ((TextBox)(object)dataProviderIdTextBox).Text, StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			((BaseValidator)(object)customDataProviderIDValidator).IsValid = false;
			return;
		}
		TrustedDataProvider trustedDataProvider = new TrustedDataProvider();
		trustedDataProvider.DataProviderTypeDescription = ((TextBox)(object)dataProviderTypeDescriptionTextBox).Text;
		trustedDataProvider.DataProviderType = int.Parse(((TextBox)(object)dataProviderTypeTextBox).Text, NumberStyles.Integer, CultureInfo.InvariantCulture);
		trustedDataProvider.DataProviderId = ((TextBox)(object)dataProviderIdTextBox).Text;
		ConfigurationManagerContainer.Instance.ConfigurationManager[serviceApplicationId].TrustedDataProviders.Add(trustedDataProvider.Id, trustedDataProvider);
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
}
