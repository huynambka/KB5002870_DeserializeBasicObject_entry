using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("45899BC5-1600-4fb9-A6D4-8494CDED8DC7")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:DateFilterWebPart")]
public sealed class DateFilterWebPart : UserInputFilterWebPart
{
	private DateTimeControl datePicker;

	private int offsetDefaultValue;

	private DateTime specificDefaultValue;

	private DateFilterDefaultValueKind defaultValueKind;

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	protected override bool AutoPostBack
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return datePicker.AutoPostBack;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			datePicker.AutoPostBack = value;
		}
	}

	[DefaultValue(0)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int OffsetDefaultValue
	{
		get
		{
			return offsetDefaultValue;
		}
		set
		{
			offsetDefaultValue = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public DateTime SpecificDefaultValue
	{
		get
		{
			return specificDefaultValue;
		}
		set
		{
			specificDefaultValue = value;
		}
	}

	[DefaultValue(DateFilterDefaultValueKind.None)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public DateFilterDefaultValueKind DefaultValueKind
	{
		get
		{
			return defaultValueKind;
		}
		set
		{
			defaultValueKind = value;
		}
	}

	[Browsable(false)]
	public override string FilterMainControlWidthPixels
	{
		get
		{
			return base.FilterMainControlWidthPixels;
		}
		set
		{
			base.FilterMainControlWidthPixels = value;
		}
	}

	[Browsable(false)]
	public override string DefaultValue
	{
		get
		{
			string result = null;
			switch (defaultValueKind)
			{
			case DateFilterDefaultValueKind.None:
				result = string.Empty;
				break;
			case DateFilterDefaultValueKind.Offset:
				result = FilterConversions.DateToString(DateTime.Today.AddDays(offsetDefaultValue));
				break;
			case DateFilterDefaultValueKind.Specific:
				result = FilterConversions.DateToString(specificDefaultValue);
				break;
			}
			return result;
		}
		set
		{
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DateOnly
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return datePicker.DateOnly;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			datePicker.DateOnly = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool AdjustDisplayToLocalTime
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return datePicker.UseTimeZoneAdjustment;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			datePicker.UseTimeZoneAdjustment = value;
		}
	}

	public DateFilterWebPart()
	{
		offsetDefaultValue = 0;
		specificDefaultValue = DateTime.Now.Date;
		defaultValueKind = DateFilterDefaultValueKind.None;
	}

	public override void ClearCachedState()
	{
		datePicker.ClearSelection();
		base.ClearCachedState();
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		controlCollection.Add(new DefaultDateEditor());
		ControlCollection controlCollection2 = customEditorPart.EnsureGrouping(StringResourceManager.GetString(LocStringId.Filters_AdvancedFilterOptionsCategoryLabel));
		controlCollection2.Add(new RequireSelectionEditor());
	}

	protected override string[] GetUserSelectedValues()
	{
		((Control)(object)this).EnsureChildControls();
		string[] result = null;
		datePicker.Validate();
		if (!datePicker.IsDateEmpty && datePicker.IsValid)
		{
			result = new string[1] { FilterConversions.DateToString(datePicker.SelectedDate) };
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		base.CreateChildControls();
		datePicker = new DateTimeControl();
		((Control)(object)datePicker).ID = "DateFilterPicker";
		datePicker.OnValueChangeClientScript = "SetApplyFiltersToActiveIfPresent();";
		InitializeDatePicker(datePicker);
		base.Controls.Add((Control)(object)datePicker);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		if (datePicker.IsDateEmpty && base.ShouldUseDefaultValues)
		{
			string[] effectiveDefaultValues = GetEffectiveDefaultValues();
			if (effectiveDefaultValues != null)
			{
				DateTime selectedDate = FilterConversions.StringToDate(effectiveDefaultValues[0]);
				if (selectedDate.CompareTo(DateTime.MaxValue) != 0)
				{
					datePicker.SelectedDate = selectedDate;
				}
			}
		}
		base.OnPreRender(e);
	}

	internal static void InitializeDatePicker(DateTimeControl datePicker)
	{
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		datePicker.LocaleId = checked((int)regionalSettings.LocaleId);
		datePicker.TimeZoneID = regionalSettings.TimeZone.ID;
		datePicker.UseTimeZoneAdjustment = false;
		datePicker.DateOnly = true;
		datePicker.HijriAdjustment = regionalSettings.AdjustHijriDays;
		datePicker.HoursMode24 = regionalSettings.Time24;
		datePicker.Calendar = (SPCalendarType)regionalSettings.CalendarType;
		datePicker.DatePickerFrameUrl = SPUrlUtility.CombineUrl(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder + "/iframe.aspx");
	}
}
