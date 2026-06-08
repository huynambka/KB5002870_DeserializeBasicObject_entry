using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AggregationCustomizePage : WebAdminPageBase
{
	private class CalendarList
	{
		public string Id { get; set; }

		public string Title { get; set; }

		public CalendarView[] Views { get; set; }
	}

	private class CalendarView
	{
		public string Id { get; set; }

		public string Title { get; set; }

		public string Url { get; set; }
	}

	protected HyperLink CustomizeCalendarTitleLink;

	protected TextBox TxtFieldTitle;

	protected TextBox TxtFieldDescription;

	protected DropDownList DropDownListColor;

	protected DropDownList DropDownListSharePointList;

	protected DropDownList DropDownListSharePointListView;

	protected RadioButton RadioButtonSharePoint;

	protected RadioButton RadioButtonExchange;

	protected Button BtnOk;

	protected Button BtnDelete;

	protected TextBox TxtFieldSharePointWebUrl;

	protected TextBox TxtFieldOwaUrl;

	protected TextBox TxtFieldWebServiceUrl;

	protected InputFormRequiredFieldValidator FieldTitleValidator;

	protected CheckBox CheckboxAddToAlwaysShow;

	protected PlaceHolder ExchangeAggregationSection;

	protected PlaceHolder SharePointAggregationSection;

	protected InputFormSection NameAndType;

	protected InputFormSection OptionalSettings;

	protected InputFormCustomValidator WebUrlCustomValidator;

	protected Label CalendarColor;

	private SPList m_list;

	private ICalendarAccessorManager m_calAccessorManager;

	private ICalendarAccessor m_calAccessor;

	private CalendarList[] m_listsWithCalendarView;

	private static readonly Color[] DefaultCalenarColors = new Color[9]
	{
		Color.FromArgb(16709846),
		Color.FromArgb(13696956),
		Color.FromArgb(16706509),
		Color.FromArgb(13168895),
		Color.FromArgb(16763112),
		Color.FromArgb(12510719),
		Color.FromArgb(14739698),
		Color.FromArgb(14278113),
		Color.FromArgb(15921906)
	};

	protected override void CreateChildControls()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "List");
		if (guid.HasValue)
		{
			m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(guid.Value, true);
			InitializeDropDownListItems();
			SPView view = SPContext.Current.ViewContext.View;
			if (view == null)
			{
				throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "View" }));
			}
			m_calAccessorManager = CalendarService.GetAccessorManager(view);
			m_calAccessor = CreateCalendarAccessor();
			if (m_calAccessor == null)
			{
				throw new SPException();
			}
			if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "Id"))
			{
				InitializeControlsForEditMode();
			}
			else
			{
				TxtFieldSharePointWebUrl.Text = ((UnsecuredLayoutsPageBase)this).Web.Url;
				BtnDelete.Visible = false;
			}
			UpdateSelectedColorStyle(DropDownListColor.SelectedIndex);
			if (m_calAccessor.AccessorType == "SharePoint")
			{
				SharePointAggregationSection.Visible = true;
				ExchangeAggregationSection.Visible = false;
			}
			else
			{
				SharePointAggregationSection.Visible = false;
				ExchangeAggregationSection.Visible = true;
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				CustomizeCalendarTitleLink.NavigateUrl = SPHttpUtility.UrlPathEncode(m_list.DefaultViewUrl, true);
				CustomizeCalendarTitleLink.Text = SPHttpUtility.HtmlEncode(m_list.Title);
			}
			return;
		}
		throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "List" }));
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			UpdateSelectedColorStyle(DropDownListColor.SelectedIndex);
		}
	}

	private void InitializeDropDownListItems()
	{
		bool flag = false;
		if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel < 15)
		{
			string themeUrlForWeb = ThmxTheme.GetThemeUrlForWeb(((UnsecuredLayoutsPageBase)this).Web);
			if (!string.IsNullOrEmpty(themeUrlForWeb))
			{
				ThmxTheme val = ThmxTheme.Open(((UnsecuredLayoutsPageBase)this).Site, themeUrlForWeb);
				Color[] calendarColors = new Color[9]
				{
					val.AccentColor6.Shades[5],
					val.AccentColor5.Shades[5],
					val.AccentColor4.Shades[5],
					val.AccentColor3.Shades[5],
					val.AccentColor2.Shades[5],
					val.AccentColor1.Shades[5],
					val.DarkColor2.Shades[5],
					val.LightColor2.Shades[5],
					val.LightColor1.Shades[5]
				};
				UpdateListDropDownItems(calendarColors);
				flag = true;
			}
		}
		else
		{
			SPThemeInfo themeInfo = ((UnsecuredLayoutsPageBase)this).Web.ThemeInfo;
			if (themeInfo != null)
			{
				Color[] array = new Color[9];
				Color? themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent2");
				ref Color reference = ref array[0];
				reference = themeShadeColorByName ?? DefaultCalenarColors[0];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent1");
				ref Color reference2 = ref array[1];
				reference2 = themeShadeColorByName ?? DefaultCalenarColors[1];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent3");
				ref Color reference3 = ref array[2];
				reference3 = themeShadeColorByName ?? DefaultCalenarColors[2];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent4");
				ref Color reference4 = ref array[3];
				reference4 = themeShadeColorByName ?? DefaultCalenarColors[3];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent5");
				ref Color reference5 = ref array[4];
				reference5 = themeShadeColorByName ?? DefaultCalenarColors[4];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent6");
				ref Color reference6 = ref array[5];
				reference6 = themeShadeColorByName ?? DefaultCalenarColors[5];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent2-Darkest");
				ref Color reference7 = ref array[6];
				reference7 = themeShadeColorByName ?? DefaultCalenarColors[6];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent3-Darkest");
				ref Color reference8 = ref array[7];
				reference8 = themeShadeColorByName ?? DefaultCalenarColors[7];
				themeShadeColorByName = themeInfo.GetThemeShadeColorByName("ContentAccent4-Darkest");
				ref Color reference9 = ref array[8];
				reference9 = themeShadeColorByName ?? DefaultCalenarColors[8];
				UpdateListDropDownItems(array);
				flag = true;
			}
		}
		if (!flag)
		{
			UpdateListDropDownItems(DefaultCalenarColors);
		}
	}

	private void UpdateListDropDownItems(Color[] calendarColors)
	{
		int num = 0;
		foreach (ListItem item in DropDownListColor.Items)
		{
			string screenNameForColor = ThemeColor.GetScreenNameForColor(calendarColors[num]);
			item.Text = screenNameForColor + ", #" + string.Format(CultureInfo.InvariantCulture, "{0:x2}{1:x2}{2:x2}", new object[3]
			{
				calendarColors[num].R,
				calendarColors[num].G,
				calendarColors[num].B
			});
			item.Attributes.Add("title", item.Text);
			num++;
		}
	}

	private void InitializeControlsForEditMode()
	{
		//IL_0115: Expected O, but got Unknown
		TxtFieldTitle.Text = m_calAccessor.Title;
		TxtFieldDescription.Text = m_calAccessor.Description;
		CheckboxAddToAlwaysShow.Checked = m_calAccessor.ShowAlways;
		DropDownListColor.SelectedIndex = FindItemIndexWithValue(DropDownListColor, m_calAccessor.Color);
		if (m_calAccessor.AccessorType == "SharePoint")
		{
			try
			{
				RadioButtonSharePoint.Checked = true;
				TxtFieldSharePointWebUrl.Text = m_calAccessor.Properties[MashUpCalendarListAccessor.PropertyKey_WebUrl];
				string value = m_calAccessor.Properties[MashUpCalendarListAccessor.PropertyKey_ListId];
				string value2 = m_calAccessor.Properties[MashUpCalendarListAccessor.PropertyKey_ViewId];
				UpdateListDropDownList();
				DropDownListSharePointList.SelectedIndex = FindItemIndexWithValue(DropDownListSharePointList, value);
				UpdateListViewDropDownList();
				DropDownListSharePointListView.SelectedIndex = FindItemIndexWithValue(DropDownListSharePointListView, value2);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				((BaseValidator)(object)WebUrlCustomValidator).ErrorMessage = ((Exception)(object)ex2).Message;
				((BaseValidator)(object)WebUrlCustomValidator).IsValid = false;
			}
		}
		else
		{
			RadioButtonExchange.Checked = true;
			TxtFieldOwaUrl.Text = HttpUtility.HtmlEncode(m_calAccessor.LinkUrl);
			TxtFieldWebServiceUrl.Text = HttpUtility.HtmlEncode(m_calAccessor.Properties[ExchangeCalendarAccessor.PropertyKey_ServiceUrl]);
		}
		BtnDelete.Visible = true;
	}

	private ICalendarAccessor CreateCalendarAccessor()
	{
		ICalendarAccessor val = null;
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "Id");
		if (!guid.HasValue)
		{
			string text = (RadioButtonSharePoint.Checked ? "SharePoint" : "Exchange");
			return m_calAccessorManager.CreateAccessor(text);
		}
		return m_calAccessorManager.GetAccessorByID(guid.Value);
	}

	private CalendarList[] RetrieveListsWithCalendarView(string webUrl)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		SPWeb val = MashUpCalendarListAccessor.OpenWeb(webUrl, SPContext.Current.Site.WebApplication);
		try
		{
			List<CalendarList> list = new List<CalendarList>();
			if (val == null)
			{
				return list.ToArray();
			}
			SPView view = SPContext.Current.ViewContext.View;
			foreach (SPList item3 in (SPBaseCollection)val.Lists)
			{
				SPList val2 = item3;
				List<CalendarView> list2 = new List<CalendarView>();
				foreach (SPView item4 in (SPBaseCollection)val2.Views)
				{
					SPView val3 = item4;
					if (val3.Type.ToUpperInvariant() == "CALENDAR" && !val3.Hidden && view != null && !view.ID.Equals(val3.ID))
					{
						CalendarView calendarView = new CalendarView();
						calendarView.Id = val3.ID.ToString("B", CultureInfo.InvariantCulture);
						calendarView.Title = val3.Title;
						calendarView.Url = val.GetServerRelativeUrlFromUrl(val3.Url);
						CalendarView item = calendarView;
						list2.Add(item);
					}
				}
				if (list2.Count > 0)
				{
					CalendarList calendarList = new CalendarList();
					calendarList.Id = val2.ID.ToString("B", CultureInfo.InvariantCulture);
					calendarList.Title = val2.Title;
					calendarList.Views = list2.ToArray();
					CalendarList item2 = calendarList;
					list.Add(item2);
				}
			}
			return list.ToArray();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private int FindItemIndexWithValue(DropDownList list, string value)
	{
		int result = -1;
		for (int i = 0; i < list.Items.Count; i++)
		{
			if (list.Items[i].Value.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private CalendarList FindListFromId(string id)
	{
		m_listsWithCalendarView = RetrieveListsWithCalendarView(SPHttpUtility.UrlPathDecode(TxtFieldSharePointWebUrl.Text, false));
		CalendarList[] listsWithCalendarView = m_listsWithCalendarView;
		foreach (CalendarList calendarList in listsWithCalendarView)
		{
			if (calendarList.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
			{
				return calendarList;
			}
		}
		return null;
	}

	private void UpdateSelectedColorStyle(int selecteIndex)
	{
		string value = string.Empty;
		switch (selecteIndex)
		{
		case 0:
			value = "ms-acal-item ms-acal-color1";
			break;
		case 1:
			value = "ms-acal-item ms-acal-color2";
			break;
		case 2:
			value = "ms-acal-item ms-acal-color3";
			break;
		case 3:
			value = "ms-acal-item ms-acal-color4";
			break;
		case 4:
			value = "ms-acal-item ms-acal-color5";
			break;
		case 5:
			value = "ms-acal-item ms-acal-color6";
			break;
		case 6:
			value = "ms-acal-item ms-acal-color7";
			break;
		case 7:
			value = "ms-acal-item ms-acal-color8";
			break;
		case 8:
			value = "ms-acal-item ms-acal-color9";
			break;
		}
		CalendarColor.Attributes["class"] = value;
	}

	private void UpdateListDropDownList()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		m_listsWithCalendarView = RetrieveListsWithCalendarView(SPHttpUtility.UrlPathDecode(TxtFieldSharePointWebUrl.Text, false));
		if (m_listsWithCalendarView.Count() == 0)
		{
			throw new SPException(SPResource.GetString("CalendarAggregationListNotFound", new object[0]));
		}
		DropDownListSharePointList.Items.Clear();
		CalendarList[] listsWithCalendarView = m_listsWithCalendarView;
		foreach (CalendarList calendarList in listsWithCalendarView)
		{
			DropDownListSharePointList.Items.Add(new ListItem(calendarList.Title, calendarList.Id));
		}
	}

	private void UpdateListViewDropDownList()
	{
		CalendarList calendarList = FindListFromId(DropDownListSharePointList.SelectedItem.Value);
		if (calendarList != null)
		{
			DropDownListSharePointListView.Items.Clear();
			CalendarView[] views = calendarList.Views;
			foreach (CalendarView calendarView in views)
			{
				DropDownListSharePointListView.Items.Add(new ListItem(calendarView.Title, calendarView.Id));
			}
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		m_calAccessor.Title = TxtFieldTitle.Text;
		m_calAccessor.Description = TxtFieldDescription.Text;
		m_calAccessor.Color = DropDownListColor.SelectedItem.Value;
		m_calAccessor.ShowAlways = CheckboxAddToAlwaysShow.Checked;
		if (RadioButtonSharePoint.Checked)
		{
			m_calAccessor.AccessorType = "SharePoint";
			CalendarList calendarList = FindListFromId(DropDownListSharePointList.SelectedValue);
			CalendarView calendarView = null;
			CalendarView[] views = calendarList.Views;
			foreach (CalendarView calendarView2 in views)
			{
				if (calendarView2.Id.Equals(DropDownListSharePointListView.SelectedValue, StringComparison.OrdinalIgnoreCase))
				{
					calendarView = calendarView2;
					break;
				}
			}
			m_calAccessor.LinkUrl = calendarView.Url;
			m_calAccessor.Properties[MashUpCalendarListAccessor.PropertyKey_WebUrl] = SPHttpUtility.UrlPathDecode(TxtFieldSharePointWebUrl.Text, false);
			m_calAccessor.Properties[MashUpCalendarListAccessor.PropertyKey_ListId] = calendarList.Id;
			m_calAccessor.Properties[MashUpCalendarListAccessor.PropertyKey_ViewId] = calendarView.Id;
		}
		else
		{
			m_calAccessor.AccessorType = "Exchange";
			m_calAccessor.LinkUrl = TxtFieldOwaUrl.Text;
			m_calAccessor.Properties[ExchangeCalendarAccessor.PropertyKey_ServiceUrl] = TxtFieldWebServiceUrl.Text;
		}
		m_calAccessorManager.SaveAccessors();
		string text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Source");
		if (string.IsNullOrEmpty(text))
		{
			text = SPHttpUtility.UrlPathEncode(m_list.ParentWeb.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/aggregationsettings.aspx"), true, true) + "?List=" + SPHttpUtility.UrlKeyValueEncode(m_list.ID) + "&View=" + SPHttpUtility.UrlKeyValueEncode(SPContext.Current.ViewContext.View.ID);
		}
		SPUtility.Redirect(text, (SPRedirectFlags)64, ((Control)(object)this).Context);
	}

	protected void SharePointList_IndexChanged(object sender, EventArgs e)
	{
		UpdateListViewDropDownList();
	}

	protected void BtnSharePoint_Click(object sender, EventArgs e)
	{
		SharePointAggregationSection.Visible = true;
		ExchangeAggregationSection.Visible = false;
	}

	protected void BtnExchange_Click(object sender, EventArgs e)
	{
		SharePointAggregationSection.Visible = false;
		ExchangeAggregationSection.Visible = true;
	}

	protected void BtnResolve_Click(object sender, EventArgs e)
	{
		//IL_0037: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (string.IsNullOrEmpty(TxtFieldSharePointWebUrl.Text))
			{
				throw new SPException(SPResource.GetString("MissingRequiredField", new object[0]));
			}
			UpdateListDropDownList();
			UpdateListViewDropDownList();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((BaseValidator)(object)WebUrlCustomValidator).ErrorMessage = ((Exception)(object)ex2).Message;
			((BaseValidator)(object)WebUrlCustomValidator).IsValid = false;
		}
	}

	protected void BtnFind_Click(object sender, EventArgs e)
	{
		string emailAddress = GetEmailAddress();
		if (string.IsNullOrEmpty(emailAddress))
		{
			return;
		}
		Autodiscover.AutodiscoverResponseXml autodiscoverResponseXml = null;
		SecurityContext val = SecurityContext.RevertToSelf();
		try
		{
			int maxHops = 10;
			autodiscoverResponseXml = Autodiscover.Discover(emailAddress, null, ref maxHops, allowSelfSignedCerts: false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (autodiscoverResponseXml == null || autodiscoverResponseXml.ErrorResponse != null)
		{
			return;
		}
		string text = null;
		string text2 = null;
		Autodiscover.ProtocolXml[] protocol = autodiscoverResponseXml.OutlookData.Account.Protocol;
		Autodiscover.ProtocolXml[] array = protocol;
		foreach (Autodiscover.ProtocolXml protocolXml in array)
		{
			switch (protocolXml.Type.ToUpperInvariant())
			{
			case "EXCH":
				text2 = protocolXml.ASUrl;
				break;
			case "WEB":
			{
				for (int j = 0; j < protocolXml.OtherXml.Length; j++)
				{
					XmlNode xmlNode = protocolXml.OtherXml[j] as XmlNode;
					if (!(xmlNode.LocalName == "Internal") || xmlNode.NodeType != XmlNodeType.Element)
					{
						continue;
					}
					foreach (XmlNode childNode in xmlNode.ChildNodes)
					{
						if (childNode.NodeType == XmlNodeType.Element && childNode.LocalName == "OWAUrl")
						{
							text = childNode.InnerText;
							break;
						}
					}
				}
				break;
			}
			}
		}
		if (text != null && text2 != null)
		{
			TxtFieldWebServiceUrl.Text = HttpUtility.HtmlEncode(text2);
			TxtFieldOwaUrl.Text = HttpUtility.HtmlEncode(text);
		}
	}

	private string GetEmailAddress()
	{
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		if (currentUser == null)
		{
			return null;
		}
		return currentUser.Email;
	}

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		m_calAccessorManager.RemoveAccessor(m_calAccessor.Id);
		m_calAccessorManager.SaveAccessors();
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Source");
		SPUtility.Redirect(value, (SPRedirectFlags)64, ((Control)(object)this).Context);
	}
}
