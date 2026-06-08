using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PictureLibraryInfoPage : LayoutsPageBase
{
	protected Label LblTitle;

	protected Label LblDescription;

	protected HyperLink HplLibrary;

	protected HyperLink HplBackImg;

	protected HyperLink HplBackText;

	protected override void OnLoad(EventArgs e)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		SPList val = null;
		try
		{
			Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "list").Value;
			string value2 = SPRequestParameterUtility.GetValue(((Page)this).Request, "reason", new string[3] { "editing", "uploading", "noclient" }, StringComparison.Ordinal);
			val = (SPList)(object)(((LayoutsPageBase)this).PageTarget = (ISecurableObject)(SPPictureLibrary)((UnsecuredLayoutsPageBase)this).Web.Lists[value]);
			string text = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(val.DefaultViewUrl);
			if (!((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
				if (value3 != null && value3 != "")
				{
					text = text + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode(value3);
				}
			}
			else
			{
				text = "javascript:window.frameElement.commitPopup();";
			}
			switch (value2)
			{
			case "editing":
				LblTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("infopage_L_TitleEditing_Text", new object[0]));
				LblDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("infopage_editing", new object[0]));
				break;
			case "uploading":
				LblTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("infopage_L_TitleUploading_Text", new object[0]));
				LblDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("infopage_uploading", new object[0]));
				break;
			case "noclient":
				LblTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("infopage_L_TitleNoclient_Text", new object[0]));
				LblDescription.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("infopage_noclient", new object[0]));
				break;
			default:
				throw new ArgumentException();
			}
			HplBackText.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("infopage_backto", new object[1] { val.Title }));
			HplBackText.NavigateUrl = text;
			HplBackImg.NavigateUrl = text;
			HplLibrary.NavigateUrl = text;
			HplLibrary.Text = SPHttpUtility.HtmlEncode(val.Title);
		}
		catch
		{
			SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.Site.Url, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}
}
