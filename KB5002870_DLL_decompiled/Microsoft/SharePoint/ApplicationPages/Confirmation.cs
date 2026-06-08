using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class Confirmation : UnsecuredLayoutsPageBase
{
	protected Label lbPageDescription;

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		string value = (string)((Control)(object)this).Context.Items["ConfirmationText"];
		string text = string.Empty;
		if (string.IsNullOrEmpty(value))
		{
			text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ConfirmationID");
			if (string.IsNullOrEmpty(text))
			{
				text = "DefaultConfirmation";
			}
		}
		value = SPResource.GetString(text, new object[0]);
		lbPageDescription.Text = SPHttpUtility.HtmlEncode(value);
	}
}
