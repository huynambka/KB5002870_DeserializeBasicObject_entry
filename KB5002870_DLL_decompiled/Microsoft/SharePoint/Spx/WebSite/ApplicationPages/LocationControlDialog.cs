using System;
using System.Collections;
using System.Resources;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebSite.Controls;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class LocationControlDialog : WebHostingDialogBase
{
	protected string countryInfoJS = string.Empty;

	protected override string ResourcePrefix => "LocationControlDialog";

	protected static string GetDefaultAddress()
	{
		return string.Empty;
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		SetupCountyList(GetCultureName());
		TextBox textBox = (TextBox)((Control)(object)this).Page.FindControl("Address");
		if (textBox != null)
		{
			textBox.Text = GetDefaultAddress();
		}
	}

	protected string GetExample(string countryCode)
	{
		string text = string.Empty;
		try
		{
			text = GetString("AddressExample." + countryCode);
			if (text == null || text.StartsWith("$Resources", StringComparison.Ordinal))
			{
				text = string.Empty;
			}
		}
		catch (MissingManifestResourceException)
		{
		}
		return text.Replace("\r\n", "<br />");
	}

	private void SetupCountyList(string cultureName)
	{
		DropDownList dropDownList = (DropDownList)((Control)(object)this).Page.FindControl("CountryRegion");
		if (dropDownList == null)
		{
			return;
		}
		ArrayList arrayList = null;
		string mapSource;
		arrayList = (((mapSource = LocationMapConfig.MapSource) == null || !(mapSource == "BingMaps")) ? MapPoint.GetCountries(cultureName) : BingMaps.GetCountries(cultureName));
		arrayList.Sort();
		dropDownList.DataValueField = "Code";
		dropDownList.DataTextField = "Name";
		dropDownList.DataSource = arrayList;
		dropDownList.DataBind();
		int num = cultureName.IndexOf("-", StringComparison.OrdinalIgnoreCase);
		if (cultureName != null && num != -1)
		{
			string selectedValue = cultureName.Substring(num + 1).ToUpperInvariant();
			dropDownList.SelectedValue = selectedValue;
		}
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var CountryInfo = {");
		foreach (MapPointCountry item in arrayList)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(item.Code);
			stringBuilder.Append(":{DataSource:'");
			stringBuilder.Append(item.DataSource);
			stringBuilder.Append("',Example:'");
			stringBuilder.Append(AntiXss.JavaScriptEncode(GetExample(item.Code), false));
			stringBuilder.Append("'}");
		}
		stringBuilder.Append("}");
		countryInfoJS = stringBuilder.ToString();
	}
}
