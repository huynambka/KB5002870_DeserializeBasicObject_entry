using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200141A RID: 5146
	[ClientCallableType(Name = "FieldStringValues", ServerTypeId = "542fa9df-ac22-4fdb-8ba3-dab6060c2de4", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetFieldValue", SampleUrl = "{apiroot}/web/lists({listid})/items({itemid})/fieldvaluesashtml")]
	internal class SPFieldStringValues
	{
		// Token: 0x0600CE9C RID: 52892 RVA: 0x00528F34 File Offset: 0x00527134
		internal SPFieldStringValues(SPListItem item, SPFieldValuesType type)
		{
			this.m_item = item;
			this.m_type = type;
		}

		// Token: 0x17003E97 RID: 16023
		// (get) Token: 0x0600CE9D RID: 52893 RVA: 0x00528F4A File Offset: 0x0052714A
		internal string[] FieldNames
		{
			get
			{
				return this.m_item.FieldNames;
			}
		}

		// Token: 0x0600CE9E RID: 52894 RVA: 0x00528F58 File Offset: 0x00527158
		internal string GetFieldValue(string fieldName)
		{
			object obj = this.m_item.GetFieldValue(fieldName);
			SPField fieldByInternalName = this.m_item.Fields.GetFieldByInternalName(fieldName);
			SPFieldDateTime spfieldDateTime = fieldByInternalName as SPFieldDateTime;
			if (obj != null && spfieldDateTime != null)
			{
				bool flag = true;
				if (this.m_item.ListItems.QueryInternal != null && this.m_item.ListItems.QueryInternal.DatesInUtc)
				{
					flag = false;
				}
				if (flag)
				{
					DateTime dateTime = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)obj);
					obj = dateTime;
				}
			}
			string text = null;
			switch (this.m_type)
			{
			case SPFieldValuesType.FieldValueAsText:
				text = fieldByInternalName.GetFieldValueAsText(obj);
				break;
			case SPFieldValuesType.FieldValueAsHtml:
				text = fieldByInternalName.GetFieldValueAsHtml(obj);
				break;
			case SPFieldValuesType.FieldValueForEdit:
				text = fieldByInternalName.GetFieldValueForEdit(obj);
				break;
			}
			return text;
		}

		// Token: 0x0400841F RID: 33823
		private SPListItem m_item;

		// Token: 0x04008420 RID: 33824
		private SPFieldValuesType m_type;
	}
}
