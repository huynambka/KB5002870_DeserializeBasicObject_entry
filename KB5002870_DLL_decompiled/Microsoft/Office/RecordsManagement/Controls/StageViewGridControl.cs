using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.RecordsManagement.Controls;

public class StageViewGridControl : SPGridView
{
	private enum ScheduleDataTableMode
	{
		ViewMode,
		EditMode,
		Reporting
	}

	private const string DataTableKey = "StageDataTable";

	private const string RetentionXmlKey = "RetentionXml";

	internal const string ScheduleTypeColumnInternalName = "ScheduleType";

	private const string EventColumnInternalName = "Event";

	private const string ActionColumnInternalName = "Action";

	private const string RecurrenceColumnInternalName = "Recurrence";

	private const string OccurrenceColumnInternalName = "Occurrence";

	private const string StageIdColumnInternalName = "__stId";

	private const string StageDataColumnInternalName = "__stData";

	internal const string PropertystageId = "stageID";

	internal const string PropertyScheduleId = "scheduleID";

	internal const string Propertyeventbased = "eventbased";

	internal const string PropertyisProperty = "isProperty";

	internal const string Propertyoffset = "offset";

	internal const string PropertytimeUnit = "timeUnit";

	internal const string PropertyeventId = "eventId";

	internal const string PropertyactionId = "actionId";

	internal const string PropertyactionName = "actionName";

	internal const string PropertyactionLocn = "actionLocn";

	internal const string PropertyactionStr = "actionStr";

	internal const string Propertyrecur = "recur";

	internal const string PropertyrecurOffset = "recurOffset";

	internal const string PropertyrecurUnit = "recurUnit";

	internal const string PropertyOpDel = "delete";

	internal const string PropertyOpEdit = "edit";

	internal const string PropertyOpAdd = "add";

	internal const string ActionIdWorkflowAction = "WorkflowAction";

	internal const string ActionIdSendToAction = "SendToAction";

	private DataSet RetentionStagesDataSet;

	private static readonly string[] ReportingDataTableColumns = new string[4] { "ScheduleType", "Event", "Action", "Recurrence" };

	private bool isEdit;

	private SPContentType ctxContentType;

	private SPList list;

	private SPListItem item;

	private ScheduleType schedule;

	private string menuTemplateId;

	public string CustomRetentionXml
	{
		get
		{
			return ((Control)(object)this).ViewState["CustomData"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["CustomData"] = value;
		}
	}

	public bool IsEditMode
	{
		get
		{
			return isEdit;
		}
		set
		{
			isEdit = value;
		}
	}

	public SPContentType CtxContentType
	{
		get
		{
			return ctxContentType;
		}
		set
		{
			ctxContentType = value;
		}
	}

	public SPList CtxList
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	public SPListItem CtxItem
	{
		get
		{
			return item;
		}
		set
		{
			item = value;
			if (item != null)
			{
				CtxContentType = item.ContentType;
				CtxList = item.ParentList;
				CtxSchedule = Expiration.GetScheduleForItem(item);
			}
		}
	}

	public ScheduleType CtxSchedule
	{
		get
		{
			return schedule;
		}
		set
		{
			schedule = value;
		}
	}

	public string MenuTemplateId
	{
		get
		{
			return menuTemplateId;
		}
		set
		{
			menuTemplateId = value;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((SPGridView)this).OnInit(e);
		((GridView)this).HeaderStyle.CssClass = "ms-authoringcontrols";
		((Control)(object)this).Page.LoadComplete += OnLoadComplete;
	}

	private void OnLoadComplete(object sender, EventArgs e)
	{
		((GridView)(object)this).EmptyDataText = string.Empty;
		if (RetentionStagesDataSet == null)
		{
			RetentionStagesDataSet = new DataSet();
			RetentionStagesDataSet.Locale = CultureInfo.CurrentUICulture;
			InitGridView();
		}
		if (RetentionStagesDataSet.Tables.Count > 0)
		{
			CreateDataSet();
			((BaseDataBoundControl)(object)this).DataSource = RetentionStagesDataSet;
			((GridView)(object)this).AutoGenerateColumns = false;
			((Control)(object)this).DataBind();
		}
	}

	private void InitGridView()
	{
		if (RetentionStagesDataSet.Tables.Contains("StageDataTable"))
		{
			RetentionStagesDataSet.Tables.Remove("StageDataTable");
		}
		DataTable dTable = new DataTable("StageDataTable");
		dTable.Locale = CultureInfo.CurrentUICulture;
		ConfigureTableColumns(ref dTable);
		RetentionStagesDataSet.Tables.Add(dTable);
	}

	private void CreateDataSet()
	{
		if (RetentionStagesDataSet.Tables.Contains("StageDataTable"))
		{
			DataTable dataTable = RetentionStagesDataSet.Tables["StageDataTable"];
			FillDataTable(dataTable);
			if (dataTable.Rows.Count <= 0 && !IsEditMode)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["Event"] = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_nodata");
				dataTable.Rows.Add(dataRow);
			}
		}
	}

	private void ConfigureTableColumns(ref DataTable dTable)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		((GridView)(object)this).Columns.Clear();
		dTable.Columns.Add(new DataColumn("Event", typeof(string)));
		if (IsEditMode && !string.IsNullOrEmpty(MenuTemplateId))
		{
			SPMenuField val = new SPMenuField();
			((DataControlField)(object)val).HeaderText = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_hdreventcolumn");
			val.NavigateUrlFields = string.Empty;
			val.NavigateUrlFormat = string.Empty;
			val.TextFields = "Event";
			val.TokenNameAndValueFields = "DATA=" + "__stData" + ",STAGEID=" + "__stId";
			val.MenuTemplateId = MenuTemplateId;
			((GridView)(object)this).Columns.Add((DataControlField)(object)val);
		}
		else
		{
			BoundField boundField = new BoundField();
			boundField.HeaderText = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_hdreventcolumn");
			boundField.DataField = "Event";
			((GridView)(object)this).Columns.Add(boundField);
		}
		dTable.Columns.Add(new DataColumn("Action", typeof(string)));
		BoundField boundField2 = new BoundField();
		boundField2.HeaderText = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_hdractioncolumn");
		boundField2.DataField = "Action";
		((GridView)(object)this).Columns.Add(boundField2);
		dTable.Columns.Add(new DataColumn("Recurrence", typeof(string)));
		boundField2 = new BoundField();
		boundField2.HeaderText = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_hdrrecurcolumn");
		boundField2.DataField = "Recurrence";
		((GridView)(object)this).Columns.Add(boundField2);
		if (!IsEditMode)
		{
			dTable.Columns.Add(new DataColumn("Occurrence", typeof(string)));
			boundField2 = new BoundField();
			boundField2.HeaderText = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_hdrschedule");
			boundField2.DataField = "Occurrence";
			((GridView)(object)this).Columns.Add(boundField2);
		}
		dTable.Columns.Add(new DataColumn("__stData", typeof(string)));
		dTable.Columns.Add(new DataColumn("__stId", typeof(string)));
	}

	private static void AddString(StringBuilder sb, string key, string value)
	{
		if (sb != null && !string.IsNullOrEmpty(key))
		{
			sb.AppendFormat(CultureInfo.InvariantCulture, "{0}={1};", new object[2]
			{
				key,
				string.IsNullOrEmpty(value) ? string.Empty : value
			});
		}
	}

	private void FillDataTable(DataTable dTable)
	{
		FillDataTable(CtxItem, CtxList, CtxContentType, CustomRetentionXml, CtxSchedule, IsEditMode ? ScheduleDataTableMode.EditMode : ScheduleDataTableMode.ViewMode, dTable);
	}

	internal static DataTable GetReportingDataTableForSchedule(SPList list, SPContentType ct, string strRetentionXml)
	{
		DataTable dataTable = new DataTable("StageDataTable");
		dataTable.Locale = CultureInfo.CurrentUICulture;
		dataTable.Columns.Add(new DataColumn(ReportingDataTableColumns[0], typeof(ScheduleType)));
		for (int i = 1; i < ReportingDataTableColumns.Length; i++)
		{
			dataTable.Columns.Add(new DataColumn(ReportingDataTableColumns[i], typeof(string)));
		}
		FillDataTable(null, list, ct, strRetentionXml, ScheduleType.Default, ScheduleDataTableMode.Reporting, dataTable);
		return dataTable;
	}

	private static void FillDataTable(SPListItem item, SPList list, SPContentType ct, string strRetentionXml, ScheduleType scheduleType, ScheduleDataTableMode mode, DataTable dTable)
	{
		if (dTable == null)
		{
			throw new ArgumentNullException("dTable");
		}
		if (string.IsNullOrEmpty(strRetentionXml))
		{
			return;
		}
		bool flag = ListPolicySettings.ExemptFromPolicy(strRetentionXml, ScheduleType.Default);
		bool flag2 = ListPolicySettings.ExemptFromPolicy(strRetentionXml, ScheduleType.Record);
		if (mode != ScheduleDataTableMode.EditMode && scheduleType != ScheduleType.Default && !Expiration.RetentionScheduleExists(strRetentionXml, scheduleType))
		{
			scheduleType = ScheduleType.Default;
		}
		if (mode != ScheduleDataTableMode.Reporting && ((scheduleType == ScheduleType.Default) ? flag : flag2))
		{
			return;
		}
		DataRow dataRow = null;
		string value = string.Empty;
		bool bUsesCurrentStage = true;
		if (item != null && mode == ScheduleDataTableMode.ViewMode)
		{
			value = GetItemExpirationDate(item, strRetentionXml, out bUsesCurrentStage);
		}
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strRetentionXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		string text = string.Empty;
		string empty = string.Empty;
		StringBuilder stringBuilder = null;
		bool flag3 = false;
		bool flag4 = false;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element)
			{
				switch (xmlTextReader.LocalName)
				{
				case "Schedule":
				{
					bool flag6 = false;
					ScheduleType t;
					do
					{
						if (!Utility.TryParse<ScheduleType>(xmlTextReader.GetAttribute("type"), out t))
						{
							t = ScheduleType.Default;
						}
					}
					while (mode != ScheduleDataTableMode.Reporting && scheduleType != t && xmlTextReader.ReadToFollowing("Schedule"));
					scheduleType = t;
					break;
				}
				case "data":
				{
					text = xmlTextReader.GetAttribute("stageId");
					string attribute6 = xmlTextReader.GetAttribute("stageDeleted");
					if (!string.IsNullOrEmpty(attribute6) && string.Compare(attribute6, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
					{
						break;
					}
					dataRow = dTable.NewRow();
					if (mode == ScheduleDataTableMode.Reporting)
					{
						dataRow["ScheduleType"] = scheduleType;
						if ((scheduleType == ScheduleType.Default) ? flag : flag2)
						{
							dataRow["Action"] = Utility.GetWebPageResxResourceString("dlcpolicy", "policyedit_void_label");
						}
					}
					if (mode != ScheduleDataTableMode.Reporting)
					{
						stringBuilder = new StringBuilder();
						AddString(stringBuilder, "stageID", text);
					}
					if (bool.TryParse(xmlTextReader.GetAttribute("recur"), out var result) && result)
					{
						string attribute7 = xmlTextReader.GetAttribute("offset");
						string attribute8 = xmlTextReader.GetAttribute("unit");
						dataRow["Recurrence"] = string.Format(CultureInfo.InvariantCulture, Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_recurrenceprd"), new object[2]
						{
							attribute7,
							GetLocalizedTimeUnit(attribute8)
						});
						if (mode != ScheduleDataTableMode.Reporting)
						{
							AddString(stringBuilder, "recur", Utility.AttributeTrueValue);
							AddString(stringBuilder, "recurOffset", attribute7);
							AddString(stringBuilder, "recurUnit", attribute8);
						}
					}
					else
					{
						dataRow["Recurrence"] = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_norecurrence");
						if (mode != ScheduleDataTableMode.Reporting)
						{
							AddString(stringBuilder, "recur", Utility.AttributeFalseValue);
						}
					}
					break;
				}
				case "formula":
					if (dataRow == null)
					{
						break;
					}
					empty = xmlTextReader.GetAttribute("id");
					if (empty.Equals("Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn"))
					{
						using XmlReader xmlReader = xmlTextReader.ReadSubtree();
						string text2 = string.Empty;
						string text3 = string.Empty;
						string text4 = string.Empty;
						string text5 = string.Empty;
						string empty2 = string.Empty;
						while (xmlReader.Read())
						{
							if (xmlReader.NodeType != XmlNodeType.Element)
							{
								continue;
							}
							if (xmlReader.LocalName == "property" && string.IsNullOrEmpty(text4))
							{
								text5 = xmlTextReader.ReadString();
								text4 = GetFieldDisplayName(list, ct, text5);
							}
							else if (xmlReader.LocalName == "propertyId" && string.IsNullOrEmpty(text4))
							{
								empty2 = xmlTextReader.ReadString();
								try
								{
									text4 = GetFieldDisplayName(list, ct, new Guid(empty2));
								}
								catch (FormatException)
								{
									text4 = null;
								}
							}
							else if (xmlReader.LocalName == "number")
							{
								text2 = xmlTextReader.ReadString();
							}
							else if (xmlReader.LocalName == "period")
							{
								text3 = xmlTextReader.ReadString();
							}
						}
						if (text4 == null)
						{
							dataRow["Event"] = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_invalid_stage");
						}
						else
						{
							dataRow["Event"] = text4 + " + " + text2 + " " + GetLocalizedTimeUnit(text3);
						}
						if (mode != ScheduleDataTableMode.Reporting)
						{
							AddString(stringBuilder, "eventbased", Utility.AttributeTrueValue);
							AddString(stringBuilder, "isProperty", Utility.AttributeTrueValue);
							AddString(stringBuilder, "eventId", text5);
							AddString(stringBuilder, "offset", text2);
							AddString(stringBuilder, "timeUnit", text3);
						}
					}
					else if (empty == "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.None")
					{
						dataRow["Event"] = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_invalid_stage");
						if (mode != ScheduleDataTableMode.Reporting)
						{
							AddString(stringBuilder, "eventbased", Utility.AttributeFalseValue);
						}
					}
					else
					{
						dataRow["Event"] = empty;
						if (mode != ScheduleDataTableMode.Reporting)
						{
							AddString(stringBuilder, "eventbased", Utility.AttributeTrueValue);
							AddString(stringBuilder, "eventId", empty);
						}
					}
					break;
				case "action":
				{
					if (dataRow == null)
					{
						break;
					}
					string attribute = xmlTextReader.GetAttribute("type");
					string attribute2 = xmlTextReader.GetAttribute("destnId");
					string attribute3 = xmlTextReader.GetAttribute("destnName");
					string attribute4 = xmlTextReader.GetAttribute("id");
					string attribute5 = xmlTextReader.GetAttribute("destnExplanation");
					bool flag5 = !string.IsNullOrEmpty(attribute) && attribute == "workflow";
					dataRow["Action"] = GetActionString(list, ct, flag5, attribute4, attribute2, attribute3);
					if (mode == ScheduleDataTableMode.Reporting)
					{
						break;
					}
					if (flag5)
					{
						AddString(stringBuilder, "actionId", "WorkflowAction");
						AddString(stringBuilder, "actionName", attribute4);
						break;
					}
					if (string.IsNullOrEmpty(attribute2))
					{
						AddString(stringBuilder, "actionId", attribute4);
						break;
					}
					string value2 = string.Empty;
					switch (attribute4)
					{
					case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileCopy":
						value2 = "copy";
						break;
					case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileMove":
						value2 = "move";
						break;
					case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileLink":
						value2 = "link";
						break;
					}
					if (!string.IsNullOrEmpty(value2))
					{
						AddString(stringBuilder, "actionId", "SendToAction");
						AddString(stringBuilder, "actionName", value2);
						AddString(stringBuilder, "actionLocn", attribute2);
						AddString(stringBuilder, "actionStr", HttpContext.Current.Server.UrlEncode(attribute5).Replace("'", "\\'"));
					}
					else
					{
						AddString(stringBuilder, "actionId", attribute4);
						AddString(stringBuilder, "actionName", attribute2);
					}
					break;
				}
				}
			}
			else
			{
				if (xmlTextReader.NodeType != XmlNodeType.EndElement)
				{
					continue;
				}
				if (xmlTextReader.LocalName == "data" && dataRow != null)
				{
					if (mode != ScheduleDataTableMode.Reporting)
					{
						if (mode == ScheduleDataTableMode.EditMode)
						{
							dataRow["__stData"] = stringBuilder.ToString();
							dataRow["__stId"] = text;
						}
						else if (item != null)
						{
							string empty3 = string.Empty;
							empty3 = Expiration.GetItemRetentionStage(item, getCurrentValue: true);
							if (!flag3)
							{
								if (string.IsNullOrEmpty(empty3) || flag4)
								{
									if (Policy.IsItemExempt(item))
									{
										dataRow["Occurrence"] = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_valueexempt");
									}
									else
									{
										dataRow["Occurrence"] = value;
									}
									flag4 = false;
									flag3 = true;
								}
								else if (string.Compare(empty3, text, StringComparison.OrdinalIgnoreCase) == 0)
								{
									if (bUsesCurrentStage)
									{
										if (Policy.IsItemExempt(item))
										{
											dataRow["Occurrence"] = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_valueexempt");
										}
										else
										{
											dataRow["Occurrence"] = value;
										}
										flag3 = true;
									}
									else
									{
										dataRow["Occurrence"] = Utility.GetWebPageResxResourceString("dlcpolicy", "retentionstages_valuecompleted");
										flag4 = true;
									}
								}
							}
						}
						stringBuilder.Length = 0;
					}
					dTable.Rows.Add(dataRow);
					dataRow = null;
				}
				else if (xmlTextReader.LocalName == "data" && dataRow == null)
				{
					if (mode == ScheduleDataTableMode.ViewMode && item != null)
					{
						string itemRetentionStage = Expiration.GetItemRetentionStage(item, getCurrentValue: true);
						if (string.Compare(itemRetentionStage, text, StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag4 = true;
						}
					}
				}
				else if (xmlTextReader.LocalName == "Schedule" && mode != ScheduleDataTableMode.Reporting)
				{
					break;
				}
			}
		}
	}

	private static string GetItemExpirationDate(SPListItem item, string strRetentionXml, out bool bUsesCurrentStage)
	{
		DateTime? expirationDateForItem = Expiration.GetExpirationDateForItem(item, strRetentionXml, out bUsesCurrentStage, getCurrentValue: true);
		string result = string.Empty;
		if (expirationDateForItem.HasValue)
		{
			result = SPUtility.FormatDate(item.Web, expirationDateForItem.Value, (SPDateFormat)1);
		}
		return result;
	}

	private static string GetFieldDisplayName(SPList list, SPContentType ct, string fieldName)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			return string.Empty;
		}
		string result = null;
		if (ct != null && ct.Fields.ContainsField(fieldName))
		{
			result = GetFieldByInternalNameEx(ct.Fields, fieldName);
		}
		else if (list != null && list.Fields.ContainsField(fieldName))
		{
			result = GetFieldByInternalNameEx(list.Fields, fieldName);
		}
		else if (fieldName == SPBuiltInFieldNames.Modified)
		{
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_formulafields_modified");
		}
		else if (fieldName == SPBuiltInFieldNames.Created)
		{
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_formulafields_created");
		}
		else if (fieldName == Expiration.ExpirationDateFieldInternalName)
		{
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "RecordResourcesItemExpirationDate_DisplayName");
		}
		else if (fieldName == RecordFieldNames.ItemDeclaredRecord)
		{
			result = Utility.GetResxResourceString("$Resources:dlccore,RecordResourcesItemDeclaredRecord_DisplayName;");
		}
		return result;
	}

	private static string GetFieldByInternalNameEx(SPFieldCollection fields, string fieldInternalName)
	{
		try
		{
			return fields.GetFieldByInternalName(fieldInternalName).Title;
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private static string GetFieldDisplayName(SPList list, SPContentType ct, Guid fieldId)
	{
		if (Guid.Empty.Equals(fieldId))
		{
			return string.Empty;
		}
		string result = null;
		if (ct != null && ct.Fields.Contains(fieldId))
		{
			result = ct.Fields[fieldId].Title;
		}
		else if (list != null && list.Fields.Contains(fieldId))
		{
			result = list.Fields[fieldId].Title;
		}
		return result;
	}

	private static string GetActionString(SPList list, SPContentType ct, bool bWorkFlow, string actionID, string actionData, string hostName)
	{
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(actionID))
		{
			return string.Empty;
		}
		string result = string.Empty;
		switch (actionID)
		{
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.MoveToRecycleBin":
			result = (string)HttpContext.GetGlobalResourceObject("dlcpolicy", "expiration_actions_movetorecycle", CultureInfo.CurrentUICulture);
			break;
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Delete":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actions_delete");
			break;
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileCopy":
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileLink":
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileMove":
		{
			string text = string.Empty;
			bool flag = false;
			if (!string.IsNullOrEmpty(actionData))
			{
				Guid g = new Guid(actionData);
				ICollection<SPOfficialFileHost> officialFileHosts = CommonUtility.GetOfficialFileHosts(SPContext.Current.Site);
				foreach (SPOfficialFileHost item in officialFileHosts)
				{
					if (item.UniqueId.Equals(g))
					{
						text = item.OfficialFileName;
						flag = true;
						break;
					}
				}
			}
			if (!flag && !string.IsNullOrEmpty(hostName))
			{
				text = hostName;
				flag = true;
			}
			result = ((!flag) ? Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_invalid_stage") : string.Format(CultureInfo.InvariantCulture, Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actionsdisplay_transfer"), new object[1] { text }));
			break;
		}
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Skip":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actions_skip");
			break;
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Record":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actions_record");
			break;
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousDrafts":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actions_deletepreviousdrafts");
			break;
		case "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousVersions":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actions_deletepreviousversions");
			break;
		case "Microsoft.Office.RecordsManagement.RecordsRepository.RecordsRepositoryExpirationAction":
			result = Utility.GetResxResourceString("$Resources:dlccore,PolicyResource_RecordsRepositoryExpirationAction_Name;");
			break;
		default:
		{
			if (bWorkFlow)
			{
				Guid guid = new Guid(actionID);
				SPWorkflowAssociation val = null;
				if (ct != null)
				{
					foreach (SPWorkflowAssociation item2 in (SPBaseCollection)ct.WorkflowAssociations)
					{
						SPWorkflowAssociation val2 = item2;
						if (val2.ParentAssociationId == guid)
						{
							val = val2;
							break;
						}
					}
				}
				if (val == null && list != null)
				{
					try
					{
						val = list.WorkflowAssociations[guid];
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(963079527u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "Workflow action ID={0} specified for the policy on list {1} was not found: {2}", actionID, list.Title, ex.Message);
						val = null;
					}
				}
				result = ((val != null) ? string.Format(CultureInfo.InvariantCulture, Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actionsdisplay_wf"), new object[1] { val.Name }) : Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_invalid_stage"));
				break;
			}
			PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
			PolicyFeature policyFeature = featureList[Expiration.PolicyId];
			PolicyResourceCollection resourceList = policyFeature.ResourceList;
			foreach (PolicyResource item3 in resourceList)
			{
				if (actionID == item3.Id)
				{
					result = item3.Name;
					break;
				}
			}
			break;
		}
		}
		return result;
	}

	private static string GetLocalizedTimeUnit(string unitKey)
	{
		if (string.IsNullOrEmpty(unitKey))
		{
			return unitKey;
		}
		string result = unitKey;
		switch (unitKey.ToUpperInvariant().Trim())
		{
		case "DAYS":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_formula_days");
			break;
		case "MONTHS":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_formula_months");
			break;
		case "YEARS":
			result = Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_formula_years");
			break;
		}
		return result;
	}

	internal static string GetStageSettingsPageLink(SPList list, SPContentType ct, string callBack, string dialogArguments)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		string text = "center:1;dialogHeight:500px;dialogWidth:500px;resizable:yes;status:no;location:no;menubar:no;help:no";
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUrlUtility.CombineUrl(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder) + "/retentionstagesettings.aspx");
		string text3 = "?IsDlg=1";
		if (list != null)
		{
			text3 = text3 + "&List=" + list.ID.ToString();
		}
		if (ct != null)
		{
			text3 = text3 + "&ctype=" + ((object)ct.Id/*cast due to .constrained prefix*/).ToString();
		}
		if (!string.IsNullOrEmpty(callBack) && callBack.Contains(ScheduleType.Record.ToString()))
		{
			text3 += "&l=true";
		}
		return string.Format(CultureInfo.InvariantCulture, "javascript:commonShowModalDialog('{0}', '{1}', {2}, {3});", text2 + text3, text, callBack, string.IsNullOrEmpty(dialogArguments) ? "null" : dialogArguments);
	}
}
