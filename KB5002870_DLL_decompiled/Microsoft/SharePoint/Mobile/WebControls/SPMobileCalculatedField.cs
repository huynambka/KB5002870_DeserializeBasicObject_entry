using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileCalculatedField : SPMobileBaseFieldControl
{
	public SPFieldCalculated CalculatedField => Field as SPFieldCalculated;

	protected override string TextLengthLimitKey => "mobile_calculatedfieldtextlimit";

	protected override Label CreateControlAsLabel()
	{
		string text = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (CalculatedField != null && CalculatedField.OutputType == SPFieldType.DateTime)
		{
			string[] separator = new string[1] { ";#" };
			int num = 2;
			StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
			string[] array = text.Split(separator, num, options);
			if (array.Length == num)
			{
				bool dateOnly = CalculatedField.DateFormat == SPDateTimeFieldFormatType.DateOnly;
				SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(SharePointContext);
				string text2 = SPMobileDateTimeCommon.FormatDate(array[1], Web, dateOnly, calendarType);
				if (text2.Equals("#VALUE!"))
				{
					text2 = array[1];
				}
				LabelControl.Text = SPMobileUtility.GetEllipsisString(text2, TextLengthLimit);
				return LabelControl;
			}
		}
		return base.CreateControlAsLabel();
	}
}
