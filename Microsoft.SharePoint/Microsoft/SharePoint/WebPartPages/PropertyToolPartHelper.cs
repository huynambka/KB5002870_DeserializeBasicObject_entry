using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EB5 RID: 11957
	internal class PropertyToolPartHelper : PropertyEditorPartHelper
	{
		// Token: 0x0601CEAC RID: 118444 RVA: 0x009E2E49 File Offset: 0x009E1049
		public PropertyToolPartHelper(ToolPart helpedPart)
		{
			this._helpedPart = helpedPart;
			this._shouldUpdateUI = true;
		}

		// Token: 0x0601CEAD RID: 118445 RVA: 0x009E2E60 File Offset: 0x009E1060
		private bool ModeChanged(bool inCustomizationMode, bool inPersonalizationMode)
		{
			string value = SPRequestParameterUtility.GetValue<string>(this._helpedPart.Page.Request, "PropertyMode", SPRequestParameterSource.Form);
			return (inPersonalizationMode && value == "customize") || (inCustomizationMode && value == "personal");
		}

		// Token: 0x0601CEAE RID: 118446 RVA: 0x009E2EAC File Offset: 0x009E10AC
		protected override void HandlePropertyToControlException()
		{
			this._helpedPart.ParentToolPane.ErrorText = WebPartPageResource.GetString("PropertyGetError");
			this._helpedPart.ParentToolPane.OK.Enabled = false;
			this._helpedPart.ParentToolPane.Apply.Enabled = false;
		}

		// Token: 0x0601CEAF RID: 118447 RVA: 0x009E2EFF File Offset: 0x009E10FF
		internal override void SyncChanges()
		{
			this._syncChangesCalled = true;
			base.SyncChanges();
		}

		// Token: 0x0601CEB0 RID: 118448 RVA: 0x009E2F10 File Offset: 0x009E1110
		internal override bool ApplyChanges()
		{
			this._shouldUpdateUI = false;
			bool flag = base.ApplyChanges();
			if (flag)
			{
				this.SyncChanges();
			}
			return flag;
		}

		// Token: 0x0601CEB1 RID: 118449 RVA: 0x009E2F38 File Offset: 0x009E1138
		public void PreRender(bool inCustomizationMode, bool inPersonalizationMode)
		{
			if (this._shouldUpdateUI)
			{
				base.SyncChanges();
			}
			if (this._shouldUpdateUI || this.ModeChanged(inCustomizationMode, inPersonalizationMode))
			{
				foreach (object obj in this._helpedPart.Controls)
				{
					Control control = (Control)obj;
					if (control is TPPanel)
					{
						TPPanel tppanel = (TPPanel)control;
						tppanel.Expanded = tppanel.ExpandedByDefault;
					}
				}
			}
			string text = (inPersonalizationMode ? "personal" : "customize");
			SPPageContentManager.RegisterHiddenField(this._helpedPart.Page, "PropertyMode", SPHttpUtility.NoEncode(text));
			SPPageContentManager.RegisterHiddenField(this._helpedPart.Page, "MSOWebPartPage_MaintainPropSheetValues", "true");
			if (Utility.BrowserIsNetscape(this._helpedPart.Page.Request.Browser))
			{
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				ScriptBuilder.ScriptFunction scriptFunction = null;
				if (this._helpedPart is WebPartToolPart)
				{
					scriptFunction = scriptBuilder.AddFunction("MSOWebPartPage_PropSheetDisableEditorsWP");
				}
				else if (this._helpedPart is CustomPropertyToolPart)
				{
					scriptFunction = scriptBuilder.AddFunction("MSOWebPartPage_PropSheetDisableEditorsCP");
				}
				foreach (PropertyGridTable propertyGridTable in base.TableList)
				{
					foreach (object obj2 in propertyGridTable.Rows)
					{
						PropertySheetRow propertySheetRow = (PropertySheetRow)obj2;
						if (propertySheetRow != null && propertySheetRow.Editor != null && !propertySheetRow.Editor.Enabled)
						{
							scriptFunction.AddStatement("document.getElementById('" + propertySheetRow.Editor.ClientID + "').disabled = 'true';");
						}
					}
				}
				if (this._helpedPart is WebPartToolPart)
				{
					SPPageContentManager.RegisterStartupScript(this._helpedPart.Page, typeof(PropertyToolPartHelper), "WPDisableEditorOnClient", scriptBuilder.ScriptText);
					SPPageContentManager.RegisterStartupScript(this._helpedPart.Page, typeof(PropertyToolPartHelper), "WPStartupScript", SPHttpUtility.XhtmlScriptBlock(string.Empty, "window.addEventListener(\"load\", MSOWebPartPage_PropSheetDisableEditorsWP, false );", string.Empty));
					return;
				}
				if (this._helpedPart is CustomPropertyToolPart)
				{
					SPPageContentManager.RegisterStartupScript(this._helpedPart.Page, typeof(PropertyToolPartHelper), "CPDisableEditorOnClient", scriptBuilder.ScriptText);
					SPPageContentManager.RegisterStartupScript(this._helpedPart.Page, typeof(PropertyToolPartHelper), "CPStartupScript", SPHttpUtility.XhtmlScriptBlock(string.Empty, "window.addEventListener(\"load\", MSOWebPartPage_PropSheetDisableEditorsCP, false);", string.Empty));
				}
			}
		}

		// Token: 0x0601CEB2 RID: 118450 RVA: 0x009E320C File Offset: 0x009E140C
		public void CreateChildControls()
		{
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this._helpedPart.Page) as SPWebPartManager;
			Guid empty = Guid.Empty;
			if (spwebPartManager.RestorePartDefaults)
			{
				empty = new Guid(spwebPartManager.RestorePartDefaultsPartID);
			}
			if (SPRequestParameterUtility.GetValue<string>(this._helpedPart.Page.Request, "MSOWebPartPage_MaintainPropSheetValues", SPRequestParameterSource.Form) == "true" && WSSProps.GetStorageKey(this._helpedPart.ParentToolPane.SelectedAspWebPart, spwebPartManager.AttachedProperties) == spwebPartManager.OldSelectedStorageKey && !spwebPartManager.RestorePageDefaults && !this._syncChangesCalled && (!spwebPartManager.RestorePartDefaults || empty != WSSProps.GetStorageKey(this._helpedPart.ParentToolPane.SelectedAspWebPart, spwebPartManager.AttachedProperties)))
			{
				this._shouldUpdateUI = false;
			}
		}

		// Token: 0x0401812C RID: 98604
		private const string ModeTrackHiddenField = "PropertyMode";

		// Token: 0x0401812D RID: 98605
		internal const string MaintainValueHiddenField = "MSOWebPartPage_MaintainPropSheetValues";

		// Token: 0x0401812E RID: 98606
		private const string DisableEditorsOnClient = "MSOWebPartPage_PropSheetDisableEditors";

		// Token: 0x0401812F RID: 98607
		private const string PersonalizationMode = "personal";

		// Token: 0x04018130 RID: 98608
		private const string CustomizationMode = "customize";

		// Token: 0x04018131 RID: 98609
		private bool _shouldUpdateUI;

		// Token: 0x04018132 RID: 98610
		private ToolPart _helpedPart;

		// Token: 0x04018133 RID: 98611
		private bool _syncChangesCalled;
	}
}
