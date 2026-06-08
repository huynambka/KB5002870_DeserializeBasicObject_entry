using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000DA8 RID: 3496
	internal class MashUpCalendarListAccessor : CalendarListAccessor
	{
		// Token: 0x06009688 RID: 38536 RVA: 0x00407F7D File Offset: 0x0040617D
		public MashUpCalendarListAccessor(Guid id)
			: base(id)
		{
		}

		// Token: 0x06009689 RID: 38537 RVA: 0x00407F86 File Offset: 0x00406186
		public override void AfterLoad()
		{
			this.ConsumeProperties();
			if (base.Properties.ContainsKey(MashUpCalendarListAccessor.PropertyKey_ListFormUrl))
			{
				base.FormUrl = base.Properties[MashUpCalendarListAccessor.PropertyKey_ListFormUrl];
				return;
			}
			this.ResolveFormUrl();
		}

		// Token: 0x0600968A RID: 38538 RVA: 0x00407FBD File Offset: 0x004061BD
		public override void BeforeUpdate()
		{
			this.ConsumeProperties();
			if (string.IsNullOrEmpty(base.FormUrl))
			{
				this.ResolveFormUrl();
			}
			base.Properties[MashUpCalendarListAccessor.PropertyKey_ListFormUrl] = base.FormUrl;
		}

		// Token: 0x0600968B RID: 38539 RVA: 0x00407FF0 File Offset: 0x004061F0
		private void ConsumeProperties()
		{
			this.m_webUrl = base.Properties[MashUpCalendarListAccessor.PropertyKey_WebUrl];
			this.m_listId = new Guid(base.Properties[MashUpCalendarListAccessor.PropertyKey_ListId]);
			this.m_viewId = new Guid(base.Properties[MashUpCalendarListAccessor.PropertyKey_ViewId]);
		}

		// Token: 0x0600968C RID: 38540 RVA: 0x0040804C File Offset: 0x0040624C
		public override IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string scope, Dictionary<string, string> entityInfo)
		{
			IEnumerable<ISPCalendarItem> enumerable;
			using (SPWeb spweb = this.OpenWeb())
			{
				SPUser currentUser = spweb.CurrentUser;
				if (currentUser != null && currentUser.RegionalSettings != null)
				{
					base.Settings = currentUser.RegionalSettings;
				}
				else
				{
					base.Settings = spweb.RegionalSettings;
				}
				base.TargetList = spweb.Lists[this.m_listId];
				base.TargetView = base.TargetList.Views[this.m_viewId];
				if (!this.EnsureQueryType(entityInfo, currentUser))
				{
					enumerable = null;
				}
				else
				{
					IEnumerable<SPCalendarItem> enumerable2 = base.RetrieveFromObjectModel(scope, selectedDate, entityInfo);
					SPTimeZone timeZone = base.Settings.TimeZone;
					SPTimeZone timeZone2 = SPContext.Current.RegionalSettings.TimeZone;
					foreach (SPCalendarItem spcalendarItem in enumerable2)
					{
						if (timeZone.ID != timeZone2.ID && !spcalendarItem.IsAllDayEvent)
						{
							spcalendarItem.StartDate = MashUpCalendarListAccessor.ConvertTimeZone(spcalendarItem.StartDate, timeZone, timeZone2);
							spcalendarItem.EndDate = MashUpCalendarListAccessor.ConvertTimeZone(spcalendarItem.EndDate, timeZone, timeZone2);
						}
						spcalendarItem.Permissions = string.Empty;
					}
					enumerable = enumerable2.Cast<ISPCalendarItem>();
				}
			}
			return enumerable;
		}

		// Token: 0x0600968D RID: 38541 RVA: 0x004081BC File Offset: 0x004063BC
		private bool EnsureQueryType(Dictionary<string, string> entityInfo, SPUser user)
		{
			if (base.TargetList.EnablePeopleSelector || base.TargetList.EnableResourceSelector)
			{
				string text;
				if ((text = entityInfo["EntityType"]) != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "0"))
						{
							if (!(text == "2") && !(text == "3"))
							{
							}
						}
						else if (base.TargetList.EnablePeopleSelector)
						{
							if (user == null)
							{
								return false;
							}
							entityInfo["EntityType"] = "1";
							entityInfo["AccountName"] = user.LoginName;
							return true;
						}
						else
						{
							if (base.TargetList.EnableResourceSelector)
							{
								return false;
							}
							return true;
						}
					}
					else
					{
						if (!base.TargetList.EnablePeopleSelector)
						{
							return false;
						}
						return true;
					}
				}
				return false;
			}
			entityInfo["EntityType"] = "0";
			return true;
		}

		// Token: 0x0600968E RID: 38542 RVA: 0x00408296 File Offset: 0x00406496
		private SPWeb OpenWeb()
		{
			return MashUpCalendarListAccessor.OpenWeb(this.m_webUrl, SPContext.Current.Site.WebApplication);
		}

		// Token: 0x0600968F RID: 38543 RVA: 0x004082B4 File Offset: 0x004064B4
		internal static SPWeb OpenWeb(string webUrl, SPWebApplication webapp)
		{
			if (webUrl.EndsWith("/", StringComparison.Ordinal))
			{
				webUrl = webUrl.Substring(0, webUrl.Length - 1);
			}
			SPWeb spweb = null;
			try
			{
				SPSite spsite = new SPSite(webUrl);
				if (spsite != null && webapp.Equals(spsite.WebApplication) && (!SPContext.Current.Site.HostHeaderIsSiteName || !(spsite.ID != SPContext.Current.Site.ID)))
				{
					spweb = spsite.OpenWeb();
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (UriFormatException)
			{
			}
			catch (SPException)
			{
			}
			if (spweb != null && spweb.Exists)
			{
				return spweb;
			}
			throw new SPException(SPResource.GetString("CalendarAggregationWebNotFound", new object[] { webUrl }));
		}

		// Token: 0x06009690 RID: 38544 RVA: 0x0040838C File Offset: 0x0040658C
		private void ResolveFormUrl()
		{
			try
			{
				using (SPWeb spweb = this.OpenWeb())
				{
					SPList splist = spweb.Lists[this.m_listId];
					base.FormUrl = splist.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1701589360U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "MashUp Calendar:Failed to retrieve display form url.\n{0}.\n{1}", new object[] { ex.Message, ex.StackTrace });
			}
		}

		// Token: 0x06009691 RID: 38545 RVA: 0x00408428 File Offset: 0x00406628
		private static DateTime ConvertTimeZone(DateTime dt, SPTimeZone from, SPTimeZone to)
		{
			DateTime dateTime = from.LocalTimeToUTC(dt);
			return to.UTCToLocalTime(dateTime);
		}

		// Token: 0x040053CB RID: 21451
		private Guid m_listId;

		// Token: 0x040053CC RID: 21452
		private Guid m_viewId;

		// Token: 0x040053CD RID: 21453
		private string m_webUrl;

		// Token: 0x040053CE RID: 21454
		internal static string PropertyKey_WebUrl = "WebUrl";

		// Token: 0x040053CF RID: 21455
		internal static string PropertyKey_ListId = "ListId";

		// Token: 0x040053D0 RID: 21456
		internal static string PropertyKey_ViewId = "ViewId";

		// Token: 0x040053D1 RID: 21457
		internal static string PropertyKey_ListFormUrl = "ListFormUrl";
	}
}
