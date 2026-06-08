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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFormContext
{
	private SPContext m_spContext;

	private SPForm m_form;

	private SPWebPartManager m_wpManager;

	private ListFormWebPart m_lfwp;

	private ClientFormManager m_clientManager;

	private ArrayList m_fieldControlCollection;

	private ArrayList m_csrFieldValueCollection;

	private Dictionary<string, object> m_csrDefaultValuesCollection;

	private SPControlMode m_formMode;

	private EventHandler m_onSaveHandler;

	private bool m_isMixedModeForm;

	private bool m_isFocusSet;

	private bool m_enableInputFieldLabels;

	private bool m_isFolderForm;

	private bool m_isFolderInitialized;

	private bool m_disableInitialFocus;

	private string m_strNextField;

	private string m_strBranchingField;

	private string m_strRedirectUrl;

	private bool m_bWantRedirectForMWS;

	private bool m_bNeedIDForNewMWS;

	private bool m_bNeedCompleteRecurrence;

	private string m_strNonFatalError;

	private IList<Guid> m_UniqueFieldsWithDuplicateValues;

	private SPListDataValidationException.SPFailure m_itemValidationFailure;

	private ICollection<SPListDataValidationException.SPFailure> m_fieldValidationFailures;

	internal SPContext ParentContext => m_spContext;

	internal SPForm Form
	{
		get
		{
			if (m_form == null)
			{
				if (ParentContext == null || ParentContext.List == null)
				{
					return m_form;
				}
				switch (FormMode)
				{
				case SPControlMode.Display:
					m_form = ParentContext.List.LightWeightForms[PAGETYPE.PAGE_DISPLAYFORM];
					break;
				case SPControlMode.Edit:
					m_form = ParentContext.List.LightWeightForms[PAGETYPE.PAGE_EDITFORM];
					break;
				case SPControlMode.New:
					m_form = ParentContext.List.LightWeightForms[PAGETYPE.PAGE_NEWFORM];
					break;
				}
			}
			return m_form;
		}
	}

	private SPWebPartManager WebPartManager
	{
		get
		{
			if (m_wpManager == null && m_spContext != null && m_spContext.Web != null)
			{
				m_wpManager = m_spContext.Web.WebPartManager;
			}
			return m_wpManager;
		}
	}

	internal bool FormPageInDesignMode
	{
		get
		{
			if (WebPartManager == null)
			{
				return false;
			}
			return WebPartManager.InDesignMode;
		}
	}

	internal ListFormWebPart ListFormWP
	{
		get
		{
			if (m_lfwp == null)
			{
				SPWebPartManager webPartManager = WebPartManager;
				if (webPartManager != null)
				{
					foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in webPartManager.WebParts)
					{
						if (webPart.GetType() == typeof(ListFormWebPart))
						{
							m_lfwp = webPart as ListFormWebPart;
						}
						if (m_lfwp != null && m_lfwp.ListId == m_spContext.ListId)
						{
							return m_lfwp;
						}
					}
					m_lfwp = null;
				}
			}
			return m_lfwp;
		}
	}

	internal ClientFormManager ClientFormManager
	{
		get
		{
			if (m_clientManager == null)
			{
				m_clientManager = ListFormWP?.ClientFormManager;
			}
			return m_clientManager;
		}
		set
		{
			m_clientManager = value;
		}
	}

	internal bool IsClientRenderedForm
	{
		get
		{
			if (ListFormWP != null)
			{
				return ListFormWP.ClientRender;
			}
			return false;
		}
	}

	internal string NewFolderName
	{
		get
		{
			if (ClientFormManager != null)
			{
				return ClientFormManager.NewFolderName;
			}
			return string.Empty;
		}
	}

	internal string CSRFormInitialFocusFieldName { get; set; }

	public ArrayList FieldControlCollection
	{
		get
		{
			if (m_fieldControlCollection == null)
			{
				m_fieldControlCollection = new ArrayList();
			}
			return m_fieldControlCollection;
		}
	}

	public ArrayList CSRFieldValueCollection
	{
		get
		{
			if (ClientFormManager == null)
			{
				return null;
			}
			if (m_csrFieldValueCollection == null)
			{
				m_csrFieldValueCollection = ClientFormManager.FieldValueCollection;
			}
			return m_csrFieldValueCollection;
		}
	}

	public Dictionary<string, object> CSRDefaultValuesCollection
	{
		get
		{
			if (ClientFormManager == null)
			{
				return null;
			}
			if (m_csrDefaultValuesCollection == null)
			{
				m_csrDefaultValuesCollection = new Dictionary<string, object>();
			}
			return m_csrDefaultValuesCollection;
		}
	}

	public SPControlMode FormMode
	{
		get
		{
			return m_formMode;
		}
		set
		{
			if (value == SPControlMode.Invalid)
			{
				throw new ArgumentException();
			}
			if (m_formMode == SPControlMode.Invalid)
			{
				m_formMode = value;
			}
			else if (m_formMode != value)
			{
				m_isMixedModeForm = true;
				if (m_formMode == SPControlMode.Display && (value == SPControlMode.Edit || value == SPControlMode.New))
				{
					m_formMode = value;
				}
			}
		}
	}

	internal bool UploadMode
	{
		get
		{
			if (FormMode == SPControlMode.Edit && HttpContext.Current != null)
			{
				return SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "Mode", "Upload", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	public EventHandler OnSaveHandler
	{
		get
		{
			return m_onSaveHandler;
		}
		set
		{
			m_onSaveHandler = value;
		}
	}

	internal bool IsMixedModeForm
	{
		get
		{
			return m_isMixedModeForm;
		}
		set
		{
			m_isMixedModeForm = value;
		}
	}

	internal bool IsFocusSet
	{
		get
		{
			return m_isFocusSet;
		}
		set
		{
			m_isFocusSet = value;
		}
	}

	public bool EnableInputFieldLabels
	{
		get
		{
			return m_enableInputFieldLabels;
		}
		set
		{
			m_enableInputFieldLabels = value;
		}
	}

	internal bool IsFolder
	{
		get
		{
			if (!m_isFolderInitialized)
			{
				m_isFolderForm = false;
				if (FormMode == SPControlMode.New || ParentContext.ItemId == 0)
				{
					if (SPRequestParameterUtility.QueryStringEquals(ParentContext.HttpRequestContext.Request, "Type", "1", StringComparison.OrdinalIgnoreCase))
					{
						m_isFolderForm = true;
					}
					else
					{
						SPContentType sPContentType = ParentContext.GetContentTypeThroughQueryString(null);
						if (sPContentType == null && ParentContext.List != null)
						{
							sPContentType = ParentContext.List.ContentTypes[0];
						}
						if (sPContentType != null && sPContentType.Id.IsFolder)
						{
							m_isFolderForm = true;
						}
					}
				}
				else if (ParentContext.Item != null && (string)ParentContext.Item["FSObjType"] == "1")
				{
					m_isFolderForm = true;
				}
				m_isFolderInitialized = true;
			}
			return m_isFolderForm;
		}
	}

	internal bool IsNonDiscussionFolder
	{
		get
		{
			if (IsFolder)
			{
				if (ParentContext.ContentType != null)
				{
					return !SPBuiltInContentTypeId.Discussion.IsParentOf(ParentContext.ContentType.Id);
				}
				return true;
			}
			return false;
		}
	}

	internal bool DisableInitialFocus
	{
		get
		{
			return m_disableInitialFocus;
		}
		set
		{
			m_disableInitialFocus = value;
		}
	}

	internal string NextFieldName
	{
		get
		{
			return m_strNextField;
		}
		set
		{
			m_strNextField = value;
		}
	}

	internal string BranchingFieldName
	{
		get
		{
			return m_strBranchingField;
		}
		set
		{
			m_strBranchingField = value;
		}
	}

	[PoundPercentUnsafe(ID = "41038968-01ad-49a7-862b-3c3a2d4ff994", AlternateNotImplemented = true)]
	internal string RootFolderUrl => ParentContext.RootFolderUrl;

	[PoundPercentUnsafe(ID = "08475587-8c7d-4ac3-902b-0004e1ca0974", AlternateNotImplemented = true)]
	internal string RedirectUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_strRedirectUrl))
			{
				m_strRedirectUrl = SPUtility.GetRedirectUrl(m_spContext.HttpRequestContext.Request, m_spContext.List);
			}
			return m_strRedirectUrl;
		}
		set
		{
			m_strRedirectUrl = value;
		}
	}

	internal bool WantRedirectForMWS
	{
		get
		{
			return m_bWantRedirectForMWS;
		}
		set
		{
			m_bWantRedirectForMWS = value;
		}
	}

	internal bool NeedIDForNewMWS
	{
		get
		{
			return m_bNeedIDForNewMWS;
		}
		set
		{
			m_bNeedIDForNewMWS = value;
		}
	}

	internal bool NeedCompleteRecurrence
	{
		get
		{
			return m_bNeedCompleteRecurrence;
		}
		set
		{
			m_bNeedCompleteRecurrence = value;
		}
	}

	internal string NonFatalError
	{
		get
		{
			return m_strNonFatalError;
		}
		set
		{
			m_strNonFatalError = value;
		}
	}

	internal IList<Guid> UniqueFieldsWithDuplicateValues
	{
		get
		{
			return m_UniqueFieldsWithDuplicateValues;
		}
		set
		{
			m_UniqueFieldsWithDuplicateValues = value;
		}
	}

	internal SPListDataValidationException.SPFailure ItemValidationFailure
	{
		get
		{
			return m_itemValidationFailure;
		}
		set
		{
			m_itemValidationFailure = value;
		}
	}

	internal ICollection<SPListDataValidationException.SPFailure> FieldValidationFailures
	{
		get
		{
			return m_fieldValidationFailures;
		}
		set
		{
			m_fieldValidationFailures = value;
		}
	}

	internal bool AttachmentsModified { get; set; }

	public void SetListFormWebPart(ListFormWebPart lfwp)
	{
		if (lfwp == null)
		{
			throw new ArgumentNullException("lfwp");
		}
		m_lfwp = lfwp;
	}

	internal void SetFormMode(SPControlMode mode)
	{
		m_formMode = mode;
	}

	internal SPFormContext(SPContext spContext)
	{
		m_spContext = spContext;
	}

	public void SetFormMode(SPControlMode mode, bool forceSettingFormMlode)
	{
		if (forceSettingFormMlode)
		{
			if (m_formMode != SPControlMode.Invalid && m_formMode != mode)
			{
				m_isMixedModeForm = true;
			}
			m_formMode = mode;
		}
		else
		{
			FormMode = mode;
		}
	}

	public void ShowFormValidationErrors(SPListDataValidationException exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		FieldValidationFailures = exception.FieldFailures;
		ItemValidationFailure = exception.ItemFailure;
	}
}
