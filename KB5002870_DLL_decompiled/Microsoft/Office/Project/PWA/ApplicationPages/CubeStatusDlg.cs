using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class CubeStatusDlg : PJDlgPage
{
	protected Literal idCubeStatus;

	protected Literal idAnalysisServerName;

	protected Literal idAnalysisServerDBName;

	protected XmlGrid SrGrid;

	protected HtmlTextArea idStatusMessages;

	protected PWAButton idBuildNow;

	protected PWAButton idCancelBtn;

	protected bool bServerCubeSettingDefined;

	protected bool bBuildNowEnabled;

	private Guid olapDatabaseGuid;

	protected string _sStatusMessage;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CubeStatusDlg;
		}
	}

	public override void PJDlgPage_OnLoad(EventArgs e)
	{
		bServerCubeSettingDefined = false;
		bBuildNowEnabled = true;
		ReadCurrentActionGuid();
		InitSRXmlGrid();
		FillCubeSettingsSection();
		AddStatusMessages();
		AddClientIDReferences();
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idBuildNow);
	}

	private void ReadCurrentActionGuid()
	{
		if (!((Page)(object)this).IsPostBack)
		{
			string qS = GetQS("_guid");
			if (qS.Length > 0)
			{
				olapDatabaseGuid = new Guid(qS);
			}
			else
			{
				olapDatabaseGuid = Guid.Empty;
			}
			((Control)(object)this).ViewState.Add("olapDatabaseGuid", olapDatabaseGuid);
		}
		else
		{
			olapDatabaseGuid = (Guid)((Control)(object)this).ViewState["olapDatabaseGuid"];
		}
	}

	private string GetCubeStatusString(CubeStatus.OlapDatabaseStatus status)
	{
		return status switch
		{
			CubeStatus.OlapDatabaseStatus.NotBuilt => GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_NOTBUILT"), 
			CubeStatus.OlapDatabaseStatus.Failure => GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_FAILURE"), 
			CubeStatus.OlapDatabaseStatus.Success => GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_SUCCESS"), 
			CubeStatus.OlapDatabaseStatus.Processing => GetLocalizedString("CUBEADMIN_CUBEANALYSISADMIN_PROCESSING"), 
			_ => GetLocalizedString("CUBESTATUS_NOCUBEBUILT_LBL"), 
		};
	}

	private CubeStatus.OlapDatabaseStatus GetCubeStatus()
	{
		DataSet dataSet = PJContext.Current.InProc.PWA.ElevatedCubeAdminGetLastStatus(olapDatabaseGuid);
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			return (CubeStatus.OlapDatabaseStatus)dataSet.Tables[0].Rows[0]["OlapBuildStatus"];
		}
		return CubeStatus.OlapDatabaseStatus.NotBuilt;
	}

	private void FillCubeSettingsSection()
	{
		DataSet dataSet = null;
		if (olapDatabaseGuid != Guid.Empty)
		{
			dataSet = PJContext.Current.InProc.CubeAdmin.ElevatedReadOlapDatabaseSetting(olapDatabaseGuid);
		}
		else
		{
			dataSet = PJContext.Current.InProc.PWA.ElevatedCubeAdminGetASCubeSetting();
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				olapDatabaseGuid = (Guid)dataSet.Tables[0].Rows[0]["WADMIN_AS_DATABASE_UID"];
			}
		}
		if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
		{
			bServerCubeSettingDefined = true;
			string text = (string)dataSet.Tables[0].Rows[0]["WADMIN_CUBE_OLAP_SERVER"];
			if (!string.IsNullOrEmpty(text))
			{
				idAnalysisServerName.Text = HttpUtility.HtmlEncode(text);
			}
			else
			{
				idAnalysisServerName.Text = GetLocalizedString("CUBESTATUS_NOTSPECIFIED_LBL");
			}
			string text2 = (string)dataSet.Tables[0].Rows[0]["WADMIN_CUBE_NAME"];
			if (!string.IsNullOrEmpty(text2))
			{
				idAnalysisServerDBName.Text = HttpUtility.HtmlEncode(text2);
			}
			else
			{
				idAnalysisServerDBName.Text = GetLocalizedString("CUBESTATUS_NOTSPECIFIED_LBL");
			}
			CubeStatus.OlapDatabaseStatus cubeStatus = GetCubeStatus();
			idCubeStatus.Text = HttpUtility.HtmlEncode(GetCubeStatusString(cubeStatus));
			if (cubeStatus != CubeStatus.OlapDatabaseStatus.Processing)
			{
				bBuildNowEnabled = true;
				return;
			}
			QueueStatusDataSet queueStatusDataSet = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusForCorrelation(olapDatabaseGuid);
			DataRow[] array = queueStatusDataSet.Status.Select("", "QueueEntryTime DESC");
			bBuildNowEnabled = array.Length > 0 && (((QueueStatusDataSet.StatusRow)array[0]).LastAdminAction == 4 || ((QueueStatusDataSet.StatusRow)array[0]).LastAdminAction == 6 || ((QueueStatusDataSet.StatusRow)array[0]).LastAdminAction == 1);
		}
		else
		{
			idCubeStatus.Text = GetLocalizedString("CUBESTATUS_NOCUBEBUILT_LBL");
			idAnalysisServerName.Text = GetLocalizedString("CUBESTATUS_NOTSPECIFIED_LBL");
			idAnalysisServerDBName.Text = GetLocalizedString("CUBESTATUS_NOTSPECIFIED_LBL");
		}
	}

	private void InitSRXmlGrid()
	{
		DataSet dataSource = PJContext.Current.InProc.PWA.ElevatedCubeAdminGetTimeRange(olapDatabaseGuid);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SrGrid.GridStructure = GetSrGridStruct();
			SrGrid.HeaderStyle.Height = new Unit(22);
			SrGrid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		SrGrid.DataSource = dataSource;
		SrGrid.AllowSorting = false;
		SrGrid.AllowPaging = false;
		SrGrid.BackImageUrl = string.Empty;
		SrGrid.DataBind();
	}

	private XmlGridStructure GetSrGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridTextColumn value = new XmlGridTextColumn("WCSTATUS_MSG_GROUP", PJUtility.GetLocalizedString("CUBESTATUS_BUILDSTAGE_LBL"), "WCSTATUS_MSG_GROUP", editable: false, base.PjContext);
		XmlGridDateColumn value2 = new XmlGridDateColumn("WCSTATUS_START_TIME", PJUtility.GetLocalizedString("CUBESTATUS_STARTTIME_LBL"), "WCSTATUS_START_TIME", editable: false, DateFormatType.ShortDateTime, base.PjContext);
		XmlGridDateColumn value3 = new XmlGridDateColumn("WCSTATUS_END_TIME", PJUtility.GetLocalizedString("CUBESTATUS_ENDTIME_LBL"), "WCSTATUS_END_TIME", editable: false, DateFormatType.ShortDateTime, base.PjContext);
		xmlGridStructure.KeyColumn = "WCSTATUS_MSG_GROUP";
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(0, PJUtility.GetLocalizedString("CUBESTATUS_STAGEINIT_LBL"));
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(1, PJUtility.GetLocalizedString("CUBESTATUS_PARTNERBEFORE_LBL"));
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(2, PJUtility.GetLocalizedString("CUBESTATUS_STRUCTDETERMINE_LBL"));
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(3, PJUtility.GetLocalizedString("CUBESTATUS_BUILDINGCUBE_LBL"));
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(4, PJUtility.GetLocalizedString("CUBESTATUS_PARTNERAFTER_LBL"));
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(5, PJUtility.GetLocalizedString("CUBESTATUS_PROCESS_CUBE_LBL"));
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(6, PJUtility.GetLocalizedString("CUBESTATUS_POST_PROCESS_LBL"));
		xmlGridStructure.Columns["WCSTATUS_MSG_GROUP"].AddTranslation(7, PJUtility.GetLocalizedString("CUBESTATUS_DONE_LBL"));
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		xmlGridStructure.Width = "100px";
		xmlGridStructure.Height = "100px";
		return xmlGridStructure;
	}

	private static string GetStageName(CubeStatus.BuildStage messageStage, CultureInfo serverCulture)
	{
		return messageStage switch
		{
			CubeStatus.BuildStage.Init => PJUtility.GetLocalizedString("CUBESTATUS_STAGEINIT_LBL", serverCulture), 
			CubeStatus.BuildStage.PreBuildEvent => PJUtility.GetLocalizedString("CUBESTATUS_PARTNERBEFORE_LBL", serverCulture), 
			CubeStatus.BuildStage.StructDetermine => PJUtility.GetLocalizedString("CUBESTATUS_STRUCTDETERMINE_LBL", serverCulture), 
			CubeStatus.BuildStage.BuildOlapCube => PJUtility.GetLocalizedString("CUBESTATUS_BUILDINGCUBE_LBL", serverCulture), 
			CubeStatus.BuildStage.PostBuildEvent => PJUtility.GetLocalizedString("CUBESTATUS_PARTNERAFTER_LBL", serverCulture), 
			CubeStatus.BuildStage.ProcessOlapCube => PJUtility.GetLocalizedString("CUBESTATUS_PROCESS_CUBE_LBL", serverCulture), 
			CubeStatus.BuildStage.PostProcessEvent => PJUtility.GetLocalizedString("CUBESTATUS_POST_PROCESS_LBL", serverCulture), 
			CubeStatus.BuildStage.Done => PJUtility.GetLocalizedString("CUBESTATUS_DONE_LBL", serverCulture), 
			_ => "", 
		};
	}

	private void AddStatusMessages()
	{
		DataSet dataSet = PJContext.Current.InProc.PWA.ElevatedCubeAdminGetCubeBuildStatus(olapDatabaseGuid);
		int culture = (int)GetWebAdminSettings("WADMIN_DEFAULT_LANGUAGE");
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(culture);
		StringBuilder stringBuilder = new StringBuilder();
		string localizedString = PJUtility.GetLocalizedString("CUBEADMIN_SUMMARY_MARKER1");
		string localizedString2 = PJUtility.GetLocalizedString("CUBEADMIN_SUMMARY_MARKER2");
		int num = -1;
		int count = dataSet.Tables[0].Rows.Count;
		for (int i = 0; i < count; i++)
		{
			int num2 = (int)dataSet.Tables[0].Rows[i]["WCSTATUS_MSG_GROUP"];
			DateTime dateTime = (DateTime)dataSet.Tables[0].Rows[i]["WCSTATUS_START_TIME"];
			if (num2 != num)
			{
				stringBuilder.Append(localizedString + GetStageName((CubeStatus.BuildStage)num2, cultureInfo) + localizedString2 + "\n");
				num = num2;
			}
			TextConverter textConverter = new TextConverter(base.PjContext);
			textConverter.Date.DefaultFormat = DateFormatType.ShortDateTime;
			string text = textConverter.Date.ToString(dateTime);
			stringBuilder.Append("[" + text + "] " + (string)dataSet.Tables[0].Rows[i]["WCSTATUS_MSG_TEXT"] + "\n");
		}
		_sStatusMessage = stringBuilder.ToString();
		idStatusMessages.Value = _sStatusMessage;
	}

	protected void OnRefreshButtonClicked(object sender, CommandEventArgs args)
	{
	}

	protected void OnBuildNowButtonClicked(object sender, CommandEventArgs args)
	{
		try
		{
			PJContext.Current.InProc.CubeAdmin.ElevatedBuildOlapDatabase(olapDatabaseGuid);
			bBuildNowEnabled = false;
			InitSRXmlGrid();
			FillCubeSettingsSection();
			AddStatusMessages();
		}
		catch
		{
		}
	}
}
