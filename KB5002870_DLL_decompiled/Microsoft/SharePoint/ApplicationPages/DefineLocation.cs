using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DefineLocation : LayoutsPageBase
{
	protected TextBox LatitudeBox;

	protected TextBox LongitudeBox;

	protected Label ErrorLabel;

	protected double Latitude;

	protected double Longitude;

	public string Input_Latitude
	{
		get
		{
			return LatitudeBox.Text;
		}
		set
		{
			if (value != "null")
			{
				LatitudeBox.Text = Convert.ToString(Convert.ToDouble(value, CultureInfo.InvariantCulture), CultureInfo.CurrentCulture);
			}
			else
			{
				LatitudeBox.Text = string.Empty;
			}
		}
	}

	public string Input_Longitude
	{
		get
		{
			return LongitudeBox.Text;
		}
		set
		{
			if (value != "null")
			{
				LongitudeBox.Text = Convert.ToString(Convert.ToDouble(value, CultureInfo.InvariantCulture), CultureInfo.CurrentCulture);
			}
			else
			{
				LongitudeBox.Text = string.Empty;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			if (LatitudeBox != null)
			{
				LatitudeBox.Focus();
			}
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "latitude");
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "longitude");
			Input_Latitude = value;
			Input_Longitude = value2;
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string value = Input_Latitude.Trim();
		string value2 = Input_Longitude.Trim();
		if (string.IsNullOrEmpty(value) && string.IsNullOrEmpty(value2))
		{
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				((Control)(object)this).Page.Response.Clear();
				((Control)(object)this).Page.Response.Write("<script type='text/javascript'>window.frameElement.commonModalDialogClose(1, null);</script>");
				((Control)(object)this).Page.Response.End();
			}
			return;
		}
		try
		{
			Latitude = Convert.ToDouble(value, CultureInfo.CurrentCulture);
		}
		catch (FormatException)
		{
			Latitude = -99999.0;
		}
		catch (OverflowException)
		{
			Latitude = -99999.0;
		}
		if (Latitude < -90.0 || Latitude > 90.0)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "DefineLocation_Err_LatitudeLongitudeFormat", new object[0]));
			LatitudeBox.Focus();
			return;
		}
		try
		{
			Longitude = Convert.ToDouble(value2, CultureInfo.CurrentCulture);
		}
		catch (FormatException)
		{
			Longitude = -99999.0;
		}
		catch (OverflowException)
		{
			Longitude = -99999.0;
		}
		if (Longitude < -180.0 || Longitude >= 180.0)
		{
			ErrorLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "DefineLocation_Err_LatitudeLongitudeFormat", new object[0]));
			LongitudeBox.Focus();
			return;
		}
		string format = "<script type='text/javascript'>\r\n                        var ret = []; ret[0]=" + Convert.ToString(Latitude, CultureInfo.InvariantCulture) + "; ret[1]=" + Convert.ToString(Longitude, CultureInfo.InvariantCulture) + ";\r\n                        window.frameElement.commonModalDialogClose(1, ret);</script>";
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((Control)(object)this).Page.Response.Clear();
			((Control)(object)this).Page.Response.Write(string.Format(CultureInfo.InvariantCulture, format));
			((Control)(object)this).Page.Response.End();
		}
	}
}
