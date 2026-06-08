using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class DataFormDdwRuntime : BaseDdwRuntime
{
	private static Random _randGenerator;

	public string DataBind(string op, string controlId, string propertyName, string eventName, string keyField, string keyValue, string dataField)
	{
		base.Wp.AddDataBinding(op, controlId, propertyName, eventName, keyField, keyValue, dataField);
		return string.Empty;
	}

	public string EscapeDelims(string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str);
		stringBuilder.Replace(",", "_x002C_");
		stringBuilder.Replace("=", "_x003D_");
		stringBuilder.Replace(";", "_x003B_");
		stringBuilder.Replace("'", "_x0027_");
		stringBuilder.Replace("{", "_x007B_");
		stringBuilder.Replace("}", "_x007D_");
		stringBuilder.Replace("\"", "_x0022_");
		return stringBuilder.ToString();
	}

	public string CurrentRights()
	{
		SPBasePermissions sPBasePermissions = CurrentPermissions();
		if (sPBasePermissions != SPBasePermissions.EmptyMask)
		{
			return sPBasePermissions.ToString("x");
		}
		return string.Empty;
	}

	private SPBasePermissions CurrentPermissions()
	{
		if (wp is DataFormWebPart)
		{
			DataFormWebPart dataFormWebPart = wp as DataFormWebPart;
			if (dataFormWebPart.ListItem != null && dataFormWebPart.ListItem.ID != 0)
			{
				return dataFormWebPart.ListItem.EffectiveBasePermissionsForUI;
			}
			if (dataFormWebPart.SPList != null)
			{
				return dataFormWebPart.SPList.EffectiveBasePermissionsForUI;
			}
			if (wp.Web != null)
			{
				return wp.Web.EffectiveBasePermissions;
			}
		}
		return SPBasePermissions.EmptyMask;
	}

	public bool IfHasRights(ulong permissions)
	{
		if (permissions == 9223372036854775808uL)
		{
			permissions--;
		}
		SPBasePermissions sPBasePermissions = CurrentPermissions();
		if (sPBasePermissions == SPBasePermissions.EmptyMask)
		{
			return false;
		}
		SPBasePermissions sPBasePermissions2 = (SPBasePermissions)permissions;
		return (sPBasePermissions & sPBasePermissions2) == sPBasePermissions2;
	}

	public string GetUserID(string fieldName)
	{
		if (wp.SPList == null)
		{
			return string.Empty;
		}
		DataFormWebPart dataFormWebPart = null;
		if (wp is DataFormWebPart)
		{
			dataFormWebPart = wp as DataFormWebPart;
			if (dataFormWebPart.ListItem == null)
			{
				return string.Empty;
			}
			SPField fieldByInternalName = dataFormWebPart.ListItem.Fields.GetFieldByInternalName(fieldName, bThrowException: false);
			if (fieldByInternalName is SPFieldUser)
			{
				object obj = dataFormWebPart.ListItem[fieldName];
				if (obj != null)
				{
					string text = obj.ToString();
					int num = text.IndexOf(";#");
					if (num == -1)
					{
						return text;
					}
					return text.Substring(0, num);
				}
			}
			return string.Empty;
		}
		return string.Empty;
	}

	public override string URLLookup(string listName, string FieldAttributeName, string FieldPosition)
	{
		if (wp.SPList == null)
		{
			return string.Empty;
		}
		DataFormWebPart dataFormWebPart = null;
		if (wp is DataFormWebPart)
		{
			dataFormWebPart = wp as DataFormWebPart;
			if (dataFormWebPart.ListItem == null)
			{
				return string.Empty;
			}
			try
			{
				dataFormWebPart.InitializeFormUrl();
				string urlToEncode = dataFormWebPart.FormUrl[listName];
				SPField fieldByInternalName = dataFormWebPart.ListItem.Fields.GetFieldByInternalName(FieldAttributeName);
				if (fieldByInternalName != null)
				{
					SPListItem sPListItem = dataFormWebPart.ListItem;
					int num = Convert.ToInt32(FieldPosition, CultureInfo.InvariantCulture);
					if (sPListItem.ID != num)
					{
						sPListItem = dataFormWebPart.ListItem.ListItems.GetItemById(num);
					}
					string text = string.Empty;
					object obj = sPListItem[FieldAttributeName];
					if (obj != null)
					{
						text = obj.ToString();
					}
					if (listName == "UserInfo")
					{
						if (fieldByInternalName is SPFieldLookup)
						{
							text = ListItemNavigator.RemoveSeparator(text);
						}
						return SPHttpUtility.UrlPathEncodeEx(SPUtility.GetWebLayoutsFolder(dataFormWebPart.Web) + "userdisp.aspx?ID=" + dataFormWebPart.UserIDs[text], allowHashParameter: true);
					}
					if (fieldByInternalName is SPFieldLookup && !string.IsNullOrEmpty(text))
					{
						return SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true) + "?ID=" + BaseDdwRuntime.GetStringBeforeSeparator(text);
					}
				}
				return SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true) + "?ID=1";
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	public string GenFireWorkflowStart(string listName, string itemID, string workflowId, string workflowParams)
	{
		return GenFireServerEvent("__workflowStart={" + listName + "," + itemID + "," + workflowId + "," + workflowParams + "};__redirectSource;__redirectToList={listName};");
	}

	public string GenFireWorkflowTaskComplete(string taskID, string taskListName)
	{
		return GenFireServerEvent("__update;__workflowTaskComplete={" + taskID + "*" + taskListName + "};__commit;__redirectSource;__redirectToList={taskListName};");
	}

	public string Random(string lowVal, string highVal)
	{
		int num = int.Parse(lowVal, CultureInfo.InvariantCulture);
		int num2 = int.Parse(highVal, CultureInfo.InvariantCulture);
		bool flag = num2 > num;
		if (_randGenerator == null)
		{
			_randGenerator = new Random();
		}
		return _randGenerator.Next(flag ? num : num2, (flag ? num2 : num) + 1).ToString(CultureInfo.InvariantCulture);
	}
}
