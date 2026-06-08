using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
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
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class DriverComparisonPage : AnalysisWizardPage, IPostBackEventHandler
{
	private class DriverEntry : IComparable
	{
		public Guid UniqueID;

		public string Name;

		public string Description;

		public DriverEntry(Guid uid, string n, string descr)
		{
			UniqueID = uid;
			Name = n;
			Description = descr;
		}

		public int CompareTo(object DE)
		{
			if (DE is DriverEntry)
			{
				return UniqueID.CompareTo(((DriverEntry)DE).UniqueID);
			}
			throw new ArgumentException("Not a DriverEntry object");
		}
	}

	private class DriverEntryComparerByName : IComparer<DriverEntry>
	{
		public int Compare(DriverEntry D1, DriverEntry D2)
		{
			return D1.Name.CompareTo(D2.Name);
		}
	}

	internal const int DRIVER_NAME_MAX_W_PER_ROW = 26;

	internal const int DRIVER_DESC_MAX_W_PER_ROW = 28;

	internal const string ELLIPSIS_STRING = "[...]";

	internal const int ROW_HEIGHT = 120;

	internal const string STYLESHEET = "/$LAYOUTS/inc/pwa/library/XMLGridPrint.xslt";

	private const int MAX_DRIVER_DESCRIPTION_LENGTH = 150;

	private const int MAX_DRIVER_TITLE_LENGTH = 55;

	protected GridView idGrid;

	protected ComparisonItemTemplate CompareDriversTemplate;

	protected int _filterClauseOrdering;

	protected Label idPrimaryDriverName;

	protected Label idPrimaryDriverDescription;

	protected HtmlGenericControl DriverLeftDiv;

	protected HtmlGenericControl DriverRightDiv;

	protected HtmlButton previousButton;

	protected HtmlButton nextButton;

	protected HtmlInputHidden idPrimaryDriverUID;

	protected HtmlInputHidden idPrioritizationUID;

	protected HtmlInputHidden idDataSet;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idXmlDataSet;

	protected Guid primaryDriverUID = Guid.Empty;

	protected bool lastDriver;

	protected Guid prioritizationUID;

	protected bool prioritizationIsComplete;

	protected DriverPrioritizationDataSet driverPrioritizationDataSet;

	protected LookupTableDataSet lookupDataSet;

	protected CustomFieldDataSet customFieldDataSet;

	protected DataView lookupDV;

	protected bool bDisplayPartialSaveWarningMsg;

	private int GridLoopIdx;

	private List<DriverEntry> driverList;

	private List<DriverEntry> secondaryDriverList;

	private IDictionary<Guid, Guid> driverValuesList;

	private DriverEntry primaryDriverEntry;

	internal override ClientApi? JsApiType => ClientApi.CompareDrivers;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.DriverComparison;
		}
	}

	protected bool IsLocked
	{
		get
		{
			if (!driverPrioritizationDataSet.Prioritization[0].PRIORITIZATION_IS_USED_IN_ANALYSIS)
			{
				if (base.PjContext != null)
				{
					return base.PjContext.IsReadOnly;
				}
				return false;
			}
			return true;
		}
	}

	protected override string GetButtonText(ButtonDirection direction, string stepNameToken)
	{
		if (direction == ButtonDirection.Previous)
		{
			if (!(primaryDriverUID == driverList[0].UniqueID))
			{
				return PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PREVIOUS_DRIVER");
			}
			return base.GetButtonText(direction, stepNameToken);
		}
		if (secondaryDriverList.Count > 1)
		{
			return PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_NEXT_DRIVER");
		}
		return base.GetButtonText(direction, stepNameToken);
	}

	private void PrintDriverRelations()
	{
		DriverPrioritizationDataSet.PrioritizationRow prioritizationRow = driverPrioritizationDataSet.Prioritization.FindByPRIORITIZATION_UID(prioritizationUID);
		if (prioritizationRow == null)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		lookupDV = lookupDataSet.LookupTableTrees.DefaultView;
		lookupDV.Sort = "LT_STRUCT_UID ASC";
		HttpResponse response = ((Control)(object)this).Page.Response;
		response.Clear();
		response.ContentType = "text/xml";
		response.Expires = 0;
		XmlTextWriter xmlTextWriter = new XmlTextWriter(response.OutputStream, ((Control)(object)this).Page.Response.ContentEncoding);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.Indentation = 3;
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteProcessingInstruction("xml-stylesheet", "type='text/xsl' href='" + "/$LAYOUTS/inc/pwa/library/XMLGridPrint.xslt".Replace("$LAYOUTS", SPUtility.ContextLayoutsFolder) + "'");
		xmlTextWriter.WriteStartElement("GridData");
		xmlTextWriter.WriteStartElement("Header");
		xmlTextWriter.WriteAttributeString("PageTitle", prioritizationRow.PRIORITIZATION_NAME);
		xmlTextWriter.WriteAttributeString("User", PJContext.Current.UserName);
		xmlTextWriter.WriteAttributeString("Time", PJUtility.GetCurrentLocalDateTime().ToString());
		if (PJContext.Current.IsLanguageCultureRightToLeft)
		{
			xmlTextWriter.WriteAttributeString("RTL", "True");
		}
		xmlTextWriter.WriteStartElement("Col");
		xmlTextWriter.WriteCData(PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PRINT_DRIVER_LABEL"));
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteStartElement("Col");
		xmlTextWriter.WriteCData(PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PRINT_RATING_LABEL"));
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteStartElement("Col");
		xmlTextWriter.WriteCData(PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PRINT_DRIVER_LABEL"));
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		List<DriverEntry> list = new List<DriverEntry>(driverPrioritizationDataSet.PrioritizationEntries.Count);
		foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntry in driverPrioritizationDataSet.PrioritizationEntries)
		{
			list.Add(new DriverEntry(prioritizationEntry.DRIVER_UID, prioritizationEntry.DRIVER_NAME, prioritizationEntry.IsDRIVER_DESCRIPTIONNull() ? string.Empty : prioritizationEntry.DRIVER_DESCRIPTION));
		}
		list.Sort(new DriverEntryComparerByName());
		xmlTextWriter.WriteStartElement("Rows");
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (i == j)
				{
					continue;
				}
				xmlTextWriter.WriteStartElement("Row");
				xmlTextWriter.WriteStartElement("Col");
				xmlTextWriter.WriteCData(list[i].Name);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("Col");
				DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow = driverPrioritizationDataSet.DriverRelations.FindByPRIORITIZATION_UIDDRIVER1_UIDDRIVER2_UID(prioritizationUID, list[i].UniqueID, list[j].UniqueID);
				if (driverRelationsRow == null)
				{
					xmlTextWriter.WriteCData(PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PRINT_NO_RATING_LABEL"));
				}
				else
				{
					int num = lookupDV.Find(driverRelationsRow.LT_STRUCT_UID);
					if (num < 0)
					{
						xmlTextWriter.WriteCData(PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PRINT_NO_RATING_LABEL"));
					}
					else
					{
						xmlTextWriter.WriteCData(lookupDV[num]["LT_VALUE_TEXT"].ToString());
					}
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("Col");
				xmlTextWriter.WriteCData(list[j].Name);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
			}
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndDocument();
		xmlTextWriter.Flush();
		response.End();
	}

	private void ProcessParameters()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		string qS = GetQS("driverUid");
		string qS2 = GetQS("prioritizationUid");
		idError.Value = string.Empty;
		bDisplayPartialSaveWarningMsg = false;
		try
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				prioritizationUID = new Guid(qS2);
				idPrioritizationUID.Value = qS2;
				if (qS.Length > 0)
				{
					if (qS != "last")
					{
						primaryDriverUID = new Guid(qS);
					}
					else
					{
						lastDriver = true;
					}
				}
			}
			else
			{
				prioritizationUID = new Guid(idPrioritizationUID.Value);
				if (qS.Length > 0)
				{
					primaryDriverUID = new Guid(idPrimaryDriverUID.Value);
				}
			}
		}
		catch
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
	}

	private void FillControls()
	{
		previousButton.Style.Add("float", PJContext.Current.LanguageDirection.left);
		nextButton.Style.Add("float", PJContext.Current.LanguageDirection.right);
		previousButton.ServerClick += BackPrioritizationClick;
		nextButton.ServerClick += NextPrioritizationClick;
		base.PjContext.TryPSITag(914527u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			lookupDataSet = psi.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { LookupTables.RELATIVE_IMPORTANCE_LT_UID }, autoCheckOut: false, base.PjContext.PageLCID);
			lookupDV = lookupDataSet.LookupTableTrees.DefaultView;
			lookupDV.Sort = "LT_VALUE_DEFAULT_WEIGHT DESC";
			customFieldDataSet = psi.CustomFieldsWebService.ReadCustomFieldsByMdPropUids(new Guid[1] { CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID }, autoCheckOut: false);
			if (!((Control)(object)this).Page.IsPostBack)
			{
				driverPrioritizationDataSet = psi.DriverWebService.ReadPrioritization(prioritizationUID);
			}
			else
			{
				RebuildDataSetFromXml();
				idDataSet.Value = string.Empty;
			}
			if (driverPrioritizationDataSet.Prioritization[0].PRIORITIZATION_IS_MANUAL)
			{
				throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
			}
			prioritizationIsComplete = driverPrioritizationDataSet.Prioritization[0].PRIORITIZATION_IS_COMPLETE;
			if (driverPrioritizationDataSet.PrioritizationEntries.Count >= 2)
			{
				CreateDriverLists();
				CreateRelatedValuesList();
				idPrimaryDriverUID.Value = primaryDriverUID.ToString(string.Empty, CultureInfo.InvariantCulture);
				DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = driverPrioritizationDataSet.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(prioritizationUID, primaryDriverUID);
				if (prioritizationEntriesRow == null)
				{
					throw new ProjectServerUnauthorizedAccessException();
				}
				primaryDriverEntry = new DriverEntry(prioritizationEntriesRow.DRIVER_UID, prioritizationEntriesRow.DRIVER_NAME, prioritizationEntriesRow.IsDRIVER_DESCRIPTIONNull() ? string.Empty : prioritizationEntriesRow.DRIVER_DESCRIPTION);
				if (!((Control)(object)this).Page.IsPostBack)
				{
					BindTheGrid();
					idXmlDataSet.Value = GetDriverPrioritizationDataSet();
				}
			}
			else
			{
				idError.Value = "-2,";
			}
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasGeneralErrors)
			{
				PSErrorInfo[] allGeneralErrors = errors.GetAllGeneralErrors();
				for (int i = 0; i < allGeneralErrors.Length; i++)
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allGeneralErrors[i].ErrId + ",";
				}
			}
		}, () => false);
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		LoadComparisonClauseTemplate();
		AddClientIDReferences();
		ProcessParameters();
		FillControls();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_COMPAREDRIVERS");
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon();
		if (((Control)(object)this).Page.IsPostBack)
		{
			BindTheGrid();
		}
		LogUserEngagement("CompareDrivers");
	}

	private void LoadComparisonClauseTemplate()
	{
		TemplateField templateField = new TemplateField();
		int.TryParse(PJUtility.GetLocalizedString("SHARED_FILTER_CLAUSE_ORDERING"), out _filterClauseOrdering);
		switch (_filterClauseOrdering)
		{
		case 1:
			templateField.ItemTemplate = CompareDriversTemplate.JpnKorTemplate;
			break;
		default:
			templateField.ItemTemplate = CompareDriversTemplate.DefaultTemplate;
			break;
		}
		idGrid.Columns.Add(templateField);
	}

	private void InitRibbon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		InitRibbon(RibbonTab.Ribbon_Tabs_DriverComparison_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_DriverComparison_Home }, null);
		List<IRibbonCommand> list = new List<IRibbonCommand>();
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("SavePrioritization", (IPostBackEventHandler)this));
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("BackPrioritization", (IPostBackEventHandler)this));
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("NextPrioritization", (IPostBackEventHandler)this));
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("PrintDriverComparison", (IPostBackEventHandler)this));
		SPRibbonScriptManager val = new SPRibbonScriptManager();
		val.RegisterHandleCommandFunction((Control)(object)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.portfoliomanagers.js"), false);
	}

	private void SavePrioritizationClick()
	{
		if (!IsLocked)
		{
			bDisplayPartialSaveWarningMsg = true;
			SaveRelations();
			BindTheGrid();
		}
	}

	private void BackPrioritizationClick(object source, EventArgs args)
	{
		if (driverPrioritizationDataSet.PrioritizationEntries.Count >= 2)
		{
			if (!IsLocked)
			{
				bDisplayPartialSaveWarningMsg = false;
				SaveRelations();
			}
			if (secondaryDriverList.Count < driverList.Count - 1)
			{
				int num = driverList.BinarySearch(primaryDriverEntry, new DriverEntryComparerByName());
				if (num >= 1)
				{
					Guid uniqueID = driverList[num - 1].UniqueID;
					base.PjContext.RedirectPWAPage(string.Format(CultureInfo.InvariantCulture, "PortfolioStrategy/CompareDrivers.aspx?prioritizationUid={0}&DriverUID={1}", new object[2] { prioritizationUID, uniqueID }));
				}
			}
			else
			{
				base.PjContext.RedirectPWAPage(string.Format(CultureInfo.InvariantCulture, "PortfolioStrategy/AddModifyPrioritization.aspx?prioritizationUid={0}", new object[1] { prioritizationUID }));
			}
		}
		else
		{
			base.PjContext.RedirectPWAPage(string.Format(CultureInfo.InvariantCulture, "PortfolioStrategy/AddModifyPrioritization.aspx?prioritizationUid={0}", new object[1] { prioritizationUID }));
		}
	}

	private void NextPrioritizationClick(object sender, EventArgs args)
	{
		if (!IsLocked)
		{
			bDisplayPartialSaveWarningMsg = false;
			SaveRelations();
			if (idError.Value.Length > 0)
			{
				BindTheGrid();
				return;
			}
		}
		if (secondaryDriverList.Count >= 2)
		{
			Guid uniqueID = secondaryDriverList[0].UniqueID;
			base.PjContext.RedirectPWAPage(string.Format(CultureInfo.InvariantCulture, "PortfolioStrategy/CompareDrivers.aspx?prioritizationUid={0}&DriverUID={1}", new object[2] { prioritizationUID, uniqueID }));
		}
		else
		{
			base.PjContext.RedirectPWAPage(string.Format(CultureInfo.InvariantCulture, "PortfolioStrategy/DriverPriorities.aspx?prioritizationUid={0}", new object[1] { prioritizationUID }));
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		SPRibbonPostBackEvent val = SPRibbonPostBackCommand.DeserializePostBackEvent(eventArgument);
		switch (val.Id)
		{
		case "SavePrioritization":
			SavePrioritizationClick();
			break;
		case "PrintDriverComparison":
			PrintDriverRelations();
			break;
		}
	}

	protected void BindTheGrid()
	{
		idPrimaryDriverName.Text = HttpUtility.HtmlEncode(primaryDriverEntry.Name);
		idPrimaryDriverDescription.Text = HttpUtility.HtmlEncode(primaryDriverEntry.Description);
		_ = secondaryDriverList.Count;
		GridLoopIdx = 0;
		idGrid.DataSource = secondaryDriverList;
		idGrid.DataBind();
	}

	protected void AddClientIDReferences()
	{
		AddClientIDReference(idPrimaryDriverUID);
		AddClientIDReference(idDataSet);
		AddClientIDReference(idPrioritizationUID);
		AddClientIDReference(idError);
	}

	private string TruncateText(string textToTruncate, int maxLength)
	{
		if (textToTruncate.Length < maxLength)
		{
			return textToTruncate;
		}
		return textToTruncate.Substring(0, maxLength) + "[...]";
	}

	private void CreateDriverLists()
	{
		driverList = new List<DriverEntry>(driverPrioritizationDataSet.PrioritizationEntries.Count);
		foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntry in driverPrioritizationDataSet.PrioritizationEntries)
		{
			driverList.Add(new DriverEntry(prioritizationEntry.DRIVER_UID, prioritizationEntry.DRIVER_NAME, prioritizationEntry.IsDRIVER_DESCRIPTIONNull() ? string.Empty : prioritizationEntry.DRIVER_DESCRIPTION));
		}
		secondaryDriverList = new List<DriverEntry>(driverPrioritizationDataSet.PrioritizationEntries.Count - 1);
		driverList.Sort(new DriverEntryComparerByName());
		if (primaryDriverUID == Guid.Empty && !lastDriver)
		{
			primaryDriverUID = driverList[0].UniqueID;
			primaryDriverEntry = new DriverEntry(primaryDriverUID, driverList[0].Name, driverList[0].Description);
			for (int i = 1; i < driverList.Count; i++)
			{
				secondaryDriverList.Add(driverList[i]);
			}
			return;
		}
		if (lastDriver)
		{
			primaryDriverUID = driverList[driverList.Count - 2].UniqueID;
		}
		int num = 0;
		for (int j = 0; j < driverList.Count; j++)
		{
			if (driverList[j].UniqueID == primaryDriverUID)
			{
				num = j;
				break;
			}
		}
		primaryDriverEntry = new DriverEntry(driverList[num].UniqueID, driverList[num].Name, driverList[num].Description);
		for (int k = num + 1; k < driverList.Count; k++)
		{
			secondaryDriverList.Add(driverList[k]);
		}
	}

	private void CreateRelatedValuesList()
	{
		driverValuesList = new Dictionary<Guid, Guid>(secondaryDriverList.Count);
		foreach (DriverPrioritizationDataSet.DriverRelationsRow driverRelation in driverPrioritizationDataSet.DriverRelations)
		{
			if (driverRelation.DRIVER1_UID == primaryDriverUID)
			{
				driverValuesList.Add(driverRelation.DRIVER2_UID, driverRelation.LT_STRUCT_UID);
			}
		}
	}

	protected void GridRow_RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (!(e.Row.DataItem is DriverEntry))
		{
			return;
		}
		DriverEntry driverEntry = e.Row.DataItem as DriverEntry;
		Label label = (Label)e.Row.FindControl("lblDriverName");
		Label label2 = (Label)e.Row.FindControl("lblDriverDescription");
		if (label2 == null || label == null)
		{
			return;
		}
		DropDownList dropDownList = (DropDownList)e.Row.FindControl("CustomDropDown");
		HtmlGenericControl htmlGenericControl = (HtmlGenericControl)e.Row.FindControl("CompareCellDiv");
		HtmlAnchor htmlAnchor = (HtmlAnchor)e.Row.FindControl("CustomDropDownAnchor");
		HtmlGenericControl htmlGenericControl2 = (HtmlGenericControl)e.Row.FindControl("ListContainer");
		Label label3 = (Label)e.Row.FindControl("CurrentValue");
		HtmlTable htmlTable = (HtmlTable)e.Row.FindControl("CustomDropDownTable");
		HtmlTableCell htmlTableCell = (HtmlTableCell)e.Row.FindControl("CompareCellRight");
		HtmlGenericControl htmlGenericControl3 = (HtmlGenericControl)e.Row.FindControl("ArrowDiv");
		TableCell tableCell = (TableCell)e.Row.FindControl("SecondDriverCell");
		HtmlGenericControl htmlGenericControl4 = (HtmlGenericControl)e.Row.FindControl("TableDetailData");
		HtmlGenericControl htmlGenericControl5 = (HtmlGenericControl)e.Row.FindControl("SecondDriverNameDiv");
		HtmlGenericControl htmlGenericControl6 = (HtmlGenericControl)e.Row.FindControl("SecondDriverDescriptionDiv");
		if (dropDownList == null || htmlGenericControl == null || htmlAnchor == null || htmlGenericControl2 == null || label3 == null || htmlTable == null || htmlTableCell == null || htmlGenericControl3 == null || tableCell == null || htmlGenericControl4 == null || htmlGenericControl5 == null || htmlGenericControl6 == null)
		{
			return;
		}
		htmlAnchor.Attributes.Add("role", "button");
		htmlAnchor.Attributes.Add("aria-expanded", "false");
		label.Text = HttpUtility.HtmlEncode(TruncateText(driverEntry.Name, 55));
		label2.Text = HttpUtility.HtmlEncode(TruncateText(driverEntry.Description, 150));
		label.ToolTip = driverEntry.Name;
		label2.ToolTip = driverEntry.Description;
		if (IsLocked)
		{
			htmlGenericControl3.InnerText = "";
			htmlTable.Style.Add(HtmlTextWriterStyle.Cursor, null);
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Cursor, null);
		}
		else
		{
			htmlAnchor.HRef = string.Format(CultureInfo.CurrentCulture, "#", new object[3]
			{
				htmlGenericControl2.ClientID,
				dropDownList.ClientID,
				GridLoopIdx + 1
			});
			htmlAnchor.Attributes.Add("onkeypress", string.Format(CultureInfo.CurrentCulture, "ShowListKeyboardHandler(event,'{0}', '{1}', '{2}')", new object[3]
			{
				htmlGenericControl2.ClientID,
				dropDownList.ClientID,
				GridLoopIdx + 1
			}));
			htmlTable.Attributes.Add("onclick", string.Format(CultureInfo.CurrentCulture, "ShowList('{0}', '{1}', '{2}')", new object[3]
			{
				htmlGenericControl2.ClientID,
				dropDownList.ClientID,
				GridLoopIdx + 1
			}));
			dropDownList.Attributes.Add("onkeypress", string.Format(CultureInfo.CurrentCulture, "SelectComparison(this, event, '{0}', '{1}', '{2}', '{3}', '{4}');return false;", htmlGenericControl2.ClientID, label3.ClientID, htmlTableCell.ClientID, htmlGenericControl3.ClientID, htmlTable.ClientID));
			dropDownList.Attributes.Add("onclick", string.Format(CultureInfo.CurrentCulture, "SelectComparison(this, null, '{0}', '{1}', '{2}', '{3}', '{4}')", htmlGenericControl2.ClientID, label3.ClientID, htmlTableCell.ClientID, htmlGenericControl3.ClientID, htmlTable.ClientID));
		}
		if (GridLoopIdx > 0)
		{
			htmlTable.Style.Add(HtmlTextWriterStyle.MarginTop, "1px");
			htmlGenericControl4.Style.Add(HtmlTextWriterStyle.MarginTop, "1px");
		}
		dropDownList.DataSource = lookupDV;
		dropDownList.DataTextField = "LT_VALUE_TEXT";
		dropDownList.DataValueField = "LT_STRUCT_UID";
		dropDownList.DataBind();
		for (int i = 0; i < dropDownList.Items.Count; i++)
		{
			ListItem listItem = dropDownList.Items[i];
			int argb = Convert.ToInt32(lookupDV[i]["LT_VALUE_DEFAULT_BACK_COLOR"], CultureInfo.InvariantCulture);
			int argb2 = Convert.ToInt32(lookupDV[i]["LT_VALUE_DEFAULT_FORE_COLOR"], CultureInfo.InvariantCulture);
			listItem.Attributes.CssStyle.Add(HtmlTextWriterStyle.BackgroundColor, string.Format(CultureInfo.CurrentCulture, "#{0}", new object[1] { Color.FromArgb(argb).Name.PadLeft(6, '0') }));
			listItem.Attributes.CssStyle.Add(HtmlTextWriterStyle.Color, string.Format(CultureInfo.CurrentCulture, "#{0}", new object[1] { Color.FromArgb(argb2).Name.PadLeft(6, '0') }));
		}
		if (driverValuesList.ContainsKey(driverEntry.UniqueID))
		{
			ListItem listItem2 = dropDownList.Items.FindByValue(driverValuesList[driverEntry.UniqueID].ToString(string.Empty, CultureInfo.InvariantCulture));
			if (listItem2 != null)
			{
				listItem2.Selected = true;
			}
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.BackgroundColor, listItem2.Attributes.CssStyle[HtmlTextWriterStyle.BackgroundColor]);
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Color, listItem2.Attributes.CssStyle[HtmlTextWriterStyle.Color]);
			htmlTableCell.Style.Add(HtmlTextWriterStyle.BackgroundColor, listItem2.Attributes.CssStyle[HtmlTextWriterStyle.BackgroundColor]);
			htmlTableCell.Style.Add(HtmlTextWriterStyle.Color, listItem2.Attributes.CssStyle[HtmlTextWriterStyle.Color]);
			htmlTable.Style.Add(HtmlTextWriterStyle.BackgroundColor, listItem2.Attributes.CssStyle[HtmlTextWriterStyle.BackgroundColor]);
			htmlTable.Style.Add(HtmlTextWriterStyle.BorderColor, listItem2.Attributes.CssStyle[HtmlTextWriterStyle.BackgroundColor]);
			label3.Text = HttpUtility.HtmlEncode(listItem2.Text);
		}
		else
		{
			ListItem listItem3 = new ListItem(PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PICK_FROM_LIST"), Guid.Empty.ToString(string.Empty, CultureInfo.InvariantCulture));
			listItem3.Attributes.CssStyle.Add(HtmlTextWriterStyle.BackgroundColor, Color.White.Name);
			dropDownList.Items.Insert(0, listItem3);
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.BackgroundColor, Color.White.Name);
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Color, Color.Black.Name);
			htmlTable.Style.Add(HtmlTextWriterStyle.BorderColor, "#abadb3");
			label3.Text = HttpUtility.HtmlEncode(PJUtility.GetLocalizedString("OPTIMIZER_DRIVER_COMPARISON_PICK_FROM_LIST"));
		}
		dropDownList.Attributes.Add("size", dropDownList.Items.Count.ToString(string.Empty, CultureInfo.InvariantCulture));
		GridLoopIdx++;
	}

	private void SaveRelations()
	{
		DataView defaultView = driverPrioritizationDataSet.DriverRelations.DefaultView;
		defaultView.Sort = "DRIVER1_UID, DRIVER2_UID";
		for (int i = 0; i < idGrid.Rows.Count; i++)
		{
			GridViewRow gridViewRow = idGrid.Rows[i];
			DropDownList dropDownList = (DropDownList)gridViewRow.FindControl("CustomDropDown");
			if (dropDownList == null)
			{
				continue;
			}
			string selectedValue = dropDownList.SelectedValue;
			if (selectedValue == Guid.Empty.ToString(string.Empty, CultureInfo.InvariantCulture))
			{
				if (idError.Value.IndexOf("-1,", 0, StringComparison.Ordinal) < 0)
				{
					idError.Value += "-1,";
				}
				continue;
			}
			Guid empty = Guid.Empty;
			try
			{
				empty = new Guid(selectedValue);
			}
			catch (FormatException)
			{
				continue;
			}
			Guid uniqueID = secondaryDriverList[i].UniqueID;
			if (!driverValuesList.ContainsKey(uniqueID))
			{
				if (customFieldDataSet.CustomFields.Count == 0)
				{
					continue;
				}
				DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow = driverPrioritizationDataSet.DriverRelations.NewDriverRelationsRow();
				driverRelationsRow.PRIORITIZATION_UID = prioritizationUID;
				driverRelationsRow.DRIVER1_UID = primaryDriverUID;
				driverRelationsRow.DRIVER2_UID = uniqueID;
				driverRelationsRow.LT_STRUCT_UID = empty;
				driverPrioritizationDataSet.DriverRelations.AddDriverRelationsRow(driverRelationsRow);
				driverValuesList.Add(uniqueID, empty);
				Guid relativeImportanceComplement = LookupTables.GetRelativeImportanceComplement(empty);
				if (relativeImportanceComplement != Guid.Empty)
				{
					DataRowView[] array = defaultView.FindRows(new object[2] { uniqueID, primaryDriverUID });
					if (array.Length > 0)
					{
						DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow2 = array[0].Row as DriverPrioritizationDataSet.DriverRelationsRow;
						driverRelationsRow2.LT_STRUCT_UID = relativeImportanceComplement;
						continue;
					}
					DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow3 = driverPrioritizationDataSet.DriverRelations.NewDriverRelationsRow();
					driverRelationsRow3.PRIORITIZATION_UID = prioritizationUID;
					driverRelationsRow3.DRIVER1_UID = uniqueID;
					driverRelationsRow3.DRIVER2_UID = primaryDriverUID;
					driverRelationsRow3.LT_STRUCT_UID = relativeImportanceComplement;
					driverPrioritizationDataSet.DriverRelations.AddDriverRelationsRow(driverRelationsRow3);
				}
			}
			else
			{
				if (!(driverValuesList[uniqueID] != empty))
				{
					continue;
				}
				DataRowView[] array2 = defaultView.FindRows(new object[2] { primaryDriverUID, uniqueID });
				if (array2.Length >= 0)
				{
					DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow4 = array2[0].Row as DriverPrioritizationDataSet.DriverRelationsRow;
					driverRelationsRow4.LT_STRUCT_UID = empty;
					driverValuesList[uniqueID] = empty;
				}
				else
				{
					DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow5 = driverPrioritizationDataSet.DriverRelations.NewDriverRelationsRow();
					driverRelationsRow5.PRIORITIZATION_UID = prioritizationUID;
					driverRelationsRow5.DRIVER1_UID = primaryDriverUID;
					driverRelationsRow5.DRIVER2_UID = uniqueID;
					driverRelationsRow5.LT_STRUCT_UID = empty;
					driverPrioritizationDataSet.DriverRelations.AddDriverRelationsRow(driverRelationsRow5);
					driverValuesList.Add(uniqueID, empty);
				}
				Guid relativeImportanceComplement2 = LookupTables.GetRelativeImportanceComplement(empty);
				if (relativeImportanceComplement2 != Guid.Empty)
				{
					array2 = defaultView.FindRows(new object[2] { uniqueID, primaryDriverUID });
					if (array2.Length > 0)
					{
						DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow6 = array2[0].Row as DriverPrioritizationDataSet.DriverRelationsRow;
						driverRelationsRow6.LT_STRUCT_UID = relativeImportanceComplement2;
						continue;
					}
					DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow7 = driverPrioritizationDataSet.DriverRelations.NewDriverRelationsRow();
					driverRelationsRow7.PRIORITIZATION_UID = prioritizationUID;
					driverRelationsRow7.DRIVER1_UID = uniqueID;
					driverRelationsRow7.DRIVER2_UID = primaryDriverUID;
					driverRelationsRow7.LT_STRUCT_UID = relativeImportanceComplement2;
					driverPrioritizationDataSet.DriverRelations.AddDriverRelationsRow(driverRelationsRow7);
				}
			}
		}
		base.PjContext.TryPSITag(914528u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.DriverWebService.UpdatePrioritization(driverPrioritizationDataSet);
			driverPrioritizationDataSet.AcceptChanges();
			driverPrioritizationDataSet = psi.DriverWebService.ReadPrioritization(prioritizationUID);
			prioritizationIsComplete = driverPrioritizationDataSet.Prioritization[0].PRIORITIZATION_IS_COMPLETE;
		}, delegate(PSI psi, PSClientError errors)
		{
			PSErrorInfo[] allErrors = errors.GetAllErrors();
			for (int j = 0; j < allErrors.Length; j++)
			{
				HtmlInputHidden htmlInputHidden = idError;
				htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[j].ErrId + ",";
			}
		}, () => false);
	}

	protected static int GetRowHeight()
	{
		return 120;
	}

	private string GetDriverPrioritizationDataSet()
	{
		if (driverPrioritizationDataSet == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		driverPrioritizationDataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private void RebuildDataSetFromXml()
	{
		string value = idDataSet.Value;
		driverPrioritizationDataSet = new DriverPrioritizationDataSet();
		if (value.Length > 0)
		{
			using (StringReader reader = new StringReader(value))
			{
				driverPrioritizationDataSet.ReadXml(reader);
				driverPrioritizationDataSet.AcceptChanges();
			}
		}
	}
}
