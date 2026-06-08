using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EB2 RID: 11954
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CustomPropertyToolPart : ToolPart, IPropertySheetPropertiesFilter
	{
		// Token: 0x0601CE88 RID: 118408 RVA: 0x009E16D5 File Offset: 0x009DF8D5
		public CustomPropertyToolPart()
		{
			this._helper = new PropertyToolPartHelper(this);
			base.PreRender += this.PropertySheetPreRender;
			base.Title = WebPartPageResource.GetString("Properties");
			this.ChromeType = PartChromeType.None;
		}

		// Token: 0x170095B1 RID: 38321
		// (get) Token: 0x0601CE89 RID: 118409 RVA: 0x009E1712 File Offset: 0x009DF912
		private WebPart TargetWebPart
		{
			get
			{
				if (this._targetWebPart == null)
				{
					if (base.ParentToolPane == null || base.ParentToolPane.SelectedAspWebPart == null)
					{
						throw new InvalidOperationException();
					}
					this._targetWebPart = base.ParentToolPane.SelectedAspWebPart;
				}
				return this._targetWebPart;
			}
		}

		// Token: 0x170095B2 RID: 38322
		// (get) Token: 0x0601CE8A RID: 118410 RVA: 0x009E1750 File Offset: 0x009DF950
		private bool ShowAllPropeties
		{
			get
			{
				if (this._showAllProperties == null)
				{
					SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
					if (spwebPartManager != null)
					{
						this._showAllProperties = new bool?(spwebPartManager.IsAllowedToScript(this.TargetWebPart));
					}
					else
					{
						this._showAllProperties = new bool?(true);
					}
				}
				return this._showAllProperties.Value;
			}
		}

		// Token: 0x0601CE8B RID: 118411 RVA: 0x009E17A9 File Offset: 0x009DF9A9
		public void Expand(int categoryIndex)
		{
			this._helper.Expand(categoryIndex);
		}

		// Token: 0x0601CE8C RID: 118412 RVA: 0x009E17B7 File Offset: 0x009DF9B7
		public void Expand(string categoryName)
		{
			this._helper.Expand(categoryName);
		}

		// Token: 0x0601CE8D RID: 118413 RVA: 0x009E17C5 File Offset: 0x009DF9C5
		public bool ShouldAddProperty(PropertyInfo pi)
		{
			return pi != null && ExtendedPropertyInfo.GetIsCustom(pi, this._targetWebPart.GetType());
		}

		// Token: 0x0601CE8E RID: 118414 RVA: 0x009E17E3 File Offset: 0x009DF9E3
		public bool ShouldMakeExtraChecks()
		{
			return true;
		}

		// Token: 0x0601CE8F RID: 118415 RVA: 0x009E17E6 File Offset: 0x009DF9E6
		protected override void OnInit(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnInit(e);
		}

		// Token: 0x0601CE90 RID: 118416 RVA: 0x009E17F5 File Offset: 0x009DF9F5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void ApplyChanges()
		{
			this._helper.ApplyChanges();
		}

		// Token: 0x0601CE91 RID: 118417 RVA: 0x009E1803 File Offset: 0x009DFA03
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void SyncChanges()
		{
			this._helper.SyncChanges();
		}

		// Token: 0x0601CE92 RID: 118418 RVA: 0x009E1810 File Offset: 0x009DFA10
		private void PropertySheetPreRender(object sender, EventArgs eventArgs)
		{
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			bool flag;
			bool flag2;
			if (spwebPartManager != null)
			{
				flag = spwebPartManager.CustomizationMode;
				flag2 = spwebPartManager.PersonalizationMode;
			}
			else
			{
				flag = false;
				flag2 = false;
			}
			this._helper.PreRender(flag, flag2);
		}

		// Token: 0x0601CE93 RID: 118419 RVA: 0x009E1850 File Offset: 0x009DFA50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this._helper.CreateChildControls();
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			bool flag = spwebPartManager != null && spwebPartManager.PersonalizationMode;
			this.m_propsCol = PropertySheetProperty.GetProperties(this.TargetWebPart, flag, this);
			if (this.ShowAllPropeties)
			{
				List<SPEditorPartProperty> list = new List<SPEditorPartProperty>();
				if (this.m_propsCol.Count != 0)
				{
					foreach (ExtendedPropertyInfo extendedPropertyInfo in this.m_propsCol.Values)
					{
						SPEditorPartProperty speditorPartProperty = PropertySheetProperty.CreatePropertySheetProperty(this.TargetWebPart, extendedPropertyInfo, true, null, null);
						speditorPartProperty.SyncChanges += this.OnSyncChanges;
						speditorPartProperty.ApplyChanges += this.OnApply;
						if (SPWebPartManager.CanUserScript(base.Web) || !speditorPartProperty.RequiresDesignerPermission)
						{
							list.Add(speditorPartProperty);
						}
					}
				}
				IWebPartToolPaneCustomProperties webPartToolPaneCustomProperties = this.TargetWebPart as IWebPartToolPaneCustomProperties;
				if (webPartToolPaneCustomProperties != null)
				{
					List<SPEditorPartProperty> toolPaneCustomProperties = webPartToolPaneCustomProperties.GetToolPaneCustomProperties(flag && this.TargetWebPart.IsShared);
					if (toolPaneCustomProperties != null)
					{
						foreach (SPEditorPartProperty speditorPartProperty2 in toolPaneCustomProperties)
						{
							if (SPWebPartManager.CanUserScript(base.Web) || !speditorPartProperty2.RequiresDesignerPermission)
							{
								list.Add(speditorPartProperty2);
							}
						}
					}
				}
				if (list.Count != 0)
				{
					this._helper.CreatePropertyGrid(list.ToArray(), this.Controls, this.TargetWebPart, base.Qualifier, this.m_propsCol);
				}
			}
			base.ChildControlsCreated = true;
		}

		// Token: 0x0601CE94 RID: 118420 RVA: 0x009E1A10 File Offset: 0x009DFC10
		private void OnSyncChanges(SPEditorPartProperty psp, SPEditorPartPropertySyncChangesEventArgs syncData)
		{
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			ExtendedPropertyInfo extendedPropertyInfo;
			if (spwebPartManager != null && this.m_propsCol.TryGetValue(psp.Name, out extendedPropertyInfo))
			{
				object propertyValue = PropertySheetProperty.GetPropertyValue(psp, spwebPartManager, this.TargetWebPart, extendedPropertyInfo);
				syncData.Value = propertyValue;
				syncData.Enabled = extendedPropertyInfo.CanWrite;
			}
		}

		// Token: 0x0601CE95 RID: 118421 RVA: 0x009E1A64 File Offset: 0x009DFC64
		private bool OnApply(SPEditorPartProperty psp, SPEditorPartPropertyApplyChangesEventArgs eventArgs)
		{
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			ExtendedPropertyInfo extendedPropertyInfo;
			if (spwebPartManager != null && this.m_propsCol.TryGetValue(psp.Name, out extendedPropertyInfo))
			{
				object value = eventArgs.Value;
				if (this.TargetWebPart is XsltListViewWebPart && extendedPropertyInfo.Name == "XmlDefinition")
				{
					string text = value as string;
					if (text != null && text != ((XsltListViewWebPart)this.TargetWebPart).XmlDefinition)
					{
						((XsltListViewWebPart)this.TargetWebPart).xmlDefinitionUpdated = true;
					}
				}
				PropertySheetProperty.SetPropertyValue(psp, spwebPartManager, this.TargetWebPart, extendedPropertyInfo, value);
			}
			return true;
		}

		// Token: 0x0401811F RID: 98591
		private WebPart _targetWebPart;

		// Token: 0x04018120 RID: 98592
		private bool? _showAllProperties;

		// Token: 0x04018121 RID: 98593
		private PropertyToolPartHelper _helper;

		// Token: 0x04018122 RID: 98594
		private Dictionary<string, ExtendedPropertyInfo> m_propsCol;
	}
}
