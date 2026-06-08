using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

internal class ClientFormManager : SPControl, IValidator
{
	internal class ClientFormFieldRegistrationInfo
	{
		internal SPField Field { get; set; }

		internal SPControlMode Mode { get; set; }

		internal ClientFormFieldRegistrationInfo(SPField field, SPControlMode controlMode)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (controlMode == SPControlMode.Invalid)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "RenderListFormInvalidControlMode"));
			}
			Field = field;
			Mode = controlMode;
		}

		public override string ToString()
		{
			return Field.InternalName + Mode;
		}
	}

	private const int MAX_FIELD_VALUE_LENGTH = 1048576;

	private const int DEFAULT_MAX_JSON_LENGTH = 2097152;

	private bool m_rteFields;

	private bool m_rteEnhancedFields;

	private StringBuilder m_jsLinkBuilder;

	private bool m_pureCSRForm;

	private CSRRenderMode m_wpRenderMode;

	private bool m_postbackRequired;

	private string m_clientKeyPrefix;

	private string m_newFolderFieldName;

	private bool m_attachmentModified;

	private string m_attachmentsFieldName;

	private bool? m_validateFormSubmission;

	private SPWeb m_web;

	private SPList m_list;

	private SPItem m_item;

	private SPListItem m_listItem;

	private SPControlMode m_mode;

	private SPContext m_itemContext;

	private SPFormContext m_formContext;

	private string m_uniqueId;

	private ArrayList m_fieldValueCollection;

	private Dictionary<string, object> m_allFormData;

	private Dictionary<string, string> m_allClientPostbackValues;

	private Dictionary<string, object> m_allClientValidatedValues;

	private Dictionary<string, string> m_allServerValidationFailures;

	private Dictionary<string, bool> m_serverValidationFailureUpdateFailure;

	private Dictionary<string, ClientFormFieldRegistrationInfo> m_registeredClientFields;

	private static int m_maxJsonLength;

	private static readonly Guid FieldValueTooLongKillSwitch = new Guid("aa10a8e4-c492-4fe1-9313-582d87dec1bd");

	public bool FormControlRequiringPostback
	{
		private get
		{
			if (m_list.HasExternalDataSource || m_formContext.OnSaveHandler != null || !SPUtilityInternal.IsUserAuthenticated)
			{
				return true;
			}
			return m_postbackRequired;
		}
		set
		{
			if (!m_postbackRequired)
			{
				m_postbackRequired = value;
			}
		}
	}

	internal Dictionary<string, ClientFormFieldRegistrationInfo> RegisteredClientFields => m_registeredClientFields;

	internal bool HasServerValidationFailures => m_allServerValidationFailures.Count > 0;

	internal bool ListDataOnly { get; set; }

	internal string NewFolderName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_newFolderFieldName) && m_allClientPostbackValues.ContainsKey(m_newFolderFieldName) && !string.IsNullOrEmpty(m_allClientPostbackValues[m_newFolderFieldName]))
			{
				return m_allClientPostbackValues[m_newFolderFieldName];
			}
			return string.Empty;
		}
	}

	internal string SubmitButtonID { get; set; }

	private bool UpdateListItemVersion
	{
		get
		{
			if (!m_formContext.FormPageInDesignMode && m_mode == SPControlMode.Edit && m_listItem != null)
			{
				return !m_listItem.HasExternalDataSource;
			}
			return false;
		}
	}

	private CSRRenderMode ListFormCSRRenderMode
	{
		get
		{
			if (m_formContext.ListFormWP != null)
			{
				return m_formContext.ListFormWP.CSRRenderMode;
			}
			return CSRRenderMode.CSRCustomLayout;
		}
	}

	internal bool PureCSRForm
	{
		get
		{
			if (m_pureCSRForm)
			{
				return true;
			}
			return m_wpRenderMode == CSRRenderMode.CSRCustomLayout;
		}
		set
		{
			m_pureCSRForm = value;
		}
	}

	private bool ProcessFormPostback
	{
		get
		{
			if (Page != null && Page.IsPostBack && !m_formContext.FormPageInDesignMode && Context != null && Context.Request != null)
			{
				return Context.Request.Form != null;
			}
			return false;
		}
	}

	private Dictionary<string, object> ClientSubmitRedirectInfo
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["popUI"] = m_itemContext.IsPopUI;
			dictionary["redirectUrl"] = m_formContext.RedirectUrl;
			dictionary["listRootFolderUrl"] = m_list.RootFolderUrl;
			return dictionary;
		}
	}

	private bool ValidateFormSubmission
	{
		get
		{
			if (!m_validateFormSubmission.HasValue)
			{
				m_validateFormSubmission = (m_mode == SPControlMode.Edit || m_mode == SPControlMode.New) && SPRequestParameterUtility.GetValue<string>(Context.Request, m_clientKeyPrefix + "SubmitClientForm", SPRequestParameterSource.Form) != null;
			}
			return m_validateFormSubmission.Value;
		}
	}

	internal string AllJSLinkFiles
	{
		get
		{
			if (m_jsLinkBuilder == null)
			{
				string value = "|";
				m_jsLinkBuilder = new StringBuilder();
				foreach (ClientFormFieldRegistrationInfo value2 in m_registeredClientFields.Values)
				{
					if (!string.IsNullOrEmpty(value2.Field.JSLink))
					{
						if (m_jsLinkBuilder.Length > 0)
						{
							m_jsLinkBuilder.Append(value);
						}
						m_jsLinkBuilder.Append(value2.Field.JSLink);
					}
				}
				if (m_itemContext.ContentType != null && !string.IsNullOrEmpty(m_itemContext.ContentType.JSLink))
				{
					if (m_jsLinkBuilder.Length > 0)
					{
						m_jsLinkBuilder.Append(value);
					}
					m_jsLinkBuilder.Append(m_itemContext.ContentType.JSLink);
				}
				if (m_formContext.Form != null && !string.IsNullOrEmpty(m_formContext.Form.JSLink))
				{
					if (m_jsLinkBuilder.Length > 0)
					{
						m_jsLinkBuilder.Append(value);
					}
					m_jsLinkBuilder.Append(m_formContext.Form.JSLink);
				}
				if (m_formContext.ListFormWP != null && !string.IsNullOrEmpty(m_formContext.ListFormWP.JSLink))
				{
					if (m_jsLinkBuilder.Length > 0)
					{
						m_jsLinkBuilder.Append(value);
					}
					m_jsLinkBuilder.Append(m_formContext.ListFormWP.JSLink);
				}
			}
			return m_jsLinkBuilder.ToString();
		}
	}

	internal ArrayList FieldValueCollection
	{
		get
		{
			if (m_fieldValueCollection != null)
			{
				return m_fieldValueCollection;
			}
			m_fieldValueCollection = new ArrayList();
			foreach (ClientFormFieldRegistrationInfo value in m_registeredClientFields.Values)
			{
				string internalName = value.Field.InternalName;
				if (m_allClientValidatedValues.ContainsKey(internalName))
				{
					if (internalName == "TaxKeyword" && value.Field.TypeAsString == "TaxonomyFieldTypeMulti")
					{
						Guid fieldId = new Guid("{1390a86a-23da-45f0-8efe-ef36edadfb39}");
						m_fieldValueCollection.Add(new Pair(value.Field, m_listItem[fieldId]));
					}
					else
					{
						m_fieldValueCollection.Add(new Pair(value.Field, m_allClientValidatedValues[internalName]));
					}
				}
			}
			return m_fieldValueCollection;
		}
	}

	internal Dictionary<string, object> AllFormData
	{
		get
		{
			//IL_01c0: Expected O, but got Unknown
			if (m_allFormData == null)
			{
				m_allFormData = new Dictionary<string, object>();
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				Dictionary<string, SPControlMode> dictionary3 = new Dictionary<string, SPControlMode>();
				CompileAllServerValidationErrors();
				if (UpdateListItemVersion)
				{
					dictionary2["owshiddenversion"] = m_item["owshiddenversion"];
				}
				if (m_itemContext.ContentType != null)
				{
					dictionary2["ContentType"] = m_itemContext.ContentType.Name;
				}
				foreach (ClientFormFieldRegistrationInfo value in m_registeredClientFields.Values)
				{
					SPField field = value.Field;
					field.IsFormRendering = true;
					string internalName = field.InternalName;
					SPControlMode sPControlMode = (dictionary3[internalName] = GetCurrentFieldMode(value.Mode));
					if (m_formContext.CSRDefaultValuesCollection.ContainsKey(internalName))
					{
						dictionary2[internalName] = m_formContext.CSRDefaultValuesCollection[internalName];
					}
					else
					{
						try
						{
							object obj = GetCurrentFieldValue(field, sPControlMode);
							if (!SPKillSwitch.IsActivated(FieldValueTooLongKillSwitch, "1/19/2017", "Prevent JSON serializer overflow if a field value is too long.") && obj is string && (obj as string).Length > 1048576)
							{
								string text = SPResource.GetString("PickerTooLong");
								obj = "<span role=\"alert\" class=\"ms-formvalidation\">" + text + "</span>";
								ULS.SendTraceTag(22298977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientFormManager: Field value for field " + internalName + " is too long. Length: " + (obj as string).Length);
							}
							dictionary2[internalName] = obj;
						}
						catch (CannotConnectException ex)
						{
							CannotConnectException ex2 = ex;
							if (m_list != null && m_list.HasExternalDataSource)
							{
								throw new SPException(((Exception)(object)ex2).Message);
							}
						}
						catch (Exception)
						{
							dictionary2[internalName] = string.Empty;
						}
					}
					if (!ListDataOnly)
					{
						try
						{
							dictionary[internalName] = field.GetJsonClientFormFieldSchema(sPControlMode);
						}
						catch (Exception)
						{
							dictionary[internalName] = new Dictionary<string, object>();
						}
					}
				}
				m_allFormData["ListData"] = dictionary2;
				if (!ListDataOnly)
				{
					m_allFormData["ListSchema"] = dictionary;
					m_allFormData["FormControlMode"] = m_mode;
					m_allFormData["FieldControlModes"] = dictionary3;
					m_allFormData["WebAttributes"] = m_web.ClientFormWebData;
					m_allFormData["ItemAttributes"] = m_item.ClientFormItemData;
					m_allFormData["ListAttributes"] = m_list.ClientFormListData;
					if (!string.IsNullOrEmpty(m_formContext.CSRFormInitialFocusFieldName))
					{
						m_allFormData["InitialFocus"] = m_formContext.CSRFormInitialFocusFieldName;
					}
					if (HasServerValidationFailures)
					{
						m_allFormData["ValidationErrors"] = m_allServerValidationFailures;
					}
					m_allFormData["CSRCustomLayout"] = PureCSRForm;
					m_allFormData["PostBackRequired"] = FormControlRequiringPostback;
					m_allFormData["PreviousPostBackHandled"] = ProcessFormPostback;
					m_allFormData["UploadMode"] = m_formContext.UploadMode;
					if (!FormControlRequiringPostback && m_mode != SPControlMode.Display)
					{
						m_allFormData["RedirectInfo"] = ClientSubmitRedirectInfo;
					}
					m_allFormData["SubmitButtonID"] = SubmitButtonID;
					if (m_mode == SPControlMode.New)
					{
						m_allFormData["NewItemRootFolder"] = m_itemContext.RootFolderUrl;
					}
					if (m_itemContext.ContentType != null)
					{
						m_allFormData["ItemContentTypeName"] = m_itemContext.ContentType.Name;
						m_allFormData["ItemContentTypeId"] = m_itemContext.ContentType.Id.ToString();
					}
					if (m_attachmentModified)
					{
						m_allFormData["AttachmentWarningMessage"] = SPResource.GetString(CultureInfo.CurrentUICulture, "AttachmentFieldUpdatesNotAllowed");
					}
				}
			}
			return m_allFormData;
		}
	}

	private static int MaxJsonLength
	{
		get
		{
			if (m_maxJsonLength > 0)
			{
				return m_maxJsonLength;
			}
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					Configuration configuration = WebConfigurationManager.OpenWebConfiguration("/");
					ULS.SendTraceTag(579130718u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ClientFormManager: Reading maxJsonLength from web.config {0}.", configuration.FilePath);
					ScriptingJsonSerializationSection scriptingJsonSerializationSection = configuration.GetSection("system.web.extensions/scripting/webServices/jsonSerialization") as ScriptingJsonSerializationSection;
					m_maxJsonLength = scriptingJsonSerializationSection.MaxJsonLength;
					ULS.SendTraceTag(579130717u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ClientFormManager: Reading maxJsonLength from web.config successfully, value:{0}.", m_maxJsonLength);
				});
			}
			catch (Exception ex)
			{
				m_maxJsonLength = 2097152;
				ULS.SendTraceTag(579130716u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientFormManager: A failure occurred while reading maxJsonLength from web.config, will use the default value {0}. Error:{1}", m_maxJsonLength, ex.ToString());
			}
			return m_maxJsonLength;
		}
	}

	public bool IsValid
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get;
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set;
	}

	public string ErrorMessage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get;
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set;
	}

	public ClientFormManager(SPContext itemContext, string uniqueId)
	{
		if (itemContext == null)
		{
			throw new ArgumentNullException("itemContext");
		}
		if (string.IsNullOrEmpty(uniqueId))
		{
			throw new ArgumentNullException("uniqueId");
		}
		m_web = itemContext.Web;
		m_list = itemContext.List;
		m_item = itemContext.Item;
		m_itemContext = itemContext;
		m_listItem = itemContext.ListItem;
		m_formContext = itemContext.FormContext;
		m_uniqueId = SPHttpUtility.HtmlEncode(uniqueId);
		m_mode = ((m_formContext != null) ? m_formContext.FormMode : SPControlMode.Invalid);
		if (m_web == null || m_list == null || m_item == null || m_formContext == null || m_mode == SPControlMode.Invalid)
		{
			throw new InvalidOperationException();
		}
		m_rteFields = (m_rteEnhancedFields = false);
		m_wpRenderMode = ListFormCSRRenderMode;
		m_clientKeyPrefix = string.Concat("ClientFormPostBackValue_", m_list.ID, "_");
		m_allClientPostbackValues = new Dictionary<string, string>();
		m_allClientValidatedValues = new Dictionary<string, object>();
		m_allServerValidationFailures = new Dictionary<string, string>();
		m_serverValidationFailureUpdateFailure = new Dictionary<string, bool>();
		m_registeredClientFields = new Dictionary<string, ClientFormFieldRegistrationInfo>();
	}

	internal void RegisterFormField(SPField field)
	{
		ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo = new ClientFormFieldRegistrationInfo(field, SPContext.Current.FormContext.FormMode);
		m_registeredClientFields[clientFormFieldRegistrationInfo.ToString()] = clientFormFieldRegistrationInfo;
	}

	public void RegisterFormField(SPField fld, SPControlMode mode)
	{
		if (fld == null || mode == SPControlMode.Invalid || !fld.HasClientFieldTemplate)
		{
			return;
		}
		ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo = new ClientFormFieldRegistrationInfo(fld, mode);
		string key = clientFormFieldRegistrationInfo.ToString();
		Guid id = new Guid("7112b37d-e73c-454e-bd4c-7e93e5c6878a");
		if (!SPKillSwitch.IsActivated(id, "11/2/2015", "avoidDuplicateRegKeys") && m_registeredClientFields.ContainsKey(key))
		{
			return;
		}
		m_registeredClientFields[key] = clientFormFieldRegistrationInfo;
		if (fld.TypeAsString == "File" && mode == SPControlMode.New)
		{
			m_newFolderFieldName = fld.InternalName;
		}
		if (fld.TypeAsString == "Attachments")
		{
			m_attachmentsFieldName = fld.InternalName;
		}
		if (fld.TypeAsString == "LookupMulti" && (mode == SPControlMode.New || mode == SPControlMode.Edit))
		{
			ScriptLink.Register(this, Page, "groupeditempicker.js", localizable: false);
		}
		if (fld.TypeAsString == "Note" && (mode == SPControlMode.New || mode == SPControlMode.Edit))
		{
			SPFieldMultiLineText sPFieldMultiLineText = fld as SPFieldMultiLineText;
			if (sPFieldMultiLineText != null && sPFieldMultiLineText.RichTextMode == SPRichTextMode.Compatible)
			{
				m_rteFields = true;
			}
			else if (sPFieldMultiLineText != null && sPFieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml)
			{
				m_rteEnhancedFields = true;
			}
		}
		if ((fld.TypeAsString == "User" || fld.TypeAsString == "UserMulti") && mode != SPControlMode.Display)
		{
			ScriptLink.RegisterOnDemand(this, Page, "autofill.js", localizable: false);
			ScriptLink.RegisterOnDemand(this, Page, "clientpeoplepicker.js", localizable: false);
		}
		if (fld.TypeAsString == "DateTime" && mode != SPControlMode.Display)
		{
			ScriptLink.Register(this, Page, "datepicker.js", localizable: false);
		}
	}

	internal bool ClientControlRegistered(string fieldName, SPControlMode mode)
	{
		if (string.IsNullOrEmpty(fieldName) || mode == SPControlMode.Invalid)
		{
			return false;
		}
		return m_registeredClientFields.ContainsKey(fieldName + mode);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Validators.Add(this);
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureRteOnLoad();
		if (!ProcessFormPostback)
		{
			return;
		}
		foreach (ClientFormFieldRegistrationInfo value3 in m_registeredClientFields.Values)
		{
			if (value3.Mode == SPControlMode.Display || value3.Field.TypeAsString == "Attachments")
			{
				continue;
			}
			SPField field = value3.Field;
			string internalName = field.InternalName;
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, m_clientKeyPrefix + internalName, SPRequestParameterSource.Form);
			if (value == null)
			{
				continue;
			}
			try
			{
				m_allClientPostbackValues[internalName] = value;
				object obj = field.ValidateAndParseValue(m_listItem, value);
				SPItem item = m_item;
				object value2 = (m_allClientValidatedValues[internalName] = obj);
				item[internalName] = value2;
			}
			catch (Exception ex)
			{
				if (ValidateFormSubmission)
				{
					RegisterServerValidationFailure(internalName, ex.Message, itemUpdateFailure: false);
					if (ex is SPFieldUserValidationException ex2)
					{
						m_allClientValidatedValues[internalName] = ex2.Entities;
					}
				}
			}
		}
		ProcessAdditionalListItemFields();
	}

	private void ProcessAdditionalListItemFields()
	{
		if (UpdateListItemVersion)
		{
			string name = m_clientKeyPrefix + "owshiddenversion";
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, name, SPRequestParameterSource.Form);
			if (!string.IsNullOrEmpty(value))
			{
				SPItem item = m_item;
				string value2 = (m_allClientPostbackValues["owshiddenversion"] = value);
				item["owshiddenversion"] = value2;
			}
		}
		if (m_listItem != null && !string.IsNullOrEmpty(m_attachmentsFieldName) && m_list.EnableAttachments && m_list.BaseType != SPBaseType.DocumentLibrary)
		{
			HttpFileCollection files = Context.Request.Files;
			string value3 = SPRequestParameterUtility.GetValue<string>(Context.Request, "attachmentsToBeRemovedFromServer", SPRequestParameterSource.Form);
			try
			{
				m_attachmentModified = SPUtility.ProcessAttachmentUpload(m_list, m_listItem, files, value3);
			}
			catch (InvalidOperationException ex)
			{
				m_formContext.NonFatalError = ex.Message;
			}
		}
	}

	private void RegisterServerValidationFailure(string fieldName, string failure, bool itemUpdateFailure)
	{
		if (!m_allServerValidationFailures.ContainsKey(fieldName))
		{
			m_allServerValidationFailures[fieldName] = failure;
			if (itemUpdateFailure)
			{
				m_serverValidationFailureUpdateFailure[fieldName] = true;
			}
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (m_registeredClientFields.Count != 0)
		{
			if (PureCSRForm)
			{
				output.WriteLine("<div id='" + m_uniqueId + "ClientFormTopContainer'></div>");
			}
			output.WriteLine("<div id='" + m_uniqueId + "ClientFormPlaceholder'></div>");
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (m_registeredClientFields.Count != 0)
		{
			if (!string.IsNullOrWhiteSpace(AllJSLinkFiles))
			{
				ScriptLink.RegisterEachJSLink(this, Page, AllJSLinkFiles);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.MaxJsonLength = MaxJsonLength;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var ");
			stringBuilder.Append(m_uniqueId);
			stringBuilder.Append("FormCtx = ");
			stringBuilder.Append(EncodeUpperCharacters(javaScriptSerializer.Serialize(AllFormData)));
			stringBuilder.Append(";");
			stringBuilder.Append("SPClientForms.ClientFormManager.RegisterClientForm('");
			stringBuilder.Append(m_uniqueId);
			stringBuilder.Append("');");
			stringBuilder.Append("var form = SPClientForms.ClientFormManager.GetClientForm('");
			stringBuilder.Append(m_uniqueId);
			stringBuilder.Append("'); if (form != null) form.RenderClientForm();");
			string key = m_uniqueId + "RegisterClientForm";
			SPPageContentManager.RegisterStartupScript(this, typeof(ClientFormManager), key, stringBuilder.ToString());
		}
	}

	private string EncodeUpperCharacters(string inputStr)
	{
		if (string.IsNullOrEmpty(inputStr))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < inputStr.Length; i++)
		{
			if (inputStr[i] > '\u007f')
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\\u{0:x4}", new object[1] { (int)inputStr[i] });
			}
			else
			{
				stringBuilder.Append(inputStr[i]);
			}
		}
		return stringBuilder.ToString();
	}

	private object GetCurrentFieldValue(SPField fld, SPControlMode fldMode)
	{
		string internalName = fld.InternalName;
		if (fld is SPFieldUser)
		{
			if (m_allServerValidationFailures.ContainsKey(internalName) && !m_serverValidationFailureUpdateFailure.ContainsKey(internalName))
			{
				return m_allClientValidatedValues[internalName];
			}
			if (m_allClientValidatedValues.ContainsKey(internalName))
			{
				SPFieldUserValueCollection users = m_allClientValidatedValues[internalName] as SPFieldUserValueCollection;
				return ClientPeoplePicker.PickerEntityListFromUserCollection(users);
			}
		}
		if (m_allServerValidationFailures.ContainsKey(internalName))
		{
			return m_allClientPostbackValues[internalName];
		}
		if (fld.Type == SPFieldType.File && (fldMode == SPControlMode.New || fldMode == SPControlMode.Edit) && m_item is SPListItem { FileSystemObjectType: SPFileSystemObjectType.Folder } sPListItem)
		{
			return sPListItem.Name;
		}
		return fld.GetFieldValueForClientRender(m_item, fldMode);
	}

	private SPControlMode GetCurrentFieldMode(SPControlMode mode)
	{
		if (mode == SPControlMode.New && ProcessFormPostback)
		{
			return SPControlMode.Edit;
		}
		return mode;
	}

	private void CompileAllServerValidationErrors()
	{
		if (m_formContext.UniqueFieldsWithDuplicateValues != null && m_formContext.UniqueFieldsWithDuplicateValues.Count > 0)
		{
			string failure = SPResource.GetString(CultureInfo.CurrentCulture, "HasDuplicatesFormErrorMessage");
			foreach (Guid uniqueFieldsWithDuplicateValue in m_formContext.UniqueFieldsWithDuplicateValues)
			{
				SPField fieldById = m_itemContext.Fields.GetFieldById(uniqueFieldsWithDuplicateValue, bThrowException: false);
				if (fieldById != null)
				{
					RegisterServerValidationFailure(fieldById.InternalName, failure, itemUpdateFailure: true);
				}
			}
		}
		ICollection<SPListDataValidationException.SPFailure> fieldValidationFailures = m_formContext.FieldValidationFailures;
		if (fieldValidationFailures == null || fieldValidationFailures.Count <= 0)
		{
			return;
		}
		foreach (SPListDataValidationException.SPFailure item in fieldValidationFailures)
		{
			SPField fieldByInternalName = m_itemContext.Fields.GetFieldByInternalName(item.Name);
			if (fieldByInternalName != null)
			{
				RegisterServerValidationFailure(fieldByInternalName.InternalName, item.Message, itemUpdateFailure: true);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Validate()
	{
		IsValid = !HasServerValidationFailures;
	}

	private void EnsureRteOnLoad()
	{
		if (!m_rteFields && !m_rteEnhancedFields)
		{
			return;
		}
		if (m_rteFields)
		{
			CssRegistration.Register(this, "forms.css");
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null)
		{
			current.TrimById("Ribbon.EditingTools.CPInsert.WebParts");
			if (SPPageStateControl.GetCurrent(Page) == null)
			{
				current.MakeRTETabsAvailable();
			}
			if (m_rteEnhancedFields)
			{
				current.CommandUIVisible = true;
			}
		}
		if (m_rteEnhancedFields)
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.UI.Rte.js", localizable: false, defer: true);
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.js", localizable: false, defer: true);
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.Runtime.js", localizable: false, defer: true);
			string hiddenFieldInitialValue = string.Empty;
			string text = "ms-rtedirtybit";
			if (Page != null && Page.IsPostBack)
			{
				hiddenFieldInitialValue = SPRequestParameterUtility.GetValue<string>(Context.Request, text, SPRequestParameterSource.Form) ?? string.Empty;
			}
			SPPageContentManager.RegisterHiddenField(Page, text, hiddenFieldInitialValue);
			SPUtility.SetRteRenderingFlag();
		}
	}
}
