using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AggregationSettingsPage : LayoutsPageBase
{
	public class AggregationCalendar
	{
		public Guid Id { get; set; }

		public string Title { get; set; }

		public string Description { get; set; }

		public bool Visible { get; set; }

		public bool ShowAlways { get; set; }

		public string CustomizeUrl { get; set; }
	}

	protected ToolBarButton ToolBarNewCalendar;

	protected HyperLink AggregationSettingTitleLink;

	protected AggregationCalendar[] AggregationCalendars;

	protected bool CanUserManageAggregation;

	private ICalendarAccessorManager m_calAccessorManager;

	private SPList m_list;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPView view = SPContext.Current.ViewContext.View;
		if (view == null)
		{
			throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "View" }));
		}
		m_calAccessorManager = CalendarService.GetAccessorManager(view);
		SetPageTitleLink();
		string text = CreateCustomizationPageUrl();
		ToolBarNewCalendar.NavigateUrl = text;
		AggregationCalendars = RetrieveCurrentCalendars(text);
		CanUserManageAggregation = m_calAccessorManager.CanUserManageAggregation;
		if (!CanUserManageAggregation || m_calAccessorManager.AllAccessorIDs.Count() == 10)
		{
			((Control)(object)ToolBarNewCalendar).Visible = false;
		}
	}

	private AggregationCalendar[] RetrieveCurrentCalendars(string customizePageUrl)
	{
		List<AggregationCalendar> list = new List<AggregationCalendar>();
		foreach (Guid allAccessorID in m_calAccessorManager.AllAccessorIDs)
		{
			ICalendarAccessor accessorByID = m_calAccessorManager.GetAccessorByID(allAccessorID);
			AggregationCalendar aggregationCalendar = new AggregationCalendar();
			aggregationCalendar.Id = allAccessorID;
			aggregationCalendar.Title = accessorByID.Title;
			aggregationCalendar.Description = accessorByID.Description;
			aggregationCalendar.Visible = m_calAccessorManager.AvailableAccessorIDs.Contains(allAccessorID);
			aggregationCalendar.ShowAlways = accessorByID.ShowAlways;
			aggregationCalendar.CustomizeUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(customizePageUrl, "Id", allAccessorID);
			AggregationCalendar item = aggregationCalendar;
			list.Add(item);
		}
		return list.ToArray();
	}

	private string CreateCustomizationPageUrl()
	{
		List<string> list = new List<string>();
		list.Add("List");
		list.Add("View");
		string serverRelativeUrlFromUrl = ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/AggregationCustomize.aspx");
		serverRelativeUrlFromUrl = SPUtilityInternal.AppendQueryParametersToUrl(serverRelativeUrlFromUrl, (IEnumerable<string>)list, ((Page)this).Request.QueryString);
		return SPUtilityInternal.AppendQueryStringParameterToUrl(serverRelativeUrlFromUrl, "Source", ((UnsecuredLayoutsPageBase)this).CurrentRequestUrlAndQuery);
	}

	private void SetPageTitleLink()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List");
			if (!value.HasValue)
			{
				throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "List" }));
			}
			m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(value.Value, true);
			AggregationSettingTitleLink.NavigateUrl = SPHttpUtility.UrlPathEncode(m_list.DefaultViewUrl, true);
			AggregationSettingTitleLink.Text = SPHttpUtility.HtmlEncode(m_list.Title);
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		IList<Guid> list = new List<Guid>();
		foreach (Guid allAccessorID in m_calAccessorManager.AllAccessorIDs)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, allAccessorID.ToString("B", CultureInfo.InvariantCulture), (SPRequestParameterSource)1);
			if (string.IsNullOrEmpty(value))
			{
				list.Add(allAccessorID);
			}
		}
		m_calAccessorManager.UpdateExcludeAccessorIDs((IEnumerable<Guid>)list);
		string text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (string.IsNullOrEmpty(text))
		{
			text = SPHttpUtility.UrlPathEncode(m_list.DefaultViewUrl, true);
		}
		SPUtility.Redirect(text, (SPRedirectFlags)64, ((Control)(object)this).Context);
	}
}
