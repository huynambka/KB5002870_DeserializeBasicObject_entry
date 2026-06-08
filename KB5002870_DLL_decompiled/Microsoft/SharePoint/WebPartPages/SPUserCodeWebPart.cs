using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeWebPart : System.Web.UI.WebControls.WebParts.WebPart, IPersonalizable
{
	private const string httpContextSPUserCodePageCountKey = "SPUserCodeWebPart_PageCount";

	private const string PTCWebPartLimitDisabledPropertyName = "PTCWebPartLimitDisabled";

	private Guid m_solutionId;

	private string m_solutionHash;

	private string m_validatorHash;

	private string m_validationErrorUrl;

	private string m_validationErrorMessage;

	private Guid m_typeId;

	private WebPartTypeInfo m_webPartTypeInfo;

	private byte[] m_userData;

	private byte[] m_sharedData;

	private string[][] m_unverifiedProperties;

	private string m_assemblyFullName;

	private string m_typeFullName;

	private SPUserCodePropertyCollection m_personlProperties;

	private Dictionary<string, PersonalizationEntry> m_personalizableProperties;

	internal bool m_propertiesDirty = true;

	private bool m_executeRequestCalled;

	private string m_htmlContent;

	private bool m_syncChangesCalled;

	private bool m_applyCalled;

	private SPEditorChromeEditorPartSettings[] m_editorPartsSettings;

	private SPEditorChromeEditorPartSettings m_customPropertyEditorPartsSettings;

	private object m_persistedViewState;

	private object m_persistedControlState;

	private SPUserCodeWebPartEditorPart m_spUserCodeWebPartEditorPart;

	private bool m_subtitleIsSet;

	private string m_subtitle;

	private int m_pageCountIndex;

	private bool? m_pageLimitDisabledOnSubscription;

	private WebPartVerbCollection m_usercodeCustomVerbs;

	public Guid SolutionId
	{
		get
		{
			return m_solutionId;
		}
		set
		{
			if (!value.Equals(m_solutionId))
			{
				m_solutionId = value;
				m_solutionHash = null;
				m_validatorHash = null;
				m_validationErrorUrl = null;
				m_validationErrorMessage = null;
			}
		}
	}

	public string AssemblyFullName
	{
		get
		{
			return m_assemblyFullName;
		}
		set
		{
			if (!CompareAssemblyFullNames(value, m_assemblyFullName))
			{
				m_typeId = Guid.Empty;
				m_assemblyFullName = ((!string.IsNullOrEmpty(value)) ? SPAssemblyLoader.AssemblyNameFromString(value).ToString() : string.Empty);
			}
		}
	}

	public string TypeFullName
	{
		get
		{
			return m_typeFullName;
		}
		set
		{
			value = ((value == null) ? string.Empty : value.Trim());
			if (m_typeFullName != value)
			{
				m_typeId = Guid.Empty;
				m_typeFullName = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[RequiresDesignerPermission(false)]
	public SPUserCodePropertyCollection Properties => m_personlProperties;

	public override WebPartVerbCollection Verbs
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_usercodeCustomVerbs == null || m_usercodeCustomVerbs.Count == 0)
			{
				return base.Verbs;
			}
			return m_usercodeCustomVerbs;
		}
	}

	public override string Subtitle
	{
		get
		{
			if (!m_subtitleIsSet)
			{
				return base.Subtitle;
			}
			return m_subtitle;
		}
	}

	bool IPersonalizable.IsDirty
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	internal bool NeedsToolPane => null != m_spUserCodeWebPartEditorPart;

	internal bool EditorPartSyncChangesCalled
	{
		get
		{
			return m_syncChangesCalled;
		}
		set
		{
			m_syncChangesCalled = value;
		}
	}

	internal bool EditorPartApplyCalled
	{
		get
		{
			return m_applyCalled;
		}
		set
		{
			m_applyCalled = value;
		}
	}

	internal string HtmlContent
	{
		get
		{
			return m_htmlContent;
		}
		set
		{
			m_htmlContent = value;
		}
	}

	internal SPEditorChromeEditorPartSettings[] EditorPartsSettings
	{
		get
		{
			return m_editorPartsSettings;
		}
		set
		{
			m_editorPartsSettings = value;
		}
	}

	internal SPEditorChromeEditorPartSettings CustomPropertyEditorPartsSettings
	{
		get
		{
			return m_customPropertyEditorPartsSettings;
		}
		set
		{
			m_customPropertyEditorPartsSettings = value;
		}
	}

	internal object PersistedViewState
	{
		get
		{
			return m_persistedViewState;
		}
		set
		{
			m_persistedViewState = value;
		}
	}

	internal object PersistedControlState
	{
		get
		{
			return m_persistedControlState;
		}
		set
		{
			m_persistedControlState = value;
		}
	}

	internal WebPartVerbCollection CustomVerbCollection
	{
		get
		{
			return m_usercodeCustomVerbs;
		}
		set
		{
			m_usercodeCustomVerbs = value;
		}
	}

	private byte[] UserData
	{
		get
		{
			EnsurePersistedBlobsMatchPropertiesCollection();
			return m_userData;
		}
	}

	private byte[] SharedData
	{
		get
		{
			EnsurePersistedBlobsMatchPropertiesCollection();
			return m_sharedData;
		}
	}

	private string[][] UnverifiedProperties
	{
		get
		{
			EnsurePersistedBlobsMatchPropertiesCollection();
			return m_unverifiedProperties;
		}
	}

	internal bool IsInDesignMode => base.DesignMode;

	internal SPUserCodeWebPartEditorPart SPUserCodeWebPartEditorPart => m_spUserCodeWebPartEditorPart;

	private bool IsPageStatic => null == base.Zone;

	private int PageCountIndex
	{
		get
		{
			return m_pageCountIndex;
		}
		set
		{
			m_pageCountIndex = value;
		}
	}

	public SPUserCodeWebPart()
	{
		m_personlProperties = new SPUserCodePropertyCollection();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		SetPageCountIndex();
		if (Page != null)
		{
			if (!base.DesignMode)
			{
				Page.RegisterRequiresControlState(this);
			}
			Page.LoadComplete += OnPageLoadComplete;
		}
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		base.LoadViewState(savedState);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveControlState()
	{
		return m_persistedControlState;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadControlState(object state)
	{
		m_persistedControlState = state;
	}

	internal static void PlaceholderEventHandler(object sender, WebPartEventArgs e)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!base.DesignMode)
		{
			ExecuteRequest(async: false);
		}
		base.OnPreRender(e);
		if (m_persistedViewState != null)
		{
			ViewState["remoteViewState"] = m_persistedViewState;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (m_htmlContent == null && base.DesignMode)
		{
			SPUserCodeWebPartRemoteExecutionHelper.ExecuteRemoteRenderInDesigner(HttpContext.Current, GetSPWebForPTCCall(), this);
		}
		if (m_htmlContent != null)
		{
			writer.Write(m_htmlContent);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override EditorPartCollection CreateEditorParts()
	{
		List<EditorPart> list = new List<EditorPart>(1);
		m_spUserCodeWebPartEditorPart = new SPUserCodeWebPartEditorPart(this);
		m_spUserCodeWebPartEditorPart.ID = ID + "SPUserCodeEditorPart";
		list.Add(m_spUserCodeWebPartEditorPart);
		return new EditorPartCollection(list);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPersonalizable.Load(PersonalizationDictionary state)
	{
		if (state == null)
		{
			return;
		}
		Dictionary<string, PersonalizationEntry> dictionary = new Dictionary<string, PersonalizationEntry>();
		foreach (string key in state.Keys)
		{
			if (!string.IsNullOrEmpty(key))
			{
				PersonalizationEntry personalizationEntry = state[key];
				BinaryWebPartSerialization.IsSupportPTCIPersonalizableEntry(key, personalizationEntry, throwIfNotSupported: true);
				dictionary.Add(key, personalizationEntry);
			}
		}
		m_personalizableProperties = dictionary;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPersonalizable.Save(PersonalizationDictionary state)
	{
		Dictionary<string, PersonalizationEntry> personalizableProperties = m_personalizableProperties;
		if (personalizableProperties == null || state == null)
		{
			return;
		}
		foreach (string key in personalizableProperties.Keys)
		{
			state.Add(key, personalizableProperties[key]);
		}
	}

	internal static bool CompareAssemblyFullNames(string assemblyFullName1, string assemblyFullName2)
	{
		if (assemblyFullName1 != assemblyFullName2)
		{
			string strA = ((assemblyFullName1 != null) ? SPAssemblyLoader.AssemblyNameFromString(assemblyFullName1).ToString() : null);
			string strB = ((assemblyFullName2 != null) ? SPAssemblyLoader.AssemblyNameFromString(assemblyFullName2).ToString() : null);
			if (string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
		}
		return true;
	}

	internal void SetAssemblyFullName(string assemblyName)
	{
		m_assemblyFullName = assemblyName;
	}

	internal void SetTypeFullName(string typefullName)
	{
		m_typeFullName = typefullName;
	}

	internal void UpdateWebPartTypeInfo(string assemblyFullName, string typeFullName)
	{
		m_assemblyFullName = assemblyFullName;
		m_typeFullName = typeFullName;
		m_typeId = Guid.Empty;
		m_webPartTypeInfo = null;
	}

	internal WebPartTypeInfo GetWebPartTypeID()
	{
		if (Guid.Empty.Equals(m_typeId))
		{
			m_typeId = GetTypeIDForUserCodeWebPart(AssemblyFullName, TypeFullName);
			m_webPartTypeInfo = null;
		}
		if (m_webPartTypeInfo == null)
		{
			m_webPartTypeInfo = new WebPartTypeInfo(m_typeId, AssemblyFullName, TypeFullName, SolutionId, null);
		}
		return m_webPartTypeInfo;
	}

	internal static Guid GetTypeIDForUserCodeWebPart(string assemblyFullName, string typeFullName)
	{
		using MD5HashProvider md5Provider = new MD5HashProvider();
		return SafeControls.GetTypeIdUnsafe(md5Provider, typeFullName, assemblyFullName);
	}

	internal void ToolPaneApplyChanges()
	{
		m_propertiesDirty = true;
		EditorPartApplyCalled = true;
		ExecuteRequest(async: false);
	}

	internal void SetWebPartData(Guid webPartTypeId, Guid solutionId, string solutionHash, string solutionsValidatorsHash, string solutionsValidatorsErrorUrl, string solutionsValidatorsErrorMessage, byte[] allUserProperties, byte[] perUserProperties, bool propertiesDirty)
	{
		m_propertiesDirty = propertiesDirty;
		m_typeId = webPartTypeId;
		m_solutionId = solutionId;
		m_solutionHash = solutionHash;
		m_validatorHash = solutionsValidatorsHash;
		m_validationErrorUrl = solutionsValidatorsErrorUrl;
		m_validationErrorMessage = solutionsValidatorsErrorMessage;
		m_userData = perUserProperties;
		m_sharedData = allUserProperties;
		m_webPartTypeInfo = null;
	}

	internal Microsoft.SharePoint.UserCode.WebPartData GetWebPartDataForRemoteCall(out object viewState, out object controlState)
	{
		Microsoft.SharePoint.UserCode.WebPartData webPartData = new Microsoft.SharePoint.UserCode.WebPartData();
		webPartData.AllUsersProperties = SharedData;
		webPartData.PerUserProperties = UserData;
		webPartData.UnverifiedProperties = UnverifiedProperties;
		webPartData.AssemblyFullName = AssemblyFullName;
		webPartData.TypeFullName = TypeFullName;
		webPartData.ChromeState = (byte)ChromeState;
		if (base.Zone != null)
		{
			webPartData.ZoneId = base.Zone.ID;
			webPartData.ZoneIndex = base.ZoneIndex;
		}
		else
		{
			webPartData.ZoneId = null;
		}
		webPartData.IsClosed = base.IsClosed;
		webPartData.WebPartType = (byte)SPWebPartManager.GetSPWebPartType(this);
		SPWebPartManager sPWebPartManager = base.WebPartManager as SPWebPartManager;
		webPartData.IsPageStatic = IsPageStatic;
		if (sPWebPartManager != null)
		{
			webPartData.StorageKey = WSSProps.GetStorageKey(this, sPWebPartManager.AttachedProperties);
			webPartData.WebPartIdProperty = BinaryWebPartSerializer.GetWebPartControlIdToSerialize(this, sPWebPartManager);
		}
		else
		{
			if (NamingContainer != null)
			{
				_ = NamingContainer.ClientID;
				webPartData.NamingContainerUniqueID = NamingContainer.UniqueID;
				webPartData.NamingContainerID = NamingContainer.ID;
			}
			webPartData.WebPartIdProperty = ID;
		}
		webPartData.EnablePagePropertiesForWebPart = EnableViewState;
		viewState = ViewState["remoteViewState"];
		controlState = m_persistedControlState;
		return webPartData;
	}

	internal void SetSubtitle(string subtitle)
	{
		m_subtitleIsSet = true;
		m_subtitle = subtitle;
	}

	private void ExecuteRequest(bool async)
	{
		if (m_executeRequestCalled)
		{
			return;
		}
		SPWeb sPWebForPTCCall = GetSPWebForPTCCall();
		if (!m_executeRequestCalled && sPWebForPTCCall != null)
		{
			SPWebPartManager manager = base.WebPartManager as SPWebPartManager;
			m_executeRequestCalled = true;
			if (IsSandboxRequestAllowed(sPWebForPTCCall, out var errorMessage))
			{
				SPUserCodeWebPartRemoteExecutionHelper.ExecuteRequestInSandBox(Context, sPWebForPTCCall, manager, this);
			}
			else
			{
				HtmlContent = SPEncode.HtmlEncode(errorMessage);
			}
		}
	}

	private void EnsurePersistedBlobsMatchPropertiesCollection()
	{
		if (!m_propertiesDirty)
		{
			return;
		}
		SPWebPartManager sPWebPartManager = base.WebPartManager as SPWebPartManager;
		SerializationMode mode = SerializationMode.UserAndShared;
		if (sPWebPartManager != null || base.DesignMode || IsPageStatic)
		{
			BinaryWebPartSerializerFlag binaryWebPartSerializerFlags = ((sPWebPartManager == null) ? (BinaryWebPartSerializerFlag.PropertyMaskAll | BinaryWebPartSerializerFlag.AllowNullWebPartManager) : BinaryWebPartSerializerFlag.PropertyMaskAll);
			BinaryWebPartSerializer binaryWebPartSerializer = new SPUserCodeWebPartSerializer(sPWebPartManager, this, enforcePropertiesValidated: false);
			IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = binaryWebPartSerializer.Serialize(mode, binaryWebPartSerializerFlags, new PTCSerializationBinder());
			m_sharedData = binaryWebPartDatabaseSerializedData.GetSharedData();
			m_userData = binaryWebPartDatabaseSerializedData.GetUserData();
			m_unverifiedProperties = binaryWebPartSerializer.UnverifiedProperties;
			if (this is ITrackingPersonalizable trackingPersonalizable)
			{
				trackingPersonalizable.EndSave();
			}
			m_propertiesDirty = false;
		}
	}

	internal void EnsurePropertiesValidForDatabasePersistence(SPWebPartManager manager)
	{
		if (Properties.HasUnVerifiedProperties)
		{
			SPWeb web = manager.Web;
			SPUserCodeWebPartRemoteExecutionHelper.ExecuteSerializeWebPartProperties(Context, web, manager, this);
		}
	}

	internal void GetSolutionInfoHashInfo(SPSite site, out string solutionHash, out string validatorHash, out string validationErrorUrl, out string validationErrorMessage)
	{
		double resourceValue = 0.0;
		bool resourceQuotaExceeded = true;
		GetSolutionInfoHashInfo(site, out solutionHash, out validatorHash, out validationErrorUrl, out validationErrorMessage, out resourceValue, out resourceQuotaExceeded);
	}

	internal void GetSolutionInfoHashInfo(SPSite site, out string solutionHash, out string validatorHash, out string validationErrorUrl, out string validationErrorMessage, out double resourceValue, out bool resourceQuotaExceeded)
	{
		resourceValue = 0.0;
		resourceQuotaExceeded = true;
		if (string.IsNullOrEmpty(m_validatorHash) || string.IsNullOrEmpty(m_solutionHash))
		{
			SPUserCodeSolutionPackage.GetSolutionInfo(site, null, m_solutionId, SPSolutionLevel.Active, out m_solutionHash, out m_validatorHash, out m_validationErrorUrl, out m_validationErrorMessage, out resourceValue, out resourceQuotaExceeded);
		}
		solutionHash = m_solutionHash;
		validatorHash = m_validatorHash;
		validationErrorUrl = m_validationErrorUrl;
		validationErrorMessage = m_validationErrorMessage;
	}

	private void OnPageLoadComplete(object sender, EventArgs e)
	{
		ExecuteRequest(async: true);
	}

	private SPWeb GetSPWebForPTCCall()
	{
		SPWeb result = null;
		if (base.DesignMode)
		{
			result = SPControl.GetContextWeb(HttpContext.Current);
		}
		else if (base.WebPartManager is SPWebPartManager sPWebPartManager)
		{
			result = sPWebPartManager.Web;
		}
		else if (IsPageStatic && Context != null)
		{
			result = SPControl.GetContextWeb(HttpContext.Current);
		}
		return result;
	}

	private int GetPageCountTotal(IDictionary items)
	{
		int result = 0;
		int? num = items["SPUserCodeWebPart_PageCount"] as int?;
		if (num.HasValue)
		{
			result = num.Value;
		}
		return result;
	}

	private void SetPageCountIndex()
	{
		if (0 >= PageCountIndex && Page != null && Page.Items != null)
		{
			int pageCountTotal = GetPageCountTotal(Page.Items);
			pageCountTotal++;
			Page.Items["SPUserCodeWebPart_PageCount"] = pageCountTotal;
			PageCountIndex = pageCountTotal;
		}
	}

	private bool IsSandboxRequestAllowed(SPWeb web, out string errorMessage)
	{
		errorMessage = null;
		if (Page == null || Page.Items == null || base.DesignMode || Utility.IsLayoutsRequest())
		{
			return true;
		}
		IDictionary items = Page.Items;
		if (PageCountIndex > 0)
		{
			SPSiteSubscription sPSiteSubscription = null;
			Guid guid = Guid.Empty;
			if (web != null && web.Site != null && web.Site.SiteSubscription != null)
			{
				sPSiteSubscription = web.Site.SiteSubscription;
				guid = sPSiteSubscription.Id;
			}
			int pageCountTotal = GetPageCountTotal(items);
			if (PageCountIndex == pageCountTotal)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "The total number of UserCodeWebParts on the page is {0}. SiteSubscriptionId={1}.", new object[2] { pageCountTotal, guid });
				ULS.SendTraceTag(7345173u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, output);
			}
			int num = Utility.ConfigSettings.MaxUserCodeParts;
			if (5 != num && SPGlobal.IsSPO)
			{
				num = 5;
				ULS.SendTraceTag(16856706u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set SPO maxUserCodeWebParts value to {0}.", new object[1] { num }));
			}
			if (num >= 0 && PageCountIndex > num)
			{
				if (!m_pageLimitDisabledOnSubscription.HasValue)
				{
					m_pageLimitDisabledOnSubscription = sPSiteSubscription != null && GetSiteSubscriptionPropertyBool(sPSiteSubscription, "PTCWebPartLimitDisabled");
				}
				if (!m_pageLimitDisabledOnSubscription.Value)
				{
					string output2 = string.Format(CultureInfo.InvariantCulture, "IsSandboxRequestAllowed is false. The UserCodeWebPart is at index {0} which is over the maximum of {1}. SiteSubscriptionId={2}.", new object[3] { PageCountIndex, num, guid });
					ULS.SendTraceTag(7345174u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, output2);
					errorMessage = WebPartPageResource.GetString("TooManyUserCodeWebParts");
					return false;
				}
				string output3 = string.Format(CultureInfo.InvariantCulture, "PTCWebPartLimit is disabled so allowing UserCodeWebPart at index {0} even though over the maximum of {1}. SiteSubscriptionId={2}.", new object[3] { PageCountIndex, num, guid });
				ULS.SendTraceTag(8717255u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, output3);
			}
		}
		else
		{
			ULS.SendTraceTag(7345176u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The count of the UserCodeWebPart on the page was not set.");
		}
		return true;
	}

	private static bool GetSiteSubscriptionPropertyBool(SPSiteSubscription siteSubscription, string propertyName)
	{
		bool value = false;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
		if (!settings.TryGetProperty(propertyName, out value))
		{
			value = false;
		}
		return value;
	}
}
