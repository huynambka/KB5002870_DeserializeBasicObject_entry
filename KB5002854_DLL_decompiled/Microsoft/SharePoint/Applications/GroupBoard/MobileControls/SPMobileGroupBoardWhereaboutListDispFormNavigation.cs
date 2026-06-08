using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardWhereaboutListDispFormNavigation : SPMobileDispFormNavigation
{
	protected override string TextLengthLimitKey
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_VIEW)
			{
				return "mobile_fieldtextlimitforview";
			}
			return base.TextLengthLimitKey;
		}
	}

	protected override bool IsEllipsisRenderingText => true;

	public override string Text
	{
		get
		{
			string text = base.Text;
			if (string.IsNullOrEmpty(text))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string fieldName = "Name";
				if (SPMobileUtility.IsValidField(Item, fieldName))
				{
					string source = Convert.ToString(Item[fieldName], invariantCulture);
					text = ExtractUserName(source);
					if (NeedEllipsisRendering)
					{
						text = GetEllipsisString(text);
					}
				}
			}
			return text;
		}
		set
		{
			base.Text = value;
		}
	}

	internal string ExtractUserName(string source)
	{
		string text = ";#";
		string[] separator = new string[1] { text };
		StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
		int num = 2;
		string[] array = source.Split(separator, num, options);
		if (array.Length == num)
		{
			return array[num - 1];
		}
		return source;
	}
}
