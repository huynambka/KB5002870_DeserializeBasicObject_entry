using System;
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
		if (!string.IsNullOrEmpty(text))
		{
			TryCreateFieldDirectionPanel(SPMobileUtility.GetTextDirection(List.Direction));
			base.DirectionPanelChildren.Add(new LiteralText
			{
				Text = text,
				BreakAfter = false
			});
		}
		string fieldValueAsText = GetFieldValueAsText(base.LinkTitleField);
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		SPMobileLink navigationLink = GetNavigationLink(fieldValueAsText, dispFormUrl, breakAfter: false);
		navigationLink.Direction = SPMobileUtility.GetTextDirection(List.Direction);
		base.DirectionPanelChildren.Add(navigationLink);
		if (SPMobileUtility.GetBooleanFieldValue(Item, "fRecurrence"))
		{
			if (SPMobileUtility.IsExceptionItem(Item))
			{
				base.DirectionPanelChildren.Add(new Image
				{
					ImageUrl = SPMobileUtility.ItemMobileRecurrentExceptionIcon,
					BreakAfter = false
				});
			}
			else
			{
				base.DirectionPanelChildren.Add(new Image
				{
					ImageUrl = SPMobileUtility.ItemMobileRecurrentIcon,
					BreakAfter = false
				});
			}
		}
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
			text = SPResource.GetString("MobileListItemNoTitle");
		}
		return text;
	}
}
