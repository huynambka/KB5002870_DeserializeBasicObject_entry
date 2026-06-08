using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002579 RID: 9593
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsSimpleViewItemFieldIterator : SPMobileSimpleViewItemFieldIterator
	{
		// Token: 0x060177EC RID: 96236 RVA: 0x008F39EC File Offset: 0x008F1BEC
		protected override void CreateChildControlsForListView()
		{
			if (this.EventDateField == null && base.LinkTitleField == null)
			{
				base.CreateChildControlsForListView();
				return;
			}
			string text = ((this.EventDateField != null) ? (this.GetDateTimeFieldValueAsText(this.EventDateField) + " ") : string.Empty);
			string text2 = base.GetFieldValueAsText(base.LinkTitleField);
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			if (!string.IsNullOrEmpty(text))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					base.TryCreateFieldDirectionPanel((SPMobileTextDirection)SPMobileUtility.GetTextDirection(this.List.Direction));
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
			SPMobileStripLink navigationLink = base.GetNavigationLink(text2, dispFormUrl);
			base.DirectionPanelChildren.Add(navigationLink);
		}

		// Token: 0x060177ED RID: 96237 RVA: 0x008F3ABC File Offset: 0x008F1CBC
		private string GetDateTimeFieldValueAsText(SPFieldDateTime field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			object obj = this.Item["EventDate"];
			bool flag = field.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			SPCalendarType calendarType = SPMobileDateTimeCommon.GetCalendarType(field);
			string text = SPMobileDateTimeCommon.FormatDate(obj, this.Web, flag, calendarType);
			if (string.IsNullOrEmpty(text))
			{
				text = SPResource.GetString(CultureInfo.CurrentCulture, "MobileListItemNoTitle", new object[0]);
			}
			return text;
		}

		// Token: 0x170070BF RID: 28863
		// (get) Token: 0x060177EE RID: 96238 RVA: 0x008F3B28 File Offset: 0x008F1D28
		internal SPFieldDateTime EventDateField
		{
			get
			{
				if (this.m_eventDateField == null && this.View != null)
				{
					string text = "EventDate";
					if (this.View.ViewFields.Exists(text))
					{
						this.m_eventDateField = this.List.Fields.GetFieldByInternalName(text);
					}
				}
				return this.m_eventDateField as SPFieldDateTime;
			}
		}

		// Token: 0x0400F202 RID: 61954
		private SPField m_eventDateField;
	}
}
