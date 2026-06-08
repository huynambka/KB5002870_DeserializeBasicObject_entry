using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002296 RID: 8854
	[ParseChildren(ChildrenAsProperties = false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FeatureMenuTemplate : MenuTemplate
	{
		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06015BD7 RID: 89047 RVA: 0x00853B50 File Offset: 0x00851D50
		// (remove) Token: 0x06015BD8 RID: 89048 RVA: 0x00853B88 File Offset: 0x00851D88
		public event EventHandler<AddMenuItemEventArgs> AddMenuItem;

		// Token: 0x06015BD9 RID: 89049 RVA: 0x00853BBD File Offset: 0x00851DBD
		protected virtual void OnAddMenuItem(AddMenuItemEventArgs e)
		{
			if (this.AddMenuItem != null)
			{
				this.AddMenuItem(this, e);
			}
		}

		// Token: 0x17006757 RID: 26455
		// (get) Token: 0x06015BDA RID: 89050 RVA: 0x00853BD4 File Offset: 0x00851DD4
		// (set) Token: 0x06015BDB RID: 89051 RVA: 0x00853BDC File Offset: 0x00851DDC
		public string Location
		{
			get
			{
				return this.m_location;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_location = value;
				this.ViewState["Location"] = value;
			}
		}

		// Token: 0x17006758 RID: 26456
		// (get) Token: 0x06015BDC RID: 89052 RVA: 0x00853C00 File Offset: 0x00851E00
		// (set) Token: 0x06015BDD RID: 89053 RVA: 0x00853C08 File Offset: 0x00851E08
		public string GroupId
		{
			get
			{
				return this.m_groupId;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_groupId = value;
				this.ViewState["GroupId"] = value;
			}
		}

		// Token: 0x17006759 RID: 26457
		// (get) Token: 0x06015BDE RID: 89054 RVA: 0x00853C2C File Offset: 0x00851E2C
		// (set) Token: 0x06015BDF RID: 89055 RVA: 0x00853C34 File Offset: 0x00851E34
		public string ListTemplateId
		{
			get
			{
				return this.m_listTemplateId;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_listTemplateId = value;
				this.ViewState["ListTemplateId"] = value;
			}
		}

		// Token: 0x1700675A RID: 26458
		// (get) Token: 0x06015BE0 RID: 89056 RVA: 0x00853C58 File Offset: 0x00851E58
		internal SPContext RenderContext
		{
			get
			{
				if (this.m_renderContext == null)
				{
					TemplateBasedControl parentTemplateBasedControl = TemplateBasedControl.GetParentTemplateBasedControl(this);
					if (parentTemplateBasedControl != null)
					{
						this.m_renderContext = parentTemplateBasedControl.RenderContext;
					}
					else
					{
						this.m_renderContext = SPContext.Current;
					}
				}
				return this.m_renderContext;
			}
		}

		// Token: 0x1700675B RID: 26459
		// (get) Token: 0x06015BE1 RID: 89057 RVA: 0x00853C96 File Offset: 0x00851E96
		// (set) Token: 0x06015BE2 RID: 89058 RVA: 0x00853C9E File Offset: 0x00851E9E
		public string FeatureScope
		{
			get
			{
				return this.m_featureScope;
			}
			set
			{
				this.m_featureScope = value;
				this.ViewState["FeatureScope"] = value;
			}
		}

		// Token: 0x06015BE3 RID: 89059 RVA: 0x00853CB8 File Offset: 0x00851EB8
		internal static bool ActionMatchesList(SPCustomActionElement action, SPList list, string listTemplateId)
		{
			bool flag = action.RegistrationType == null || action.RegistrationId == null || string.IsNullOrEmpty(listTemplateId) || (SPUtility.StsCompareStrings(action.RegistrationType, "List") && SPUtility.StsCompareStrings(action.RegistrationId, listTemplateId));
			if (!flag && action.RegistrationType != null && action.RegistrationId != null && list != null && list.HasListScopedUserCustomActions && SPUtility.StsCompareStrings(action.RegistrationType, "List") && SPUtility.StsCompareStrings(action.RegistrationId, list.InternalName))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06015BE4 RID: 89060 RVA: 0x00853D48 File Offset: 0x00851F48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadViewState(object savedState)
		{
			base.LoadViewState(savedState);
			this.m_location = this.ViewState["Location"] as string;
			if (this.m_location == null)
			{
				this.m_location = string.Empty;
			}
			this.m_groupId = this.ViewState["GroupId"] as string;
			if (this.m_groupId == null)
			{
				this.m_groupId = string.Empty;
			}
			this.m_listTemplateId = this.ViewState["ListTemplateId"] as string;
			if (this.m_listTemplateId == null)
			{
				this.m_listTemplateId = string.Empty;
			}
			this.m_featureScope = this.ViewState["FeatureScope"] as string;
		}

		// Token: 0x06015BE5 RID: 89061 RVA: 0x00853E04 File Offset: 0x00852004
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (string.IsNullOrEmpty(this.Location) || string.IsNullOrEmpty(this.GroupId))
			{
				return;
			}
			SPWeb web = this.RenderContext.Web;
			SPList list = this.RenderContext.List;
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPCustomActionElement> customMenuItemActions = availableProvider.GetCustomMenuItemActions(web, list, this.Location);
			if (web.UIVersion > 3 && (this.GroupId == "NewMenu" || this.GroupId == "UploadMenu" || this.GroupId == "ActionsMenu" || this.GroupId == "SettingsMenu"))
			{
				List<SPCustomActionElement> customMenuItemActions2 = availableProvider.GetCustomMenuItemActions(web, list, "CommandUI.Ribbon.Custom");
				foreach (SPCustomActionElement spcustomActionElement in customMenuItemActions2)
				{
					customMenuItemActions.Add(spcustomActionElement);
				}
			}
			if (customMenuItemActions.Count > 0)
			{
				foreach (SPCustomActionElement spcustomActionElement2 in customMenuItemActions)
				{
					if ((!(spcustomActionElement2.Location == "CommandUI.Ribbon.Custom") || string.IsNullOrEmpty(spcustomActionElement2.GroupId)) && (!(spcustomActionElement2.Location != "CommandUI.Ribbon.Custom") || !(spcustomActionElement2.GroupId != this.GroupId)))
					{
						bool flag = FeatureMenuTemplate.ActionMatchesList(spcustomActionElement2, list, this.ListTemplateId);
						if (flag)
						{
							bool flag2 = spcustomActionElement2.ControlSrc != null || spcustomActionElement2.ControlAssembly != null || spcustomActionElement2.ControlClass != null;
							if (flag2)
							{
								Control control = null;
								try
								{
									control = spcustomActionElement2.BuildCustomControl(this.Page);
								}
								catch (Exception ex)
								{
									string @string = SPResource.GetString("FailedToCreateCustomControlForMenu", new object[]
									{
										spcustomActionElement2.Id,
										spcustomActionElement2.FeatureDefinition.DisplayName,
										spcustomActionElement2.FeatureDefinition.Id,
										spcustomActionElement2.ControlSrc,
										spcustomActionElement2.ControlAssembly,
										spcustomActionElement2.ControlClass,
										ex.ToString()
									});
									ULS.SendTraceTag(943224624U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "{0}", new object[] { @string });
								}
								if (control != null)
								{
									this.Controls.Add(control);
								}
							}
							else
							{
								if (spcustomActionElement2.Location != "CommandUI.Ribbon.Custom")
								{
									MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
									menuItemTemplate.Description = spcustomActionElement2.Description;
									menuItemTemplate.ClientOnClickNavigateUrl = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(spcustomActionElement2.UrlAction, web, list, null, false);
									menuItemTemplate.Text = spcustomActionElement2.Title;
									menuItemTemplate.Sequence = spcustomActionElement2.Sequence;
									menuItemTemplate.MenuGroupId = spcustomActionElement2.MenuGroupId;
									menuItemTemplate.ImageUrl = spcustomActionElement2.ServerRelativeImageUrl;
									this.OnAddMenuItem(new AddMenuItemEventArgs(menuItemTemplate));
									if (menuItemTemplate.Visible)
									{
										this.Controls.Add(menuItemTemplate);
									}
								}
								if (spcustomActionElement2.Location != "Microsoft.SharePoint.StandardMenu" || spcustomActionElement2.GroupId != "ViewSelectorMenu")
								{
									this.AddCustomActionToRibbon(web, list, spcustomActionElement2);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06015BE6 RID: 89062 RVA: 0x008541AC File Offset: 0x008523AC
		private void AddCustomActionToRibbon(SPWeb web, SPList list, SPCustomActionElement customAction)
		{
			if (ToolBarMenuButton.GetParentViewToolBar(this) == null)
			{
				return;
			}
			WebPart parentWebPart = ToolBarMenuButton.GetParentWebPart(this);
			customAction.RegisterWithRibbon(web, list, null, this.RenderContext, parentWebPart, this.Page, PAGETYPE.PAGE_VIEW);
		}

		// Token: 0x0400DFFD RID: 57341
		private const string c_CommandUIRibbonCustom = "CommandUI.Ribbon.Custom";

		// Token: 0x0400DFFF RID: 57343
		private string m_location = string.Empty;

		// Token: 0x0400E000 RID: 57344
		private string m_groupId = string.Empty;

		// Token: 0x0400E001 RID: 57345
		private string m_listTemplateId = string.Empty;

		// Token: 0x0400E002 RID: 57346
		private SPContext m_renderContext;

		// Token: 0x0400E003 RID: 57347
		private string m_featureScope;
	}
}
