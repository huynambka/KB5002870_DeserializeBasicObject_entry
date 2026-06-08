using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class StrategicImpactPart : PWAPart, ICallbackEventHandler, IPWAPDPPart
{
	private Repeater repeaterSI;

	private ProjectImpactDataSet pids;

	private Guid projUid;

	private bool bHasOpenProjectCatPermission;

	private bool bHasSaveProjectCatPermission;

	private bool bHasEditProjectPropertiesCatPermission;

	private int strategicImpactBehavior;

	private bool bIsCreateMode;

	private StringBuilder sbRequiredFieldClientIds = new StringBuilder();

	private Hashtable htLabelControls = new Hashtable();

	private PDPFeature currentPDPFeature;

	private XmlDocument result;

	private Exception exc;

	private bool _Editable;

	private DataStoreEnum _DataStore;

	private PDPFeature CurrentPDPFeature
	{
		get
		{
			if (currentPDPFeature == null)
			{
				currentPDPFeature = PDPFeature.GetCurrent(((Control)(object)this).Page);
			}
			return currentPDPFeature;
		}
	}

	protected override bool MinimizeRibbon => true;

	protected override RibbonTab SPRibbonInitialTab => RibbonTab.Ribbon_Tabs_PDP_Home;

	protected override bool CanOverWriteInitialTab => true;

	protected override RibbonTab[] SPRibbonVisibleTabs => new RibbonTab[1] { RibbonTab.Ribbon_Tabs_PDP_Home };

	protected override string GeneralErrorCtlName => "idStrategicImpactGeneralMessagePlaceHolder";

	bool IPWAPDPPart.Editable
	{
		get
		{
			return _Editable;
		}
		set
		{
			_Editable = value;
		}
	}

	DataStoreEnum IPWAPDPPart.DataStore
	{
		get
		{
			return _DataStore;
		}
		set
		{
			_DataStore = value;
		}
	}

	Guid IPWAPDPPart.PDPUid
	{
		get
		{
			return (Guid)(((Control)(object)this).ViewState["PDPUid"] ?? ((object)Guid.Empty));
		}
		set
		{
			((Control)(object)this).ViewState["PDPUid"] = value;
		}
	}

	bool IPWAPDPPart.SaveEnabled
	{
		get
		{
			if (bIsCreateMode)
			{
				return false;
			}
			if (!bHasSaveProjectCatPermission)
			{
				return bHasEditProjectPropertiesCatPermission;
			}
			return true;
		}
	}

	bool IPWAPDPPart.HasRequiredFields => strategicImpactBehavior == 2;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PWA_OnLoad(EventArgs e)
	{
		if (!PDPFeature.IsPageInPDPContext(((Control)(object)this).Page))
		{
			AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CANNOT_BE_DISPLAYED_ALERT"));
			return;
		}
		projUid = PDPFeature.ReadQueryStringParam(((Control)(object)this).Page, "ProjUid");
		ObtainCategoryPermissions();
		if (!bHasOpenProjectCatPermission)
		{
			return;
		}
		if (PDPFeature.IsCreateMode(((Control)(object)this).Page))
		{
			bIsCreateMode = true;
			projUid = Guid.Empty;
		}
		bIsCreateMode = PDPFeature.IsCreateMode(((Control)(object)this).Page);
		if (!((Control)(object)this).Page.IsCallback && !bIsCreateMode)
		{
			repeaterSI = (Repeater)TemplateContainer.FindControl("repeaterSI");
			repeaterSI.ItemDataBound += RepeaterSI_ItemBound;
		}
		base.PWA_OnLoad(e);
		if (!((Control)(object)this).Page.IsCallback)
		{
			if (!Guid.Empty.Equals(projUid))
			{
				pids = PjContext.PSI.PWAWebService.ProjectReadProjectImpactsForPWA(projUid, ((IPWAPDPPart)this).PDPUid, ((WebPart)this).StorageKey);
				SerializeImpactValuesTableToClient();
				DataView defaultView = pids.Drivers.DefaultView;
				defaultView.Sort = "DRIVER_NAME";
				repeaterSI.DataSource = defaultView;
				if (bIsCreateMode)
				{
					AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CANNOT_RENDER_UNTIL_PROJECT_IS_CREATED_ALERT"));
				}
				else if (pids.Drivers.Count < 1)
				{
					AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_NO_DRIVERS_TO_SHOW_ALERT"));
				}
				else
				{
					AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_PAGE_HINT"));
				}
			}
			else if (bIsCreateMode)
			{
				AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CANNOT_RENDER_UNTIL_PROJECT_IS_CREATED_ALERT"));
			}
			else
			{
				AddWebPartGeneralErrorMessage(PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CANNOT_BE_DISPLAYED_ALERT"));
			}
		}
		LogUserEngagement("StategicImpact");
	}

	private void ObtainCategoryPermissions()
	{
		if (projUid != Guid.Empty)
		{
			bHasOpenProjectCatPermission = CurrentPDPFeature.HasOpenProjectPermission;
			bHasSaveProjectCatPermission = CurrentPDPFeature.HasSaveProjectPermission;
			bHasEditProjectPropertiesCatPermission = CurrentPDPFeature.HasEditProjectPropertiesPermission;
		}
		else
		{
			bHasOpenProjectCatPermission = true;
			bHasSaveProjectCatPermission = true;
			bHasEditProjectPropertiesCatPermission = true;
		}
	}

	private void SerializeImpactValuesTableToClient()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (ProjectImpactDataSet.DriversRow driver in pids.Drivers)
		{
			stringBuilder.Append(driver.DRIVER_UID.ToString().ToUpperInvariant());
			stringBuilder.Append(",");
			stringBuilder2.Append("\"");
			stringBuilder2.Append(driver.DRIVER_UID.ToString().ToUpperInvariant());
			stringBuilder2.Append("\":\"");
			stringBuilder2.Append(SPHttpUtility.HtmlEncode(driver.DRIVER_NAME));
			stringBuilder2.Append("\",");
			ProjectImpactDataSet.ProjectImpactValuesRow projectImpactValuesRow = pids.ProjectImpactValues.FindByPROJ_UIDDRIVER_UID(projUid, driver.DRIVER_UID);
			if (projectImpactValuesRow != null)
			{
				stringBuilder.Append(projectImpactValuesRow.LT_STRUCT_UID.ToString().ToUpperInvariant());
			}
			else
			{
				stringBuilder.Append(Guid.Empty.ToString());
			}
			stringBuilder.Append(",");
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		if (stringBuilder2.Length > 0)
		{
			stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
		}
		SPPageContentManager.RegisterClientScriptBlock((Control)(object)this, ((object)this).GetType(), "SerializedImpactVals", "\r\n      var impactValsArray = new Array();\r\n      var isImpactValsFilled = false;\r\n      var origImpactValsSerialized = \"" + stringBuilder.ToString() + "\";\r\n      var driverNamesArray = {" + stringBuilder2.ToString() + "};\r\n         ");
	}

	protected override void PWA_OnPreRender(EventArgs e)
	{
		if (!PDPFeature.IsPageInPDPContext(((Control)(object)this).Page) || !bHasOpenProjectCatPermission)
		{
			return;
		}
		base.PWA_OnPreRender(e);
		if (PDPFeature.IsCreateMode(((Control)(object)this).Page))
		{
			SPPageContentManager.RegisterStartupScript((Control)(object)this, ((object)this).GetType(), "ErrorCreateMode", "\r\n               CoreInvoke('addNotification',\"" + PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_CREATE_NOT_VALID_FOR_SI") + "\", true);\r\n               ");
			((Literal)TemplateContainer.FindControl("CallBackRef")).Text = "ctx.Completed();";
		}
		if (Guid.Empty.Equals(projUid))
		{
			return;
		}
		strategicImpactBehavior = PjContext.PSI.WorkflowWebService.ReadStrategicImpactBehaviorForCurrentWorkflowStage(projUid);
		((IPWAPDPPart)this).Editable = strategicImpactBehavior != 0;
		SPPageContentManager.RegisterStartupScript((Control)(object)this, ((object)this).GetType(), "startup1_" + ((Control)(object)this).ClientID, "\nWPDP_" + ((Control)(object)this).ClientID + ".EnablePart = function(bEnable) { EnablePart(bEnable); }\n");
		if (((IPWAPDPPart)this).Editable)
		{
			SPPageContentManager.RegisterStartupScript((Control)(object)this, ((object)this).GetType(), "enabler" + ((Control)(object)this).ClientID, "WPDP_" + ((Control)(object)this).ClientID + ".EnablePart(true);");
		}
		((Literal)TemplateContainer.FindControl("CallBackRef")).Text = GetCallackScript();
		foreach (DictionaryEntry htLabelControl in htLabelControls)
		{
			sbRequiredFieldClientIds.Append("\"");
			sbRequiredFieldClientIds.Append(htLabelControl.Key);
			sbRequiredFieldClientIds.Append("\":\"");
			sbRequiredFieldClientIds.Append(((Label)htLabelControl.Value).ClientID.ToString());
			sbRequiredFieldClientIds.Append("\",");
		}
		if (sbRequiredFieldClientIds.Length > 0)
		{
			sbRequiredFieldClientIds.Remove(sbRequiredFieldClientIds.Length - 1, 1);
		}
		SPPageContentManager.RegisterClientScriptBlock((Control)(object)this, ((object)this).GetType(), "SaveMethod", "\r\n\r\n      var bIsStrategicImpactRequired = " + ((strategicImpactBehavior == 2) ? "true" : "false") + ";\r\n      var requiredFieldClientIds = {" + sbRequiredFieldClientIds.ToString() + "};\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function EnablePart(bEnable)\r\n      {\r\n         " + ((strategicImpactBehavior != 0 && (CurrentPDPFeature.IsCheckedOutByYou || CurrentPDPFeature.InVisibilityMode)) ? "\r\n         var oRadioCollection = $get('idRatingsTbl').getElementsByTagName(\"input\");\r\n         for (var i = 0; i < oRadioCollection.length; i++)\r\n         {\r\n            oRadioCollection[i].disabled = !bEnable;\r\n            oRadioCollection[i].parentNode.disabled = !bEnable;\r\n         }" : "") + "\r\n      }\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function ValidateSIValues(ctx)\r\n      {\r\n         var retVal = true;\r\n         if(bIsStrategicImpactRequired)\r\n         {\r\n            if(isImpactValsFilled == false)\r\n            {\r\n               FillImpactVals();\r\n            }\r\n\r\n            var sEmptyGuid = \"00000000-0000-0000-0000-000000000000\";\r\n\r\n            var inlineErrors = [];\r\n            for (var idx in impactValsArray)\r\n            {\r\n               if (impactValsArray[idx] == sEmptyGuid)\r\n               {\r\n                  var errFormat = \"" + PJUtility.GetLocalizedString("PDP_STRATEGIC_IMPACT_DRIVER_REQUIRED") + "\";\r\n                  XUI.Html.SetText($get(requiredFieldClientIds[idx]), \"*\");\r\n                  inlineErrors.push(errFormat.replace(\"{0}\", driverNamesArray[idx]));\r\n                  retVal = false;\r\n               }\r\n               else\r\n               {\r\n                  XUI.Html.SetText($get(requiredFieldClientIds[idx]), \"\");\r\n               }\r\n            }\r\n\r\n            if (!retVal)\r\n            {\r\n               // failed to validate the strategic impact, fail\r\n               ctx.FailedShowInlineErrors('', inlineErrors);\r\n            }\r\n         }\r\n\r\n         return retVal;\r\n      }\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function SaveStrategicImpactData(ctx)\r\n      {\r\n         if(!ValidateSIValues(ctx))\r\n         {\r\n            return null;\r\n         }\r\n\r\n         var xmlDoc = XUI.Xml.LoadXml('<CALLBACK></CALLBACK>');\r\n         var node = xmlDoc.createElement(\"INPUT\");\r\n\r\n         XUI.Xml.SetText(node, \"\");\r\n\r\n         if(isImpactValsFilled)\r\n         {\r\n            var newImpactValsSerialized = SerializeNewImpactVals();\r\n            if(origImpactValsSerialized != newImpactValsSerialized)\r\n            {\r\n               XUI.Xml.SetText(node, newImpactValsSerialized);\r\n            }\r\n         }\r\n\r\n         node.setAttribute(\"NAME\", \"ImpactValues\");\r\n         xmlDoc.documentElement.appendChild(node);\r\n         return XUI.Xml.XMLSerializer.serializeToString(xmlDoc);\r\n      }\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function StrategicImpact_SaveError(args, context)\r\n      {\r\n         context.FailedShowInlineErrors(args);\r\n      }\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function StrategicImpact_SaveCompleted(args, context)\r\n      {\r\n         if (args.charAt(0) == \"e\")\r\n         {\r\n            context.FailedShowInlineErrors(args.substr(1));\r\n            return;\r\n         }\r\n\r\n         args = args.substr(1);\r\n\r\n         var errsFound = false;\r\n\r\n         // TODO: need to handle errors returned from PSI.\r\n\r\n         context.Completed();\r\n\r\n         if (!errsFound)\r\n         {\r\n            WPDP_" + ((Control)(object)this).ClientID + ".IsDirty = false;\r\n         }\r\n      }\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function RateIt(driverUid, impactUid)\r\n      {\r\n         WPDP_" + ((Control)(object)this).ClientID + ".IsDirty = true;\r\n\r\n         if(isImpactValsFilled == false)\r\n         {\r\n            FillImpactVals();\r\n         }\r\n\r\n         impactValsArray[driverUid] = impactUid;\r\n      }\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function FillImpactVals()\r\n      {\r\n         var aParts = origImpactValsSerialized.split(\",\");\r\n\r\n         for (var i = 0; i < aParts.length; i += 2)\r\n         {\r\n            impactValsArray[aParts[i]] = aParts[i+1];\r\n         }\r\n\r\n         isImpactValsFilled = true;\r\n      }\r\n\r\n      //---------------------------------------------------------------------------------------------------------------------\r\n      function SerializeNewImpactVals()\r\n      {\r\n         var strImpactVals = \"\";\r\n         for (var idx in impactValsArray)\r\n         {\r\n            strImpactVals += idx + \",\" + impactValsArray[idx] + \",\";\r\n         }\r\n\r\n         // Remove the trailing comma\r\n         if(strImpactVals != \"\")\r\n         {\r\n            strImpactVals = strImpactVals.slice(0, (strImpactVals.length - 1));\r\n         }\r\n\r\n         return strImpactVals;\r\n      }\r\n         ");
		SPPageContentManager.RegisterStartupScript((Control)(object)this, ((object)this).GetType(), "DirtyFlag", "\r\n   WPDP_" + ((Control)(object)this).ClientID + ".IsStrategicImpactPart =  function ()\r\n   {\r\n       return true;\r\n   }\r\n\r\n      WPDP_" + ((Control)(object)this).ClientID + ".IsDirty = false;\r\n         ");
	}

	private string GetCallackScript()
	{
		return "var xmlData = SaveStrategicImpactData(ctx);\r\n                  if(xmlData != null)\r\n                  {\r\n                     " + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "xmlData", "StrategicImpact_SaveCompleted", "ctx", "StrategicImpact_SaveError", useAsync: false) + ";\r\n                  }";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void RepeaterSI_ItemBound(object source, RepeaterItemEventArgs e)
	{
		Literal literal = (Literal)e.Item.FindControl("idDriverName");
		Literal literal2 = (Literal)e.Item.FindControl("idDriverDescription");
		PlaceHolder placeHolder = (PlaceHolder)e.Item.FindControl("placeHolderImpacts");
		PlaceHolder placeHolder2 = (PlaceHolder)e.Item.FindControl("idAsteriskPlaceHolder");
		ProjectImpactDataSet.DriversRow driversRow = (ProjectImpactDataSet.DriversRow)((DataRowView)e.Item.DataItem).Row;
		Label label = new Label();
		string text = driversRow.DRIVER_UID.ToString().ToUpperInvariant();
		label.ID = "id_" + text;
		htLabelControls.Add(text, label);
		placeHolder2.Controls.Add(label);
		literal.Text = SPHttpUtility.HtmlEncode(driversRow.DRIVER_NAME);
		literal2.Text = (driversRow.IsDRIVER_DESCRIPTIONNull() ? string.Empty : HttpUtility.HtmlEncode(driversRow.DRIVER_DESCRIPTION));
		literal2.Text = string.Format(CultureInfo.InvariantCulture, "<span style='white-space:normal'>{0}</span>", new object[1] { literal2.Text });
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 0;
		htmlTable.CellSpacing = 0;
		htmlTable.Border = 0;
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		RadioButton radioButton = new RadioButton();
		radioButton.GroupName = "idRadioDriverImpact_" + text;
		radioButton.Attributes.Add("onclick", "RateIt('" + text + "','" + Guid.Empty.ToString() + "');");
		radioButton.Checked = !Guid.Empty.Equals(projUid);
		radioButton.Enabled = false;
		htmlTableCell.Controls.Add(radioButton);
		htmlTableRow.Controls.Add(htmlTableCell);
		htmlTableCell = new HtmlTableCell();
		htmlTableCell.Style.Add(HtmlTextWriterStyle.VerticalAlign, "middle");
		Label label2 = new Label();
		label2.Text = PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_SI_NO_RATING_LABEL");
		htmlTableCell.Controls.Add(label2);
		htmlTableRow.Controls.Add(htmlTableCell);
		htmlTable.Controls.Add(htmlTableRow);
		foreach (ProjectImpactDataSet.LookupTableValuesRow lookupTableValue in pids.LookupTableValues)
		{
			htmlTableRow = new HtmlTableRow();
			htmlTableCell = new HtmlTableCell();
			htmlTableCell.Style.Add(HtmlTextWriterStyle.VerticalAlign, "top");
			radioButton = new RadioButton();
			radioButton.GroupName = "idRadioDriverImpact_" + text;
			radioButton.Attributes.Add("onclick", "RateIt('" + text + "','" + lookupTableValue.LT_STRUCT_UID.ToString().ToUpperInvariant() + "');");
			radioButton.Enabled = false;
			if (!Guid.Empty.Equals(projUid) && IsImpactValueSelected(driversRow.DRIVER_UID, lookupTableValue.LT_STRUCT_UID))
			{
				radioButton.Checked = true;
			}
			htmlTableCell.Controls.Add(radioButton);
			htmlTableRow.Controls.Add(htmlTableCell);
			htmlTableCell = new HtmlTableCell();
			htmlTableCell.Style.Add(HtmlTextWriterStyle.VerticalAlign, "top");
			htmlTableCell.Style.Add(HtmlTextWriterStyle.PaddingTop, "3px");
			string text2 = FindImpactDescription(driversRow.DRIVER_UID, lookupTableValue.LT_STRUCT_UID);
			label2 = new Label();
			label2.Text = SPHttpUtility.HtmlEncode(lookupTableValue.LT_VALUE_TEXT) + string.Format(CultureInfo.CurrentCulture, "{0} ", new object[1] { string.IsNullOrEmpty(text2) ? string.Empty : PJUtility.GetLocalizedString("WEBPARTS_STRATEGICIMPACTPART_IMPACT_LABEL_SEPARATOR") });
			htmlTableCell.Controls.Add(label2);
			Label label3 = new Label();
			label3.Text = SPHttpUtility.HtmlEncode(text2);
			htmlTableCell.Controls.Add(label3);
			htmlTableRow.Controls.Add(htmlTableCell);
			htmlTable.Controls.Add(htmlTableRow);
		}
		placeHolder.Controls.Add(htmlTable);
	}

	private bool IsImpactValueSelected(Guid driverUid, Guid ltStructUid)
	{
		ProjectImpactDataSet.ProjectImpactValuesRow projectImpactValuesRow = pids.ProjectImpactValues.FindByPROJ_UIDDRIVER_UID(projUid, driverUid);
		if (projectImpactValuesRow != null && projectImpactValuesRow.LT_STRUCT_UID.Equals(ltStructUid))
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private string FindImpactDescription(Guid driverUid, Guid ltStructUid)
	{
		foreach (ProjectImpactDataSet.ImpactStatementsRow impactStatement in pids.ImpactStatements)
		{
			if (impactStatement.DRIVER_UID.Equals(driverUid) && impactStatement.LT_STRUCT_UID.Equals(ltStructUid))
			{
				return impactStatement.DESCRIPTION;
			}
		}
		return string.Empty;
	}

	string ICallbackEventHandler.GetCallbackResult()
	{
		if (exc != null)
		{
			if (exc is SoapException)
			{
				PSErrorInfo[] allErrors = new PSClientError(exc as SoapException).GetAllErrors();
				if (allErrors != null && allErrors.Length > 0)
				{
					if (allErrors[0].ErrId == PSErrorID.CustomFieldInvalidID || allErrors[0].ErrId == PSErrorID.CustomFieldCodeValueDoesNotMatchLookupTable)
					{
						return "e" + PJUtility.GetLocalizedString("PDP_CF_INVALID_CUSTOMFIELDID");
					}
					if (allErrors[0].ErrId == PSErrorID.GeneralSecurityAccessDenied)
					{
						return "e" + PJUtility.GetLocalizedString("PDP_ERROR_CANNOT_SAVE_MSG");
					}
					if (allErrors[0].ErrId == PSErrorID.CICOCheckedOutToOtherUser)
					{
						return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTCHECKEDOUTTOOTHERUSER");
					}
					if (allErrors[0].ErrId == PSErrorID.CICOCheckedOutInOtherSession)
					{
						return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOCHECKEDOUTINOTHERSESSION");
					}
					if (allErrors[0].ErrId == PSErrorID.ProjectInvalidOwner)
					{
						return "e" + PJUtility.GetLocalizedString("PDP_CF_ERROR_INVALID_OWNER");
					}
					if (allErrors[0].ErrId == PSErrorID.CICONotCheckedOut)
					{
						return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNOTCHECKEDOUTTOUSER");
					}
					if (allErrors[0].ErrId == PSErrorID.ProjectHasWriteLock)
					{
						return "e" + PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASWRITELOCK");
					}
					if (allErrors[0].ErrId == PSErrorID.GeneralActionCanceledByEventHandler)
					{
						string text = string.Empty;
						if (allErrors[0].ErrorAttributes != null && allErrors[0].ErrorAttributes.Length > 0 && !string.IsNullOrEmpty(allErrors[0].ErrorAttributes[0]))
						{
							text = text + "<br /><br />" + allErrors[0].ErrorAttributes[0];
						}
						return "e" + PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_CANCEL_ERROR") + text;
					}
				}
			}
			if (exc is SPException)
			{
				Exception ex = exc;
				SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
				if (ex2.ErrorCode == -2130575251 || ex2.ErrorCode == -2130575252)
				{
					return "e" + exc.Message;
				}
			}
			throw exc;
		}
		if (result == null)
		{
			return "s";
		}
		return "s" + result.OuterXml;
	}

	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		//IL_0009: Expected O, but got Unknown
		try
		{
			SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(19931590u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, GeneralExceptionHandler.GetExceptionLoggingMessage((Exception)(object)ex2, "Canary token Validation failed in Strategic Impact part"));
			exc = (Exception)(object)ex2;
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		result = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(eventArgument)))
		{
			xmlDocument.Load(reader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("//INPUT");
		string innerText = xmlNode.InnerText;
		if (string.IsNullOrEmpty(innerText))
		{
			return;
		}
		string[] array = innerText.Split(',');
		ProjectImpactDataSet projectImpactDataSet = new ProjectImpactDataSet();
		for (int i = 0; i < array.Length; i += 2)
		{
			projectImpactDataSet.ProjectImpactValues.AddProjectImpactValuesRow(projUid, new Guid(array[i]), new Guid(array[i + 1]));
		}
		try
		{
			PjContext.PSI.PWAWebService.ProjectQueueUpdateProjectImpactsForPWA(PSUtility.NewSequentialUid(), ProjectDetailPages.PDP_SESSION_GUID, projectImpactDataSet, ((IPWAPDPPart)this).PDPUid, ((WebPart)this).StorageKey);
			XmlElement xmlElement = result.CreateElement("DS");
			xmlElement.InnerXml = "todo change this";
		}
		catch (SoapException ex3)
		{
			exc = ex3;
		}
	}
}
