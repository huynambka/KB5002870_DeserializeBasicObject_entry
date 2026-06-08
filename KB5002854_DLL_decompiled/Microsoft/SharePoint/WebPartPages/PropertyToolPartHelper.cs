using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class PropertyToolPartHelper : PropertyEditorPartHelper
{
	private const string ModeTrackHiddenField = "PropertyMode";

	internal const string MaintainValueHiddenField = "MSOWebPartPage_MaintainPropSheetValues";

	private const string DisableEditorsOnClient = "MSOWebPartPage_PropSheetDisableEditors";

	private const string PersonalizationMode = "personal";

	private const string CustomizationMode = "customize";

	private bool _shouldUpdateUI;

	private ToolPart _helpedPart;

	private bool _syncChangesCalled;

	public PropertyToolPartHelper(ToolPart helpedPart)
	{
		_helpedPart = helpedPart;
		_shouldUpdateUI = true;
	}

	private bool ModeChanged(bool inCustomizationMode, bool inPersonalizationMode)
	{
		string value = SPRequestParameterUtility.GetValue<string>(_helpedPart.Page.Request, "PropertyMode", SPRequestParameterSource.Form);
		if ((inPersonalizationMode && value == "customize") || (inCustomizationMode && value == "personal"))
		{
			return true;
		}
		return false;
	}

	protected override void HandlePropertyToControlException()
	{
		_helpedPart.ParentToolPane.ErrorText = WebPartPageResource.GetString("PropertyGetError");
		_helpedPart.ParentToolPane.OK.Enabled = false;
		_helpedPart.ParentToolPane.Apply.Enabled = false;
	}

	internal override void SyncChanges()
	{
		_syncChangesCalled = true;
		base.SyncChanges();
	}

	internal override bool ApplyChanges()
	{
		_shouldUpdateUI = false;
		bool flag = base.ApplyChanges();
		if (flag)
		{
			SyncChanges();
		}
		return flag;
	}

	public void PreRender(bool inCustomizationMode, bool inPersonalizationMode)
	{
		if (_shouldUpdateUI)
		{
			base.SyncChanges();
		}
		if (_shouldUpdateUI || ModeChanged(inCustomizationMode, inPersonalizationMode))
		{
			foreach (Control control in _helpedPart.Controls)
			{
				if (control is TPPanel)
				{
					TPPanel tPPanel = (TPPanel)control;
					tPPanel.Expanded = tPPanel.ExpandedByDefault;
				}
			}
		}
		string valueToEncode = (inPersonalizationMode ? "personal" : "customize");
		SPPageContentManager.RegisterHiddenField(_helpedPart.Page, "PropertyMode", SPHttpUtility.NoEncode(valueToEncode));
		SPPageContentManager.RegisterHiddenField(_helpedPart.Page, "MSOWebPartPage_MaintainPropSheetValues", "true");
		if (!Utility.BrowserIsNetscape(_helpedPart.Page.Request.Browser))
		{
			return;
		}
		ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
		ScriptBuilder.ScriptFunction scriptFunction = null;
		if (_helpedPart is WebPartToolPart)
		{
			scriptFunction = scriptBuilder.AddFunction("MSOWebPartPage_PropSheetDisableEditorsWP");
		}
		else if (_helpedPart is CustomPropertyToolPart)
		{
			scriptFunction = scriptBuilder.AddFunction("MSOWebPartPage_PropSheetDisableEditorsCP");
		}
		foreach (PropertyGridTable table in base.TableList)
		{
			foreach (PropertySheetRow row in table.Rows)
			{
				if (row != null && row.Editor != null && !row.Editor.Enabled)
				{
					scriptFunction.AddStatement("document.getElementById('" + row.Editor.ClientID + "').disabled = 'true';");
				}
			}
		}
		if (_helpedPart is WebPartToolPart)
		{
			SPPageContentManager.RegisterStartupScript(_helpedPart.Page, typeof(PropertyToolPartHelper), "WPDisableEditorOnClient", scriptBuilder.ScriptText);
			SPPageContentManager.RegisterStartupScript(_helpedPart.Page, typeof(PropertyToolPartHelper), "WPStartupScript", SPHttpUtility.XhtmlScriptBlock(string.Empty, "window.addEventListener(\"load\", MSOWebPartPage_PropSheetDisableEditorsWP, false );", string.Empty));
		}
		else if (_helpedPart is CustomPropertyToolPart)
		{
			SPPageContentManager.RegisterStartupScript(_helpedPart.Page, typeof(PropertyToolPartHelper), "CPDisableEditorOnClient", scriptBuilder.ScriptText);
			SPPageContentManager.RegisterStartupScript(_helpedPart.Page, typeof(PropertyToolPartHelper), "CPStartupScript", SPHttpUtility.XhtmlScriptBlock(string.Empty, "window.addEventListener(\"load\", MSOWebPartPage_PropSheetDisableEditorsCP, false);", string.Empty));
		}
	}

	public void CreateChildControls()
	{
		SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(_helpedPart.Page) as SPWebPartManager;
		Guid guid = Guid.Empty;
		if (sPWebPartManager.RestorePartDefaults)
		{
			guid = new Guid(sPWebPartManager.RestorePartDefaultsPartID);
		}
		if (SPRequestParameterUtility.GetValue<string>(_helpedPart.Page.Request, "MSOWebPartPage_MaintainPropSheetValues", SPRequestParameterSource.Form) == "true" && WSSProps.GetStorageKey(_helpedPart.ParentToolPane.SelectedAspWebPart, sPWebPartManager.AttachedProperties) == sPWebPartManager.OldSelectedStorageKey && !sPWebPartManager.RestorePageDefaults && !_syncChangesCalled && (!sPWebPartManager.RestorePartDefaults || guid != WSSProps.GetStorageKey(_helpedPart.ParentToolPane.SelectedAspWebPart, sPWebPartManager.AttachedProperties)))
		{
			_shouldUpdateUI = false;
		}
	}
}
