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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D7A RID: 11642
	internal class ClientFormManager : SPControl, IValidator
	{
		// Token: 0x0601C36C RID: 115564 RVA: 0x0099D14C File Offset: 0x0099B34C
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
			this.m_web = itemContext.Web;
			this.m_list = itemContext.List;
			this.m_item = itemContext.Item;
			this.m_itemContext = itemContext;
			this.m_listItem = itemContext.ListItem;
			this.m_formContext = itemContext.FormContext;
			this.m_uniqueId = SPHttpUtility.HtmlEncode(uniqueId);
			this.m_mode = ((this.m_formContext != null) ? this.m_formContext.FormMode : SPControlMode.Invalid);
			if (this.m_web == null || this.m_list == null || this.m_item == null || this.m_formContext == null || this.m_mode == SPControlMode.Invalid)
			{
				throw new InvalidOperationException();
			}
			this.m_rteFields = (this.m_rteEnhancedFields = false);
			this.m_wpRenderMode = this.ListFormCSRRenderMode;
			this.m_clientKeyPrefix = "ClientFormPostBackValue_" + this.m_list.ID + "_";
			this.m_allClientPostbackValues = new Dictionary<string, string>();
			this.m_allClientValidatedValues = new Dictionary<string, object>();
			this.m_allServerValidationFailures = new Dictionary<string, string>();
			this.m_serverValidationFailureUpdateFailure = new Dictionary<string, bool>();
			this.m_registeredClientFields = new Dictionary<string, ClientFormManager.ClientFormFieldRegistrationInfo>();
		}

		// Token: 0x170092D5 RID: 37589
		// (get) Token: 0x0601C36E RID: 115566 RVA: 0x0099D2A2 File Offset: 0x0099B4A2
		// (set) Token: 0x0601C36D RID: 115565 RVA: 0x0099D291 File Offset: 0x0099B491
		public bool FormControlRequiringPostback
		{
			private get
			{
				return this.m_list.HasExternalDataSource || this.m_formContext.OnSaveHandler != null || !SPUtilityInternal.IsUserAuthenticated || this.m_postbackRequired;
			}
			set
			{
				if (!this.m_postbackRequired)
				{
					this.m_postbackRequired = value;
				}
			}
		}

		// Token: 0x170092D6 RID: 37590
		// (get) Token: 0x0601C36F RID: 115567 RVA: 0x0099D2CD File Offset: 0x0099B4CD
		internal Dictionary<string, ClientFormManager.ClientFormFieldRegistrationInfo> RegisteredClientFields
		{
			get
			{
				return this.m_registeredClientFields;
			}
		}

		// Token: 0x170092D7 RID: 37591
		// (get) Token: 0x0601C370 RID: 115568 RVA: 0x0099D2D5 File Offset: 0x0099B4D5
		internal bool HasServerValidationFailures
		{
			get
			{
				return this.m_allServerValidationFailures.Count > 0;
			}
		}

		// Token: 0x170092D8 RID: 37592
		// (get) Token: 0x0601C371 RID: 115569 RVA: 0x0099D2E5 File Offset: 0x0099B4E5
		// (set) Token: 0x0601C372 RID: 115570 RVA: 0x0099D2ED File Offset: 0x0099B4ED
		internal bool ListDataOnly { get; set; }

		// Token: 0x170092D9 RID: 37593
		// (get) Token: 0x0601C373 RID: 115571 RVA: 0x0099D2F8 File Offset: 0x0099B4F8
		internal string NewFolderName
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_newFolderFieldName) && this.m_allClientPostbackValues.ContainsKey(this.m_newFolderFieldName) && !string.IsNullOrEmpty(this.m_allClientPostbackValues[this.m_newFolderFieldName]))
				{
					return this.m_allClientPostbackValues[this.m_newFolderFieldName];
				}
				return string.Empty;
			}
		}

		// Token: 0x170092DA RID: 37594
		// (get) Token: 0x0601C374 RID: 115572 RVA: 0x0099D354 File Offset: 0x0099B554
		// (set) Token: 0x0601C375 RID: 115573 RVA: 0x0099D35C File Offset: 0x0099B55C
		internal string SubmitButtonID { get; set; }

		// Token: 0x170092DB RID: 37595
		// (get) Token: 0x0601C376 RID: 115574 RVA: 0x0099D365 File Offset: 0x0099B565
		private bool UpdateListItemVersion
		{
			get
			{
				return !this.m_formContext.FormPageInDesignMode && this.m_mode == SPControlMode.Edit && this.m_listItem != null && !this.m_listItem.HasExternalDataSource;
			}
		}

		// Token: 0x170092DC RID: 37596
		// (get) Token: 0x0601C377 RID: 115575 RVA: 0x0099D395 File Offset: 0x0099B595
		private CSRRenderMode ListFormCSRRenderMode
		{
			get
			{
				if (this.m_formContext.ListFormWP != null)
				{
					return this.m_formContext.ListFormWP.CSRRenderMode;
				}
				return CSRRenderMode.CSRCustomLayout;
			}
		}

		// Token: 0x170092DD RID: 37597
		// (get) Token: 0x0601C378 RID: 115576 RVA: 0x0099D3B6 File Offset: 0x0099B5B6
		// (set) Token: 0x0601C379 RID: 115577 RVA: 0x0099D3CB File Offset: 0x0099B5CB
		internal bool PureCSRForm
		{
			get
			{
				return this.m_pureCSRForm || this.m_wpRenderMode == CSRRenderMode.CSRCustomLayout;
			}
			set
			{
				this.m_pureCSRForm = value;
			}
		}

		// Token: 0x170092DE RID: 37598
		// (get) Token: 0x0601C37A RID: 115578 RVA: 0x0099D3D4 File Offset: 0x0099B5D4
		private bool ProcessFormPostback
		{
			get
			{
				return this.Page != null && this.Page.IsPostBack && !this.m_formContext.FormPageInDesignMode && this.Context != null && this.Context.Request != null && this.Context.Request.Form != null;
			}
		}

		// Token: 0x170092DF RID: 37599
		// (get) Token: 0x0601C37B RID: 115579 RVA: 0x0099D430 File Offset: 0x0099B630
		private Dictionary<string, object> ClientSubmitRedirectInfo
		{
			get
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["popUI"] = this.m_itemContext.IsPopUI;
				dictionary["redirectUrl"] = this.m_formContext.RedirectUrl;
				dictionary["listRootFolderUrl"] = this.m_list.RootFolderUrl;
				return dictionary;
			}
		}

		// Token: 0x170092E0 RID: 37600
		// (get) Token: 0x0601C37C RID: 115580 RVA: 0x0099D48C File Offset: 0x0099B68C
		private bool ValidateFormSubmission
		{
			get
			{
				if (this.m_validateFormSubmission == null)
				{
					this.m_validateFormSubmission = new bool?((this.m_mode == SPControlMode.Edit || this.m_mode == SPControlMode.New) && SPRequestParameterUtility.GetValue<string>(this.Context.Request, this.m_clientKeyPrefix + "SubmitClientForm", SPRequestParameterSource.Form) != null);
				}
				return this.m_validateFormSubmission.Value;
			}
		}

		// Token: 0x170092E1 RID: 37601
		// (get) Token: 0x0601C37D RID: 115581 RVA: 0x0099D4F8 File Offset: 0x0099B6F8
		internal string AllJSLinkFiles
		{
			get
			{
				if (this.m_jsLinkBuilder == null)
				{
					string text = "|";
					this.m_jsLinkBuilder = new StringBuilder();
					foreach (ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo in this.m_registeredClientFields.Values)
					{
						if (!string.IsNullOrEmpty(clientFormFieldRegistrationInfo.Field.JSLink))
						{
							if (this.m_jsLinkBuilder.Length > 0)
							{
								this.m_jsLinkBuilder.Append(text);
							}
							this.m_jsLinkBuilder.Append(clientFormFieldRegistrationInfo.Field.JSLink);
						}
					}
					if (this.m_itemContext.ContentType != null && !string.IsNullOrEmpty(this.m_itemContext.ContentType.JSLink))
					{
						if (this.m_jsLinkBuilder.Length > 0)
						{
							this.m_jsLinkBuilder.Append(text);
						}
						this.m_jsLinkBuilder.Append(this.m_itemContext.ContentType.JSLink);
					}
					if (this.m_formContext.Form != null && !string.IsNullOrEmpty(this.m_formContext.Form.JSLink))
					{
						if (this.m_jsLinkBuilder.Length > 0)
						{
							this.m_jsLinkBuilder.Append(text);
						}
						this.m_jsLinkBuilder.Append(this.m_formContext.Form.JSLink);
					}
					if (this.m_formContext.ListFormWP != null && !string.IsNullOrEmpty(this.m_formContext.ListFormWP.JSLink))
					{
						if (this.m_jsLinkBuilder.Length > 0)
						{
							this.m_jsLinkBuilder.Append(text);
						}
						this.m_jsLinkBuilder.Append(this.m_formContext.ListFormWP.JSLink);
					}
				}
				return this.m_jsLinkBuilder.ToString();
			}
		}

		// Token: 0x170092E2 RID: 37602
		// (get) Token: 0x0601C37E RID: 115582 RVA: 0x0099D6C8 File Offset: 0x0099B8C8
		internal ArrayList FieldValueCollection
		{
			get
			{
				if (this.m_fieldValueCollection != null)
				{
					return this.m_fieldValueCollection;
				}
				this.m_fieldValueCollection = new ArrayList();
				foreach (ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo in this.m_registeredClientFields.Values)
				{
					string internalName = clientFormFieldRegistrationInfo.Field.InternalName;
					if (this.m_allClientValidatedValues.ContainsKey(internalName))
					{
						if (internalName == "TaxKeyword" && clientFormFieldRegistrationInfo.Field.TypeAsString == "TaxonomyFieldTypeMulti")
						{
							Guid guid = new Guid("{1390a86a-23da-45f0-8efe-ef36edadfb39}");
							this.m_fieldValueCollection.Add(new Pair(clientFormFieldRegistrationInfo.Field, this.m_listItem[guid]));
						}
						else
						{
							this.m_fieldValueCollection.Add(new Pair(clientFormFieldRegistrationInfo.Field, this.m_allClientValidatedValues[internalName]));
						}
					}
				}
				return this.m_fieldValueCollection;
			}
		}

		// Token: 0x170092E3 RID: 37603
		// (get) Token: 0x0601C37F RID: 115583 RVA: 0x0099D7D4 File Offset: 0x0099B9D4
		internal Dictionary<string, object> AllFormData
		{
			get
			{
				if (this.m_allFormData == null)
				{
					this.m_allFormData = new Dictionary<string, object>();
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					Dictionary<string, SPControlMode> dictionary3 = new Dictionary<string, SPControlMode>();
					this.CompileAllServerValidationErrors();
					if (this.UpdateListItemVersion)
					{
						dictionary2["owshiddenversion"] = this.m_item["owshiddenversion"];
					}
					if (this.m_itemContext.ContentType != null)
					{
						dictionary2["ContentType"] = this.m_itemContext.ContentType.Name;
					}
					foreach (ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo in this.m_registeredClientFields.Values)
					{
						SPField field = clientFormFieldRegistrationInfo.Field;
						field.IsFormRendering = true;
						string internalName = field.InternalName;
						SPControlMode currentFieldMode = this.GetCurrentFieldMode(clientFormFieldRegistrationInfo.Mode);
						dictionary3[internalName] = currentFieldMode;
						if (this.m_formContext.CSRDefaultValuesCollection.ContainsKey(internalName))
						{
							dictionary2[internalName] = this.m_formContext.CSRDefaultValuesCollection[internalName];
						}
						else
						{
							try
							{
								object obj = this.GetCurrentFieldValue(field, currentFieldMode);
								if (!SPKillSwitch.IsActivated(ClientFormManager.FieldValueTooLongKillSwitch, "1/19/2017", "Prevent JSON serializer overflow if a field value is too long.") && obj is string && (obj as string).Length > 1048576)
								{
									string @string = SPResource.GetString("PickerTooLong", new object[0]);
									obj = "<span role=\"alert\" class=\"ms-formvalidation\">" + @string + "</span>";
									ULS.SendTraceTag(22298977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Concat(new object[]
									{
										"ClientFormManager: Field value for field ",
										internalName,
										" is too long. Length: ",
										(obj as string).Length
									}));
								}
								dictionary2[internalName] = obj;
							}
							catch (CannotConnectException ex)
							{
								if (this.m_list != null && this.m_list.HasExternalDataSource)
								{
									throw new SPException(ex.Message);
								}
							}
							catch (Exception)
							{
								dictionary2[internalName] = string.Empty;
							}
						}
						if (!this.ListDataOnly)
						{
							try
							{
								dictionary[internalName] = field.GetJsonClientFormFieldSchema(currentFieldMode);
							}
							catch (Exception)
							{
								dictionary[internalName] = new Dictionary<string, object>();
							}
						}
					}
					this.m_allFormData["ListData"] = dictionary2;
					if (!this.ListDataOnly)
					{
						this.m_allFormData["ListSchema"] = dictionary;
						this.m_allFormData["FormControlMode"] = this.m_mode;
						this.m_allFormData["FieldControlModes"] = dictionary3;
						this.m_allFormData["WebAttributes"] = this.m_web.ClientFormWebData;
						this.m_allFormData["ItemAttributes"] = this.m_item.ClientFormItemData;
						this.m_allFormData["ListAttributes"] = this.m_list.ClientFormListData;
						if (!string.IsNullOrEmpty(this.m_formContext.CSRFormInitialFocusFieldName))
						{
							this.m_allFormData["InitialFocus"] = this.m_formContext.CSRFormInitialFocusFieldName;
						}
						if (this.HasServerValidationFailures)
						{
							this.m_allFormData["ValidationErrors"] = this.m_allServerValidationFailures;
						}
						this.m_allFormData["CSRCustomLayout"] = this.PureCSRForm;
						this.m_allFormData["PostBackRequired"] = this.FormControlRequiringPostback;
						this.m_allFormData["PreviousPostBackHandled"] = this.ProcessFormPostback;
						this.m_allFormData["UploadMode"] = this.m_formContext.UploadMode;
						if (!this.FormControlRequiringPostback && this.m_mode != SPControlMode.Display)
						{
							this.m_allFormData["RedirectInfo"] = this.ClientSubmitRedirectInfo;
						}
						this.m_allFormData["SubmitButtonID"] = this.SubmitButtonID;
						if (this.m_mode == SPControlMode.New)
						{
							this.m_allFormData["NewItemRootFolder"] = this.m_itemContext.RootFolderUrl;
						}
						if (this.m_itemContext.ContentType != null)
						{
							this.m_allFormData["ItemContentTypeName"] = this.m_itemContext.ContentType.Name;
							this.m_allFormData["ItemContentTypeId"] = this.m_itemContext.ContentType.Id.ToString();
						}
						if (this.m_attachmentModified)
						{
							this.m_allFormData["AttachmentWarningMessage"] = SPResource.GetString(CultureInfo.CurrentUICulture, "AttachmentFieldUpdatesNotAllowed", new object[0]);
						}
					}
				}
				return this.m_allFormData;
			}
		}

		// Token: 0x170092E4 RID: 37604
		// (get) Token: 0x0601C380 RID: 115584 RVA: 0x0099DD60 File Offset: 0x0099BF60
		private static int MaxJsonLength
		{
			get
			{
				if (ClientFormManager.m_maxJsonLength > 0)
				{
					return ClientFormManager.m_maxJsonLength;
				}
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						Configuration configuration = WebConfigurationManager.OpenWebConfiguration("/");
						ULS.SendTraceTag(579130718U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ClientFormManager: Reading maxJsonLength from web.config {0}.", new object[] { configuration.FilePath });
						ScriptingJsonSerializationSection scriptingJsonSerializationSection = configuration.GetSection("system.web.extensions/scripting/webServices/jsonSerialization") as ScriptingJsonSerializationSection;
						ClientFormManager.m_maxJsonLength = scriptingJsonSerializationSection.MaxJsonLength;
						ULS.SendTraceTag(579130717U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ClientFormManager: Reading maxJsonLength from web.config successfully, value:{0}.", new object[] { ClientFormManager.m_maxJsonLength });
					});
				}
				catch (Exception ex)
				{
					ClientFormManager.m_maxJsonLength = 2097152;
					ULS.SendTraceTag(579130716U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientFormManager: A failure occurred while reading maxJsonLength from web.config, will use the default value {0}. Error:{1}", new object[]
					{
						ClientFormManager.m_maxJsonLength,
						ex.ToString()
					});
				}
				return ClientFormManager.m_maxJsonLength;
			}
		}

		// Token: 0x0601C381 RID: 115585 RVA: 0x0099DDF8 File Offset: 0x0099BFF8
		internal void RegisterFormField(SPField field)
		{
			ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo = new ClientFormManager.ClientFormFieldRegistrationInfo(field, SPContext.Current.FormContext.FormMode);
			this.m_registeredClientFields[clientFormFieldRegistrationInfo.ToString()] = clientFormFieldRegistrationInfo;
		}

		// Token: 0x0601C382 RID: 115586 RVA: 0x0099DE30 File Offset: 0x0099C030
		public void RegisterFormField(SPField fld, SPControlMode mode)
		{
			if (fld == null || mode == SPControlMode.Invalid)
			{
				return;
			}
			if (fld.HasClientFieldTemplate)
			{
				ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo = new ClientFormManager.ClientFormFieldRegistrationInfo(fld, mode);
				string text = clientFormFieldRegistrationInfo.ToString();
				Guid guid = new Guid("7112b37d-e73c-454e-bd4c-7e93e5c6878a");
				if (!SPKillSwitch.IsActivated(guid, "11/2/2015", "avoidDuplicateRegKeys") && this.m_registeredClientFields.ContainsKey(text))
				{
					return;
				}
				this.m_registeredClientFields[text] = clientFormFieldRegistrationInfo;
				if (fld.TypeAsString == "File" && mode == SPControlMode.New)
				{
					this.m_newFolderFieldName = fld.InternalName;
				}
				if (fld.TypeAsString == "Attachments")
				{
					this.m_attachmentsFieldName = fld.InternalName;
				}
				if (fld.TypeAsString == "LookupMulti" && (mode == SPControlMode.New || mode == SPControlMode.Edit))
				{
					ScriptLink.Register(this, this.Page, "groupeditempicker.js", false);
				}
				if (fld.TypeAsString == "Note" && (mode == SPControlMode.New || mode == SPControlMode.Edit))
				{
					SPFieldMultiLineText spfieldMultiLineText = fld as SPFieldMultiLineText;
					if (spfieldMultiLineText != null && spfieldMultiLineText.RichTextMode == SPRichTextMode.Compatible)
					{
						this.m_rteFields = true;
					}
					else if (spfieldMultiLineText != null && spfieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml)
					{
						this.m_rteEnhancedFields = true;
					}
				}
				if ((fld.TypeAsString == "User" || fld.TypeAsString == "UserMulti") && mode != SPControlMode.Display)
				{
					ScriptLink.RegisterOnDemand(this, this.Page, "autofill.js", false);
					ScriptLink.RegisterOnDemand(this, this.Page, "clientpeoplepicker.js", false);
				}
				if (fld.TypeAsString == "DateTime" && mode != SPControlMode.Display)
				{
					ScriptLink.Register(this, this.Page, "datepicker.js", false);
				}
			}
		}

		// Token: 0x0601C383 RID: 115587 RVA: 0x0099DFC0 File Offset: 0x0099C1C0
		internal bool ClientControlRegistered(string fieldName, SPControlMode mode)
		{
			return !string.IsNullOrEmpty(fieldName) && mode != SPControlMode.Invalid && this.m_registeredClientFields.ContainsKey(fieldName + mode.ToString());
		}

		// Token: 0x0601C384 RID: 115588 RVA: 0x0099DFEB File Offset: 0x0099C1EB
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Validators.Add(this);
		}

		// Token: 0x0601C385 RID: 115589 RVA: 0x0099E008 File Offset: 0x0099C208
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureRteOnLoad();
			if (!this.ProcessFormPostback)
			{
				return;
			}
			foreach (ClientFormManager.ClientFormFieldRegistrationInfo clientFormFieldRegistrationInfo in this.m_registeredClientFields.Values)
			{
				if (clientFormFieldRegistrationInfo.Mode != SPControlMode.Display && !(clientFormFieldRegistrationInfo.Field.TypeAsString == "Attachments"))
				{
					SPField field = clientFormFieldRegistrationInfo.Field;
					string internalName = field.InternalName;
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, this.m_clientKeyPrefix + internalName, SPRequestParameterSource.Form);
					if (value != null)
					{
						try
						{
							this.m_allClientPostbackValues[internalName] = value;
							object obj = field.ValidateAndParseValue(this.m_listItem, value);
							this.m_item[internalName] = (this.m_allClientValidatedValues[internalName] = obj);
						}
						catch (Exception ex)
						{
							if (this.ValidateFormSubmission)
							{
								this.RegisterServerValidationFailure(internalName, ex.Message, false);
								SPFieldUserValidationException ex2 = ex as SPFieldUserValidationException;
								if (ex2 != null)
								{
									this.m_allClientValidatedValues[internalName] = ex2.Entities;
								}
							}
						}
					}
				}
			}
			this.ProcessAdditionalListItemFields();
		}

		// Token: 0x0601C386 RID: 115590 RVA: 0x0099E150 File Offset: 0x0099C350
		private void ProcessAdditionalListItemFields()
		{
			if (this.UpdateListItemVersion)
			{
				string text = this.m_clientKeyPrefix + "owshiddenversion";
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, text, SPRequestParameterSource.Form);
				if (!string.IsNullOrEmpty(value))
				{
					this.m_item["owshiddenversion"] = (this.m_allClientPostbackValues["owshiddenversion"] = value);
				}
			}
			if (this.m_listItem != null && !string.IsNullOrEmpty(this.m_attachmentsFieldName) && this.m_list.EnableAttachments && this.m_list.BaseType != SPBaseType.DocumentLibrary)
			{
				HttpFileCollection files = this.Context.Request.Files;
				string value2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "attachmentsToBeRemovedFromServer", SPRequestParameterSource.Form);
				try
				{
					this.m_attachmentModified = SPUtility.ProcessAttachmentUpload(this.m_list, this.m_listItem, files, value2);
				}
				catch (InvalidOperationException ex)
				{
					this.m_formContext.NonFatalError = ex.Message;
				}
			}
		}

		// Token: 0x0601C387 RID: 115591 RVA: 0x0099E254 File Offset: 0x0099C454
		private void RegisterServerValidationFailure(string fieldName, string failure, bool itemUpdateFailure)
		{
			if (!this.m_allServerValidationFailures.ContainsKey(fieldName))
			{
				this.m_allServerValidationFailures[fieldName] = failure;
				if (itemUpdateFailure)
				{
					this.m_serverValidationFailureUpdateFailure[fieldName] = true;
				}
			}
		}

		// Token: 0x0601C388 RID: 115592 RVA: 0x0099E284 File Offset: 0x0099C484
		protected override void Render(HtmlTextWriter output)
		{
			if (this.m_registeredClientFields.Count == 0)
			{
				return;
			}
			if (this.PureCSRForm)
			{
				output.WriteLine("<div id='" + this.m_uniqueId + "ClientFormTopContainer'></div>");
			}
			output.WriteLine("<div id='" + this.m_uniqueId + "ClientFormPlaceholder'></div>");
		}

		// Token: 0x0601C389 RID: 115593 RVA: 0x0099E2E0 File Offset: 0x0099C4E0
		protected override void OnPreRender(EventArgs e)
		{
			if (this.m_registeredClientFields.Count == 0)
			{
				return;
			}
			if (!string.IsNullOrWhiteSpace(this.AllJSLinkFiles))
			{
				ScriptLink.RegisterEachJSLink(this, this.Page, this.AllJSLinkFiles);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.MaxJsonLength = ClientFormManager.MaxJsonLength;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var ");
			stringBuilder.Append(this.m_uniqueId);
			stringBuilder.Append("FormCtx = ");
			stringBuilder.Append(this.EncodeUpperCharacters(javaScriptSerializer.Serialize(this.AllFormData)));
			stringBuilder.Append(";");
			stringBuilder.Append("SPClientForms.ClientFormManager.RegisterClientForm('");
			stringBuilder.Append(this.m_uniqueId);
			stringBuilder.Append("');");
			stringBuilder.Append("var form = SPClientForms.ClientFormManager.GetClientForm('");
			stringBuilder.Append(this.m_uniqueId);
			stringBuilder.Append("'); if (form != null) form.RenderClientForm();");
			string text = this.m_uniqueId + "RegisterClientForm";
			SPPageContentManager.RegisterStartupScript(this, typeof(ClientFormManager), text, stringBuilder.ToString());
		}

		// Token: 0x0601C38A RID: 115594 RVA: 0x0099E3F0 File Offset: 0x0099C5F0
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
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\\u{0:x4}", new object[] { (int)inputStr[i] });
				}
				else
				{
					stringBuilder.Append(inputStr[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601C38B RID: 115595 RVA: 0x0099E46C File Offset: 0x0099C66C
		private object GetCurrentFieldValue(SPField fld, SPControlMode fldMode)
		{
			string internalName = fld.InternalName;
			if (fld is SPFieldUser)
			{
				if (this.m_allServerValidationFailures.ContainsKey(internalName) && !this.m_serverValidationFailureUpdateFailure.ContainsKey(internalName))
				{
					return this.m_allClientValidatedValues[internalName];
				}
				if (this.m_allClientValidatedValues.ContainsKey(internalName))
				{
					SPFieldUserValueCollection spfieldUserValueCollection = this.m_allClientValidatedValues[internalName] as SPFieldUserValueCollection;
					return ClientPeoplePicker.PickerEntityListFromUserCollection(spfieldUserValueCollection);
				}
			}
			if (this.m_allServerValidationFailures.ContainsKey(internalName))
			{
				return this.m_allClientPostbackValues[internalName];
			}
			if (fld.Type == SPFieldType.File && (fldMode == SPControlMode.New || fldMode == SPControlMode.Edit))
			{
				SPListItem splistItem = this.m_item as SPListItem;
				if (splistItem != null && splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					return splistItem.Name;
				}
			}
			return fld.GetFieldValueForClientRender(this.m_item, fldMode);
		}

		// Token: 0x0601C38C RID: 115596 RVA: 0x0099E531 File Offset: 0x0099C731
		private SPControlMode GetCurrentFieldMode(SPControlMode mode)
		{
			if (mode == SPControlMode.New && this.ProcessFormPostback)
			{
				return SPControlMode.Edit;
			}
			return mode;
		}

		// Token: 0x0601C38D RID: 115597 RVA: 0x0099E544 File Offset: 0x0099C744
		private void CompileAllServerValidationErrors()
		{
			if (this.m_formContext.UniqueFieldsWithDuplicateValues != null && this.m_formContext.UniqueFieldsWithDuplicateValues.Count > 0)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentCulture, "HasDuplicatesFormErrorMessage", new object[0]);
				foreach (Guid guid in this.m_formContext.UniqueFieldsWithDuplicateValues)
				{
					SPField fieldById = this.m_itemContext.Fields.GetFieldById(guid, false);
					if (fieldById != null)
					{
						this.RegisterServerValidationFailure(fieldById.InternalName, @string, true);
					}
				}
			}
			ICollection<SPListDataValidationException.SPFailure> fieldValidationFailures = this.m_formContext.FieldValidationFailures;
			if (fieldValidationFailures != null && fieldValidationFailures.Count > 0)
			{
				foreach (SPListDataValidationException.SPFailure spfailure in fieldValidationFailures)
				{
					SPField fieldByInternalName = this.m_itemContext.Fields.GetFieldByInternalName(spfailure.Name);
					if (fieldByInternalName != null)
					{
						this.RegisterServerValidationFailure(fieldByInternalName.InternalName, spfailure.Message, true);
					}
				}
			}
		}

		// Token: 0x170092E5 RID: 37605
		// (get) Token: 0x0601C38E RID: 115598 RVA: 0x0099E674 File Offset: 0x0099C874
		// (set) Token: 0x0601C38F RID: 115599 RVA: 0x0099E67C File Offset: 0x0099C87C
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get;
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set;
		}

		// Token: 0x170092E6 RID: 37606
		// (get) Token: 0x0601C390 RID: 115600 RVA: 0x0099E685 File Offset: 0x0099C885
		// (set) Token: 0x0601C391 RID: 115601 RVA: 0x0099E68D File Offset: 0x0099C88D
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get;
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set;
		}

		// Token: 0x0601C392 RID: 115602 RVA: 0x0099E696 File Offset: 0x0099C896
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Validate()
		{
			this.IsValid = !this.HasServerValidationFailures;
		}

		// Token: 0x0601C393 RID: 115603 RVA: 0x0099E6A8 File Offset: 0x0099C8A8
		private void EnsureRteOnLoad()
		{
			if (!this.m_rteFields && !this.m_rteEnhancedFields)
			{
				return;
			}
			if (this.m_rteFields)
			{
				CssRegistration.Register(this, "forms.css");
			}
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null)
			{
				current.TrimById("Ribbon.EditingTools.CPInsert.WebParts");
				if (SPPageStateControl.GetCurrent(this.Page) == null)
				{
					current.MakeRTETabsAvailable();
				}
				if (this.m_rteEnhancedFields)
				{
					current.CommandUIVisible = true;
				}
			}
			if (this.m_rteEnhancedFields)
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.UI.Rte.js", false, true);
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.js", false, true);
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.Runtime.js", false, true);
				string text = string.Empty;
				string text2 = "ms-rtedirtybit";
				if (this.Page != null && this.Page.IsPostBack)
				{
					text = SPRequestParameterUtility.GetValue<string>(this.Context.Request, text2, SPRequestParameterSource.Form) ?? string.Empty;
				}
				SPPageContentManager.RegisterHiddenField(this.Page, text2, text);
				SPUtility.SetRteRenderingFlag();
			}
		}

		// Token: 0x0401782B RID: 96299
		private const int MAX_FIELD_VALUE_LENGTH = 1048576;

		// Token: 0x0401782C RID: 96300
		private const int DEFAULT_MAX_JSON_LENGTH = 2097152;

		// Token: 0x0401782D RID: 96301
		private bool m_rteFields;

		// Token: 0x0401782E RID: 96302
		private bool m_rteEnhancedFields;

		// Token: 0x0401782F RID: 96303
		private StringBuilder m_jsLinkBuilder;

		// Token: 0x04017830 RID: 96304
		private bool m_pureCSRForm;

		// Token: 0x04017831 RID: 96305
		private CSRRenderMode m_wpRenderMode;

		// Token: 0x04017832 RID: 96306
		private bool m_postbackRequired;

		// Token: 0x04017833 RID: 96307
		private string m_clientKeyPrefix;

		// Token: 0x04017834 RID: 96308
		private string m_newFolderFieldName;

		// Token: 0x04017835 RID: 96309
		private bool m_attachmentModified;

		// Token: 0x04017836 RID: 96310
		private string m_attachmentsFieldName;

		// Token: 0x04017837 RID: 96311
		private bool? m_validateFormSubmission;

		// Token: 0x04017838 RID: 96312
		private SPWeb m_web;

		// Token: 0x04017839 RID: 96313
		private SPList m_list;

		// Token: 0x0401783A RID: 96314
		private SPItem m_item;

		// Token: 0x0401783B RID: 96315
		private SPListItem m_listItem;

		// Token: 0x0401783C RID: 96316
		private SPControlMode m_mode;

		// Token: 0x0401783D RID: 96317
		private SPContext m_itemContext;

		// Token: 0x0401783E RID: 96318
		private SPFormContext m_formContext;

		// Token: 0x0401783F RID: 96319
		private string m_uniqueId;

		// Token: 0x04017840 RID: 96320
		private ArrayList m_fieldValueCollection;

		// Token: 0x04017841 RID: 96321
		private Dictionary<string, object> m_allFormData;

		// Token: 0x04017842 RID: 96322
		private Dictionary<string, string> m_allClientPostbackValues;

		// Token: 0x04017843 RID: 96323
		private Dictionary<string, object> m_allClientValidatedValues;

		// Token: 0x04017844 RID: 96324
		private Dictionary<string, string> m_allServerValidationFailures;

		// Token: 0x04017845 RID: 96325
		private Dictionary<string, bool> m_serverValidationFailureUpdateFailure;

		// Token: 0x04017846 RID: 96326
		private Dictionary<string, ClientFormManager.ClientFormFieldRegistrationInfo> m_registeredClientFields;

		// Token: 0x04017847 RID: 96327
		private static int m_maxJsonLength;

		// Token: 0x04017848 RID: 96328
		private static readonly Guid FieldValueTooLongKillSwitch = new Guid("aa10a8e4-c492-4fe1-9313-582d87dec1bd");

		// Token: 0x02002D7B RID: 11643
		internal class ClientFormFieldRegistrationInfo
		{
			// Token: 0x0601C396 RID: 115606 RVA: 0x0099E7BC File Offset: 0x0099C9BC
			internal ClientFormFieldRegistrationInfo(SPField field, SPControlMode controlMode)
			{
				if (field == null)
				{
					throw new ArgumentNullException("field");
				}
				if (controlMode == SPControlMode.Invalid)
				{
					throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "RenderListFormInvalidControlMode", new object[0]));
				}
				this.Field = field;
				this.Mode = controlMode;
			}

			// Token: 0x170092E7 RID: 37607
			// (get) Token: 0x0601C397 RID: 115607 RVA: 0x0099E809 File Offset: 0x0099CA09
			// (set) Token: 0x0601C398 RID: 115608 RVA: 0x0099E811 File Offset: 0x0099CA11
			internal SPField Field { get; set; }

			// Token: 0x170092E8 RID: 37608
			// (get) Token: 0x0601C399 RID: 115609 RVA: 0x0099E81A File Offset: 0x0099CA1A
			// (set) Token: 0x0601C39A RID: 115610 RVA: 0x0099E822 File Offset: 0x0099CA22
			internal SPControlMode Mode { get; set; }

			// Token: 0x0601C39B RID: 115611 RVA: 0x0099E82B File Offset: 0x0099CA2B
			public override string ToString()
			{
				return this.Field.InternalName + this.Mode.ToString();
			}
		}
	}
}
