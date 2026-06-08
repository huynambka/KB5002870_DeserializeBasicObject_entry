using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.ApplicationPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimecardSettingsPage : LayoutsPageBase
{
	protected TextBox TxtListTitle;

	protected TextBox TxtListDescription;

	protected InputFormSection NavigationSection;

	protected RadioButton RadDisplayOnLeftYes;

	protected RadioButton RadDisplayOnLeftNo;

	protected TimeControl DtcOfficeStart;

	protected TimeControl DtcOfficeEnd;

	protected TimeControl DtcMidnightStart;

	protected TimeControl DtcMidnightEnd;

	protected TimeControl DtcMorningStart;

	protected TimeControl DtcMorningEnd;

	protected TimeControl DtcAfternoonStart;

	protected TimeControl DtcAfternoonEnd;

	protected TimeControl DtcStartTimeOfADay;

	protected DropDownList DdlEndOfMonth;

	protected DropDownList DdlTimeUnit;

	protected DropDownList DdlRestTimeUnit;

	protected RadioButton RadFlex;

	protected RadioButton RadNotFlex;

	protected RadioButton CalcDetailsYes;

	protected RadioButton CalcDetailsNo;

	protected TimeControl DtcCoreTimeStart;

	protected TimeControl DtcCoreTimeEnd;

	protected DropDownList DdlNonWorkDaysView;

	private ITimeCardSettings m_timeCardSettings;

	private IHolidayViews m_holidayViews;

	private ITimeBound m_coreBound;

	private ITimeBound m_officeBound;

	private ITimeBound m_midnightBound;

	private ITimeBound m_morningBound;

	private ITimeBound m_afternoonBound;

	internal ITimeCardSettings TimeCardSettings
	{
		get
		{
			if (m_timeCardSettings == null)
			{
				m_timeCardSettings = TimeCardSettings.Create(SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List").Value);
			}
			return m_timeCardSettings;
		}
	}

	internal IHolidayViews HolidayViews
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Invalid comparison between Unknown and I4
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			if (m_holidayViews == null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
				SPList val = null;
				foreach (SPList item in (SPBaseCollection)contextWeb.Lists)
				{
					SPList val2 = item;
					if ((int)val2.BaseTemplate == 421)
					{
						val = val2;
						break;
					}
				}
				if (val != null)
				{
					m_holidayViews = (IHolidayViews)new ConcreteHolidayViews(val);
				}
			}
			return m_holidayViews;
		}
	}

	public ITimeBound CoreBound
	{
		get
		{
			if (m_coreBound == null)
			{
				m_coreBound = new TimeBound(DtcCoreTimeStart, DtcCoreTimeEnd);
			}
			return m_coreBound;
		}
		set
		{
			m_coreBound = value;
		}
	}

	public ITimeBound OfficeBound
	{
		get
		{
			if (m_officeBound == null)
			{
				m_officeBound = new TimeBound(DtcOfficeStart, DtcOfficeEnd);
			}
			return m_officeBound;
		}
		set
		{
			m_officeBound = value;
		}
	}

	public ITimeBound MidnightBound
	{
		get
		{
			if (m_midnightBound == null)
			{
				m_midnightBound = new TimeBound(DtcMidnightStart, DtcMidnightEnd);
			}
			return m_midnightBound;
		}
		set
		{
			m_midnightBound = value;
		}
	}

	public ITimeBound MorningBound
	{
		get
		{
			if (m_morningBound == null)
			{
				m_morningBound = new TimeBound(DtcMorningStart, DtcMorningEnd);
			}
			return m_morningBound;
		}
		set
		{
			m_morningBound = value;
		}
	}

	public ITimeBound AfternoonBound
	{
		get
		{
			if (m_afternoonBound == null)
			{
				m_afternoonBound = new TimeBound(DtcAfternoonStart, DtcAfternoonEnd);
			}
			return m_afternoonBound;
		}
		set
		{
			m_afternoonBound = value;
		}
	}

	internal bool CalcDetails
	{
		get
		{
			return CalcDetailsYes.Checked;
		}
		set
		{
			CalcDetailsYes.Checked = value;
			CalcDetailsNo.Checked = !value;
			AfternoonBound.Enabled = value;
			CoreBound.Enabled = value;
			OfficeBound.Enabled = value;
			MidnightBound.Enabled = value;
			MorningBound.Enabled = value;
			DtcStartTimeOfADay.Enabled = value;
			RadFlex.Enabled = value;
			RadNotFlex.Enabled = value;
			if (value)
			{
				CoreTimeEnabled = RadFlex.Checked;
			}
		}
	}

	private bool CoreTimeEnabled
	{
		get
		{
			return CoreBound.Enabled;
		}
		set
		{
			if (value)
			{
				RadFlex.Checked = true;
				RadNotFlex.Checked = false;
			}
			else
			{
				RadFlex.Checked = false;
				RadNotFlex.Checked = true;
			}
			CoreBound.Enabled = value;
		}
	}

	private DateTime StartTimeOfADay
	{
		get
		{
			return DtcStartTimeOfADay.SelectedDate;
		}
		set
		{
			DtcStartTimeOfADay.SelectedDate = value;
		}
	}

	private void InitializeNonWorkingDaysView()
	{
		if (HolidayViews == null)
		{
			return;
		}
		string nonWorkingDaysView = TimeCardSettings.NonWorkingDaysView;
		DdlNonWorkDaysView.Items.Clear();
		foreach (HolidayView view in HolidayViews.Views)
		{
			ListItem item = new ListItem(view.Title, view.Id);
			DdlNonWorkDaysView.Items.Add(item);
			if (view.Id == nonWorkingDaysView)
			{
				DdlNonWorkDaysView.SelectedValue = nonWorkingDaysView;
			}
		}
	}

	private void InitializeControls()
	{
		TxtListTitle.Text = TimeCardSettings.ListName;
		TxtListDescription.Text = TimeCardSettings.ListDescription;
		RadDisplayOnLeftYes.Checked = TimeCardSettings.OnQuickLaunch;
		RadDisplayOnLeftNo.Checked = !TimeCardSettings.OnQuickLaunch;
		OfficeBound.SetBound(TimeCardSettings.OfficeStart, TimeCardSettings.OfficeEnd);
		MidnightBound.SetBound(TimeCardSettings.MidnightStart, TimeCardSettings.MidnightEnd);
		MorningBound.SetBound(TimeCardSettings.MorningStart, TimeCardSettings.MorningEnd);
		AfternoonBound.SetBound(TimeCardSettings.AfternoonStart, TimeCardSettings.AfternoonEnd);
		StartTimeOfADay = TimeCardSettings.StartTimeOfADay;
		try
		{
			DdlEndOfMonth.SelectedValue = TimeCardSettings.EndOfMonth.ToString(CultureInfo.InvariantCulture);
			DdlTimeUnit.SelectedValue = TimeCardSettings.TimeUnit.ToString(CultureInfo.InvariantCulture);
			DdlRestTimeUnit.SelectedValue = TimeCardSettings.RestTimeUnit.ToString(CultureInfo.InvariantCulture);
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		InitializeNonWorkingDaysView();
		CoreTimeEnabled = TimeCardSettings.Flex;
		CalcDetails = TimeCardSettings.CalcDetails;
		CoreBound.SetBound(TimeCardSettings.CoreTimeStart, TimeCardSettings.CoreTimeEnd);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).EnsureChildControls();
		if (!SPRequestParameterUtility.HasParameter(((Page)this).Request, "List"))
		{
			throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "List" }));
		}
		if (!SPRequestParameterUtility.HasParameter(((Page)this).Request, "Source"))
		{
			throw new SPException(SPResource.GetString("InvalidQueryString", new object[1] { "Source" }));
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			InitializeControls();
		}
		RadFlex.CheckedChanged += delegate
		{
			CoreTimeEnabled = RadFlex.Checked;
		};
		RadNotFlex.CheckedChanged += delegate
		{
			CoreTimeEnabled = RadFlex.Checked;
		};
		CalcDetailsYes.CheckedChanged += delegate
		{
			CalcDetails = CalcDetailsYes.Checked;
		};
		CalcDetailsNo.CheckedChanged += delegate
		{
			CalcDetails = CalcDetailsYes.Checked;
		};
	}

	public void SaveButtonClick(object sender, EventArgs e)
	{
		TimeCardSettings.ListName = TxtListTitle.Text;
		TimeCardSettings.ListDescription = TxtListDescription.Text;
		TimeCardSettings.OnQuickLaunch = RadDisplayOnLeftYes.Checked;
		TimeCardSettings.OfficeStart = DtcOfficeStart.SelectedDate;
		TimeCardSettings.OfficeEnd = DtcOfficeEnd.SelectedDate;
		TimeCardSettings.MidnightStart = DtcMidnightStart.SelectedDate;
		TimeCardSettings.MidnightEnd = DtcMidnightEnd.SelectedDate;
		TimeCardSettings.MorningStart = DtcMorningStart.SelectedDate;
		TimeCardSettings.MorningEnd = DtcMorningEnd.SelectedDate;
		TimeCardSettings.AfternoonStart = DtcAfternoonStart.SelectedDate;
		TimeCardSettings.AfternoonEnd = DtcAfternoonEnd.SelectedDate;
		TimeCardSettings.StartTimeOfADay = StartTimeOfADay;
		TimeCardSettings.EndOfMonth = Convert.ToInt32(DdlEndOfMonth.SelectedValue, CultureInfo.InvariantCulture);
		TimeCardSettings.TimeUnit = Convert.ToInt32(DdlTimeUnit.SelectedValue, CultureInfo.InvariantCulture);
		TimeCardSettings.RestTimeUnit = DdlRestTimeUnit.SelectedValue;
		TimeCardSettings.Flex = RadFlex.Checked;
		if (RadFlex.Checked)
		{
			TimeCardSettings.CoreTimeStart = DtcCoreTimeStart.SelectedDate;
			TimeCardSettings.CoreTimeEnd = DtcCoreTimeEnd.SelectedDate;
		}
		TimeCardSettings.CalcDetails = CalcDetails;
		TimeCardSettings.NonWorkingDaysView = DdlNonWorkDaysView.SelectedValue;
		TimeCardSettings.Update();
		SPUtility.Redirect(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source"), (SPRedirectFlags)0, ((Control)(object)this).Context);
	}
}
