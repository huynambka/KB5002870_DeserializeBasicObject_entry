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
public sealed class SPMobileCalculatedField : SPMobileBaseFieldControl
{
	public SPFieldCalculated CalculatedField => Field as SPFieldCalculated;

	protected override string TextLengthLimitKey => "mobile_calculatedfieldtextlimit";

	protected override MobileControl CreateControlAsLabel()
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
