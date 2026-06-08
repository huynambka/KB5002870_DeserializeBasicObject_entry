using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F66 RID: 12134
	[Designer(typeof(ToolPaneWebZoneDesigner))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ToolPane : EditorZoneBase, INamingContainer
	{
		// Token: 0x17009793 RID: 38803
		// (get) Token: 0x0601D69D RID: 120477 RVA: 0x00A1DDAF File Offset: 0x00A1BFAF
		private SPWebPartManager SPWebPartManager
		{
			get
			{
				return WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			}
		}

		// Token: 0x17009794 RID: 38804
		// (get) Token: 0x0601D69E RID: 120478 RVA: 0x00A1DDC1 File Offset: 0x00A1BFC1
		private SPWeb Web
		{
			get
			{
				return this._web;
			}
		}

		// Token: 0x17009795 RID: 38805
		// (get) Token: 0x0601D69F RID: 120479 RVA: 0x00A1DDC9 File Offset: 0x00A1BFC9
		private bool DownLevelRender
		{
			get
			{
				if (this.SPWebPartManager == null)
				{
					return SPWebPartManager.IsDownLevelRender(this.Context);
				}
				return this.SPWebPartManager.DownLevelRender;
			}
		}

		// Token: 0x17009796 RID: 38806
		// (get) Token: 0x0601D6A0 RID: 120480 RVA: 0x00A1DDEA File Offset: 0x00A1BFEA
		private bool IE50UpRender
		{
			get
			{
				if (this.SPWebPartManager == null)
				{
					return SPWebPartManager.IsIE50UpRender(this.Context);
				}
				return this.SPWebPartManager.IE50UpRender;
			}
		}

		// Token: 0x17009797 RID: 38807
		// (get) Token: 0x0601D6A1 RID: 120481 RVA: 0x00A1DE0B File Offset: 0x00A1C00B
		private string ToolPaneHeight
		{
			get
			{
				if (!this.DownLevelRender || this.InCustomToolPane)
				{
					return "auto";
				}
				return "460px";
			}
		}

		// Token: 0x17009798 RID: 38808
		// (get) Token: 0x0601D6A2 RID: 120482 RVA: 0x00A1DE28 File Offset: 0x00A1C028
		internal bool ToolPaneMaximized
		{
			get
			{
				return this._toolPaneMaximized;
			}
		}

		// Token: 0x17009799 RID: 38809
		// (get) Token: 0x0601D6A3 RID: 120483 RVA: 0x00A1DE30 File Offset: 0x00A1C030
		// (set) Token: 0x0601D6A4 RID: 120484 RVA: 0x00A1DE4C File Offset: 0x00A1C04C
		public bool NeedLayoutCanvas
		{
			get
			{
				return !this.InCustomToolPane && (this._needLayoutCanvas || this.CheckForLayoutCanvasView());
			}
			set
			{
				this._needLayoutCanvas = value;
			}
		}

		// Token: 0x1700979A RID: 38810
		// (get) Token: 0x0601D6A5 RID: 120485 RVA: 0x00A1DE55 File Offset: 0x00A1C055
		public bool InCustomToolPane
		{
			get
			{
				return this._inCustomToolPane;
			}
		}

		// Token: 0x1700979B RID: 38811
		// (get) Token: 0x0601D6A6 RID: 120486 RVA: 0x00A1DE5D File Offset: 0x00A1C05D
		public Button OK
		{
			get
			{
				return this._ok;
			}
		}

		// Token: 0x1700979C RID: 38812
		// (get) Token: 0x0601D6A7 RID: 120487 RVA: 0x00A1DE65 File Offset: 0x00A1C065
		public Button Cancel
		{
			get
			{
				return this._cancel;
			}
		}

		// Token: 0x1700979D RID: 38813
		// (get) Token: 0x0601D6A8 RID: 120488 RVA: 0x00A1DE6D File Offset: 0x00A1C06D
		public Button Apply
		{
			get
			{
				return this._apply;
			}
		}

		// Token: 0x1700979E RID: 38814
		// (get) Token: 0x0601D6A9 RID: 120489 RVA: 0x00A1DE75 File Offset: 0x00A1C075
		internal Button Add
		{
			get
			{
				return this._add;
			}
		}

		// Token: 0x1700979F RID: 38815
		// (get) Token: 0x0601D6AA RID: 120490 RVA: 0x00A1DE80 File Offset: 0x00A1C080
		public PlaceHolder CommandUI
		{
			get
			{
				if (this._commandUI != null)
				{
					return this._commandUI;
				}
				return this._commandUI = new PlaceHolder();
			}
		}

		// Token: 0x170097A0 RID: 38816
		// (get) Token: 0x0601D6AB RID: 120491 RVA: 0x00A1DEAC File Offset: 0x00A1C0AC
		public PlaceHolder NotifyUI
		{
			get
			{
				if (this._notifyUI != null)
				{
					return this._notifyUI;
				}
				return this._notifyUI = new PlaceHolder();
			}
		}

		// Token: 0x170097A1 RID: 38817
		// (get) Token: 0x0601D6AC RID: 120492 RVA: 0x00A1DED8 File Offset: 0x00A1C0D8
		public ArrayList FixedAreas
		{
			get
			{
				if (this._fixedAreas != null)
				{
					return this._fixedAreas;
				}
				return this._fixedAreas = new ArrayList();
			}
		}

		// Token: 0x170097A2 RID: 38818
		// (get) Token: 0x0601D6AD RID: 120493 RVA: 0x00A1DF02 File Offset: 0x00A1C102
		public ArrayList ToolParts
		{
			get
			{
				return (ArrayList)this._toolPartList.Clone();
			}
		}

		// Token: 0x170097A3 RID: 38819
		// (get) Token: 0x0601D6AE RID: 120494 RVA: 0x00A1DF14 File Offset: 0x00A1C114
		internal ArrayList ButtonList
		{
			get
			{
				return this._buttonList;
			}
		}

		// Token: 0x170097A4 RID: 38820
		// (get) Token: 0x0601D6AF RID: 120495 RVA: 0x00A1DF1C File Offset: 0x00A1C11C
		// (set) Token: 0x0601D6B0 RID: 120496 RVA: 0x00A1DF24 File Offset: 0x00A1C124
		public ToolPane.ToolPaneView View
		{
			get
			{
				return this._view;
			}
			set
			{
				this.SPWebPartManager.DisplayMode = ToolPane.conversionTable.GetDisplayMode(value);
			}
		}

		// Token: 0x0601D6B1 RID: 120497 RVA: 0x00A1DF3C File Offset: 0x00A1C13C
		private bool InDesignMode()
		{
			return base.DesignMode;
		}

		// Token: 0x0601D6B2 RID: 120498 RVA: 0x00A1DF44 File Offset: 0x00A1C144
		internal void OnDisplayModeChanging(object sender, WebPartDisplayModeCancelEventArgs e)
		{
			if (this._viewLocked)
			{
				throw new InvalidOperationException();
			}
			ToolPane.ViewChangeEventArgs e2 = new ToolPane.ViewChangeEventArgs(this._view);
			this.OnViewChanging(e2);
		}

		// Token: 0x0601D6B3 RID: 120499 RVA: 0x00A1DF74 File Offset: 0x00A1C174
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnSelectedWebPartChanged(object sender, WebPartEventArgs e)
		{
			if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
			{
				base.InvalidateEditorParts();
				if (e.WebPart != null)
				{
					this.EnsureChildControls();
					for (int i = 0; i < base.EditorParts.Count; i++)
					{
						EditorPart editorPart = base.EditorParts[i];
						if (!(editorPart is ToolPart))
						{
							editorPart.SyncChanges();
						}
					}
				}
			}
		}

		// Token: 0x0601D6B4 RID: 120500 RVA: 0x00A1DFEC File Offset: 0x00A1C1EC
		internal void SetErrorIfSelectedPartNull(WebPart aspPart)
		{
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
			{
				this.ErrorText = WebPartPageResource.GetString("ToolPaneCustomViewError");
				return;
			}
			if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
			{
				if (!this.InCustomToolPane)
				{
					this.SetErrorTextNoEncode(WebPartPageResource.GetString("ToolPaneMustSelectWebPart", new object[] { Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlUrlAttributeEncode(SPAlternateUrl.ContextUri.OriginalString) }));
					return;
				}
				if (string.IsNullOrEmpty(this.ErrorText))
				{
					this.ErrorText = WebPartPageResource.GetString("CannotDeserialize");
				}
			}
		}

		// Token: 0x0601D6B5 RID: 120501 RVA: 0x00A1E090 File Offset: 0x00A1C290
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnDisplayModeChanged(object sender, WebPartDisplayModeEventArgs e)
		{
			base.OnDisplayModeChanged(sender, e);
			this._view = ToolPane.conversionTable.GetToolPaneView(this.SPWebPartManager.DisplayMode);
			ToolPane.ViewChangeEventArgs e2 = new ToolPane.ViewChangeEventArgs(this._view);
			this.OnViewChanged(e2);
		}

		// Token: 0x170097A5 RID: 38821
		// (get) Token: 0x0601D6B6 RID: 120502 RVA: 0x00A1E0D4 File Offset: 0x00A1C2D4
		internal HtmlForm ParentForm
		{
			get
			{
				Control control = this.Parent;
				while (control != null && !(control is HtmlForm))
				{
					control = control.Parent;
				}
				return control as HtmlForm;
			}
		}

		// Token: 0x170097A6 RID: 38822
		// (get) Token: 0x0601D6B7 RID: 120503 RVA: 0x00A1E102 File Offset: 0x00A1C302
		// (set) Token: 0x0601D6B8 RID: 120504 RVA: 0x00A1E10C File Offset: 0x00A1C30C
		public override string ErrorText
		{
			get
			{
				return this._errorText;
			}
			set
			{
				this._errorText = value;
				if (this.SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode)
				{
					ToolPane.ErrorEventArgs e = new ToolPane.ErrorEventArgs(value);
					this.OnErrorOccurred(e);
				}
				this._encodeErrorText = true;
			}
		}

		// Token: 0x170097A7 RID: 38823
		// (get) Token: 0x0601D6B9 RID: 120505 RVA: 0x00A1E147 File Offset: 0x00A1C347
		// (set) Token: 0x0601D6BA RID: 120506 RVA: 0x00A1E14F File Offset: 0x00A1C34F
		public bool EncodeErrorText
		{
			get
			{
				return this._encodeErrorText;
			}
			set
			{
				this._encodeErrorText = value;
			}
		}

		// Token: 0x0601D6BB RID: 120507 RVA: 0x00A1E158 File Offset: 0x00A1C358
		private void SetErrorTextNoEncode(string errorMessage)
		{
			this.ErrorText = errorMessage;
			this._encodeErrorText = false;
		}

		// Token: 0x170097A8 RID: 38824
		// (get) Token: 0x0601D6BC RID: 120508 RVA: 0x00A1E168 File Offset: 0x00A1C368
		public WebPart SelectedWebPart
		{
			get
			{
				return this.SelectedAspWebPart as WebPart;
			}
		}

		// Token: 0x170097A9 RID: 38825
		// (get) Token: 0x0601D6BD RID: 120509 RVA: 0x00A1E178 File Offset: 0x00A1C378
		internal WebPart SelectedAspWebPart
		{
			get
			{
				if (!this._selectedWebPartSet)
				{
					this._selectedWebPartSet = true;
					if (this.InCustomToolPane && this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
					{
						if (this.frontPageWebPart == null)
						{
							try
							{
								string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOTlPn_Uri", SPRequestParameterSource.Form);
								if (value != null && value.Length > 0)
								{
									this.frontPageUri = new Uri(value);
								}
							}
							catch (Exception)
							{
								this._errorText = WebPartPageResource.GetString("CantLoadWebPartIntranet");
								this._selectedWebPart = null;
								return this._selectedWebPart;
							}
							MarkupProperties partPreviewAndPropertiesFromMarkup = ToolPane.GetPartPreviewAndPropertiesFromMarkup(this.frontPageUri, SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOTlPn_DWP", SPRequestParameterSource.Form), false, this.SPWebPartManager, this.SPWebPartManager.Web, MarkupOption.None, false, false, ref this.frontPageWebPart, ref this.frontPageMarkupStorageKey, ref this.frontPageZoneId, ref this.frontPageWebPartImporter, ref this.frontPageRegisterDirectiveList, ref this.frontPageServerDocumentDesigner, false);
							this._errorText = partPreviewAndPropertiesFromMarkup.Error;
							if (this.frontPageWebPart != null)
							{
								this.ProcessFrontPagePart(this.frontPageWebPart);
							}
						}
						IL_0112:
						this._selectedWebPart = this.frontPageWebPart;
					}
					else if (!this.InCustomToolPane)
					{
						if (this.SPWebPartManager.ForWebPartRender)
						{
							if (this.SPWebPartManager.WebParts.Count > 0)
							{
								this._selectedWebPart = this.SPWebPartManager.WebParts[0];
							}
							else
							{
								this._selectedWebPartSet = false;
							}
						}
						else
						{
							this._selectedWebPart = this.SPWebPartManager.FindWebPartByEitherID(ToolPane.GetSelectedWebPartId(this.Page));
						}
					}
				}
				return this._selectedWebPart;
			}
		}

		// Token: 0x0601D6BE RID: 120510 RVA: 0x00A1E324 File Offset: 0x00A1C524
		private static string AddDummyZoneToMWD(string zoneID, IServerDocumentDesigner documentDesigner, out IServerElementDesigner elementDesigner)
		{
			if (string.IsNullOrEmpty(zoneID))
			{
				zoneID = "wpz" + ToolPane.dummyZoneInc++;
			}
			elementDesigner = documentDesigner.AddControlToZone(new WebPartZone
			{
				ID = zoneID
			}, string.Empty, false);
			return zoneID;
		}

		// Token: 0x0601D6BF RID: 120511 RVA: 0x00A1E374 File Offset: 0x00A1C574
		internal static MarkupProperties GetPartPreviewAndPropertiesFromMarkup(Uri pageUri, string webPartMarkup, bool clearConnections, SPWebPartManager manager, SPWeb web, MarkupOption markupOption, bool bConvertWebPartFormatBehavior, bool prependRegisterDirectivesToMarkup, ref WebPart frontPagePart, ref string markupStorageKey, ref string frontPageZoneId, ref WebPartImporter webPartImporter, ref List<RegisterDirectiveData> registerDirectiveDataList, ref IServerDocumentDesigner documentDesigner, bool blockPropertyTraversal = false)
		{
			MarkupProperties markupProperties = new MarkupProperties();
			frontPagePart = null;
			markupStorageKey = null;
			bool flag = false;
			WebPart webPart = null;
			Exception ex = null;
			Exception ex2 = null;
			documentDesigner = null;
			try
			{
				StringReader stringReader = new StringReader(HttpUtility.HtmlDecode(webPartMarkup));
				XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
				{
					IgnoreComments = true,
					DtdProcessing = DtdProcessing.Prohibit
				});
				webPartImporter = WebPartImporter.Import(manager, xmlReader, clearConnections, pageUri, web);
				WebPart importedWebPart = webPartImporter.ImportedWebPart;
				frontPagePart = importedWebPart;
				flag = true;
				if (importedWebPart != null)
				{
					if (bConvertWebPartFormatBehavior)
					{
						if (webPartImporter.Extension == ImportExtension.WebPart)
						{
							if (SPWebPartManager.GetEffectiveWebPartType(importedWebPart.GetType(), SerializationTarget.Store) == EffectiveWebPartType.SharePoint)
							{
								ex = new WebPartPageUserException(WebPartPageResource.GetString("WebPartFormatInvalidForType"));
							}
							else if (markupOption != MarkupOption.None)
							{
								markupProperties = ToolPane.GetPropertiesUsingMWD(pageUri, manager, markupOption, prependRegisterDirectivesToMarkup, importedWebPart, ref markupStorageKey, ref frontPageZoneId, ref documentDesigner);
							}
						}
						else if (markupOption != MarkupOption.None)
						{
							if (SPWebPartManager.GetEffectiveWebPartType(importedWebPart.GetType(), SerializationTarget.Designer) == EffectiveWebPartType.SharePoint)
							{
								markupProperties = ToolPane.GetPropertiesUsingImporter(markupOption, importedWebPart, webPartImporter);
							}
							else
							{
								markupProperties = ToolPane.GetPropertiesUsingMWD(pageUri, manager, markupOption, prependRegisterDirectivesToMarkup, importedWebPart, ref markupStorageKey, ref frontPageZoneId, ref documentDesigner);
							}
						}
					}
					else if (webPartImporter.Extension == ImportExtension.WebPart)
					{
						ex = new WebPartPageUserException(WebPartPageResource.GetString("WebPartFormatInvalidForType"));
					}
					else
					{
						markupProperties = ToolPane.GetPropertiesUsingImporter(markupOption, importedWebPart, webPartImporter);
					}
				}
				else
				{
					webPartImporter = null;
				}
			}
			catch (Exception ex3)
			{
				ex = ex3;
				frontPagePart = null;
				webPartImporter = null;
			}
			bool flag2 = true;
			if (frontPagePart != null && ex == null)
			{
				return markupProperties;
			}
			try
			{
				string text = webPartMarkup.Trim();
				if (!text.StartsWith("<%"))
				{
					flag2 = false;
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartMarkupNotDeserialized"));
				}
				ServerElementMarkupSource serverElementMarkupSource = new ServerElementMarkupSource(text);
				ToolPane.ParseRegisterDirectives(serverElementMarkupSource.RegisterDirectiveBlob, pageUri, ref registerDirectiveDataList);
				if (!serverElementMarkupSource.TagParser.ParseAttributes())
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartMarkupNotDeserialized"));
				}
				if (serverElementMarkupSource.TagParser.Attributes.Contains("__MarkupType") && string.Compare((string)serverElementMarkupSource.TagParser.Attributes["__MarkupType"], "xmlmarkup", true, CultureInfo.InvariantCulture) == 0)
				{
					webPartImporter = null;
					frontPagePart = null;
					throw new WebPartPageUserException(WebPartPageResource.GetString("IncorrectMarkupTypeSpecified"));
				}
				if (serverElementMarkupSource.TagParser.Attributes.Contains("__WebPartId"))
				{
					markupStorageKey = (string)serverElementMarkupSource.TagParser.Attributes["__WebPartId"];
				}
				if (serverElementMarkupSource.TagParser.Attributes.Contains("__designer:Values"))
				{
					StringBuilder stringBuilder = new StringBuilder();
					string text2 = serverElementMarkupSource.WebPartMarkup.Substring(serverElementMarkupSource.TagParser.EndPos + 1, serverElementMarkupSource.WebPartMarkup.Length - serverElementMarkupSource.TagParser.EndPos - 1);
					serverElementMarkupSource.TagParser.RemoveAttribute("__designer:Values");
					if (serverElementMarkupSource.TagParser.IsEmpty)
					{
						stringBuilder.Append(serverElementMarkupSource.TagParser.BeginTagText);
					}
					else
					{
						stringBuilder.Append(serverElementMarkupSource.TagParser.TagText);
					}
					if (serverElementMarkupSource.TagParser.IsEmpty)
					{
						stringBuilder.Append(serverElementMarkupSource.TagParser.EndTagText);
					}
					stringBuilder.Append(text2);
					serverElementMarkupSource.WebPartMarkup = stringBuilder.ToString();
				}
				ServerWebApplication serverWebApplication = new ServerWebApplication(manager.Web, manager.LimitedWebPartManager, pageUri);
				documentDesigner = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, manager.Web, pageUri.AbsolutePath, registerDirectiveDataList, markupOption, serverWebApplication);
				IServerElementDesigner serverElementDesigner = null;
				string text3 = ToolPane.AddDummyZoneToMWD(null, documentDesigner, out serverElementDesigner);
				IServerElementDesigner serverElementDesigner2 = ((IServerNestableDocumentDesigner)documentDesigner).CreateNestedElementDesigner(serverElementMarkupSource, serverElementDesigner, 0, true, blockPropertyTraversal);
				documentDesigner.OnLoadComplete(false);
				webPart = serverElementDesigner2.Control as WebPart;
				markupProperties = ToolPane.GetMarkupProperties(serverElementDesigner2, serverElementMarkupSource, markupStorageKey, markupOption);
				if (prependRegisterDirectivesToMarkup)
				{
					markupProperties.Properties = ToolPane.PrependRegisterDirectivesToMarkup(documentDesigner, markupProperties.Properties);
				}
				frontPageZoneId = text3;
				if (webPart is WebPart)
				{
					((WebPart)webPart).PromoteStateIntoAspWebPart(manager, null);
				}
			}
			catch (Exception ex4)
			{
				ex2 = ex4;
			}
			if (webPart == null)
			{
				Exception ex5;
				if (flag && ex != null)
				{
					ex5 = ex;
				}
				else if (flag2 && ex2 != null)
				{
					ex5 = ex2;
				}
				else if (ex != null)
				{
					ex5 = ex;
				}
				else
				{
					ex5 = ex2;
				}
				Exception ex6;
				markupProperties.Error = SPUtility.GetErrorMessageFromException(ex5, true, WebPartPageResource.GetString("GenericErrorText"), out ex6);
				frontPagePart = null;
				webPartImporter = null;
			}
			else
			{
				frontPagePart = webPart;
				webPartImporter = null;
			}
			return markupProperties;
		}

		// Token: 0x0601D6C0 RID: 120512 RVA: 0x00A1E7F8 File Offset: 0x00A1C9F8
		private static MarkupProperties GetPropertiesUsingImporter(MarkupOption markupOption, WebPart frontPagePart, WebPartImporter webPartImporter)
		{
			MarkupProperties markupProperties = new MarkupProperties();
			if (markupOption.ShouldGetProperties())
			{
				markupProperties.Properties = webPartImporter.CreateDwp();
			}
			if (markupOption.ShouldGetPreview())
			{
				markupProperties.Preview = ((WebPart)frontPagePart).GetFullDesignTimeHtml();
			}
			return markupProperties;
		}

		// Token: 0x0601D6C1 RID: 120513 RVA: 0x00A1E83C File Offset: 0x00A1CA3C
		private static MarkupProperties GetPropertiesUsingMWD(Uri pageUri, SPWebPartManager manager, MarkupOption markupOption, bool prependRegisterDirectivesToMarkup, WebPart frontPagePart, ref string markupStorageKey, ref string frontPageZoneId, ref IServerDocumentDesigner documentDesigner)
		{
			MarkupProperties markupProperties = new MarkupProperties();
			ServerWebApplication serverWebApplication = new ServerWebApplication(manager.Web, manager.LimitedWebPartManager, pageUri);
			documentDesigner = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, manager.Web, pageUri.AbsolutePath, null, markupOption, serverWebApplication);
			IServerElementDesigner serverElementDesigner = null;
			if (frontPagePart is WebPart)
			{
				((WebPart)frontPagePart)._serializeAll = true;
				TypeDescriptor.AddAttributes(frontPagePart, new Attribute[]
				{
					new ParseChildrenAttribute(true)
				});
			}
			string text = ToolPane.AddDummyZoneToMWD(null, documentDesigner, out serverElementDesigner);
			markupStorageKey = Guid.NewGuid().ToString("B");
			IServerElementDesigner serverElementDesigner2 = documentDesigner.AddControlToZone(frontPagePart, text, true);
			documentDesigner.OnLoadComplete(false);
			markupProperties = ToolPane.GetMarkupProperties(serverElementDesigner2, null, markupStorageKey, markupOption);
			if (prependRegisterDirectivesToMarkup)
			{
				markupProperties.Properties = ToolPane.PrependRegisterDirectivesToMarkup(documentDesigner, markupProperties.Properties);
			}
			frontPageZoneId = text;
			return markupProperties;
		}

		// Token: 0x0601D6C2 RID: 120514 RVA: 0x00A1E918 File Offset: 0x00A1CB18
		internal static MarkupProperties GetMarkupPropertiesFromPart(Uri pageUri, WebPart webPart, string frontPageMarkupStorageKey, string frontPageZoneId, WebPartImporter webPartImporter, List<RegisterDirectiveData> registerDirectiveDataList, bool prependRegisterDirectivesToMarkup, SPWebPartManager manager, SPWeb web)
		{
			MarkupProperties markupProperties = new MarkupProperties();
			if (SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) != EffectiveWebPartType.AspNet && webPartImporter != null)
			{
				markupProperties.Properties = webPartImporter.CreateDwp();
				markupProperties.Preview = ((WebPart)webPart).GetFullDesignTimeHtml();
				markupProperties.Error = string.Empty;
			}
			else
			{
				IServerElementDesigner serverElementDesigner = null;
				IServerDocumentDesigner serverDocumentDesigner = null;
				try
				{
					ServerWebApplication serverWebApplication = new ServerWebApplication(manager.Web, manager.LimitedWebPartManager, pageUri);
					serverDocumentDesigner = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, manager.Web, pageUri.AbsolutePath, registerDirectiveDataList, MarkupOption.PreviewAndProperties, serverWebApplication);
					if (webPart is WebPart)
					{
						((WebPart)webPart)._serializeAll = true;
						TypeDescriptor.AddAttributes(webPart, new Attribute[]
						{
							new ParseChildrenAttribute(true)
						});
					}
					manager.RemoveWebPartFromControlCollection(webPart);
					string text = ToolPane.AddDummyZoneToMWD(frontPageZoneId, serverDocumentDesigner, out serverElementDesigner);
					IServerElementDesigner serverElementDesigner2 = serverDocumentDesigner.AddControlToZone(webPart, text, true);
					serverDocumentDesigner.OnLoadComplete(false);
					markupProperties = ToolPane.GetMarkupProperties(serverElementDesigner2, null, frontPageMarkupStorageKey, MarkupOption.PreviewAndProperties);
					frontPageZoneId = text;
					if (prependRegisterDirectivesToMarkup)
					{
						markupProperties.Properties = ToolPane.PrependRegisterDirectivesToMarkup(serverDocumentDesigner, markupProperties.Properties);
					}
				}
				catch (Exception ex)
				{
					Exception ex2;
					markupProperties.Error = SPUtility.GetErrorMessageFromException(ex, true, WebPartPageResource.GetString("GenericErrorText"), out ex2);
				}
				finally
				{
					if (serverDocumentDesigner != null)
					{
						serverDocumentDesigner.Destroy();
					}
				}
			}
			return markupProperties;
		}

		// Token: 0x0601D6C3 RID: 120515 RVA: 0x00A1EA70 File Offset: 0x00A1CC70
		private static MarkupProperties GetMarkupProperties(IServerElementDesigner elementDesigner, ServerElementMarkupSource serverElementMarkupSource, string markupStorageKey, MarkupOption markupOption)
		{
			MarkupProperties markupProperties = new MarkupProperties();
			TagParser tagParser;
			string text;
			if (serverElementMarkupSource != null)
			{
				tagParser = serverElementMarkupSource.TagParser;
				text = serverElementMarkupSource.MarkupAfterTag;
			}
			else
			{
				string outerHtml = elementDesigner.Markup.OuterHtml;
				tagParser = new TagParser(outerHtml, 0);
				text = EditingPageParser.GetMarkupAfterTag(outerHtml, tagParser);
			}
			if (tagParser.ParseName() && tagParser.ParseAttributes())
			{
				if (markupOption.ShouldGetPreview())
				{
					markupProperties.Preview = HttpUtility.HtmlDecode((string)tagParser.Attributes["__designer:Preview"]);
					if (markupProperties.Preview == null)
					{
						markupProperties.Preview = string.Empty;
					}
				}
				markupProperties.Error = HttpUtility.HtmlDecode((string)tagParser.Attributes["__designer:Error"]);
				if (markupProperties.Error == null)
				{
					markupProperties.Error = string.Empty;
				}
			}
			if (!markupOption.ShouldGetProperties())
			{
				return markupProperties;
			}
			EditingPageParser.AddAttributesToMarkup(tagParser, elementDesigner.Control, !string.IsNullOrEmpty(markupStorageKey), markupStorageKey, null);
			markupProperties.Properties = tagParser.TagText + text;
			return markupProperties;
		}

		// Token: 0x0601D6C4 RID: 120516 RVA: 0x00A1EB68 File Offset: 0x00A1CD68
		private static string PrependRegisterDirectivesToMarkup(IServerDocumentDesigner serverDocumentDesigner, string properties)
		{
			StringWriter stringWriter = null;
			if (!string.IsNullOrEmpty(properties))
			{
				try
				{
					stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					RegisterDirectiveManager registerDirectiveManager = serverDocumentDesigner.GetRegisterDirectiveManager();
					if (registerDirectiveManager != null)
					{
						registerDirectiveManager.AllDirectives.GetHtml(stringWriter, false, false);
						string text = stringWriter.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							properties = properties.Insert(0, text);
						}
					}
				}
				finally
				{
					if (stringWriter != null)
					{
						stringWriter.Dispose();
					}
				}
			}
			return properties;
		}

		// Token: 0x0601D6C5 RID: 120517 RVA: 0x00A1EBD8 File Offset: 0x00A1CDD8
		private static void ParseRegisterDirectives(string registerDirectivesBlob, Uri pageUri, ref List<RegisterDirectiveData> registerDirectiveDataList)
		{
			List<string> list = new List<string>();
			registerDirectiveDataList = new List<RegisterDirectiveData>();
			int length = registerDirectivesBlob.Length;
			int num = 0;
			do
			{
				int num2 = num;
				if (num + 1 >= length || registerDirectivesBlob[num] != '<' || registerDirectivesBlob[num + 1] != '%')
				{
					break;
				}
				num += 2;
				while (num + 1 < length && (registerDirectivesBlob[num] != '%' || registerDirectivesBlob[num + 1] != '>'))
				{
					num++;
				}
				if (num + 1 >= length)
				{
					break;
				}
				list.Add(registerDirectivesBlob.Substring(num2, num + 2 - num2));
				num += 2;
				while (num < length && char.IsWhiteSpace(registerDirectivesBlob[num]))
				{
					num++;
				}
			}
			while (num < length);
			foreach (string text in list)
			{
				TagParser tagParser = new TagParser(text, 0);
				RegisterDirectiveSuffix registerDirectiveSuffix = null;
				string text2 = null;
				if (tagParser.IsDirective && tagParser.ParseName() && tagParser.CompareName("register") == 0 && tagParser.ParseAttributes())
				{
					registerDirectiveSuffix = PageParser.GetRegisterDirectiveSuffix(tagParser.Attributes, pageUri, ref text2);
				}
				if (registerDirectiveSuffix == null || text2 == null)
				{
					throw new WebPartPageUserException("CannotParseRegisterDirective");
				}
				registerDirectiveDataList.Add(new RegisterDirectiveData(text2, registerDirectiveSuffix));
			}
		}

		// Token: 0x0601D6C6 RID: 120518 RVA: 0x00A1ED24 File Offset: 0x00A1CF24
		private void ProcessFrontPagePart(WebPart webPart)
		{
			if (string.IsNullOrEmpty(webPart.ID))
			{
				webPart.ID = Utility.StorageKeyToID(Guid.NewGuid());
			}
			WSSProps.SetIgnoreLayoutLocked(webPart, true, this.SPWebPartManager.AttachedProperties);
			WebPartZone webPartZone = this.SPWebPartManager.FindZoneByID("ImportedPartZone");
			this.SPWebPartManager.AddWebPartToControlCollection(webPart);
			if (webPart is WebPart && !string.IsNullOrEmpty(((WebPart)webPart).ZoneID))
			{
				webPartZone.ID = ((WebPart)webPart).ZoneID;
			}
			this.SPWebPartManager.SetZoneID(webPart, webPartZone.ID, false);
			webPartZone.Visible = false;
		}

		// Token: 0x170097AA RID: 38826
		// (get) Token: 0x0601D6C7 RID: 120519 RVA: 0x00A1EDC2 File Offset: 0x00A1CFC2
		protected override bool Display
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x0601D6C8 RID: 120520 RVA: 0x00A1EDC8 File Offset: 0x00A1CFC8
		internal static bool AllowDisplayModeForPage(Page page, WebPartDisplayMode displayMode)
		{
			bool flag = false;
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
			if (displayMode == WebPartManager.BrowseDisplayMode)
			{
				return true;
			}
			if (spwebPartManager.BrowserType != BrowserType.Type3 && (!spwebPartManager.ViewMode || displayMode == SPWebPartManager.NavigationDisplayMode || displayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode))
			{
				if (displayMode == WebPartManager.DesignDisplayMode)
				{
					flag = true;
				}
				else if ((page is WebPartPage && spwebPartManager.Zones != null && spwebPartManager.Zones.Count > 0) || (!(page is WebPartPage) && spwebPartManager.toolPane != null))
				{
					if (displayMode == WebPartManager.EditDisplayMode)
					{
						flag = true;
					}
					else if (displayMode == WebPartManager.CatalogDisplayMode || displayMode == SPWebPartManager.GallerySearchDisplayMode || displayMode == SPWebPartManager.ImportDisplayMode)
					{
						flag = Utility.CheckForCustomToolpane(page) || spwebPartManager.CustomizationMode || spwebPartManager.CanAddDeleteWebParts;
					}
					else if (displayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
					{
						flag = spwebPartManager.DownLevelRender;
					}
					else if (displayMode == SPWebPartManager.NavigationDisplayMode)
					{
						flag = spwebPartManager.ValidZonesForSettings && spwebPartManager.DownLevelRender;
					}
					else if (displayMode == SPWebPartManager.ExtensibleViewDisplayMode || displayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601D6C9 RID: 120521 RVA: 0x00A1EED4 File Offset: 0x00A1D0D4
		internal bool IsSelectedWebPart(WebPart part)
		{
			return (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode) && part == this.SelectedAspWebPart;
		}

		// Token: 0x170097AB RID: 38827
		// (get) Token: 0x0601D6CA RID: 120522 RVA: 0x00A1EF28 File Offset: 0x00A1D128
		public WebPartZone SelectedZone
		{
			get
			{
				return ToolPane.GetSelectedZone(this.ZoneChooser, this.SPWebPartManager);
			}
		}

		// Token: 0x140000D3 RID: 211
		// (add) Token: 0x0601D6CB RID: 120523 RVA: 0x00A1EF3C File Offset: 0x00A1D13C
		// (remove) Token: 0x0601D6CC RID: 120524 RVA: 0x00A1EF74 File Offset: 0x00A1D174
		public event ToolPane.ErrorOccurredEventHandler ErrorOccurred;

		// Token: 0x0601D6CD RID: 120525 RVA: 0x00A1EFA9 File Offset: 0x00A1D1A9
		private void OnErrorOccurred(ToolPane.ErrorEventArgs e)
		{
			if (this.ErrorOccurred != null)
			{
				this.ErrorOccurred(this, e);
			}
		}

		// Token: 0x140000D4 RID: 212
		// (add) Token: 0x0601D6CE RID: 120526 RVA: 0x00A1EFC0 File Offset: 0x00A1D1C0
		// (remove) Token: 0x0601D6CF RID: 120527 RVA: 0x00A1EFF8 File Offset: 0x00A1D1F8
		public event ToolPane.ViewChangeEventHandler ViewChanging;

		// Token: 0x0601D6D0 RID: 120528 RVA: 0x00A1F02D File Offset: 0x00A1D22D
		private void OnViewChanging(ToolPane.ViewChangeEventArgs e)
		{
			if (this.ViewChanging != null)
			{
				this.ViewChanging(this, e);
			}
		}

		// Token: 0x140000D5 RID: 213
		// (add) Token: 0x0601D6D1 RID: 120529 RVA: 0x00A1F044 File Offset: 0x00A1D244
		// (remove) Token: 0x0601D6D2 RID: 120530 RVA: 0x00A1F07C File Offset: 0x00A1D27C
		public event ToolPane.ViewChangeEventHandler ViewChanged;

		// Token: 0x0601D6D3 RID: 120531 RVA: 0x00A1F0B1 File Offset: 0x00A1D2B1
		private void OnViewChanged(ToolPane.ViewChangeEventArgs e)
		{
			if (this.ViewChanged != null)
			{
				this.ViewChanged(this, e);
			}
		}

		// Token: 0x0601D6D4 RID: 120532 RVA: 0x00A1F0C8 File Offset: 0x00A1D2C8
		internal static WebPartZone GetSelectedZone(DropDownList zoneChooser, SPWebPartManager spWebPartManager)
		{
			WebPartZone webPartZone = null;
			if (zoneChooser != null && zoneChooser.SelectedItem != null && spWebPartManager.WebPartZones != null && spWebPartManager.WebPartZones.Count > 0)
			{
				string text = Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlDecode(zoneChooser.SelectedItem.Value);
				foreach (object obj in spWebPartManager.WebPartZones)
				{
					WebPartZone webPartZone2 = (WebPartZone)obj;
					if (webPartZone2.ID == text)
					{
						webPartZone = webPartZone2;
						break;
					}
				}
			}
			return webPartZone;
		}

		// Token: 0x170097AC RID: 38828
		// (get) Token: 0x0601D6D5 RID: 120533 RVA: 0x00A1F164 File Offset: 0x00A1D364
		// (set) Token: 0x0601D6D6 RID: 120534 RVA: 0x00A1F16C File Offset: 0x00A1D36C
		public override Unit Width
		{
			get
			{
				return this._width;
			}
			set
			{
				this._width = value;
			}
		}

		// Token: 0x0601D6D7 RID: 120535 RVA: 0x00A1F178 File Offset: 0x00A1D378
		public void InsertToolPart(int index, ToolPart tp)
		{
			if (index < 0 || tp == null)
			{
				throw new ArgumentException();
			}
			if (!this._safeToAddRemoveToolParts || (this.SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode && this.SPWebPartManager.DisplayMode != WebPartManager.EditDisplayMode))
			{
				throw new InvalidOperationException();
			}
			if (index < this._toolPartList.Count)
			{
				this._toolPartList.Insert(index, tp);
			}
			else
			{
				this._toolPartList.Add(tp);
			}
			if (base.ChildControlsCreated)
			{
				this.Controls.Add(tp);
			}
		}

		// Token: 0x0601D6D8 RID: 120536 RVA: 0x00A1F202 File Offset: 0x00A1D402
		public void RemoveToolPart(ToolPart tp)
		{
			if (!this._safeToAddRemoveToolParts)
			{
				throw new InvalidOperationException();
			}
			this._toolPartList.Remove(tp);
			if (base.ChildControlsCreated)
			{
				this.Controls.Remove(tp);
			}
		}

		// Token: 0x170097AD RID: 38829
		// (get) Token: 0x0601D6D9 RID: 120537 RVA: 0x00A1F234 File Offset: 0x00A1D434
		private bool IsCaptionPresent
		{
			get
			{
				using (IEnumerator enumerator = this._areas.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if ((ToolPane.ToolPaneArea)enumerator.Current == ToolPane.ToolPaneArea.Caption)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x0601D6DA RID: 120538 RVA: 0x00A1F290 File Offset: 0x00A1D490
		public ToolPane()
		{
			this._web = SPControl.GetContextWeb(HttpContext.Current);
			this.ID = "MSOTlPn_EditorZone";
			base.Unload += this.UnRegisterToolPane;
		}

		// Token: 0x0601D6DB RID: 120539 RVA: 0x00A1F30C File Offset: 0x00A1D50C
		internal void SetErrorDisplayModeIfRequired()
		{
			if (this.SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode && !string.IsNullOrEmpty(this.ErrorText) && this._toolPartList.Count < 1)
			{
				string errorText = this.ErrorText;
				bool encodeErrorText = this._encodeErrorText;
				this.SPWebPartManager.DisplayMode = SPWebPartManager.ToolPaneErrorDisplayMode;
				this.CreateChildControlsInternal();
				this.ErrorText = errorText;
				this._encodeErrorText = encodeErrorText;
			}
		}

		// Token: 0x0601D6DC RID: 120540 RVA: 0x00A1F378 File Offset: 0x00A1D578
		internal void CreateChildControlsInternal()
		{
			base.ChildControlsCreated = false;
			this.EnsureChildControls();
		}

		// Token: 0x0601D6DD RID: 120541 RVA: 0x00A1F388 File Offset: 0x00A1D588
		protected override void CreateChildControls()
		{
			if (this.InDesignMode())
			{
				return;
			}
			this.ResetToolPaneControls();
			if (this.SPWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode || this.SPWebPartManager.DisplayMode == WebPartManager.DesignDisplayMode)
			{
				return;
			}
			if (this.SPWebPartManager.DisplayMode != this.SPWebPartManager.OldDisplayMode || ((this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode) && this.SPWebPartManager.HasSelectedPartChanged()) || this.SPWebPartManager.RestorePageDefaults || this.SPWebPartManager.RestorePartDefaults)
			{
				this.EnableViewState = false;
			}
			base.InvalidateEditorParts();
			base.CreateChildControls();
		}

		// Token: 0x0601D6DE RID: 120542 RVA: 0x00A1F43F File Offset: 0x00A1D63F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override EditorPartChrome CreateEditorPartChrome()
		{
			return new SPEditorPartChrome(this, this.SPWebPartManager, this.Web);
		}

		// Token: 0x0601D6DF RID: 120543 RVA: 0x00A1F454 File Offset: 0x00A1D654
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override EditorPartCollection CreateEditorParts()
		{
			this.CreateToolPaneControls();
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
			{
				ICustomizeToolPane customizeToolPane = this.SelectedAspWebPart as ICustomizeToolPane;
				if (customizeToolPane != null)
				{
					customizeToolPane.CreateToolPaneControls(this);
				}
			}
			return new EditorPartCollection(this._toolPartList);
		}

		// Token: 0x0601D6E0 RID: 120544 RVA: 0x00A1F49C File Offset: 0x00A1D69C
		private void CreateToolPaneControls()
		{
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode && this.ViewState["oldError"] != null)
			{
				this.ErrorText = (string)this.ViewState["oldError"];
				this._encodeErrorText = false;
			}
			this._viewLocked = true;
			try
			{
				if (this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode || this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
				{
					this.ParseTemplate();
					this.CreateCommandUI();
					this.FillToolPartList();
				}
				this._safeToAddRemoveToolParts = true;
			}
			catch (Exception ex)
			{
				if (ex is WebPartPageUserException || ex is SPException)
				{
					this.ErrorText = ex.Message;
				}
				else
				{
					this.ErrorText = WebPartPageResource.GetString("GenericErrorText");
				}
			}
			this._viewLocked = false;
		}

		// Token: 0x0601D6E1 RID: 120545 RVA: 0x00A1F5EC File Offset: 0x00A1D7EC
		internal static ArrayList CreateToolbarButtons(WebPartManager webPartManager, WebPartDisplayMode displayMode, bool downLevel, bool customOnly)
		{
			ArrayList arrayList = new ArrayList();
			if (!customOnly)
			{
				arrayList.Add(new ToolBarButton("MSOTlPn_BrowseMenu", WebPartPageResource.GetString("Browse"), ToolPane.GetShowToolPaneEventInternal(null, WebPartManager.CatalogDisplayMode, PostbackSource.Unknown), displayMode == WebPartManager.CatalogDisplayMode));
				arrayList.Add(new ToolBarButton("MSOTlPn_SearchMenu", WebPartPageResource.GetString("Search"), ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.GallerySearchDisplayMode, PostbackSource.Unknown), displayMode == SPWebPartManager.GallerySearchDisplayMode));
				arrayList.Add(new ToolBarButton("MSOTlPn_ImportMenu", WebPartPageResource.GetString("Import"), ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.ImportDisplayMode, PostbackSource.Unknown), displayMode == SPWebPartManager.ImportDisplayMode));
			}
			if (!downLevel)
			{
				ArrayList arrayList2 = new ArrayList();
				using (IEnumerator enumerator = ((SPWebPartManager)webPartManager).SPWebParts.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Control control = (Control)obj;
						if (control is IAddtoGallery)
						{
							string galleryOptions = ((IAddtoGallery)control).GalleryOptions;
							if (galleryOptions != null && galleryOptions.Length != 0)
							{
								try
								{
									XmlDocument xmlDocument = new XmlDocument();
									using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(galleryOptions)))
									{
										xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
										xmlDocument.Load(xmlTextReader);
									}
									XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Option");
									foreach (object obj2 in elementsByTagName)
									{
										XmlNode xmlNode = (XmlNode)obj2;
										try
										{
											Guid guid = new Guid(xmlNode.Attributes["ID"].Value);
											string text = null;
											string text2 = null;
											if (!arrayList2.Contains(guid))
											{
												arrayList2.Add(guid);
												XmlNodeList childNodes = xmlNode.ChildNodes;
												foreach (object obj3 in childNodes)
												{
													XmlNode xmlNode2 = (XmlNode)obj3;
													string name;
													if (xmlNode2.NodeType == XmlNodeType.Element && (name = xmlNode2.Name) != null)
													{
														if (!(name == "OptionName"))
														{
															if (name == "LinkValue")
															{
																text2 = xmlNode2.InnerText;
															}
														}
														else
														{
															text = xmlNode2.InnerText;
														}
													}
												}
												if (text != null && text.Length > 0 && text2 != null && text2.Length > 0)
												{
													arrayList.Add(new ToolBarButton("", text, text2, false));
													arrayList2.Add(guid);
												}
											}
										}
										catch
										{
										}
									}
								}
								catch
								{
								}
							}
						}
					}
					return arrayList;
				}
			}
			foreach (object obj4 in webPartManager.WebParts)
			{
				Control control2 = (Control)obj4;
				if (control2 is IAddtoGallery)
				{
					arrayList.Add(new ToolBarButton("MSOTlPn_OtherMenu", WebPartPageResource.GetString("Other"), ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.NavigationDisplayMode, PostbackSource.Unknown), false));
					break;
				}
			}
			return arrayList;
		}

		// Token: 0x0601D6E2 RID: 120546 RVA: 0x00A1F9E0 File Offset: 0x00A1DBE0
		private void CreateToolBar()
		{
			ArrayList arrayList = ToolPane.CreateToolbarButtons(this.SPWebPartManager, this.SPWebPartManager.DisplayMode, this.DownLevelRender, false);
			if (arrayList != null)
			{
				this._toolBar = new ToolBar((ToolBarButton[])arrayList.ToArray(typeof(ToolBarButton)));
			}
			this.Controls.Add(this._toolBar);
		}

		// Token: 0x0601D6E3 RID: 120547 RVA: 0x00A1FA40 File Offset: 0x00A1DC40
		private void ParseTemplate()
		{
			try
			{
				ICustomizeToolPane customizeToolPane = this.SelectedAspWebPart as ICustomizeToolPane;
				string text = ((customizeToolPane == null) ? null : customizeToolPane.ToolPaneTemplate);
				if (this.SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode || text == null || text.Length == 0)
				{
					this.LoadDefaultTemplate();
				}
				else
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					if (!xmlDocument.HasChildNodes || xmlDocument.ChildNodes.Count != 2)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("BadToolPaneTemplate"));
					}
					XmlNode xmlNode = xmlDocument.ChildNodes[1];
					if (xmlNode.HasChildNodes)
					{
						try
						{
							foreach (object obj in xmlNode.ChildNodes)
							{
								XmlNode xmlNode2 = (XmlNode)obj;
								ToolPane.ToolPaneArea toolPaneArea = ToolPane.ToolPaneArea.None;
								if (xmlNode2.NodeType == XmlNodeType.Element)
								{
									string name;
									if ((name = xmlNode2.Name) != null)
									{
										if (!(name == "Caption"))
										{
											if (!(name == "ErrorUI"))
											{
												if (!(name == "NotifyUI"))
												{
													if (!(name == "ToolParts"))
													{
														if (!(name == "Commands"))
														{
															if (name == "FixedArea")
															{
																this.ParseFixedAreaNode(xmlNode2);
																toolPaneArea = ToolPane.ToolPaneArea.FixedArea;
															}
														}
														else if (!this._areas.Contains(ToolPane.ToolPaneArea.Commands))
														{
															this.ParseCommandsNode(xmlNode2);
															toolPaneArea = ToolPane.ToolPaneArea.Commands;
														}
													}
													else if (!this._areas.Contains(ToolPane.ToolPaneArea.ToolParts))
													{
														this.ParseToolPartsNode(xmlNode2);
														toolPaneArea = ToolPane.ToolPaneArea.ToolParts;
													}
												}
												else if (!this._areas.Contains(ToolPane.ToolPaneArea.Notify))
												{
													toolPaneArea = ToolPane.ToolPaneArea.Notify;
													this.Controls.Add(this.NotifyUI);
												}
											}
											else if (!this._areas.Contains(ToolPane.ToolPaneArea.Error))
											{
												toolPaneArea = ToolPane.ToolPaneArea.Error;
											}
										}
										else if (!this._areas.Contains(ToolPane.ToolPaneArea.Caption))
										{
											this.ParseCaptionNode(xmlNode2);
											toolPaneArea = ToolPane.ToolPaneArea.Caption;
										}
									}
									if (toolPaneArea != ToolPane.ToolPaneArea.None)
									{
										this._areas.Add(toolPaneArea);
									}
								}
							}
						}
						catch
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("BadToolPaneTemplate"));
						}
					}
				}
			}
			catch (WebPartPageUserException)
			{
				throw;
			}
			catch (Exception)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("BadToolPaneTemplate"));
			}
		}

		// Token: 0x0601D6E4 RID: 120548 RVA: 0x00A1FD30 File Offset: 0x00A1DF30
		private void LoadDefaultTemplate()
		{
			bool flag = this.InCustomToolPane && this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode;
			if (!flag)
			{
				this._areas.Add(ToolPane.ToolPaneArea.Caption);
			}
			this._areas.Add(ToolPane.ToolPaneArea.Error);
			this._areas.Add(ToolPane.ToolPaneArea.ToolParts);
			if (!flag && this.SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				this._areas.Add(ToolPane.ToolPaneArea.Notify);
			}
			this._areas.Add(ToolPane.ToolPaneArea.Commands);
			if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
			{
				this._buttonsToCreate = 7;
				return;
			}
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				this._buttonsToCreate = 1;
				return;
			}
			this._buttonsToCreate = 0;
		}

		// Token: 0x0601D6E5 RID: 120549 RVA: 0x00A1FE08 File Offset: 0x00A1E008
		private void ParseCaptionNode(XmlNode node)
		{
			XmlAttribute xmlAttribute = node.Attributes["title"];
			this._captionText = ((xmlAttribute != null) ? xmlAttribute.Value : string.Empty);
			xmlAttribute = node.Attributes["closeButton"];
			this._renderCloseButton = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
		}

		// Token: 0x0601D6E6 RID: 120550 RVA: 0x00A1FE64 File Offset: 0x00A1E064
		private void ParseToolPartsNode(XmlNode node)
		{
			if (!node.HasChildNodes)
			{
				return;
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element && !(xmlNode.Name != "ToolPart"))
				{
					XmlAttribute xmlAttribute = xmlNode.Attributes["type"];
					Type type = Type.GetType(xmlAttribute.Value);
					this.CreateToolPartFromType(type);
				}
			}
		}

		// Token: 0x0601D6E7 RID: 120551 RVA: 0x00A1FF04 File Offset: 0x00A1E104
		private void ParseCommandsNode(XmlNode node)
		{
			XmlAttribute xmlAttribute = node.Attributes["ok"];
			bool flag = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
			this._buttonsToCreate |= (flag ? 1 : 0);
			xmlAttribute = node.Attributes["apply"];
			flag = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
			this._buttonsToCreate |= (flag ? 4 : 0);
			xmlAttribute = node.Attributes["cancel"];
			flag = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
			this._buttonsToCreate |= (flag ? 2 : 0);
		}

		// Token: 0x0601D6E8 RID: 120552 RVA: 0x00A1FFB8 File Offset: 0x00A1E1B8
		private void ParseFixedAreaNode(XmlNode node)
		{
			PlaceHolder placeHolder = new PlaceHolder();
			this.FixedAreas.Add(placeHolder);
			this.Controls.Add(placeHolder);
			XmlAttribute xmlAttribute = node.Attributes["id"];
			placeHolder.ID = ((xmlAttribute != null) ? xmlAttribute.Value : string.Empty);
		}

		// Token: 0x0601D6E9 RID: 120553 RVA: 0x00A2000C File Offset: 0x00A1E20C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[MethodImpl(MethodImplOptions.NoOptimization)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Init += this.OnPageInit;
			if (this.InDesignMode())
			{
				return;
			}
			this.SPWebPartManager.DisplayModeChanging += this.OnDisplayModeChanging;
			this._inCustomToolPane = Utility.CheckForCustomToolpane(this.Page);
			if (this._inCustomToolPane && SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(this._web, null);
			}
			this.SPWebPartManager.RegisterToolPane(this);
		}

		// Token: 0x0601D6EA RID: 120554 RVA: 0x00A20094 File Offset: 0x00A1E294
		private void OnPageInit(object sender, EventArgs e)
		{
			if (!(this.Page is WebPartPage) && this.Page.Form != null)
			{
				DeltaPage deltaPage = this.Page as DeltaPage;
				Control control = this.Page.Form;
				if (deltaPage != null && !string.IsNullOrEmpty(deltaPage.MainContentID))
				{
					Control control2 = this.Page.Form.FindControl(deltaPage.MainContentID);
					if (control2 != null)
					{
						control = control2;
					}
				}
				control.Controls.Add(new PlaceHolderCatalogZone());
			}
		}

		// Token: 0x0601D6EB RID: 120555 RVA: 0x00A20110 File Offset: 0x00A1E310
		private void ResetToolPaneControls()
		{
			this._toolPartList.Clear();
			this._buttonList.Clear();
			this._areas.Clear();
			this._ok = null;
			this._cancel = null;
			this._apply = null;
			this._commandUI = null;
			this._notifyUI = null;
			this._fixedAreas = null;
			ControlCollection controls = this.Controls;
			controls.Clear();
			this.ZoneChooser = null;
			this._toolBar = null;
			this.ErrorText = string.Empty;
		}

		// Token: 0x0601D6EC RID: 120556 RVA: 0x00A2018E File Offset: 0x00A1E38E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this._toolPaneMaximized = Utility.IsToolPaneMaximized(this.Page);
		}

		// Token: 0x0601D6ED RID: 120557 RVA: 0x00A201A8 File Offset: 0x00A1E3A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.EnableViewState = true;
			base.OnPreRender(e);
			if (this.InDesignMode())
			{
				return;
			}
			if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || this.InCustomToolPane)
			{
				this.SPWebPartManager.RegisterBrowserScriptFile();
			}
			ToolPane.RegisterScriptAndFormFields(this, this.ParentForm);
			if (this.SPWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode || this.SPWebPartManager.DisplayMode == WebPartManager.DesignDisplayMode)
			{
				return;
			}
			this.CreateScript();
			this._safeToAddRemoveToolParts = false;
			if (this.Width == Unit.Empty)
			{
				this.Width = Unit.Pixel(this.ToolPaneMaximized ? (225 + Utility.ChangeInToolPaneWidthWhenMaximized) : 225);
				if (!this.IE50UpRender)
				{
					this.Width = Unit.Pixel((int)(this.Width.Value + 25.0));
				}
			}
			else
			{
				this._widthOrHeightSpecified = true;
			}
			if (this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
			{
				this.CreateToolBar();
			}
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode && !this.DownLevelRender)
			{
				this.ZoneChooser.Enabled = false;
			}
			else if ((this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode) && !this.DownLevelRender)
			{
				this.ZoneChooser.Enabled = false;
			}
			Guid guid = Guid.Empty;
			if (this.SelectedAspWebPart != null)
			{
				guid = WSSProps.GetStorageKey(this.SelectedAspWebPart, this.SPWebPartManager.AttachedProperties);
			}
			SPPageContentManager.RegisterHiddenField(this.Page, "MSOSPWebPartManager_OldSelectedStorageKeyName", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(guid.ToString("B", CultureInfo.InvariantCulture)));
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				this.ViewState["oldError"] = (this._encodeErrorText ? Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(this.ErrorText) : this.ErrorText);
			}
		}

		// Token: 0x0601D6EE RID: 120558 RVA: 0x00A203C0 File Offset: 0x00A1E5C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.InDesignMode() || this.SPWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode || this.SPWebPartManager.DisplayMode == WebPartManager.DesignDisplayMode || this._areas.Count == 0 || (!SPUtilityInternal.IsUserAuthenticated && this.SPWebPartManager.DisplayMode != SPWebPartManager.DownLevelWebPartMenuDisplayMode && this.SPWebPartManager.DisplayMode != SPWebPartManager.NavigationDisplayMode && this.SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode))
			{
				return;
			}
			if (this.InCustomToolPane)
			{
				this.RenderXMLIsland(output);
			}
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneOuter", false);
			if (!this.InCustomToolPane)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, this.Width.ToString(CultureInfo.CurrentUICulture));
			}
			string text = this.ToolPaneHeight;
			if (this.Height != Unit.Empty)
			{
				this._widthOrHeightSpecified = true;
				text = this.Height.ToString(CultureInfo.CurrentUICulture);
			}
			output.AddStyleAttribute(HtmlTextWriterStyle.Height, text);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_Tbl", false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			this.CreateCaption();
			IEnumerator enumerator = this.FixedAreas.GetEnumerator();
			foreach (object obj in this._areas)
			{
				ToolPane.ToolPaneArea toolPaneArea = (ToolPane.ToolPaneArea)obj;
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				switch (toolPaneArea)
				{
				case ToolPane.ToolPaneArea.Caption:
					this.RenderCaption(output);
					break;
				case ToolPane.ToolPaneArea.Error:
					this.RenderErrorUI(output);
					break;
				case ToolPane.ToolPaneArea.ToolParts:
					this.RenderParts(output);
					break;
				case ToolPane.ToolPaneArea.Notify:
					this.RenderNotifyUI(output);
					break;
				case ToolPane.ToolPaneArea.Commands:
					this.RenderCommandUI(output);
					break;
				case ToolPane.ToolPaneArea.FixedArea:
					if (enumerator.MoveNext())
					{
						this.RenderFixedArea(output, (PlaceHolder)enumerator.Current);
					}
					break;
				}
				output.RenderEndTag();
			}
			output.RenderEndTag();
		}

		// Token: 0x0601D6EF RID: 120559 RVA: 0x00A205E4 File Offset: 0x00A1E7E4
		private void RenderCaption(HtmlTextWriter output)
		{
			string @string = WebPartPageResource.GetString("Close");
			output.AddAttribute(HtmlTextWriterAttribute.Valign, "top", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolPaneCaption", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			if (!this.InCustomToolPane || (this.SPWebPartManager.DisplayMode != WebPartManager.CatalogDisplayMode && this.SPWebPartManager.DisplayMode != SPWebPartManager.GallerySearchDisplayMode && this.SPWebPartManager.DisplayMode != SPWebPartManager.ImportDisplayMode))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneTitle", false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.RenderBeginTag(HtmlTextWriterTag.Nobr);
				if (Utility.GetBrowserTier(this.Context) == 1 && !this.InCustomToolPane && !this._widthOrHeightSpecified)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", false);
					output.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
					output.AddAttribute(HtmlTextWriterAttribute.Onclick, "MSOTlPn_onToolPaneMaxClick();window.event.returnValue = false;", false);
					output.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event)", false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(this.ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), false);
					output.RenderBeginTag(HtmlTextWriterTag.A);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_minMaxIcon", false);
					output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", false);
					output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", false);
					output.AddAttribute("onmouseout", "javascript:this.className = 'ms-HoverCellInActive'", false);
					output.AddAttribute("onmouseover", "javascript:this.className = 'ms-HoverCellActiveDark'", false);
					if (!this.ToolPaneMaximized)
					{
						output.AddAttribute(HtmlTextWriterAttribute.Src, Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(this.Web.Language) ? "images/tpmin.gif" : "images/tpmax.gif")), false);
					}
					else
					{
						output.AddAttribute(HtmlTextWriterAttribute.Src, Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(this.Web.Language) ? "images/tpmax.gif" : "images/tpmin.gif")), false);
					}
					output.AddAttribute(HtmlTextWriterAttribute.Name, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(this.ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(this.ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), false);
					output.AddAttribute(HtmlTextWriterAttribute.Alt, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(this.ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), false);
					output.RenderBeginTag(HtmlTextWriterTag.Img);
					output.RenderEndTag();
					output.RenderEndTag();
				}
				output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_TlPnCaptionSpan", false);
				if (this.IE50UpRender && !this.InCustomToolPane)
				{
					output.AddStyleAttribute(Utility.IsBidiLocale(this.Web.Language) ? HtmlTextWriterStyle.PaddingRight : HtmlTextWriterStyle.PaddingLeft, "5");
				}
				int num = (this.InCustomToolPane ? 160 : 200);
				if (this.ToolPaneMaximized)
				{
					num += Utility.ChangeInToolPaneWidthWhenMaximized;
				}
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, num.ToString(CultureInfo.CurrentUICulture) + "px");
				output.AddStyleAttribute(HtmlTextWriterStyle.TextOverflow, "ellipsis");
				output.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "hidden");
				output.AddAttribute(Utility.ToolpaneWidenAttribute, "true", false);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				if (!this.DownLevelRender)
				{
					output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(this._captionText));
				}
				else
				{
					output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(this._captionText, 25)));
				}
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
				if (this._renderCloseButton && !this.InCustomToolPane)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Title, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(@string), false);
					output.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneClose", false);
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", false);
					output.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
					output.AddAttribute(HtmlTextWriterAttribute.Onclick, "javascript:MSOTlPn_onToolPaneCloseClick();return false;", false);
					output.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event)", false);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_Close", false);
					output.RenderBeginTag(HtmlTextWriterTag.A);
					output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", false);
					output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", false);
					output.AddAttribute("onmouseout", "javascript:this.className = 'ms-HoverCellInActive'", false);
					output.AddAttribute("onmouseover", "javascript:this.className = 'ms-HoverCellActiveDark'", false);
					output.AddAttribute(HtmlTextWriterAttribute.Src, Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/ptclose.gif")), false);
					output.AddAttribute(HtmlTextWriterAttribute.Name, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(@string), false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(@string), false);
					output.AddAttribute(HtmlTextWriterAttribute.Alt, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(@string), false);
					output.RenderBeginTag(HtmlTextWriterTag.Img);
					output.RenderEndTag();
					output.RenderEndTag();
					output.RenderEndTag();
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			if (this._toolBar != null && this._toolBar.Buttons != null && this._toolBar.Buttons.Length > 0)
			{
				if (!this.DownLevelRender)
				{
					int selectedButtonIndex = this._toolBar.SelectedButtonIndex;
					string text = ((selectedButtonIndex == -1) ? string.Empty : this._toolBar.Buttons[selectedButtonIndex].Caption);
					output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolStrip", false);
					output.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(document.getElementById('MSOTlPn_ToolBarLink'), 13, 40, event)", false);
					output.AddAttribute("onmouseout", "this.className='ms-ToolStrip'", false);
					output.AddAttribute("onmouseover", "this.className='ms-ToolStripSelected'", false);
					output.AddAttribute(HtmlTextWriterAttribute.Onclick, "OpenWebPartMenu('MSOTlPn_ToolBar', this);", false);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolBarTable", false);
					output.RenderBeginTag(HtmlTextWriterTag.Table);
					output.AddStyleAttribute(HtmlTextWriterStyle.Cursor, "pointer");
					output.RenderBeginTag(HtmlTextWriterTag.Tr);
					output.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "8px");
					output.AddAttribute(HtmlTextWriterAttribute.Title, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text), false);
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text));
					output.RenderEndTag();
					output.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
					output.AddAttribute(HtmlTextWriterAttribute.Style, "width:10px;padding-right:2px", false);
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					this._toolBar.RenderControl(output);
					output.RenderEndTag();
					output.RenderEndTag();
					output.RenderEndTag();
				}
				else
				{
					output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserToolBar", false);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					this._toolBar.RenderControl(output);
					output.RenderEndTag();
				}
			}
			output.Write("<div class='UserCaptionShadow' width='100%'><img src='/" + SPUtility.GetImageUrlWithRevision(SPUtility.ContextLayoutsFolder + "/images/blank.gif") + " alt='' /></div>");
			output.RenderEndTag();
		}

		// Token: 0x0601D6F0 RID: 120560 RVA: 0x00A20CB8 File Offset: 0x00A1EEB8
		private void RenderErrorUI(HtmlTextWriter output)
		{
			if (string.IsNullOrEmpty(this.ErrorText))
			{
				return;
			}
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			}
			output.AddAttribute(HtmlTextWriterAttribute.Title, Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorDescription")), false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneError ms-ToolPaneBorder", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ErrorTextCell", false);
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "middle");
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
				output.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
			}
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			if (this._encodeErrorText)
			{
				output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(this.ErrorText));
			}
			else
			{
				output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(this.ErrorText));
			}
			output.RenderEndTag();
		}

		// Token: 0x0601D6F1 RID: 120561 RVA: 0x00A20D98 File Offset: 0x00A1EF98
		private void RenderNotifyUI(HtmlTextWriter output)
		{
			if (this.NotifyUI.Controls.Count < 1)
			{
				return;
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-toolpanefooter", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_NotifyTextCell", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.NotifyUI.RenderControl(output);
			output.RenderEndTag();
		}

		// Token: 0x0601D6F2 RID: 120562 RVA: 0x00A20DEF File Offset: 0x00A1EFEF
		private void RenderFixedArea(HtmlTextWriter output, PlaceHolder fixedArea)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			fixedArea.RenderControl(output);
			output.RenderEndTag();
		}

		// Token: 0x0601D6F3 RID: 120563 RVA: 0x00A20E08 File Offset: 0x00A1F008
		private void RenderParts(HtmlTextWriter output)
		{
			EditorPartChrome editorPartChrome = base.EditorPartChrome;
			PartChromeType partChromeType = PartChromeType.TitleAndBorder;
			if (base.EditorParts.Count == 0)
			{
				return;
			}
			if (base.EditorParts.Count == 1 && this.SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode)
			{
				partChromeType = base.EditorParts[0].ChromeType;
				base.EditorParts[0].ChromeType = PartChromeType.None;
			}
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			output.AddStyleAttribute(HtmlTextWriterStyle.Height, this.ToolPaneHeight);
			output.AddAttribute(HtmlTextWriterAttribute.Valign, "top", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_Parts");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("<div class='ms-ToolPaneBorder ms-ToolPaneBody' style='height:100%;");
			if (this.SPWebPartManager.IE50UpRender)
			{
				output.Write("width:100%;");
			}
			if (!this.InCustomToolPane)
			{
				output.Write("overflow:visible;");
			}
			output.Write("'>");
			SPEditorPartChrome speditorPartChrome = editorPartChrome as SPEditorPartChrome;
			SPEditorChromeEditorPartSettings speditorChromeEditorPartSettings = null;
			bool flag = true;
			foreach (object obj in base.EditorParts)
			{
				EditorPart editorPart = (EditorPart)obj;
				if (flag)
				{
					flag = false;
				}
				else
				{
					ToolPane.RenderEditorPartSpacing(output);
				}
				if (editorPart.Display && editorPart.Visible)
				{
					SPUserCodeWebPartEditorPart spuserCodeWebPartEditorPart = editorPart as SPUserCodeWebPartEditorPart;
					if (spuserCodeWebPartEditorPart != null)
					{
						speditorChromeEditorPartSettings = spuserCodeWebPartEditorPart.GetUserCodeCustomPropertyGrid();
						if (speditorPartChrome != null)
						{
							SPEditorChromeEditorPartSettings[] userCodeEditorPartsSettings = spuserCodeWebPartEditorPart.GetUserCodeEditorPartsSettings();
							if (userCodeEditorPartsSettings != null)
							{
								foreach (SPEditorChromeEditorPartSettings speditorChromeEditorPartSettings2 in userCodeEditorPartsSettings)
								{
									speditorPartChrome.RenderPartContents(output, speditorChromeEditorPartSettings2);
								}
							}
						}
					}
					else
					{
						editorPartChrome.RenderEditorPart(output, editorPart);
					}
				}
			}
			if (speditorChromeEditorPartSettings != null)
			{
				speditorPartChrome.RenderPartContents(output, speditorChromeEditorPartSettings);
				ToolPane.RenderEditorPartSpacing(output);
			}
			output.Write("</div>");
			output.RenderEndTag();
			if (base.EditorParts.Count == 1 && this.SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode)
			{
				base.EditorParts[0].ChromeType = partChromeType;
			}
		}

		// Token: 0x0601D6F4 RID: 120564 RVA: 0x00A2101C File Offset: 0x00A1F21C
		private static void RenderEditorPartSpacing(HtmlTextWriter output)
		{
			output.Write("<div class='ms-ToolPartSpacing'></div>");
		}

		// Token: 0x0601D6F5 RID: 120565 RVA: 0x00A2102C File Offset: 0x00A1F22C
		private void RenderCommandUI(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Valign, "bottom", false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_CommandUI");
			output.AddAttribute("nowrap", "nowrap", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
			}
			if (!this.InCustomToolPane)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-toolpanefooter", false);
			}
			else if (this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolPaneButtons", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			if (this._registerClickEvent)
			{
				if (this._addButtonPostBack == null)
				{
					this._addButtonPostBack = string.Concat(new string[]
					{
						"javascript:this.disabled='true';document.getElementById('",
						this.ZoneChooser.ClientID,
						"').disabled=false;",
						this.Page.ClientScript.GetPostBackEventReference(this._add, "Click", true),
						";"
					});
				}
				this._add.Attributes["onclick"] = this._addButtonPostBack;
			}
			this.CommandUI.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601D6F6 RID: 120566 RVA: 0x00A21198 File Offset: 0x00A1F398
		private void CreateScript()
		{
			if (this.InCustomToolPane)
			{
				string text = (string.IsNullOrEmpty(this.ErrorText) ? "true" : "false");
				if (this.IE50UpRender)
				{
					ScriptManager.RegisterClientScriptBlock(this.Page, typeof(ToolPane), "TPPageReadyScript", Microsoft.SharePoint.Utilities.SPHttpUtility.XhtmlScriptBlock("<script for=\"window\" event=\"onload\" type=\"text/javascript\">", "try { window.external.PageReady(" + text + ") } catch(e) {};", "</script>"), false);
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(ToolPane), "TPResize", "window.attachEvent(\"onresize\",MSOTlPn_CustomWindowResize);MSOTlPn_CustomWindowResize();");
					return;
				}
				ScriptManager.RegisterClientScriptBlock(this.Page, typeof(ToolPane), "TPPageReadyScript", Microsoft.SharePoint.Utilities.SPHttpUtility.XhtmlScriptBlock("<script for=\"window\" event=\"onload\" type=\"text/javascript\">", "try { window.external.PageReady(" + text + ") } catch(e) {};", "</script>"), false);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ToolPane), "TPResize", "window.addEventListener(\"resize\",MSOTlPn_CustomWindowResize, true);MSOTlPn_CustomWindowResize();");
			}
		}

		// Token: 0x0601D6F7 RID: 120567 RVA: 0x00A21288 File Offset: 0x00A1F488
		internal static string GetSelectedWebPartId(Page page)
		{
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
			if (spwebPartManager.DisplayMode != WebPartManager.EditDisplayMode && spwebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode && spwebPartManager.DisplayMode != SPWebPartManager.DownLevelWebPartMenuDisplayMode)
			{
				return null;
			}
			WebPartDisplayMode browseDisplayMode = WebPartManager.BrowseDisplayMode;
			bool flag = true;
			try
			{
				flag = (SPWebPartManager.HasValidUrlParamView(page, ref browseDisplayMode) || SPWebPartManager.HasValidUrlDisplayModeParam(page, ref browseDisplayMode)) && (browseDisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || browseDisplayMode == WebPartManager.EditDisplayMode);
			}
			catch (Exception ex)
			{
				flag = true;
				ULS.SendTraceTag(960000633U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unexpected error while trying to retrieve displayMode from URL Parameters. " + ex.Message + ex.StackTrace });
			}
			if (flag)
			{
				string value = SPRequestParameterUtility.GetValue<string>(page.Request, "WPID");
				if (value != null)
				{
					return value;
				}
			}
			return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_SelectedWpId", SPRequestParameterSource.Form) ?? "";
		}

		// Token: 0x0601D6F8 RID: 120568 RVA: 0x00A21390 File Offset: 0x00A1F590
		private static bool ShouldReturnToNavigationPart(Page page)
		{
			bool flag = false;
			if (SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_ShowSettings", SPRequestParameterSource.Form) != null)
			{
				try
				{
					flag = SPRequestParameterUtility.GetValue<bool>(page.Request, "MSOTlPn_ShowSettings", SPRequestParameterSource.Form);
				}
				catch (Exception ex)
				{
					ULS.ShipAssertTag(943286645U, ULSCat.msoulscat_WSS_WebParts, false, ex.Message, new object[0]);
				}
			}
			return flag;
		}

		// Token: 0x0601D6F9 RID: 120569 RVA: 0x00A213F8 File Offset: 0x00A1F5F8
		internal static void RegisterScriptAndFormFields(Control control, HtmlForm parentForm)
		{
			if (parentForm == null)
			{
				string @string = WebPartPageResource.GetString("AddToNullPageFormError");
				throw new ArgumentException(@string);
			}
			bool flag = false;
			Page page = parentForm.Page;
			if (page == null)
			{
				return;
			}
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
			if (spwebPartManager == null)
			{
				return;
			}
			ToolPane toolPane = spwebPartManager.toolPane;
			bool flag2 = Utility.BrowserIsIE50OrAbove(page.Request.Browser);
			if (spwebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode && spwebPartManager.DisplayMode != WebPartManager.DesignDisplayMode)
			{
				if (toolPane != null && toolPane.IsCaptionPresent && spwebPartManager.DisplayMode != SPWebPartManager.GallerySearchDisplayMode && spwebPartManager.DisplayMode != SPWebPartManager.ImportDisplayMode)
				{
					if (flag2)
					{
						string text = Microsoft.SharePoint.Utilities.SPHttpUtility.XhtmlScriptBlock("<script type=\"text/jscript\">", "window.attachEvent('onload',new Function(\"if (document.body.all['MSOTlPn_TlPnCaptionSpan']!= null) document.body.all['MSOTlPn_TlPnCaptionSpan'].focus();\"));", "</script>");
						ScriptManager.RegisterStartupScript(page, typeof(ToolPane), "MSOTlPn_startup_script", text, false);
					}
					else
					{
						string text2 = Microsoft.SharePoint.Utilities.SPHttpUtility.XhtmlScriptBlock("<script type=\"text/jscript\">", "window.addEventListener('load',new Function(\"if (document.getElementById('MSOTlPn_TlPnCaptionSpan')!= null) document.getElementById('MSOTlPn_TlPnCaptionSpan').focus();\"), true);", "</script>");
						ScriptManager.RegisterStartupScript(page, typeof(ToolPane), "MSOTlPn_startup_script", text2, false);
					}
				}
				if (spwebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode || ToolPane.ShouldReturnToNavigationPart(page))
				{
					flag = true;
				}
			}
			else
			{
				flag = false;
			}
			string text3 = "";
			if (spwebPartManager.DisplayMode == WebPartManager.EditDisplayMode || spwebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || spwebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
			{
				if (toolPane != null)
				{
					if (toolPane.SelectedAspWebPart != null)
					{
						text3 = ((toolPane.SelectedAspWebPart.ID != null) ? toolPane.SelectedAspWebPart.ID : toolPane.SelectedAspWebPart.ClientID);
					}
					else if (spwebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
					{
						toolPane.ErrorText = WebPartPageResource.GetString("ToolPaneCustomViewError");
					}
					else
					{
						text3 = ToolPane.GetSelectedWebPartId(page);
					}
				}
				else
				{
					text3 = ToolPane.GetSelectedWebPartId(page);
				}
			}
			SPPageContentManager.RegisterHiddenField(page, ToolPane.PostbackSourceFieldName, "");
			ToolPane.ToolPaneView toolPaneView = ToolPane.conversionTable.GetToolPaneView(spwebPartManager.DisplayMode);
			SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_SelectedWpId", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(text3));
			SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_View", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode((int)toolPaneView));
			SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_ShowSettings", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(flag.ToString()));
			SPPageContentManager.RegisterHiddenField(page, "MSOGallery_SelectedLibrary", "");
			SPPageContentManager.RegisterHiddenField(page, "MSOGallery_FilterString", "");
			if (toolPane != null)
			{
				SPPageContentManager.RegisterHiddenField(page, Utility.ToolPaneMaximizedHiddenField, Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(toolPane.ToolPaneMaximized.ToString()));
			}
			bool flag3 = Utility.CheckForCustomToolpane(page);
			if (flag3)
			{
				SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_DWP", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_DWP", SPRequestParameterSource.Form)));
				SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_LCID", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_LCID", SPRequestParameterSource.Form)));
				SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_Uri", Microsoft.SharePoint.Utilities.SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_Uri", SPRequestParameterSource.Form)));
			}
			SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_Button", "none");
			if (spwebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode)
			{
				if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.UIVersion >= 4)
				{
					CssRegistration.Register(control, "WPEditModev4.css");
					return;
				}
				CssRegistration.Register(control, "WPEditmode.css");
			}
		}

		// Token: 0x0601D6FA RID: 120570 RVA: 0x00A21724 File Offset: 0x00A1F924
		private void FillToolPartList()
		{
			if (this.SPWebPartManager == null)
			{
				throw new Exception(WebPartPageResource.GetString("AddingToolPartsToAPageWithoutWebPartManagerError"));
			}
			if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
			{
				WebPart webPart = this.SelectedAspWebPart as WebPart;
				if (this.SelectedAspWebPart != null)
				{
					bool flag = this.SPWebPartManager.GetPermissions(this.SelectedAspWebPart) != Permissions.None || this.frontPageWebPart != null;
					if (flag)
					{
						if (!this.SPWebPartManager.CanEditWebPartProperties(this.SelectedAspWebPart) && !this.InCustomToolPane)
						{
							this.ErrorText = WebPartPageResource.GetString("ToolPaneCannotEditEmbedded");
						}
						else
						{
							ToolPart[] array;
							if (webPart != null)
							{
								array = webPart.GetToolParts();
							}
							else
							{
								array = WebPart.GetBaseToolParts();
							}
							this.CreateToolPartList(array);
						}
					}
					else if (this.SelectedAspWebPart.Zone == null)
					{
						this.ErrorText = WebPartPageResource.GetString("ToolPaneCannotSetStaticPartProperties");
					}
					else
					{
						WebPartZone webPartZone = this.SelectedAspWebPart.Zone as WebPartZone;
						if (webPartZone != null && ((!webPartZone.AllowCustomization && this.SPWebPartManager.CustomizationMode) || (!webPartZone.AllowPersonalization && this.SPWebPartManager.PersonalizationMode)))
						{
							this.ErrorText = WebPartPageResource.GetString("ToolPaneZoneProhibitsSetProperties");
						}
						else
						{
							this.ErrorText = WebPartPageResource.GetString("ToolPaneCannotSetProperties");
						}
					}
				}
				else
				{
					this.SetErrorIfSelectedPartNull(this.SelectedAspWebPart);
				}
			}
			else if (this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
			{
				if (this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode)
				{
					SearchToolPart[] array2 = GalleryPart.CreateSearchToolParts(this.SPWebPartManager, this.Page, this.SPWebPartManager.OldDisplayMode != this.SPWebPartManager.DisplayMode, this.InCustomToolPane);
					this._toolPartList.Add(new GalleryPart(array2));
					if (array2 != null)
					{
						this._toolPartList.AddRange(array2);
					}
				}
				if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
				{
					this._toolPartList.Add(new ImportToolPart(this.SPWebPartManager.Web));
				}
			}
			else if (this.SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode)
			{
				bool flag2 = false;
				if (this.SPWebPartManager.ValidZonesAvailableAdd)
				{
					this._toolPartList.Add(new NavigationToolPart(SPMenuCollection.MenuName.AddWebPart));
					flag2 = true;
				}
				if (this.SPWebPartManager.ValidZonesAvailableEdit)
				{
					this._toolPartList.Add(new NavigationToolPart(this.SPWebPartManager.CustomizationMode ? SPMenuCollection.MenuName.EditPropertiesShared : SPMenuCollection.MenuName.EditPropertiesPersonal, flag2));
					flag2 = true;
				}
				if (this.SPWebPartManager.ValidSwitchModes)
				{
					this._toolPartList.Add(new NavigationToolPart(SPMenuCollection.MenuName.AdministrativeSettings, flag2));
				}
			}
			else if (this.SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
			{
				if (this.SelectedAspWebPart != null)
				{
					this.RegisterWebPartMenuVariables();
					NavigationToolPart navigationToolPart = new NavigationToolPart(SPMenuCollection.MenuName.WebPart, this.SelectedAspWebPart);
					this._toolPartList.Add(navigationToolPart);
				}
				else
				{
					this.SetErrorIfSelectedPartNull(this.SelectedAspWebPart);
				}
			}
			else if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
			{
				ICustomizeToolPane customizeToolPane = this.SelectedAspWebPart as ICustomizeToolPane;
				if (customizeToolPane != null && !(customizeToolPane is ToolPart))
				{
					this.NeedLayoutCanvas = customizeToolPane.ShowZoneIdentification();
				}
			}
			else
			{
				WebPartDisplayMode displayMode = this.SPWebPartManager.DisplayMode;
				WebPartDisplayMode toolPaneErrorDisplayMode = SPWebPartManager.ToolPaneErrorDisplayMode;
			}
			int count = this._toolPartList.Count;
			for (int i = 0; i < count; i++)
			{
				try
				{
					Control control = (Control)this._toolPartList[i];
					Control control2 = control;
					control2.ID = control2.ID + this.SPWebPartManager.DisplayMode.Name + i;
					if (this.SelectedAspWebPart != null)
					{
						Control control3 = control;
						control3.ID += ((this.SelectedAspWebPart.ID != null) ? this.SelectedAspWebPart.ID.ToString() : this.SelectedAspWebPart.ClientID);
					}
				}
				catch (Exception)
				{
					this.ErrorText = WebPartPageResource.GetString("FailToCreateErrorIntranet");
				}
			}
		}

		// Token: 0x0601D6FB RID: 120571 RVA: 0x00A21B70 File Offset: 0x00A1FD70
		private void RegisterWebPartMenuVariables()
		{
			if (this.SPWebPartManager != null && this.SPWebPartManager.DownLevelRender)
			{
				SPPageContentManager.RegisterStartupScript(this.SPWebPartManager.Page, typeof(ToolPane), "WebPartMenuVariables", string.Concat(new object[]
				{
					"var MenuWebPartID=\"",
					WSSProps.GetStorageKey(this.SelectedAspWebPart, this.SPWebPartManager.AttachedProperties),
					"\"; var MenuWebPart=document.getElementById(\"",
					SPWebPartManager.GetDomObjectID(this.SelectedAspWebPart),
					"\"); "
				}));
			}
		}

		// Token: 0x0601D6FC RID: 120572 RVA: 0x00A21C02 File Offset: 0x00A1FE02
		private void UnRegisterToolPane(object sender, EventArgs e)
		{
			if (this.SPWebPartManager != null)
			{
				this.SPWebPartManager.toolPane = null;
			}
		}

		// Token: 0x0601D6FD RID: 120573 RVA: 0x00A21C18 File Offset: 0x00A1FE18
		private void CreateToolPartList(ToolPart[] toolParts)
		{
			if (toolParts != null)
			{
				foreach (ToolPart toolPart in toolParts)
				{
					if (toolPart != null)
					{
						this._toolPartList.Add(toolPart);
					}
				}
			}
		}

		// Token: 0x0601D6FE RID: 120574 RVA: 0x00A21C4C File Offset: 0x00A1FE4C
		private void CreateToolPartFromType(Type toolPartType)
		{
			try
			{
				this._toolPartList.Add((ToolPart)Activator.CreateInstance(toolPartType, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture));
			}
			catch (Exception)
			{
				this.ErrorText = WebPartPageResource.GetString("FailToCreateErrorIntranet");
			}
		}

		// Token: 0x0601D6FF RID: 120575 RVA: 0x00A21CA0 File Offset: 0x00A1FEA0
		private void CreateStandardButtons()
		{
			if ((this._buttonsToCreate & 1) > 0)
			{
				this._ok = this.CreateToolPaneButton(WebPartPageResource.GetString("OK"), "MSOTlPn_OKBtn", new EventHandler(this.OnSaveButtonClick), "javascript:document.forms[MSOWebPartPageFormName].MSOTlPn_Button.value='save';", string.Empty, WebPartPageResource.GetString("ToolPaneOKAccelerator"), true);
			}
			if ((this._buttonsToCreate & 2) > 0)
			{
				this._cancel = this.CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_CnclBtn", new EventHandler(this.OnCancelButtonClick), null, WebPartPageResource.GetString("CancelToolTip"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), true);
			}
			if ((this._buttonsToCreate & 4) > 0)
			{
				this._apply = this.CreateToolPaneButton(WebPartPageResource.GetString("Apply"), "MSOTlPn_AppBtn", new EventHandler(this.OnApplyButtonClick), "javascript:document.forms[MSOWebPartPageFormName].MSOTlPn_Button.value='apply';", WebPartPageResource.GetString("ApplyToolTip"), WebPartPageResource.GetString("ToolPaneApplyAccelerator"), true);
			}
			if ((this._buttonsToCreate & 8) > 0)
			{
				this._cancel = this.CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_ClsBtn", new EventHandler(this.OnCancelButtonClick), null, WebPartPageResource.GetString("Close"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), true);
			}
		}

		// Token: 0x0601D700 RID: 120576 RVA: 0x00A21DD0 File Offset: 0x00A1FFD0
		private void CreateCommandUI()
		{
			this.Controls.Add(this.CommandUI);
			this.CreateStandardButtons();
			if (this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
			{
				if (!this.InCustomToolPane && !this.SPWebPartManager.ValidZonesAvailableAdd)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("CantAddWebParts"));
				}
				if (Utility.GetBrowserTier(this.Context) == 1)
				{
					string text = string.Empty;
					if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
					{
						text = WebPartPageResource.GetString("Import");
					}
					else
					{
						text = WebPartPageResource.GetString("Add");
					}
					this._add = this.CreateToolPaneButton(text, "MSOTlPn_AddBtn", new EventHandler(this.OnApplyButtonClick), null, WebPartPageResource.GetString("AddToolTip"), WebPartPageResource.GetString("ToolPaneAddAccelerator"), false);
					this.CommandUI.Controls.AddAt(0, new LiteralControl("&#160"));
					this.CommandUI.Controls.AddAt(0, this._add);
					this.AddButtonID = this._add.ClientID;
					this.CreateZoneDropdown();
					this._registerClickEvent = true;
					this._add.Enabled = false;
				}
			}
		}

		// Token: 0x0601D701 RID: 120577 RVA: 0x00A21F24 File Offset: 0x00A20124
		private void CreateCaption()
		{
			if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
			{
				if (this.SelectedAspWebPart != null)
				{
					this._captionText = WebPart.GetEffectiveTitleUnencoded(this.SelectedAspWebPart);
					if (this._captionText == null)
					{
						this._captionText = string.Empty;
					}
				}
				else
				{
					this._captionText = WebPartPageResource.GetString("Properties");
				}
			}
			else if (this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
			{
				this._captionText = WebPartPageResource.GetString("AddWebParts");
			}
			else if (this.SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode)
			{
				if (this.SPWebPartManager != null && this.SPWebPartManager.PersonalizationMode)
				{
					this._captionText = WebPartPageResource.GetString("ModifyMyPage");
				}
				else
				{
					this._captionText = WebPartPageResource.GetString("ModifySharedPage");
				}
			}
			else if (this.SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
			{
				WebPart selectedAspWebPart = this.SelectedAspWebPart;
				if (selectedAspWebPart != null && !string.IsNullOrEmpty(selectedAspWebPart.Title))
				{
					this._captionText = WebPartPageResource.GetString("OptionsOf", new object[] { WebPart.GetEffectiveTitleUnencoded(selectedAspWebPart) });
				}
				else
				{
					this._captionText = WebPartPageResource.GetString("Options");
				}
			}
			else if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
			{
				if (this._captionText == null)
				{
					this._captionText = Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(this._captionText);
				}
			}
			else if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				this._captionText = WebPartPageResource.GetString("ErrorWebPartTitle");
			}
			else
			{
				ULS.ShipAssertTag(943286650U, ULSCat.msoulscat_WSS_WebParts, false, "Invalid tool pane view", new object[0]);
			}
			if (this._captionText == null)
			{
				this._captionText = string.Empty;
			}
		}

		// Token: 0x0601D702 RID: 120578 RVA: 0x00A22108 File Offset: 0x00A20308
		internal Button CreateToolPaneButton(string buttonString, string buttonID, EventHandler eventFunction, string script, string toolTip, string accessKey, bool addToCommandUI)
		{
			if (buttonString == null || buttonID == null || eventFunction == null)
			{
				throw new ArgumentNullException();
			}
			Button button = new Button();
			if (this.InCustomToolPane)
			{
				button.Style["display"] = "none";
			}
			if (script != null)
			{
				button.Attributes["onclick"] = script;
			}
			int num = int.Parse(WebPartPageResource.GetString("ToolPaneButtonMaxCharsForSize"), CultureInfo.InvariantCulture);
			if (buttonString.Length <= num)
			{
				button.Width = new Unit(WebPartPageResource.GetString("ToolPaneButtonSize"), CultureInfo.CurrentUICulture);
			}
			button.Text = buttonString;
			button.ID = buttonID;
			button.EnableViewState = false;
			button.Click += eventFunction;
			button.ToolTip = toolTip;
			button.CssClass = "UserButton";
			button.AccessKey = accessKey;
			this._buttonList.Add(button);
			if (addToCommandUI)
			{
				if (this.CommandUI.Controls.Count > 0)
				{
					this.CommandUI.Controls.Add(new LiteralControl("&#160"));
				}
				this.CommandUI.Controls.Add(button);
			}
			return button;
		}

		// Token: 0x0601D703 RID: 120579 RVA: 0x00A2221C File Offset: 0x00A2041C
		internal void OnSaveButtonClick(object sender, EventArgs e)
		{
			ULS.SendTraceTag(943286833U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "{0}", new object[] { "Usage: Toolpane: Save button clicked for view:" + this.View });
			bool flag = this.ApplyChanges();
			if (((this.ErrorText == null || this.ErrorText.Length == 0) && flag && !this.InCustomToolPane) || (this.SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode && this.SPWebPartManager.OldDisplayMode == this.SPWebPartManager.DisplayMode && this.ViewState["oldError"] != null && this.ErrorText == (string)this.ViewState["oldError"]))
			{
				this.CloseToolPane();
			}
		}

		// Token: 0x0601D704 RID: 120580 RVA: 0x00A222EC File Offset: 0x00A204EC
		internal void OnCancelButtonClick(object sender, EventArgs e)
		{
			ULS.SendTraceTag(943286834U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "{0}", new object[] { "Usage: Toolpane: Cancel button clicked for view:" + this.View });
			bool flag = this.CancelChanges();
			if (flag && !this.InCustomToolPane)
			{
				this.CloseToolPane();
			}
		}

		// Token: 0x0601D705 RID: 120581 RVA: 0x00A22348 File Offset: 0x00A20548
		internal void OnApplyButtonClick(object sender, EventArgs e)
		{
			ULS.SendTraceTag(943286835U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Usage: Toolpane: Apply button clicked for view: {0}", new object[] { this.View.ToString() });
			this.ApplyChanges();
		}

		// Token: 0x0601D706 RID: 120582 RVA: 0x00A22390 File Offset: 0x00A20590
		internal void CloseToolPane()
		{
			this.NeedLayoutCanvas = false;
			foreach (object obj in this._toolPartList)
			{
				Control control = (Control)obj;
				this.Controls.Remove(control);
				if (this.SPWebPartManager != null && this.SPWebPartManager.SPWebParts != null)
				{
					this.SPWebPartManager.SPWebParts.AsArrayList.Remove(control);
				}
			}
			if (this.SPWebPartManager.DisplayMode != SPWebPartManager.NavigationDisplayMode && ToolPane.ShouldReturnToNavigationPart(this.Page))
			{
				this.SPWebPartManager.DisplayMode = SPWebPartManager.NavigationDisplayMode;
				this.SPWebPartManager.IgnoreHiddenFieldDisplayModeValue = true;
				return;
			}
			if (this.Page is WebPartPage)
			{
				((WebPartPage)this.Page).CleanToolPanePlaceHolders();
			}
			WebPartDisplayMode webPartDisplayMode = WebPartManager.BrowseDisplayMode;
			webPartDisplayMode = SPWebPartManager.GetChangedDisplayModeIfDesignViewFieldSet(this.Page, webPartDisplayMode);
			this.SPWebPartManager.toolPane = null;
			this.SPWebPartManager.DisplayMode = webPartDisplayMode;
			this.SPWebPartManager.IgnoreHiddenFieldDisplayModeValue = true;
		}

		// Token: 0x0601D707 RID: 120583 RVA: 0x00A224B0 File Offset: 0x00A206B0
		private bool ApplyChanges()
		{
			bool flag = false;
			if (!this.InCustomToolPane)
			{
				bool flag2 = false;
				try
				{
					flag2 = SPUtility.ValidateFormDigest();
				}
				catch (Exception ex)
				{
					int errorCode = ((SPException)ex).ErrorCode;
				}
				if (!flag2)
				{
					SPUtility.TransferToErrorPage(WebPartPageResource.GetString("SecurityValidationTimedOut") + "\n\n{0}", SPResource.GetString("RefreshPage", new object[0]), SPAlternateUrl.GetOriginalUriFromRequest(this.Page.Request).ToString());
				}
			}
			bool flag3 = this.SPWebPartManager != null && this.SPWebPartManager.RestorePartDefaults && this.SPWebPartManager.PersonalizationMode;
			if (!flag3)
			{
				this.SPWebPartManager.ClearPendingChanges();
				try
				{
					SPUserCodeWebPartEditorPart spuserCodeWebPartEditorPart = null;
					for (int i = base.EditorParts.Count - 1; i >= 0; i--)
					{
						EditorPart editorPart = base.EditorParts[i];
						if (editorPart.Display && editorPart.Visible)
						{
							if (editorPart is SPUserCodeWebPartEditorPart)
							{
								if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
								{
									spuserCodeWebPartEditorPart = editorPart as SPUserCodeWebPartEditorPart;
								}
							}
							else if (editorPart is ToolPart)
							{
								((ToolPart)editorPart).ApplyChanges();
							}
							else if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && !editorPart.ApplyChanges())
							{
								this.ErrorText = ToolPane.GetErrorText(null);
								flag = true;
							}
						}
					}
					if (spuserCodeWebPartEditorPart != null && !spuserCodeWebPartEditorPart.ApplyChanges())
					{
						this.ErrorText = ToolPane.GetErrorText(null);
						flag = true;
					}
					goto IL_01E9;
				}
				catch (Exception ex2)
				{
					if (ex2 is SecurityException || ex2 is PolicyException)
					{
						throw;
					}
					if (this.SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
					{
						this.ErrorText = ToolPane.GetErrorText(ex2, this.SPWebPartManager.DisplayMode);
					}
					flag = true;
					goto IL_01E9;
				}
			}
			ULS.SendTraceTag(943286836U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Usage: Customization and Personalization - Restore defaults" });
			IL_01E9:
			if (flag)
			{
				if (this.SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode && this.SPWebPartManager.DisplayMode != WebPartManager.EditDisplayMode)
				{
					this.ErrorText = WebPartPageResource.GetString("GenericToolpaneError");
				}
				return false;
			}
			if (this.SelectedAspWebPart != null && this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && !flag3)
			{
				foreach (object obj in base.EditorParts)
				{
					EditorPart editorPart2 = (EditorPart)obj;
					try
					{
						editorPart2.SyncChanges();
					}
					catch
					{
					}
				}
				if (this.InCustomToolPane)
				{
					return true;
				}
				try
				{
					SPLayoutProperties splayoutProperties = new SPLayoutProperties(this.SPWebPartManager, this.SelectedAspWebPart);
					this.SPWebPartManager.WPSavePropertiesInternal(splayoutProperties);
					this.SPWebPartManager.SavePendingChanges();
					return true;
				}
				catch (Exception ex3)
				{
					this.ErrorText = ToolPane.GetErrorText(ex3);
					return false;
				}
			}
			if (this.SelectedAspWebPart == null && this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && !flag3)
			{
				this.SPWebPartManager.DisplayMode = SPWebPartManager.ToolPaneErrorDisplayMode;
				this.SetErrorTextNoEncode(WebPartPageResource.GetString("ToolPaneMustSelectWebPart", new object[] { Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlUrlAttributeEncode(SPAlternateUrl.ContextUri.OriginalString) }));
				return false;
			}
			return true;
		}

		// Token: 0x0601D708 RID: 120584 RVA: 0x00A2283C File Offset: 0x00A20A3C
		internal static string GetErrorText(Exception e)
		{
			return ToolPane.GetErrorText(e, SPWebPartManager.ExtensibleViewDisplayMode);
		}

		// Token: 0x0601D709 RID: 120585 RVA: 0x00A2284C File Offset: 0x00A20A4C
		internal static string GetErrorText(Exception e, WebPartDisplayMode displayMode)
		{
			string text;
			if (displayMode == WebPartManager.EditDisplayMode)
			{
				text = WebPartPageResource.GetString("GenericToolpaneError");
			}
			else
			{
				text = WebPartPageResource.GetString("GenericErrorText");
			}
			return WebPartPageResource.GetString("SaveChangesError", new object[] { (e is WebPartPageUserException) ? e.Message : text });
		}

		// Token: 0x0601D70A RID: 120586 RVA: 0x00A228A4 File Offset: 0x00A20AA4
		private bool CancelChanges()
		{
			bool flag = false;
			for (int i = this._toolPartList.Count - 1; i >= 0; i--)
			{
				try
				{
					ToolPart toolPart = this._toolPartList[i] as ToolPart;
					if (toolPart != null)
					{
						toolPart.CancelChanges();
					}
				}
				catch (Exception)
				{
					flag = true;
				}
			}
			if (flag)
			{
				this.ErrorText = WebPartPageResource.GetString("GenericToolpaneError");
				return false;
			}
			return true;
		}

		// Token: 0x0601D70B RID: 120587 RVA: 0x00A22914 File Offset: 0x00A20B14
		internal static string GetShowToolPaneEventInternal(Control part, WebPartDisplayMode displayMode, PostbackSource source)
		{
			string text;
			if (part == null)
			{
				text = "MSOTlPn_ShowToolPane2('" + Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(displayMode.Name) + "');";
			}
			else
			{
				string text2 = part.ID;
				if (text2 == null || text2.Length == 0)
				{
					text2 = part.ClientID;
				}
				text = string.Concat(new string[]
				{
					"MSOTlPn_ShowToolPane2('",
					Microsoft.SharePoint.Utilities.SPHttpUtility.EcmaScriptStringLiteralEncode(displayMode.Name),
					"','",
					text2,
					"');"
				});
			}
			return "javascript:" + Utility.BuildSODEnsureScriptFuncCommand("browserScript", "MSOTlPn_ShowToolPane2", text);
		}

		// Token: 0x0601D70C RID: 120588 RVA: 0x00A229AC File Offset: 0x00A20BAC
		public static string GetShowExtensibleToolPaneEvent(string uniqueID)
		{
			return string.Concat(new string[]
			{
				"MSOTlPn_ShowToolPane2('",
				SPWebPartManager.ExtensibleViewDisplayMode.Name,
				"',",
				uniqueID,
				");"
			});
		}

		// Token: 0x0601D70D RID: 120589 RVA: 0x00A229EF File Offset: 0x00A20BEF
		[Obsolete("This function is deprecated. Use GetShowToolPaneEvent(WebPart webPart, WebPartDisplayMode displayMode) instead.", false)]
		public static string GetShowToolPaneEvent(WebPart webPart, ToolPane.ToolPaneView view)
		{
			return ToolPane.GetShowToolPaneEvent(webPart, ToolPane.conversionTable.GetDisplayMode(view));
		}

		// Token: 0x0601D70E RID: 120590 RVA: 0x00A22A02 File Offset: 0x00A20C02
		public static string GetShowToolPaneEvent(WebPart webPart, WebPartDisplayMode displayMode)
		{
			return ToolPane.GetShowToolPaneEventInternal(webPart, displayMode, PostbackSource.Unknown);
		}

		// Token: 0x0601D70F RID: 120591 RVA: 0x00A22A0C File Offset: 0x00A20C0C
		internal void CreateZoneDropdown()
		{
			this.ZoneChooser = ToolPane.CreateZoneDropdown(this.SPWebPartManager);
			this.ZoneChooser.ID = "MSOTlPn_ZoneDD";
			this.ZoneChooser.Enabled = false;
			PlaceHolder placeHolder = new PlaceHolder();
			placeHolder.Controls.Add(this.ZoneChooser);
			this.CommandUI.Controls.AddAt(0, new LiteralControl("&#160;&#160"));
			this.CommandUI.Controls.AddAt(0, placeHolder);
			LabelTagControl labelTagControl = new LabelTagControl(this.ZoneChooser, WebPartPageResource.GetString("AddTo"));
			this.CommandUI.Controls.AddAt(0, labelTagControl);
			this.ZoneChooserID = this.ZoneChooser.ClientID;
		}

		// Token: 0x0601D710 RID: 120592 RVA: 0x00A22AC4 File Offset: 0x00A20CC4
		[Obsolete("This function is deprecated. Use CreateZoneDropdown(SPWebPartManager webPartManager) instead.", false)]
		public static DropDownList CreateZoneDropdown(WebPartPage webPartPage)
		{
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(webPartPage) as SPWebPartManager;
			return ToolPane.CreateZoneDropdown(spwebPartManager);
		}

		// Token: 0x0601D711 RID: 120593 RVA: 0x00A22AE4 File Offset: 0x00A20CE4
		public static DropDownList CreateZoneDropdown(SPWebPartManager webPartManager)
		{
			DropDownList dropDownList = new DropDownList();
			dropDownList.CssClass = "UserSelect";
			if (webPartManager == null || webPartManager.Zones == null || webPartManager.Zones.Count < 1)
			{
				return dropDownList;
			}
			foreach (object obj in webPartManager.Zones)
			{
				WebPartZone webPartZone = (WebPartZone)obj;
				if (webPartZone is WebPartZone)
				{
					WebPartZone webPartZone2 = webPartZone as WebPartZone;
					bool flag = webPartZone.AllowLayoutChange && ((webPartZone2.AllowCustomization && webPartManager.CustomizationMode) || (webPartZone2.AllowPersonalization && webPartManager.PersonalizationMode));
					if (!string.IsNullOrEmpty(webPartZone.ID) && flag)
					{
						ListItem listItem = new ListItem();
						listItem.Value = Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(webPartZone.ID);
						if (string.IsNullOrEmpty(webPartZone.DisplayTitle))
						{
							listItem.Text = webPartZone.ID;
						}
						else
						{
							string text = Utility.FakeHTMLEllipsis(webPartZone.DisplayTitle, 20);
							listItem.Text = text;
						}
						dropDownList.Items.Add(listItem);
					}
				}
			}
			return dropDownList;
		}

		// Token: 0x0601D712 RID: 120594 RVA: 0x00A22C1C File Offset: 0x00A20E1C
		internal bool CheckForLayoutCanvasView()
		{
			this.EnsureChildControls();
			return this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode || this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode;
		}

		// Token: 0x0601D713 RID: 120595 RVA: 0x00A22CA0 File Offset: 0x00A20EA0
		private void RenderXMLIsland(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOWebPart", false);
			output.RenderBeginTag(HtmlTextWriterTag.Xml);
			output.RenderBeginTag("RESULT");
			if (this.frontPageWebPart != null || ((this.SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || this.SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode) && this.FrontPageGalleryPart != null))
			{
				output.RenderBeginTag("WEBPART");
				output.RenderBeginTag("DWP");
				MarkupProperties markupProperties = new MarkupProperties();
				try
				{
					if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && string.IsNullOrEmpty(this.ErrorText))
					{
						markupProperties = ToolPane.GetMarkupPropertiesFromPart(this.frontPageUri, this.frontPageWebPart, this.frontPageMarkupStorageKey, this.frontPageZoneId, this.frontPageWebPartImporter, this.frontPageRegisterDirectiveList, true, this.SPWebPartManager, this.SPWebPartManager.Web);
						this._errorText = markupProperties.Error;
						output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(markupProperties.Properties));
					}
					else if (this.SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode && string.IsNullOrEmpty(this.ErrorText))
					{
						Guid guid = Guid.NewGuid();
						if (string.IsNullOrEmpty(this.FrontPageGalleryPart.ID))
						{
							this.FrontPageGalleryPart.ID = Utility.StorageKeyToID(guid);
						}
						if (SPWebPartManager.GetEffectiveWebPartType(this.FrontPageGalleryPart.GetType(), SerializationTarget.Designer) == EffectiveWebPartType.AspNet)
						{
							string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MSOTlPn_Uri", SPRequestParameterSource.Form);
							if (value != null && value.Length > 0)
							{
								this.frontPageUri = new Uri(value);
							}
							markupProperties = ToolPane.GetMarkupPropertiesFromPart(this.frontPageUri, this.FrontPageGalleryPart, guid.ToString("B"), null, null, null, true, this.SPWebPartManager, this.SPWebPartManager.Web);
							this._errorText = markupProperties.Error;
							output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(markupProperties.Properties));
						}
						else
						{
							string text = ((WebPart)this.FrontPageGalleryPart).WriteXml();
							Type type = this.FrontPageGalleryPart.GetType();
							string text2 = string.Format("<{0}>{1}</{2}><{3}>{4}</{5}>", new object[]
							{
								"Assembly",
								type.Assembly.FullName,
								"Assembly",
								"TypeName",
								type.FullName,
								"TypeName"
							});
							output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text.Insert(text.IndexOf("</WebPart>"), text2)));
						}
					}
				}
				catch (Exception ex)
				{
					this._errorText = ex.Message;
				}
				output.RenderEndTag();
				output.RenderBeginTag("DESIGNTIMEHTML");
				output.Write("<![CDATA[");
				try
				{
					string text3 = null;
					if (this.SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
					{
						text3 = markupProperties.Preview;
					}
					else if (this.SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode)
					{
						if (SPWebPartManager.GetEffectiveWebPartType(this.FrontPageGalleryPart.GetType(), SerializationTarget.Designer) == EffectiveWebPartType.AspNet)
						{
							text3 = markupProperties.Preview;
						}
						else
						{
							text3 = ((WebPart)this.FrontPageGalleryPart).GetFullDesignTimeHtml();
						}
					}
					output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(text3));
				}
				catch (Exception ex2)
				{
					this._errorText = ex2.Message;
				}
				output.Write("]]>");
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderBeginTag("ERROR");
			output.Write(Microsoft.SharePoint.Utilities.SPHttpUtility.HtmlEncode(this.ErrorText));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x04018A50 RID: 100944
		internal const string ToolPaneQualifier = "MSOTlPn_";

		// Token: 0x04018A51 RID: 100945
		private const int _toolPaneWidth = 225;

		// Token: 0x04018A52 RID: 100946
		internal const string _viewFieldName = "MSOTlPn_View";

		// Token: 0x04018A53 RID: 100947
		private const string _selectedWpIdFieldName = "MSOTlPn_SelectedWpId";

		// Token: 0x04018A54 RID: 100948
		private const string _setSelectedPartInView = "MSOTlPn_SetSelectedPartInView";

		// Token: 0x04018A55 RID: 100949
		private const string _setToolPaneInView = "MSOTlPn_SetToolPaneInView";

		// Token: 0x04018A56 RID: 100950
		private const string _frontPageDWPFieldName = "MSOTlPn_DWP";

		// Token: 0x04018A57 RID: 100951
		private const string _frontPageLCIDFieldName = "MSOTlPn_LCID";

		// Token: 0x04018A58 RID: 100952
		private const string _frontPageUriFieldName = "MSOTlPn_Uri";

		// Token: 0x04018A59 RID: 100953
		private const string _showSettingsFieldName = "MSOTlPn_ShowSettings";

		// Token: 0x04018A5A RID: 100954
		private const string _maximizeToolPaneFunctionTemplate = "MSOTlPn_onToolPaneMaxClick()";

		// Token: 0x04018A5B RID: 100955
		private const string _minMaxToolPaneImageID = "MSOTlPn_minMaxIcon";

		// Token: 0x04018A5C RID: 100956
		private const string _closeToolPaneFunctionTemplate = "MSOTlPn_onToolPaneCloseClick();return false;";

		// Token: 0x04018A5D RID: 100957
		internal const string ShowToolPaneFunctionName = "MSOTlPn_ShowToolPane2";

		// Token: 0x04018A5E RID: 100958
		internal const string ShowToolPaneWrapperFunctionName = "MSOTlPn_ShowToolPane2Wrapper";

		// Token: 0x04018A5F RID: 100959
		internal const string ShowToolPaneWrapperSodFunctionName = "ShowToolPane2Wrapper";

		// Token: 0x04018A60 RID: 100960
		private const string _downLevelHeight = "460px";

		// Token: 0x04018A61 RID: 100961
		internal const string WindowResizeFunctionName = "MSOTlPn_WindowResize";

		// Token: 0x04018A62 RID: 100962
		internal const string CustomWindowResizeFunctionName = "MSOTlPn_CustomWindowResize";

		// Token: 0x04018A63 RID: 100963
		internal const string CheckUrlFunctionName = "MSOTlPn_CheckUrl";

		// Token: 0x04018A64 RID: 100964
		internal const string ToolPaneTdName = "MSOTlPn_MainTD";

		// Token: 0x04018A65 RID: 100965
		internal const string WebPartPageDivName = "MSOTlPn_WebPartPageDiv";

		// Token: 0x04018A66 RID: 100966
		internal const string ToolPartDivName = "MSOTlPn_ToolPartDiv";

		// Token: 0x04018A67 RID: 100967
		internal const string ErrorCellName = "MSOTlPn_ErrorTextCell";

		// Token: 0x04018A68 RID: 100968
		internal const string NotifyCellName = "MSOTlPn_NotifyTextCell";

		// Token: 0x04018A69 RID: 100969
		internal const string CaptionName = "MSOTlPn_ToolPaneCaption";

		// Token: 0x04018A6A RID: 100970
		internal const string CaptionSpanName = "MSOTlPn_TlPnCaptionSpan";

		// Token: 0x04018A6B RID: 100971
		internal const string ButtonSpanName = "MSOTlPn_ToolPaneButtons";

		// Token: 0x04018A6C RID: 100972
		internal const string ToolPaneTableID = "MSOTlPn_Tbl";

		// Token: 0x04018A6D RID: 100973
		private const string _innerTableID = "MSOTlPn_InnerTbl";

		// Token: 0x04018A6E RID: 100974
		internal const string ResizeFunctionName = "MSOTlPn_Resize";

		// Token: 0x04018A6F RID: 100975
		internal const string RestoreSettingsFieldName = "MSO_RestoreSettings";

		// Token: 0x04018A70 RID: 100976
		internal const string EulaDisplayFunctionName = "MSOTlPn_EulaDisplay";

		// Token: 0x04018A71 RID: 100977
		internal const string TPButtonClicked = "MSOTlPn_Button";

		// Token: 0x04018A72 RID: 100978
		private const string ToolPaneWebPartParam = "WPID";

		// Token: 0x04018A73 RID: 100979
		private SPWeb _web;

		// Token: 0x04018A74 RID: 100980
		private bool _toolPaneMaximized;

		// Token: 0x04018A75 RID: 100981
		internal static string PostbackSourceFieldName = "MSOWebPartPage_PostbackSource";

		// Token: 0x04018A76 RID: 100982
		private ArrayList _toolPartList = new ArrayList();

		// Token: 0x04018A77 RID: 100983
		private ArrayList _buttonList = new ArrayList();

		// Token: 0x04018A78 RID: 100984
		private string _errorText = string.Empty;

		// Token: 0x04018A79 RID: 100985
		private bool _encodeErrorText = true;

		// Token: 0x04018A7A RID: 100986
		private WebPart _selectedWebPart;

		// Token: 0x04018A7B RID: 100987
		private bool _selectedWebPartSet;

		// Token: 0x04018A7C RID: 100988
		private string _captionText;

		// Token: 0x04018A7D RID: 100989
		private bool _inCustomToolPane;

		// Token: 0x04018A7E RID: 100990
		private ToolPane.ToolPaneView _view;

		// Token: 0x04018A7F RID: 100991
		private bool _needLayoutCanvas;

		// Token: 0x04018A80 RID: 100992
		internal DropDownList ZoneChooser;

		// Token: 0x04018A81 RID: 100993
		private WebPart frontPageWebPart;

		// Token: 0x04018A82 RID: 100994
		private WebPartImporter frontPageWebPartImporter;

		// Token: 0x04018A83 RID: 100995
		private Uri frontPageUri;

		// Token: 0x04018A84 RID: 100996
		internal WebPart FrontPageGalleryPart;

		// Token: 0x04018A85 RID: 100997
		private List<RegisterDirectiveData> frontPageRegisterDirectiveList;

		// Token: 0x04018A86 RID: 100998
		private IServerDocumentDesigner frontPageServerDocumentDesigner;

		// Token: 0x04018A87 RID: 100999
		private Unit _width;

		// Token: 0x04018A88 RID: 101000
		internal ToolBar _toolBar;

		// Token: 0x04018A89 RID: 101001
		internal string ZoneChooserID;

		// Token: 0x04018A8A RID: 101002
		internal string AddButtonID;

		// Token: 0x04018A8B RID: 101003
		private ArrayList _areas = new ArrayList();

		// Token: 0x04018A8C RID: 101004
		private bool _renderCloseButton = true;

		// Token: 0x04018A8D RID: 101005
		private int _buttonsToCreate;

		// Token: 0x04018A8E RID: 101006
		private static int dummyZoneInc;

		// Token: 0x04018A8F RID: 101007
		private string frontPageMarkupStorageKey;

		// Token: 0x04018A90 RID: 101008
		private string frontPageZoneId;

		// Token: 0x04018A91 RID: 101009
		private Button _ok;

		// Token: 0x04018A92 RID: 101010
		private Button _cancel;

		// Token: 0x04018A93 RID: 101011
		private Button _apply;

		// Token: 0x04018A94 RID: 101012
		internal Button _add;

		// Token: 0x04018A95 RID: 101013
		private bool _registerClickEvent;

		// Token: 0x04018A96 RID: 101014
		internal string _addButtonPostBack;

		// Token: 0x04018A97 RID: 101015
		private PlaceHolder _commandUI;

		// Token: 0x04018A98 RID: 101016
		private PlaceHolder _notifyUI;

		// Token: 0x04018A99 RID: 101017
		private ArrayList _fixedAreas;

		// Token: 0x04018A9A RID: 101018
		internal bool _safeToAddRemoveToolParts;

		// Token: 0x04018A9B RID: 101019
		internal static ToolPane.ConversionHashTable conversionTable = new ToolPane.ConversionHashTable();

		// Token: 0x04018A9C RID: 101020
		internal bool _viewLocked;

		// Token: 0x04018AA0 RID: 101024
		private bool _widthOrHeightSpecified;

		// Token: 0x02002F67 RID: 12135
		public enum ToolPaneView
		{
			// Token: 0x04018AA2 RID: 101026
			ExtensibleView = -1,
			// Token: 0x04018AA3 RID: 101027
			Closed,
			// Token: 0x04018AA4 RID: 101028
			Properties,
			// Token: 0x04018AA5 RID: 101029
			GalleryBrowse,
			// Token: 0x04018AA6 RID: 101030
			GallerySearch,
			// Token: 0x04018AA7 RID: 101031
			Navigation,
			// Token: 0x04018AA8 RID: 101032
			Import,
			// Token: 0x04018AA9 RID: 101033
			WebPart,
			// Token: 0x04018AAA RID: 101034
			Error
		}

		// Token: 0x02002F68 RID: 12136
		private enum ToolPaneArea
		{
			// Token: 0x04018AAC RID: 101036
			None = -1,
			// Token: 0x04018AAD RID: 101037
			Caption,
			// Token: 0x04018AAE RID: 101038
			Error,
			// Token: 0x04018AAF RID: 101039
			ToolParts,
			// Token: 0x04018AB0 RID: 101040
			Notify,
			// Token: 0x04018AB1 RID: 101041
			Commands,
			// Token: 0x04018AB2 RID: 101042
			FixedArea
		}

		// Token: 0x02002F69 RID: 12137
		private enum ToolPaneButtonsEx
		{
			// Token: 0x04018AB4 RID: 101044
			OK = 1,
			// Token: 0x04018AB5 RID: 101045
			Cancel,
			// Token: 0x04018AB6 RID: 101046
			Apply = 4,
			// Token: 0x04018AB7 RID: 101047
			Done = 8
		}

		// Token: 0x02002F6A RID: 12138
		internal class ConversionHashTable
		{
			// Token: 0x0601D715 RID: 120597 RVA: 0x00A2306E File Offset: 0x00A2126E
			public ConversionHashTable()
			{
				this.ConstructHashTablesForConversion();
			}

			// Token: 0x0601D716 RID: 120598 RVA: 0x00A23092 File Offset: 0x00A21292
			private void AddToHashtable(WebPartDisplayMode displayMode, int toolPaneView)
			{
				this.DisplayModeToToolPaneView.Add(displayMode, toolPaneView);
				this.ToolPaneViewToDisplayMode.Add(toolPaneView, displayMode);
			}

			// Token: 0x0601D717 RID: 120599 RVA: 0x00A230B8 File Offset: 0x00A212B8
			private void ConstructHashTablesForConversion()
			{
				this.AddToHashtable(SPWebPartManager.ExtensibleViewDisplayMode, -1);
				this.AddToHashtable(WebPartManager.BrowseDisplayMode, 0);
				this.AddToHashtable(WebPartManager.EditDisplayMode, 1);
				this.AddToHashtable(WebPartManager.CatalogDisplayMode, 2);
				this.AddToHashtable(SPWebPartManager.GallerySearchDisplayMode, 3);
				this.AddToHashtable(SPWebPartManager.NavigationDisplayMode, 4);
				this.AddToHashtable(SPWebPartManager.ImportDisplayMode, 5);
				this.AddToHashtable(SPWebPartManager.DownLevelWebPartMenuDisplayMode, 6);
				this.AddToHashtable(SPWebPartManager.ToolPaneErrorDisplayMode, 7);
			}

			// Token: 0x0601D718 RID: 120600 RVA: 0x00A23131 File Offset: 0x00A21331
			public WebPartDisplayMode GetDisplayMode(ToolPane.ToolPaneView view)
			{
				return (WebPartDisplayMode)this.ToolPaneViewToDisplayMode[(int)view];
			}

			// Token: 0x0601D719 RID: 120601 RVA: 0x00A2314C File Offset: 0x00A2134C
			public ToolPane.ToolPaneView GetToolPaneView(WebPartDisplayMode displayMode)
			{
				object obj = this.DisplayModeToToolPaneView[displayMode];
				ToolPane.ToolPaneView toolPaneView = ToolPane.ToolPaneView.Closed;
				if (obj != null)
				{
					toolPaneView = (ToolPane.ToolPaneView)obj;
				}
				return toolPaneView;
			}

			// Token: 0x04018AB8 RID: 101048
			private Hashtable DisplayModeToToolPaneView = new Hashtable();

			// Token: 0x04018AB9 RID: 101049
			private Hashtable ToolPaneViewToDisplayMode = new Hashtable();
		}

		// Token: 0x02002F6B RID: 12139
		// (Invoke) Token: 0x0601D71B RID: 120603
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public delegate void ErrorOccurredEventHandler(object sender, ToolPane.ErrorEventArgs e);

		// Token: 0x02002F6C RID: 12140
		// (Invoke) Token: 0x0601D71F RID: 120607
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public delegate void ViewChangeEventHandler(object sender, ToolPane.ViewChangeEventArgs e);

		// Token: 0x02002F6D RID: 12141
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public class ErrorEventArgs : EventArgs
		{
			// Token: 0x170097AE RID: 38830
			// (get) Token: 0x0601D722 RID: 120610 RVA: 0x00A23173 File Offset: 0x00A21373
			public string Description
			{
				get
				{
					return this._description;
				}
			}

			// Token: 0x0601D723 RID: 120611 RVA: 0x00A2317B File Offset: 0x00A2137B
			public ErrorEventArgs(string description)
			{
				this._description = description;
			}

			// Token: 0x04018ABA RID: 101050
			protected string _description;
		}

		// Token: 0x02002F6E RID: 12142
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public class ViewChangeEventArgs : EventArgs
		{
			// Token: 0x170097AF RID: 38831
			// (get) Token: 0x0601D724 RID: 120612 RVA: 0x00A2318A File Offset: 0x00A2138A
			public ToolPane.ToolPaneView View
			{
				get
				{
					return this._view;
				}
			}

			// Token: 0x0601D725 RID: 120613 RVA: 0x00A23192 File Offset: 0x00A21392
			public ViewChangeEventArgs(ToolPane.ToolPaneView view)
			{
				this._view = view;
			}

			// Token: 0x04018ABB RID: 101051
			protected ToolPane.ToolPaneView _view;
		}
	}
}
