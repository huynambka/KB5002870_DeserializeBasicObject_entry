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
public sealed class SPMobileEventsSimpleViewItemFieldIterator : SPMobileSimpleViewItemFieldIterator
{
	private SPField m_eventDateField;

	internal SPFieldDateTime EventDateField
	{
		get
		{
			if (m_eventDateField == null && View != null)
			{
				string text = "EventDate";
				if (View.ViewFields.Exists(text))
				{
					m_eventDateField = List.Fields.GetFieldByInternalName(text);
				}
			}
			return m_eventDateField as SPFieldDateTime;
		}
	}

	protected override void CreateChildControlsForListView()
	{
		if (EventDateField == null && base.LinkTitleField == null)
		{
			base.CreateChildControlsForListView();
			return;
		}
		string text = ((EventDateField != null) ? (GetDateTimeFieldValueAsText(EventDateField) + " ") : string.Empty);
		string text2 = GetFieldValueAsText(base.LinkTitleField);
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		if (!string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrEmpty(text2))
			{
				TryCreateFieldDirectionPanel((SPMobileTextDirection)SPMobileUtility.GetTextDirection(List.Direction));
				base.DirectionPanelChildren.Add(new LiteralText
				{
					Text = text,
					BreakAfter = false
				});
			}
			else
			{
				text2 = text;
			}
		}
		SPMobileStripLink navigationLink = GetNavigationLink(text2, dispFormUrl);
		base.DirectionPanelChildren.Add(navigationLink);
	}

	private string GetDateTimeFieldValueAsText(SPFieldDateTime field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		object value = Item["EventDate"];
		bool dateOnly = field.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
		SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(field);
		string text = SPMobileDateTimeCommon.FormatDate(value, Web, dateOnly, calendarType);
		if (string.IsNullOrEmpty(text))
		{
			text = SPResource.GetString(CultureInfo.CurrentCulture, "MobileListItemNoTitle");
		}
		return text;
	}
}
