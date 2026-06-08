using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class WorkflowStageDetailsPage : PJWebPage
{
	private class SwapperEntry : IComparable<SwapperEntry>
	{
		public Guid Uid { get; set; }

		public string Name { get; set; }

		public int Position { get; set; }

		public int ID { get; set; }

		public int PageType { get; set; }

		public SwapperEntry()
		{
		}

		public SwapperEntry(Guid g, string s)
		{
			Uid = g;
			Name = s;
			Position = 0;
			ID = 0;
		}

		public int CompareTo(SwapperEntry SE)
		{
			return Uid.CompareTo(SE.Uid);
		}
	}

	private class SwapperEntryCompareByName : IComparer<SwapperEntry>
	{
		public int Compare(SwapperEntry SE1, SwapperEntry SE2)
		{
			return SE1.Name.CompareTo(SE2.Name);
		}
	}

	private class SwapperEntryCompareByPosition : IComparer<SwapperEntry>
	{
		public int Compare(SwapperEntry SE1, SwapperEntry SE2)
		{
			return SE1.Position - SE2.Position;
		}
	}

	[DataContract]
	private class PDPDescription
	{
		[DataMember]
		public bool required { get; set; }

		[DataMember]
		public string description { get; set; }
	}

	protected PageProperty idPageProperty;

	protected InputFormSection idFormSectionNameAndDescription;

	protected InputFormSection idFormSectionSystemIdentificationData;

	protected InputFormSection idFormSectionSubmitDescription;

	protected TextBox idName;

	protected HtmlTextArea idDescription;

	protected HtmlTextArea idSubmitDescription;

	protected DropDownList pdpStatusSelector;

	protected string sStageUid;

	protected Guid stageUid;

	protected string stageName;

	protected string stageNameTruncated;

	protected bool stageIsNew;

	protected WorkflowDataSet dsWorkflowDataSet;

	protected WorkflowDataSet dsOriginalDataSet;

	private List<SwapperEntry> PDPList;

	private PDPListItem[] pdpItems;

	private List<SwapperEntry> CFSList;

	private List<SwapperEntry> CFSListNoFlag;

	private List<Guid> mdpropUids = new List<Guid>();

	private List<string> mdpropNames = new List<string>();

	private List<Guid> mdpropUidsNoFlag = new List<Guid>();

	private List<string> mdpropNamesNoFlag = new List<string>();

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idDataSet;

	protected HtmlInputHidden idEDPDataSet;

	protected HtmlInputHidden idCFDataSet;

	protected HtmlInputHidden idCFDataSetNoFlag;

	protected HtmlInputHidden idSelectedPhaseUID;

	protected HtmlInputHidden idStatusPdpUid;

	protected Panel idErrorDiv;

	protected Panel idEntirePageDiv;

	protected string origStageName;

	protected string origStageDescription;

	protected PWAButton BtnSaveTop;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnSaveBottom;

	protected PWAButton BtnCancelBottom;

	protected DropDownList cboPhases;

	protected ItemSwapper itemSwapperRequiredCFs;

	protected ItemSwapper itemSwapperReadOnlyCFs;

	protected ItemSwapper itemSwapperVisibleEDPs;

	protected HtmlInputHidden idEDPs;

	protected HtmlInputHidden idRequiredAdded;

	protected HtmlInputHidden idRequiredDeleted;

	protected HtmlInputHidden idReadOnlyAdded;

	protected HtmlInputHidden idReadOnlyDeleted;

	protected HtmlInputCheckBox CheckinRequired;

	protected HtmlInputHidden idRadioSelected;

	protected byte StrategicBehavior;

	protected Literal lblGuidValue;

	protected Literal lblErrorLoad;

	protected HtmlInputHidden pdpDescriptions;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.WorkflowStageDetails;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_WORKFLOWSTAGEDETAILS");
		AddClientIDReferences();
		stageUid = Guid.Empty;
		sStageUid = GetQS("stageUid");
		dsWorkflowDataSet = new WorkflowDataSet();
		if (string.IsNullOrEmpty(sStageUid))
		{
			stageIsNew = true;
		}
		else
		{
			stageIsNew = false;
		}
		if (stageIsNew)
		{
			stageNameTruncated = string.Empty;
			idPageProperty.Title = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_PAGE_TITLE");
			if (!((Control)(object)this).Page.IsPostBack)
			{
				lblGuidValue.Text = PSUtility.NewSequentialUid().ToString("D");
			}
		}
		else if (!LoadGuid(sStageUid, out stageUid))
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
		base.PjContext.TryPSITag(1853008u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				dsWorkflowDataSet = psi.WorkflowWebService.ReadWorkflowStage(stageUid);
				dsOriginalDataSet = dsWorkflowDataSet.Copy() as WorkflowDataSet;
				Dictionary<Guid, PDPDescription> dictionary = new Dictionary<Guid, PDPDescription>();
				foreach (WorkflowDataSet.WorkflowStagePDPsRow workflowStagePDP in dsWorkflowDataSet.WorkflowStagePDPs)
				{
					dictionary[workflowStagePDP.PDP_UID] = new PDPDescription
					{
						required = workflowStagePDP.PDP_REQUIRES_ATTENTION,
						description = (workflowStagePDP.IsPDP_STAGE_DESCRIPTIONNull() ? string.Empty : workflowStagePDP.PDP_STAGE_DESCRIPTION)
					};
				}
				pdpDescriptions.Value = SerializeDictionary(dictionary);
				ReadWorkflowControlledCustomFields();
				InitializePDPs();
				if (AreErrorsOnLoad())
				{
					idErrorDiv.Visible = true;
					idEntirePageDiv.Visible = false;
					return;
				}
				idErrorDiv.Visible = false;
				idEntirePageDiv.Visible = true;
			}
			else
			{
				RebuildDataSetFromXml();
			}
			if (!stageIsNew && dsWorkflowDataSet.WorkflowStage.Count == 0)
			{
				throw new ProjectServerUnauthorizedAccessException();
			}
			if (!stageIsNew)
			{
				lblGuidValue.Text = stageUid.ToString("D");
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
				}
			}
		}, () => false);
		if (!Guid.Empty.Equals(stageUid))
		{
			WorkflowDataSet.WorkflowStageRow row = dsWorkflowDataSet.WorkflowStage[0];
			if (!((Control)(object)this).Page.IsPostBack)
			{
				idName.Text = PSDataTable.GetColumnAsString(row, "STAGE_NAME");
				idDescription.Value = PSDataTable.GetColumnAsString(row, "STAGE_DESCRIPTION");
				CheckinRequired.Checked = PSDataTable.GetColumnAsBoolean(row, "CHECKIN_REQUIRED");
				idSubmitDescription.Value = PSDataTable.GetColumnAsString(row, "STAGE_SUBMIT_DESCRIPTION");
			}
			stageName = PSDataTable.GetColumnAsString(row, "STAGE_NAME");
			stageNameTruncated = ((stageName.Length > 60) ? (stageName.Substring(0, 60) + "...") : stageName);
			idPageProperty.Title = stageNameTruncated;
		}
		InitializeControls();
		BtnCancelTop.AccessKey = "C";
		idFormSectionSystemIdentificationData.Collapsed = true;
		LogUserEngagement("WorkflowStageDetails");
	}

	private static bool LoadGuid(string sGuid, out Guid guid)
	{
		guid = Guid.Empty;
		try
		{
			guid = new Guid(sGuid);
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		return true;
	}

	private bool AreErrorsOnLoad()
	{
		if (dsWorkflowDataSet.WorkflowPhase.Count == 0)
		{
			lblErrorLoad.Text = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_ERROR_NO_PHASES_DEFINED");
			return true;
		}
		if (!pdpItems.Where((PDPListItem pdp) => pdp.PageType == ProjectDetailPages.PageType.WorkflowStatus).Any())
		{
			lblErrorLoad.Text = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_ERROR_NO_WORKFLOW_STATUS_PDP_DEFINED");
			return true;
		}
		return false;
	}

	private void ReadWorkflowControlledCustomFields()
	{
		using CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity2(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId));
		foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDataSet.CustomFields)
		{
			if (customField.MD_PROP_IS_WORKFLOW_CONTROLLED)
			{
				mdpropUids.Add(customField.MD_PROP_UID);
				mdpropNames.Add(customField.MD_PROP_NAME);
				if (customField.MD_PROP_TYPE_ENUM != 17)
				{
					mdpropUidsNoFlag.Add(customField.MD_PROP_UID);
					mdpropNamesNoFlag.Add(customField.MD_PROP_NAME);
				}
			}
		}
	}

	private void InitializeControls()
	{
		InitializeDropDown();
		InitializeStrategicImpact();
		if (!((Page)(object)this).IsPostBack)
		{
			InitializeItemSwappers();
			InitializePDPs();
			InitializeStatusDropDown();
		}
	}

	private void InitializeDropDown()
	{
		DataView defaultView = dsWorkflowDataSet.WorkflowPhase.DefaultView;
		defaultView.Sort = "PHASE_NAME";
		cboPhases.DataSource = defaultView;
		cboPhases.DataTextField = "PHASE_NAME";
		cboPhases.DataValueField = "PHASE_UID";
		cboPhases.DataBind();
	}

	private void InitializeStatusDropDown()
	{
		pdpStatusSelector.DataSource = PDPList.Where((SwapperEntry pdp) => pdp.PageType == 3);
		pdpStatusSelector.DataTextField = "Name";
		pdpStatusSelector.DataValueField = "Uid";
		pdpStatusSelector.DataBind();
		WorkflowDataSet.WorkflowStageRow workflowStageRow = dsWorkflowDataSet.WorkflowStage.FindBySTAGE_UID(stageUid);
		if (workflowStageRow != null && !workflowStageRow.IsSTATUS_PDP_UIDNull())
		{
			ListItem listItem = pdpStatusSelector.Items.FindByValue(workflowStageRow.STATUS_PDP_UID.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
		}
	}

	private void InitializeItemSwappers()
	{
		if (!((Control)(object)this).Page.IsPostBack && !Guid.Empty.Equals(stageUid))
		{
			WorkflowDataSet.WorkflowStageRow workflowStageRow = dsOriginalDataSet.WorkflowStage.FindBySTAGE_UID(stageUid);
			if (workflowStageRow == null)
			{
				return;
			}
			Guid pHASE_UID = workflowStageRow.PHASE_UID;
			ListItem listItem = cboPhases.Items.FindByValue(pHASE_UID.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
		}
		else
		{
			ListItem listItem2 = cboPhases.Items.FindByValue(idSelectedPhaseUID.Value);
			if (listItem2 != null)
			{
				listItem2.Selected = true;
			}
		}
		itemSwapperReadOnlyCFs.LblAlphaList.Text = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_CUSTOM_FIELDS_ITEM_SWAPPER_ALPHA_TITLE");
		itemSwapperRequiredCFs.LblAlphaList.Text = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_CUSTOM_FIELDS_ITEM_SWAPPER_ALPHA_TITLE");
		itemSwapperReadOnlyCFs.LblBetaList.Text = string.Empty;
		itemSwapperRequiredCFs.LblBetaList.Text = string.Empty;
		itemSwapperReadOnlyCFs.ListWidth = "15em";
		itemSwapperRequiredCFs.ListWidth = "15em";
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (mdpropUids.Count > 0)
			{
				CFSList = new List<SwapperEntry>(mdpropUids.Count);
				for (int i = 0; i < mdpropUids.Count; i++)
				{
					CFSList.Add(new SwapperEntry(mdpropUids[i], mdpropNames[i]));
				}
			}
			else
			{
				CFSList = new List<SwapperEntry>();
			}
			if (mdpropUidsNoFlag.Count > 0)
			{
				CFSListNoFlag = new List<SwapperEntry>(mdpropUidsNoFlag.Count);
				for (int j = 0; j < mdpropUidsNoFlag.Count; j++)
				{
					CFSListNoFlag.Add(new SwapperEntry(mdpropUidsNoFlag[j], mdpropNamesNoFlag[j]));
				}
			}
			else
			{
				CFSListNoFlag = new List<SwapperEntry>();
			}
		}
		if (CFSListNoFlag == null)
		{
			CFSListNoFlag = new List<SwapperEntry>();
		}
		List<SwapperEntry> list = new List<SwapperEntry>(CFSListNoFlag);
		List<SwapperEntry> list2 = new List<SwapperEntry>(CFSList);
		List<SwapperEntry> list3 = new List<SwapperEntry>(list.Count);
		List<SwapperEntry> list4 = new List<SwapperEntry>(list2.Count);
		itemSwapperRequiredCFs.AlphaSelect.DataSource = list;
		itemSwapperRequiredCFs.AlphaSelect.DataTextField = "Name";
		itemSwapperRequiredCFs.AlphaSelect.DataValueField = "Uid";
		itemSwapperReadOnlyCFs.AlphaSelect.DataSource = list2;
		itemSwapperReadOnlyCFs.AlphaSelect.DataTextField = "Name";
		itemSwapperReadOnlyCFs.AlphaSelect.DataValueField = "Uid";
		CFSList.Sort();
		list.Sort();
		list2.Sort();
		List<Guid> list5 = new List<Guid>(mdpropUidsNoFlag.Count);
		List<Guid> list6 = new List<Guid>(CFSList.Count);
		foreach (WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomField in dsOriginalDataSet.WorkflowStageCustomFields)
		{
			int num = CFSList.BinarySearch(new SwapperEntry(workflowStageCustomField.MD_PROP_UID, string.Empty));
			if (num >= 0)
			{
				if (workflowStageCustomField.REQUIRED)
				{
					list3.Add(new SwapperEntry(CFSList[num].Uid, CFSList[num].Name));
					list5.Add(CFSList[num].Uid);
				}
				if (workflowStageCustomField.READ_ONLY)
				{
					list4.Add(new SwapperEntry(CFSList[num].Uid, CFSList[num].Name));
					list6.Add(CFSList[num].Uid);
				}
			}
		}
		for (int k = 0; k < list5.Count; k++)
		{
			int num2 = list.BinarySearch(new SwapperEntry(list5[k], string.Empty));
			if (num2 >= 0)
			{
				list.RemoveAt(num2);
			}
		}
		for (int l = 0; l < list6.Count; l++)
		{
			int num3 = list2.BinarySearch(new SwapperEntry(list6[l], string.Empty));
			if (num3 >= 0)
			{
				list2.RemoveAt(num3);
			}
		}
		list.Sort(new SwapperEntryCompareByName());
		list2.Sort(new SwapperEntryCompareByName());
		list4.Sort(new SwapperEntryCompareByName());
		list3.Sort(new SwapperEntryCompareByName());
		itemSwapperReadOnlyCFs.BetaSelect.DataSource = list4;
		itemSwapperReadOnlyCFs.BetaSelect.DataTextField = "Name";
		itemSwapperReadOnlyCFs.BetaSelect.DataValueField = "Uid";
		itemSwapperRequiredCFs.BetaSelect.DataSource = list3;
		itemSwapperRequiredCFs.BetaSelect.DataTextField = "Name";
		itemSwapperRequiredCFs.BetaSelect.DataValueField = "Uid";
	}

	private void InitializeStrategicImpact()
	{
		if (dsWorkflowDataSet.WorkflowStageStrategicImpact.Count == 0)
		{
			StrategicBehavior = byte.MaxValue;
		}
		else
		{
			StrategicBehavior = dsWorkflowDataSet.WorkflowStageStrategicImpact[0].BEHAVIOR;
		}
	}

	private void InitializePDPs()
	{
		pdpItems = PDPListItem.GetAllPdpListItems(PJUtility.GetPDPListObject(base.PjContext));
		List<SwapperEntry> list = new List<SwapperEntry>(pdpItems.Length);
		List<SwapperEntry> list2 = new List<SwapperEntry>(pdpItems.Length);
		PDPList = new List<SwapperEntry>(pdpItems.Length);
		PDPListItem[] array = pdpItems;
		foreach (PDPListItem pDPListItem in array)
		{
			Guid uniqueId = pDPListItem.UniqueId;
			_ = pDPListItem.DisplayName;
			int num = Convert.ToInt32(pDPListItem.PageType);
			if (Guid.Empty.Equals(stageUid))
			{
				if (num != 3)
				{
					list.Add(new SwapperEntry
					{
						Uid = pDPListItem.UniqueId,
						Name = pDPListItem.DisplayName,
						ID = pDPListItem.ID,
						PageType = num
					});
				}
			}
			else
			{
				WorkflowDataSet.WorkflowStagePDPsRow workflowStagePDPsRow = dsWorkflowDataSet.WorkflowStagePDPs.FindBySTAGE_UIDPDP_UID(stageUid, uniqueId);
				if (workflowStagePDPsRow == null)
				{
					if (num != 3)
					{
						list.Add(new SwapperEntry
						{
							Uid = pDPListItem.UniqueId,
							Name = pDPListItem.DisplayName,
							ID = pDPListItem.ID,
							PageType = num
						});
					}
				}
				else
				{
					list2.Add(new SwapperEntry
					{
						Uid = pDPListItem.UniqueId,
						Name = pDPListItem.DisplayName,
						ID = pDPListItem.ID,
						Position = workflowStagePDPsRow.PDP_POSITION,
						PageType = num
					});
				}
			}
			PDPList.Add(new SwapperEntry
			{
				Uid = pDPListItem.UniqueId,
				Name = pDPListItem.DisplayName,
				ID = pDPListItem.ID,
				PageType = num
			});
		}
		list.Sort(new SwapperEntryCompareByName());
		list2.Sort(new SwapperEntryCompareByPosition());
		itemSwapperVisibleEDPs.AlphaSelect.DataSource = list;
		itemSwapperVisibleEDPs.AlphaSelect.DataTextField = "Name";
		itemSwapperVisibleEDPs.AlphaSelect.DataValueField = "Uid";
		itemSwapperVisibleEDPs.BetaSelect.DataSource = list2;
		itemSwapperVisibleEDPs.BetaSelect.DataTextField = "Name";
		itemSwapperVisibleEDPs.BetaSelect.DataValueField = "Uid";
		itemSwapperVisibleEDPs.ListWidth = "15em";
		itemSwapperVisibleEDPs.LblAlphaList.Text = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_PDP_ITEM_SWAPPER_ALPHA_TITLE");
		itemSwapperVisibleEDPs.LblBetaList.Text = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_STAGE_DETAILS_PDP_ITEM_SWAPPER_BETA_TITLE");
		itemSwapperVisibleEDPs.ShowBetaUpDownButtons = true;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(BtnSaveTop);
		AddClientIDReference(BtnCancelTop);
		AddClientIDReference(BtnSaveBottom);
		AddClientIDReference(BtnCancelBottom);
		AddClientIDReference(idName);
		AddClientIDReference(idDescription);
		AddClientIDReference(idError);
		AddClientIDReference(idDataSet);
		AddClientIDReference(cboPhases);
		AddClientIDReference(idSelectedPhaseUID);
		AddClientIDReference(idEDPs);
		AddClientIDReference(idEDPDataSet);
		AddClientIDReference(idCFDataSet);
		AddClientIDReference(idCFDataSetNoFlag);
		AddClientIDReference(idRequiredAdded);
		AddClientIDReference(idRequiredDeleted);
		AddClientIDReference(idReadOnlyAdded);
		AddClientIDReference(idReadOnlyDeleted);
		AddClientIDReference(CheckinRequired);
		AddClientIDReference(idRadioSelected);
		AddClientIDReference((Control)(object)idFormSectionSystemIdentificationData);
		AddClientIDReference(lblGuidValue);
		AddClientIDReference(idSubmitDescription);
		AddClientIDReference(pdpDescriptions);
		AddClientIDReference(pdpStatusSelector);
		AddClientIDReference(idStatusPdpUid);
	}

	public static IDictionary<KeyType, ValueType> DeserializeDictionary<KeyType, ValueType>(string json)
	{
		if (!string.IsNullOrEmpty(json))
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(IDictionary<KeyType, ValueType>), new Type[2]
			{
				typeof(KeyType),
				typeof(ValueType)
			});
			using XmlDictionaryReader reader = JsonReaderWriterFactory.CreateJsonReader(Encoding.UTF8.GetBytes(json), new XmlDictionaryReaderQuotas());
			return (IDictionary<KeyType, ValueType>)dataContractJsonSerializer.ReadObject(reader, verifyObjectName: false);
		}
		return new Dictionary<KeyType, ValueType>();
	}

	public static string SerializeDictionary<KeyType, ValueType>(IDictionary<KeyType, ValueType> dictionary)
	{
		string result = string.Empty;
		if (dictionary.Count > 0)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(IDictionary<KeyType, ValueType>), new Type[2]
			{
				typeof(KeyType),
				typeof(ValueType)
			});
			using MemoryStream memoryStream = new MemoryStream();
			using XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream);
			dataContractJsonSerializer.WriteObject(memoryStream, dictionary);
			xmlDictionaryWriter.Flush();
			result = Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		return result;
	}

	private void SaveStage()
	{
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			InitializePDPs();
			InitializeItemSwappers();
			return;
		}
		base.PjContext.TryPSITag(1853009u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			Guid guid = Guid.Empty;
			if (stageIsNew)
			{
				if (lblGuidValue.Text.Length > 0 && !LoadGuid(lblGuidValue.Text, out guid))
				{
					guid = PSUtility.NewSequentialUid();
				}
			}
			else
			{
				guid = stageUid;
			}
			WorkflowDataSet.WorkflowStageRow workflowStageRow;
			if (stageIsNew)
			{
				workflowStageRow = dsWorkflowDataSet.WorkflowStage.NewWorkflowStageRow();
				workflowStageRow.STAGE_UID = guid;
				stageUid = guid;
			}
			else
			{
				workflowStageRow = dsWorkflowDataSet.WorkflowStage.FindBySTAGE_UID(stageUid);
				if (workflowStageRow == null)
				{
					return;
				}
			}
			workflowStageRow.STAGE_NAME = PJUtility.RemoveUnsafeControlCharacters(idName.Text.Trim());
			workflowStageRow.STAGE_DESCRIPTION = PJUtility.RemoveUnsafeControlCharacters(idDescription.Value.Trim());
			workflowStageRow.CHECKIN_REQUIRED = CheckinRequired.Checked;
			workflowStageRow.STAGE_SUBMIT_DESCRIPTION = PJUtility.RemoveUnsafeControlCharacters(idSubmitDescription.Value.Trim());
			workflowStageRow.STATUS_PDP_UID = new Guid(idStatusPdpUid.Value);
			workflowStageRow.PHASE_UID = new Guid(idSelectedPhaseUID.Value);
			if (stageIsNew)
			{
				dsWorkflowDataSet.WorkflowStage.AddWorkflowStageRow(workflowStageRow);
			}
			AddCustomFields();
			AddStrategicImpactBehavior();
			AddVisibleEDPs();
			if (stageIsNew)
			{
				psi.WorkflowWebService.CreateWorkflowStage(dsWorkflowDataSet);
			}
			else
			{
				psi.WorkflowWebService.UpdateWorkflowStage(dsWorkflowDataSet);
			}
			base.PjContext.RedirectPWAPage("Admin/WorkflowStages.aspx");
		}, delegate(PSI psi, PSClientError errors)
		{
			PSErrorInfo[] allErrors = errors.GetAllErrors();
			Dictionary<int, int> dictionary = new Dictionary<int, int>(allErrors.Length);
			for (int i = 0; i < allErrors.Length; i++)
			{
				if (!dictionary.ContainsKey((int)allErrors[i].ErrId))
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					dictionary.Add((int)allErrors[i].ErrId, 1);
				}
			}
			InitializePDPs();
			InitializeItemSwappers();
		}, () => false);
	}

	private void AddCustomFields()
	{
		WorkflowDataSet.WorkflowStageRow workflowStageRow = dsWorkflowDataSet.WorkflowStage.FindBySTAGE_UID(stageUid);
		if (workflowStageRow == null)
		{
			return;
		}
		string[] array = idRequiredAdded.Value.Split(',');
		string[] array2 = idRequiredDeleted.Value.Split(',');
		string[] array3 = array;
		foreach (string text in array3)
		{
			if (text.Length == 0)
			{
				break;
			}
			Guid mD_PROP_UID = new Guid(text);
			WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow = dsWorkflowDataSet.WorkflowStageCustomFields.FindBySTAGE_UIDMD_PROP_UID(workflowStageRow.STAGE_UID, mD_PROP_UID);
			if (workflowStageCustomFieldsRow != null)
			{
				workflowStageCustomFieldsRow.REQUIRED = true;
				continue;
			}
			workflowStageCustomFieldsRow = dsWorkflowDataSet.WorkflowStageCustomFields.NewWorkflowStageCustomFieldsRow();
			workflowStageCustomFieldsRow.REQUIRED = true;
			workflowStageCustomFieldsRow.STAGE_UID = workflowStageRow.STAGE_UID;
			workflowStageCustomFieldsRow.MD_PROP_UID = mD_PROP_UID;
			dsWorkflowDataSet.WorkflowStageCustomFields.AddWorkflowStageCustomFieldsRow(workflowStageCustomFieldsRow);
		}
		string[] array4 = array2;
		foreach (string text2 in array4)
		{
			if (text2.Length == 0)
			{
				break;
			}
			Guid mD_PROP_UID2 = new Guid(text2);
			WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow2 = dsWorkflowDataSet.WorkflowStageCustomFields.FindBySTAGE_UIDMD_PROP_UID(workflowStageRow.STAGE_UID, mD_PROP_UID2);
			if (workflowStageCustomFieldsRow2 != null)
			{
				workflowStageCustomFieldsRow2.REQUIRED = false;
			}
		}
		array = idReadOnlyAdded.Value.Split(',');
		array2 = idReadOnlyDeleted.Value.Split(',');
		string[] array5 = array;
		foreach (string text3 in array5)
		{
			if (text3.Length == 0)
			{
				break;
			}
			Guid mD_PROP_UID3 = new Guid(text3);
			WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow3 = dsWorkflowDataSet.WorkflowStageCustomFields.FindBySTAGE_UIDMD_PROP_UID(workflowStageRow.STAGE_UID, mD_PROP_UID3);
			if (workflowStageCustomFieldsRow3 != null)
			{
				workflowStageCustomFieldsRow3.READ_ONLY = true;
				continue;
			}
			workflowStageCustomFieldsRow3 = dsWorkflowDataSet.WorkflowStageCustomFields.NewWorkflowStageCustomFieldsRow();
			workflowStageCustomFieldsRow3.READ_ONLY = true;
			workflowStageCustomFieldsRow3.STAGE_UID = workflowStageRow.STAGE_UID;
			workflowStageCustomFieldsRow3.MD_PROP_UID = mD_PROP_UID3;
			dsWorkflowDataSet.WorkflowStageCustomFields.AddWorkflowStageCustomFieldsRow(workflowStageCustomFieldsRow3);
		}
		string[] array6 = array2;
		foreach (string text4 in array6)
		{
			if (text4.Length == 0)
			{
				break;
			}
			Guid mD_PROP_UID4 = new Guid(text4);
			WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow4 = dsWorkflowDataSet.WorkflowStageCustomFields.FindBySTAGE_UIDMD_PROP_UID(workflowStageRow.STAGE_UID, mD_PROP_UID4);
			if (workflowStageCustomFieldsRow4 != null)
			{
				workflowStageCustomFieldsRow4.READ_ONLY = false;
			}
		}
		for (int num = dsWorkflowDataSet.WorkflowStageCustomFields.Count - 1; num >= 0; num--)
		{
			WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow5 = dsWorkflowDataSet.WorkflowStageCustomFields[num];
			if (!workflowStageCustomFieldsRow5.REQUIRED && !workflowStageCustomFieldsRow5.READ_ONLY)
			{
				workflowStageCustomFieldsRow5.Delete();
			}
		}
	}

	private void AddStrategicImpactBehavior()
	{
		if (idRadioSelected.Value.Length == 0)
		{
			return;
		}
		WorkflowDataSet.WorkflowStageRow workflowStageRow = dsWorkflowDataSet.WorkflowStage.FindBySTAGE_UID(stageUid);
		if (workflowStageRow != null)
		{
			byte bEHAVIOR = Convert.ToByte(idRadioSelected.Value, CultureInfo.InvariantCulture);
			WorkflowDataSet.WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow = dsWorkflowDataSet.WorkflowStageStrategicImpact.FindBySTAGE_UID(workflowStageRow.STAGE_UID);
			if (workflowStageStrategicImpactRow == null)
			{
				workflowStageStrategicImpactRow = dsWorkflowDataSet.WorkflowStageStrategicImpact.NewWorkflowStageStrategicImpactRow();
				workflowStageStrategicImpactRow.STAGE_UID = workflowStageRow.STAGE_UID;
				workflowStageStrategicImpactRow.BEHAVIOR = bEHAVIOR;
				dsWorkflowDataSet.WorkflowStageStrategicImpact.AddWorkflowStageStrategicImpactRow(workflowStageStrategicImpactRow);
			}
			else
			{
				workflowStageStrategicImpactRow.BEHAVIOR = bEHAVIOR;
			}
		}
	}

	private void AddVisibleEDPs()
	{
		WorkflowDataSet.WorkflowStageRow workflowStageRow = dsWorkflowDataSet.WorkflowStage.FindBySTAGE_UID(stageUid);
		if (workflowStageRow == null)
		{
			return;
		}
		string[] array = idEDPs.Value.Split(',');
		IDictionary<Guid, PDPDescription> dictionary = DeserializeDictionary<Guid, PDPDescription>(pdpDescriptions.Value);
		if (array.Length != 1 || array[0].Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				Guid guid = new Guid(array[i]);
				WorkflowDataSet.WorkflowStagePDPsRow workflowStagePDPsRow = dsWorkflowDataSet.WorkflowStagePDPs.FindBySTAGE_UIDPDP_UID(workflowStageRow.STAGE_UID, guid);
				if (workflowStagePDPsRow != null)
				{
					workflowStagePDPsRow.PDP_POSITION = i;
					if (dictionary.ContainsKey(workflowStagePDPsRow.PDP_UID))
					{
						workflowStagePDPsRow.PDP_REQUIRES_ATTENTION = dictionary[workflowStagePDPsRow.PDP_UID].required;
						if (!string.IsNullOrEmpty(dictionary[workflowStagePDPsRow.PDP_UID].description))
						{
							workflowStagePDPsRow.PDP_STAGE_DESCRIPTION = dictionary[workflowStagePDPsRow.PDP_UID].description;
						}
						else
						{
							workflowStagePDPsRow.SetPDP_STAGE_DESCRIPTIONNull();
						}
					}
					continue;
				}
				int num = PDPList.BinarySearch(new SwapperEntry(guid, string.Empty));
				if (num < 0)
				{
					continue;
				}
				workflowStagePDPsRow = dsWorkflowDataSet.WorkflowStagePDPs.NewWorkflowStagePDPsRow();
				workflowStagePDPsRow.STAGE_UID = workflowStageRow.STAGE_UID;
				workflowStagePDPsRow.PDP_UID = new Guid(array[i]);
				workflowStagePDPsRow.PDP_NAME = PDPList[num].Name;
				workflowStagePDPsRow.PDP_ID = PDPList[num].ID;
				workflowStagePDPsRow.PDP_POSITION = i;
				if (dictionary.ContainsKey(workflowStagePDPsRow.PDP_UID))
				{
					workflowStagePDPsRow.PDP_REQUIRES_ATTENTION = dictionary[workflowStagePDPsRow.PDP_UID].required;
					if (!string.IsNullOrEmpty(dictionary[workflowStagePDPsRow.PDP_UID].description))
					{
						workflowStagePDPsRow.PDP_STAGE_DESCRIPTION = dictionary[workflowStagePDPsRow.PDP_UID].description;
					}
					else
					{
						workflowStagePDPsRow.SetPDP_STAGE_DESCRIPTIONNull();
					}
				}
				dsWorkflowDataSet.WorkflowStagePDPs.AddWorkflowStagePDPsRow(workflowStagePDPsRow);
			}
		}
		for (int num2 = dsWorkflowDataSet.WorkflowStagePDPs.Count - 1; num2 >= 0; num2--)
		{
			if (dsWorkflowDataSet.WorkflowStagePDPs[num2].RowState == DataRowState.Unchanged)
			{
				if (PDPList.BinarySearch(new SwapperEntry(dsWorkflowDataSet.WorkflowStagePDPs[num2].PDP_UID, string.Empty)) < 0)
				{
					dsWorkflowDataSet.WorkflowStagePDPs[num2].Delete();
				}
				else if (array.Length != 1 || array[0].Length != 0)
				{
					bool flag = true;
					for (int j = 0; j < array.Length; j++)
					{
						if (dsWorkflowDataSet.WorkflowStagePDPs[num2].PDP_UID == new Guid(array[j]))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						dsWorkflowDataSet.WorkflowStagePDPs[num2].Delete();
					}
				}
			}
		}
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e != null && e.CommandName == "Save")
		{
			SaveStage();
		}
	}

	protected string GetStagesDataSet()
	{
		if (dsOriginalDataSet == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dsOriginalDataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetPDPLibrary()
	{
		if (PDPList == null)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(new WorkflowDataSet.WorkflowStagePDPsDataTable());
		WorkflowDataSet.WorkflowStagePDPsDataTable workflowStagePDPsDataTable = dataSet.Tables[0] as WorkflowDataSet.WorkflowStagePDPsDataTable;
		int num = 0;
		foreach (SwapperEntry pDP in PDPList)
		{
			WorkflowDataSet.WorkflowStagePDPsRow workflowStagePDPsRow = workflowStagePDPsDataTable.NewWorkflowStagePDPsRow();
			workflowStagePDPsRow.STAGE_UID = stageUid;
			workflowStagePDPsRow.PDP_UID = pDP.Uid;
			workflowStagePDPsRow.PDP_ID = pDP.ID;
			workflowStagePDPsRow.PDP_NAME = pDP.Name;
			workflowStagePDPsRow.PDP_POSITION = num++;
			workflowStagePDPsDataTable.AddWorkflowStagePDPsRow(workflowStagePDPsRow);
		}
		if (workflowStagePDPsDataTable.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetCFLibrary()
	{
		if (CFSList == null)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(new WorkflowDataSet.WorkflowStageCustomFieldsDataTable());
		WorkflowDataSet.WorkflowStageCustomFieldsDataTable workflowStageCustomFieldsDataTable = dataSet.Tables[0] as WorkflowDataSet.WorkflowStageCustomFieldsDataTable;
		foreach (SwapperEntry cFS in CFSList)
		{
			WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow = workflowStageCustomFieldsDataTable.NewWorkflowStageCustomFieldsRow();
			workflowStageCustomFieldsRow.STAGE_UID = stageUid;
			workflowStageCustomFieldsRow.MD_PROP_UID = cFS.Uid;
			workflowStageCustomFieldsRow.MD_PROP_NAME = cFS.Name;
			workflowStageCustomFieldsDataTable.AddWorkflowStageCustomFieldsRow(workflowStageCustomFieldsRow);
		}
		if (workflowStageCustomFieldsDataTable.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected string GetCFLibraryNoFlag()
	{
		if (CFSListNoFlag == null)
		{
			return string.Empty;
		}
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(new WorkflowDataSet.WorkflowStageCustomFieldsDataTable());
		WorkflowDataSet.WorkflowStageCustomFieldsDataTable workflowStageCustomFieldsDataTable = dataSet.Tables[0] as WorkflowDataSet.WorkflowStageCustomFieldsDataTable;
		foreach (SwapperEntry item in CFSListNoFlag)
		{
			WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow = workflowStageCustomFieldsDataTable.NewWorkflowStageCustomFieldsRow();
			workflowStageCustomFieldsRow.STAGE_UID = stageUid;
			workflowStageCustomFieldsRow.MD_PROP_UID = item.Uid;
			workflowStageCustomFieldsRow.MD_PROP_NAME = item.Name;
			workflowStageCustomFieldsDataTable.AddWorkflowStageCustomFieldsRow(workflowStageCustomFieldsRow);
		}
		if (workflowStageCustomFieldsDataTable.Count == 0)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private void RebuildDataSetFromXml()
	{
		string value = idDataSet.Value;
		dsWorkflowDataSet = new WorkflowDataSet();
		if (value.Length > 0)
		{
			using StringReader reader = new StringReader(value);
			dsWorkflowDataSet.ReadXml(reader);
			dsWorkflowDataSet.AcceptChanges();
		}
		dsOriginalDataSet = dsWorkflowDataSet.Copy() as WorkflowDataSet;
		value = idEDPDataSet.Value;
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		if (value.Length > 0)
		{
			using StringReader reader2 = new StringReader(value);
			dataSet.ReadXml(reader2);
			dataSet.AcceptChanges();
		}
		PDPList = new List<SwapperEntry>();
		if (dataSet.Tables.Count == 0)
		{
			return;
		}
		PDPList.Capacity = dataSet.Tables[0].Rows.Count;
		for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[i];
			PDPList.Add(new SwapperEntry
			{
				Uid = new Guid(dataRow["PDP_UID"].ToString()),
				Name = dataRow["PDP_NAME"].ToString(),
				ID = Convert.ToInt32(dataRow["PDP_ID"], CultureInfo.InvariantCulture)
			});
		}
		PDPList.Sort();
		dataSet.Clear();
		dataSet.Tables.Clear();
		value = idCFDataSet.Value;
		if (value.Length > 0)
		{
			using StringReader reader3 = new StringReader(value);
			dataSet.ReadXml(reader3);
			dataSet.AcceptChanges();
		}
		CFSList = new List<SwapperEntry>();
		if (dataSet.Tables.Count == 0)
		{
			return;
		}
		CFSList.Capacity = dataSet.Tables[0].Rows.Count;
		for (int j = 0; j < dataSet.Tables[0].Rows.Count; j++)
		{
			DataRow dataRow2 = dataSet.Tables[0].Rows[j];
			CFSList.Add(new SwapperEntry(new Guid(dataRow2["MD_PROP_UID"].ToString()), dataRow2["MD_PROP_NAME"].ToString()));
		}
		CFSList.Sort();
		dataSet.Clear();
		dataSet.Tables.Clear();
		value = idCFDataSetNoFlag.Value;
		if (value.Length > 0)
		{
			using StringReader reader4 = new StringReader(value);
			dataSet.ReadXml(reader4);
			dataSet.AcceptChanges();
		}
		CFSListNoFlag = new List<SwapperEntry>();
		if (dataSet.Tables.Count != 0)
		{
			CFSListNoFlag.Capacity = dataSet.Tables[0].Rows.Count;
			for (int k = 0; k < dataSet.Tables[0].Rows.Count; k++)
			{
				DataRow dataRow3 = dataSet.Tables[0].Rows[k];
				CFSListNoFlag.Add(new SwapperEntry(new Guid(dataRow3["MD_PROP_UID"].ToString()), dataRow3["MD_PROP_NAME"].ToString()));
			}
			CFSListNoFlag.Sort();
		}
	}
}
