using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls
{
	// Token: 0x02000D70 RID: 3440
	internal class CalendarContext
	{
		// Token: 0x0600944E RID: 37966 RVA: 0x003FAC97 File Offset: 0x003F8E97
		internal CalendarContext(string ctxid)
		{
			this.CtxId = ctxid;
			this.UsePostBack = true;
		}

		// Token: 0x0600944F RID: 37967 RVA: 0x003FACB8 File Offset: 0x003F8EB8
		internal void AddAccessor(ICalendarAccessor info)
		{
			if (info.AccessorType == "Exchange")
			{
				this.ExchangeEnabled = true;
			}
			this.m_dataSources.Add(info);
		}

		// Token: 0x06009450 RID: 37968 RVA: 0x003FACE0 File Offset: 0x003F8EE0
		internal void AttachList(SPView view)
		{
			SPList parentList = view.ParentList;
			this.EnablePeople = parentList.EnablePeopleSelector;
			this.EnableResource = parentList.EnableResourceSelector;
			this.CanUserCreateItem = parentList.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
			this.ServiceUrl = CalendarContext.GetServiceUrl(parentList.ParentWeb);
			string[] array = CalendarSourceView.RetrieveDateFieldNames(view.Query);
			if (array[0] != null && array[1] != null)
			{
				SPField fieldByInternalName = parentList.Fields.GetFieldByInternalName(array[0], false);
				SPField fieldByInternalName2 = parentList.Fields.GetFieldByInternalName(array[1], false);
				if (fieldByInternalName == null || fieldByInternalName2 == null || fieldByInternalName.ReadOnlyField || fieldByInternalName2.ReadOnlyField || array[0] == "Modified" || array[0] == "Created" || array[1] == "Modified" || array[1] == "Created")
				{
					this.ListItemsDraggable = false;
				}
				else
				{
					this.ListItemsDraggable = true;
				}
			}
			if (parentList.ContentTypesEnabled)
			{
				this.ReservationContentTypeId = SPBuiltInContentTypeId.ResourceReservation.ToString();
			}
			if (parentList.ParentWeb.UIVersion >= 4)
			{
				this.UsePostBack = false;
			}
		}

		// Token: 0x06009451 RID: 37969 RVA: 0x003FAE00 File Offset: 0x003F9000
		internal static string GetServiceUrl(SPWeb web)
		{
			string text = web.ServerRelativeUrl;
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			return SPHttpUtility.UrlPathEncode(text, false) + SPUtility.GetLayoutsFolder(web) + "/CalendarService.ashx";
		}

		// Token: 0x06009452 RID: 37970 RVA: 0x003FAE48 File Offset: 0x003F9048
		internal string GenerateJSON()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			this.GenerateParameterJSON(stringBuilder, "ctxId", this.CtxId).Append(",");
			this.GenerateParameterJSON(stringBuilder, "dataSources", this.GenerateDataSourcesJSON(), true).Append(",");
			this.GenerateParameterJSON(stringBuilder, "userInfo", CalendarUserInfo.GenerateJSON(this.IsPostBack), true).Append(",");
			this.GenerateParameterJSON(stringBuilder, "enablePeople", this.EnablePeople).Append(",");
			this.GenerateParameterJSON(stringBuilder, "enableResource", this.EnableResource).Append(",");
			this.GenerateParameterJSON(stringBuilder, "usePostBack", this.UsePostBack).Append(",");
			this.GenerateParameterJSON(stringBuilder, "canUserCreateItem", this.CanUserCreateItem).Append(",");
			this.GenerateParameterJSON(stringBuilder, "sharedPickerClientId", this.SharedPickerClientId).Append(",");
			this.GenerateParameterJSON(stringBuilder, "reservationContentTypeId", this.ReservationContentTypeId).Append(",");
			this.GenerateParameterJSON(stringBuilder, "aM12String", this.AM12String.ToLowerInvariant()).Append(",");
			this.GenerateParameterJSON(stringBuilder, "serviceUrl", this.ServiceUrl);
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x06009453 RID: 37971 RVA: 0x003FAFCE File Offset: 0x003F91CE
		private StringBuilder GenerateParameterJSON(StringBuilder sb, string name, object value)
		{
			return this.GenerateParameterJSON(sb, name, value, false);
		}

		// Token: 0x06009454 RID: 37972 RVA: 0x003FAFDC File Offset: 0x003F91DC
		private StringBuilder GenerateParameterJSON(StringBuilder sb, string name, object value, bool json)
		{
			sb.Append(name).Append(":");
			if (value == null)
			{
				sb.Append("null");
			}
			else if (json)
			{
				sb.Append(value.ToString());
			}
			else if (value.GetType() == typeof(bool))
			{
				sb.Append(((bool)value) ? "true" : "false");
			}
			else
			{
				string text = SPHttpUtility.EcmaScriptStringLiteralEncode(value.ToString());
				sb.Append("'").Append(text).Append("'");
			}
			return sb;
		}

		// Token: 0x06009455 RID: 37973 RVA: 0x003FB07C File Offset: 0x003F927C
		private string GenerateDataSourcesJSON()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			for (int i = 0; i < this.m_dataSources.Count; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.AppendFormat("{{id:'{0}',name:'{1}',color:'{2}',formUrl:'{3}',primary:{4}, disableDrag:{5}}}", new object[]
				{
					this.m_dataSources[i].Id,
					(this.m_dataSources[i].Title == null) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_dataSources[i].Title),
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_dataSources[i].Color),
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_dataSources[i].GetFormUrl()),
					(this.m_dataSources[i].Id == Guid.Empty) ? "true" : "false",
					(this.m_dataSources[i].Id == Guid.Empty && this.ListItemsDraggable) ? "false" : "true"
				});
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17002C89 RID: 11401
		// (get) Token: 0x06009456 RID: 37974 RVA: 0x003FB1CA File Offset: 0x003F93CA
		// (set) Token: 0x06009457 RID: 37975 RVA: 0x003FB1D2 File Offset: 0x003F93D2
		private bool ListItemsDraggable { get; set; }

		// Token: 0x17002C8A RID: 11402
		// (get) Token: 0x06009458 RID: 37976 RVA: 0x003FB1DB File Offset: 0x003F93DB
		// (set) Token: 0x06009459 RID: 37977 RVA: 0x003FB1E3 File Offset: 0x003F93E3
		internal bool ExchangeEnabled { get; set; }

		// Token: 0x17002C8B RID: 11403
		// (get) Token: 0x0600945A RID: 37978 RVA: 0x003FB1EC File Offset: 0x003F93EC
		// (set) Token: 0x0600945B RID: 37979 RVA: 0x003FB1F4 File Offset: 0x003F93F4
		internal bool IsPostBack { get; set; }

		// Token: 0x17002C8C RID: 11404
		// (get) Token: 0x0600945C RID: 37980 RVA: 0x003FB1FD File Offset: 0x003F93FD
		// (set) Token: 0x0600945D RID: 37981 RVA: 0x003FB205 File Offset: 0x003F9405
		internal string AM12String { get; set; }

		// Token: 0x17002C8D RID: 11405
		// (get) Token: 0x0600945E RID: 37982 RVA: 0x003FB20E File Offset: 0x003F940E
		// (set) Token: 0x0600945F RID: 37983 RVA: 0x003FB216 File Offset: 0x003F9416
		internal string ServiceUrl { get; set; }

		// Token: 0x17002C8E RID: 11406
		// (get) Token: 0x06009460 RID: 37984 RVA: 0x003FB21F File Offset: 0x003F941F
		// (set) Token: 0x06009461 RID: 37985 RVA: 0x003FB227 File Offset: 0x003F9427
		internal string CtxId { get; set; }

		// Token: 0x17002C8F RID: 11407
		// (get) Token: 0x06009462 RID: 37986 RVA: 0x003FB230 File Offset: 0x003F9430
		// (set) Token: 0x06009463 RID: 37987 RVA: 0x003FB238 File Offset: 0x003F9438
		internal bool EnablePeople { get; set; }

		// Token: 0x17002C90 RID: 11408
		// (get) Token: 0x06009464 RID: 37988 RVA: 0x003FB241 File Offset: 0x003F9441
		// (set) Token: 0x06009465 RID: 37989 RVA: 0x003FB249 File Offset: 0x003F9449
		internal bool EnableResource { get; set; }

		// Token: 0x17002C91 RID: 11409
		// (get) Token: 0x06009466 RID: 37990 RVA: 0x003FB252 File Offset: 0x003F9452
		// (set) Token: 0x06009467 RID: 37991 RVA: 0x003FB25A File Offset: 0x003F945A
		internal bool UsePostBack { get; set; }

		// Token: 0x17002C92 RID: 11410
		// (get) Token: 0x06009468 RID: 37992 RVA: 0x003FB263 File Offset: 0x003F9463
		// (set) Token: 0x06009469 RID: 37993 RVA: 0x003FB26B File Offset: 0x003F946B
		internal bool CanUserCreateItem { get; set; }

		// Token: 0x17002C93 RID: 11411
		// (get) Token: 0x0600946A RID: 37994 RVA: 0x003FB274 File Offset: 0x003F9474
		// (set) Token: 0x0600946B RID: 37995 RVA: 0x003FB27C File Offset: 0x003F947C
		internal string SharedPickerClientId { get; set; }

		// Token: 0x17002C94 RID: 11412
		// (get) Token: 0x0600946C RID: 37996 RVA: 0x003FB285 File Offset: 0x003F9485
		// (set) Token: 0x0600946D RID: 37997 RVA: 0x003FB28D File Offset: 0x003F948D
		internal string ReservationContentTypeId { get; set; }

		// Token: 0x04005271 RID: 21105
		private const string DS_JSON_FORMAT = "{{id:'{0}',name:'{1}',color:'{2}',formUrl:'{3}',primary:{4}, disableDrag:{5}}}";

		// Token: 0x04005272 RID: 21106
		private const string SERVICE_URL = "CalendarService.ashx";

		// Token: 0x04005273 RID: 21107
		private List<ICalendarAccessor> m_dataSources = new List<ICalendarAccessor>();
	}
}
