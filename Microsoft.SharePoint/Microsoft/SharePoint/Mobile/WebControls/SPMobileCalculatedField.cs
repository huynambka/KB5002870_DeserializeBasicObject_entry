using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200254E RID: 9550
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCalculatedField : SPMobileBaseFieldControl
	{
		// Token: 0x1700702A RID: 28714
		// (get) Token: 0x060176C6 RID: 95942 RVA: 0x008EF007 File Offset: 0x008ED207
		public SPFieldCalculated CalculatedField
		{
			get
			{
				return this.Field as SPFieldCalculated;
			}
		}

		// Token: 0x1700702B RID: 28715
		// (get) Token: 0x060176C7 RID: 95943 RVA: 0x008EF014 File Offset: 0x008ED214
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_calculatedfieldtextlimit";
			}
		}

		// Token: 0x060176C8 RID: 95944 RVA: 0x008EF01C File Offset: 0x008ED21C
		protected override Label CreateControlAsLabel()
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
