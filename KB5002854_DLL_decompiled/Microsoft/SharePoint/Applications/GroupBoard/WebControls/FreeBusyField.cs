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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FreeBusyField : BaseFieldControl
{
	private const string BODY_ONLOAD_SCRIPT14 = "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}";

	private const string BODY_ONLOAD_SCRIPT = "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} function _execFreeBusy() {{ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");}}\r\n_spBodyOnLoadFunctionNames.push('_execFreeBusy');  function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}";

	private const string CALENDAR_CSS = "calendarv4.css";

	private FreeBusyTableRenderer m_renderer;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsInInlineEditMode)
		{
			Visible = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
		DateOptions dateOpt = new DateOptions(regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)regionalSettings.CalendarType, SPUtility.BitsToString(regionalSettings.WorkDays, 7), (regionalSettings.FirstDayOfWeek >= 0) ? regionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (regionalSettings.TimeZone.ID >= 0) ? SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone).ToString() : null, "");
		m_renderer = new FreeBusyTableRenderer(dateOpt);
		m_renderer.Time24 = regionalSettings.Time24;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			CssRegistration.Register(this, "calendarv4.css");
		}
		ScriptLink.Register(this, Page, "entityeditor.js", localizable: false);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		FillControlIDs(dictionary);
		FillListViewIDs(dictionary);
		StringBuilder stringBuilder = new StringBuilder("{");
		bool flag = true;
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			if (!flag)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("{0}:'{1}'", item.Key, item.Value);
			flag = false;
		}
		stringBuilder.Append("}");
		if (Page != null)
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.UI.ApplicationPages.Calendar.js", localizable: false, defer: true);
			SPPageContentManager.RegisterStartupScript(Page, typeof(FreeBusyField), ClientID, string.Format(CultureInfo.InvariantCulture, SPUtility.IsCompatibilityLevel15Up ? "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} function _execFreeBusy() {{ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");}}\r\n_spBodyOnLoadFunctionNames.push('_execFreeBusy');  function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}" : "function _spFreeBusyInit(){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.create({0}); \r\n }} ExecuteOrDelayUntilScriptLoaded(_spFreeBusyInit, \"{1}\");function _spFreeBusySetEntities(ar){{\r\n   SP.UI.ApplicationPages.FreeBusyContainer.instance.setSelection(ar); \r\n }}", new object[2]
			{
				stringBuilder.ToString(),
				"SP.UI.ApplicationPages.Calendar.js"
			}));
		}
	}

	private void FillListViewIDs(Dictionary<string, string> parameters)
	{
		SPList list = base.List;
		SPViewCollection views = list.Views;
		string text = SPViewCollection.SPViewTypeToString(SPViewCollection.SPViewType.Calendar);
		for (int i = 0; i < views.Count; i++)
		{
			if (!(views[i].Type == text))
			{
				continue;
			}
			parameters["ViewId"] = views[i].ID.ToString("B");
			parameters["ListId"] = list.ID.ToString("B");
			parameters["ServiceUrl"] = CalendarContext.GetServiceUrl(list.ParentWeb);
			if (base.ControlMode == SPControlMode.Edit)
			{
				if (base.ItemContext.RecurrenceID != null)
				{
					parameters["ItemId"] = base.ItemContext.RecurrenceID;
				}
				else
				{
					parameters["ItemId"] = base.ItemId.ToString(CultureInfo.InvariantCulture);
				}
			}
			break;
		}
	}

	private void FillControlIDs(Dictionary<string, string> dict)
	{
		foreach (Control item in base.FieldControlCollection)
		{
			if (item is UserField userField && userField.Field.InternalName == "ParticipantsPicker")
			{
				dict[userField.Field.InternalName] = userField.PeoplePicker.ClientID;
			}
			if (item is FacilitiesField facilitiesField)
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		m_renderer.Render(output);
	}
}
