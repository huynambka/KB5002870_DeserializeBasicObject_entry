using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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

	protected override MobileControl CreateControlForView()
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
				string text3 = SPResource.GetString("MobileImageSize", text, text2);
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
