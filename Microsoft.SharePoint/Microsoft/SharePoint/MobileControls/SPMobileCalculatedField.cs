using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002605 RID: 9733
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileCalculatedField : SPMobileBaseFieldControl
	{
		// Token: 0x17007217 RID: 29207
		// (get) Token: 0x06017B1B RID: 97051 RVA: 0x008FFCFC File Offset: 0x008FDEFC
		public SPFieldCalculated CalculatedField
		{
			get
			{
				return this.Field as SPFieldCalculated;
			}
		}

		// Token: 0x17007218 RID: 29208
		// (get) Token: 0x06017B1C RID: 97052 RVA: 0x008FFD09 File Offset: 0x008FDF09
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_calculatedfieldtextlimit";
			}
		}

		// Token: 0x06017B1D RID: 97053 RVA: 0x008FFD10 File Offset: 0x008FDF10
		protected override MobileControl CreateControlAsLabel()
		{
			string text = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (this.CalculatedField != null && this.CalculatedField.OutputType == SPFieldType.DateTime)
			{
				string[] array = new string[] { ";#" };
				int num = 2;
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				string[] array2 = text.Split(array, num, stringSplitOptions);
				if (array2.Length == num)
				{
					bool flag = this.CalculatedField.DateFormat == SPDateTimeFieldFormatType.DateOnly;
					SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(this.SharePointContext);
					string text2 = SPMobileDateTimeCommon.FormatDate(array2[1], this.Web, flag, calendarType);
					if (text2.Equals("#VALUE!"))
					{
						text2 = array2[1];
					}
					this.LabelControl.Text = SPMobileUtility.GetEllipsisString(text2, this.TextLengthLimit);
					return this.LabelControl;
				}
			}
			return base.CreateControlAsLabel();
		}
	}
}
