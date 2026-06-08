using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D5C RID: 3420
	internal class CalendarAccessorManagerImpl : ICalendarAccessorManager
	{
		// Token: 0x060092D3 RID: 37587 RVA: 0x003F12BC File Offset: 0x003EF4BC
		internal static ICalendarAccessorManager Create(SPView view)
		{
			return new CalendarAccessorManagerImpl(view);
		}

		// Token: 0x060092D4 RID: 37588 RVA: 0x003F12C4 File Offset: 0x003EF4C4
		private CalendarAccessorManagerImpl(SPView view)
		{
			this.m_view = view;
			this.LoadAccessors(view.CalendarSettings);
		}

		// Token: 0x060092D5 RID: 37589 RVA: 0x003F12F5 File Offset: 0x003EF4F5
		public void RemoveAccessor(Guid id)
		{
			if (this.m_accessorMap.ContainsKey(id))
			{
				this.m_accessorMap.Remove(id);
				this.m_allIds.Remove(id);
			}
		}

		// Token: 0x17002C0B RID: 11275
		// (get) Token: 0x060092D6 RID: 37590 RVA: 0x003F131F File Offset: 0x003EF51F
		public bool AggregationEnabled
		{
			get
			{
				return SPContext.Current.Web.UIVersion > 3 && SPContext.Current.Site.WebApplication.WebService.AllowAggregationCalendar;
			}
		}

		// Token: 0x060092D7 RID: 37591 RVA: 0x003F134E File Offset: 0x003EF54E
		public void SaveAccessors()
		{
			this.m_view.CalendarSettings = this.SerializeAccessors();
			this.m_view.Update();
		}

		// Token: 0x060092D8 RID: 37592 RVA: 0x003F136C File Offset: 0x003EF56C
		public ICalendarAccessor CreateAccessor(string type)
		{
			if (this.m_allIds.Count == 10)
			{
				throw new SPException(SPResource.GetString("CalendarAggregationLimit", new object[0]));
			}
			ICalendarAccessor calendarAccessor = this.CreateAccessor(type, Guid.NewGuid());
			this.m_allIds.Add(calendarAccessor.Id);
			this.m_accessorMap[calendarAccessor.Id] = calendarAccessor;
			return calendarAccessor;
		}

		// Token: 0x17002C0C RID: 11276
		// (get) Token: 0x060092D9 RID: 37593 RVA: 0x003F13CF File Offset: 0x003EF5CF
		public IEnumerable<Guid> AllAccessorIDs
		{
			get
			{
				return this.m_allIds;
			}
		}

		// Token: 0x060092DA RID: 37594 RVA: 0x003F13D7 File Offset: 0x003EF5D7
		public ICalendarAccessor GetAccessorByID(Guid id)
		{
			if (this.m_accessorMap.ContainsKey(id))
			{
				return this.m_accessorMap[id];
			}
			throw new SPException(SPResource.GetString("CalendarAggregationIdNotFound", new object[0]));
		}

		// Token: 0x17002C0D RID: 11277
		// (get) Token: 0x060092DB RID: 37595 RVA: 0x003F140C File Offset: 0x003EF60C
		public IEnumerable<Guid> ExcludeAccessorIDs
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return new List<Guid>();
				}
				return this.GetExcludeKeys(httpContext.Request.Cookies);
			}
		}

		// Token: 0x17002C0E RID: 11278
		// (get) Token: 0x060092DC RID: 37596 RVA: 0x003F1464 File Offset: 0x003EF664
		public IEnumerable<Guid> AvailableAccessorIDs
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return this.m_allIds;
				}
				IEnumerable<Guid> excludes = this.GetExcludeKeys(httpContext.Request.Cookies);
				return this.m_allIds.Where<Guid>((Guid id) => !excludes.Contains(id) || this.GetAccessorByID(id).ShowAlways);
			}
		}

		// Token: 0x060092DD RID: 37597 RVA: 0x003F14BC File Offset: 0x003EF6BC
		public void UpdateExcludeAccessorIDs(IEnumerable<Guid> excludes)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			string cookieName = this.CookieName;
			if (!httpContext.Request.Cookies.AllKeys.Contains(cookieName) && excludes.Count<Guid>() == 0)
			{
				return;
			}
			HttpCookie httpCookie = new HttpCookie(cookieName);
			if (httpContext.Request.IsSecureConnection)
			{
				httpCookie.Secure = true;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Guid guid in excludes)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(guid.ToString("B", CultureInfo.InvariantCulture));
			}
			httpCookie.Value = SPHttpUtility.UrlKeyValueEncode(stringBuilder.ToString());
			if (httpContext.Request.Cookies.AllKeys.Contains(cookieName) && excludes.Count<Guid>() == 0)
			{
				httpCookie.Expires = DateTime.Now.AddDays(-1.0);
			}
			else
			{
				httpCookie.Expires = DateTime.Now.AddDays(180.0);
			}
			SPUtility.MarkCookieAsShareable(httpCookie, true);
			httpContext.Response.Cookies.Add(httpCookie);
		}

		// Token: 0x17002C0F RID: 11279
		// (get) Token: 0x060092DE RID: 37598 RVA: 0x003F1608 File Offset: 0x003EF808
		public bool CanUserManageAggregation
		{
			get
			{
				return this.AggregationEnabled && ((this.m_view.PersonalView && this.m_view.ParentList.DoesUserHavePermissionsForUI(SPBasePermissions.ManagePersonalViews)) || this.m_view.ParentList.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists));
			}
		}

		// Token: 0x060092DF RID: 37599 RVA: 0x003F17EC File Offset: 0x003EF9EC
		private IEnumerable<Guid> GetExcludeKeys(HttpCookieCollection cookies)
		{
			string cookieName = this.CookieName;
			if (!cookies.AllKeys.Contains(cookieName))
			{
				return new List<Guid>();
			}
			string text = SPHttpUtility.UrlKeyValueDecode(cookies[cookieName].Value);
			if (string.IsNullOrEmpty(text))
			{
				return new List<Guid>();
			}
			return from entry in text.Split(new char[] { ',' })
				let guid = SPUtility.IsGuid(entry) ? new Guid(entry) : Guid.Empty
				where guid != Guid.Empty && this.m_accessorMap.ContainsKey(guid) && !this.m_accessorMap[guid].ShowAlways
				select guid;
		}

		// Token: 0x17002C10 RID: 11280
		// (get) Token: 0x060092E0 RID: 37600 RVA: 0x003F189C File Offset: 0x003EFA9C
		private string CookieName
		{
			get
			{
				return "WSSCAL" + this.m_view.ID.ToString("B", CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x060092E1 RID: 37601 RVA: 0x003F18D0 File Offset: 0x003EFAD0
		private void LoadAccessors(string xml)
		{
			if (string.IsNullOrEmpty(xml))
			{
				return;
			}
			string text = "<CalendarSettings>" + xml + "</CalendarSettings>";
			XElement xelement = XElement.Parse(text).Element("AggregationCalendars");
			if (xelement == null)
			{
				return;
			}
			foreach (XElement xelement2 in xelement.Elements("AggregationCalendar"))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (XAttribute xattribute in xelement2.Attributes())
				{
					dictionary[xattribute.Name.LocalName] = xattribute.Value;
				}
				XElement xelement3 = xelement2.Elements("Settings").First<XElement>();
				if (xelement3 != null)
				{
					foreach (XAttribute xattribute2 in xelement3.Attributes())
					{
						dictionary[xattribute2.Name.LocalName] = xattribute2.Value;
					}
					this.InstantiateAccessor(dictionary);
					if (this.m_allIds.Count == 10)
					{
						break;
					}
				}
			}
		}

		// Token: 0x060092E2 RID: 37602 RVA: 0x003F1A40 File Offset: 0x003EFC40
		private void InstantiateAccessor(Dictionary<string, string> keyValue)
		{
			try
			{
				ICalendarAccessor calendarAccessor = this.CreateAccessor(keyValue["Type"], new Guid(keyValue["Id"]));
				foreach (string text in keyValue.Keys)
				{
					string text2;
					switch (text2 = text)
					{
					case "Type":
					case "Id":
						continue;
					case "Name":
						calendarAccessor.Title = keyValue[text];
						continue;
					case "Description":
						calendarAccessor.Description = keyValue[text];
						continue;
					case "Color":
						calendarAccessor.Color = keyValue[text];
						continue;
					case "AlwaysShow":
						calendarAccessor.ShowAlways = bool.Parse(keyValue[text]);
						continue;
					case "CalendarUrl":
						calendarAccessor.LinkUrl = keyValue[text];
						continue;
					}
					calendarAccessor.Properties[text] = keyValue[text];
				}
				calendarAccessor.AfterLoad();
				this.m_allIds.Add(calendarAccessor.Id);
				this.m_accessorMap[calendarAccessor.Id] = calendarAccessor;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1698182966U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "{0}\n{1}", new object[] { ex.Message, ex.StackTrace });
			}
		}

		// Token: 0x060092E3 RID: 37603 RVA: 0x003F1C48 File Offset: 0x003EFE48
		private ICalendarAccessor CreateAccessor(string type, Guid id)
		{
			if (type != null)
			{
				ICalendarAccessor calendarAccessor;
				if (!(type == "Exchange"))
				{
					if (!(type == "SharePoint"))
					{
						goto IL_0033;
					}
					calendarAccessor = new MashUpCalendarListAccessor(id);
				}
				else
				{
					calendarAccessor = new ExchangeCalendarAccessor(id);
				}
				calendarAccessor.AccessorType = type;
				return calendarAccessor;
			}
			IL_0033:
			throw SPUtility.GetStandardArgumentException("type");
		}

		// Token: 0x060092E4 RID: 37604 RVA: 0x003F1C9C File Offset: 0x003EFE9C
		private string SerializeAccessors()
		{
			StringBuilder stringBuilder = new StringBuilder("<AggregationCalendars>");
			foreach (Guid guid in this.m_allIds)
			{
				ICalendarAccessor calendarAccessor = this.m_accessorMap[guid];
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
				foreach (string text in calendarAccessor.Properties.Keys)
				{
					stringBuilder.AppendFormat("{0}=\"{1}\" ", text, calendarAccessor.Properties[text]);
				}
				stringBuilder.Append("/>");
				stringBuilder.Append("</AggregationCalendar>");
			}
			stringBuilder.Append("</AggregationCalendars>");
			return stringBuilder.ToString();
		}

		// Token: 0x040051A0 RID: 20896
		private const string KEY_Id = "Id";

		// Token: 0x040051A1 RID: 20897
		private const string KEY_Type = "Type";

		// Token: 0x040051A2 RID: 20898
		private const string KEY_Name = "Name";

		// Token: 0x040051A3 RID: 20899
		private const string KEY_Description = "Description";

		// Token: 0x040051A4 RID: 20900
		private const string KEY_Color = "Color";

		// Token: 0x040051A5 RID: 20901
		private const string KEY_AlwaysShow = "AlwaysShow";

		// Token: 0x040051A6 RID: 20902
		private const string KEY_CalendarUrl = "CalendarUrl";

		// Token: 0x040051A7 RID: 20903
		private SPView m_view;

		// Token: 0x040051A8 RID: 20904
		private Dictionary<Guid, ICalendarAccessor> m_accessorMap = new Dictionary<Guid, ICalendarAccessor>();

		// Token: 0x040051A9 RID: 20905
		private List<Guid> m_allIds = new List<Guid>();
	}
}
