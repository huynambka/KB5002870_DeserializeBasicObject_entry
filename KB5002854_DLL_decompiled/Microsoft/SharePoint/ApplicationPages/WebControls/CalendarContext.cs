using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.WebControls;

internal class CalendarContext
{
	private const string DS_JSON_FORMAT = "{{id:'{0}',name:'{1}',color:'{2}',formUrl:'{3}',primary:{4}, disableDrag:{5}}}";

	private const string SERVICE_URL = "CalendarService.ashx";

	private List<ICalendarAccessor> m_dataSources = new List<ICalendarAccessor>();

	private bool ListItemsDraggable { get; set; }

	internal bool ExchangeEnabled { get; set; }

	internal bool IsPostBack { get; set; }

	internal string AM12String { get; set; }

	internal string ServiceUrl { get; set; }

	internal string CtxId { get; set; }

	internal bool EnablePeople { get; set; }

	internal bool EnableResource { get; set; }

	internal bool UsePostBack { get; set; }

	internal bool CanUserCreateItem { get; set; }

	internal string SharedPickerClientId { get; set; }

	internal string ReservationContentTypeId { get; set; }

	internal CalendarContext(string ctxid)
	{
		CtxId = ctxid;
		UsePostBack = true;
	}

	internal void AddAccessor(ICalendarAccessor info)
	{
		if (info.AccessorType == "Exchange")
		{
			ExchangeEnabled = true;
		}
		m_dataSources.Add(info);
	}

	internal void AttachList(SPView view)
	{
		SPList parentList = view.ParentList;
		EnablePeople = parentList.EnablePeopleSelector;
		EnableResource = parentList.EnableResourceSelector;
		CanUserCreateItem = parentList.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
		ServiceUrl = GetServiceUrl(parentList.ParentWeb);
		string[] array = CalendarSourceView.RetrieveDateFieldNames(view.Query);
		if (array[0] != null && array[1] != null)
		{
			SPField fieldByInternalName = parentList.Fields.GetFieldByInternalName(array[0], bThrowException: false);
			SPField fieldByInternalName2 = parentList.Fields.GetFieldByInternalName(array[1], bThrowException: false);
			if (fieldByInternalName == null || fieldByInternalName2 == null || fieldByInternalName.ReadOnlyField || fieldByInternalName2.ReadOnlyField || array[0] == "Modified" || array[0] == "Created" || array[1] == "Modified" || array[1] == "Created")
			{
				ListItemsDraggable = false;
			}
			else
			{
				ListItemsDraggable = true;
			}
		}
		if (parentList.ContentTypesEnabled)
		{
			ReservationContentTypeId = SPBuiltInContentTypeId.ResourceReservation.ToString();
		}
		if (parentList.ParentWeb.UIVersion >= 4)
		{
			UsePostBack = false;
		}
	}

	internal static string GetServiceUrl(SPWeb web)
	{
		string text = web.ServerRelativeUrl;
		if (!text.EndsWith("/", StringComparison.Ordinal))
		{
			text += "/";
		}
		return SPHttpUtility.UrlPathEncode(text, allowHashParameter: false) + SPUtility.GetLayoutsFolder(web) + "/CalendarService.ashx";
	}

	internal string GenerateJSON()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		GenerateParameterJSON(stringBuilder, "ctxId", CtxId).Append(",");
		GenerateParameterJSON(stringBuilder, "dataSources", GenerateDataSourcesJSON(), json: true).Append(",");
		GenerateParameterJSON(stringBuilder, "userInfo", CalendarUserInfo.GenerateJSON(IsPostBack), json: true).Append(",");
		GenerateParameterJSON(stringBuilder, "enablePeople", EnablePeople).Append(",");
		GenerateParameterJSON(stringBuilder, "enableResource", EnableResource).Append(",");
		GenerateParameterJSON(stringBuilder, "usePostBack", UsePostBack).Append(",");
		GenerateParameterJSON(stringBuilder, "canUserCreateItem", CanUserCreateItem).Append(",");
		GenerateParameterJSON(stringBuilder, "sharedPickerClientId", SharedPickerClientId).Append(",");
		GenerateParameterJSON(stringBuilder, "reservationContentTypeId", ReservationContentTypeId).Append(",");
		GenerateParameterJSON(stringBuilder, "aM12String", AM12String.ToLowerInvariant()).Append(",");
		GenerateParameterJSON(stringBuilder, "serviceUrl", ServiceUrl);
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private StringBuilder GenerateParameterJSON(StringBuilder sb, string name, object value)
	{
		return GenerateParameterJSON(sb, name, value, json: false);
	}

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
			string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(value.ToString());
			sb.Append("'").Append(value2).Append("'");
		}
		return sb;
	}

	private string GenerateDataSourcesJSON()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		for (int i = 0; i < m_dataSources.Count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.AppendFormat("{{id:'{0}',name:'{1}',color:'{2}',formUrl:'{3}',primary:{4}, disableDrag:{5}}}", m_dataSources[i].Id, (m_dataSources[i].Title == null) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(m_dataSources[i].Title), SPHttpUtility.EcmaScriptStringLiteralEncode(m_dataSources[i].Color), SPHttpUtility.EcmaScriptStringLiteralEncode(m_dataSources[i].GetFormUrl()), (m_dataSources[i].Id == Guid.Empty) ? "true" : "false", (m_dataSources[i].Id == Guid.Empty && ListItemsDraggable) ? "false" : "true");
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
