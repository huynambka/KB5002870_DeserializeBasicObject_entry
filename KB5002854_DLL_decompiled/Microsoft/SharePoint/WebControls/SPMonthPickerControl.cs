using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("SelectedDate")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMonthPickerControl : SPDatePickerControl
{
	private string _strCssFileName = "datepicker.css";

	protected override void InitDatePicker()
	{
		if (_datePicker == null)
		{
			_datePicker = new MonthPicker();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPContext sPContext = null;
		try
		{
			sPContext = SPContext.Current;
		}
		catch
		{
		}
		_dateOptions = new DateOptions(base.LocaleId.ToString(CultureInfo.InvariantCulture), base.Calendar, base.WorkWeek, base.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), base.HijriAdjustment.ToString(CultureInfo.InvariantCulture), base.TimeZone.ToString(), base.SelectedDate);
		InitDatePicker();
		_datePicker.DateTimeOptions = _dateOptions;
		_datePicker.LangId = base.LangId;
		if (sPContext != null && sPContext.IsDesignTime)
		{
			CssLink.RenderSingleCssLinkFromCssRef(output, null, _strCssFileName, bInDesign: true);
		}
		StringBuilder stringBuilder = new StringBuilder();
		_datePicker.RenderAsHtml(stringBuilder);
		output.Write(stringBuilder.ToString());
	}
}
