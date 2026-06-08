using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ColumnToSPFieldHandlerChoice : ColumnToSPFieldHandlerWithAccessObject
{
	internal ColumnToSPFieldHandlerChoice(DataTableIdentifier tableIdentifier, DataColumn dataColumn, AccessProperties accessProperties)
		: base(tableIdentifier, dataColumn, accessProperties, (SPFieldType)6)
	{
	}

	protected override void PrepareFieldSettings(SPField spField)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		try
		{
			bool flag = false;
			ULS.SendTraceTag(21104149u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerChoice.PrepareFieldSettings: Add Choice options of Choice Field '{0}'. SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
			SPFieldChoice val = (SPFieldChoice)spField;
			if (((SPFieldMultiChoice)val).Choices.Count > 0)
			{
				ULS.SendTraceTag(21104150u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerChoice.PrepareFieldSettings: Cleaning up existing Choice options of Choice Field '{0}'. SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
				((SPFieldMultiChoice)val).Choices.Clear();
				flag = true;
			}
			List<string> valueList = GetValueList(AccessObjectProperties.Lookup.Values);
			if (valueList.Count > 0)
			{
				ULS.SendTraceTag(21104151u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerChoice.SetChoiceField: Adding '{0}' Choice values provided to set Choice field '{1}' on the SharePoint List='{2}'; ListId='{3}'.", valueList.Count, ((SPField)val).Title, ((SPField)val).ParentList.Title, ((SPField)val).ParentList.ID);
				string[] array = new string[valueList.Count];
				valueList.CopyTo(array);
				((SPFieldMultiChoice)val).Choices.AddRange(array);
				flag = true;
			}
			if (flag)
			{
				ULS.SendTraceTag(21104152u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerChoice.SetChoiceField: Updating Choice field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", ((SPField)val).Title, ((SPField)val).ParentList.Title, ((SPField)val).ParentList.ID);
				((SPField)val).Update();
			}
			ULS.SendTraceTag(21104153u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerChoice.PrepareFieldSettings: Finish Adding Choice options of Choice Field '{0}'. SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21104154u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ColumnToSPFieldHandlerChoice.PrepareFieldSettings: Failed to Add Choice options of Choice Field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spField.ParentList.Title, spField.ParentList.ID);
		}
	}

	protected override bool SetValue(SPListItem spListItem, DataRow dataRow)
	{
		ULS.SendTraceTag(21104155u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerChoice.SetValue: Start    Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		SPField val = ExportToSharePointListSPObjectManager.TryGetSPField(spListItem, FieldName);
		spListItem[val.Id] = dataRow[base.ColumnName];
		ULS.SendTraceTag(21104156u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ColumnToSPFieldHandlerChoice.SetValue: Complete Transfer data from data string for field '{0}' on the SharePoint List='{1}'; ListId='{2}'.", FieldName, spListItem.ParentList.Title, spListItem.ParentList.ID);
		return true;
	}

	private static List<string> GetValueList(string lookupValues)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(lookupValues))
		{
			return list;
		}
		string pattern = "\".*?((\";)+|(\"$))";
		MatchCollection matchCollection = Regex.Matches(lookupValues, pattern);
		foreach (Match item2 in matchCollection)
		{
			string text = item2.Value.TrimEnd(';');
			string item = string.Empty;
			if (text.Length > 2)
			{
				item = text.Substring(1, text.Length - 2);
			}
			else
			{
				ULS.SendTraceTag(21104157u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "ColumnToSPFieldHandlerChoice.GetValueList: Empty Choice value extracted from raw string '{0}'.", item2.Value);
			}
			list.Add(item);
		}
		if (list.Count == 0)
		{
			ULS.SendTraceTag(21104158u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ColumnToSPFieldHandlerChoice.GetValueList: No Lookup values are resolved from '{0}'", lookupValues);
		}
		return list;
	}
}
