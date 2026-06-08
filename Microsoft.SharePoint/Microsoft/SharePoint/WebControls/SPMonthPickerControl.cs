using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002263 RID: 8803
	[DefaultProperty("SelectedDate")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPMonthPickerControl : SPDatePickerControl
	{
		// Token: 0x060158E6 RID: 88294 RVA: 0x00845856 File Offset: 0x00843A56
		protected override void InitDatePicker()
		{
			if (this._datePicker == null)
			{
				this._datePicker = new MonthPicker();
			}
		}

		// Token: 0x060158E7 RID: 88295 RVA: 0x0084586C File Offset: 0x00843A6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPContext spcontext = null;
			try
			{
				spcontext = SPContext.Current;
			}
			catch
			{
			}
			this._dateOptions = new DateOptions(base.LocaleId.ToString(CultureInfo.InvariantCulture), base.Calendar, base.WorkWeek, base.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), base.HijriAdjustment.ToString(CultureInfo.InvariantCulture), base.TimeZone.ToString(), base.SelectedDate);
			this.InitDatePicker();
			this._datePicker.DateTimeOptions = this._dateOptions;
			this._datePicker.LangId = base.LangId;
			if (spcontext != null && spcontext.IsDesignTime)
			{
				CssLink.RenderSingleCssLinkFromCssRef(output, null, this._strCssFileName, true);
			}
			StringBuilder stringBuilder = new StringBuilder();
			this._datePicker.RenderAsHtml(stringBuilder);
			output.Write(stringBuilder.ToString());
		}

		// Token: 0x0400DEC2 RID: 57026
		private string _strCssFileName = "datepicker.css";
	}
}
