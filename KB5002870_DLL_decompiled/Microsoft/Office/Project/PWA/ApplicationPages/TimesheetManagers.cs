using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TimesheetManagers : PJWebPage
{
	protected JSGrid _jsGrid;

	protected HtmlContainerControl gridDiv;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.TimesheetManagers;
		}
	}

	public TimesheetManagers()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		_jsGrid = new JSGrid();
		((Control)(object)_jsGrid).ID = "_jsGrid";
	}

	private void RegisterScript()
	{
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, typeof(TimesheetManagers), "timesheetManagers", "\r\nvar _jsGrid;\r\nvar _timesheetManagersComponent;\r\n\r\nfunction AddNewManager()\r\n{\r\n    _jsGrid.AddNewManager();\r\n}\r\n\r\nfunction RemoveManager()\r\n{\r\n    _jsGrid.RemoveManager();\r\n}\r\n\r\nType.registerNamespace('PJ');\r\nPJ.TimesheetManagersGrid = function()\r\n{\r\n   PJ.TimesheetManagersGrid.initializeBase(this);\r\n   _timesheetManagersComponent = new ProjectServer.Ribbon.TimesheetManagersComponent();\r\n   ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent(_timesheetManagersComponent);\r\n}\r\n\r\nPJ.TimesheetManagersGrid.prototype = \r\n{\r\n    SetJsGridParameters: function()\r\n    {\r\n        this._jsGridParams.tableViewParams.bResizableColumns = false;\r\n        this._jsGridParams.tableViewParams.bMovableColumns = false;\r\n        this._jsGridParams.tableViewParams.bHidableColumns = false;\r\n        this._jsGridParams.tableViewParams.allowedSelectionTypes = SP.JsGrid.SelectionTypeFlags.MultipleRowRanges;\r\n    },\r\n   \r\n    Init: function(jsGridControl, initialData, rawPageProperties)\r\n    {\r\n        this.DisableRemoteTextConv();\r\n        PJ.TimesheetManagersGrid.callBaseMethod(this, 'Init', [ jsGridControl, initialData, rawPageProperties ]);\r\n        this.FinishInit();\r\n    },\r\n\r\n    FinishInit: function()\r\n    {\r\n        this._jsGridControl.Focus();\r\n        _jsGrid = this;\r\n    },\r\n\r\n    SatelliteInit: function(jsGridControl, initialData, rawPageProperties)\r\n    {\r\n    },\r\n\r\n    AddNewManager: function()\r\n    {\r\n        var url = PJ_GetCommonDirectoryUrl('ResPicker.aspx') + '?Flavor=7';\r\n\r\n        var options = { title:'" + PJUtility.GetLocalizedString("LIBRARY_RESPICKER_TITLE") + "'\r\n                 };\r\n\r\n        PJShowWSSModalDialog(url, options, this.AddTimesheetManagerCallback, null);\r\n    },\r\n    \r\n    AddTimesheetManagerCallback: function(dialogResult, resultValue)\r\n    {\r\n        if (dialogResult)\r\n        {\r\n            PJ_ServerCallback('a' + resultValue.Guid, null);\r\n            window.location.reload(true);\r\n        }\r\n    },\r\n    \r\n    RemoveManager: function()\r\n    {\r\n        var selected = _jsGrid._jsGridControl.GetSelectedRecordKeys();\r\n        if (selected != null && selected.length > 0)\r\n        {\r\n            var value = 'r';\r\n            for (var i = 0; i < selected.length; ++i)\r\n            {\r\n                if (i > 0)\r\n                {\r\n                    value = value.concat(',');\r\n                }\r\n                value = value.concat(selected[i]);\r\n            }\r\n            PJ_ServerCallback(value, null);\r\n            window.location.reload(true);\r\n        }\r\n    }\r\n};\r\n\r\nPJ.TimesheetManagersGrid.registerClass('PJ.TimesheetManagersGrid', PJ.StaticSatelliteImpl);\r\n                ");
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		RegisterScript();
		gridDiv.Controls.Add((Control)(object)_jsGrid);
		base.PJWebPage_OnLoad(e);
		TextConverter tc = new TextConverter(base.PjContext);
		List<GridField> list = new List<GridField>();
		GridField val = new GridField();
		val.FieldKey = "RES_UID";
		val.SerializeDataValue = true;
		val.EditMode = (EditMode)0;
		val.PropertyTypeId = ConversionType.String.ToString();
		list.Add(val);
		GridField val2 = new GridField();
		val2.FieldKey = "RES_NAME";
		val2.SerializeLocalizedValue = true;
		val2.EditMode = (EditMode)0;
		val2.PropertyTypeId = ConversionType.String.ToString();
		val2.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConversionType.String, toConvert));
		list.Add(val2);
		List<GridField> list2 = list;
		List<GridColumn> list3 = new List<GridColumn>();
		GridColumn val3 = new GridColumn();
		val3.FieldKey = "RES_NAME";
		((BaseGridColumn)val3).Name = PJUtility.GetLocalizedString("ADMIN_GROUPS_FORM_SECTION_USERS_LBL");
		val3.IsSortable = false;
		val3.IsHidable = false;
		((BaseGridColumn)val3).Width = 300;
		list3.Add(val3);
		List<GridColumn> list4 = list3;
		TimesheetManagersDataSet timesheetManagersDataSet = base.PjContext.PSI.AdminWebService.ReadTimesheetManagers();
		_jsGrid.JSControllerClassName = "PJ.TimesheetManagersGrid";
		_jsGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, (DataTable)timesheetManagersDataSet.TimesheetManagers, "RES_UID", new FieldOrderCollection((IEnumerable<FieldOrder>)(object)new FieldOrder[1]
		{
			new FieldOrder("RES_NAME", false)
		}), (IEnumerable<GridField>)list2, (IEnumerable<GridColumn>)list4);
		_jsGrid.JsInitObject = new Dictionary<string, object>
		{
			{ "PWASitePath", "" },
			{ "WebServiceName", "PWA.ASMX" }
		};
		InitRibbon(RibbonTab.Ribbon_Tabs_TimesheetManagers_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_TimesheetManagers_Home }, null, null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.admin.js"), false);
		AddClientIDReference((Control)(object)_jsGrid);
		LogUserEngagement("TimesheetManagers");
	}

	protected override string ProcessCallback(string arg)
	{
		if (string.IsNullOrEmpty(arg) || arg.Length < 37)
		{
			throw new ArgumentOutOfRangeException(arg);
		}
		TimesheetManagersDataSet timesheetManagersDataSet = base.PjContext.PSI.AdminWebService.ReadTimesheetManagers();
		if (arg.StartsWith("a", StringComparison.OrdinalIgnoreCase))
		{
			Guid rES_UID = new Guid(arg.Substring(1));
			TimesheetManagersDataSet.TimesheetManagersRow timesheetManagersRow = timesheetManagersDataSet.TimesheetManagers.NewTimesheetManagersRow();
			timesheetManagersRow.RES_UID = rES_UID;
			timesheetManagersDataSet.TimesheetManagers.AddTimesheetManagersRow(timesheetManagersRow);
		}
		else
		{
			if (!arg.StartsWith("r", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentOutOfRangeException(arg);
			}
			string[] array = arg.Substring(1).Split(',');
			string[] array2 = array;
			foreach (string g in array2)
			{
				timesheetManagersDataSet.TimesheetManagers.FindByRES_UID(new Guid(g))?.Delete();
			}
		}
		base.PjContext.PSI.AdminWebService.UpdateTimesheetManagers(timesheetManagersDataSet);
		return base.ProcessCallback(arg);
	}
}
