using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001320 RID: 4896
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFormContext
	{
		// Token: 0x17003AB7 RID: 15031
		// (get) Token: 0x0600C3B4 RID: 50100 RVA: 0x004F16F6 File Offset: 0x004EF8F6
		internal SPContext ParentContext
		{
			get
			{
				return this.m_spContext;
			}
		}

		// Token: 0x17003AB8 RID: 15032
		// (get) Token: 0x0600C3B5 RID: 50101 RVA: 0x004F1700 File Offset: 0x004EF900
		internal SPForm Form
		{
			get
			{
				if (this.m_form == null)
				{
					if (this.ParentContext == null || this.ParentContext.List == null)
					{
						return this.m_form;
					}
					switch (this.FormMode)
					{
					case SPControlMode.Display:
						this.m_form = this.ParentContext.List.LightWeightForms[PAGETYPE.PAGE_DISPLAYFORM];
						break;
					case SPControlMode.Edit:
						this.m_form = this.ParentContext.List.LightWeightForms[PAGETYPE.PAGE_EDITFORM];
						break;
					case SPControlMode.New:
						this.m_form = this.ParentContext.List.LightWeightForms[PAGETYPE.PAGE_NEWFORM];
						break;
					}
				}
				return this.m_form;
			}
		}

		// Token: 0x17003AB9 RID: 15033
		// (get) Token: 0x0600C3B6 RID: 50102 RVA: 0x004F17AF File Offset: 0x004EF9AF
		private SPWebPartManager WebPartManager
		{
			get
			{
				if (this.m_wpManager == null && this.m_spContext != null && this.m_spContext.Web != null)
				{
					this.m_wpManager = this.m_spContext.Web.WebPartManager;
				}
				return this.m_wpManager;
			}
		}

		// Token: 0x17003ABA RID: 15034
		// (get) Token: 0x0600C3B7 RID: 50103 RVA: 0x004F17EA File Offset: 0x004EF9EA
		internal bool FormPageInDesignMode
		{
			get
			{
				return this.WebPartManager != null && this.WebPartManager.InDesignMode;
			}
		}

		// Token: 0x17003ABB RID: 15035
		// (get) Token: 0x0600C3B8 RID: 50104 RVA: 0x004F1804 File Offset: 0x004EFA04
		internal ListFormWebPart ListFormWP
		{
			get
			{
				if (this.m_lfwp == null)
				{
					SPWebPartManager webPartManager = this.WebPartManager;
					if (webPartManager != null)
					{
						foreach (object obj in webPartManager.WebParts)
						{
							global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
							if (webPart.GetType() == typeof(ListFormWebPart))
							{
								this.m_lfwp = webPart as ListFormWebPart;
							}
							if (this.m_lfwp != null && this.m_lfwp.ListId == this.m_spContext.ListId)
							{
								return this.m_lfwp;
							}
						}
						this.m_lfwp = null;
					}
				}
				return this.m_lfwp;
			}
		}

		// Token: 0x0600C3B9 RID: 50105 RVA: 0x004F18D4 File Offset: 0x004EFAD4
		public void SetListFormWebPart(ListFormWebPart lfwp)
		{
			if (lfwp == null)
			{
				throw new ArgumentNullException("lfwp");
			}
			this.m_lfwp = lfwp;
		}

		// Token: 0x17003ABC RID: 15036
		// (get) Token: 0x0600C3BA RID: 50106 RVA: 0x004F18EC File Offset: 0x004EFAEC
		// (set) Token: 0x0600C3BB RID: 50107 RVA: 0x004F1920 File Offset: 0x004EFB20
		internal ClientFormManager ClientFormManager
		{
			get
			{
				if (this.m_clientManager == null)
				{
					ListFormWebPart listFormWP = this.ListFormWP;
					this.m_clientManager = ((listFormWP != null) ? listFormWP.ClientFormManager : null);
				}
				return this.m_clientManager;
			}
			set
			{
				this.m_clientManager = value;
			}
		}

		// Token: 0x17003ABD RID: 15037
		// (get) Token: 0x0600C3BC RID: 50108 RVA: 0x004F1929 File Offset: 0x004EFB29
		internal bool IsClientRenderedForm
		{
			get
			{
				return this.ListFormWP != null && this.ListFormWP.ClientRender;
			}
		}

		// Token: 0x17003ABE RID: 15038
		// (get) Token: 0x0600C3BD RID: 50109 RVA: 0x004F1940 File Offset: 0x004EFB40
		internal string NewFolderName
		{
			get
			{
				if (this.ClientFormManager != null)
				{
					return this.ClientFormManager.NewFolderName;
				}
				return string.Empty;
			}
		}

		// Token: 0x17003ABF RID: 15039
		// (get) Token: 0x0600C3BE RID: 50110 RVA: 0x004F195B File Offset: 0x004EFB5B
		// (set) Token: 0x0600C3BF RID: 50111 RVA: 0x004F1963 File Offset: 0x004EFB63
		internal string CSRFormInitialFocusFieldName { get; set; }

		// Token: 0x17003AC0 RID: 15040
		// (get) Token: 0x0600C3C0 RID: 50112 RVA: 0x004F196C File Offset: 0x004EFB6C
		public ArrayList FieldControlCollection
		{
			get
			{
				if (this.m_fieldControlCollection == null)
				{
					this.m_fieldControlCollection = new ArrayList();
				}
				return this.m_fieldControlCollection;
			}
		}

		// Token: 0x17003AC1 RID: 15041
		// (get) Token: 0x0600C3C1 RID: 50113 RVA: 0x004F1987 File Offset: 0x004EFB87
		public ArrayList CSRFieldValueCollection
		{
			get
			{
				if (this.ClientFormManager == null)
				{
					return null;
				}
				if (this.m_csrFieldValueCollection == null)
				{
					this.m_csrFieldValueCollection = this.ClientFormManager.FieldValueCollection;
				}
				return this.m_csrFieldValueCollection;
			}
		}

		// Token: 0x17003AC2 RID: 15042
		// (get) Token: 0x0600C3C2 RID: 50114 RVA: 0x004F19B2 File Offset: 0x004EFBB2
		public Dictionary<string, object> CSRDefaultValuesCollection
		{
			get
			{
				if (this.ClientFormManager == null)
				{
					return null;
				}
				if (this.m_csrDefaultValuesCollection == null)
				{
					this.m_csrDefaultValuesCollection = new Dictionary<string, object>();
				}
				return this.m_csrDefaultValuesCollection;
			}
		}

		// Token: 0x17003AC3 RID: 15043
		// (get) Token: 0x0600C3C3 RID: 50115 RVA: 0x004F19D7 File Offset: 0x004EFBD7
		// (set) Token: 0x0600C3C4 RID: 50116 RVA: 0x004F19E0 File Offset: 0x004EFBE0
		public SPControlMode FormMode
		{
			get
			{
				return this.m_formMode;
			}
			set
			{
				if (value == SPControlMode.Invalid)
				{
					throw new ArgumentException();
				}
				if (this.m_formMode == SPControlMode.Invalid)
				{
					this.m_formMode = value;
					return;
				}
				if (this.m_formMode != value)
				{
					this.m_isMixedModeForm = true;
					if (this.m_formMode == SPControlMode.Display && (value == SPControlMode.Edit || value == SPControlMode.New))
					{
						this.m_formMode = value;
					}
				}
			}
		}

		// Token: 0x0600C3C5 RID: 50117 RVA: 0x004F1A2E File Offset: 0x004EFC2E
		internal void SetFormMode(SPControlMode mode)
		{
			this.m_formMode = mode;
		}

		// Token: 0x17003AC4 RID: 15044
		// (get) Token: 0x0600C3C6 RID: 50118 RVA: 0x004F1A37 File Offset: 0x004EFC37
		internal bool UploadMode
		{
			get
			{
				return this.FormMode == SPControlMode.Edit && HttpContext.Current != null && SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "Mode", "Upload", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x17003AC5 RID: 15045
		// (get) Token: 0x0600C3C7 RID: 50119 RVA: 0x004F1A65 File Offset: 0x004EFC65
		// (set) Token: 0x0600C3C8 RID: 50120 RVA: 0x004F1A6D File Offset: 0x004EFC6D
		public EventHandler OnSaveHandler
		{
			get
			{
				return this.m_onSaveHandler;
			}
			set
			{
				this.m_onSaveHandler = value;
			}
		}

		// Token: 0x17003AC6 RID: 15046
		// (get) Token: 0x0600C3C9 RID: 50121 RVA: 0x004F1A76 File Offset: 0x004EFC76
		// (set) Token: 0x0600C3CA RID: 50122 RVA: 0x004F1A7E File Offset: 0x004EFC7E
		internal bool IsMixedModeForm
		{
			get
			{
				return this.m_isMixedModeForm;
			}
			set
			{
				this.m_isMixedModeForm = value;
			}
		}

		// Token: 0x17003AC7 RID: 15047
		// (get) Token: 0x0600C3CB RID: 50123 RVA: 0x004F1A87 File Offset: 0x004EFC87
		// (set) Token: 0x0600C3CC RID: 50124 RVA: 0x004F1A8F File Offset: 0x004EFC8F
		internal bool IsFocusSet
		{
			get
			{
				return this.m_isFocusSet;
			}
			set
			{
				this.m_isFocusSet = value;
			}
		}

		// Token: 0x17003AC8 RID: 15048
		// (get) Token: 0x0600C3CD RID: 50125 RVA: 0x004F1A98 File Offset: 0x004EFC98
		// (set) Token: 0x0600C3CE RID: 50126 RVA: 0x004F1AA0 File Offset: 0x004EFCA0
		public bool EnableInputFieldLabels
		{
			get
			{
				return this.m_enableInputFieldLabels;
			}
			set
			{
				this.m_enableInputFieldLabels = value;
			}
		}

		// Token: 0x17003AC9 RID: 15049
		// (get) Token: 0x0600C3CF RID: 50127 RVA: 0x004F1AAC File Offset: 0x004EFCAC
		internal bool IsFolder
		{
			get
			{
				if (!this.m_isFolderInitialized)
				{
					this.m_isFolderForm = false;
					if (this.FormMode == SPControlMode.New || this.ParentContext.ItemId == 0)
					{
						if (SPRequestParameterUtility.QueryStringEquals(this.ParentContext.HttpRequestContext.Request, "Type", "1", StringComparison.OrdinalIgnoreCase))
						{
							this.m_isFolderForm = true;
						}
						else
						{
							SPContentType spcontentType = this.ParentContext.GetContentTypeThroughQueryString(null);
							if (spcontentType == null && this.ParentContext.List != null)
							{
								spcontentType = this.ParentContext.List.ContentTypes[0];
							}
							if (spcontentType != null && spcontentType.Id.IsFolder)
							{
								this.m_isFolderForm = true;
							}
						}
					}
					else if (this.ParentContext.Item != null && (string)this.ParentContext.Item["FSObjType"] == "1")
					{
						this.m_isFolderForm = true;
					}
					this.m_isFolderInitialized = true;
				}
				return this.m_isFolderForm;
			}
		}

		// Token: 0x17003ACA RID: 15050
		// (get) Token: 0x0600C3D0 RID: 50128 RVA: 0x004F1BA8 File Offset: 0x004EFDA8
		internal bool IsNonDiscussionFolder
		{
			get
			{
				return this.IsFolder && (this.ParentContext.ContentType == null || !SPBuiltInContentTypeId.Discussion.IsParentOf(this.ParentContext.ContentType.Id));
			}
		}

		// Token: 0x17003ACB RID: 15051
		// (get) Token: 0x0600C3D1 RID: 50129 RVA: 0x004F1BEE File Offset: 0x004EFDEE
		// (set) Token: 0x0600C3D2 RID: 50130 RVA: 0x004F1BF6 File Offset: 0x004EFDF6
		internal bool DisableInitialFocus
		{
			get
			{
				return this.m_disableInitialFocus;
			}
			set
			{
				this.m_disableInitialFocus = value;
			}
		}

		// Token: 0x17003ACC RID: 15052
		// (get) Token: 0x0600C3D3 RID: 50131 RVA: 0x004F1BFF File Offset: 0x004EFDFF
		// (set) Token: 0x0600C3D4 RID: 50132 RVA: 0x004F1C07 File Offset: 0x004EFE07
		internal string NextFieldName
		{
			get
			{
				return this.m_strNextField;
			}
			set
			{
				this.m_strNextField = value;
			}
		}

		// Token: 0x17003ACD RID: 15053
		// (get) Token: 0x0600C3D5 RID: 50133 RVA: 0x004F1C10 File Offset: 0x004EFE10
		// (set) Token: 0x0600C3D6 RID: 50134 RVA: 0x004F1C18 File Offset: 0x004EFE18
		internal string BranchingFieldName
		{
			get
			{
				return this.m_strBranchingField;
			}
			set
			{
				this.m_strBranchingField = value;
			}
		}

		// Token: 0x17003ACE RID: 15054
		// (get) Token: 0x0600C3D7 RID: 50135 RVA: 0x004F1C21 File Offset: 0x004EFE21
		[PoundPercentUnsafe(ID = "41038968-01ad-49a7-862b-3c3a2d4ff994", AlternateNotImplemented = true)]
		internal string RootFolderUrl
		{
			get
			{
				return this.ParentContext.RootFolderUrl;
			}
		}

		// Token: 0x17003ACF RID: 15055
		// (get) Token: 0x0600C3D8 RID: 50136 RVA: 0x004F1C2E File Offset: 0x004EFE2E
		// (set) Token: 0x0600C3D9 RID: 50137 RVA: 0x004F1C69 File Offset: 0x004EFE69
		[PoundPercentUnsafe(ID = "08475587-8c7d-4ac3-902b-0004e1ca0974", AlternateNotImplemented = true)]
		internal string RedirectUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_strRedirectUrl))
				{
					this.m_strRedirectUrl = SPUtility.GetRedirectUrl(this.m_spContext.HttpRequestContext.Request, this.m_spContext.List);
				}
				return this.m_strRedirectUrl;
			}
			set
			{
				this.m_strRedirectUrl = value;
			}
		}

		// Token: 0x17003AD0 RID: 15056
		// (get) Token: 0x0600C3DA RID: 50138 RVA: 0x004F1C72 File Offset: 0x004EFE72
		// (set) Token: 0x0600C3DB RID: 50139 RVA: 0x004F1C7A File Offset: 0x004EFE7A
		internal bool WantRedirectForMWS
		{
			get
			{
				return this.m_bWantRedirectForMWS;
			}
			set
			{
				this.m_bWantRedirectForMWS = value;
			}
		}

		// Token: 0x17003AD1 RID: 15057
		// (get) Token: 0x0600C3DC RID: 50140 RVA: 0x004F1C83 File Offset: 0x004EFE83
		// (set) Token: 0x0600C3DD RID: 50141 RVA: 0x004F1C8B File Offset: 0x004EFE8B
		internal bool NeedIDForNewMWS
		{
			get
			{
				return this.m_bNeedIDForNewMWS;
			}
			set
			{
				this.m_bNeedIDForNewMWS = value;
			}
		}

		// Token: 0x17003AD2 RID: 15058
		// (get) Token: 0x0600C3DE RID: 50142 RVA: 0x004F1C94 File Offset: 0x004EFE94
		// (set) Token: 0x0600C3DF RID: 50143 RVA: 0x004F1C9C File Offset: 0x004EFE9C
		internal bool NeedCompleteRecurrence
		{
			get
			{
				return this.m_bNeedCompleteRecurrence;
			}
			set
			{
				this.m_bNeedCompleteRecurrence = value;
			}
		}

		// Token: 0x17003AD3 RID: 15059
		// (get) Token: 0x0600C3E0 RID: 50144 RVA: 0x004F1CA5 File Offset: 0x004EFEA5
		// (set) Token: 0x0600C3E1 RID: 50145 RVA: 0x004F1CAD File Offset: 0x004EFEAD
		internal string NonFatalError
		{
			get
			{
				return this.m_strNonFatalError;
			}
			set
			{
				this.m_strNonFatalError = value;
			}
		}

		// Token: 0x17003AD4 RID: 15060
		// (get) Token: 0x0600C3E2 RID: 50146 RVA: 0x004F1CB6 File Offset: 0x004EFEB6
		// (set) Token: 0x0600C3E3 RID: 50147 RVA: 0x004F1CBE File Offset: 0x004EFEBE
		internal IList<Guid> UniqueFieldsWithDuplicateValues
		{
			get
			{
				return this.m_UniqueFieldsWithDuplicateValues;
			}
			set
			{
				this.m_UniqueFieldsWithDuplicateValues = value;
			}
		}

		// Token: 0x17003AD5 RID: 15061
		// (get) Token: 0x0600C3E4 RID: 50148 RVA: 0x004F1CC7 File Offset: 0x004EFEC7
		// (set) Token: 0x0600C3E5 RID: 50149 RVA: 0x004F1CCF File Offset: 0x004EFECF
		internal SPListDataValidationException.SPFailure ItemValidationFailure
		{
			get
			{
				return this.m_itemValidationFailure;
			}
			set
			{
				this.m_itemValidationFailure = value;
			}
		}

		// Token: 0x17003AD6 RID: 15062
		// (get) Token: 0x0600C3E6 RID: 50150 RVA: 0x004F1CD8 File Offset: 0x004EFED8
		// (set) Token: 0x0600C3E7 RID: 50151 RVA: 0x004F1CE0 File Offset: 0x004EFEE0
		internal ICollection<SPListDataValidationException.SPFailure> FieldValidationFailures
		{
			get
			{
				return this.m_fieldValidationFailures;
			}
			set
			{
				this.m_fieldValidationFailures = value;
			}
		}

		// Token: 0x17003AD7 RID: 15063
		// (get) Token: 0x0600C3E8 RID: 50152 RVA: 0x004F1CE9 File Offset: 0x004EFEE9
		// (set) Token: 0x0600C3E9 RID: 50153 RVA: 0x004F1CF1 File Offset: 0x004EFEF1
		internal bool AttachmentsModified { get; set; }

		// Token: 0x0600C3EA RID: 50154 RVA: 0x004F1CFA File Offset: 0x004EFEFA
		internal SPFormContext(SPContext spContext)
		{
			this.m_spContext = spContext;
		}

		// Token: 0x0600C3EB RID: 50155 RVA: 0x004F1D09 File Offset: 0x004EFF09
		public void SetFormMode(SPControlMode mode, bool forceSettingFormMlode)
		{
			if (forceSettingFormMlode)
			{
				if (this.m_formMode != SPControlMode.Invalid && this.m_formMode != mode)
				{
					this.m_isMixedModeForm = true;
				}
				this.m_formMode = mode;
				return;
			}
			this.FormMode = mode;
		}

		// Token: 0x0600C3EC RID: 50156 RVA: 0x004F1D35 File Offset: 0x004EFF35
		public void ShowFormValidationErrors(SPListDataValidationException exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.FieldValidationFailures = exception.FieldFailures;
			this.ItemValidationFailure = exception.ItemFailure;
		}

		// Token: 0x040072CE RID: 29390
		private SPContext m_spContext;

		// Token: 0x040072CF RID: 29391
		private SPForm m_form;

		// Token: 0x040072D0 RID: 29392
		private SPWebPartManager m_wpManager;

		// Token: 0x040072D1 RID: 29393
		private ListFormWebPart m_lfwp;

		// Token: 0x040072D2 RID: 29394
		private ClientFormManager m_clientManager;

		// Token: 0x040072D3 RID: 29395
		private ArrayList m_fieldControlCollection;

		// Token: 0x040072D4 RID: 29396
		private ArrayList m_csrFieldValueCollection;

		// Token: 0x040072D5 RID: 29397
		private Dictionary<string, object> m_csrDefaultValuesCollection;

		// Token: 0x040072D6 RID: 29398
		private SPControlMode m_formMode;

		// Token: 0x040072D7 RID: 29399
		private EventHandler m_onSaveHandler;

		// Token: 0x040072D8 RID: 29400
		private bool m_isMixedModeForm;

		// Token: 0x040072D9 RID: 29401
		private bool m_isFocusSet;

		// Token: 0x040072DA RID: 29402
		private bool m_enableInputFieldLabels;

		// Token: 0x040072DB RID: 29403
		private bool m_isFolderForm;

		// Token: 0x040072DC RID: 29404
		private bool m_isFolderInitialized;

		// Token: 0x040072DD RID: 29405
		private bool m_disableInitialFocus;

		// Token: 0x040072DE RID: 29406
		private string m_strNextField;

		// Token: 0x040072DF RID: 29407
		private string m_strBranchingField;

		// Token: 0x040072E0 RID: 29408
		private string m_strRedirectUrl;

		// Token: 0x040072E1 RID: 29409
		private bool m_bWantRedirectForMWS;

		// Token: 0x040072E2 RID: 29410
		private bool m_bNeedIDForNewMWS;

		// Token: 0x040072E3 RID: 29411
		private bool m_bNeedCompleteRecurrence;

		// Token: 0x040072E4 RID: 29412
		private string m_strNonFatalError;

		// Token: 0x040072E5 RID: 29413
		private IList<Guid> m_UniqueFieldsWithDuplicateValues;

		// Token: 0x040072E6 RID: 29414
		private SPListDataValidationException.SPFailure m_itemValidationFailure;

		// Token: 0x040072E7 RID: 29415
		private ICollection<SPListDataValidationException.SPFailure> m_fieldValidationFailures;
	}
}
