using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB9 RID: 11705
	internal class DataFormDdwRuntime : BaseDdwRuntime
	{
		// Token: 0x0601C646 RID: 116294 RVA: 0x009ADF90 File Offset: 0x009AC190
		public string DataBind(string op, string controlId, string propertyName, string eventName, string keyField, string keyValue, string dataField)
		{
			base.Wp.AddDataBinding(op, controlId, propertyName, eventName, keyField, keyValue, dataField);
			return string.Empty;
		}

		// Token: 0x0601C647 RID: 116295 RVA: 0x009ADFB0 File Offset: 0x009AC1B0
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

		// Token: 0x0601C648 RID: 116296 RVA: 0x009AE044 File Offset: 0x009AC244
		public string CurrentRights()
		{
			SPBasePermissions spbasePermissions = this.CurrentPermissions();
			if (spbasePermissions != SPBasePermissions.EmptyMask)
			{
				return spbasePermissions.ToString("x");
			}
			return string.Empty;
		}

		// Token: 0x0601C649 RID: 116297 RVA: 0x009AE074 File Offset: 0x009AC274
		private SPBasePermissions CurrentPermissions()
		{
			if (this.wp is DataFormWebPart)
			{
				DataFormWebPart dataFormWebPart = this.wp as DataFormWebPart;
				if (dataFormWebPart.ListItem != null && dataFormWebPart.ListItem.ID != 0)
				{
					return dataFormWebPart.ListItem.EffectiveBasePermissionsForUI;
				}
				if (dataFormWebPart.SPList != null)
				{
					return dataFormWebPart.SPList.EffectiveBasePermissionsForUI;
				}
				if (this.wp.Web != null)
				{
					return this.wp.Web.EffectiveBasePermissions;
				}
			}
			return SPBasePermissions.EmptyMask;
		}

		// Token: 0x0601C64A RID: 116298 RVA: 0x009AE0F0 File Offset: 0x009AC2F0
		public bool IfHasRights(ulong permissions)
		{
			if (permissions == 9223372036854775808UL)
			{
				permissions -= 1UL;
			}
			SPBasePermissions spbasePermissions = this.CurrentPermissions();
			if (spbasePermissions == SPBasePermissions.EmptyMask)
			{
				return false;
			}
			SPBasePermissions spbasePermissions2 = (SPBasePermissions)permissions;
			return (spbasePermissions & spbasePermissions2) == spbasePermissions2;
		}

		// Token: 0x0601C64B RID: 116299 RVA: 0x009AE128 File Offset: 0x009AC328
		public string GetUserID(string fieldName)
		{
			if (this.wp.SPList == null)
			{
				return string.Empty;
			}
			if (!(this.wp is DataFormWebPart))
			{
				return string.Empty;
			}
			DataFormWebPart dataFormWebPart = this.wp as DataFormWebPart;
			if (dataFormWebPart.ListItem == null)
			{
				return string.Empty;
			}
			SPField fieldByInternalName = dataFormWebPart.ListItem.Fields.GetFieldByInternalName(fieldName, false);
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

		// Token: 0x0601C64C RID: 116300 RVA: 0x009AE1D0 File Offset: 0x009AC3D0
		public override string URLLookup(string listName, string FieldAttributeName, string FieldPosition)
		{
			if (this.wp.SPList == null)
			{
				return string.Empty;
			}
			if (!(this.wp is DataFormWebPart))
			{
				return string.Empty;
			}
			DataFormWebPart dataFormWebPart = this.wp as DataFormWebPart;
			if (dataFormWebPart.ListItem == null)
			{
				return string.Empty;
			}
			string text3;
			try
			{
				dataFormWebPart.InitializeFormUrl();
				string text = dataFormWebPart.FormUrl[listName];
				SPField fieldByInternalName = dataFormWebPart.ListItem.Fields.GetFieldByInternalName(FieldAttributeName);
				if (fieldByInternalName != null)
				{
					SPListItem splistItem = dataFormWebPart.ListItem;
					int num = Convert.ToInt32(FieldPosition, CultureInfo.InvariantCulture);
					if (splistItem.ID != num)
					{
						splistItem = dataFormWebPart.ListItem.ListItems.GetItemById(num);
					}
					string text2 = string.Empty;
					object obj = splistItem[FieldAttributeName];
					if (obj != null)
					{
						text2 = obj.ToString();
					}
					if (listName == "UserInfo")
					{
						if (fieldByInternalName is SPFieldLookup)
						{
							text2 = ListItemNavigator.RemoveSeparator(text2);
						}
						return SPHttpUtility.UrlPathEncodeEx(SPUtility.GetWebLayoutsFolder(dataFormWebPart.Web) + "userdisp.aspx?ID=" + dataFormWebPart.UserIDs[text2], true);
					}
					if (fieldByInternalName is SPFieldLookup && !string.IsNullOrEmpty(text2))
					{
						return SPHttpUtility.UrlPathEncodeEx(text, true) + "?ID=" + BaseDdwRuntime.GetStringBeforeSeparator(text2);
					}
				}
				text3 = SPHttpUtility.UrlPathEncodeEx(text, true) + "?ID=1";
			}
			catch (Exception)
			{
				text3 = string.Empty;
			}
			return text3;
		}

		// Token: 0x0601C64D RID: 116301 RVA: 0x009AE350 File Offset: 0x009AC550
		public string GenFireWorkflowStart(string listName, string itemID, string workflowId, string workflowParams)
		{
			return base.GenFireServerEvent(string.Concat(new string[] { "__workflowStart={", listName, ",", itemID, ",", workflowId, ",", workflowParams, "};__redirectSource;__redirectToList={listName};" }));
		}

		// Token: 0x0601C64E RID: 116302 RVA: 0x009AE3AC File Offset: 0x009AC5AC
		public string GenFireWorkflowTaskComplete(string taskID, string taskListName)
		{
			return base.GenFireServerEvent(string.Concat(new string[] { "__update;__workflowTaskComplete={", taskID, "*", taskListName, "};__commit;__redirectSource;__redirectToList={taskListName};" }));
		}

		// Token: 0x0601C64F RID: 116303 RVA: 0x009AE3EC File Offset: 0x009AC5EC
		public string Random(string lowVal, string highVal)
		{
			int num = int.Parse(lowVal, CultureInfo.InvariantCulture);
			int num2 = int.Parse(highVal, CultureInfo.InvariantCulture);
			bool flag = num2 > num;
			if (DataFormDdwRuntime._randGenerator == null)
			{
				DataFormDdwRuntime._randGenerator = new Random();
			}
			return DataFormDdwRuntime._randGenerator.Next(flag ? num : num2, (flag ? num2 : num) + 1).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x040179D5 RID: 96725
		private static Random _randGenerator;
	}
}
