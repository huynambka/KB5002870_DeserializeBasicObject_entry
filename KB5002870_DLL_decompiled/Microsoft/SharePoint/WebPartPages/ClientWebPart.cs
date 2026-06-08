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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ClientWebPart : System.Web.UI.WebControls.WebParts.WebPart, IWebPartToolPaneCustomProperties, ReplacementTokens.ITokenLookup, ITrackingPersonalizable, IChromeSettings
{
	private Guid m_featureId;

	private string m_webPartName;

	private SPWeb m_web;

	private SPClientWebPartElement m_clientWebPartElement;

	private Exception m_htmlRenderException;

	private ClientWebPartPropertyCollection m_properties;

	private int m_trackingLoadCount;

	private int m_trackingSaveCount;

	private string m_trySetErrorString;

	private SPAppIFrame m_appIFrame;

	private Guid m_productWebId;

	private Guid m_productId;

	private Guid? m_appInstanceId;

	private SPHostWebTokenContext m_hostWebTokenContext;

	private bool m_renderInIFrame;

	private bool overrideEditMode;

	private bool editModeValue;

	[Personalizable(PersonalizationScope.Shared)]
	public Guid FeatureId
	{
		get
		{
			return m_featureId;
		}
		set
		{
			if (!object.Equals(m_featureId, value))
			{
				m_featureId = value;
				TryToSetClientWebPartElement();
			}
		}
	}

	Unit IChromeSettings.Width
	{
		get
		{
			if (string.IsNullOrEmpty(Width.ToString()) && ClientWebPartElement != null)
			{
				return ClientWebPartElement.DefaultWidth;
			}
			return Width;
		}
	}

	Unit IChromeSettings.Height
	{
		get
		{
			if (string.IsNullOrEmpty(Height.ToString()) && ClientWebPartElement != null)
			{
				return ClientWebPartElement.DefaultHeight;
			}
			return Height;
		}
	}

	string IChromeSettings.TitleUrl
	{
		get
		{
			string text = TitleUrl;
			if (string.IsNullOrEmpty(text) && Web != null && AppInstanceId.HasValue)
			{
				SPAppInstance appInstanceById = Web.GetAppInstanceById(AppInstanceId.Value);
				if (appInstanceById != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					string keyOrValueToEncode = SPWebPartManager.ReplaceTokens(Context, Web, this, appInstanceById.LaunchUrl.OriginalString, this, minimalTokens: true, ReplacementTokensEncoding.UrlKeyValueEncode);
					stringBuilder.Append(SPUtility.GetWebLayoutsFolder(Web));
					stringBuilder.Append("appredirect.aspx?client_id=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(appInstanceById.AppPrincipalId));
					stringBuilder.Append("&redirect_uri=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode));
					text = stringBuilder.ToString();
				}
			}
			if (!string.IsNullOrEmpty(text) && m_hostWebTokenContext != null)
			{
				text = SPAppIFrame.ResolveUrl(text, m_hostWebTokenContext, null);
				if (Utility.CheckPath(text, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
				{
					ULS.SendTraceTag(2232482u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "TitleUrl for ClientWebPart {0} is unsafe. Url {1}.", ID, text);
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("FriendlyTitleUrl")));
				}
			}
			return text;
		}
	}

	internal Guid? AppInstanceId => m_appInstanceId;

	[Personalizable(PersonalizationScope.Shared)]
	public Guid ProductId
	{
		get
		{
			return m_productId;
		}
		set
		{
			if (!object.Equals(m_productId, value))
			{
				m_productId = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	public Guid ProductWebId
	{
		get
		{
			return m_productWebId;
		}
		set
		{
			if (!object.Equals(m_productWebId, value))
			{
				m_productWebId = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	public string WebPartName
	{
		get
		{
			return m_webPartName;
		}
		set
		{
			if (string.CompareOrdinal(m_webPartName, value) != 0)
			{
				m_webPartName = value;
				TryToSetClientWebPartElement();
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[RequiresDesignerPermission(false)]
	public ClientWebPartPropertyCollection Properties
	{
		get
		{
			if (m_properties == null)
			{
				m_properties = new ClientWebPartPropertyCollection(this);
			}
			return m_properties;
		}
	}

	internal SPClientWebPartElement ClientWebPartElement => m_clientWebPartElement;

	internal SPWeb Web
	{
		get
		{
			return m_web;
		}
		set
		{
			m_web = value;
			TryToSetClientWebPartElement();
		}
	}

	internal bool TrackingLoad => 0 != m_trackingLoadCount;

	internal bool TrackingSave => 0 != m_trackingSaveCount;

	bool ITrackingPersonalizable.TracksChanges
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	internal Guid ComponentId => ClientWebPartComponentIdGenerator.GenerateComponentId(this);

	private void EnsureSolutionAndRegisteredForRuntimeMetadata()
	{
		if (AppInstanceId.HasValue && Web != null)
		{
			Web.Site.AppRuntimeMetadataCollection?.RegisterAppInstanceId(AppInstanceId.Value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		try
		{
			if (m_htmlRenderException != null)
			{
				return;
			}
			base.CreateChildControls();
			TryToSetClientWebPartElement();
			if (ClientWebPartElement == null || ClientWebPartElement.SourcePageUrl == null)
			{
				return;
			}
			m_renderInIFrame = true;
			SPAppRuntimeMetadata appRuntimeMetadata = null;
			if (AppInstanceId.HasValue && Web != null)
			{
				SPAppRuntimeMetadataCollection appRuntimeMetadataCollection = Web.Site.AppRuntimeMetadataCollection;
				if (appRuntimeMetadataCollection != null)
				{
					appRuntimeMetadata = appRuntimeMetadataCollection.GetAppInstanceIdData(AppInstanceId.Value);
				}
			}
			m_hostWebTokenContext = new SPHostWebTokenContext(Web, appRuntimeMetadata);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2405979u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in CreateChildControls for ClientWebPart {0}. {1}", ID, ex.ToString());
			m_htmlRenderException = ex;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			if (m_htmlRenderException != null || !m_renderInIFrame || m_hostWebTokenContext == null)
			{
				return;
			}
			m_appIFrame = new SPAppIFrame(m_hostWebTokenContext);
			string text = SPWebPartManager.ReplaceTokens(Context, Web, this, ClientWebPartElement.SourcePageUrl, this, minimalTokens: true, ReplacementTokensEncoding.UrlKeyValueEncode);
			if (text != null)
			{
				if (Utility.CheckPath(text, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
				{
					ULS.SendTraceTag(2405980u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Src Url for the ClientWebPart {0} is unsafe. Url {1}.", ID, text);
					throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyValueIsInvalid", text, "Src", ClientWebPartElement.Name));
				}
				m_appIFrame.Src = text;
			}
			else
			{
				m_appIFrame.Src = string.Empty;
			}
			Controls.Add(m_appIFrame);
			m_appIFrame.Attributes["frameborder"] = "0";
			m_appIFrame.Width = Width.ToString();
			m_appIFrame.Height = Height.ToString();
			if (ClientWebPartElement != null)
			{
				m_appIFrame.DefaultWidth = ClientWebPartElement.DefaultWidth.ToString();
				m_appIFrame.DefaultHeight = ClientWebPartElement.DefaultHeight.ToString();
			}
			if (base.Zone is WebPartZone { WebPartChrome: SPChrome webPartChrome })
			{
				SPChromeSettings sPChromeSettings = webPartChrome.GetSPChromeSettings(this);
				if (sPChromeSettings != null)
				{
					sPChromeSettings.OverflowAuto = false;
				}
			}
			base.OnPreRender(e);
		}
		catch (Exception htmlRenderException)
		{
			ULS.SendTraceTag(2405981u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in OnPreRender for ClientWebPart {0}. {1}", ID, e.ToString());
			m_htmlRenderException = htmlRenderException;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs args)
	{
		try
		{
			if (m_htmlRenderException == null)
			{
				EnsureWeb();
				base.OnInit(args);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2405982u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in OnInit for ClientWebPart {0}. {1}", ID, ex.ToString());
			m_htmlRenderException = ex;
		}
	}

	internal void StandaloneRender(HtmlTextWriter writer)
	{
		ULS.SendTraceTag(19752847u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Rendering ClientWebPart standalone");
		EnsureChildControls();
		EventArgs e = new EventArgs();
		OnInit(e);
		OnPreRender(e);
		m_appIFrame.PrepareForStandaloneRender();
		Render(writer);
		ULS.SendTraceTag(19752848u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Rendered ClientWebPart standalone");
	}

	internal void OverrideEditMode(bool editMode)
	{
		overrideEditMode = true;
		editModeValue = editMode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (m_htmlRenderException == null && !m_renderInIFrame)
		{
			string empty = string.Empty;
			try
			{
				EnsureWeb();
				empty = GetHtmlContentForRender();
				writer.Write(empty);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2405983u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Exception occured in Render for ClientWebPart {0}. {1}", ID, ex.ToString());
				m_htmlRenderException = ex;
			}
		}
		if (m_web != null)
		{
			text = m_web.ID.ToString();
			if (m_web.Site != null && m_web.Site.SiteSubscription != null)
			{
				text2 = m_web.Site.SiteSubscription.Id.ToString();
			}
		}
		ULS.SendTraceTag(5888222u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "ClientWebPartUsage Id={0},WebPartName={1},ProductId={2},RenderInIFrame={3},AppInstanceId={4},Error={5},WebId={6},SiteSubscriptionId={7}", ID, m_webPartName, m_productId, m_renderInIFrame, m_appInstanceId, m_htmlRenderException, text, text2);
		if (m_htmlRenderException != null)
		{
			string value = ErrorWebPart.ConvertExceptionToHtmlContent(null, m_htmlRenderException, renderForEdit: false);
			writer.Write(value);
		}
		else
		{
			base.Render(writer);
		}
	}

	internal void SetPropertyFromDeserialize(string name, string value)
	{
		Properties.AddOrUpdatePropertyInternal(this, name, value);
	}

	private void TryToSetClientWebPartElement()
	{
		m_clientWebPartElement = null;
		m_trySetErrorString = null;
		if (Web != null && !object.Equals(Guid.Empty, FeatureId) && !string.IsNullOrEmpty(WebPartName))
		{
			SPFeature sPFeature = m_web.Features[FeatureId];
			if (sPFeature == null)
			{
				SPSite site = m_web.Site;
				if (site != null)
				{
					sPFeature = site.Features[FeatureId];
				}
			}
			if (sPFeature != null)
			{
				SPElementDefinitionCollection elementDefinitions = sPFeature.Definition.GetElementDefinitions(Web.Locale);
				if (elementDefinitions != null)
				{
					foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
					{
						if (item is SPClientWebPartElement sPClientWebPartElement && string.Compare(sPClientWebPartElement.Name, WebPartName, StringComparison.Ordinal) == 0)
						{
							m_clientWebPartElement = sPClientWebPartElement;
							break;
						}
					}
				}
				if (m_clientWebPartElement == null)
				{
					m_trySetErrorString = WebPartPageResource.GetString("ClientWebPart_MissingSPClientWebPartElement", WebPartName, FeatureId, WebPartName);
					ULS.SendTraceTag(2200839u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, m_trySetErrorString);
				}
				if (null != sPFeature.Definition)
				{
					SPFeatureDefinitionContext sPFeatureDefinitionContext = sPFeature.Definition.SPFeatureDefinitionContext;
					if (sPFeatureDefinitionContext is SPUserCodeFeatureDefinitionContext sPUserCodeFeatureDefinitionContext)
					{
						m_appInstanceId = sPUserCodeFeatureDefinitionContext.AppInstanceId;
						EnsureSolutionAndRegisteredForRuntimeMetadata();
					}
				}
			}
			else
			{
				m_trySetErrorString = WebPartPageResource.GetString("ClientWebPart_FeatureCannotBeFound", WebPartName, FeatureId);
				ULS.SendTraceTag(2200840u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, m_trySetErrorString);
			}
		}
		if (m_clientWebPartElement != null)
		{
			Properties.EnsurePropertiesValid();
		}
	}

	internal string GetClientWebPartElementStatusString()
	{
		string text = null;
		if (ClientWebPartElement != null)
		{
			return null;
		}
		if (object.Equals(Guid.Empty, FeatureId))
		{
			if (string.IsNullOrEmpty(WebPartName))
			{
				return WebPartPageResource.GetString("ClientWebPart_NoFeatureIdOrWebPartName");
			}
			return WebPartPageResource.GetString("ClientWebPart_NoFeatureIdButHaveName", WebPartName);
		}
		if (string.IsNullOrEmpty(WebPartName))
		{
			return WebPartPageResource.GetString("ClientWebPart_NoNameButHaveFeatureId", FeatureId);
		}
		if (Web == null)
		{
			return WebPartPageResource.GetString("ClientWebPart_WebNotSet", WebPartName, FeatureId);
		}
		if (!string.IsNullOrEmpty(m_trySetErrorString))
		{
			return m_trySetErrorString;
		}
		return WebPartPageResource.GetString("ClientWebPart_FeatureCannotBeFound", WebPartName, FeatureId);
	}

	private string GetHtmlContentForRender()
	{
		string empty = string.Empty;
		if (ClientWebPartElement == null)
		{
			throw new WebPartPageUserException(GetClientWebPartElementStatusString());
		}
		empty = ClientWebPartElement.GetHtmlContent(Web.Locale);
		return SPWebPartManager.ReplaceTokens(Context, Web, this, empty, this, minimalTokens: true, ReplacementTokensEncoding.EcmaScriptEncode);
	}

	private void EnsureWeb()
	{
		if (Web == null)
		{
			SPWeb web = null;
			if (base.WebPartManager is SPWebPartManager sPWebPartManager)
			{
				web = sPWebPartManager.Web;
			}
			else if (Context != null)
			{
				web = SPControl.GetContextWeb(Context);
			}
			Web = web;
		}
	}

	List<SPEditorPartProperty> IWebPartToolPaneCustomProperties.GetToolPaneCustomProperties(bool excludeSharedProperties)
	{
		if (ClientWebPartElement == null)
		{
			return null;
		}
		List<SPEditorPartProperty> list = new List<SPEditorPartProperty>();
		foreach (ClientWebPartProperty item in (IEnumerable<ClientWebPartProperty>)Properties)
		{
			if (item.WebBrowsable && (!excludeSharedProperties || item.Scope != PersonalizationScope.Shared))
			{
				SPEditorPartProperty sPEditorPartProperty = null;
				switch (item.PropertyType)
				{
				case SPClientWebPartElement.ClientWebPartPropertyType.String:
					sPEditorPartProperty = new SPEditorPartStringProperty(item.Name, item.WebDisplayName, item.RequiresDesignerPermission);
					break;
				case SPClientWebPartElement.ClientWebPartPropertyType.Int:
					sPEditorPartProperty = new SPEditorPartNumericProperty(item.Name, item.WebDisplayName, item.RequiresDesignerPermission, typeof(int));
					break;
				case SPClientWebPartElement.ClientWebPartPropertyType.Boolean:
					sPEditorPartProperty = new SPEditorPartBoolProperty(item.Name, item.WebDisplayName, item.RequiresDesignerPermission);
					break;
				case SPClientWebPartElement.ClientWebPartPropertyType.Enum:
				{
					List<SPEditorPartChoicePropertyItem> toolPaneChoiceItems = item.GetToolPaneChoiceItems();
					sPEditorPartProperty = new SPEditorPartChoiceProperty(item.Name, item.WebDisplayName, item.RequiresDesignerPermission, toolPaneChoiceItems.ToArray());
					break;
				}
				}
				sPEditorPartProperty.Description = item.WebDescription;
				sPEditorPartProperty.Category = item.WebCategory;
				sPEditorPartProperty.SyncChanges += ToolPane_OnSyncChanges;
				sPEditorPartProperty.ApplyChanges += ToolPane_OnApply;
				list.Add(sPEditorPartProperty);
			}
		}
		list.Sort(ComparePropertyByDisplayName);
		return list;
	}

	private static int ComparePropertyByDisplayName(SPEditorPartProperty a, SPEditorPartProperty b)
	{
		return string.Compare(a.DisplayName, b.DisplayName, ignoreCase: true, CultureInfo.CurrentUICulture);
	}

	private void ToolPane_OnSyncChanges(SPEditorPartProperty psp, SPEditorPartPropertySyncChangesEventArgs syncData)
	{
		if (syncData is SPEditorPartChoicePropertySyncChangesEventArgs)
		{
			SPEditorPartChoiceProperty sPEditorPartChoiceProperty = (SPEditorPartChoiceProperty)psp;
			int num = -1;
			string value = Properties[psp.Name].Value;
			if (value != null && sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems != null)
			{
				string strA = value.ToString();
				for (int i = 0; i < sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length; i++)
				{
					if (string.Compare(strA, sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems[i].Value, StringComparison.Ordinal) == 0)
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
			syncData.Value = int.Parse(Properties[psp.Name].Value, CultureInfo.InvariantCulture);
		}
		else if (syncData is SPEditorPartBoolPropertySyncChangesEventArgs)
		{
			syncData.Value = bool.Parse(Properties[psp.Name].Value);
		}
		else
		{
			syncData.Value = Properties[psp.Name].Value;
		}
		syncData.Enabled = true;
	}

	private bool ToolPane_OnApply(SPEditorPartProperty partProperty, SPEditorPartPropertyApplyChangesEventArgs eventArgs)
	{
		if (partProperty is SPEditorPartChoiceProperty)
		{
			int num = (int)eventArgs.Value;
			SPEditorPartChoiceProperty sPEditorPartChoiceProperty = (SPEditorPartChoiceProperty)partProperty;
			if (0 <= num && num < sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems.Length)
			{
				string value = sPEditorPartChoiceProperty.SPEditorPartChoicePropertyItems[num].Value;
				Properties[partProperty.Name].Value = value;
			}
		}
		else if (partProperty is SPEditorPartBoolProperty)
		{
			string value2 = eventArgs.Value.ToString().ToLower(CultureInfo.InvariantCulture);
			Properties[partProperty.Name].Value = value2;
		}
		else
		{
			Properties[partProperty.Name].Value = eventArgs.Value.ToString();
		}
		return true;
	}

	bool ReplacementTokens.ITokenLookup.LookupToken(string token, out string value)
	{
		value = null;
		if (Properties != null && Properties.TryGetValue(token, out var property))
		{
			value = property.Value;
			return true;
		}
		string text;
		if ((text = token) != null && text == "editMode")
		{
			bool flag = false;
			if (base.WebPartManager is SPWebPartManager { InDesignMode: not false } sPWebPartManager && this == sPWebPartManager.SelectedWebPart)
			{
				flag = true;
			}
			if (overrideEditMode)
			{
				flag = editModeValue;
			}
			value = (flag ? "1" : "0");
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ITrackingPersonalizable.BeginLoad()
	{
		m_trackingLoadCount++;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ITrackingPersonalizable.EndLoad()
	{
		m_trackingLoadCount--;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ITrackingPersonalizable.BeginSave()
	{
		m_trackingSaveCount++;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ITrackingPersonalizable.EndSave()
	{
		m_trackingSaveCount--;
	}
}
