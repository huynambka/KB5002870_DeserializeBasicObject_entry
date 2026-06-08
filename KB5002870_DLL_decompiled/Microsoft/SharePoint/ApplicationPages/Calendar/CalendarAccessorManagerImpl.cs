using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal class CalendarAccessorManagerImpl : ICalendarAccessorManager
{
	private const string KEY_Id = "Id";

	private const string KEY_Type = "Type";

	private const string KEY_Name = "Name";

	private const string KEY_Description = "Description";

	private const string KEY_Color = "Color";

	private const string KEY_AlwaysShow = "AlwaysShow";

	private const string KEY_CalendarUrl = "CalendarUrl";

	private SPView m_view;

	private Dictionary<Guid, ICalendarAccessor> m_accessorMap = new Dictionary<Guid, ICalendarAccessor>();

	private List<Guid> m_allIds = new List<Guid>();

	public bool AggregationEnabled
	{
		get
		{
			if (SPContext.Current.Web.UIVersion > 3)
			{
				return SPContext.Current.Site.WebApplication.WebService.AllowAggregationCalendar;
			}
			return false;
		}
	}

	public IEnumerable<Guid> AllAccessorIDs => m_allIds;

	public IEnumerable<Guid> ExcludeAccessorIDs
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return new List<Guid>();
			}
			return GetExcludeKeys(current.Request.Cookies);
		}
	}

	public IEnumerable<Guid> AvailableAccessorIDs
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return m_allIds;
			}
			IEnumerable<Guid> excludes = GetExcludeKeys(current.Request.Cookies);
			return m_allIds.Where((Guid id) => !excludes.Contains(id) || GetAccessorByID(id).ShowAlways);
		}
	}

	public bool CanUserManageAggregation
	{
		get
		{
			if (!AggregationEnabled)
			{
				return false;
			}
			if (m_view.PersonalView && m_view.ParentList.DoesUserHavePermissionsForUI(SPBasePermissions.ManagePersonalViews))
			{
				return true;
			}
			return m_view.ParentList.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists);
		}
	}

	private string CookieName => "WSSCAL" + m_view.ID.ToString("B", CultureInfo.InvariantCulture);

	internal static ICalendarAccessorManager Create(SPView view)
	{
		return new CalendarAccessorManagerImpl(view);
	}

	private CalendarAccessorManagerImpl(SPView view)
	{
		m_view = view;
		LoadAccessors(view.CalendarSettings);
	}

	public void RemoveAccessor(Guid id)
	{
		if (m_accessorMap.ContainsKey(id))
		{
			m_accessorMap.Remove(id);
			m_allIds.Remove(id);
		}
	}

	public void SaveAccessors()
	{
		m_view.CalendarSettings = SerializeAccessors();
		m_view.Update();
	}

	public ICalendarAccessor CreateAccessor(string type)
	{
		if (m_allIds.Count == 10)
		{
			throw new SPException(SPResource.GetString("CalendarAggregationLimit"));
		}
		ICalendarAccessor calendarAccessor = CreateAccessor(type, Guid.NewGuid());
		m_allIds.Add(calendarAccessor.Id);
		m_accessorMap[calendarAccessor.Id] = calendarAccessor;
		return calendarAccessor;
	}

	public ICalendarAccessor GetAccessorByID(Guid id)
	{
		if (m_accessorMap.ContainsKey(id))
		{
			return m_accessorMap[id];
		}
		throw new SPException(SPResource.GetString("CalendarAggregationIdNotFound"));
	}

	public void UpdateExcludeAccessorIDs(IEnumerable<Guid> excludes)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		string cookieName = CookieName;
		if (!current.Request.Cookies.AllKeys.Contains(cookieName) && excludes.Count() == 0)
		{
			return;
		}
		HttpCookie httpCookie = new HttpCookie(cookieName);
		if (current.Request.IsSecureConnection)
		{
			httpCookie.Secure = true;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Guid exclude in excludes)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(exclude.ToString("B", CultureInfo.InvariantCulture));
		}
		httpCookie.Value = SPHttpUtility.UrlKeyValueEncode(stringBuilder.ToString());
		if (current.Request.Cookies.AllKeys.Contains(cookieName) && excludes.Count() == 0)
		{
			httpCookie.Expires = DateTime.Now.AddDays(-1.0);
		}
		else
		{
			httpCookie.Expires = DateTime.Now.AddDays(180.0);
		}
		SPUtility.MarkCookieAsShareable(httpCookie, isShareable: true);
		current.Response.Cookies.Add(httpCookie);
	}

	private IEnumerable<Guid> GetExcludeKeys(HttpCookieCollection cookies)
	{
		string cookieName = CookieName;
		if (!cookies.AllKeys.Contains(cookieName))
		{
			return new List<Guid>();
		}
		string text = SPHttpUtility.UrlKeyValueDecode(cookies[cookieName].Value);
		if (string.IsNullOrEmpty(text))
		{
			return new List<Guid>();
		}
		return from entry in text.Split(',')
			let guid = SPUtility.IsGuid(entry) ? new Guid(entry) : Guid.Empty
			where guid != Guid.Empty && m_accessorMap.ContainsKey(guid) && !m_accessorMap[guid].ShowAlways
			select guid;
	}

	private void LoadAccessors(string xml)
	{
		if (string.IsNullOrEmpty(xml))
		{
			return;
		}
		string text = "<CalendarSettings>" + xml + "</CalendarSettings>";
		XElement xElement = XElement.Parse(text).Element("AggregationCalendars");
		if (xElement == null)
		{
			return;
		}
		foreach (XElement item in xElement.Elements("AggregationCalendar"))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (XAttribute item2 in item.Attributes())
			{
				dictionary[item2.Name.LocalName] = item2.Value;
			}
			XElement xElement2 = item.Elements("Settings").First();
			if (xElement2 == null)
			{
				continue;
			}
			foreach (XAttribute item3 in xElement2.Attributes())
			{
				dictionary[item3.Name.LocalName] = item3.Value;
			}
			InstantiateAccessor(dictionary);
			if (m_allIds.Count == 10)
			{
				break;
			}
		}
	}

	private void InstantiateAccessor(Dictionary<string, string> keyValue)
	{
		try
		{
			ICalendarAccessor calendarAccessor = CreateAccessor(keyValue["Type"], new Guid(keyValue["Id"]));
			foreach (string key in keyValue.Keys)
			{
				switch (key)
				{
				case "Name":
					calendarAccessor.Title = keyValue[key];
					break;
				case "Description":
					calendarAccessor.Description = keyValue[key];
					break;
				case "Color":
					calendarAccessor.Color = keyValue[key];
					break;
				case "AlwaysShow":
					calendarAccessor.ShowAlways = bool.Parse(keyValue[key]);
					break;
				case "CalendarUrl":
					calendarAccessor.LinkUrl = keyValue[key];
					break;
				default:
					calendarAccessor.Properties[key] = keyValue[key];
					break;
				case "Type":
				case "Id":
					break;
				}
			}
			calendarAccessor.AfterLoad();
			m_allIds.Add(calendarAccessor.Id);
			m_accessorMap[calendarAccessor.Id] = calendarAccessor;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698182966u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "{0}\n{1}", ex.Message, ex.StackTrace);
		}
	}

	private ICalendarAccessor CreateAccessor(string type, Guid id)
	{
		ICalendarAccessor calendarAccessor = type switch
		{
			"Exchange" => new ExchangeCalendarAccessor(id), 
			"SharePoint" => new MashUpCalendarListAccessor(id), 
			_ => throw SPUtility.GetStandardArgumentException("type"), 
		};
		calendarAccessor.AccessorType = type;
		return calendarAccessor;
	}

	private string SerializeAccessors()
	{
		StringBuilder stringBuilder = new StringBuilder("<AggregationCalendars>");
		foreach (Guid allId in m_allIds)
		{
			ICalendarAccessor calendarAccessor = m_accessorMap[allId];
			calendarAccessor.BeforeUpdate();
			stringBuilder.Append("<AggregationCalendar ");
			stringBuilder.AppendFormat("{0}=\"{1}\" ", "Id", calendarAccessor.Id.ToString("B", CultureInfo.InvariantCulture));
			stringBuilder.AppendFormat("{0}=\"{1}\" ", "Type", calendarAccessor.AccessorType);
			stringBuilder.AppendFormat("{0}=\"{1}\" ", "Name", SPHttpUtility.XmlValueEncode(calendarAccessor.Title));
			stringBuilder.AppendFormat("{0}=\"{1}\" ", "Description", SPHttpUtility.XmlValueEncode(calendarAccessor.Description));
			stringBuilder.AppendFormat("{0}=\"{1}\" ", "Color", calendarAccessor.Color);
			stringBuilder.AppendFormat("{0}=\"{1}\" ", "AlwaysShow", calendarAccessor.ShowAlways.ToString(CultureInfo.InvariantCulture));
			stringBuilder.AppendFormat("{0}=\"{1}\" ", "CalendarUrl", calendarAccessor.LinkUrl);
			stringBuilder.Append(">");
			stringBuilder.Append("<Settings ");
			foreach (string key in calendarAccessor.Properties.Keys)
			{
				stringBuilder.AppendFormat("{0}=\"{1}\" ", key, calendarAccessor.Properties[key]);
			}
			stringBuilder.Append("/>");
			stringBuilder.Append("</AggregationCalendar>");
		}
		stringBuilder.Append("</AggregationCalendars>");
		return stringBuilder.ToString();
	}
}
