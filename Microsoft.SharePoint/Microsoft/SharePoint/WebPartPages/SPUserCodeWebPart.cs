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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F39 RID: 12089
	[ParseChildren(true)]
	[PersistChildren(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPUserCodeWebPart : WebPart, IPersonalizable
	{
		// Token: 0x0601D4F9 RID: 120057 RVA: 0x00A0C3D6 File Offset: 0x00A0A5D6
		public SPUserCodeWebPart()
		{
			this.m_personlProperties = new SPUserCodePropertyCollection();
		}

		// Token: 0x1700974C RID: 38732
		// (get) Token: 0x0601D4FA RID: 120058 RVA: 0x00A0C3F0 File Offset: 0x00A0A5F0
		// (set) Token: 0x0601D4FB RID: 120059 RVA: 0x00A0C3F8 File Offset: 0x00A0A5F8
		public Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
			set
			{
				if (!value.Equals(this.m_solutionId))
				{
					this.m_solutionId = value;
					this.m_solutionHash = null;
					this.m_validatorHash = null;
					this.m_validationErrorUrl = null;
					this.m_validationErrorMessage = null;
				}
			}
		}

		// Token: 0x1700974D RID: 38733
		// (get) Token: 0x0601D4FC RID: 120060 RVA: 0x00A0C42C File Offset: 0x00A0A62C
		// (set) Token: 0x0601D4FD RID: 120061 RVA: 0x00A0C434 File Offset: 0x00A0A634
		public string AssemblyFullName
		{
			get
			{
				return this.m_assemblyFullName;
			}
			set
			{
				if (!SPUserCodeWebPart.CompareAssemblyFullNames(value, this.m_assemblyFullName))
				{
					this.m_typeId = Guid.Empty;
					this.m_assemblyFullName = ((!string.IsNullOrEmpty(value)) ? SPAssemblyLoader.AssemblyNameFromString(value).ToString() : string.Empty);
				}
			}
		}

		// Token: 0x1700974E RID: 38734
		// (get) Token: 0x0601D4FE RID: 120062 RVA: 0x00A0C46F File Offset: 0x00A0A66F
		// (set) Token: 0x0601D4FF RID: 120063 RVA: 0x00A0C477 File Offset: 0x00A0A677
		public string TypeFullName
		{
			get
			{
				return this.m_typeFullName;
			}
			set
			{
				if (value != null)
				{
					value = value.Trim();
				}
				else
				{
					value = string.Empty;
				}
				if (this.m_typeFullName != value)
				{
					this.m_typeId = Guid.Empty;
					this.m_typeFullName = value;
				}
			}
		}

		// Token: 0x1700974F RID: 38735
		// (get) Token: 0x0601D500 RID: 120064 RVA: 0x00A0C4AD File Offset: 0x00A0A6AD
		[RequiresDesignerPermission(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public SPUserCodePropertyCollection Properties
		{
			get
			{
				return this.m_personlProperties;
			}
		}

		// Token: 0x17009750 RID: 38736
		// (get) Token: 0x0601D501 RID: 120065 RVA: 0x00A0C4B5 File Offset: 0x00A0A6B5
		public override WebPartVerbCollection Verbs
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_usercodeCustomVerbs == null || this.m_usercodeCustomVerbs.Count == 0)
				{
					return base.Verbs;
				}
				return this.m_usercodeCustomVerbs;
			}
		}

		// Token: 0x17009751 RID: 38737
		// (get) Token: 0x0601D502 RID: 120066 RVA: 0x00A0C4D9 File Offset: 0x00A0A6D9
		public override string Subtitle
		{
			get
			{
				if (!this.m_subtitleIsSet)
				{
					return base.Subtitle;
				}
				return this.m_subtitle;
			}
		}

		// Token: 0x0601D503 RID: 120067 RVA: 0x00A0C4F0 File Offset: 0x00A0A6F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.SetPageCountIndex();
			if (this.Page != null)
			{
				if (!base.DesignMode)
				{
					this.Page.RegisterRequiresControlState(this);
				}
				this.Page.LoadComplete += this.OnPageLoadComplete;
			}
			base.OnInit(e);
		}

		// Token: 0x0601D504 RID: 120068 RVA: 0x00A0C53D File Offset: 0x00A0A73D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x0601D505 RID: 120069 RVA: 0x00A0C546 File Offset: 0x00A0A746
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadViewState(object savedState)
		{
			base.LoadViewState(savedState);
		}

		// Token: 0x0601D506 RID: 120070 RVA: 0x00A0C54F File Offset: 0x00A0A74F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveControlState()
		{
			return this.m_persistedControlState;
		}

		// Token: 0x0601D507 RID: 120071 RVA: 0x00A0C557 File Offset: 0x00A0A757
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadControlState(object state)
		{
			this.m_persistedControlState = state;
		}

		// Token: 0x0601D508 RID: 120072 RVA: 0x00A0C560 File Offset: 0x00A0A760
		internal static void PlaceholderEventHandler(object sender, WebPartEventArgs e)
		{
		}

		// Token: 0x0601D509 RID: 120073 RVA: 0x00A0C562 File Offset: 0x00A0A762
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!base.DesignMode)
			{
				this.ExecuteRequest(false);
			}
			base.OnPreRender(e);
			if (this.m_persistedViewState != null)
			{
				this.ViewState["remoteViewState"] = this.m_persistedViewState;
			}
		}

		// Token: 0x0601D50A RID: 120074 RVA: 0x00A0C598 File Offset: 0x00A0A798
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.m_htmlContent == null && base.DesignMode)
			{
				SPUserCodeWebPartRemoteExecutionHelper.ExecuteRemoteRenderInDesigner(HttpContext.Current, this.GetSPWebForPTCCall(), this);
			}
			if (this.m_htmlContent != null)
			{
				writer.Write(this.m_htmlContent);
			}
		}

		// Token: 0x0601D50B RID: 120075 RVA: 0x00A0C5D0 File Offset: 0x00A0A7D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override EditorPartCollection CreateEditorParts()
		{
			List<EditorPart> list = new List<EditorPart>(1);
			this.m_spUserCodeWebPartEditorPart = new SPUserCodeWebPartEditorPart(this);
			this.m_spUserCodeWebPartEditorPart.ID = this.ID + "SPUserCodeEditorPart";
			list.Add(this.m_spUserCodeWebPartEditorPart);
			return new EditorPartCollection(list);
		}

		// Token: 0x17009752 RID: 38738
		// (get) Token: 0x0601D50C RID: 120076 RVA: 0x00A0C61D File Offset: 0x00A0A81D
		bool IPersonalizable.IsDirty
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x0601D50D RID: 120077 RVA: 0x00A0C620 File Offset: 0x00A0A820
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPersonalizable.Load(PersonalizationDictionary state)
		{
			if (state != null)
			{
				Dictionary<string, PersonalizationEntry> dictionary = new Dictionary<string, PersonalizationEntry>();
				foreach (object obj in state.Keys)
				{
					string text = (string)obj;
					if (!string.IsNullOrEmpty(text))
					{
						PersonalizationEntry personalizationEntry = state[text];
						BinaryWebPartSerialization.IsSupportPTCIPersonalizableEntry(text, personalizationEntry, true);
						dictionary.Add(text, personalizationEntry);
					}
				}
				this.m_personalizableProperties = dictionary;
			}
		}

		// Token: 0x0601D50E RID: 120078 RVA: 0x00A0C6A8 File Offset: 0x00A0A8A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPersonalizable.Save(PersonalizationDictionary state)
		{
			Dictionary<string, PersonalizationEntry> personalizableProperties = this.m_personalizableProperties;
			if (personalizableProperties != null && state != null)
			{
				foreach (string text in personalizableProperties.Keys)
				{
					state.Add(text, personalizableProperties[text]);
				}
			}
		}

		// Token: 0x17009753 RID: 38739
		// (get) Token: 0x0601D50F RID: 120079 RVA: 0x00A0C710 File Offset: 0x00A0A910
		internal bool NeedsToolPane
		{
			get
			{
				return null != this.m_spUserCodeWebPartEditorPart;
			}
		}

		// Token: 0x17009754 RID: 38740
		// (get) Token: 0x0601D510 RID: 120080 RVA: 0x00A0C71E File Offset: 0x00A0A91E
		// (set) Token: 0x0601D511 RID: 120081 RVA: 0x00A0C726 File Offset: 0x00A0A926
		internal bool EditorPartSyncChangesCalled
		{
			get
			{
				return this.m_syncChangesCalled;
			}
			set
			{
				this.m_syncChangesCalled = value;
			}
		}

		// Token: 0x17009755 RID: 38741
		// (get) Token: 0x0601D512 RID: 120082 RVA: 0x00A0C72F File Offset: 0x00A0A92F
		// (set) Token: 0x0601D513 RID: 120083 RVA: 0x00A0C737 File Offset: 0x00A0A937
		internal bool EditorPartApplyCalled
		{
			get
			{
				return this.m_applyCalled;
			}
			set
			{
				this.m_applyCalled = value;
			}
		}

		// Token: 0x17009756 RID: 38742
		// (get) Token: 0x0601D514 RID: 120084 RVA: 0x00A0C740 File Offset: 0x00A0A940
		// (set) Token: 0x0601D515 RID: 120085 RVA: 0x00A0C748 File Offset: 0x00A0A948
		internal string HtmlContent
		{
			get
			{
				return this.m_htmlContent;
			}
			set
			{
				this.m_htmlContent = value;
			}
		}

		// Token: 0x17009757 RID: 38743
		// (get) Token: 0x0601D516 RID: 120086 RVA: 0x00A0C751 File Offset: 0x00A0A951
		// (set) Token: 0x0601D517 RID: 120087 RVA: 0x00A0C759 File Offset: 0x00A0A959
		internal SPEditorChromeEditorPartSettings[] EditorPartsSettings
		{
			get
			{
				return this.m_editorPartsSettings;
			}
			set
			{
				this.m_editorPartsSettings = value;
			}
		}

		// Token: 0x17009758 RID: 38744
		// (get) Token: 0x0601D518 RID: 120088 RVA: 0x00A0C762 File Offset: 0x00A0A962
		// (set) Token: 0x0601D519 RID: 120089 RVA: 0x00A0C76A File Offset: 0x00A0A96A
		internal SPEditorChromeEditorPartSettings CustomPropertyEditorPartsSettings
		{
			get
			{
				return this.m_customPropertyEditorPartsSettings;
			}
			set
			{
				this.m_customPropertyEditorPartsSettings = value;
			}
		}

		// Token: 0x17009759 RID: 38745
		// (get) Token: 0x0601D51A RID: 120090 RVA: 0x00A0C773 File Offset: 0x00A0A973
		// (set) Token: 0x0601D51B RID: 120091 RVA: 0x00A0C77B File Offset: 0x00A0A97B
		internal object PersistedViewState
		{
			get
			{
				return this.m_persistedViewState;
			}
			set
			{
				this.m_persistedViewState = value;
			}
		}

		// Token: 0x1700975A RID: 38746
		// (get) Token: 0x0601D51C RID: 120092 RVA: 0x00A0C784 File Offset: 0x00A0A984
		// (set) Token: 0x0601D51D RID: 120093 RVA: 0x00A0C78C File Offset: 0x00A0A98C
		internal object PersistedControlState
		{
			get
			{
				return this.m_persistedControlState;
			}
			set
			{
				this.m_persistedControlState = value;
			}
		}

		// Token: 0x1700975B RID: 38747
		// (get) Token: 0x0601D51E RID: 120094 RVA: 0x00A0C795 File Offset: 0x00A0A995
		// (set) Token: 0x0601D51F RID: 120095 RVA: 0x00A0C79D File Offset: 0x00A0A99D
		internal WebPartVerbCollection CustomVerbCollection
		{
			get
			{
				return this.m_usercodeCustomVerbs;
			}
			set
			{
				this.m_usercodeCustomVerbs = value;
			}
		}

		// Token: 0x1700975C RID: 38748
		// (get) Token: 0x0601D520 RID: 120096 RVA: 0x00A0C7A6 File Offset: 0x00A0A9A6
		private byte[] UserData
		{
			get
			{
				this.EnsurePersistedBlobsMatchPropertiesCollection();
				return this.m_userData;
			}
		}

		// Token: 0x1700975D RID: 38749
		// (get) Token: 0x0601D521 RID: 120097 RVA: 0x00A0C7B4 File Offset: 0x00A0A9B4
		private byte[] SharedData
		{
			get
			{
				this.EnsurePersistedBlobsMatchPropertiesCollection();
				return this.m_sharedData;
			}
		}

		// Token: 0x1700975E RID: 38750
		// (get) Token: 0x0601D522 RID: 120098 RVA: 0x00A0C7C2 File Offset: 0x00A0A9C2
		private string[][] UnverifiedProperties
		{
			get
			{
				this.EnsurePersistedBlobsMatchPropertiesCollection();
				return this.m_unverifiedProperties;
			}
		}

		// Token: 0x1700975F RID: 38751
		// (get) Token: 0x0601D523 RID: 120099 RVA: 0x00A0C7D0 File Offset: 0x00A0A9D0
		internal bool IsInDesignMode
		{
			get
			{
				return base.DesignMode;
			}
		}

		// Token: 0x17009760 RID: 38752
		// (get) Token: 0x0601D524 RID: 120100 RVA: 0x00A0C7D8 File Offset: 0x00A0A9D8
		internal SPUserCodeWebPartEditorPart SPUserCodeWebPartEditorPart
		{
			get
			{
				return this.m_spUserCodeWebPartEditorPart;
			}
		}

		// Token: 0x0601D525 RID: 120101 RVA: 0x00A0C7E0 File Offset: 0x00A0A9E0
		internal static bool CompareAssemblyFullNames(string assemblyFullName1, string assemblyFullName2)
		{
			if (assemblyFullName1 != assemblyFullName2)
			{
				string text = ((assemblyFullName1 != null) ? SPAssemblyLoader.AssemblyNameFromString(assemblyFullName1).ToString() : null);
				string text2 = ((assemblyFullName2 != null) ? SPAssemblyLoader.AssemblyNameFromString(assemblyFullName2).ToString() : null);
				if (string.Compare(text, text2, StringComparison.OrdinalIgnoreCase) != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0601D526 RID: 120102 RVA: 0x00A0C827 File Offset: 0x00A0AA27
		internal void SetAssemblyFullName(string assemblyName)
		{
			this.m_assemblyFullName = assemblyName;
		}

		// Token: 0x0601D527 RID: 120103 RVA: 0x00A0C830 File Offset: 0x00A0AA30
		internal void SetTypeFullName(string typefullName)
		{
			this.m_typeFullName = typefullName;
		}

		// Token: 0x0601D528 RID: 120104 RVA: 0x00A0C839 File Offset: 0x00A0AA39
		internal void UpdateWebPartTypeInfo(string assemblyFullName, string typeFullName)
		{
			this.m_assemblyFullName = assemblyFullName;
			this.m_typeFullName = typeFullName;
			this.m_typeId = Guid.Empty;
			this.m_webPartTypeInfo = null;
		}

		// Token: 0x0601D529 RID: 120105 RVA: 0x00A0C85C File Offset: 0x00A0AA5C
		internal WebPartTypeInfo GetWebPartTypeID()
		{
			if (Guid.Empty.Equals(this.m_typeId))
			{
				this.m_typeId = SPUserCodeWebPart.GetTypeIDForUserCodeWebPart(this.AssemblyFullName, this.TypeFullName);
				this.m_webPartTypeInfo = null;
			}
			if (this.m_webPartTypeInfo == null)
			{
				this.m_webPartTypeInfo = new WebPartTypeInfo(this.m_typeId, this.AssemblyFullName, this.TypeFullName, this.SolutionId, null);
			}
			return this.m_webPartTypeInfo;
		}

		// Token: 0x0601D52A RID: 120106 RVA: 0x00A0C8D8 File Offset: 0x00A0AAD8
		internal static Guid GetTypeIDForUserCodeWebPart(string assemblyFullName, string typeFullName)
		{
			Guid typeIdUnsafe;
			using (MD5HashProvider md5HashProvider = new MD5HashProvider())
			{
				typeIdUnsafe = SafeControls.GetTypeIdUnsafe(md5HashProvider, typeFullName, assemblyFullName);
			}
			return typeIdUnsafe;
		}

		// Token: 0x0601D52B RID: 120107 RVA: 0x00A0C914 File Offset: 0x00A0AB14
		internal void ToolPaneApplyChanges()
		{
			this.m_propertiesDirty = true;
			this.EditorPartApplyCalled = true;
			this.ExecuteRequest(false);
		}

		// Token: 0x0601D52C RID: 120108 RVA: 0x00A0C92C File Offset: 0x00A0AB2C
		internal void SetWebPartData(Guid webPartTypeId, Guid solutionId, string solutionHash, string solutionsValidatorsHash, string solutionsValidatorsErrorUrl, string solutionsValidatorsErrorMessage, byte[] allUserProperties, byte[] perUserProperties, bool propertiesDirty)
		{
			this.m_propertiesDirty = propertiesDirty;
			this.m_typeId = webPartTypeId;
			this.m_solutionId = solutionId;
			this.m_solutionHash = solutionHash;
			this.m_validatorHash = solutionsValidatorsHash;
			this.m_validationErrorUrl = solutionsValidatorsErrorUrl;
			this.m_validationErrorMessage = solutionsValidatorsErrorMessage;
			this.m_userData = perUserProperties;
			this.m_sharedData = allUserProperties;
			this.m_webPartTypeInfo = null;
		}

		// Token: 0x0601D52D RID: 120109 RVA: 0x00A0C988 File Offset: 0x00A0AB88
		internal WebPartData GetWebPartDataForRemoteCall(out object viewState, out object controlState)
		{
			WebPartData webPartData = new WebPartData();
			webPartData.AllUsersProperties = this.SharedData;
			webPartData.PerUserProperties = this.UserData;
			webPartData.UnverifiedProperties = this.UnverifiedProperties;
			webPartData.AssemblyFullName = this.AssemblyFullName;
			webPartData.TypeFullName = this.TypeFullName;
			webPartData.ChromeState = (byte)this.ChromeState;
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
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			webPartData.IsPageStatic = this.IsPageStatic;
			if (spwebPartManager != null)
			{
				webPartData.StorageKey = WSSProps.GetStorageKey(this, spwebPartManager.AttachedProperties);
				webPartData.WebPartIdProperty = BinaryWebPartSerializer.GetWebPartControlIdToSerialize(this, spwebPartManager);
			}
			else
			{
				if (this.NamingContainer != null)
				{
					string clientID = this.NamingContainer.ClientID;
					webPartData.NamingContainerUniqueID = this.NamingContainer.UniqueID;
					webPartData.NamingContainerID = this.NamingContainer.ID;
				}
				webPartData.WebPartIdProperty = this.ID;
			}
			webPartData.EnablePagePropertiesForWebPart = this.EnableViewState;
			viewState = this.ViewState["remoteViewState"];
			controlState = this.m_persistedControlState;
			return webPartData;
		}

		// Token: 0x0601D52E RID: 120110 RVA: 0x00A0CAD0 File Offset: 0x00A0ACD0
		internal void SetSubtitle(string subtitle)
		{
			this.m_subtitleIsSet = true;
			this.m_subtitle = subtitle;
		}

		// Token: 0x0601D52F RID: 120111 RVA: 0x00A0CAE0 File Offset: 0x00A0ACE0
		private void ExecuteRequest(bool async)
		{
			if (this.m_executeRequestCalled)
			{
				return;
			}
			SPWeb spwebForPTCCall = this.GetSPWebForPTCCall();
			if (!this.m_executeRequestCalled && spwebForPTCCall != null)
			{
				SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
				this.m_executeRequestCalled = true;
				string text;
				if (this.IsSandboxRequestAllowed(spwebForPTCCall, out text))
				{
					SPUserCodeWebPartRemoteExecutionHelper.ExecuteRequestInSandBox(this.Context, spwebForPTCCall, spwebPartManager, this);
					return;
				}
				this.HtmlContent = SPEncode.HtmlEncode(text);
			}
		}

		// Token: 0x0601D530 RID: 120112 RVA: 0x00A0CB44 File Offset: 0x00A0AD44
		private void EnsurePersistedBlobsMatchPropertiesCollection()
		{
			if (this.m_propertiesDirty)
			{
				SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
				SerializationMode serializationMode = SerializationMode.UserAndShared;
				if (spwebPartManager != null || base.DesignMode || this.IsPageStatic)
				{
					BinaryWebPartSerializerFlag binaryWebPartSerializerFlag = ((spwebPartManager == null) ? (BinaryWebPartSerializerFlag.AllowNullWebPartManager | BinaryWebPartSerializerFlag.PropertyMaskPersonalized | BinaryWebPartSerializerFlag.PropertyMaskNonPersonalized | BinaryWebPartSerializerFlag.PropertyMaskIPersonalizable | BinaryWebPartSerializerFlag.PropertyMaskAttachedProperty) : BinaryWebPartSerializerFlag.PropertyMaskAll);
					BinaryWebPartSerializer binaryWebPartSerializer = new SPUserCodeWebPartSerializer(spwebPartManager, this, false);
					IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = binaryWebPartSerializer.Serialize(serializationMode, binaryWebPartSerializerFlag, new PTCSerializationBinder());
					this.m_sharedData = binaryWebPartDatabaseSerializedData.GetSharedData();
					this.m_userData = binaryWebPartDatabaseSerializedData.GetUserData();
					this.m_unverifiedProperties = binaryWebPartSerializer.UnverifiedProperties;
					ITrackingPersonalizable trackingPersonalizable = this as ITrackingPersonalizable;
					if (trackingPersonalizable != null)
					{
						trackingPersonalizable.EndSave();
					}
					this.m_propertiesDirty = false;
				}
			}
		}

		// Token: 0x0601D531 RID: 120113 RVA: 0x00A0CBEC File Offset: 0x00A0ADEC
		internal void EnsurePropertiesValidForDatabasePersistence(SPWebPartManager manager)
		{
			if (this.Properties.HasUnVerifiedProperties)
			{
				SPWeb web = manager.Web;
				SPUserCodeWebPartRemoteExecutionHelper.ExecuteSerializeWebPartProperties(this.Context, web, manager, this);
			}
		}

		// Token: 0x0601D532 RID: 120114 RVA: 0x00A0CC1C File Offset: 0x00A0AE1C
		internal void GetSolutionInfoHashInfo(SPSite site, out string solutionHash, out string validatorHash, out string validationErrorUrl, out string validationErrorMessage)
		{
			double num = 0.0;
			bool flag = true;
			this.GetSolutionInfoHashInfo(site, out solutionHash, out validatorHash, out validationErrorUrl, out validationErrorMessage, out num, out flag);
		}

		// Token: 0x0601D533 RID: 120115 RVA: 0x00A0CC48 File Offset: 0x00A0AE48
		internal void GetSolutionInfoHashInfo(SPSite site, out string solutionHash, out string validatorHash, out string validationErrorUrl, out string validationErrorMessage, out double resourceValue, out bool resourceQuotaExceeded)
		{
			resourceValue = 0.0;
			resourceQuotaExceeded = true;
			if (string.IsNullOrEmpty(this.m_validatorHash) || string.IsNullOrEmpty(this.m_solutionHash))
			{
				SPUserCodeSolutionPackage.GetSolutionInfo(site, null, this.m_solutionId, SPSolutionLevel.Active, out this.m_solutionHash, out this.m_validatorHash, out this.m_validationErrorUrl, out this.m_validationErrorMessage, out resourceValue, out resourceQuotaExceeded);
			}
			solutionHash = this.m_solutionHash;
			validatorHash = this.m_validatorHash;
			validationErrorUrl = this.m_validationErrorUrl;
			validationErrorMessage = this.m_validationErrorMessage;
		}

		// Token: 0x0601D534 RID: 120116 RVA: 0x00A0CCCB File Offset: 0x00A0AECB
		private void OnPageLoadComplete(object sender, EventArgs e)
		{
			this.ExecuteRequest(true);
		}

		// Token: 0x0601D535 RID: 120117 RVA: 0x00A0CCD4 File Offset: 0x00A0AED4
		private SPWeb GetSPWebForPTCCall()
		{
			SPWeb spweb = null;
			if (base.DesignMode)
			{
				spweb = SPControl.GetContextWeb(HttpContext.Current);
			}
			else
			{
				SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
				if (spwebPartManager != null)
				{
					spweb = spwebPartManager.Web;
				}
				else if (this.IsPageStatic && this.Context != null)
				{
					spweb = SPControl.GetContextWeb(HttpContext.Current);
				}
			}
			return spweb;
		}

		// Token: 0x17009761 RID: 38753
		// (get) Token: 0x0601D536 RID: 120118 RVA: 0x00A0CD2C File Offset: 0x00A0AF2C
		private bool IsPageStatic
		{
			get
			{
				return null == base.Zone;
			}
		}

		// Token: 0x17009762 RID: 38754
		// (get) Token: 0x0601D537 RID: 120119 RVA: 0x00A0CD37 File Offset: 0x00A0AF37
		// (set) Token: 0x0601D538 RID: 120120 RVA: 0x00A0CD3F File Offset: 0x00A0AF3F
		private int PageCountIndex
		{
			get
			{
				return this.m_pageCountIndex;
			}
			set
			{
				this.m_pageCountIndex = value;
			}
		}

		// Token: 0x0601D539 RID: 120121 RVA: 0x00A0CD48 File Offset: 0x00A0AF48
		private int GetPageCountTotal(IDictionary items)
		{
			int num = 0;
			int? num2 = items["SPUserCodeWebPart_PageCount"] as int?;
			if (num2 != null)
			{
				num = num2.Value;
			}
			return num;
		}

		// Token: 0x0601D53A RID: 120122 RVA: 0x00A0CD80 File Offset: 0x00A0AF80
		private void SetPageCountIndex()
		{
			if (0 >= this.PageCountIndex && this.Page != null && this.Page.Items != null)
			{
				int num = this.GetPageCountTotal(this.Page.Items);
				num++;
				this.Page.Items["SPUserCodeWebPart_PageCount"] = num;
				this.PageCountIndex = num;
			}
		}

		// Token: 0x0601D53B RID: 120123 RVA: 0x00A0CDE4 File Offset: 0x00A0AFE4
		private bool IsSandboxRequestAllowed(SPWeb web, out string errorMessage)
		{
			errorMessage = null;
			if (this.Page == null || this.Page.Items == null || base.DesignMode || Utility.IsLayoutsRequest())
			{
				return true;
			}
			IDictionary items = this.Page.Items;
			if (this.PageCountIndex > 0)
			{
				SPSiteSubscription spsiteSubscription = null;
				Guid guid = Guid.Empty;
				if (web != null && web.Site != null && web.Site.SiteSubscription != null)
				{
					spsiteSubscription = web.Site.SiteSubscription;
					guid = spsiteSubscription.Id;
				}
				int pageCountTotal = this.GetPageCountTotal(items);
				if (this.PageCountIndex == pageCountTotal)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "The total number of UserCodeWebParts on the page is {0}. SiteSubscriptionId={1}.", new object[] { pageCountTotal, guid });
					ULS.SendTraceTag(7345173U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text);
				}
				int num = Utility.ConfigSettings.MaxUserCodeParts;
				if (5 != num && SPGlobal.IsSPO)
				{
					num = 5;
					ULS.SendTraceTag(16856706U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Set SPO maxUserCodeWebParts value to {0}.", new object[] { num }));
				}
				if (num >= 0 && this.PageCountIndex > num)
				{
					if (this.m_pageLimitDisabledOnSubscription == null)
					{
						this.m_pageLimitDisabledOnSubscription = new bool?(spsiteSubscription != null && SPUserCodeWebPart.GetSiteSubscriptionPropertyBool(spsiteSubscription, "PTCWebPartLimitDisabled"));
					}
					if (!this.m_pageLimitDisabledOnSubscription.Value)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "IsSandboxRequestAllowed is false. The UserCodeWebPart is at index {0} which is over the maximum of {1}. SiteSubscriptionId={2}.", new object[] { this.PageCountIndex, num, guid });
						ULS.SendTraceTag(7345174U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, text2);
						errorMessage = WebPartPageResource.GetString("TooManyUserCodeWebParts");
						return false;
					}
					string text3 = string.Format(CultureInfo.InvariantCulture, "PTCWebPartLimit is disabled so allowing UserCodeWebPart at index {0} even though over the maximum of {1}. SiteSubscriptionId={2}.", new object[] { this.PageCountIndex, num, guid });
					ULS.SendTraceTag(8717255U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, text3);
				}
			}
			else
			{
				ULS.SendTraceTag(7345176U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The count of the UserCodeWebPart on the page was not set.");
			}
			return true;
		}

		// Token: 0x0601D53C RID: 120124 RVA: 0x00A0D020 File Offset: 0x00A0B220
		private static bool GetSiteSubscriptionPropertyBool(SPSiteSubscription siteSubscription, string propertyName)
		{
			bool flag = false;
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (!settings.TryGetProperty(propertyName, out flag))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0401890C RID: 100620
		private const string httpContextSPUserCodePageCountKey = "SPUserCodeWebPart_PageCount";

		// Token: 0x0401890D RID: 100621
		private const string PTCWebPartLimitDisabledPropertyName = "PTCWebPartLimitDisabled";

		// Token: 0x0401890E RID: 100622
		private Guid m_solutionId;

		// Token: 0x0401890F RID: 100623
		private string m_solutionHash;

		// Token: 0x04018910 RID: 100624
		private string m_validatorHash;

		// Token: 0x04018911 RID: 100625
		private string m_validationErrorUrl;

		// Token: 0x04018912 RID: 100626
		private string m_validationErrorMessage;

		// Token: 0x04018913 RID: 100627
		private Guid m_typeId;

		// Token: 0x04018914 RID: 100628
		private WebPartTypeInfo m_webPartTypeInfo;

		// Token: 0x04018915 RID: 100629
		private byte[] m_userData;

		// Token: 0x04018916 RID: 100630
		private byte[] m_sharedData;

		// Token: 0x04018917 RID: 100631
		private string[][] m_unverifiedProperties;

		// Token: 0x04018918 RID: 100632
		private string m_assemblyFullName;

		// Token: 0x04018919 RID: 100633
		private string m_typeFullName;

		// Token: 0x0401891A RID: 100634
		private SPUserCodePropertyCollection m_personlProperties;

		// Token: 0x0401891B RID: 100635
		private Dictionary<string, PersonalizationEntry> m_personalizableProperties;

		// Token: 0x0401891C RID: 100636
		internal bool m_propertiesDirty = true;

		// Token: 0x0401891D RID: 100637
		private bool m_executeRequestCalled;

		// Token: 0x0401891E RID: 100638
		private string m_htmlContent;

		// Token: 0x0401891F RID: 100639
		private bool m_syncChangesCalled;

		// Token: 0x04018920 RID: 100640
		private bool m_applyCalled;

		// Token: 0x04018921 RID: 100641
		private SPEditorChromeEditorPartSettings[] m_editorPartsSettings;

		// Token: 0x04018922 RID: 100642
		private SPEditorChromeEditorPartSettings m_customPropertyEditorPartsSettings;

		// Token: 0x04018923 RID: 100643
		private object m_persistedViewState;

		// Token: 0x04018924 RID: 100644
		private object m_persistedControlState;

		// Token: 0x04018925 RID: 100645
		private SPUserCodeWebPartEditorPart m_spUserCodeWebPartEditorPart;

		// Token: 0x04018926 RID: 100646
		private bool m_subtitleIsSet;

		// Token: 0x04018927 RID: 100647
		private string m_subtitle;

		// Token: 0x04018928 RID: 100648
		private int m_pageCountIndex;

		// Token: 0x04018929 RID: 100649
		private bool? m_pageLimitDisabledOnSubscription;

		// Token: 0x0401892A RID: 100650
		private WebPartVerbCollection m_usercodeCustomVerbs;
	}
}
