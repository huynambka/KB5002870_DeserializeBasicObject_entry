using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000DA5 RID: 3493
	internal abstract class CalendarListAccessor : CalendarAccessorBase
	{
		// Token: 0x17002D2A RID: 11562
		// (get) Token: 0x06009676 RID: 38518 RVA: 0x00407C4A File Offset: 0x00405E4A
		// (set) Token: 0x06009677 RID: 38519 RVA: 0x00407C52 File Offset: 0x00405E52
		protected SPList TargetList { get; set; }

		// Token: 0x17002D2B RID: 11563
		// (get) Token: 0x06009678 RID: 38520 RVA: 0x00407C5B File Offset: 0x00405E5B
		// (set) Token: 0x06009679 RID: 38521 RVA: 0x00407C63 File Offset: 0x00405E63
		protected SPView TargetView { get; set; }

		// Token: 0x17002D2C RID: 11564
		// (get) Token: 0x0600967A RID: 38522 RVA: 0x00407C6C File Offset: 0x00405E6C
		// (set) Token: 0x0600967B RID: 38523 RVA: 0x00407C74 File Offset: 0x00405E74
		protected SPRegionalSettings Settings { get; set; }

		// Token: 0x17002D2D RID: 11565
		// (get) Token: 0x0600967C RID: 38524 RVA: 0x00407C7D File Offset: 0x00405E7D
		// (set) Token: 0x0600967D RID: 38525 RVA: 0x00407C85 File Offset: 0x00405E85
		protected string FormUrl { get; set; }

		// Token: 0x0600967E RID: 38526 RVA: 0x00407C8E File Offset: 0x00405E8E
		public CalendarListAccessor(Guid id)
			: base(id)
		{
		}

		// Token: 0x0600967F RID: 38527 RVA: 0x00407C98 File Offset: 0x00405E98
		public static Dictionary<string, string> GetEntityParameter(SPList list, string userIdOverride)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (list == null)
			{
				dictionary["EntityType"] = "0";
			}
			else
			{
				SPWeb parentWeb = list.ParentWeb;
				dictionary["EntityType"] = (list.EnablePeopleSelector ? "1" : "0");
				SPUser spuser = parentWeb.CurrentUser;
				if (spuser == null && string.IsNullOrEmpty(userIdOverride))
				{
					return dictionary;
				}
				int num;
				if (int.TryParse(userIdOverride, out num))
				{
					spuser = parentWeb.AllUsers.GetByIDNoThrow(num);
				}
				if (spuser != null)
				{
					dictionary["AccountName"] = spuser.LoginName;
				}
			}
			return dictionary;
		}

		// Token: 0x06009680 RID: 38528 RVA: 0x00407D26 File Offset: 0x00405F26
		public override string GetFormUrl()
		{
			return this.FormUrl;
		}

		// Token: 0x06009681 RID: 38529 RVA: 0x00407D30 File Offset: 0x00405F30
		protected IEnumerable<SPCalendarItem> RetrieveFromObjectModel(string viewType, string selectedDate, Dictionary<string, string> parameters)
		{
			CalendarItemRetriever calendarItemRetriever = this.CreateItemRetriever(parameters);
			if (calendarItemRetriever == null)
			{
				return new List<SPCalendarItem>();
			}
			IEnumerable<SPItem> enumerable = calendarItemRetriever.RetrieveItems(this.TargetList, this.TargetView, viewType, selectedDate, this.Settings.TimeZone, SPContext.Current.RegionalSettings.TimeZone);
			return calendarItemRetriever.ConvertItemType(enumerable);
		}

		// Token: 0x06009682 RID: 38530 RVA: 0x00407D84 File Offset: 0x00405F84
		private CalendarItemRetriever CreateItemRetriever(Dictionary<string, string> parameters)
		{
			CalendarItemRetriever calendarItemRetriever = new CalendarItemRetriever();
			string text;
			if ((text = parameters["EntityType"]) != null)
			{
				if (!(text == "0"))
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							goto IL_0121;
						}
						calendarItemRetriever.SetFilterResources(new int[] { Convert.ToInt32(parameters["Id"], CultureInfo.InvariantCulture) });
					}
					else
					{
						if (!parameters.ContainsKey("AccountName"))
						{
							return null;
						}
						SPWeb parentWeb = this.TargetList.ParentWeb;
						SPUser byLoginNoThrow = parentWeb.SiteUsers.GetByLoginNoThrow(parameters["AccountName"]);
						if (byLoginNoThrow == null)
						{
							return null;
						}
						SPGroupCollection groups = byLoginNoThrow.Groups;
						groups.Undirty();
						List<int> list = new List<int>();
						list.Add(byLoginNoThrow.ID);
						foreach (object obj in groups)
						{
							SPGroup spgroup = (SPGroup)obj;
							list.Add(spgroup.ID);
						}
						calendarItemRetriever.SetFilterUsers(list);
					}
				}
				return calendarItemRetriever;
			}
			IL_0121:
			throw SPUtility.GetStandardArgumentException("EventType");
		}
	}
}
