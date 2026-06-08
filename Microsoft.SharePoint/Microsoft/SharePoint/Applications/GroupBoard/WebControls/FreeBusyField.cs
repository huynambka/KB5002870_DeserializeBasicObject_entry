using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.ApplicationPages.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003578 RID: 13688
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FreeBusyField : BaseFieldControl
	{
		// Token: 0x0601FD76 RID: 130422 RVA: 0x00B09B12 File Offset: 0x00B07D12
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsInInlineEditMode)
			{
				this.Visible = false;
			}
		}

		// Token: 0x0601FD77 RID: 130423 RVA: 0x00B09B24 File Offset: 0x00B07D24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			DateOptions dateOptions = new DateOptions(regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)regionalSettings.CalendarType, SPUtility.BitsToString(regionalSettings.WorkDays, 7), (regionalSettings.FirstDayOfWeek >= 0U) ? regionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (regionalSettings.TimeZone.ID >= 0) ? SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone).ToString() : null, "");
			this.m_renderer = new FreeBusyTableRenderer(dateOptions);
			this.m_renderer.Time24 = regionalSettings.Time24;
		}

		// Token: 0x0601FD78 RID: 130424 RVA: 0x00B09BF0 File Offset: 0x00B07DF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				CssRegistration.Register(this, "calendarv4.css");
			}
			ScriptLink.Register(this, this.Page, "entityeditor.js", false);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			this.FillControlIDs(dictionary);
			this.FillListViewIDs(dictionary);
			StringBuilder stringBuilder = new StringBuilder("{");
			bool flag = true;
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.AppendFormat("{0}:'{1}'", keyValuePair.Key, keyValuePair.Value);
				flag = false;
			}
			stringBuilder.Append("}");
			if (this.Page != null)
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.UI.ApplicationPages.Calendar.js", false, true);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(FreeBusyField), this.ClientID, string.Format(CultureInfo.InvariantCulture, SPUtility.IsCompatibilityLevel15Up ? "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} function _execFreeBusy() {{ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");}}\r\n_spBodyOnLoadFunctionNames.push('_execFreeBusy');  function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}" : "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}", new object[]
				{
					stringBuilder.ToString(),
					"SP.UI.ApplicationPages.Calendar.js"
				}));
			}
		}

		// Token: 0x0601FD79 RID: 130425 RVA: 0x00B09D24 File Offset: 0x00B07F24
		private void FillListViewIDs(Dictionary<string, string> parameters)
		{
			SPList list = base.List;
			SPViewCollection views = list.Views;
			string text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Calendar);
			for (int i = 0; i < views.Count; i++)
			{
				if (views[i].Type == text)
				{
					parameters["ViewId"] = views[i].ID.ToString("B");
					parameters["ListId"] = list.ID.ToString("B");
					parameters["ServiceUrl"] = CalendarContext.GetServiceUrl(list.ParentWeb);
					if (base.ControlMode == SPControlMode.Edit)
					{
						if (base.ItemContext.RecurrenceID != null)
						{
							parameters["ItemId"] = base.ItemContext.RecurrenceID;
							return;
						}
						parameters["ItemId"] = base.ItemId.ToString(CultureInfo.InvariantCulture);
					}
					return;
				}
			}
		}

		// Token: 0x0601FD7A RID: 130426 RVA: 0x00B09E20 File Offset: 0x00B08020
		private void FillControlIDs(Dictionary<string, string> dict)
		{
			foreach (object obj in base.FieldControlCollection)
			{
				Control control = (Control)obj;
				UserField userField = control as UserField;
				if (userField != null && userField.Field.InternalName == "ParticipantsPicker")
				{
					dict[userField.Field.InternalName] = userField.PeoplePicker.ClientID;
				}
				FacilitiesField facilitiesField = control as FacilitiesField;
				if (facilitiesField != null)
				{
					HtmlButton htmlButton = (HtmlButton)facilitiesField.TemplateContainer.FindControl("AddButton");
					HtmlButton htmlButton2 = (HtmlButton)facilitiesField.TemplateContainer.FindControl("RemoveButton");
					Control control2 = facilitiesField.TemplateContainer.FindControl("SelectResult");
					Control control3 = facilitiesField.TemplateContainer.FindControl("SelectCandidate");
					Control control4 = facilitiesField.TemplateContainer.FindControl("MultiLookupPicker");
					if (htmlButton != null)
					{
						dict["AddButton"] = htmlButton.ClientID;
					}
					if (htmlButton2 != null)
					{
						dict["RemoveButton"] = htmlButton2.ClientID;
					}
					if (control2 != null)
					{
						dict["SelectResult"] = control2.ClientID;
					}
					if (control3 != null)
					{
						dict["SelectCandidate"] = control3.ClientID;
					}
					if (control4 != null)
					{
						dict["MultiLookupPicker"] = control4.ClientID;
					}
				}
			}
		}

		// Token: 0x0601FD7B RID: 130427 RVA: 0x00B09FA4 File Offset: 0x00B081A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.m_renderer.Render(output);
		}

		// Token: 0x04019FC5 RID: 106437
		private const string BODY_ONLOAD_SCRIPT14 = "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}";

		// Token: 0x04019FC6 RID: 106438
		private const string BODY_ONLOAD_SCRIPT = "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} function _execFreeBusy() {{ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");}}\r\n_spBodyOnLoadFunctionNames.push('_execFreeBusy');  function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}";

		// Token: 0x04019FC7 RID: 106439
		private const string CALENDAR_CSS = "calendarv4.css";

		// Token: 0x04019FC8 RID: 106440
		private FreeBusyTableRenderer m_renderer;
	}
}
