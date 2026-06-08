using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D82 RID: 11650
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ClientWebPart : WebPart, IWebPartToolPaneCustomProperties, ReplacementTokens.ITokenLookup, ITrackingPersonalizable, IChromeSettings
	{
		// Token: 0x170092EF RID: 37615
		// (get) Token: 0x0601C3AE RID: 115630 RVA: 0x0099EAD0 File Offset: 0x0099CCD0
		// (set) Token: 0x0601C3AF RID: 115631 RVA: 0x0099EAD8 File Offset: 0x0099CCD8
		[Personalizable(PersonalizationScope.Shared)]
		public Guid FeatureId
		{
			get
			{
				return this.m_featureId;
			}
			set
			{
				if (object.Equals(this.m_featureId, value))
				{
					return;
				}
				this.m_featureId = value;
				this.TryToSetClientWebPartElement();
			}
		}

		// Token: 0x170092F0 RID: 37616
		// (get) Token: 0x0601C3B0 RID: 115632 RVA: 0x0099EB00 File Offset: 0x0099CD00
		Unit IChromeSettings.Width
		{
			get
			{
				Unit unit;
				if (string.IsNullOrEmpty(this.Width.ToString()) && this.ClientWebPartElement != null)
				{
					unit = this.ClientWebPartElement.DefaultWidth;
				}
				else
				{
					unit = this.Width;
				}
				return unit;
			}
		}

		// Token: 0x170092F1 RID: 37617
		// (get) Token: 0x0601C3B1 RID: 115633 RVA: 0x0099EB48 File Offset: 0x0099CD48
		Unit IChromeSettings.Height
		{
			get
			{
				Unit unit;
				if (string.IsNullOrEmpty(this.Height.ToString()) && this.ClientWebPartElement != null)
				{
					unit = this.ClientWebPartElement.DefaultHeight;
				}
				else
				{
					unit = this.Height;
				}
				return unit;
			}
		}

		// Token: 0x170092F2 RID: 37618
		// (get) Token: 0x0601C3B2 RID: 115634 RVA: 0x0099EB90 File Offset: 0x0099CD90
		string IChromeSettings.TitleUrl
		{
			get
			{
				string text = this.TitleUrl;
				if (string.IsNullOrEmpty(text) && this.Web != null && this.AppInstanceId != null)
				{
					SPAppInstance appInstanceById = this.Web.GetAppInstanceById(this.AppInstanceId.Value);
					if (appInstanceById != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						string text2 = SPWebPartManager.ReplaceTokens(this.Context, this.Web, this, appInstanceById.LaunchUrl.OriginalString, this, true, ReplacementTokensEncoding.UrlKeyValueEncode);
						stringBuilder.Append(SPUtility.GetWebLayoutsFolder(this.Web));
						stringBuilder.Append("appredirect.aspx?client_id=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(appInstanceById.AppPrincipalId));
						stringBuilder.Append("&redirect_uri=");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
						text = stringBuilder.ToString();
					}
				}
				if (!string.IsNullOrEmpty(text) && this.m_hostWebTokenContext != null)
				{
					text = SPAppIFrame.ResolveUrl(text, this.m_hostWebTokenContext, null);
					if (Utility.CheckPath(text, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
					{
						ULS.SendTraceTag(2232482U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "TitleUrl for ClientWebPart {0} is unsafe. Url {1}.", new object[] { this.ID, text });
						throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("FriendlyTitleUrl") }));
					}
				}
				return text;
			}
		}

		// Token: 0x170092F3 RID: 37619
		// (get) Token: 0x0601C3B3 RID: 115635 RVA: 0x0099ECE3 File Offset: 0x0099CEE3
		internal Guid? AppInstanceId
		{
			get
			{
				return this.m_appInstanceId;
			}
		}

		// Token: 0x170092F4 RID: 37620
		// (get) Token: 0x0601C3B4 RID: 115636 RVA: 0x0099ECEB File Offset: 0x0099CEEB
		// (set) Token: 0x0601C3B5 RID: 115637 RVA: 0x0099ECF3 File Offset: 0x0099CEF3
		[Personalizable(PersonalizationScope.Shared)]
		public Guid ProductId
		{
			get
			{
				return this.m_productId;
			}
			set
			{
				if (object.Equals(this.m_productId, value))
				{
					return;
				}
				this.m_productId = value;
			}
		}

		// Token: 0x170092F5 RID: 37621
		// (get) Token: 0x0601C3B6 RID: 115638 RVA: 0x0099ED15 File Offset: 0x0099CF15
		// (set) Token: 0x0601C3B7 RID: 115639 RVA: 0x0099ED1D File Offset: 0x0099CF1D
		[Personalizable(PersonalizationScope.Shared)]
		public Guid ProductWebId
		{
			get
			{
				return this.m_productWebId;
			}
			set
			{
				if (object.Equals(this.m_productWebId, value))
				{
					return;
				}
				this.m_productWebId = value;
			}
		}

		// Token: 0x170092F6 RID: 37622
		// (get) Token: 0x0601C3B8 RID: 115640 RVA: 0x0099ED3F File Offset: 0x0099CF3F
		// (set) Token: 0x0601C3B9 RID: 115641 RVA: 0x0099ED47 File Offset: 0x0099CF47
		[Personalizable(PersonalizationScope.Shared)]
		public string WebPartName
		{
			get
			{
				return this.m_webPartName;
			}
			set
			{
				if (string.CompareOrdinal(this.m_webPartName, value) == 0)
				{
					return;
				}
				this.m_webPartName = value;
				this.TryToSetClientWebPartElement();
			}
		}

		// Token: 0x170092F7 RID: 37623
		// (get) Token: 0x0601C3BA RID: 115642 RVA: 0x0099ED65 File Offset: 0x0099CF65
		[RequiresDesignerPermission(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ClientWebPartPropertyCollection Properties
		{
			get
			{
				if (this.m_properties == null)
				{
					this.m_properties = new ClientWebPartPropertyCollection(this);
				}
				return this.m_properties;
			}
		}

		// Token: 0x0601C3BB RID: 115643 RVA: 0x0099ED84 File Offset: 0x0099CF84
		private void EnsureSolutionAndRegisteredForRuntimeMetadata()
		{
			if (this.AppInstanceId != null && this.Web != null)
			{
				SPAppRuntimeMetadataCollection appRuntimeMetadataCollection = this.Web.Site.AppRuntimeMetadataCollection;
				if (appRuntimeMetadataCollection != null)
				{
					appRuntimeMetadataCollection.RegisterAppInstanceId(this.AppInstanceId.Value);
				}
			}
		}

		// Token: 0x0601C3BC RID: 115644 RVA: 0x0099EDD4 File Offset: 0x0099CFD4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			try
			{
				if (this.m_htmlRenderException == null)
				{
					base.CreateChildControls();
					this.TryToSetClientWebPartElement();
					if (this.ClientWebPartElement != null && this.ClientWebPartElement.SourcePageUrl != null)
					{
						this.m_renderInIFrame = true;
						SPAppRuntimeMetadata spappRuntimeMetadata = null;
						if (this.AppInstanceId != null && this.Web != null)
						{
							SPAppRuntimeMetadataCollection appRuntimeMetadataCollection = this.Web.Site.AppRuntimeMetadataCollection;
							if (appRuntimeMetadataCollection != null)
							{
								spappRuntimeMetadata = appRuntimeMetadataCollection.GetAppInstanceIdData(this.AppInstanceId.Value);
							}
						}
						this.m_hostWebTokenContext = new SPHostWebTokenContext(this.Web, spappRuntimeMetadata);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2405979U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in CreateChildControls for ClientWebPart {0}. {1}", new object[]
				{
					this.ID,
					ex.ToString()
				});
				this.m_htmlRenderException = ex;
			}
		}

		// Token: 0x0601C3BD RID: 115645 RVA: 0x0099EEB8 File Offset: 0x0099D0B8
		protected override void OnPreRender(EventArgs e)
		{
			try
			{
				if (this.m_htmlRenderException == null && this.m_renderInIFrame && this.m_hostWebTokenContext != null)
				{
					this.m_appIFrame = new SPAppIFrame(this.m_hostWebTokenContext);
					string text = SPWebPartManager.ReplaceTokens(this.Context, this.Web, this, this.ClientWebPartElement.SourcePageUrl, this, true, ReplacementTokensEncoding.UrlKeyValueEncode);
					if (text != null)
					{
						if (Utility.CheckPath(text, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
						{
							ULS.SendTraceTag(2405980U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Src Url for the ClientWebPart {0} is unsafe. Url {1}.", new object[] { this.ID, text });
							throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyValueIsInvalid", new object[]
							{
								text,
								"Src",
								this.ClientWebPartElement.Name
							}));
						}
						this.m_appIFrame.Src = text;
					}
					else
					{
						this.m_appIFrame.Src = string.Empty;
					}
					this.Controls.Add(this.m_appIFrame);
					this.m_appIFrame.Attributes["frameborder"] = "0";
					this.m_appIFrame.Width = this.Width.ToString();
					this.m_appIFrame.Height = this.Height.ToString();
					if (this.ClientWebPartElement != null)
					{
						this.m_appIFrame.DefaultWidth = this.ClientWebPartElement.DefaultWidth.ToString();
						this.m_appIFrame.DefaultHeight = this.ClientWebPartElement.DefaultHeight.ToString();
					}
					WebPartZone webPartZone = base.Zone as WebPartZone;
					if (webPartZone != null)
					{
						SPChrome spchrome = webPartZone.WebPartChrome as SPChrome;
						if (spchrome != null)
						{
							SPChromeSettings spchromeSettings = spchrome.GetSPChromeSettings(this);
							if (spchromeSettings != null)
							{
								spchromeSettings.OverflowAuto = false;
							}
						}
					}
					base.OnPreRender(e);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2405981U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in OnPreRender for ClientWebPart {0}. {1}", new object[]
				{
					this.ID,
					e.ToString()
				});
				this.m_htmlRenderException = ex;
			}
		}

		// Token: 0x0601C3BE RID: 115646 RVA: 0x0099F0FC File Offset: 0x0099D2FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs args)
		{
			try
			{
				if (this.m_htmlRenderException == null)
				{
					this.EnsureWeb();
					base.OnInit(args);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2405982U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in OnInit for ClientWebPart {0}. {1}", new object[]
				{
					this.ID,
					ex.ToString()
				});
				this.m_htmlRenderException = ex;
			}
		}

		// Token: 0x0601C3BF RID: 115647 RVA: 0x0099F16C File Offset: 0x0099D36C
		internal void StandaloneRender(HtmlTextWriter writer)
		{
			ULS.SendTraceTag(19752847U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Rendering ClientWebPart standalone");
			this.EnsureChildControls();
			EventArgs e = new EventArgs();
			this.OnInit(e);
			this.OnPreRender(e);
			this.m_appIFrame.PrepareForStandaloneRender();
			this.Render(writer);
			ULS.SendTraceTag(19752848U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Rendered ClientWebPart standalone");
		}

		// Token: 0x0601C3C0 RID: 115648 RVA: 0x0099F1D1 File Offset: 0x0099D3D1
		internal void OverrideEditMode(bool editMode)
		{
			this.overrideEditMode = true;
			this.editModeValue = editMode;
		}

		// Token: 0x0601C3C1 RID: 115649 RVA: 0x0099F1E4 File Offset: 0x0099D3E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (this.m_htmlRenderException == null && !this.m_renderInIFrame)
			{
				string text3 = string.Empty;
				try
				{
					this.EnsureWeb();
					text3 = this.GetHtmlContentForRender();
					writer.Write(text3);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2405983U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in Render for ClientWebPart {0}. {1}", new object[]
					{
						this.ID,
						ex.ToString()
					});
					this.m_htmlRenderException = ex;
				}
			}
			if (this.m_web != null)
			{
				text = this.m_web.ID.ToString();
				if (this.m_web.Site != null && this.m_web.Site.SiteSubscription != null)
				{
					text2 = this.m_web.Site.SiteSubscription.Id.ToString();
				}
			}
			ULS.SendTraceTag(5888222U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ClientWebPartUsage Id={0},WebPartName={1},ProductId={2},RenderInIFrame={3},AppInstanceId={4},Error={5},WebId={6},SiteSubscriptionId={7}", new object[] { this.ID, this.m_webPartName, this.m_productId, this.m_renderInIFrame, this.m_appInstanceId, this.m_htmlRenderException, text, text2 });
			if (this.m_htmlRenderException != null)
			{
				string text4 = ErrorWebPart.ConvertExceptionToHtmlContent(null, this.m_htmlRenderException, false);
				writer.Write(text4);
				return;
			}
			base.Render(writer);
		}

		// Token: 0x170092F8 RID: 37624
		// (get) Token: 0x0601C3C2 RID: 115650 RVA: 0x0099F370 File Offset: 0x0099D570
		internal SPClientWebPartElement ClientWebPartElement
		{
			get
			{
				return this.m_clientWebPartElement;
			}
		}

		// Token: 0x170092F9 RID: 37625
		// (get) Token: 0x0601C3C3 RID: 115651 RVA: 0x0099F378 File Offset: 0x0099D578
		// (set) Token: 0x0601C3C4 RID: 115652 RVA: 0x0099F380 File Offset: 0x0099D580
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			set
			{
				this.m_web = value;
				this.TryToSetClientWebPartElement();
			}
		}

		// Token: 0x170092FA RID: 37626
		// (get) Token: 0x0601C3C5 RID: 115653 RVA: 0x0099F38F File Offset: 0x0099D58F
		internal bool TrackingLoad
		{
			get
			{
				return 0 != this.m_trackingLoadCount;
			}
		}

		// Token: 0x170092FB RID: 37627
		// (get) Token: 0x0601C3C6 RID: 115654 RVA: 0x0099F39D File Offset: 0x0099D59D
		internal bool TrackingSave
		{
			get
			{
				return 0 != this.m_trackingSaveCount;
			}
		}

		// Token: 0x0601C3C7 RID: 115655 RVA: 0x0099F3AB File Offset: 0x0099D5AB
		internal void SetPropertyFromDeserialize(string name, string value)
		{
			this.Properties.AddOrUpdatePropertyInternal(this, name, value);
		}

		// Token: 0x0601C3C8 RID: 115656 RVA: 0x0099F3BC File Offset: 0x0099D5BC
		private void TryToSetClientWebPartElement()
		{
			this.m_clientWebPartElement = null;
			this.m_trySetErrorString = null;
			if (this.Web != null && !object.Equals(Guid.Empty, this.FeatureId) && !string.IsNullOrEmpty(this.WebPartName))
			{
				SPFeature spfeature = this.m_web.Features[this.FeatureId];
				if (spfeature == null)
				{
					SPSite site = this.m_web.Site;
					if (site != null)
					{
						spfeature = site.Features[this.FeatureId];
					}
				}
				if (spfeature != null)
				{
					SPElementDefinitionCollection elementDefinitions = spfeature.Definition.GetElementDefinitions(this.Web.Locale);
					if (elementDefinitions != null)
					{
						foreach (object obj in ((IEnumerable)elementDefinitions))
						{
							SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
							SPClientWebPartElement spclientWebPartElement = spelementDefinition as SPClientWebPartElement;
							if (spclientWebPartElement != null && string.Compare(spclientWebPartElement.Name, this.WebPartName, StringComparison.Ordinal) == 0)
							{
								this.m_clientWebPartElement = spclientWebPartElement;
								break;
							}
						}
					}
					if (this.m_clientWebPartElement == null)
					{
						this.m_trySetErrorString = WebPartPageResource.GetString("ClientWebPart_MissingSPClientWebPartElement", new object[] { this.WebPartName, this.FeatureId, this.WebPartName });
						ULS.SendTraceTag(2200839U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, this.m_trySetErrorString);
					}
					if (null != spfeature.Definition)
					{
						SPFeatureDefinitionContext spfeatureDefinitionContext = spfeature.Definition.SPFeatureDefinitionContext;
						SPUserCodeFeatureDefinitionContext spuserCodeFeatureDefinitionContext = spfeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
						if (spuserCodeFeatureDefinitionContext != null)
						{
							this.m_appInstanceId = spuserCodeFeatureDefinitionContext.AppInstanceId;
							this.EnsureSolutionAndRegisteredForRuntimeMetadata();
						}
					}
				}
				else
				{
					this.m_trySetErrorString = WebPartPageResource.GetString("ClientWebPart_FeatureCannotBeFound", new object[] { this.WebPartName, this.FeatureId });
					ULS.SendTraceTag(2200840U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, this.m_trySetErrorString);
				}
			}
			if (this.m_clientWebPartElement != null)
			{
				this.Properties.EnsurePropertiesValid();
			}
		}

		// Token: 0x0601C3C9 RID: 115657 RVA: 0x0099F5D4 File Offset: 0x0099D7D4
		internal string GetClientWebPartElementStatusString()
		{
			if (this.ClientWebPartElement != null)
			{
				return null;
			}
			string text;
			if (object.Equals(Guid.Empty, this.FeatureId))
			{
				if (string.IsNullOrEmpty(this.WebPartName))
				{
					text = WebPartPageResource.GetString("ClientWebPart_NoFeatureIdOrWebPartName");
				}
				else
				{
					text = WebPartPageResource.GetString("ClientWebPart_NoFeatureIdButHaveName", new object[] { this.WebPartName });
				}
			}
			else if (string.IsNullOrEmpty(this.WebPartName))
			{
				text = WebPartPageResource.GetString("ClientWebPart_NoNameButHaveFeatureId", new object[] { this.FeatureId });
			}
			else if (this.Web == null)
			{
				text = WebPartPageResource.GetString("ClientWebPart_WebNotSet", new object[] { this.WebPartName, this.FeatureId });
			}
			else if (!string.IsNullOrEmpty(this.m_trySetErrorString))
			{
				text = this.m_trySetErrorString;
			}
			else
			{
				text = WebPartPageResource.GetString("ClientWebPart_FeatureCannotBeFound", new object[] { this.WebPartName, this.FeatureId });
			}
			return text;
		}

		// Token: 0x0601C3CA RID: 115658 RVA: 0x0099F6F0 File Offset: 0x0099D8F0
		private string GetHtmlContentForRender()
		{
			string text = string.Empty;
			if (this.ClientWebPartElement == null)
			{
				throw new WebPartPageUserException(this.GetClientWebPartElementStatusString());
			}
			text = this.ClientWebPartElement.GetHtmlContent(this.Web.Locale);
			return SPWebPartManager.ReplaceTokens(this.Context, this.Web, this, text, this, true, ReplacementTokensEncoding.EcmaScriptEncode);
		}

		// Token: 0x0601C3CB RID: 115659 RVA: 0x0099F748 File Offset: 0x0099D948
		private void EnsureWeb()
		{
			if (this.Web == null)
			{
				SPWeb spweb = null;
				SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
				if (spwebPartManager != null)
				{
					spweb = spwebPartManager.Web;
				}
				else if (this.Context != null)
				{
					spweb = SPControl.GetContextWeb(this.Context);
				}
				this.Web = spweb;
			}
		}

		// Token: 0x0601C3CC RID: 115660 RVA: 0x0099F794 File Offset: 0x0099D994
		List<SPEditorPartProperty> IWebPartToolPaneCustomProperties.GetToolPaneCustomProperties(bool excludeSharedProperties)
		{
			if (this.ClientWebPartElement == null)
			{
				return null;
			}
			List<SPEditorPartProperty> list = new List<SPEditorPartProperty>();
			foreach (ClientWebPartProperty clientWebPartProperty in ((IEnumerable<ClientWebPartProperty>)this.Properties))
			{
				if (clientWebPartProperty.WebBrowsable && (!excludeSharedProperties || clientWebPartProperty.Scope != PersonalizationScope.Shared))
				{
					SPEditorPartProperty speditorPartProperty = null;
					switch (clientWebPartProperty.PropertyType)
					{
					case SPClientWebPartElement.ClientWebPartPropertyType.String:
						speditorPartProperty = new SPEditorPartStringProperty(clientWebPartProperty.Name, clientWebPartProperty.WebDisplayName, clientWebPartProperty.RequiresDesignerPermission);
						break;
					case SPClientWebPartElement.ClientWebPartPropertyType.Int:
						speditorPartProperty = new SPEditorPartNumericProperty(clientWebPartProperty.Name, clientWebPartProperty.WebDisplayName, clientWebPartProperty.RequiresDesignerPermission, typeof(int));
						break;
					case SPClientWebPartElement.ClientWebPartPropertyType.Boolean:
						speditorPartProperty = new SPEditorPartBoolProperty(clientWebPartProperty.Name, clientWebPartProperty.WebDisplayName, clientWebPartProperty.RequiresDesignerPermission);
						break;
					case SPClientWebPartElement.ClientWebPartPropertyType.Enum:
					{
						List<SPEditorPartChoicePropertyItem> toolPaneChoiceItems = clientWebPartProperty.GetToolPaneChoiceItems();
						speditorPartProperty = new SPEditorPartChoiceProperty(clientWebPartProperty.Name, clientWebPartProperty.WebDisplayName, clientWebPartProperty.RequiresDesignerPermission, toolPaneChoiceItems.ToArray());
						break;
					}
					}
					speditorPartProperty.Description = clientWebPartProperty.WebDescription;
					speditorPartProperty.Category = clientWebPartProperty.WebCategory;
					speditorPartProperty.SyncChanges += this.ToolPane_OnSyncChanges;
					speditorPartProperty.ApplyChanges += this.ToolPane_OnApply;
					list.Add(speditorPartProperty);
				}
			}
			list.Sort(new Comparison<SPEditorPartProperty>(ClientWebPart.ComparePropertyByDisplayName));
			return list;
		}

		// Token: 0x0601C3CD RID: 115661 RVA: 0x0099F914 File Offset: 0x0099DB14
		private static int ComparePropertyByDisplayName(SPEditorPartProperty a, SPEditorPartProperty b)
		{
			return string.Compare(a.DisplayName, b.DisplayName, true, CultureInfo.CurrentUICulture);
		}

		// Token: 0x0601C3CE RID: 115662 RVA: 0x0099F930 File Offset: 0x0099DB30
		private void ToolPane_OnSyncChanges(SPEditorPartProperty psp, SPEditorPartPropertySyncChangesEventArgs syncData)
		{
			if (syncData is SPEditorPartChoicePropertySyncChangesEventArgs)
			{
				SPEditorPartChoiceProperty speditorPartChoiceProperty = (SPEditorPartChoiceProperty)psp;
				int num = -1;
				string value = this.Properties[psp.Name].Value;
				if (value != null && speditorPartChoiceProperty.SPEditorPartChoicePropertyItems != null)
				{
					string text = value.ToString();
					for (int i = 0; i < speditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length; i++)
					{
						if (string.Compare(text, speditorPartChoiceProperty.SPEditorPartChoicePropertyItems[i].Value, StringComparison.Ordinal) == 0)
						{
							num = i;
							break;
						}
					}
				}
				syncData.Value = num;
			}
			else if (syncData is SPEditorPartNumericPropertySyncChangesEventArgs)
			{
				syncData.Value = int.Parse(this.Properties[psp.Name].Value, CultureInfo.InvariantCulture);
			}
			else if (syncData is SPEditorPartBoolPropertySyncChangesEventArgs)
			{
				syncData.Value = bool.Parse(this.Properties[psp.Name].Value);
			}
			else
			{
				syncData.Value = this.Properties[psp.Name].Value;
			}
			syncData.Enabled = true;
		}

		// Token: 0x0601C3CF RID: 115663 RVA: 0x0099FA44 File Offset: 0x0099DC44
		private bool ToolPane_OnApply(SPEditorPartProperty partProperty, SPEditorPartPropertyApplyChangesEventArgs eventArgs)
		{
			if (partProperty is SPEditorPartChoiceProperty)
			{
				int num = (int)eventArgs.Value;
				SPEditorPartChoiceProperty speditorPartChoiceProperty = (SPEditorPartChoiceProperty)partProperty;
				if (0 <= num && num < speditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length)
				{
					string value = speditorPartChoiceProperty.SPEditorPartChoicePropertyItems[num].Value;
					this.Properties[partProperty.Name].Value = value;
				}
			}
			else if (partProperty is SPEditorPartBoolProperty)
			{
				string text = eventArgs.Value.ToString().ToLower(CultureInfo.InvariantCulture);
				this.Properties[partProperty.Name].Value = text;
			}
			else
			{
				this.Properties[partProperty.Name].Value = eventArgs.Value.ToString();
			}
			return true;
		}

		// Token: 0x0601C3D0 RID: 115664 RVA: 0x0099FB00 File Offset: 0x0099DD00
		bool ReplacementTokens.ITokenLookup.LookupToken(string token, out string value)
		{
			value = null;
			ClientWebPartProperty clientWebPartProperty;
			if (this.Properties != null && this.Properties.TryGetValue(token, out clientWebPartProperty))
			{
				value = clientWebPartProperty.Value;
				return true;
			}
			if (token != null && token == "editMode")
			{
				bool flag = false;
				SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
				if (spwebPartManager != null && spwebPartManager.InDesignMode && this == spwebPartManager.SelectedWebPart)
				{
					flag = true;
				}
				if (this.overrideEditMode)
				{
					flag = this.editModeValue;
				}
				value = (flag ? "1" : "0");
				return true;
			}
			return false;
		}

		// Token: 0x0601C3D1 RID: 115665 RVA: 0x0099FB8B File Offset: 0x0099DD8B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ITrackingPersonalizable.BeginLoad()
		{
			this.m_trackingLoadCount++;
		}

		// Token: 0x0601C3D2 RID: 115666 RVA: 0x0099FB9B File Offset: 0x0099DD9B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ITrackingPersonalizable.EndLoad()
		{
			this.m_trackingLoadCount--;
		}

		// Token: 0x0601C3D3 RID: 115667 RVA: 0x0099FBAB File Offset: 0x0099DDAB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ITrackingPersonalizable.BeginSave()
		{
			this.m_trackingSaveCount++;
		}

		// Token: 0x0601C3D4 RID: 115668 RVA: 0x0099FBBB File Offset: 0x0099DDBB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ITrackingPersonalizable.EndSave()
		{
			this.m_trackingSaveCount--;
		}

		// Token: 0x170092FC RID: 37628
		// (get) Token: 0x0601C3D5 RID: 115669 RVA: 0x0099FBCB File Offset: 0x0099DDCB
		bool ITrackingPersonalizable.TracksChanges
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x170092FD RID: 37629
		// (get) Token: 0x0601C3D6 RID: 115670 RVA: 0x0099FBCE File Offset: 0x0099DDCE
		internal Guid ComponentId
		{
			get
			{
				return ClientWebPartComponentIdGenerator.GenerateComponentId(this);
			}
		}

		// Token: 0x04017857 RID: 96343
		private Guid m_featureId;

		// Token: 0x04017858 RID: 96344
		private string m_webPartName;

		// Token: 0x04017859 RID: 96345
		private SPWeb m_web;

		// Token: 0x0401785A RID: 96346
		private SPClientWebPartElement m_clientWebPartElement;

		// Token: 0x0401785B RID: 96347
		private Exception m_htmlRenderException;

		// Token: 0x0401785C RID: 96348
		private ClientWebPartPropertyCollection m_properties;

		// Token: 0x0401785D RID: 96349
		private int m_trackingLoadCount;

		// Token: 0x0401785E RID: 96350
		private int m_trackingSaveCount;

		// Token: 0x0401785F RID: 96351
		private string m_trySetErrorString;

		// Token: 0x04017860 RID: 96352
		private SPAppIFrame m_appIFrame;

		// Token: 0x04017861 RID: 96353
		private Guid m_productWebId;

		// Token: 0x04017862 RID: 96354
		private Guid m_productId;

		// Token: 0x04017863 RID: 96355
		private Guid? m_appInstanceId;

		// Token: 0x04017864 RID: 96356
		private SPHostWebTokenContext m_hostWebTokenContext;

		// Token: 0x04017865 RID: 96357
		private bool m_renderInIFrame;

		// Token: 0x04017866 RID: 96358
		private bool overrideEditMode;

		// Token: 0x04017867 RID: 96359
		private bool editModeValue;
	}
}
