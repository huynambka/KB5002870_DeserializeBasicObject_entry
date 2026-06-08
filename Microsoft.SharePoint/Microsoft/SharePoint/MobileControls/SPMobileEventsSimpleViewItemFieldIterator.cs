using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002623 RID: 9763
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsSimpleViewItemFieldIterator : SPMobileSimpleViewItemFieldIterator
	{
		// Token: 0x06017C0A RID: 97290 RVA: 0x00903AE4 File Offset: 0x00901CE4
		protected override void CreateChildControlsForListView()
		{
			if (this.EventDateField == null && base.LinkTitleField == null)
			{
				base.CreateChildControlsForListView();
				return;
			}
			string text = ((this.EventDateField != null) ? (this.GetDateTimeFieldValueAsText(this.EventDateField) + " ") : string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				base.TryCreateFieldDirectionPanel(SPMobileUtility.GetTextDirection(this.List.Direction));
				base.DirectionPanelChildren.Add(new LiteralText
				{
					Text = text,
					BreakAfter = false
				});
			}
			string fieldValueAsText = base.GetFieldValueAsText(base.LinkTitleField);
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			SPMobileLink navigationLink = base.GetNavigationLink(fieldValueAsText, dispFormUrl, false);
			navigationLink.Direction = SPMobileUtility.GetTextDirection(this.List.Direction);
			base.DirectionPanelChildren.Add(navigationLink);
			if (SPMobileUtility.GetBooleanFieldValue(this.Item, "fRecurrence"))
			{
				if (SPMobileUtility.IsExceptionItem(this.Item))
				{
					base.DirectionPanelChildren.Add(new Image
					{
						ImageUrl = SPMobileUtility.ItemMobileRecurrentExceptionIcon,
						BreakAfter = false
					});
					return;
				}
				base.DirectionPanelChildren.Add(new Image
				{
					ImageUrl = SPMobileUtility.ItemMobileRecurrentIcon,
					BreakAfter = false
				});
			}
		}

		// Token: 0x06017C0B RID: 97291 RVA: 0x00903C30 File Offset: 0x00901E30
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
				text = SPResource.GetString("MobileListItemNoTitle", new object[0]);
			}
			return text;
		}

		// Token: 0x1700728D RID: 29325
		// (get) Token: 0x06017C0C RID: 97292 RVA: 0x00903C98 File Offset: 0x00901E98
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

		// Token: 0x0400F2DD RID: 62173
		private SPField m_eventDateField;
	}
}
