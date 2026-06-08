using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E69 RID: 11881
	[Designer(typeof(SPControlDesigner))]
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ListForm")]
	[SupportsAttributeMarkup(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ListFormWebPart : WebPart, IDesignTimeHtmlProvider, IDesignerEventAccessor, IListWebPart, IRelatedFormWebPart, IWebPartToolPaneCustomProperties
	{
		// Token: 0x170094EC RID: 38124
		// (get) Token: 0x0601CB3A RID: 117562 RVA: 0x009C9EC9 File Offset: 0x009C80C9
		// (set) Token: 0x0601CB39 RID: 117561 RVA: 0x009C9E54 File Offset: 0x009C8054
		[Browsable(false)]
		[DefaultValue("")]
		[WebPartStorage(Storage.Shared)]
		public string ListName
		{
			get
			{
				return Utility.GetMemberString(this.listName);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.listName = string.Empty;
					this.listId = Guid.Empty;
					return;
				}
				Guid empty = Guid.Empty;
				if (!SPUtility.TryParseGuid(value, out empty))
				{
					throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat", new object[0]));
				}
				this.listId = empty;
				this.listName = empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170094ED RID: 38125
		// (get) Token: 0x0601CB3B RID: 117563 RVA: 0x009C9ED8 File Offset: 0x009C80D8
		internal NameValueCollection ToolbarTrimmedRibbonIds
		{
			get
			{
				if (this.toolbarTrimmedRibbonIds == null)
				{
					this.toolbarTrimmedRibbonIds = new NameValueCollection();
					int num = FormToolBar.ribbonIdCmds.Length;
					for (int i = 0; i < num; i++)
					{
						this.toolbarTrimmedRibbonIds.Add(FormToolBar.ribbonIdCmds[i][0], FormToolBar.ribbonIdCmds[i][1]);
					}
				}
				return this.toolbarTrimmedRibbonIds;
			}
		}

		// Token: 0x170094EE RID: 38126
		// (get) Token: 0x0601CB3D RID: 117565 RVA: 0x009C9F4E File Offset: 0x009C814E
		// (set) Token: 0x0601CB3C RID: 117564 RVA: 0x009C9F2F File Offset: 0x009C812F
		[Resources("ShowToolbarWithRibbon", "", "ShowToolbarWithRibbon")]
		[ReadOnly(false)]
		[WebPartStorage(Storage.Shared)]
		[Browsable(true)]
		[DefaultValue(false)]
		public bool ShowToolbarWithRibbon
		{
			get
			{
				return this.ItemContext != null && !this.ItemContext.InSavePostBack && base.Web.UIVersion > 3 && this.showToolbarWithRibbon;
			}
			set
			{
				if (base.Web.UIVersion <= 3)
				{
					this.showToolbarWithRibbon = false;
					return;
				}
				this.showToolbarWithRibbon = value;
			}
		}

		// Token: 0x170094EF RID: 38127
		// (get) Token: 0x0601CB3F RID: 117567 RVA: 0x009C9FD0 File Offset: 0x009C81D0
		// (set) Token: 0x0601CB3E RID: 117566 RVA: 0x009C9F7C File Offset: 0x009C817C
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public Guid ListId
		{
			get
			{
				return this.listId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					this.listId = Guid.Empty;
					this.listName = string.Empty;
					return;
				}
				this.listId = value;
				this.listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170094F0 RID: 38128
		// (get) Token: 0x0601CB41 RID: 117569 RVA: 0x009C9FE1 File Offset: 0x009C81E1
		// (set) Token: 0x0601CB40 RID: 117568 RVA: 0x009C9FD8 File Offset: 0x009C81D8
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(PAGETYPE.PAGE_INVALID)]
		[Browsable(false)]
		[WebBrowsable(false)]
		public PAGETYPE PageType
		{
			get
			{
				return this.pageType;
			}
			set
			{
				this.pageType = value;
			}
		}

		// Token: 0x170094F1 RID: 38129
		// (get) Token: 0x0601CB43 RID: 117571 RVA: 0x009C9FF2 File Offset: 0x009C81F2
		// (set) Token: 0x0601CB42 RID: 117570 RVA: 0x009C9FE9 File Offset: 0x009C81E9
		[Browsable(false)]
		[Obsolete("Use IListWebPart.PageType instead")]
		public int FormType
		{
			get
			{
				return (int)((IListWebPart)this).PageType;
			}
			set
			{
				((IListWebPart)this).PageType = (PAGETYPE)value;
			}
		}

		// Token: 0x170094F2 RID: 38130
		// (get) Token: 0x0601CB44 RID: 117572 RVA: 0x009C9FFA File Offset: 0x009C81FA
		// (set) Token: 0x0601CB45 RID: 117573 RVA: 0x009CA007 File Offset: 0x009C8207
		[Browsable(false)]
		[Obsolete("Use IListWebPart.PageType instead")]
		[WebPartStorage(Storage.Shared)]
		public SPControlMode ControlMode
		{
			get
			{
				return ListFormWebPart.PageTypeToControlMode(this.pageType);
			}
			set
			{
				this.pageType = ListFormWebPart.ControlModeToPageType(value);
			}
		}

		// Token: 0x170094F3 RID: 38131
		// (get) Token: 0x0601CB47 RID: 117575 RVA: 0x009CA02C File Offset: 0x009C822C
		// (set) Token: 0x0601CB46 RID: 117574 RVA: 0x009CA015 File Offset: 0x009C8215
		[Obsolete("Use IListWebPart.ViewFlags instead")]
		[XmlElement("ViewFlag")]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public string ViewFlag
		{
			get
			{
				return ((int)((IListWebPart)this).ViewFlags).ToString(CultureInfo.InvariantCulture);
			}
			set
			{
				((IListWebPart)this).ViewFlags = (SPViewFlags)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170094F4 RID: 38132
		// (get) Token: 0x0601CB49 RID: 117577 RVA: 0x009CA056 File Offset: 0x009C8256
		// (set) Token: 0x0601CB48 RID: 117576 RVA: 0x009CA04D File Offset: 0x009C824D
		[WebBrowsable(false)]
		[Browsable(false)]
		[DefaultValue(SPViewFlags.None)]
		[WebPartStorage(Storage.Shared)]
		public SPViewFlags ViewFlags
		{
			get
			{
				return this.viewFlags;
			}
			set
			{
				this.viewFlags = value;
			}
		}

		// Token: 0x170094F5 RID: 38133
		// (get) Token: 0x0601CB4B RID: 117579 RVA: 0x009CA067 File Offset: 0x009C8267
		// (set) Token: 0x0601CB4A RID: 117578 RVA: 0x009CA05E File Offset: 0x009C825E
		[WebBrowsable(false)]
		[WebPartStorage(Storage.None)]
		[DefaultValue(0)]
		[Browsable(false)]
		public int ViewId
		{
			get
			{
				return this.viewId;
			}
			set
			{
				this.viewId = value;
			}
		}

		// Token: 0x170094F6 RID: 38134
		// (get) Token: 0x0601CB4D RID: 117581 RVA: 0x009CA07D File Offset: 0x009C827D
		// (set) Token: 0x0601CB4C RID: 117580 RVA: 0x009CA06F File Offset: 0x009C826F
		[DefaultValue("")]
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public string ListTitle
		{
			get
			{
				return Utility.GetMemberString(this.listTitle);
			}
			set
			{
				Utility.SetMemberString(ref this.listTitle, value);
			}
		}

		// Token: 0x170094F7 RID: 38135
		// (get) Token: 0x0601CB4F RID: 117583 RVA: 0x009CA093 File Offset: 0x009C8293
		// (set) Token: 0x0601CB4E RID: 117582 RVA: 0x009CA08A File Offset: 0x009C828A
		[DefaultValue(false)]
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public bool HideIfNoPermissions
		{
			get
			{
				return this.hideIfNoPermissions;
			}
			set
			{
				this.hideIfNoPermissions = value;
			}
		}

		// Token: 0x170094F8 RID: 38136
		// (get) Token: 0x0601CB50 RID: 117584 RVA: 0x009CA09B File Offset: 0x009C829B
		// (set) Token: 0x0601CB51 RID: 117585 RVA: 0x009CA0A3 File Offset: 0x009C82A3
		[DefaultValue(-1)]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public int ListItemId
		{
			get
			{
				return this.listItemId;
			}
			set
			{
				this.listItemId = value;
			}
		}

		// Token: 0x170094F9 RID: 38137
		// (get) Token: 0x0601CB52 RID: 117586 RVA: 0x009CA0AC File Offset: 0x009C82AC
		// (set) Token: 0x0601CB53 RID: 117587 RVA: 0x009CA1BA File Offset: 0x009C83BA
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public SPContext ItemContext
		{
			get
			{
				if (this.itemContext == null && this.Context != null)
				{
					if (string.IsNullOrEmpty(this.ListName) && !string.IsNullOrEmpty(this.ListTitle))
					{
						SPList splist = base.Web.Lists[this.ListTitle];
						if (splist == null)
						{
							throw new SPException(SPResource.GetString("ListWithTitleDoesNotExist", new object[] { this.ListTitle }));
						}
						this.ListName = splist.InternalName;
					}
					if (string.IsNullOrEmpty(this.ListName))
					{
						return null;
					}
					this.itemContext = SPContext.GetContext(this.Context, this.ListItemId, new Guid(this.ListName), base.Web);
					this.itemContext.FormContext.FormMode = ListFormWebPart.PageTypeToControlMode(this.pageType);
					this.itemContext.FormContext.DisableInitialFocus = this.DisableInitialFocus;
					this.itemContext.FormContext.SetFormMode(ListFormWebPart.PageTypeToControlMode(this.pageType), true);
				}
				return this.itemContext;
			}
			set
			{
				this.itemContext = value;
			}
		}

		// Token: 0x170094FA RID: 38138
		// (get) Token: 0x0601CB54 RID: 117588 RVA: 0x009CA1C3 File Offset: 0x009C83C3
		// (set) Token: 0x0601CB55 RID: 117589 RVA: 0x009CA1CB File Offset: 0x009C83CB
		[DefaultValue(false)]
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		public bool DisableInitialFocus
		{
			get
			{
				return this.disableInitialFocus;
			}
			set
			{
				this.disableInitialFocus = value;
			}
		}

		// Token: 0x170094FB RID: 38139
		// (get) Token: 0x0601CB56 RID: 117590 RVA: 0x009CA1D4 File Offset: 0x009C83D4
		// (set) Token: 0x0601CB57 RID: 117591 RVA: 0x009CA2E4 File Offset: 0x009C84E4
		[Resources("TemplateName", "Miscellaneous", "TemplateName")]
		[WebPartStorage(Storage.Shared)]
		[Browsable(true)]
		public string TemplateName
		{
			get
			{
				if (this.templateName == null)
				{
					this.EnsureListAndForm();
					if (this.ItemContext != null)
					{
						SPContentType contentType = this.ItemContext.ContentType;
						if (contentType != null)
						{
							switch (this.pageType)
							{
							case PAGETYPE.PAGE_DISPLAYFORM:
								this.templateName = contentType.DisplayFormTemplateName;
								break;
							case PAGETYPE.PAGE_EDITFORM:
								this.templateName = contentType.EditFormTemplateName;
								break;
							case PAGETYPE.PAGE_NEWFORM:
								this.templateName = contentType.NewFormTemplateName;
								break;
							}
							if (!SPKillSwitch.IsActivated(ListFormWebPart.DipMinimizedKillSwitchId, "03/24/2017", "InfoPath_DipReplacement") && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized") && this.templateName != null)
							{
								this.templateName = "DocumentLibraryFormMin";
							}
							if (this.templateName != null && this.templateName.Length > 0)
							{
								return this.templateName;
							}
						}
					}
					if (this.form != null)
					{
						this.templateName = this.form.TemplateName;
					}
					else
					{
						this.templateName = "ListForm";
					}
				}
				return this.templateName;
			}
			set
			{
				this.templateName = value;
			}
		}

		// Token: 0x170094FC RID: 38140
		// (get) Token: 0x0601CB58 RID: 117592 RVA: 0x009CA2ED File Offset: 0x009C84ED
		// (set) Token: 0x0601CB59 RID: 117593 RVA: 0x009CA316 File Offset: 0x009C8516
		[Browsable(false)]
		[DefaultValue(null)]
		[WebPartStorage(Storage.None)]
		[TemplateContainer(typeof(TemplateContainer))]
		public ITemplate Template
		{
			get
			{
				if (this.template == null && this.TemplateName != null)
				{
					this.template = SPControlTemplateManager.GetTemplateByName(this.TemplateName);
				}
				return this.template;
			}
			set
			{
				this.template = value;
			}
		}

		// Token: 0x170094FD RID: 38141
		// (get) Token: 0x0601CB5B RID: 117595 RVA: 0x009CA32D File Offset: 0x009C852D
		// (set) Token: 0x0601CB5A RID: 117594 RVA: 0x009CA31F File Offset: 0x009C851F
		[XmlElement("Content")]
		[Resources("", "Advanced", "Content")]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public string Content
		{
			get
			{
				return Utility.GetMemberString(this.content);
			}
			set
			{
				Utility.SetMemberString(ref this.content, value);
			}
		}

		// Token: 0x170094FE RID: 38142
		// (get) Token: 0x0601CB5D RID: 117597 RVA: 0x009CA348 File Offset: 0x009C8548
		// (set) Token: 0x0601CB5C RID: 117596 RVA: 0x009CA33A File Offset: 0x009C853A
		[DefaultValue("")]
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		public string Toolbar
		{
			get
			{
				return Utility.GetMemberString(this.toolbar);
			}
			set
			{
				Utility.SetMemberString(ref this.toolbar, value);
			}
		}

		// Token: 0x170094FF RID: 38143
		// (get) Token: 0x0601CB5E RID: 117598 RVA: 0x009CA355 File Offset: 0x009C8555
		protected override bool OverflowAuto
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17009500 RID: 38144
		// (get) Token: 0x0601CB5F RID: 117599 RVA: 0x009CA358 File Offset: 0x009C8558
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public bool SupportsRelatedWebPartConnections
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009501 RID: 38145
		// (get) Token: 0x0601CB60 RID: 117600 RVA: 0x009CA35C File Offset: 0x009C855C
		private string FormPageUrl
		{
			get
			{
				string text = null;
				if (this.formPageUrlInitialized)
				{
					return this.formPageUrl;
				}
				this.EnsureListAndForm();
				if (this.ItemContext != null)
				{
					SPContentType contentType = this.ItemContext.ContentType;
					SPList splist = this.list;
					text = ListFormWebPart.ComputeServerRelativePageUrl(this.pageType, contentType, splist);
				}
				if (string.IsNullOrEmpty(text))
				{
					this.formPageUrl = null;
				}
				else
				{
					string text2 = this.list.ParentWeb.Site.MakeFullUrl(text);
					string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
					string text3 = new Uri(text2).AbsolutePath;
					text3 = ListFormWebPart.s_LayoutsPageRegex.Replace(text3, SPUtility.GetLayoutsFolder(this.list.ParentWeb.Site) + "/$2");
					if (absolutePath.EndsWith(text3, StringComparison.OrdinalIgnoreCase))
					{
						this.formPageUrl = null;
					}
					else
					{
						this.formPageUrl = text2;
					}
				}
				this.formPageUrlInitialized = true;
				return this.formPageUrl;
			}
		}

		// Token: 0x17009502 RID: 38146
		// (get) Token: 0x0601CB61 RID: 117601 RVA: 0x009CA440 File Offset: 0x009C8640
		private bool IsEditDatesMode
		{
			get
			{
				return SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "EditDates", "1", StringComparison.Ordinal);
			}
		}

		// Token: 0x17009503 RID: 38147
		// (get) Token: 0x0601CB62 RID: 117602 RVA: 0x009CA45D File Offset: 0x009C865D
		private bool IsMinimizedMode
		{
			get
			{
				return SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "Minimized", "1", StringComparison.Ordinal);
			}
		}

		// Token: 0x0601CB63 RID: 117603 RVA: 0x009CA47C File Offset: 0x009C867C
		internal static string ComputeServerRelativePageUrl(PAGETYPE pageType, SPContentType ct, SPList currentList)
		{
			string text = null;
			if (ct != null)
			{
				switch (pageType)
				{
				case PAGETYPE.PAGE_DISPLAYFORM:
					text = ct.DisplayFormUrl;
					break;
				case PAGETYPE.PAGE_EDITFORM:
					text = ct.EditFormUrl;
					break;
				case PAGETYPE.PAGE_NEWFORM:
					text = ct.NewFormUrl;
					break;
				}
			}
			if (currentList == null)
			{
				text = null;
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (text.StartsWith("~siteCollection/", StringComparison.Ordinal))
				{
					text = SPResourcePath.GetDecodedUrlOrDefault(currentList.ParentWeb.Site.ServerRelativePath) + text.Substring("~siteCollection/".Length);
				}
				else if (text.StartsWith("~site/", StringComparison.Ordinal))
				{
					text = text.Substring("~site/".Length);
				}
				else if (text.StartsWith("~layouts/", StringComparison.Ordinal))
				{
					text = SPUtility.GetLayoutsFolder(currentList.ParentWeb) + text.Substring("~layouts/".Length - 1);
				}
				else if (text.StartsWith("~siteLayouts/", StringComparison.Ordinal))
				{
					text = SPUtility.GetLayoutsFolder(currentList.ParentWeb) + text.Substring("~siteLayouts/".Length - 1);
				}
				else if (text.StartsWith("~siteCollectionLayouts/", StringComparison.Ordinal))
				{
					text = SPResourcePath.GetDecodedUrlOrDefault(SPUrlUtility.CombineUrl(currentList.ParentWeb.Site.ServerRelativePath, SPResourcePath.FromDecodedUrlUnsafe(SPUtility.GetLayoutsFolder(currentList.ParentWeb), false))) + text.Substring("~siteCollectionLayouts/".Length - 1);
				}
				else if (text.StartsWith("~list/", StringComparison.Ordinal))
				{
					string rootFolderUrl = currentList.RootFolderUrl;
					int num = (rootFolderUrl.StartsWith("/", StringComparison.Ordinal) ? 1 : 0);
					switch (num + (rootFolderUrl.EndsWith("/", StringComparison.Ordinal) ? 2 : 0))
					{
					case 0:
						text = "/" + rootFolderUrl + text.Substring("~list/".Length - 1);
						break;
					case 1:
						text = rootFolderUrl + text.Substring("~list/".Length - 1);
						break;
					case 2:
						text = "/" + rootFolderUrl + text.Substring("~list/".Length);
						break;
					case 3:
						text = rootFolderUrl + text.Substring("~list/".Length);
						break;
					}
				}
				if (!text.StartsWith("/", StringComparison.Ordinal))
				{
					if (currentList.ParentWebUrl == "/")
					{
						text = "/" + text;
					}
					else
					{
						text = currentList.ParentWebUrl + "/" + text;
					}
				}
			}
			return text;
		}

		// Token: 0x17009504 RID: 38148
		// (get) Token: 0x0601CB64 RID: 117604 RVA: 0x009CA708 File Offset: 0x009C8908
		internal new ListFormWebPart WebPartDefault
		{
			get
			{
				return (ListFormWebPart)base.WebPartDefault;
			}
		}

		// Token: 0x17009505 RID: 38149
		// (get) Token: 0x0601CB65 RID: 117605 RVA: 0x009CA715 File Offset: 0x009C8915
		// (set) Token: 0x0601CB66 RID: 117606 RVA: 0x009CA737 File Offset: 0x009C8937
		internal string SchemaXml
		{
			get
			{
				if (this.formSchemaXML == null)
				{
					this.EnsureListAndForm();
					return this.form.SchemaXml;
				}
				return this.formSchemaXML;
			}
			set
			{
				this.formSchemaXML = value;
			}
		}

		// Token: 0x17009506 RID: 38150
		// (get) Token: 0x0601CB67 RID: 117607 RVA: 0x009CA740 File Offset: 0x009C8940
		internal ClientFormManager ClientFormManager
		{
			get
			{
				if (!this.ClientRender)
				{
					return null;
				}
				return this.m_clientManager;
			}
		}

		// Token: 0x17009507 RID: 38151
		// (get) Token: 0x0601CB68 RID: 117608 RVA: 0x009CA752 File Offset: 0x009C8952
		// (set) Token: 0x0601CB69 RID: 117609 RVA: 0x009CA764 File Offset: 0x009C8964
		internal bool ClientRender
		{
			get
			{
				return !this.DisableClientRender && this.clientRender;
			}
			set
			{
				this.clientRender = value;
			}
		}

		// Token: 0x17009508 RID: 38152
		// (get) Token: 0x0601CB6A RID: 117610 RVA: 0x009CA76D File Offset: 0x009C896D
		// (set) Token: 0x0601CB6B RID: 117611 RVA: 0x009CA77A File Offset: 0x009C897A
		[Browsable(false)]
		[WebPartStorage(Storage.Shared)]
		[DefaultValue("")]
		public string JSLink
		{
			get
			{
				return Utility.GetMemberString(this.jslink);
			}
			set
			{
				Utility.SetMemberString(ref this.jslink, value);
			}
		}

		// Token: 0x17009509 RID: 38153
		// (get) Token: 0x0601CB6C RID: 117612 RVA: 0x009CA788 File Offset: 0x009C8988
		// (set) Token: 0x0601CB6D RID: 117613 RVA: 0x009CA790 File Offset: 0x009C8990
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(CSRRenderMode.StandardLayout)]
		[Browsable(false)]
		public CSRRenderMode CSRRenderMode
		{
			get
			{
				return this.renderMode;
			}
			set
			{
				this.renderMode = value;
			}
		}

		// Token: 0x0601CB6E RID: 117614 RVA: 0x009CA79C File Offset: 0x009C899C
		List<SPEditorPartProperty> IWebPartToolPaneCustomProperties.GetToolPaneCustomProperties(bool excludeSharedProperties)
		{
			CustomWebpartPropertyHelper customWebpartPropertyHelper = new CustomWebpartPropertyHelper(this, ListFormWebPart.customLfwpProps, this.ClientRender);
			return customWebpartPropertyHelper.GetToolPaneCustomProperties(excludeSharedProperties);
		}

		// Token: 0x0601CB6F RID: 117615 RVA: 0x009CA7C4 File Offset: 0x009C89C4
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public ListFormWebPart()
		{
			base.UseDefaultStyles = false;
		}

		// Token: 0x0601CB70 RID: 117616 RVA: 0x009CA84B File Offset: 0x009C8A4B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
			this.OnDesignerLoadRecursive(this.Controls, e);
		}

		// Token: 0x0601CB71 RID: 117617 RVA: 0x009CA861 File Offset: 0x009C8A61
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.OnPreRender(e);
			this.OnDesignerPreRenderRecursive(this.Controls, e);
		}

		// Token: 0x0601CB72 RID: 117618 RVA: 0x009CA878 File Offset: 0x009C8A78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x0601CB73 RID: 117619 RVA: 0x009CA892 File Offset: 0x009C8A92
		public bool ShouldSerializeViewFlag()
		{
			return true;
		}

		// Token: 0x0601CB74 RID: 117620 RVA: 0x009CA895 File Offset: 0x009C8A95
		public bool ShouldSerializeListName()
		{
			return true;
		}

		// Token: 0x0601CB75 RID: 117621 RVA: 0x009CA898 File Offset: 0x009C8A98
		public bool ShouldSerializeContent()
		{
			return this.content != null;
		}

		// Token: 0x0601CB76 RID: 117622 RVA: 0x009CA8A6 File Offset: 0x009C8AA6
		public bool ShouldSerializeTemplateName()
		{
			return this.templateName != null;
		}

		// Token: 0x0601CB77 RID: 117623 RVA: 0x009CA8B3 File Offset: 0x009C8AB3
		public void EnsureFormPostback()
		{
			if (this.ClientFormManager != null)
			{
				this.ClientFormManager.FormControlRequiringPostback = true;
			}
		}

		// Token: 0x0601CB78 RID: 117624 RVA: 0x009CA8C9 File Offset: 0x009C8AC9
		public bool ShouldSerializeToolbar()
		{
			return this.toolbar != null && this.toolbar != "";
		}

		// Token: 0x0601CB79 RID: 117625 RVA: 0x009CA8E5 File Offset: 0x009C8AE5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			this.EnsureChildControls();
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601CB7A RID: 117626 RVA: 0x009CA8F4 File Offset: 0x009C8AF4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void CreateWebPartMenu()
		{
			MenuItem menuItem = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Export");
			if (menuItem != null)
			{
				base.WebPartMenu.MenuItems.Remove(menuItem);
			}
		}

		// Token: 0x0601CB7B RID: 117627 RVA: 0x009CA92B File Offset: 0x009C8B2B
		internal override SPWebPartPageComponent CreateWebPartPageComponent()
		{
			return new SPListFormWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
		}

		// Token: 0x0601CB7C RID: 117628 RVA: 0x009CA93C File Offset: 0x009C8B3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			if (!this.hideWebPart)
			{
				if (base.PageComponent != null)
				{
					this.ItemContext.CurrentPageComponent = base.PageComponent;
				}
				if ((SPContext.Current != null && SPContext.Current.IsDesignTime) || this.UseLegacyForm() || this.Template == null)
				{
					base.CreateChildControls();
				}
				else
				{
					this.Controls.Clear();
					TemplateContainer templateContainer = new TemplateContainer();
					templateContainer.ControlMode = ListFormWebPart.PageTypeToControlMode(this.pageType);
					templateContainer.ItemContext = this.ItemContext;
					this.Template.InstantiateIn(templateContainer);
					this.Controls.Add(templateContainer);
					if (this.ClientFormManager != null)
					{
						this.Controls.Add(this.ClientFormManager);
					}
				}
				XsltListViewWebPart.AddProjectSiteHeader(this.list, this.Controls);
			}
		}

		// Token: 0x0601CB7D RID: 117629 RVA: 0x009CAA08 File Offset: 0x009C8C08
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			if (this.UseLegacyForm())
			{
				if (this.needData)
				{
					this.EnsureData(-1);
				}
				output.Write(SPHttpUtility.NoEncode(this.renderedForm));
				return;
			}
			if (this._inDesign)
			{
				string text = "~/" + SPUtility.ContextControlTemplatesFolder + "/";
				switch (this.pageType)
				{
				case PAGETYPE.PAGE_DISPLAYFORM:
					text += "DisplayPreview.ascx";
					break;
				case PAGETYPE.PAGE_EDITFORM:
					text += "EditPreview.ascx";
					break;
				case PAGETYPE.PAGE_NEWFORM:
					text += "NewPreview.ascx";
					break;
				}
				this.Controls.Clear();
				Page page = new Page();
				Control control = page.LoadControl(text);
				this.SetPageToNull(control);
				this.Controls.Add(control);
			}
			if (this.IsSolutionActivatePage())
			{
				this.RenderSolutionWarning(output);
			}
			this.needData = false;
			this.RenderChildren(output);
		}

		// Token: 0x0601CB7E RID: 117630 RVA: 0x009CAAF4 File Offset: 0x009C8CF4
		private bool IsSolutionActivatePage()
		{
			if (this.Page == null)
			{
				return false;
			}
			string text = this.Page.Request.Path.ToLower();
			return text.Length >= "/activate.aspx".Length && text.Substring(text.Length - "/activate.aspx".Length) == "/activate.aspx";
		}

		// Token: 0x0601CB7F RID: 117631 RVA: 0x009CAB5C File Offset: 0x009C8D5C
		private void RenderSolutionWarning(HtmlTextWriter output)
		{
			string value;
			if ((value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "Op")) != null)
			{
				if (value == "ACT")
				{
					this.RenderSolutionWarning(output, this.ActivateSolutionWarning);
					return;
				}
				if (value == "UPG")
				{
					this.RenderSolutionWarning(output, this.UpgradeSolutionWarning);
					return;
				}
				if (!(value == "DEA"))
				{
					return;
				}
				this.RenderSolutionWarning(output, this.DeactivateSolutionWarning);
			}
		}

		// Token: 0x0601CB80 RID: 117632 RVA: 0x009CABD3 File Offset: 0x009C8DD3
		private void RenderSolutionWarning(HtmlTextWriter output, string warning)
		{
			output.Write("<table width='100%' style='border: 1px solid black; margin-top: 2px; margin-bottom: 2px;'><tr><td>" + warning + "</td></tr></table>");
		}

		// Token: 0x1700950A RID: 38154
		// (get) Token: 0x0601CB81 RID: 117633 RVA: 0x009CABEB File Offset: 0x009C8DEB
		private string ActivateSolutionWarning
		{
			get
			{
				if (this.activateSolutionWarning == null)
				{
					this.activateSolutionWarning = this.CreateSolutionWarning("ActivateSolutionWarning");
				}
				return this.activateSolutionWarning;
			}
		}

		// Token: 0x0601CB82 RID: 117634 RVA: 0x009CAC0C File Offset: 0x009C8E0C
		private string CreateSolutionWarning(string defaultResourceName)
		{
			if (!SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
			{
				return ListFormWebPart.ComposeSolutionWarning(defaultResourceName);
			}
			if (base.Web != null && base.Web.Site != null && this.ItemContext != null && this.ItemContext.ListItem != null && this.ItemContext.ListItem.Properties != null && SPUtility.ParseBoolean(this.ItemContext.ListItem.Properties["SolutionHasAssemblies"]))
			{
				string text = this.ItemContext.ListItem["SolutionId"] as string;
				if (!string.IsNullOrEmpty(text) && !SPUserSolutionCollection.IsSandboxedCodeActivationAllowed(base.Web.Site))
				{
					return SPUtility.CreateSandboxCodeActivationCapabilityMessage(true);
				}
			}
			return ListFormWebPart.ComposeSolutionWarning(defaultResourceName);
		}

		// Token: 0x1700950B RID: 38155
		// (get) Token: 0x0601CB83 RID: 117635 RVA: 0x009CACCC File Offset: 0x009C8ECC
		private string UpgradeSolutionWarning
		{
			get
			{
				if (this.upgradeSolutionWarning == null)
				{
					this.upgradeSolutionWarning = this.CreateSolutionWarning("UpgradeSolutionWarning");
				}
				return this.upgradeSolutionWarning;
			}
		}

		// Token: 0x1700950C RID: 38156
		// (get) Token: 0x0601CB84 RID: 117636 RVA: 0x009CACED File Offset: 0x009C8EED
		private string DeactivateSolutionWarning
		{
			get
			{
				if (this.deactivateSolutionWarning == null)
				{
					this.deactivateSolutionWarning = ListFormWebPart.ComposeSolutionWarning("DeactivateSolutionWarning");
				}
				return this.deactivateSolutionWarning;
			}
		}

		// Token: 0x0601CB85 RID: 117637 RVA: 0x009CAD10 File Offset: 0x009C8F10
		private static string ComposeSolutionWarning(string warningName)
		{
			string @string = WebPartPageResource.GetString("SolutionWarningLabel");
			string string2 = WebPartPageResource.GetString(warningName);
			return "<b>" + @string + "</b> " + string2;
		}

		// Token: 0x0601CB86 RID: 117638 RVA: 0x009CAD40 File Offset: 0x009C8F40
		internal static PAGETYPE ControlModeToPageType(SPControlMode mode)
		{
			PAGETYPE pagetype = PAGETYPE.PAGE_INVALID;
			switch (mode)
			{
			case SPControlMode.Invalid:
				pagetype = PAGETYPE.PAGE_INVALID;
				break;
			case SPControlMode.Display:
				pagetype = PAGETYPE.PAGE_DISPLAYFORM;
				break;
			case SPControlMode.Edit:
				pagetype = PAGETYPE.PAGE_EDITFORM;
				break;
			case SPControlMode.New:
				pagetype = PAGETYPE.PAGE_NEWFORM;
				break;
			}
			return pagetype;
		}

		// Token: 0x0601CB87 RID: 117639 RVA: 0x009CAD78 File Offset: 0x009C8F78
		internal static SPControlMode PageTypeToControlMode(PAGETYPE pageType)
		{
			SPControlMode spcontrolMode = SPControlMode.Invalid;
			if (pageType != PAGETYPE.PAGE_INVALID)
			{
				switch (pageType)
				{
				case PAGETYPE.PAGE_DISPLAYFORM:
					spcontrolMode = SPControlMode.Display;
					break;
				case PAGETYPE.PAGE_EDITFORM:
					spcontrolMode = SPControlMode.Edit;
					break;
				case PAGETYPE.PAGE_NEWFORM:
					spcontrolMode = SPControlMode.New;
					break;
				}
			}
			else
			{
				spcontrolMode = SPControlMode.Invalid;
			}
			return spcontrolMode;
		}

		// Token: 0x0601CB88 RID: 117640 RVA: 0x009CADBA File Offset: 0x009C8FBA
		private void EnsureWeb()
		{
			if (base.Web == null)
			{
				return;
			}
			this.listWeb = base.Web.Url;
		}

		// Token: 0x0601CB89 RID: 117641 RVA: 0x009CADD8 File Offset: 0x009C8FD8
		private void EnsureList()
		{
			if (this.list != null)
			{
				return;
			}
			this.EnsureWeb();
			if (base.Web == null)
			{
				return;
			}
			if (this.ItemContext != null)
			{
				this.list = this.ItemContext.List;
			}
			else if (!string.IsNullOrEmpty(this.ListName))
			{
				this.list = base.Web.Lists.ItemByInternalName(this.ListName, true);
			}
			else if (!string.IsNullOrEmpty(this.ListTitle))
			{
				this.list = base.Web.Lists[this.ListName];
			}
			else
			{
				string text = SPGlobal.GetVTIRequestUrl(this.Context.Request, null).ToString();
				this.list = base.Web.GetListFromWebPartPageUrl(text);
				this.ListName = this.list.InternalName;
			}
			if (string.IsNullOrEmpty(this.Title))
			{
				this.Title = this.list.Title;
			}
		}

		// Token: 0x0601CB8A RID: 117642 RVA: 0x009CAECC File Offset: 0x009C90CC
		private void EnsureListAndForm()
		{
			if (this.form != null)
			{
				return;
			}
			this.EnsureList();
			if (this.pageType == PAGETYPE.PAGE_INVALID)
			{
				ULS.SendTraceTag(946615399U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "For ListFormWebPart ID={0}, the value of PageType is -1", new object[] { this.ID });
			}
			if (this.list != null)
			{
				SPFormCollection spformCollection = this.list.LightWeightForms;
				if (spformCollection.Count == 0)
				{
					spformCollection = this.list.Forms;
				}
				bool flag = SPViewFlags.Default == (this.viewFlags & SPViewFlags.Default);
				if (flag)
				{
					this.form = spformCollection[this.pageType];
					return;
				}
				this.form = spformCollection.GetFormFrom(this.viewId, this.pageType);
			}
		}

		// Token: 0x0601CB8B RID: 117643 RVA: 0x009CAF86 File Offset: 0x009C9186
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void EnsureInterfaces()
		{
			this.EnsureConnectionInterfaces();
		}

		// Token: 0x0601CB8C RID: 117644 RVA: 0x009CAF90 File Offset: 0x009C9190
		private void EnsureConnectionInterfaces()
		{
			if (this.interfacesRegistered != 0)
			{
				return;
			}
			ConnectionRunAt connectionRunAt = ConnectionRunAt.Server;
			try
			{
				this.EnsureListAndForm();
			}
			catch (ArgumentException)
			{
			}
			if (this.list == null)
			{
				return;
			}
			if (this.form != null)
			{
				try
				{
					this.rowProvider = new ListFormRowProviderInterface(this);
					this.interfaces.Add(this.rowProvider);
					base.RegisterInterface(this.rowProvider.InterfaceName, this.rowProvider.InterfaceType, this.rowProvider.MaxConnections, connectionRunAt, this.rowProvider, "", this.rowProvider.MenuName, this.rowProvider.Description, true);
					this.rowProvider.ItemContext = this.ItemContext;
					this.rowProvider.List = this.list;
					this.interfacesRegistered++;
				}
				catch (SecurityException)
				{
				}
			}
		}

		// Token: 0x0601CB8D RID: 117645 RVA: 0x009CB080 File Offset: 0x009C9280
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				if (listPartInterfaceBase.InterfaceName == interfaceName)
				{
					if (runAt == this.CanRunAt())
					{
						listPartInterfaceBase.ConnectionCount++;
						listPartInterfaceBase.RunAt = runAt;
						this.serverConnections++;
						return;
					}
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCannotRunAt"));
				}
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", new object[]
			{
				WebPart.GetEffectiveTitleUnencoded(this),
				interfaceName
			}));
		}

		// Token: 0x0601CB8E RID: 117646 RVA: 0x009CB148 File Offset: 0x009C9348
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601CB8F RID: 117647 RVA: 0x009CB14C File Offset: 0x009C934C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationInit()
		{
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				listPartInterfaceBase.FireInitIfAppropriate();
			}
		}

		// Token: 0x0601CB90 RID: 117648 RVA: 0x009CB1A4 File Offset: 0x009C93A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void PartCommunicationMain()
		{
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				listPartInterfaceBase.FireMainIfAppropriate();
			}
		}

		// Token: 0x0601CB91 RID: 117649 RVA: 0x009CB1FC File Offset: 0x009C93FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override InitEventArgs GetInitEventArgs(string interfaceName)
		{
			foreach (object obj in this.interfaces)
			{
				ListPartInterfaceBase listPartInterfaceBase = (ListPartInterfaceBase)obj;
				if (listPartInterfaceBase.InterfaceName == interfaceName)
				{
					return listPartInterfaceBase.GetInitEventArgs();
				}
			}
			return null;
		}

		// Token: 0x0601CB92 RID: 117650 RVA: 0x009CB268 File Offset: 0x009C9468
		private void EnsureConnectionData()
		{
			if (this.serverConnections > 0)
			{
				bool flag = true;
				this.EnsureListAndForm();
				if (!this.fetchedDataTable)
				{
					this.dataTable = this.GetDataTableFromListForm();
					this.fetchedDataTable = flag;
				}
				if (this.rowProvider != null && this.rowProvider.ConnectionCount > 0 && this.rowProvider.RunAt == ConnectionRunAt.Server)
				{
					this.rowProvider.SetDataTable(this.dataTable);
				}
			}
		}

		// Token: 0x0601CB93 RID: 117651 RVA: 0x009CB2D8 File Offset: 0x009C94D8
		private DataTable GetDataTableFromListForm()
		{
			if (this.list == null)
			{
				return null;
			}
			this.fetchedDataTable = true;
			return new DataTable
			{
				Locale = CultureInfo.InvariantCulture
			};
		}

		// Token: 0x0601CB94 RID: 117652 RVA: 0x009CB308 File Offset: 0x009C9508
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!SPKillSwitch.IsActivated(ListFormWebPart.DipIFrameKillSwitch, "2/15/2017", "InfoPath_DipIFrame") && this.Context != null && !this.Context.Items.Contains(SPRequestModule.AllowFramingFlag))
			{
				this.Context.Items.Add(SPRequestModule.AllowFramingFlag, "1");
			}
			if (this.Page.Form != null && SPUtility.StsCompareStrings(this.Page.Form.Attributes["onsubmit"], "return false;"))
			{
				this.Page.Form.Attributes["onsubmit"] = "if (typeof(_spFormOnSubmitWrapper) == \"function\") return _spFormOnSubmitWrapper();";
			}
		}

		// Token: 0x1700950D RID: 38157
		// (get) Token: 0x0601CB95 RID: 117653 RVA: 0x009CB3C0 File Offset: 0x009C95C0
		private bool CSRQueryStringOverride
		{
			get
			{
				if (this.csrQueryStringOverride == null)
				{
					this.csrQueryStringOverride = new bool?(this.Context == null || this.Context.Request == null || SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "ClientRender", "FALSE", StringComparison.Ordinal));
				}
				return this.csrQueryStringOverride.Value;
			}
		}

		// Token: 0x1700950E RID: 38158
		// (get) Token: 0x0601CB96 RID: 117654 RVA: 0x009CB424 File Offset: 0x009C9624
		private bool CSRDisableForListType
		{
			get
			{
				if (this.csrDisableForListType == null)
				{
					SPListTemplateType splistTemplateType = ((this.ItemContext != null) ? this.ItemContext.ListTemplate : SPListTemplateType.InvalidType);
					this.csrDisableForListType = new bool?(splistTemplateType == SPListTemplateType.InvalidType || splistTemplateType == SPListTemplateType.Events || splistTemplateType == SPListTemplateType.Survey);
				}
				return this.csrDisableForListType.Value;
			}
		}

		// Token: 0x1700950F RID: 38159
		// (get) Token: 0x0601CB97 RID: 117655 RVA: 0x009CB47C File Offset: 0x009C967C
		private bool CSRDisableForVersionForm
		{
			get
			{
				if (this.csrDisableForVersionForm == null)
				{
					this.csrDisableForVersionForm = new bool?(this.ItemContext == null || this.ItemContext.ItemVersion > 0);
				}
				return this.csrDisableForVersionForm.Value;
			}
		}

		// Token: 0x17009510 RID: 38160
		// (get) Token: 0x0601CB98 RID: 117656 RVA: 0x009CB4BC File Offset: 0x009C96BC
		private bool CSRDisabledForContentType
		{
			get
			{
				if (this.csrDisableForContentType == null)
				{
					this.csrDisableForContentType = new bool?(this.ItemContext != null && this.ItemContext.ContentType != null && this.ItemContext.ContentType.Id.IsChildOf(ListFormWebPart.EventCTId));
				}
				return this.csrDisableForContentType.Value;
			}
		}

		// Token: 0x17009511 RID: 38161
		// (get) Token: 0x0601CB99 RID: 117657 RVA: 0x009CB524 File Offset: 0x009C9724
		private bool DisableClientRender
		{
			get
			{
				if (this.disableClientRender == null)
				{
					this.disableClientRender = new bool?(this.CSRRenderMode == CSRRenderMode.ServerRender || this.Hidden || base.Web == null || base.Web.Site == null || base.Web.Site.CompatibilityLevel < 15 || this.CSRDisableForVersionForm || this.CSRDisableForListType || this.CSRQueryStringOverride || this.CSRDisabledForContentType);
				}
				return this.disableClientRender.Value;
			}
		}

		// Token: 0x0601CB9A RID: 117658 RVA: 0x009CB5B0 File Offset: 0x009C97B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			bool flag = false;
			if (this.Page == null || this.Page.IsPostBack)
			{
				flag = true;
			}
			if (this.ClientRender)
			{
				this.m_clientManager = new ClientFormManager(this.ItemContext, base.Qualifier);
			}
			if (this.ShowRibbon())
			{
				base.SetWebPartPageComponent();
				this.Page.PreRenderComplete += this.TrimFormRibbons;
			}
			SPFormContext formContext = this.ItemContext.FormContext;
			if (!flag && formContext != null && formContext.Form != null && !string.IsNullOrEmpty(this.FormPageUrl) && !SPFormsSettings.HasPowerAppsFormActivated(this.list) && SPContext.Current != null && !SPContext.Current.IsDesignTime && (base.WebPartManager == null || base.WebPartManager.DisplayMode == global::System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("List", this.list.ID.ToString()));
				bool flag2 = false;
				foreach (object obj in this.Context.Request.QueryString.Keys)
				{
					string text = (string)obj;
					if (text == "Web")
					{
						flag2 = true;
					}
					stringBuilder.Append("&");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text, this.Context.Request.QueryString[text]));
				}
				if (!flag2)
				{
					stringBuilder.Append("&");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("Web", base.Web.ID.ToString()));
				}
				SPUtility.Redirect(this.FormPageUrl, SPRedirectFlags.Default, this.Context, stringBuilder.ToString());
			}
			if (!flag && this.list != null && this.list.BaseType == SPBaseType.DocumentLibrary && this.pageType == PAGETYPE.PAGE_NEWFORM && SPContext.Current != null && !SPContext.Current.IsDesignTime && !SPContext.Current.FormContext.IsFolder)
			{
				string text2 = string.Concat(new object[]
				{
					this.list.ParentWeb.Site.MakeFullUrl(SPResourcePath.FromDecodedUrlUnsafe(this.list.ParentWebUrl, false)),
					"/",
					SPUtility.GetLayoutsFolder(this.list.ParentWeb),
					"/Upload.aspx?List=",
					SPHttpUtility.UrlKeyValueEncode(this.list.ID.ToString())
				});
				string text3 = SPGlobal.GetVTIRequestUrl(this.Context.Request, null).ToString();
				int num = text3.IndexOf("?");
				if (num > 0)
				{
					text2 = text2 + "&" + text3.Substring(num + 1);
				}
				SPUtility.Redirect(text2, SPRedirectFlags.Default, this.Context);
			}
			if (this.HideIfNoPermissions)
			{
				this.EnsureList();
				if (this.list != null)
				{
					if (this.pageType == PAGETYPE.PAGE_NEWFORM)
					{
						this.hideWebPart = !this.list.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
					}
					else if (this.pageType == PAGETYPE.PAGE_EDITFORM)
					{
						this.hideWebPart = !this.list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems);
					}
					else if (this.pageType == PAGETYPE.PAGE_DISPLAYFORM)
					{
						this.hideWebPart = !this.list.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems);
					}
				}
				else
				{
					this.hideWebPart = true;
				}
				if (this.hideWebPart)
				{
					this.ChromeType = PartChromeType.None;
					this.Hidden = true;
				}
			}
			if (!this.Hidden && this.list != null && this.list.BaseType == SPBaseType.Survey && this.pageType == PAGETYPE.PAGE_NEWFORM && (this.list.Flags & 2048UL) == 0UL)
			{
				base.Web.Request.IsVotingAllowed();
			}
		}

		// Token: 0x0601CB9B RID: 117659 RVA: 0x009CB9D8 File Offset: 0x009C9BD8
		private void TrimFormRibbons(object sender, EventArgs e)
		{
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null && this.toolbarTrimmedRibbonIds != null)
			{
				foreach (object obj in this.toolbarTrimmedRibbonIds)
				{
					string text = (string)obj;
					current.TrimById(text);
				}
			}
		}

		// Token: 0x0601CB9C RID: 117660 RVA: 0x009CBA48 File Offset: 0x009C9C48
		internal bool ShowRibbon()
		{
			if (this.IsEditDatesMode)
			{
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current != null)
				{
					current.Visible = false;
				}
				return false;
			}
			if (this.IsMinimizedMode)
			{
				SPRibbon current2 = SPRibbon.GetCurrent(this.Page);
				if (current2 != null)
				{
					current2.Visible = false;
					if (!SPKillSwitch.IsActivated(ListFormWebPart.DipMinimizedKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
					{
						current2.HideRibbonRow(this.Page);
					}
				}
				return false;
			}
			if (this.ItemContext == null || this.ItemContext.InSavePostBack)
			{
				return false;
			}
			if (base.Web.UIVersion <= 3)
			{
				return false;
			}
			SPFormContext formContext = this.ItemContext.FormContext;
			SPList splist = this.ItemContext.List;
			SPContentType contentType = this.ItemContext.ContentType;
			if (formContext == null || formContext.Form == null || splist == null)
			{
				return false;
			}
			if (formContext.IsFolder && splist.BaseTemplate != SPListTemplateType.DiscussionBoard && (contentType == null || !contentType.Id.IsChildOf(SPBuiltInContentTypeId.SummaryTask)) && (((IListWebPart)this).PageType == PAGETYPE.PAGE_NEWFORM || ((IListWebPart)this).PageType == PAGETYPE.PAGE_NEWFORMDIALOG))
			{
				SPRibbon current3 = SPRibbon.GetCurrent(this.Page);
				if (current3 != null)
				{
					current3.Visible = false;
				}
				return false;
			}
			if (formContext.Form.TemplateName == "BlogCommentsForm" || this.TemplateName == "BlogCommentsForm")
			{
				this.trimmedRibbonId.Add("Ribbon.PostListForm.Edit");
				return false;
			}
			if ((base.WebPartManager != null && base.WebPartManager.DisplayMode != global::System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode) || this._inDesign || (SPContext.Current != null && SPContext.Current.IsDesignTime))
			{
				SPRibbon current4 = SPRibbon.GetCurrent(this.Page);
				if (current4 != null)
				{
					current4.DisableVisibilityContext("WSSFullPage");
				}
				this.trimmedRibbonId.Add("Ribbon.DocLibListForm.Edit");
				this.trimmedRibbonId.Add("Ribbon.ListForm.Edit");
				this.trimmedRibbonId.Add("Ribbon.PostListForm.Edit");
				this.trimmedRibbonId.Add("Ribbon.ListForm.Display");
			}
			else if (((IListWebPart)this).PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				this.trimmedRibbonId.Add("Ribbon.DocLibListForm.Edit");
				this.trimmedRibbonId.Add("Ribbon.ListForm.Edit");
				this.trimmedRibbonId.Add("Ribbon.PostListForm.Edit");
			}
			return ListFormWebPart.IsSupportedList(splist);
		}

		// Token: 0x0601CB9D RID: 117661 RVA: 0x009CBC88 File Offset: 0x009C9E88
		private static bool IsSupportedList(SPList list)
		{
			switch (list.BaseType)
			{
			case SPBaseType.GenericList:
			case SPBaseType.DocumentLibrary:
			case SPBaseType.DiscussionBoard:
			case SPBaseType.Issue:
				return true;
			}
			SPListTemplateType baseTemplate = list.BaseTemplate;
			if (baseTemplate <= SPListTemplateType.Circulation)
			{
				switch (baseTemplate)
				{
				case SPListTemplateType.GenericList:
				case SPListTemplateType.DocumentLibrary:
				case SPListTemplateType.Announcements:
				case SPListTemplateType.Events:
				case SPListTemplateType.Tasks:
				case SPListTemplateType.DiscussionBoard:
					break;
				case SPListTemplateType.Survey:
				case SPListTemplateType.Links:
				case SPListTemplateType.Contacts:
					return false;
				default:
					switch (baseTemplate)
					{
					case SPListTemplateType.Posts:
					case SPListTemplateType.Comments:
						break;
					default:
						switch (baseTemplate)
						{
						case SPListTemplateType.Facility:
						case SPListTemplateType.Whereabouts:
						case SPListTemplateType.CallTrack:
						case SPListTemplateType.Circulation:
							break;
						default:
							return false;
						}
						break;
					}
					break;
				}
			}
			else if (baseTemplate != SPListTemplateType.Holidays && baseTemplate != SPListTemplateType.IMEDic && baseTemplate != SPListTemplateType.IssueTracking)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0601CB9E RID: 117662 RVA: 0x009CBD48 File Offset: 0x009C9F48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPReliabilityMonitorBase.WriteStartTag(23978262U, "Classic UX form render", null, default(Guid), SPLogType.Engagement, null, null);
			if (this.UseLegacyForm())
			{
				ScriptLink.Register(this, this.Page, "bform.js", SPUtility.ContextCompatibilityLevel < 15);
			}
			if (this.ClientRender)
			{
				ScriptLink.Register(this, this.Page, "clienttemplates.js", false, false);
				ScriptLink.Register(this, this.Page, "clientforms.js", false, false);
			}
			if (base.WebPartManager == null && this.needData)
			{
				this.EnsureData(0);
			}
			SPList splist = SPContext.Current.List;
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (this.ShowRibbon() && current != null)
			{
				current.CommandUIVisible = true;
				current.EnableVisibilityContext("WSSNonSpecialFormVisibilityContext");
				current.Minimized = false;
				if (((IListWebPart)this).PageType == PAGETYPE.PAGE_DISPLAYFORM)
				{
					current.MakeTabAvailable("Ribbon.ListForm.Display", "WSSNonSpecialFormVisibilityContext");
					current.InitialTabId = "Ribbon.ListForm.Display";
				}
				else
				{
					SPBaseType baseType = splist.BaseType;
					if (baseType == SPBaseType.DocumentLibrary)
					{
						current.MakeTabAvailable("Ribbon.DocLibListForm.Edit", "WSSNonSpecialFormVisibilityContext");
						if (string.IsNullOrEmpty(current.ActiveTabId))
						{
							current.InitialTabId = "Ribbon.DocLibListForm.Edit";
						}
					}
					else
					{
						SPListTemplateType baseTemplate = splist.BaseTemplate;
						if (baseTemplate == SPListTemplateType.Posts)
						{
							if (this.trimmedRibbonId == null || !this.trimmedRibbonId.Contains("Ribbon.PostListForm.Edit"))
							{
								current.MakeTabAvailable("Ribbon.PostListForm.Edit", "WSSNonSpecialFormVisibilityContext");
								current.InitialTabId = "Ribbon.PostListForm.Edit";
							}
						}
						else
						{
							current.MakeTabAvailable("Ribbon.ListForm.Edit", "WSSNonSpecialFormVisibilityContext");
							current.InitialTabId = "Ribbon.ListForm.Edit";
						}
					}
				}
				if (this.trimmedRibbonId != null)
				{
					foreach (object obj in this.trimmedRibbonId)
					{
						string text = (string)obj;
						current.TrimById(text);
					}
				}
				current.ServerRendered = true;
				current.Minimized = false;
				current.TrimById("Ribbon.FormatText.PageState");
			}
			string text2 = "\r\n                var topBar = document.getElementById(\"listFormToolBarTop\");\r\n                if (topBar != null)\r\n                    topBar.style.display = \"none\";\r\n                ";
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(ListFormWebPart), "toolbarbuttons", text2);
			ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(this, this.Page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
			ScriptLink.RegisterOnDemand(this, this.Page, "inplview", "inplview.js", false);
			this.Visible = !this.hideWebPart;
		}

		// Token: 0x0601CB9F RID: 117663 RVA: 0x009CBFD0 File Offset: 0x009CA1D0
		private void SetPageToNull(Control control)
		{
			control.Page = null;
			foreach (object obj in control.Controls)
			{
				Control control2 = (Control)obj;
				this.SetPageToNull(control2);
			}
		}

		// Token: 0x0601CBA0 RID: 117664 RVA: 0x009CC030 File Offset: 0x009CA230
		private void OnDesignerPreRenderRecursive(ControlCollection controls, EventArgs e)
		{
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				IDesignerEventAccessor designerEventAccessor = control as IDesignerEventAccessor;
				if (designerEventAccessor != null)
				{
					designerEventAccessor.OnDesignerPreRender(e);
				}
				if (control.Controls.Count != 0)
				{
					this.OnDesignerPreRenderRecursive(control.Controls, e);
				}
			}
		}

		// Token: 0x0601CBA1 RID: 117665 RVA: 0x009CC0A8 File Offset: 0x009CA2A8
		private bool UseLegacyForm()
		{
			string text = SPAlternateUrl.GetOriginalUriFromRequest(this.Context.Request).ToString();
			if (text.Contains("ChangeApproval=TRUE"))
			{
				return true;
			}
			this.EnsureListAndForm();
			return this.form != null && this.form.UseLegacyForm;
		}

		// Token: 0x0601CBA2 RID: 117666 RVA: 0x009CC0F8 File Offset: 0x009CA2F8
		private void OnDesignerLoadRecursive(ControlCollection controls, EventArgs e)
		{
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				IDesignerEventAccessor designerEventAccessor = control as IDesignerEventAccessor;
				if (designerEventAccessor != null)
				{
					designerEventAccessor.OnDesignerLoad(e);
				}
				if (control.Controls.Count != 0)
				{
					this.OnDesignerLoadRecursive(control.Controls, e);
				}
			}
		}

		// Token: 0x0601CBA3 RID: 117667 RVA: 0x009CC170 File Offset: 0x009CA370
		internal void EnsureData(int token)
		{
			if (!this.UseLegacyForm())
			{
				return;
			}
			string text = null;
			string text2 = "NEW";
			string text3 = "NewForm";
			PAGETYPE pagetype = this.pageType;
			if (this.Page != null && this.Page.Form != null)
			{
				text = this.Page.Form.ClientID;
			}
			if (this._inDesign)
			{
				if (text == null)
				{
					text = "Preview";
				}
				switch (this.pageType)
				{
				case PAGETYPE.PAGE_DISPLAYFORM:
					text2 = "PREVIEWDISPLAY";
					text3 = "DisplayForm";
					goto IL_00A4;
				case PAGETYPE.PAGE_EDITFORM:
					text2 = "PREVIEWEDIT";
					text3 = "EditForm";
					goto IL_00A4;
				}
				text2 = "PREVIEWNEW";
				text3 = "NewForm";
				IL_00A4:
				this.pageType = PAGETYPE.PAGE_INVALID;
			}
			SPControl.SetQueryStringParameters(this.Context, base.Web);
			if (base.Web != null && text != null)
			{
				if (this.content != null)
				{
					base.Web.Request.SetVar(SPAlternateUrl.ContextUri.OriginalString, "FormBody", this.content);
				}
				if (this.toolbar != null && this.toolbar != "")
				{
					base.Web.Request.SetVar(SPAlternateUrl.ContextUri.OriginalString, "FormToolbar", this.toolbar);
				}
				Utility.SetAcceptHeaderVars(base.Web, this.Context, new Utility.EnsureWebDelegate(this.EnsureWeb));
				SPStringCallback spstringCallback = new SPStringCallback();
				base.Web.Request.RenderFormAsHtml(SPAlternateUrl.ContextUri.OriginalString, this.listName, text, (int)this.pageType, text2, text3, spstringCallback);
				this.renderedForm = spstringCallback.StringResult;
				this.needData = false;
			}
			if (this._inDesign)
			{
				this.pageType = pagetype;
			}
		}

		// Token: 0x0601CBA4 RID: 117668 RVA: 0x009CC328 File Offset: 0x009CA528
		internal bool ShouldRenderNewExperience(out string clientManifestName, out string clientScenarioName, out SPFile.ListPageRenderType renderType, bool bLogging = true)
		{
			renderType = SPFile.ListPageRenderType.Undefined;
			clientManifestName = "ListItemForm";
			clientScenarioName = null;
			if (SPContext.Current == null || SPContext.Current.FormContext == null)
			{
				return false;
			}
			string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "OnlyIncludeOneField");
			string value2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "IsDlg");
			bool flag = !SPKillSwitch.IsActivated(new Guid("CF86C812-8D75-48F1-8DB9-4749ED3F00E0"), "5/3/2016", "Block new client form experience in dialog");
			if (!string.IsNullOrEmpty(value) || (flag && !string.IsNullOrEmpty(value2) && value2.StartsWith("1", StringComparison.Ordinal)) || !this.ClientRender || this.CSRRenderMode != CSRRenderMode.StandardLayout || !string.IsNullOrEmpty(this.JSLink))
			{
				renderType = SPFile.ListPageRenderType.CustomizedForm;
				return false;
			}
			this.EnsureList();
			if (!SPKillSwitch.IsActivated(ListFormWebPart.QueryStringParamForceModernKillSwitch, "08/31/2017", "Allow parameter to be passed to force rendering in Modern"))
			{
				bool flag2 = SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "pa");
				if (flag2 && SPFormsSettings.HasPowerAppsFormActivated(this.list))
				{
					ULS.SendTraceTag(24510989U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - ON because force due to PowerApps query string param");
					return this.SetRenderParams(out clientScenarioName, out renderType);
				}
				HttpCookie httpCookie = HttpContext.Current.Request.Cookies["splnu"];
				if (httpCookie != null && httpCookie.Value == "0")
				{
					if (SPKillSwitch.IsActivated(ListFormWebPart.ForceModernWithPowerAppsAndCookie, "2/8/2018", "Don't allow user cookie to override forms customization with PowerApps"))
					{
						ULS.SendTraceTag(24510990U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - User OFF");
						return false;
					}
					if (SPFormsSettings.HasPowerAppsFormActivated(this.list))
					{
						ULS.SendTraceTag(36000609U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - ON even though classic cookie is set, PowerApps are enabled");
						return this.SetRenderParams(out clientScenarioName, out renderType);
					}
					ULS.SendTraceTag(36000610U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - User OFF");
					return false;
				}
			}
			if (this.list == null || !this.list.ShouldRenderNewExperience(out renderType, bLogging))
			{
				return false;
			}
			if (SPContext.Current.FormContext.FormMode == SPControlMode.New && this.list.BaseType == SPBaseType.DocumentLibrary)
			{
				SPReliabilityMonitorBase.WriteUsageTag(19510997U, "SPListFormNext - OFF because it's doclib New Mode", null, default(Guid), null, null);
				ULS.SendTraceTag(19510998U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - OFF because it's doclib New Mode");
				renderType = SPFile.ListPageRenderType.DocLibNewForm;
				return false;
			}
			ClientFormManager clientFormManager = null;
			if (!SPKillSwitch.IsActivated(ListFormWebPart.JSLinkSwitchtoClassicKillSwitch, "2/28/2017", "JSlink switching back to classic") && this.ClientRender && base.WebPartManager != null)
			{
				clientFormManager = new ClientFormManager(this.ItemContext, WebPart.ComputeWebPartQualifier(base.WebPartManager));
			}
			SPFieldCollection fields = this.list.Fields;
			foreach (object obj in fields)
			{
				SPField spfield = (SPField)obj;
				CSRListFieldIterator csrlistFieldIterator = new CSRListFieldIterator();
				if (csrlistFieldIterator.FieldEnabledForClientForm(spfield))
				{
					SPFieldBoolean spfieldBoolean = spfield as SPFieldBoolean;
					SPFieldCurrency spfieldCurrency = spfield as SPFieldCurrency;
					SPFieldChoice spfieldChoice = spfield as SPFieldChoice;
					SPFieldDateTime spfieldDateTime = spfield as SPFieldDateTime;
					SPFieldFile spfieldFile = spfield as SPFieldFile;
					SPFieldLookup spfieldLookup = spfield as SPFieldLookup;
					SPFieldMultiChoice spfieldMultiChoice = spfield as SPFieldMultiChoice;
					SPFieldMultiLineText spfieldMultiLineText = spfield as SPFieldMultiLineText;
					SPFieldNumber spfieldNumber = spfield as SPFieldNumber;
					SPFieldText spfieldText = spfield as SPFieldText;
					SPFieldUrl spfieldUrl = spfield as SPFieldUrl;
					SPFieldUser spfieldUser = spfield as SPFieldUser;
					bool flag3 = spfield.Type == SPFieldType.Attachments || spfield.IsTaxField || spfieldBoolean != null || spfieldChoice != null || spfieldCurrency != null || spfieldDateTime != null || spfieldFile != null || spfieldLookup != null || spfieldMultiChoice != null || (spfieldMultiLineText != null && (!spfieldMultiLineText.AppendOnly || !this.list.EnableVersioning)) || spfieldNumber != null || spfieldText != null || spfieldUser != null || spfieldUrl != null;
					if (!flag3)
					{
						string text = "ListFormWebPart ID={0}: Skipping redirect. Unsupported field type detected in the list: '{1}'";
						SPReliabilityMonitorBase.WriteUsageTag(19505236U, text, this.ID, default(Guid), null, null);
						ULS.SendTraceTag(19505237U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text, new object[] { this.ID, spfield.SchemaXml });
						renderType = SPFile.ListPageRenderType.UnsupportedFieldTypeInForm;
						return false;
					}
					string text2 = "ListFormWebPart ID={0}: Supported field type detected in the list: '{1}'";
					ULS.SendTraceTag(19800924U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2, new object[] { this.ID, spfield.SchemaXml });
					if (clientFormManager != null)
					{
						clientFormManager.RegisterFormField(spfield, SPContext.Current.FormContext.FormMode);
					}
				}
				else if (spfield.Type == SPFieldType.Invalid && !spfield.Hidden)
				{
					string text3 = "ListFormWebPart ID={0}: Skipping redirect. Invalid field type detected in the list: '{1}'";
					SPReliabilityMonitorBase.WriteUsageTag(19800925U, text3, this.ID, default(Guid), null, null);
					ULS.SendTraceTag(19800926U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text3, new object[] { this.ID, spfield.SchemaXml });
					renderType = SPFile.ListPageRenderType.InvalidFieldTypeInForm;
					return false;
				}
			}
			if (clientFormManager != null && !string.IsNullOrEmpty(clientFormManager.AllJSLinkFiles))
			{
				string[] array = clientFormManager.AllJSLinkFiles.Split(new char[] { '|' });
				foreach (string text4 in array)
				{
					string text5 = text4.ToLowerInvariant();
					if (Array.IndexOf<string>(ListFormWebPart.s_nativeJSLinks, text5) == -1)
					{
						renderType = SPFile.ListPageRenderType.CustomizedForm;
						return false;
					}
				}
			}
			return this.SetRenderParams(out clientScenarioName, out renderType);
		}

		// Token: 0x0601CBA5 RID: 117669 RVA: 0x009CC8A0 File Offset: 0x009CAAA0
		private bool SetRenderParams(out string clientScenarioName, out SPFile.ListPageRenderType renderType)
		{
			switch (SPContext.Current.FormContext.FormMode)
			{
			case SPControlMode.Display:
				clientScenarioName = "ListItemFormDisplay";
				goto IL_004C;
			case SPControlMode.Edit:
				clientScenarioName = "ListItemFormEdit";
				goto IL_004C;
			case SPControlMode.New:
				clientScenarioName = "ListItemFormNew";
				goto IL_004C;
			}
			clientScenarioName = null;
			renderType = SPFile.ListPageRenderType.InvalidControModeInForm;
			return false;
			IL_004C:
			renderType = SPFile.ListPageRenderType.Modern;
			return true;
		}

		// Token: 0x04017F1C RID: 98076
		private const string siteToken = "~site/";

		// Token: 0x04017F1D RID: 98077
		private const string siteCollectionToken = "~siteCollection/";

		// Token: 0x04017F1E RID: 98078
		private const string layoutsToken = "~layouts/";

		// Token: 0x04017F1F RID: 98079
		private const string siteLayoutsToken = "~siteLayouts/";

		// Token: 0x04017F20 RID: 98080
		private const string siteCollectionLayoutsToken = "~siteCollectionLayouts/";

		// Token: 0x04017F21 RID: 98081
		private const string listToken = "~list/";

		// Token: 0x04017F22 RID: 98082
		internal const string c_UsePowerAppsQueryParam = "pa";

		// Token: 0x04017F23 RID: 98083
		private bool needData = true;

		// Token: 0x04017F24 RID: 98084
		private bool fetchedDataTable;

		// Token: 0x04017F25 RID: 98085
		private DataTable dataTable;

		// Token: 0x04017F26 RID: 98086
		private SPList list;

		// Token: 0x04017F27 RID: 98087
		private SPForm form;

		// Token: 0x04017F28 RID: 98088
		private string formSchemaXML;

		// Token: 0x04017F29 RID: 98089
		private string listWeb;

		// Token: 0x04017F2A RID: 98090
		private string content;

		// Token: 0x04017F2B RID: 98091
		private SPViewFlags viewFlags;

		// Token: 0x04017F2C RID: 98092
		private bool hideWebPart;

		// Token: 0x04017F2D RID: 98093
		private string listName = "";

		// Token: 0x04017F2E RID: 98094
		private Guid listId = Guid.Empty;

		// Token: 0x04017F2F RID: 98095
		private int viewId;

		// Token: 0x04017F30 RID: 98096
		private string listTitle = "";

		// Token: 0x04017F31 RID: 98097
		private bool hideIfNoPermissions;

		// Token: 0x04017F32 RID: 98098
		private int listItemId;

		// Token: 0x04017F33 RID: 98099
		private SPContext itemContext;

		// Token: 0x04017F34 RID: 98100
		private bool disableInitialFocus;

		// Token: 0x04017F35 RID: 98101
		private string formPageUrl;

		// Token: 0x04017F36 RID: 98102
		private bool formPageUrlInitialized;

		// Token: 0x04017F37 RID: 98103
		private bool showToolbarWithRibbon;

		// Token: 0x04017F38 RID: 98104
		private string templateName;

		// Token: 0x04017F39 RID: 98105
		private ITemplate template;

		// Token: 0x04017F3A RID: 98106
		private string toolbar = "";

		// Token: 0x04017F3B RID: 98107
		private PAGETYPE pageType = PAGETYPE.PAGE_INVALID;

		// Token: 0x04017F3C RID: 98108
		private string renderedForm = "";

		// Token: 0x04017F3D RID: 98109
		private string jslink = "";

		// Token: 0x04017F3E RID: 98110
		private bool clientRender = true;

		// Token: 0x04017F3F RID: 98111
		private bool? disableClientRender;

		// Token: 0x04017F40 RID: 98112
		private CSRRenderMode renderMode;

		// Token: 0x04017F41 RID: 98113
		private ClientFormManager m_clientManager;

		// Token: 0x04017F42 RID: 98114
		private int interfacesRegistered;

		// Token: 0x04017F43 RID: 98115
		private int serverConnections;

		// Token: 0x04017F44 RID: 98116
		private ArrayList interfaces = new ArrayList();

		// Token: 0x04017F45 RID: 98117
		private ListFormRowProviderInterface rowProvider;

		// Token: 0x04017F46 RID: 98118
		private ArrayList trimmedRibbonId = new ArrayList();

		// Token: 0x04017F47 RID: 98119
		private NameValueCollection toolbarTrimmedRibbonIds;

		// Token: 0x04017F48 RID: 98120
		private static readonly Guid DipMinimizedKillSwitchId = new Guid("66a8a49f-26c1-41ea-bb9e-eb72d152f765");

		// Token: 0x04017F49 RID: 98121
		private static Regex s_LayoutsPageRegex = new Regex("_layouts/(\\d{2}/)?(.+$)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04017F4A RID: 98122
		private static string[] CSRRenderModeStrings = new string[] { "ListFormCSRStandard", "ListFormCSRServerRender", "ListFormCSRCustom" };

		// Token: 0x04017F4B RID: 98123
		private static List<CustomWebPartProperty> customLfwpProps = new List<CustomWebPartProperty>
		{
			new CustomWebPartProperty
			{
				PropertyName = "JSLink",
				PropertyDescription = "JSLinkDescription",
				Catetory = "Miscellaneous",
				RequiresDesignerPermission = true,
				propertyType = SPClientWebPartElement.ClientWebPartPropertyType.String,
				IsCSROnly = true
			},
			new CustomWebPartProperty
			{
				PropertyName = "CSRRenderMode",
				PropertyDescription = "CSRRenderModeDescription",
				Catetory = "Miscellaneous",
				RequiresDesignerPermission = true,
				propertyType = SPClientWebPartElement.ClientWebPartPropertyType.Enum,
				customEnum = new CustomEnumType(typeof(CSRRenderMode), ListFormWebPart.CSRRenderModeStrings),
				IsCSROnly = false,
				V14Hidden = true
			}
		};

		// Token: 0x04017F4C RID: 98124
		private string activateSolutionWarning;

		// Token: 0x04017F4D RID: 98125
		private string upgradeSolutionWarning;

		// Token: 0x04017F4E RID: 98126
		private string deactivateSolutionWarning;

		// Token: 0x04017F4F RID: 98127
		private static readonly Guid DipIFrameKillSwitch = new Guid("70152879-9349-4b8d-a816-ec1560ab26da");

		// Token: 0x04017F50 RID: 98128
		private static readonly Guid JSLinkSwitchtoClassicKillSwitch = new Guid("D4450A9A-CC52-4FA2-858B-97235D0C447D");

		// Token: 0x04017F51 RID: 98129
		private bool? csrQueryStringOverride;

		// Token: 0x04017F52 RID: 98130
		private bool? csrDisableForListType;

		// Token: 0x04017F53 RID: 98131
		private bool? csrDisableForVersionForm;

		// Token: 0x04017F54 RID: 98132
		private bool? csrDisableForContentType;

		// Token: 0x04017F55 RID: 98133
		private static SPContentTypeId EventCTId = new SPContentTypeId("0x0102");

		// Token: 0x04017F56 RID: 98134
		private static string[] s_nativeJSLinks = new string[] { "clienttemplates.js", "sp.ui.taxonomy.js", "sp.ui.rte.js(d)", "sp.taxonomy.js(d)", "scriptforwebtaggingui.js(d)" };

		// Token: 0x04017F57 RID: 98135
		internal static readonly Guid QueryStringParamForceModernKillSwitch = new Guid("740b38ee-ae31-4a0d-9acc-e3b9ca855539");

		// Token: 0x04017F58 RID: 98136
		internal static readonly Guid ForceModernWithPowerAppsAndCookie = new Guid("e85a5404-2072-4b7f-bda9-10d9b9cafed7");
	}
}
