using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Controls;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RetentionSettings : CustomSettingsControl, IPostBackEventHandler
{
	private const string ScheduleSelectExprFormat = "Schedules/Schedule[@type='{0}']/stages";

	protected RadioButton RadioButtonInheritSchedule;

	protected RadioButton RadioButtonDefineSchedule;

	protected RadioButton RadioButtonVoidSchedule;

	protected TextBox TxtRetentionDescription;

	protected Literal NonRecords_AddStageWrn;

	protected HyperLink AddStageButton;

	protected StageViewGridControl StageViewControl;

	protected RadioButton RadioButtonRecordShareSchedule;

	protected RadioButton RadioButtonRecordInheritSchedule;

	protected RadioButton RadioButtonRecordVoidSchedule;

	protected RadioButton RadioButtonRecordDefineSchedule;

	protected Literal Records_AddStageWrn;

	protected HyperLink AddRecordStageButton;

	protected StageViewGridControl RecordStageViewControl;

	private SPList list;

	private SPContentType ct;

	private bool iprEnabled;

	private bool iprEnabledSaved;

	private bool nodeChanged;

	private XmlDocument customDataXml;

	private bool isFolderPolicy;

	protected bool IPREnabled
	{
		get
		{
			if (!iprEnabledSaved)
			{
				iprEnabled = Records.IsInPlaceRecordsEnabled(SPContext.Current.Site);
				iprEnabledSaved = true;
			}
			return iprEnabled;
		}
	}

	internal bool NodeChanged
	{
		get
		{
			return nodeChanged;
		}
		set
		{
			nodeChanged = value;
		}
	}

	public override string CustomData
	{
		get
		{
			if (IsFolderPolicy)
			{
				if (RadioButtonInheritSchedule.Checked)
				{
					return string.Empty;
				}
				if (RadioButtonVoidSchedule.Checked)
				{
					return ListPolicySettings.PolicyTrumpSchedule;
				}
			}
			string text = data;
			if (RadioButtonDefineSchedule.Visible || RadioButtonRecordDefineSchedule.Visible)
			{
				XmlNode scheduleRoot = null;
				InitializeXml(out scheduleRoot, text);
				if (scheduleRoot == null)
				{
					return string.Empty;
				}
				XmlAttribute xmlAttribute = scheduleRoot.Attributes["default"];
				if (RadioButtonDefineSchedule.Checked)
				{
					FindOrCreateStageRoot(ref scheduleRoot, Expiration.ScheduleIDFromType[0]);
				}
				if (RadioButtonRecordDefineSchedule.Checked)
				{
					if (xmlAttribute == null)
					{
						xmlAttribute = customDataXml.CreateAttribute("default");
						scheduleRoot.Attributes.Append(xmlAttribute);
					}
					xmlAttribute.Value = Utility.AttributeFalseValue;
					FindOrCreateStageRoot(ref scheduleRoot, Expiration.ScheduleIDFromType[1]);
				}
				else if (RadioButtonRecordShareSchedule.Checked && xmlAttribute != null)
				{
					scheduleRoot.Attributes.Remove(xmlAttribute);
				}
				return customDataXml.InnerXml;
			}
			return text;
		}
		set
		{
			data = value;
		}
	}

	private string data
	{
		get
		{
			return ViewState["CustomData"] as string;
		}
		set
		{
			ViewState["CustomData"] = (string.IsNullOrEmpty(value) ? string.Empty : value);
		}
	}

	public override SPList List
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

	public override SPContentType ContentType
	{
		get
		{
			return ct;
		}
		set
		{
			ct = value;
		}
	}

	internal bool IsFolderPolicy
	{
		get
		{
			return isFolderPolicy;
		}
		set
		{
			isFolderPolicy = value;
		}
	}

	internal string Description
	{
		get
		{
			return TxtRetentionDescription.Text;
		}
		set
		{
			TxtRetentionDescription.Text = value;
			TxtRetentionDescription.EnableViewState = true;
		}
	}

	public event EventHandler DataChanged;

	private string GetEditScript(ScheduleType sType)
	{
		string text = sType.ToString();
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "dParams");
		string callBack = "function EditStage(val){if(val != null)\r\n                                              {\r\n                                                var dParams = 'edit|' + '" + text + "|' + val;" + postBackEventReference.Replace("'dParams'", "dParams") + ";}}";
		return "function LaunchEditStage" + text + "(stageData)\r\n                                      {" + StageViewGridControl.GetStageSettingsPageLink(list, ct, callBack, "stageData") + ";}";
	}

	private string GetAddScript(ScheduleType sType)
	{
		return "function LaunchAddStage" + sType.ToString() + "(stageData)\r\n                                      { var idProp = 'stageID='+ stageData;" + StageViewGridControl.GetStageSettingsPageLink(list, ct, GetAddCallbackScript(sType), "idProp") + ";}";
	}

	private string GetDeleteScript(ScheduleType sType)
	{
		string text = sType.ToString();
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "idProp");
		return "function LaunchDeleteStage" + text + "(stageData)\r\n                     { \r\n                         var idProp = 'delete|' + '" + text + "|' + stageData;" + postBackEventReference.Replace("'idProp'", "idProp") + ";\r\n                     }";
	}

	private string GetAddCallbackScript(ScheduleType sType)
	{
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "dParams");
		return "function AddStage(val)\r\n                     {\r\n                         if(val != null)\r\n                         {\r\n                             var dParams = 'add|' + '" + sType.ToString() + "|' + val;" + postBackEventReference.Replace("'dParams'", "dParams") + ";\r\n                         }\r\n                     }";
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		StageViewControl.CtxContentType = ct;
		StageViewControl.CtxList = list;
		StageViewControl.IsEditMode = true;
		((Control)(object)StageViewControl).EnableViewState = true;
		StageViewControl.MenuTemplateId = "PolicyStageMenuTemplate";
		StageViewControl.CtxSchedule = ScheduleType.Default;
		RecordStageViewControl.CtxContentType = ct;
		RecordStageViewControl.CtxList = list;
		RecordStageViewControl.IsEditMode = true;
		((Control)(object)RecordStageViewControl).EnableViewState = true;
		RecordStageViewControl.MenuTemplateId = "RecordPolicyStageMenuTemplate";
		RecordStageViewControl.CtxSchedule = ScheduleType.Record;
		bool iPREnabled = IPREnabled;
		bool flag = iPREnabled && List != null && Records.ListUsesAutoDeclaration(List);
		bool flag2 = !flag;
		if (!base.IsPostBack || NodeChanged)
		{
			bool flag3 = iPREnabled && flag2;
			RadioButtonInheritSchedule.Visible = isFolderPolicy;
			RadioButtonDefineSchedule.Visible = isFolderPolicy;
			RadioButtonVoidSchedule.Visible = isFolderPolicy;
			RadioButtonRecordShareSchedule.Visible = flag3;
			RadioButtonRecordDefineSchedule.Visible = flag3;
			string text = data;
			RetentionScheduleType nonrecordSchedule = (isFolderPolicy ? RetentionScheduleType.Inherits : RetentionScheduleType.Unique);
			RetentionScheduleType recordSchedule = (flag ? (isFolderPolicy ? RetentionScheduleType.Inherits : RetentionScheduleType.Unique) : RetentionScheduleType.Unified);
			if (!string.IsNullOrEmpty(text))
			{
				Expiration.ExtractSchedulePolicy(text, out nonrecordSchedule, out recordSchedule);
			}
			SelectPolicyOption(nonrecordSchedule, recordSchedule, isFolderPolicy, flag3);
			RecordStageViewControl.CustomRetentionXml = data;
			StageViewControl.CustomRetentionXml = data;
		}
		AddStageButton.Attributes["onclick"] = StageViewGridControl.GetStageSettingsPageLink(list, ct, GetAddCallbackScript(ScheduleType.Default), null);
		AddStageButton.Attributes["onmouseover"] = "javascript:this.style.cursor='pointer';";
		AddStageButton.Attributes["href"] = "#";
		AddRecordStageButton.Attributes["onclick"] = StageViewGridControl.GetStageSettingsPageLink(list, ct, GetAddCallbackScript(ScheduleType.Record), null);
		AddRecordStageButton.Attributes["onmouseover"] = "javascript:this.style.cursor='pointer';";
		AddRecordStageButton.Attributes["href"] = "#";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RetentionSettings), "AddScript1", GetAddScript(ScheduleType.Default));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RetentionSettings), "EditScript1", GetEditScript(ScheduleType.Default));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RetentionSettings), "DeleteScript1", GetDeleteScript(ScheduleType.Default));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RetentionSettings), "AddScript2", GetAddScript(ScheduleType.Record));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RetentionSettings), "EditScript2", GetEditScript(ScheduleType.Record));
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RetentionSettings), "DeleteScript2", GetDeleteScript(ScheduleType.Record));
		SPPageContentManager.RegisterStartupScript(Page, typeof(RetentionSettings), "varFolderPolicy", "var bIsFolderPolicy = " + (IsFolderPolicy ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(Page, typeof(RetentionSettings), "varListPolicy", "var bIsListPolicy = " + ((ct == null && List != null && !IsFolderPolicy) ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(Page, typeof(RetentionSettings), "varIpr", "var bIPREnabled = " + (iPREnabled ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(Page, typeof(RetentionSettings), "varAutoIpr", "var bOnlyRecords = " + (flag ? "true" : "false") + ";\n");
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Visible)
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(RetentionSettings), "startup1", "StartUp();\n");
		}
		NonRecords_AddStageWrn.Visible = ((GridView)(object)StageViewControl).Rows.Count <= 0;
		Records_AddStageWrn.Visible = ((GridView)(object)RecordStageViewControl).Rows.Count <= 0;
	}

	private void SelectPolicyOption(RetentionScheduleType itemPolicy, RetentionScheduleType recordPolicy, bool cfgItemButtons, bool cfgRecordButtons)
	{
		if (cfgItemButtons)
		{
			RadioButtonDefineSchedule.Checked = false;
			RadioButtonInheritSchedule.Checked = false;
			RadioButtonVoidSchedule.Checked = false;
			switch (itemPolicy)
			{
			case RetentionScheduleType.Unique:
				RadioButtonDefineSchedule.Checked = true;
				break;
			case RetentionScheduleType.Inherits:
				RadioButtonInheritSchedule.Checked = true;
				break;
			case RetentionScheduleType.Exempts:
				RadioButtonVoidSchedule.Checked = true;
				break;
			default:
				RadioButtonInheritSchedule.Checked = true;
				break;
			}
		}
		if (cfgRecordButtons)
		{
			RadioButtonRecordShareSchedule.Checked = false;
			RadioButtonRecordDefineSchedule.Checked = false;
			if (recordPolicy == RetentionScheduleType.Unified)
			{
				RadioButtonRecordShareSchedule.Checked = true;
			}
			else
			{
				RadioButtonRecordDefineSchedule.Checked = true;
			}
		}
	}

	public void RaisePostBackEvent(string eventArg)
	{
		if (string.IsNullOrEmpty(eventArg))
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		string[] array = eventArg.Split("|".ToCharArray());
		if (array.Length != 3 || string.IsNullOrEmpty(array[1]))
		{
			return;
		}
		switch (array[0])
		{
		case "delete":
			flag = true;
			break;
		case "edit":
			flag3 = true;
			break;
		default:
			flag2 = true;
			break;
		}
		string text = array[1];
		string text2 = array[2];
		string empty = data;
		bool flag4 = string.Compare(text, Expiration.ScheduleIDFromType[1], StringComparison.OrdinalIgnoreCase) == 0;
		if (!string.IsNullOrEmpty(empty) && ListPolicySettings.ExemptFromPolicy(empty, flag4 ? ScheduleType.Record : ScheduleType.Default))
		{
			empty = string.Empty;
		}
		XmlNode scheduleRoot = null;
		XmlNode xmlNode = null;
		XmlAttribute xmlAttribute = null;
		XmlAttribute xmlAttribute2 = null;
		InitializeXml(out scheduleRoot, empty);
		if (scheduleRoot == null)
		{
			return;
		}
		if (flag4)
		{
			XmlAttribute xmlAttribute3 = scheduleRoot.Attributes["default"];
			if (xmlAttribute3 == null)
			{
				xmlAttribute3 = customDataXml.CreateAttribute("default");
				scheduleRoot.Attributes.Append(xmlAttribute3);
			}
			xmlAttribute3.Value = Utility.AttributeFalseValue;
		}
		xmlNode = FindOrCreateStageRoot(ref scheduleRoot, text);
		xmlAttribute = scheduleRoot.Attributes["nextStageId"];
		if (xmlAttribute == null)
		{
			xmlAttribute = customDataXml.CreateAttribute("nextStageId");
			xmlAttribute.Value = (scheduleRoot.ChildNodes.Count + 1).ToString(CultureInfo.InvariantCulture);
			scheduleRoot.Attributes.Append(xmlAttribute);
		}
		int num = int.Parse(xmlAttribute.Value, CultureInfo.InvariantCulture);
		XmlNode xmlNode2 = null;
		if (flag && !string.IsNullOrEmpty(text2))
		{
			xmlNode2 = FindStageNode(ref xmlNode, text2);
			if (xmlNode2 != null)
			{
				XmlAttribute xmlAttribute4 = customDataXml.CreateAttribute("stageDeleted");
				xmlAttribute4.Value = Utility.AttributeTrueValue;
				xmlNode2.Attributes.Append(xmlAttribute4);
				xmlNode2.InnerXml = string.Empty;
			}
		}
		else if (!flag)
		{
			string[] array2 = text2.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			Hashtable hashtable = new Hashtable();
			string[] array3 = array2;
			foreach (string text3 in array3)
			{
				string[] array4 = text3.Split("=".ToCharArray());
				if (array4.Length == 2)
				{
					if (array4[0] == "actionStr")
					{
						array4[1] = HttpContext.Current.Server.UrlDecode(array4[1].Replace("\\'", "'"));
					}
					hashtable.Add(array4[0], array4[1]);
				}
			}
			string text4 = (string)hashtable["stageID"];
			if (flag3 && string.IsNullOrEmpty(text4))
			{
				text4 = "1";
			}
			if (!string.IsNullOrEmpty(text4))
			{
				xmlNode2 = FindStageNode(ref xmlNode, text4);
			}
			XmlNode lastChild = xmlNode.LastChild;
			XmlNode dataNode = customDataXml.CreateNode(XmlNodeType.Element, "data", "");
			xmlAttribute2 = customDataXml.CreateAttribute("stageId");
			dataNode.Attributes.Append(xmlAttribute2);
			if (flag3 && xmlNode2 != null)
			{
				xmlAttribute2.Value = text4;
				xmlNode.ReplaceChild(dataNode, xmlNode2);
			}
			else
			{
				xmlAttribute2.Value = xmlAttribute.Value;
				xmlAttribute.Value = (num + 1).ToString(CultureInfo.InvariantCulture);
				if (flag2 && xmlNode2 != null)
				{
					xmlNode.InsertBefore(dataNode, xmlNode2);
				}
				else if (lastChild == null)
				{
					xmlNode.AppendChild(dataNode);
				}
				else
				{
					xmlNode.InsertAfter(dataNode, lastChild);
				}
			}
			FillNode(hashtable, ref dataNode);
		}
		data = customDataXml.InnerXml;
		StageViewControl.CustomRetentionXml = data;
		RecordStageViewControl.CustomRetentionXml = data;
	}

	private void InitializeXml(out XmlNode scheduleRoot, string strCustomData)
	{
		scheduleRoot = null;
		if (customDataXml != null)
		{
			scheduleRoot = customDataXml.SelectSingleNode("Schedules");
			return;
		}
		customDataXml = new XmlDocument();
		XmlAttribute xmlAttribute = null;
		XmlAttribute xmlAttribute2 = null;
		if (!string.IsNullOrEmpty(strCustomData) && strCustomData.Trim().StartsWith("<Schedules", StringComparison.OrdinalIgnoreCase))
		{
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strCustomData)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				customDataXml.Load(xmlTextReader);
			}
			scheduleRoot = customDataXml.SelectSingleNode("Schedules");
			return;
		}
		scheduleRoot = customDataXml.CreateNode(XmlNodeType.Element, "Schedules", string.Empty);
		customDataXml.AppendChild(scheduleRoot);
		XmlNode xmlNode = FindOrCreateStageRoot(ref scheduleRoot, Expiration.ScheduleIDFromType[0]);
		if (!string.IsNullOrEmpty(strCustomData))
		{
			xmlNode.InnerXml = strCustomData;
		}
		int count = xmlNode.ChildNodes.Count;
		if (count > 1)
		{
			throw new InvalidOperationException();
		}
		xmlAttribute = customDataXml.CreateAttribute("nextStageId");
		xmlAttribute.Value = (count + 1).ToString(CultureInfo.InvariantCulture);
		scheduleRoot.Attributes.Append(xmlAttribute);
		if (count == 1)
		{
			xmlAttribute2 = customDataXml.CreateAttribute("stageId");
			xmlAttribute2.Value = count.ToString(CultureInfo.InvariantCulture);
			xmlNode.ChildNodes[0].Attributes.Append(xmlAttribute2);
		}
	}

	private XmlNode FindStageNode(ref XmlNode root, string stageId)
	{
		if (root == null)
		{
			return null;
		}
		if (customDataXml.ChildNodes.Count <= 0)
		{
			return null;
		}
		XmlNode result = null;
		XmlNodeList xmlNodeList = root.SelectNodes("data");
		if (xmlNodeList == null || xmlNodeList.Count <= 0)
		{
			return result;
		}
		if (string.IsNullOrEmpty(stageId))
		{
			if (xmlNodeList.Count == 1)
			{
				result = xmlNodeList[0];
			}
		}
		else
		{
			foreach (XmlNode item in xmlNodeList)
			{
				XmlAttribute xmlAttribute = item.Attributes["stageId"];
				if (xmlAttribute != null && string.Compare(stageId.Trim(), xmlAttribute.Value.Trim(), ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	private void FillNode(Hashtable nvTable, ref XmlNode dataNode)
	{
		if (nvTable == null)
		{
			throw new ArgumentNullException("nvTable");
		}
		XmlNode xmlNode = customDataXml.CreateNode(XmlNodeType.Element, "formula", "");
		dataNode.AppendChild(xmlNode);
		XmlAttribute xmlAttribute = customDataXml.CreateAttribute("id");
		if ((string)nvTable["eventbased"] == Utility.AttributeTrueValue)
		{
			if ((string)nvTable["isProperty"] == Utility.AttributeTrueValue)
			{
				xmlAttribute.Value = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn";
				int num = int.Parse((string)nvTable["offset"], CultureInfo.InvariantCulture);
				XmlNode xmlNode2 = customDataXml.CreateNode(XmlNodeType.Element, "number", "");
				xmlNode2.InnerText = num.ToString(CultureInfo.InvariantCulture);
				xmlNode.AppendChild(xmlNode2);
				string text = nvTable["eventId"] as string;
				xmlNode2 = customDataXml.CreateNode(XmlNodeType.Element, "property", "");
				xmlNode2.InnerText = text;
				xmlNode.AppendChild(xmlNode2);
				xmlNode2 = customDataXml.CreateNode(XmlNodeType.Element, "propertyId", "");
				xmlNode2.InnerText = GetFieldIdByName(text).ToString();
				xmlNode.AppendChild(xmlNode2);
				xmlNode2 = customDataXml.CreateNode(XmlNodeType.Element, "period", "");
				xmlNode2.InnerText = (string)nvTable["timeUnit"];
				xmlNode.AppendChild(xmlNode2);
			}
			else
			{
				xmlAttribute.Value = nvTable["eventId"] as string;
			}
		}
		else
		{
			xmlAttribute.Value = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.None";
		}
		xmlNode.Attributes.Append(xmlAttribute);
		string text2 = (string)nvTable["recur"];
		if (text2 == Utility.AttributeTrueValue)
		{
			XmlAttribute xmlAttribute2 = customDataXml.CreateAttribute("recur");
			xmlAttribute2.Value = text2;
			dataNode.Attributes.Append(xmlAttribute2);
			xmlAttribute2 = customDataXml.CreateAttribute("offset");
			xmlAttribute2.Value = (string)nvTable["recurOffset"];
			dataNode.Attributes.Append(xmlAttribute2);
			xmlAttribute2 = customDataXml.CreateAttribute("unit");
			xmlAttribute2.Value = (string)nvTable["recurUnit"];
			dataNode.Attributes.Append(xmlAttribute2);
		}
		XmlNode xmlNode3 = customDataXml.CreateNode(XmlNodeType.Element, "action", "");
		dataNode.AppendChild(xmlNode3);
		string text3 = (string)nvTable["actionId"];
		if (text3 == "WorkflowAction")
		{
			xmlAttribute = customDataXml.CreateAttribute("type");
			xmlAttribute.Value = "workflow";
			xmlNode3.Attributes.Append(xmlAttribute);
			xmlAttribute = customDataXml.CreateAttribute("id");
			xmlAttribute.Value = (string)nvTable["actionName"];
			xmlNode3.Attributes.Append(xmlAttribute);
			return;
		}
		xmlAttribute = customDataXml.CreateAttribute("type");
		xmlAttribute.Value = "action";
		xmlNode3.Attributes.Append(xmlAttribute);
		if (text3 == "SendToAction")
		{
			string text4 = (string)nvTable["actionName"];
			xmlAttribute = customDataXml.CreateAttribute("id");
			xmlAttribute.Value = ((text4 == "move") ? "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileMove" : ((text4 == "link") ? "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileLink" : "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileCopy"));
			xmlNode3.Attributes.Append(xmlAttribute);
			xmlAttribute = customDataXml.CreateAttribute("destnExplanation");
			xmlAttribute.Value = (string)nvTable["actionStr"];
			xmlNode3.Attributes.Append(xmlAttribute);
			string text5 = (string)nvTable["actionLocn"];
			xmlAttribute = customDataXml.CreateAttribute("destnId");
			xmlAttribute.Value = text5;
			xmlNode3.Attributes.Append(xmlAttribute);
			SPOfficialFileHost officialFileHost = GetOfficialFileHost(text5);
			if (officialFileHost != null)
			{
				xmlAttribute = customDataXml.CreateAttribute("destnName");
				xmlAttribute.Value = officialFileHost.OfficialFileName;
				xmlNode3.Attributes.Append(xmlAttribute);
				xmlAttribute = customDataXml.CreateAttribute("destnUrl");
				xmlAttribute.Value = officialFileHost.OfficialFileUrl.ToString();
				xmlNode3.Attributes.Append(xmlAttribute);
			}
		}
		else
		{
			xmlAttribute = customDataXml.CreateAttribute("id");
			xmlAttribute.Value = text3;
			xmlNode3.Attributes.Append(xmlAttribute);
		}
	}

	private SPOfficialFileHost GetOfficialFileHost(string hostId)
	{
		SPSite contextSite = SPControl.GetContextSite(Context);
		ICollection<SPOfficialFileHost> officialFileHosts = CommonUtility.GetOfficialFileHosts(contextSite);
		SPOfficialFileHost officialFileHost = GetOfficialFileHost(officialFileHosts, hostId);
		if (officialFileHost == null)
		{
			officialFileHosts = CommonUtility.GetOfficialFileHostsWithoutCache(contextSite);
			officialFileHost = GetOfficialFileHost(officialFileHosts, hostId);
		}
		return officialFileHost;
	}

	private SPOfficialFileHost GetOfficialFileHost(ICollection<SPOfficialFileHost> appDestinations, string hostId)
	{
		if (appDestinations != null && appDestinations.Count > 0)
		{
			foreach (SPOfficialFileHost appDestination in appDestinations)
			{
				if (appDestination.UniqueId.ToString().Equals(hostId, StringComparison.OrdinalIgnoreCase))
				{
					return appDestination;
				}
			}
		}
		return null;
	}

	private XmlNode FindOrCreateStageRoot(ref XmlNode scheduleRoot, string scheduleId)
	{
		if (string.IsNullOrEmpty(scheduleId))
		{
			scheduleId = Expiration.ScheduleIDFromType[0];
		}
		XmlNode xmlNode = customDataXml.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "Schedules/Schedule[@type='{0}']/stages", new object[1] { scheduleId }));
		if (xmlNode == null)
		{
			XmlNode xmlNode2 = customDataXml.CreateNode(XmlNodeType.Element, "Schedule", string.Empty);
			XmlAttribute xmlAttribute = customDataXml.CreateAttribute("type");
			xmlAttribute.Value = scheduleId;
			xmlNode2.Attributes.Append(xmlAttribute);
			xmlNode = customDataXml.CreateNode(XmlNodeType.Element, "stages", "");
			xmlNode2.AppendChild(xmlNode);
			scheduleRoot.AppendChild(xmlNode2);
		}
		return xmlNode;
	}

	public override bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		string customData = CustomData;
		string text = values[postDataKey];
		if (customData != text)
		{
			CustomData = text;
			return true;
		}
		return false;
	}

	public override void RaisePostDataChangedEvent()
	{
		OnDataChanged(EventArgs.Empty);
	}

	protected virtual void OnDataChanged(EventArgs e)
	{
		if (this.DataChanged != null)
		{
			this.DataChanged(this, e);
		}
	}

	private static bool IsValidDateField(SPField field, bool bAllowSystemDates)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (field == null)
		{
			return false;
		}
		bool flag = (int)field.Type == 4 && field.InternalName != Expiration.ExpirationDateFieldInternalName && field.InternalName != Expiration.ExpirationDateSavedFieldInternalName;
		if (flag && !bAllowSystemDates)
		{
			flag = field.Id != SPBuiltInFieldId.Created && field.Id != SPBuiltInFieldId.Modified;
		}
		return flag;
	}

	private Guid GetFieldIdByName(string propertyName)
	{
		if (propertyName == SPBuiltInFieldNames.Modified)
		{
			return SPBuiltInFieldId.Modified;
		}
		if (propertyName == SPBuiltInFieldNames.Created)
		{
			return SPBuiltInFieldId.Created;
		}
		if (propertyName == RecordFieldNames.ItemDeclaredRecord)
		{
			return FieldId.DeclaredRecord;
		}
		if (propertyName == RecordFieldNames.ItemExpirationDate)
		{
			return FieldId.ExpirationDate;
		}
		if (IsFolderPolicy && List.Fields.ContainsField(propertyName))
		{
			return SafeGetFieldIdByInternalName(List.Fields, propertyName);
		}
		if (ContentType != null && ContentType.Fields.ContainsField(propertyName))
		{
			return SafeGetFieldIdByInternalName(ContentType.Fields, propertyName);
		}
		return Guid.Empty;
	}

	private static Guid SafeGetFieldIdByInternalName(SPFieldCollection fields, string fieldName)
	{
		try
		{
			return fields.GetFieldByInternalName(fieldName).Id;
		}
		catch (ArgumentException)
		{
			return Guid.Empty;
		}
	}
}
