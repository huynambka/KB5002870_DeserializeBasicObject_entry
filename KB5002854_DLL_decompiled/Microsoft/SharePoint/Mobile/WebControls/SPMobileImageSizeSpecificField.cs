using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileImageSizeSpecificField : SPMobileComputedField
{
	public override int TextLengthLimit
	{
		get
		{
			string key = TextLengthLimitKey;
			if (IsView)
			{
				key = TextLengthLimitKeyForView;
			}
			return SPMobileUtility.GetMobileConfigValueAsInt(Web, key);
		}
	}

	protected override bool IsEllipsisRenderingText => true;

	protected override Control CreateControlForView()
	{
		string fieldName = "ImageWidth";
		string fieldName2 = "ImageHeight";
		bool flag = SPMobileUtility.IsValidField(Item, fieldName);
		bool flag2 = SPMobileUtility.IsValidField(Item, fieldName2);
		if (flag && flag2)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = Convert.ToString(Item[fieldName], invariantCulture);
			string text2 = Convert.ToString(Item[fieldName2], invariantCulture);
			if (!text.Equals("0"))
			{
				string text3 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileImageSize", text, text2);
				int textLengthLimit = TextLengthLimit;
				if (NeedEllipsisRendering)
				{
					text3 = SPMobileUtility.GetEllipsisString(text3, textLengthLimit);
				}
				LabelControl.Text = text3;
			}
		}
		return LabelControl;
	}
}
