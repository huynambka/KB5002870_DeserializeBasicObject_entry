using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

public class ColleagueConfirmation : WebControl
{
	protected override void Render(HtmlTextWriter output)
	{
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "addedcolleagues");
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		int num = 0;
		string[] array = value.Split(',');
		string text = string.Empty;
		UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
		string[] array2 = array;
		foreach (string strAccountName in array2)
		{
			try
			{
				UserProfile userProfile = userProfileManager.GetUserProfile(strAccountName);
				if (num > 0)
				{
					text += StringResourceManager.GetString((LocStringId)3908);
				}
				text += userProfile.DisplayName;
				num = checked(num + 1);
			}
			catch (UserNotFoundException)
			{
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			string format = ((num > 1) ? StringResourceManager.GetString((LocStringId)7954) : StringResourceManager.GetString((LocStringId)7953));
			text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(text);
			format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
			output.Write("<div><img src=\"");
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.SharedImageUrl("addcolleagues_16.png")));
			output.Write("\"/>");
			output.Write("&nbsp;&nbsp;" + format);
			output.Write("</div>");
		}
	}
}
