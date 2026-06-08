using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class ViewAppConnections : TenantAdminPageBase, IPostBackEventHandler
{
	protected Panel ribbonHolder;

	private SPRibbon ribbon;

	protected SPGridView itemsGridView;

	protected EncodedLiteral idPageTitle;

	private Dictionary<string, bool> enabledRibbonCommands;

	private bool isOnPrem = true;

	private bool? isOnPremForm;

	protected bool IsOnPremForm
	{
		get
		{
			if (!isOnPremForm.HasValue)
			{
				BDCAdminHelper.ParseConnectionType(((Page)(object)this).Request, out var value);
				isOnPremForm = value;
			}
			return Convert.ToBoolean(isOnPremForm, CultureInfo.InvariantCulture);
		}
	}

	protected string SelectAllTooltip => SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "ViewAppConnections_SelectAllTooltip", new object[0]));

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)(object)this);
		if (current == null && ribbonHolder != null)
		{
			SPRibbon child = new SPRibbon();
			ribbonHolder.Controls.Add((Control)(object)child);
			SPPageManager child2 = new SPPageManager();
			ribbonHolder.Controls.Add((Control)(object)child2);
			ribbon = SPRibbon.GetCurrent((Page)(object)this);
			if (ribbon == null)
			{
				ULS.SendTraceTag(1369091u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Ribbon couldn't be added to the current page.");
			}
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)1098), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)41), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)124), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent((object)val, (SPLogLevel)4, "OnLoad", "d:\\dbs\\el\\zlt\\dev\\sts\\STSPost\\TA_ViewAppConnections.aspx.cs", 140);
		base.OnLoad(args);
		BDCAdminHelper.ParseConnectionType(((Page)(object)this).Request, out isOnPrem);
		InitializeGridView();
		SetupRibbonEnableState();
		if (!IsOnPremForm)
		{
			((Literal)(object)idPageTitle).Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "ViewAppConnection_PageTitle_online", new object[0]));
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ConfigureRibbon();
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private void InitializeGridView()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn dataColumn = new DataColumn("Name", typeof(string));
		dataTable.Columns.Add(dataColumn);
		dataTable.PrimaryKey = new DataColumn[1] { dataColumn };
		FillTableWithAppConnections(dataTable);
		using DataView dataView = new DataView(dataTable);
		dataView.ApplyDefaultSort = true;
		((BaseDataBoundControl)(object)itemsGridView).DataSource = dataView;
		((Control)(object)itemsGridView).DataBind();
		itemsGridView.DataBoundHasBeenRaised = true;
	}

	private void ConfigureRibbon()
	{
		ribbon = SPRibbon.GetCurrent((Page)(object)this);
		if (ribbon != null)
		{
			((Ribbon)(object)ribbon).CommandUIVisible = true;
			((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.Read");
			((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.BDCConnections");
			((Ribbon)(object)ribbon).InitialTabId = "Ribbon.BDCConnections";
			((Ribbon)(object)ribbon).Minimized = false;
			ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "CUI.js", false, true);
			ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.Ribbon.js", false, true);
			ScriptLink.RegisterScriptAfterUI((Control)(object)this, ((Control)(object)this).Page, "SP.UI.BDCAdminPages.js", false, true);
			SetRibbonClientData(enabledRibbonCommands);
			string text = "\r\n                    function _initBDCAdmin()\r\n                    {{                        \r\n                        SP.UI.BDCAdminPages.BDCAdminPageComponent.registerWithPageManager();\r\n                    }}\r\n                    ExecuteOrDelayUntilScriptLoaded(_initBDCAdmin, \"SP.UI.BDCAdminPages.js\");\r\n                            ";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ViewAppConnections), "Initialize", text);
		}
	}

	private void SetupRibbonEnableState()
	{
		bool value = ((GridView)(object)itemsGridView).Rows.Count > 0;
		bool value2 = true;
		enabledRibbonCommands = new Dictionary<string, bool>();
		enabledRibbonCommands.Add("BDCConnectionSettingTab", value2);
		enabledRibbonCommands.Add("BDCManageConnectionSettingsGroup", value2);
		enabledRibbonCommands.Add("BDCConfigureConnectionSettingsGroup", value2);
		enabledRibbonCommands.Add("BDCAddConnectionSettings", value2);
		enabledRibbonCommands.Add("BDCDeleteConnectionSettings", value);
		enabledRibbonCommands.Add("BDCConnectionSettingsProperties", value);
		enabledRibbonCommands.Add("BDCConnectionSettingsMetadata", value);
		if (isOnPrem)
		{
			enabledRibbonCommands.Add("BDCConnectionSettingsCustomSecurity", value);
		}
	}

	private void SetRibbonClientData(Dictionary<string, bool> ribbonCommands)
	{
		StringBuilder stringBuilder = new StringBuilder("var BDCRibbonEnable = new Array(" + 8 + "); \r\n                var BDCRibbonUrl = new Array(4);");
		foreach (string key in ribbonCommands.Keys)
		{
			stringBuilder.Append("BDCRibbonEnable['");
			stringBuilder.Append(key);
			stringBuilder.Append("']=");
			stringBuilder.Append(ribbonCommands[key].ToString().ToLowerInvariant());
			stringBuilder.Append(";");
		}
		string navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_AddAppConnection.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCAddConnectionSettings");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_AddAppConnection.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCConnectionSettingsProperties");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_ManageAppConnectionMetadata.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCConnectionSettingsMetadata");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		navigateUrlAppendGoToPage = BDCAdminHelper.GetNavigateUrlAppendGoToPage("TA_ManageAppConnectionSecurity.aspx");
		stringBuilder.Append("BDCRibbonUrl['");
		stringBuilder.Append("BDCConnectionSettingsCustomSecurity");
		stringBuilder.Append("']='");
		stringBuilder.Append(navigateUrlAppendGoToPage);
		stringBuilder.Append("';");
		stringBuilder.Append("var isOnPrem = " + isOnPrem.ToString().ToLowerInvariant() + ";");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(SPRibbon), "BdcRibbon", stringBuilder.ToString());
	}

	private void FillTableWithAppConnections(DataTable entitiesTable)
	{
		try
		{
			IEnumerable<ODataConnectionSettings> allODataConnectionSettings = ODataConnectionSettingsUtil.GetAllODataConnectionSettings();
			foreach (ODataConnectionSettings item in allODataConnectionSettings)
			{
				if ((!isOnPrem || item.ConnectThroughHybridProxy) && (isOnPrem || !item.ConnectThroughHybridProxy))
				{
					DataRow dataRow = entitiesTable.NewRow();
					dataRow["Name"] = item.Name;
					entitiesTable.Rows.Add(dataRow);
				}
			}
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_ViewAppConnections.FillTableWithAppConnections");
			throw;
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (!BDCAdminHelper.ValidateFormDigest())
		{
			BDCAdminHelper.RedirectToErrorPage(SPResource.GetString(CultureInfo.CurrentUICulture, "BDC_PageDigestInvalid", new object[0]), showRefreshLink: true, ((Page)(object)this).Request);
		}
		string[] array = eventArgument.Split(',');
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			string[] array2 = array;
			foreach (string name in array2)
			{
				DeleteODataConnection(name);
			}
			val.End(((Page)(object)this).Request.UrlReferrer.OriginalString);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void DeleteODataConnection(string name)
	{
		try
		{
			ODataConnectionSettingsUtil.DeleteODataConnection(name);
			ODataConnectionSettingsUtil.DeleteODataConnection(name + "-Metadata");
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_ViewAppConnections.DeleteODataConnection");
			throw;
		}
	}
}
