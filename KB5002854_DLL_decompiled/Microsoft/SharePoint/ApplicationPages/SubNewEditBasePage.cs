using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MobileMessage;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class SubNewEditBasePage : LayoutsPageBase
{
	private const int cFrequencies = 3;

	private const string StartupTemplate = "\r\n            var sendUrl = document.getElementById('{0}');\r\n            if (sendUrl != null)\r\n            {{\r\n                sendUrl.disabled = !({2} && {3});\r\n            }}\r\n\r\n            var alertFrequencies = document.getElementById('{1}'); // radiolist.\r\n            var inputs = alertFrequencies.getElementsByTagName('input');\r\n                     \r\n            if ({3})\r\n            {{\r\n                for (var i=0; i<inputs.length; i++)\r\n                {{\r\n                    if (inputs[i].value != 0) // non-immediate\r\n                    {{\r\n                        inputs[i].disabled = {2};\r\n                    }}\r\n                }}\r\n            }}\r\n\r\n            if ({2})\r\n            {{\r\n                inputs[0].checked = true;\r\n            }}                 \r\n        ";

	protected SPList m_List;

	protected SPListItem m_Item;

	protected DropDownList DdlWeekDay;

	protected DropDownList DdlHour;

	protected HtmlInputHidden hdnAlwaysNotify;

	private uint m_FirstDayOfWeek;

	private bool isDocumentLibrary;

	protected internal string strToken_Me = "Type\\s*=\\s*\"(Integer)?\"[^>]*>[^>]*<UserID[^>]*/>";

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)549755813888L;

	protected int SelectedWeekDay
	{
		get
		{
			if (DdlWeekDay != null)
			{
				return (DdlWeekDay.SelectedIndex + (int)m_FirstDayOfWeek) % 7;
			}
			return 0;
		}
		set
		{
			if (DdlWeekDay != null)
			{
				DdlWeekDay.SelectedIndex = (value - (int)m_FirstDayOfWeek + 7) % 7;
			}
		}
	}

	protected abstract string PageName { get; }

	protected virtual bool AllowEventTypeHiding => false;

	protected virtual bool IsEditEnabled => true;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		m_FirstDayOfWeek = SPContext.Current.RegionalSettings.FirstDayOfWeek;
	}

	protected void ProcessQueryString(out string strSubId, out string strMatchId, out string strTitle, out string strViewId, out bool bListItem, out string strAlertTemplateName, out bool bFolder)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Invalid comparison between Unknown and I4
		bFolder = false;
		strSubId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Alert", (SPRequestParameterSource)2);
		if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "List"))
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "List", (SPRequestParameterSource)2);
			if (!guid.HasValue)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			m_List = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid.Value];
		}
		strMatchId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "MatchId", (SPRequestParameterSource)2);
		strViewId = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "View", (SPRequestParameterSource)2);
		strTitle = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Title", (SPRequestParameterSource)2);
		strAlertTemplateName = string.Empty;
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ATName", (SPRequestParameterSource)2);
			if (value != null)
			{
				strAlertTemplateName = value;
			}
		}
		catch (Exception)
		{
		}
		if (!SPRequestParameterUtility.HasParameter(((Page)this).Request, "ID"))
		{
			bListItem = false;
			if (m_List != null)
			{
				((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_List;
			}
		}
		else
		{
			bListItem = true;
			string text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ID", (SPRequestParameterSource)2);
			int num = text.IndexOf(".1.");
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			if (m_List == null)
			{
				throw new InvalidOperationException(SPResource.GetString("NotInList", new object[0]));
			}
			m_Item = m_List.GetItemById(result);
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_Item;
			bFolder = (int)m_Item.FileSystemObjectType == 1;
			bListItem = !bFolder;
			if ((!((Page)this).IsPostBack || ((Control)(object)this).ViewState["ATName"] == null) && bFolder)
			{
				if (!m_Item.Folder.ServerRelativeUrl.EndsWith("/"))
				{
					((Control)(object)this).ViewState["RootFolder"] = m_Item.Folder.ServerRelativeUrl + "/";
				}
				else
				{
					((Control)(object)this).ViewState["RootFolder"] = m_Item.Folder.ServerRelativeUrl;
				}
			}
		}
		if (((Page)this).IsPostBack && ((Control)(object)this).ViewState["ATName"] != null)
		{
			return;
		}
		string[] allKeys = ((Page)this).Request.QueryString.AllKeys;
		foreach (string text2 in allKeys)
		{
			if (text2 != null && text2.StartsWith("P_", StringComparison.Ordinal))
			{
				((Control)(object)this).ViewState[text2] = ((Page)this).Request.QueryString[text2];
			}
		}
		string[] allKeys2 = ((Page)this).Request.Form.AllKeys;
		foreach (string text3 in allKeys2)
		{
			if (text3 != null && text3.StartsWith("P_", StringComparison.Ordinal))
			{
				((Control)(object)this).ViewState[text3] = ((Page)this).Request.Form[text3];
			}
		}
		if (!bListItem && SPRequestParameterUtility.HasParameter(((Page)this).Request, "RootFolder"))
		{
			string text4 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "RootFolder");
			if (!text4.EndsWith("/"))
			{
				text4 += "/";
			}
			((Control)(object)this).ViewState["RootFolder"] = text4;
		}
	}

	protected internal string ExpandTokens(SPAlert a, string f)
	{
		return Regex.Replace(f, strToken_Me, "Type=\"string\">" + ((SPPrincipal)a.User).Name, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}

	private SPAlertFilterEncodeResult ValidateFilter(string strFilterXml)
	{
		if (m_List == null)
		{
			return (SPAlertFilterEncodeResult)1;
		}
		return (SPAlertFilterEncodeResult)m_List.ParentWeb.Request.ValidateSubscriptionFilter(strFilterXml);
	}

	protected internal string GetFilter(SPView v)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (v == null || v.Query == null || v.Query.IndexOf("<DateRangesOverlap>") > 0)
		{
			return null;
		}
		string result = null;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<Query>" + v.Query + "</Query>");
		XmlNode xmlNode = xmlDocument.SelectSingleNode("Query/Where");
		if (xmlNode != null)
		{
			SPAlertFilterEncodeResult val = ValidateFilter(xmlNode.InnerXml);
			if ((int)val == 1)
			{
				result = "<Query>" + xmlNode.InnerXml + "</Query>";
			}
			else
			{
				SPAlert.HandleFilterEncodingrror(val, xmlNode.InnerXml, false);
			}
		}
		return result;
	}

	private static void LoadDeliveryChannelSettings(XmlNode parentNode, DeliveryChannelSettings channelSettings)
	{
		if (parentNode == null)
		{
			return;
		}
		XmlNode xmlNode = parentNode.Attributes["SelectedChannel"];
		if (xmlNode != null)
		{
			int num = int.Parse(xmlNode.Value.Trim().Substring(2), NumberStyles.HexNumber);
			if (num == 1 || num == 2)
			{
				channelSettings.SelectedChannel = (SPAlertDeliveryChannels)num;
			}
		}
		xmlNode = parentNode.Attributes["VisibleChannels"];
		if (xmlNode != null)
		{
			int num2 = int.Parse(xmlNode.Value.Trim().Substring(2), NumberStyles.HexNumber);
			if ((num2 & 3) != 0)
			{
				channelSettings.VisibleChannels = num2;
			}
		}
		xmlNode = parentNode.Attributes["SendUrlInSms"];
		if (xmlNode != null)
		{
			channelSettings.SendUrlInSms = SPUtility.StsCompareStrings("True", xmlNode.Value);
		}
	}

	protected static bool InitValuesFromTemplateXml(SPAlertTemplate at, out string defaultTitle, out string[] filterTitles, out string[] filters, out DeliveryChannelSettings channelSettings, out string[] eventTypeTitles, out string[] eventTypes, out bool eventTypesVisible, out bool filtersVisible, out bool frequencyVisible, out bool alwaysNotify, out SPAlertFrequency defaultFrequency, out int defaultEventTypeIndex, out DateTime defaultAlertTime, out bool frequencyTimeVisible, out bool[] frequenciesVisible)
	{
		bool flag = true;
		eventTypesVisible = true;
		filtersVisible = true;
		frequencyVisible = true;
		frequencyTimeVisible = true;
		string[] array = new string[3] { "ShowImmediate", "ShowDaily", "ShowWeekly" };
		frequenciesVisible = new bool[3] { true, true, true };
		eventTypeTitles = null;
		eventTypes = null;
		defaultTitle = null;
		defaultFrequency = (SPAlertFrequency)0;
		defaultEventTypeIndex = 0;
		defaultAlertTime = DateTime.Now;
		alwaysNotify = false;
		channelSettings = new DeliveryChannelSettings();
		filterTitles = new string[2];
		filterTitles[0] = SPResource.GetString("AlertsAlertFilterNone", new object[0]);
		filterTitles[1] = SPResource.GetString("AlertsAlertFilterView", new object[0]);
		filters = new string[2];
		if ((SPPersistedObject)(object)at == (SPPersistedObject)null)
		{
			return true;
		}
		try
		{
			string localizedXml = at.GetLocalizedXml((uint)Thread.CurrentThread.CurrentUICulture.LCID);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(localizedXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("AlertTemplate/Filters");
			if (xmlNode != null)
			{
				int count = xmlNode.ChildNodes.Count;
				filterTitles = new string[count + 2];
				filterTitles[0] = SPResource.GetString("AlertsAlertFilterNone", new object[0]);
				filterTitles[count + 1] = SPResource.GetString("AlertsAlertFilterView", new object[0]);
				filters = new string[count + 2];
				for (int i = 1; i <= count; i++)
				{
					XmlNode xmlNode2 = xmlNode.ChildNodes[i - 1];
					filterTitles[i] = xmlNode2.SelectSingleNode("FriendlyName").InnerText.Trim();
					filters[i] = xmlNode2.SelectSingleNode("Query").OuterXml;
					flag &= !string.IsNullOrEmpty(filterTitles[i]) && !string.IsNullOrEmpty(filters[i]);
				}
				XmlNode xmlNode3 = xmlNode.Attributes["IsVisible"];
				filtersVisible = xmlNode3 != null && SPUtility.StsCompareStrings("True", xmlNode3.Value);
			}
			xmlNode = xmlDocument.SelectSingleNode("AlertTemplate/DeliveryChannels");
			LoadDeliveryChannelSettings(xmlNode, channelSettings);
			xmlNode = xmlDocument.SelectSingleNode("AlertTemplate/EventTypes");
			if (xmlNode != null)
			{
				int count2 = xmlNode.ChildNodes.Count;
				if (count2 > 0)
				{
					eventTypeTitles = new string[count2];
					eventTypes = new string[count2];
					for (int j = 0; j < count2; j++)
					{
						XmlNode xmlNode4 = xmlNode.ChildNodes[j];
						eventTypeTitles[j] = xmlNode4.InnerText.Trim();
						eventTypes[j] = int.Parse(xmlNode4.Attributes["Mask"].Value.Substring(2), NumberStyles.HexNumber).ToString(CultureInfo.InvariantCulture);
						if (xmlNode4.Attributes["Selected"] != null && SPUtility.StsCompareStrings("True", xmlNode4.Attributes["Selected"].Value))
						{
							defaultEventTypeIndex = j;
						}
						flag &= !string.IsNullOrEmpty(eventTypeTitles[j]) && !string.IsNullOrEmpty(eventTypes[j]);
					}
				}
				XmlNode xmlNode5 = xmlNode.Attributes["IsVisible"];
				eventTypesVisible = xmlNode5 != null && SPUtility.StsCompareStrings("True", xmlNode5.Value);
			}
			xmlNode = xmlDocument.SelectSingleNode("AlertTemplate");
			if (xmlNode != null)
			{
				if (xmlNode.Attributes["DefaultTitle"] != null)
				{
					defaultTitle = xmlNode.Attributes["DefaultTitle"].Value;
				}
				XmlNode xmlNode6 = xmlNode.Attributes["AlwaysNotify"];
				alwaysNotify = xmlNode6 != null && SPUtility.StsCompareStrings("True", xmlNode6.Value);
			}
			xmlNode = xmlDocument.SelectSingleNode("AlertTemplate/Frequency");
			if (xmlNode != null)
			{
				frequencyVisible = SPUtility.StsCompareStrings("True", xmlNode.Attributes["IsVisible"].Value);
				XmlAttribute xmlAttribute = xmlNode.Attributes["DefaultFrequency"];
				if (xmlAttribute != null && xmlAttribute.Value == "Daily")
				{
					defaultFrequency = (SPAlertFrequency)1;
				}
				else if (xmlAttribute != null && xmlAttribute.Value == "Weekly")
				{
					defaultFrequency = (SPAlertFrequency)2;
				}
				xmlAttribute = xmlNode.Attributes["DefaultTime"];
				defaultAlertTime = DateTime.Now;
				if (xmlAttribute != null)
				{
					string value = xmlAttribute.Value;
					defaultAlertTime = DateTime.Parse(value);
				}
				xmlAttribute = xmlNode.Attributes["ShowTime"];
				if (xmlAttribute != null)
				{
					frequencyTimeVisible = SPUtility.StsCompareStrings("True", xmlAttribute.Value);
				}
				for (int k = 0; k < 3; k++)
				{
					xmlAttribute = xmlNode.Attributes[array[k]];
					if (xmlAttribute != null)
					{
						frequenciesVisible[k] = SPUtility.StsCompareStrings("True", xmlAttribute.Value);
					}
				}
			}
		}
		catch (Exception)
		{
			flag = false;
		}
		return flag;
	}

	protected internal SPAlertTemplate GetAlertTemplate(SPAlert sub, string strAlertTemplateName, SPList list, SPAlertDeliveryChannels deliveryChannels)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
		contextWeb.AllowUnsafeUpdates = true;
		SPAlertTemplate val = null;
		SPAlertTemplateCollection val2 = new SPAlertTemplateCollection((SPWebService)((SPPersistedObject)contextSite.WebApplication).Parent);
		try
		{
			if (!string.IsNullOrEmpty(strAlertTemplateName))
			{
				val = ((SPPersistedObjectCollection<SPAlertTemplate>)(object)val2)[strAlertTemplateName];
			}
			else if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "ATName"))
			{
				val = ((SPPersistedObjectCollection<SPAlertTemplate>)(object)val2)[SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ATName")];
			}
			else if (sub != null && (SPPersistedObject)(object)sub.AlertTemplate != (SPPersistedObject)null)
			{
				val = sub.AlertTemplate;
			}
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null && list != null)
			{
				if ((int)deliveryChannels == 1)
				{
					val = list.AlertTemplate;
				}
				if ((int)deliveryChannels == 2)
				{
					val = list.SmsAlertTemplate;
				}
			}
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				val = val2.GetDefaultTemplateOnBaseListType((SPListTemplateType)100, deliveryChannels);
			}
		}
		catch
		{
		}
		finally
		{
			contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return val;
	}

	private void PopulateWeekHourLists()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		SPContext current = SPContext.Current;
		SPRegionalSettings regionalSettings = current.RegionalSettings;
		DateOptions val = new DateOptions(regionalSettings.LocaleId.ToString(), (SPCalendarType)regionalSettings.CalendarType, (string)null, regionalSettings.FirstDayOfWeek.ToString(), (string)null, (string)null, (string)null);
		m_FirstDayOfWeek = regionalSettings.FirstDayOfWeek;
		string[] dayNames = val.DayNames;
		int num = dayNames.Length;
		for (int i = 0; i < num; i++)
		{
			DdlWeekDay.Items.Add(new ListItem(dayNames[(i + regionalSettings.FirstDayOfWeek) % num], i.ToString(CultureInfo.InvariantCulture)));
		}
		DdlHour.DataSource = val.GetHoursString(regionalSettings.Time24, true);
		DdlHour.DataBind();
	}

	protected void InitForm(bool fSubNew, EncodedLiteral LabelPageTitle, Control CtlSendTo1, RadioButton rdo_EmailDC, EncodedLiteral elEmailAddr, RadioButton rdo_SmsDC, TextBox tbMobileAddr, CheckBox cbSendUrlInSms, ListControl LCtlEventType, ListControl LCtlAlertFreq, ListControl LCtlAlertFilter, Control CtlEventTypes, Control CtlFilters, Control CtlFrequency, Control CtlFrequencyTime, Control CtlListViewFilters, TextBox TextTitle, ListControl LCtlView)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Invalid comparison between Unknown and I4
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Invalid comparison between Unknown and I4
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected I4, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected I4, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected O, but got Unknown
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Expected I4, but got Unknown
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Expected I4, but got Unknown
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).Page.SetFocus(TextTitle);
		string strAlertTemplateName = string.Empty;
		string[] filterTitles = null;
		string[] filters = null;
		string[] eventTypeTitles = null;
		string[] eventTypes = null;
		ProcessQueryString(out var strSubId, out var _, out var strTitle, out var strViewId, out var bListItem, out strAlertTemplateName, out var _);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPUser currentUser = contextWeb.CurrentUser;
		SPAlert val;
		if (strSubId != null)
		{
			Guid guid = default(Guid);
			if (!SPUtility.TryParseGuid(strSubId, ref guid))
			{
				throw new SPException(SPResource.GetString("AlertsAlertNotFound", new object[0]));
			}
			val = currentUser.Alerts[guid];
		}
		else
		{
			val = null;
		}
		SPAlertTemplate alertTemplate = GetAlertTemplate(val, strAlertTemplateName, m_List, (SPAlertDeliveryChannels)1);
		((Control)(object)this).ViewState["ATName"] = ((SPPersistedObject)alertTemplate).Id.ToString();
		InitValuesFromTemplateXml(alertTemplate, out var defaultTitle, out filterTitles, out filters, out var channelSettings, out eventTypeTitles, out eventTypes, out var eventTypesVisible, out var filtersVisible, out var frequencyVisible, out var alwaysNotify, out var defaultFrequency, out var defaultEventTypeIndex, out var defaultAlertTime, out var frequencyTimeVisible, out var frequenciesVisible);
		if (string.IsNullOrEmpty(strTitle))
		{
			strTitle = defaultTitle;
		}
		hdnAlwaysNotify.Value = (alwaysNotify ? "True" : "False");
		bool flag = eventTypeTitles == null || eventTypeTitles.Length == 0;
		int num = 4;
		if (eventTypes != null)
		{
			num = eventTypes.Length;
		}
		else
		{
			eventTypeTitles = new string[4];
			eventTypes = new string[4]
			{
				(-1).ToString(CultureInfo.InvariantCulture),
				1.ToString(CultureInfo.InvariantCulture),
				2.ToString(CultureInfo.InvariantCulture),
				4.ToString(CultureInfo.InvariantCulture)
			};
		}
		InitSendToCtrl(CtlSendTo1, fSubNew, strAlertTemplateName);
		isDocumentLibrary = m_List != null && (int)m_List.BaseType == 1;
		RadioButtonList rdoAlertFreq = LCtlAlertFreq as RadioButtonList;
		InitDCControls(contextWeb, val, channelSettings, rdo_EmailDC, elEmailAddr, rdo_SmsDC, tbMobileAddr, cbSendUrlInSms, rdoAlertFreq, LCtlEventType, LCtlAlertFilter);
		if (!bListItem)
		{
			if (flag)
			{
				eventTypeTitles[0] = SPResource.GetString("AlertAllChanges", new object[0]);
				eventTypeTitles[1] = SPResource.GetString("AlertListAddChanges", new object[0]);
				eventTypeTitles[2] = SPResource.GetString("AlertListModifyChanges", new object[0]);
				eventTypeTitles[3] = SPResource.GetString("AlertListDeleteChanges", new object[0]);
			}
			SPEventType[] allowedEventTypes = GetAllowedEventTypes(strAlertTemplateName);
			for (int i = 0; i < num; i++)
			{
				SPEventType val2 = (SPEventType)int.Parse(eventTypes[i], CultureInfo.InvariantCulture);
				if ((int)val2 == 4080 || (AllowEventTypeHiding && allowedEventTypes != null && !allowedEventTypes.Contains(val2)))
				{
					continue;
				}
				ListItem listItem = new ListItem();
				listItem.Text = eventTypeTitles[i];
				listItem.Value = eventTypes[i];
				if (strSubId != null)
				{
					if (eventTypes[i] == ((int)val.EventType).ToString(CultureInfo.InvariantCulture))
					{
						listItem.Selected = true;
					}
				}
				else if (i == defaultEventTypeIndex)
				{
					listItem.Selected = true;
				}
				if (isDocumentLibrary)
				{
					listItem.Attributes.Add("onclick", "ValidateAlertFilterForEventType()");
				}
				LCtlEventType.Items.Add(listItem);
			}
		}
		else
		{
			eventTypesVisible = false;
			for (int i = 0; i < num; i++)
			{
				if (eventTypeTitles[i] != null && !(eventTypes[i] == 4080.ToString(CultureInfo.InvariantCulture)))
				{
					ListItem listItem = new ListItem();
					listItem.Text = eventTypeTitles[i];
					listItem.Value = eventTypes[i];
					if (eventTypes[i] == ((strSubId == null) ? (-1).ToString(CultureInfo.InvariantCulture) : ((int)val.EventType).ToString(CultureInfo.InvariantCulture)))
					{
						listItem.Selected = true;
					}
					LCtlEventType.Items.Add(listItem);
				}
			}
		}
		PopulateWeekHourLists();
		string text = null;
		int num2 = 0;
		int selectedIndex = 0;
		if (val != null && !string.IsNullOrEmpty(((StringDictionary)(object)val.Properties)["viewId"]))
		{
			strViewId = ((StringDictionary)(object)val.Properties)["viewId"];
		}
		if (m_List != null)
		{
			foreach (SPView item in (SPBaseCollection)m_List.Views)
			{
				SPView val3 = item;
				if (!val3.Hidden && !string.IsNullOrEmpty(val3.Title) && !string.IsNullOrEmpty(GetFilter(val3)))
				{
					LCtlView.Items.Add(new ListItem(val3.Title, val3.ID.ToString()));
					if (val3.ID.ToString() == strViewId)
					{
						text = val3.Title;
						selectedIndex = LCtlView.Items.Count - 1;
					}
				}
			}
		}
		LCtlView.Enabled = LCtlView.Items.Count > 0;
		string text2 = ((val == null) ? ((m_List == null) ? strTitle : GenerateTitle(SPResource.GetString("AlertsAlertTitleDefault", new object[0]), m_List.Title, m_Item, text)) : val.Title);
		if (!string.IsNullOrEmpty(text2))
		{
			if (text2.Length > SPGlobal.MAX_DIRNAME_LENGTH)
			{
				TextTitle.Text = text2.Substring(0, SPGlobal.MAX_DIRNAME_LENGTH);
			}
			else
			{
				TextTitle.Text = text2;
			}
		}
		((Literal)(object)LabelPageTitle).Text = ((strSubId == null) ? SPResource.GetString("AlertNewAlert", new object[1] { text2 }) : SPResource.GetString("AlertEditAlert", new object[1] { text2 }));
		for (int j = 0; j < filterTitles.Length; j++)
		{
			string text3 = filters[j];
			ListItem listItem2 = new ListItem(filterTitles[j], text3);
			if (!string.IsNullOrEmpty(text3) && isDocumentLibrary && FilterQueryHasUnsupportedFieldsForDelete(text3))
			{
				listItem2.Attributes.Add("nodelete", "1");
			}
			LCtlAlertFilter.Items.Add(listItem2);
		}
		if (val != null)
		{
			if (!string.IsNullOrEmpty(((StringDictionary)(object)val.Properties)["FilterIndex"]))
			{
				num2 = int.Parse(((StringDictionary)(object)val.Properties)["FilterIndex"], CultureInfo.InvariantCulture);
			}
			if (text == null)
			{
				if (num2 == LCtlAlertFilter.Items.Count - 1)
				{
					num2 = 0;
				}
				((StringDictionary)(object)val.Properties)["viewId"] = "";
			}
		}
		DdlHour.SelectedIndex = defaultAlertTime.Hour;
		SelectedWeekDay = (int)defaultAlertTime.DayOfWeek;
		if (strSubId == null)
		{
			LCtlAlertFreq.SelectedIndex = (int)defaultFrequency;
		}
		else
		{
			LCtlAlertFreq.SelectedIndex = (int)val.AlertFrequency;
		}
		if (strSubId != null)
		{
			string text4 = ((StringDictionary)(object)val.Properties)["EventTypeIndex"];
			if (text4 != null)
			{
				LCtlEventType.SelectedIndex = int.Parse(text4, CultureInfo.InvariantCulture);
			}
			if ((int)val.AlertFrequency != 0)
			{
				DdlHour.SelectedIndex = val.AlertTime.Hour;
				SelectedWeekDay = (int)val.AlertTime.DayOfWeek;
			}
		}
		LCtlAlertFilter.SelectedIndex = num2;
		if (LCtlView.Enabled)
		{
			LCtlView.SelectedIndex = selectedIndex;
		}
		CtlFilters.Visible = filtersVisible;
		CtlFrequency.Visible = frequencyVisible;
		CtlFrequencyTime.Visible = frequencyTimeVisible;
		CtlEventTypes.Visible = eventTypesVisible;
		if (LCtlView.Items.Count == 0)
		{
			CtlListViewFilters.Visible = false;
			int index = LCtlAlertFilter.Items.Count - 1;
			LCtlAlertFilter.Items.RemoveAt(index);
		}
		for (int num3 = 2; num3 >= 0; num3--)
		{
			if (!frequenciesVisible[num3])
			{
				LCtlAlertFreq.Items.RemoveAt(num3);
			}
		}
		if (!IsEditEnabled)
		{
			DisableControls();
		}
	}

	private bool FilterQueryHasUnsupportedFieldsForDelete(string query)
	{
		if (!query.Contains("Author/New") && !query.Contains("Author/Old"))
		{
			return query.Contains("Editor/Old");
		}
		return true;
	}

	private void InitDCControls(SPWeb web, SPAlert sub, DeliveryChannelSettings channelSettings, RadioButton rdo_EmailDC, EncodedLiteral elEmailAddr, RadioButton rdo_SmsDC, TextBox tbMobileAddr, CheckBox cbSendUrl, RadioButtonList rdoAlertFreq, ListControl lctlEventType, ListControl lctlAlertFilter)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		SPAlertDeliveryChannels val = ((sub != null) ? sub.DeliveryChannels : channelSettings.SelectedChannel);
		rdo_EmailDC.Visible = (channelSettings.VisibleChannels & 1) != 0;
		rdo_EmailDC.Checked = (int)val == 1;
		((Literal)(object)elEmailAddr).Text = SPHttpUtility.HtmlEncode(web.CurrentUser.Email);
		((Control)(object)elEmailAddr).Visible = rdo_EmailDC.Visible;
		SPOmsMobileFacade val2 = new SPOmsMobileFacade();
		SPMobileMessagingAccount outboundSmsAccount = val2.GetOutboundSmsAccount(web.Site.WebApplication);
		rdo_SmsDC.Visible = (channelSettings.VisibleChannels & 2) != 0;
		rdo_SmsDC.Enabled = outboundSmsAccount != null && outboundSmsAccount.IsValidAccount();
		rdo_SmsDC.Checked = (int)val == 2;
		tbMobileAddr.Visible = rdo_SmsDC.Visible;
		tbMobileAddr.Enabled = rdo_SmsDC.Enabled && rdo_SmsDC.Checked;
		tbMobileAddr.Text = GetMobile(web, web.CurrentUser);
		cbSendUrl.Visible = rdo_SmsDC.Visible;
		cbSendUrl.Checked = channelSettings.SendUrlInSms;
		if (sub != null)
		{
			string value = ((StringDictionary)(object)sub.Properties)["SendUrlInSms"];
			if (!string.IsNullOrEmpty(value))
			{
				cbSendUrl.Checked = bool.Parse(value);
			}
			if (string.IsNullOrEmpty(((Literal)(object)elEmailAddr).Text))
			{
				string text = ((StringDictionary)(object)sub.Properties)["AlternateEmail"];
				if (!string.IsNullOrEmpty(text))
				{
					((Literal)(object)elEmailAddr).Text = SPHttpUtility.HtmlEncode(text);
				}
			}
			rdo_EmailDC.Enabled = rdo_EmailDC.Checked;
			rdo_SmsDC.Enabled = rdo_SmsDC.Checked;
		}
		bool enableSms = rdo_SmsDC.Enabled && rdo_SmsDC.Checked;
		RegisterStartupScript(enableSms, cbSendUrl, rdoAlertFreq, lctlEventType, lctlAlertFilter);
	}

	private SPEventType[] GetAllowedEventTypes(string alertTemplateName)
	{
		SPEventType[] result = null;
		if (m_List != null && m_List.HasExternalDataSource)
		{
			SPEventType[] first = typeof(SPEventType).GetEnumValues().Cast<SPEventType>().ToArray();
			result = first.Except(SPExternalListAlertUpdateHandler.GetSubscribedEventTypes(m_List)).ToArray();
		}
		else if (string.Compare(alertTemplateName, "OSS.Search", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = (SPEventType[])(object)new SPEventType[3]
			{
				(SPEventType)1,
				(SPEventType)2,
				(SPEventType)(-1)
			};
		}
		return result;
	}

	private void RegisterStartupScript(bool enableSms, CheckBox chkSendUrlInSms, RadioButtonList rdoAlertFreq, ListControl lctlEventType, ListControl lctlAlertFilter)
	{
		string text = (enableSms ? "true" : "false");
		string text2 = (IsEditEnabled ? "true" : "false");
		string text3 = "StartupOperations";
		string text4 = string.Format(CultureInfo.InvariantCulture, "\r\n            var sendUrl = document.getElementById('{0}');\r\n            if (sendUrl != null)\r\n            {{\r\n                sendUrl.disabled = !({2} && {3});\r\n            }}\r\n\r\n            var alertFrequencies = document.getElementById('{1}'); // radiolist.\r\n            var inputs = alertFrequencies.getElementsByTagName('input');\r\n                     \r\n            if ({3})\r\n            {{\r\n                for (var i=0; i<inputs.length; i++)\r\n                {{\r\n                    if (inputs[i].value != 0) // non-immediate\r\n                    {{\r\n                        inputs[i].disabled = {2};\r\n                    }}\r\n                }}\r\n            }}\r\n\r\n            if ({2})\r\n            {{\r\n                inputs[0].checked = true;\r\n            }}                 \r\n        ", chkSendUrlInSms.ClientID, rdoAlertFreq.ClientID, text, text2);
		if (isDocumentLibrary)
		{
			text4 += GetScriptForAlertFilterValidation(lctlEventType, lctlAlertFilter);
		}
		Type type = ((object)this).GetType();
		if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, type, text3))
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, type, text3, text4);
		}
	}

	private string GetScriptForAlertFilterValidation(ListControl lctlEventType, ListControl lctlAlertFilter)
	{
		return "\r\n            function ValidateAlertFilterForEventType()\r\n            {\r\n                var eventTypes = document.getElementById('" + lctlEventType.ClientID + "');\r\n                var eventInputs = null != eventTypes ? eventTypes.getElementsByTagName('input') : [];\r\n                var alertFilters = document.getElementById('" + lctlAlertFilter.ClientID + "');\r\n                var filterInputs = null != alertFilters ? alertFilters.getElementsByTagName('input') : [];\r\n                var deleteSelected = false;          \r\n                for (var i=0; i<eventInputs.length; i++)\r\n                {\r\n                    if (eventInputs[i].checked && eventInputs[i].value == '4')\r\n                        deleteSelected = true;\r\n                }\r\n                if (deleteSelected)\r\n                {\r\n                    for (var j=0; j<filterInputs.length; j++)\r\n                    {\r\n                        var ip = filterInputs[j];\r\n                        if (ip.getAttribute('nodelete') == '1' || ip.parentNode.getAttribute('nodelete') == '1') \r\n                        {\r\n                            if (ip.checked)\r\n                            {                                \r\n                                ip.checked = false;\r\n                                filterInputs[0].checked = true;\r\n                            }\r\n                            ip.disabled = true;\r\n                        }\r\n                    }\r\n                }\r\n                else\r\n                {\r\n                    for (var j=0; j<filterInputs.length; j++)\r\n                        filterInputs[j].disabled = false;\r\n                }               \r\n            }\r\n            ValidateAlertFilterForEventType();    \r\n            ";
	}

	protected string GenerateTitle(string format, string listTitle, SPListItem item, string viewTitle)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		string text = null;
		if (item == null)
		{
			text = viewTitle;
		}
		else
		{
			text = (((int)item.ParentList.BaseType != 1) ? item.DisplayName : Path.GetFileName(((SPItem)item)["FileRef"].ToString()));
			if (string.IsNullOrEmpty(text))
			{
				object obj = null;
				try
				{
					obj = ((SPItem)item)["Title"];
				}
				catch (ArgumentException)
				{
				}
				if (obj != null)
				{
					text = obj.ToString();
				}
			}
			if (text == null)
			{
				text = SPResource.GetString("AlertItem", new object[0]) + " ID" + Convert.ToString(((SPItem)item).ID, CultureInfo.InvariantCulture);
			}
		}
		if (text == null)
		{
			return listTitle;
		}
		return string.Format(CultureInfo.InvariantCulture, format, new object[2] { listTitle, text });
	}

	protected void SetAlertProperties(SPAlert alert, SPWeb web, SPList list, string strAlertTemplateName, SPAlertDeliveryChannels deliveryChannels, CheckBox chkSendUrlInSms, ListControl LCtlEventType, ListControl LCtlAlertFreq, ListControl LCtlAlertFilter, TextBox TextTitle, ListControl LCtlView)
	{
		//IL_0611: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Invalid comparison between Unknown and I4
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Invalid comparison between Unknown and I4
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Invalid comparison between Unknown and I4
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Invalid comparison between Unknown and I4
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(3515989u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SubNewEditBase.SetAlertProperties: start");
		int eventTypeBitmask = ((LCtlEventType.SelectedItem == null) ? (-1) : int.Parse(LCtlEventType.SelectedItem.Value, CultureInfo.InvariantCulture));
		int num = int.Parse(LCtlAlertFreq.SelectedItem.Value, CultureInfo.InvariantCulture);
		int selectedIndex = LCtlAlertFilter.SelectedIndex;
		alert.EventTypeBitmask = eventTypeBitmask;
		alert.Title = TextTitle.Text;
		alert.AlertFrequency = (SPAlertFrequency)num;
		alert.DeliveryChannels = deliveryChannels;
		if (list != null && !list.HasExternalDataSource)
		{
			((StringDictionary)(object)alert.Properties)["FilterIndex"] = LCtlAlertFilter.SelectedIndex.ToString(CultureInfo.InvariantCulture);
			((StringDictionary)(object)alert.Properties)["EventTypeIndex"] = LCtlEventType.SelectedIndex.ToString(CultureInfo.InvariantCulture);
		}
		((StringDictionary)(object)alert.Properties)["SendUrlInSms"] = chkSendUrlInSms.Checked.ToString(CultureInfo.InvariantCulture);
		if (LCtlView.SelectedItem != null)
		{
			((StringDictionary)(object)alert.Properties)["viewId"] = LCtlView.SelectedItem.Value;
		}
		if (list != null && SPMobileUtility.GetMobileViewFromList(list) != null)
		{
			((StringDictionary)(object)alert.Properties)["MobileUrl"] = SPHttpUtility.UrlPathEncode(SPMobileUtility.GetApplicationPath(), true, true);
		}
		if ((SPPersistedObject)(object)alert.AlertTemplate == (SPPersistedObject)null)
		{
			SPAlertTemplate val = null;
			try
			{
				SPAlertTemplateCollection val2 = new SPAlertTemplateCollection((SPWebService)((SPPersistedObject)web.Site.WebApplication).Parent);
				val = ((!string.IsNullOrEmpty(strAlertTemplateName)) ? ((SPPersistedObjectCollection<SPAlertTemplate>)(object)val2)[strAlertTemplateName] : (((int)deliveryChannels != 1) ? list.SmsAlertTemplate : list.AlertTemplate));
				alert.AlertTemplate = val;
			}
			catch
			{
			}
		}
		if ((int)alert.AlertFrequency != 0)
		{
			DateTime alertTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DdlHour.SelectedIndex, 0, 0);
			DayOfWeek selectedWeekDay = (DayOfWeek)SelectedWeekDay;
			if ((int)alert.AlertFrequency == 2)
			{
				while (alertTime.DayOfWeek != selectedWeekDay)
				{
					alertTime += new TimeSpan(24, 0, 0);
				}
			}
			if (alertTime.TimeOfDay < DateTime.Now.TimeOfDay)
			{
				if ((int)alert.AlertFrequency == 1)
				{
					alertTime += new TimeSpan(24, 0, 0);
				}
				else if (selectedWeekDay == DateTime.Now.DayOfWeek)
				{
					alertTime += new TimeSpan(168, 0, 0);
				}
			}
			alert.AlertTime = alertTime;
		}
		if (selectedIndex > 0 && (selectedIndex < LCtlAlertFilter.Items.Count - 1 || !LCtlView.Enabled))
		{
			alert.Filter = ExpandTokens(alert, LCtlAlertFilter.Items[selectedIndex].Value);
		}
		else if (selectedIndex == LCtlAlertFilter.Items.Count - 1 && !string.IsNullOrEmpty(LCtlView.SelectedValue))
		{
			if (list != null)
			{
				alert.Filter = ExpandTokens(alert, GetFilter(alert.List.Views[new Guid(LCtlView.SelectedValue)]));
			}
		}
		else
		{
			alert.Filter = null;
		}
		string text = ((StringDictionary)(object)alert.Properties)["filterpath"];
		if (((Control)(object)this).ViewState["RootFolder"] != null)
		{
			text = ((Control)(object)this).ViewState["RootFolder"].ToString();
			if (text.StartsWith("/", StringComparison.Ordinal))
			{
				text = text.Substring(1);
			}
			((StringDictionary)(object)alert.Properties)["filterpath"] = text;
		}
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = (text.EndsWith("/", StringComparison.Ordinal) ? text.Substring(0, text.Length - 1) : text);
			string text3 = "<Or><Eq><FieldRef Name=\"ItemFullUrl\"/><Value type=\"string\">" + SPHttpUtility.HtmlEncode(text2) + "</Value></Eq><BeginsWith><FieldRef Name=\"ItemFullUrl\"/><Value type=\"string\">" + SPHttpUtility.HtmlEncode(text) + "</Value></BeginsWith></Or>";
			if (alert.Filter == null)
			{
				alert.Filter = "<Query>" + text3 + "</Query>";
			}
			else
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(alert.Filter)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNode xmlNode = xmlDocument.SelectSingleNode("Query");
				if (xmlNode != null)
				{
					alert.Filter = "<Query><And>" + text3 + xmlNode.InnerXml + "</And></Query>";
				}
			}
		}
		foreach (string key in ((Control)(object)this).ViewState.Keys)
		{
			if (key != null && key.StartsWith("P_", StringComparison.Ordinal))
			{
				((StringDictionary)(object)alert.Properties)[key] = ((Control)(object)this).ViewState[key].ToString();
			}
		}
		HttpCookie httpCookie = HttpContext.Current.Request.Cookies["MtgInstance"];
		if (httpCookie != null)
		{
			string value = httpCookie.Value;
			int num2 = value.IndexOf("InstanceID=", StringComparison.Ordinal);
			if (num2 > 0)
			{
				((StringDictionary)(object)alert.Properties)["MtgInstanceId"] = value.Substring(num2, value.IndexOf('&', num2) - num2);
			}
		}
		if (list != null && (int)list.BaseTemplate == 101 && (int)list.DefaultItemOpen == 1)
		{
			((StringDictionary)(object)alert.Properties)["DefaultItemOpen"] = "Browser";
		}
		string serverUrl = web.Site.ServerUrl;
		((StringDictionary)(object)alert.Properties)["siteurl"] = serverUrl;
		if ((int)alert.AlertType != 2 && list != null && alert.List.Forms[(PAGETYPE)4] != null)
		{
			((StringDictionary)(object)alert.Properties)["dispformurl"] = alert.List.Forms[(PAGETYPE)4].Url;
		}
		alert.Properties.Update();
		try
		{
			alert.Update();
			ULS.SendTraceTag(3515990u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SubNewEditBase.SetAlertProperties:: success");
		}
		catch (SPAlertUpdateException ex)
		{
			SPAlertUpdateException ex2 = ex;
			ULS.SendTraceTag(1069978u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { ((object)ex2).ToString() });
			SPUtility.TransferToErrorPage(((Exception)(object)ex2).Message);
		}
	}

	private string UsersToString(List<string> users)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < users.Count; i++)
		{
			stringBuilder.AppendFormat((i == 0) ? "    -{0}" : "\r\n    -{0}", users[i]);
		}
		return stringBuilder.ToString();
	}

	protected void ReportMissingAddresses(List<string> noEmailUsers, List<string> noMobileUsers, bool isMe)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (isMe)
		{
			string text = string.Empty;
			if (noEmailUsers.Count != 0 && noMobileUsers.Count != 0)
			{
				text = "CurrentUserWithoutEmailMobileForAlert";
			}
			else if (noEmailUsers.Count != 0)
			{
				text = "CurrentUserWithoutEmailForAlert";
			}
			else if (noMobileUsers.Count != 0)
			{
				text = "CurrentUserWithoutMobileForAlert";
			}
			stringBuilder.AppendFormat("{0}\r\n", SPResource.GetString(text, new object[0]));
			stringBuilder.AppendFormat("{0}\r\n", SPResource.GetString("CurrentUserWithoutAddressSummaryForAlert", new object[0]));
			stringBuilder.Append("\r\n");
			SPUtility.TransferToErrorPage(stringBuilder.ToString());
		}
		else
		{
			if (noEmailUsers.Count != 0)
			{
				string arg = UsersToString(noEmailUsers);
				stringBuilder.AppendFormat("{0}\r\n{1}\r\n\r\n", SPResource.GetString("UsersWithoutEmailForAlert", new object[0]), arg);
			}
			if (noMobileUsers.Count != 0)
			{
				string arg2 = UsersToString(noMobileUsers);
				stringBuilder.AppendFormat("{0}\r\n{1}\r\n\r\n", SPResource.GetString("UsersWithoutMobileForAlert", new object[0]), arg2);
			}
			stringBuilder.AppendFormat("{0}\r\n", SPResource.GetString("UsersWithoutAddressSummaryForAlert", new object[0]));
			stringBuilder.Append("\r\n");
			SPUtility.TransferToErrorPage(stringBuilder.ToString());
		}
	}

	protected string GetMobile(SPWeb web, SPUser user)
	{
		SPListItem itemById = web.SiteUserInfoList.GetItemById(((SPMember)user).ID);
		return (string)((SPItem)itemById)["MobilePhone"];
	}

	protected void SetMobile(SPWeb web, SPUser user, string mobile)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		string mobile2 = GetMobile(web, user);
		if (mobile != null && !mobile.Equals(mobile2, StringComparison.Ordinal))
		{
			SPListItem itemById = web.SiteUserInfoList.GetItemById(((SPMember)user).ID);
			((SPItem)itemById)["MobilePhone"] = mobile;
			((SPItem)itemById).Update();
		}
	}

	protected virtual void DisableControls()
	{
	}

	private void InitSendToCtrl(Control CtlSendTo1, bool fSubNew, string alertTemplateName)
	{
		if (string.Compare(alertTemplateName, "OSS.Search", StringComparison.OrdinalIgnoreCase) == 0)
		{
			CtlSendTo1.Visible = false;
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		bool flag = ((m_List == null) ? ((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)274877906944L) : ((m_Item != null) ? m_Item.DoesUserHavePermissionsForUI((SPBasePermissions)274877906944L) : m_List.DoesUserHavePermissionsForUI((SPBasePermissions)274877906944L)));
		bool flag2 = m_List != null && m_List.HasExternalDataSource;
		if (fSubNew && flag && !flag2)
		{
			CtlSendTo1.Visible = true;
		}
		else if (CtlSendTo1 != null)
		{
			CtlSendTo1.Visible = false;
		}
	}
}
