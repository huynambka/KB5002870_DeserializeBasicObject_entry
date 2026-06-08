using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002202 RID: 8706
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class BaseFieldControl : FieldMetadata, IValidator
	{
		// Token: 0x17006592 RID: 26002
		// (get) Token: 0x060155EF RID: 87535 RVA: 0x008390CC File Offset: 0x008372CC
		// (set) Token: 0x060155F0 RID: 87536 RVA: 0x008390CF File Offset: 0x008372CF
		public virtual object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17006593 RID: 26003
		// (get) Token: 0x060155F1 RID: 87537 RVA: 0x008390D1 File Offset: 0x008372D1
		// (set) Token: 0x060155F2 RID: 87538 RVA: 0x008390D9 File Offset: 0x008372D9
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_fIsValid;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_fIsValid = value;
			}
		}

		// Token: 0x17006594 RID: 26004
		// (get) Token: 0x060155F3 RID: 87539 RVA: 0x008390E2 File Offset: 0x008372E2
		// (set) Token: 0x060155F4 RID: 87540 RVA: 0x008390EA File Offset: 0x008372EA
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_errorMessage;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x17006595 RID: 26005
		// (get) Token: 0x060155F5 RID: 87541 RVA: 0x008390F3 File Offset: 0x008372F3
		// (set) Token: 0x060155F6 RID: 87542 RVA: 0x008390FB File Offset: 0x008372FB
		public virtual string InputFieldLabel
		{
			get
			{
				return this.m_inputFieldLabel;
			}
			set
			{
				this.m_inputFieldLabel = value;
			}
		}

		// Token: 0x17006596 RID: 26006
		// (get) Token: 0x060155F7 RID: 87543 RVA: 0x00839104 File Offset: 0x00837304
		// (set) Token: 0x060155F8 RID: 87544 RVA: 0x0083910C File Offset: 0x0083730C
		public bool DisableInputFieldLabel
		{
			get
			{
				return this.m_disableInputFieldLabel;
			}
			set
			{
				this.m_disableInputFieldLabel = value;
			}
		}

		// Token: 0x17006597 RID: 26007
		// (get) Token: 0x060155F9 RID: 87545 RVA: 0x00839118 File Offset: 0x00837318
		internal string FieldTitle
		{
			get
			{
				if (this.Field.Required && this.Web != null)
				{
					return this.Field.Title + " " + SPUtility.GetLocalizedString("$Resources:core,RequiredField;", "core", this.Web.Language);
				}
				return this.Field.Title;
			}
		}

		// Token: 0x17006598 RID: 26008
		// (get) Token: 0x060155FA RID: 87546 RVA: 0x00839175 File Offset: 0x00837375
		protected virtual bool AllowFirstFocus
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006599 RID: 26009
		// (get) Token: 0x060155FB RID: 87547 RVA: 0x00839178 File Offset: 0x00837378
		protected bool IsFieldValueCached
		{
			get
			{
				return this.m_bIsFieldValueCached;
			}
		}

		// Token: 0x1700659A RID: 26010
		// (get) Token: 0x060155FC RID: 87548 RVA: 0x00839180 File Offset: 0x00837380
		public virtual bool IsInDesignTimeMode
		{
			get
			{
				return SPContext.Current != null && SPContext.Current.IsDesignTime;
			}
		}

		// Token: 0x1700659B RID: 26011
		// (get) Token: 0x060155FD RID: 87549 RVA: 0x00839195 File Offset: 0x00837395
		protected bool IsInInlineEditMode
		{
			get
			{
				return BaseFieldControl.IsInlineEditMode(this);
			}
		}

		// Token: 0x060155FE RID: 87550 RVA: 0x008391A0 File Offset: 0x008373A0
		internal static bool IsInlineEditMode(Control ctrl)
		{
			while (ctrl != null && !(ctrl is HtmlForm))
			{
				XsltListViewWebPart xsltListViewWebPart = ctrl as XsltListViewWebPart;
				if (xsltListViewWebPart != null)
				{
					return xsltListViewWebPart.AutoMode;
				}
				ctrl = ctrl.Parent;
			}
			return false;
		}

		// Token: 0x1700659C RID: 26012
		// (get) Token: 0x060155FF RID: 87551 RVA: 0x008391D4 File Offset: 0x008373D4
		// (set) Token: 0x06015600 RID: 87552 RVA: 0x008391DC File Offset: 0x008373DC
		protected bool CanCacheRenderedFieldValue
		{
			get
			{
				return this.m_bCanCache;
			}
			set
			{
				this.m_bCanCache = value;
			}
		}

		// Token: 0x1700659D RID: 26013
		// (get) Token: 0x06015601 RID: 87553 RVA: 0x008391E8 File Offset: 0x008373E8
		// (set) Token: 0x06015602 RID: 87554 RVA: 0x00839340 File Offset: 0x00837540
		public virtual object ItemFieldValue
		{
			get
			{
				if (this.Field == null)
				{
					return null;
				}
				if (base.ControlMode == SPControlMode.New)
				{
					return this.Field.DefaultValueTyped;
				}
				if (base.ItemContext.ListItemVersion != null)
				{
					try
					{
						return base.ItemContext.ListItemVersion[this.Field.InternalName];
					}
					catch (ArgumentException)
					{
						return null;
					}
				}
				if (base.Item != null)
				{
					try
					{
						SPListItem splistItem = base.Item as SPListItem;
						if (splistItem != null && base.ItemId == 0 && !splistItem.HasExternalDataSource)
						{
							return this.Field.PreviewValueTyped;
						}
						object obj = base.Item[this.Field.InternalName];
						if (base.ItemContext != null && base.ItemContext.FormContext != null && base.ItemContext.FormContext.UploadMode)
						{
							if (obj == null)
							{
								return this.Field.DefaultValueTyped;
							}
							SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
							if (spfieldLookup != null && spfieldLookup.AllowMultipleValues)
							{
								if (!this.Field.HasValue(obj))
								{
									object defaultValueTyped = this.Field.DefaultValueTyped;
									if (defaultValueTyped != null)
									{
										obj = defaultValueTyped;
									}
								}
								return obj;
							}
						}
						return obj;
					}
					catch (ArgumentException)
					{
						return null;
					}
				}
				return null;
			}
			set
			{
				base.Item[this.Field.InternalName] = value;
			}
		}

		// Token: 0x1700659E RID: 26014
		// (get) Token: 0x06015603 RID: 87555 RVA: 0x00839359 File Offset: 0x00837559
		// (set) Token: 0x06015604 RID: 87556 RVA: 0x00839361 File Offset: 0x00837561
		public virtual object ListItemFieldValue
		{
			get
			{
				return this.ItemFieldValue;
			}
			set
			{
				this.ItemFieldValue = value;
			}
		}

		// Token: 0x1700659F RID: 26015
		// (get) Token: 0x06015605 RID: 87557 RVA: 0x0083936A File Offset: 0x0083756A
		// (set) Token: 0x06015606 RID: 87558 RVA: 0x00839372 File Offset: 0x00837572
		public virtual string DisplayTemplateName
		{
			get
			{
				return this.m_displayTemplateName;
			}
			set
			{
				this.m_displayTemplateName = value;
			}
		}

		// Token: 0x170065A0 RID: 26016
		// (get) Token: 0x06015607 RID: 87559 RVA: 0x0083937B File Offset: 0x0083757B
		// (set) Token: 0x06015608 RID: 87560 RVA: 0x008393A4 File Offset: 0x008375A4
		[TemplateContainer(typeof(FormComponent))]
		public ITemplate DisplayTemplate
		{
			get
			{
				if (this.m_displayTemplate == null && this.DisplayTemplateName != null)
				{
					this.m_displayTemplate = SPControlTemplateManager.GetTemplateByName(this.DisplayTemplateName);
				}
				return this.m_displayTemplate;
			}
			set
			{
				this.m_displayTemplate = value;
			}
		}

		// Token: 0x170065A1 RID: 26017
		// (get) Token: 0x06015609 RID: 87561 RVA: 0x008393AD File Offset: 0x008375AD
		// (set) Token: 0x0601560A RID: 87562 RVA: 0x008393B5 File Offset: 0x008375B5
		public virtual string CssClass
		{
			get
			{
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x170065A2 RID: 26018
		// (get) Token: 0x0601560B RID: 87563 RVA: 0x008393BE File Offset: 0x008375BE
		// (set) Token: 0x0601560C RID: 87564 RVA: 0x008393C6 File Offset: 0x008375C6
		public virtual short TabIndex
		{
			get
			{
				return this.m_tabIndex;
			}
			set
			{
				this.m_tabIndex = value;
			}
		}

		// Token: 0x170065A3 RID: 26019
		// (get) Token: 0x0601560D RID: 87565 RVA: 0x008393CF File Offset: 0x008375CF
		internal virtual bool CanPrecomputeHtml
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170065A4 RID: 26020
		// (get) Token: 0x0601560E RID: 87566 RVA: 0x008393D2 File Offset: 0x008375D2
		internal bool HasPrecomputedHtml
		{
			get
			{
				return this.m_hasPrecomputedHtml;
			}
		}

		// Token: 0x170065A5 RID: 26021
		// (get) Token: 0x0601560F RID: 87567 RVA: 0x008393DA File Offset: 0x008375DA
		internal virtual bool WpcmEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170065A6 RID: 26022
		// (get) Token: 0x06015610 RID: 87568 RVA: 0x008393DD File Offset: 0x008375DD
		public override bool ComponentRequiresPostback
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06015611 RID: 87569 RVA: 0x008393E0 File Offset: 0x008375E0
		internal void EnsureChildControlsInternal()
		{
			this.EnsureChildControls();
		}

		// Token: 0x06015612 RID: 87570 RVA: 0x008393E8 File Offset: 0x008375E8
		protected virtual void RegisterFieldControl()
		{
			base.FieldControlCollection.Add(this);
			this.Page.Validators.Add(this);
		}

		// Token: 0x06015613 RID: 87571 RVA: 0x00839408 File Offset: 0x00837608
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (base.ControlMode == SPControlMode.Display && SPContext.Current.FieldControlCacheGetCallback != null)
			{
				this.m_bIsFieldValueCached = SPContext.Current.FieldControlCacheGetCallback(this.UniqueID, out this.m_strCachedFieldValue);
			}
			if (!base.InDesign && ((base.ControlMode == SPControlMode.New && base.List != null && !base.List.DoesUserHavePermissions(SPBasePermissions.AddListItems, true)) || (base.ControlMode == SPControlMode.Edit && this.ListItem != null && base.ItemId != 0 && !this.ListItem.DoesUserHavePermissions(SPBasePermissions.EditListItems))))
			{
				SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
			}
			this.RegisterFieldControl();
		}

		// Token: 0x170065A7 RID: 26023
		// (get) Token: 0x06015614 RID: 87572 RVA: 0x008394B3 File Offset: 0x008376B3
		protected virtual SPControlMode PreviousControlMode
		{
			get
			{
				if (this.ViewState["PreviousControlMode"] == null)
				{
					return SPControlMode.Invalid;
				}
				return (SPControlMode)this.ViewState["PreviousControlMode"];
			}
		}

		// Token: 0x170065A8 RID: 26024
		// (get) Token: 0x06015615 RID: 87573 RVA: 0x008394DE File Offset: 0x008376DE
		protected virtual bool HasPostBackEditData
		{
			get
			{
				return SPControlMode.New == this.PreviousControlMode || SPControlMode.Edit == this.PreviousControlMode;
			}
		}

		// Token: 0x06015616 RID: 87574 RVA: 0x008394F4 File Offset: 0x008376F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
			if (base.ControlMode != SPControlMode.Display && this.Visible)
			{
				if (this.HasPostBackEditData)
				{
					try
					{
						this.UpdateFieldValueInItem();
						goto IL_01A6;
					}
					catch (UnauthorizedAccessException)
					{
						throw;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(959473783U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", new object[]
						{
							this.Field.Title,
							this.Field.FieldTypeDefinition.TypeDisplayName,
							ex.Message,
							ex.ToString()
						});
						string @string = SPResource.GetString("GetFieldValueFromFieldControlFail", new object[]
						{
							this.Field.Title,
							this.Field.FieldTypeDefinition.TypeDisplayName,
							ex.Message
						});
						throw new SPException(@string);
					}
				}
				if (this.ItemFieldValue != null)
				{
					try
					{
						if (!(this is FormField))
						{
							this.Value = this.ItemFieldValue;
						}
					}
					catch (UnauthorizedAccessException)
					{
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(959473784U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", new object[]
						{
							this.Field.Title,
							this.Field.FieldTypeDefinition.TypeDisplayName,
							ex2.Message,
							ex2.ToString()
						});
						string string2 = SPResource.GetString("SetFieldValueOnFieldControlFail", new object[]
						{
							this.Field.Title,
							this.Field.FieldTypeDefinition.TypeDisplayName,
							ex2.Message
						});
						throw new SPException(string2);
					}
				}
			}
			IL_01A6:
			this.ViewState["PreviousControlMode"] = base.ControlMode;
			if (base.ControlMode == SPControlMode.Edit && this.ListItem != null)
			{
				string text = "_ListSchemaVersion_" + base.List.ID.ToString("B");
				string text2 = base.List.Version.ToString(CultureInfo.InvariantCulture);
				if (!this.Page.IsPostBack)
				{
					SPPageContentManager.RegisterHiddenField(this.Page, text, text2);
					return;
				}
				string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, text, SPRequestParameterSource.Form);
				if (string.IsNullOrEmpty(value))
				{
					SPPageContentManager.RegisterHiddenField(this.Page, text, text2);
					return;
				}
				if (value != text2)
				{
					throw new SPException(SPResource.GetString("ListSchemaChangedDuringOperation", new object[0]));
				}
			}
		}

		// Token: 0x06015617 RID: 87575 RVA: 0x008397BC File Offset: 0x008379BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPFormContext formContext = base.ItemContext.FormContext;
			if (base.ControlMode != SPControlMode.Display && this.Visible)
			{
				if (!this.Page.IsPostBack && !formContext.DisableInitialFocus)
				{
					if (this.AllowFirstFocus && !formContext.IsFocusSet)
					{
						this.Focus();
						formContext.IsFocusSet = true;
						return;
					}
				}
				else
				{
					SPField field = this.Field;
					string internalName = field.InternalName;
					ICollection<SPListDataValidationException.SPFailure> fieldValidationFailures = formContext.FieldValidationFailures;
					if (fieldValidationFailures != null)
					{
						foreach (SPListDataValidationException.SPFailure spfailure in fieldValidationFailures)
						{
							if (string.CompareOrdinal(internalName, spfailure.Name) == 0)
							{
								this.ErrorMessage = spfailure.Message;
								this.IsValid = false;
								break;
							}
						}
					}
					IList<Guid> uniqueFieldsWithDuplicateValues = formContext.UniqueFieldsWithDuplicateValues;
					if (uniqueFieldsWithDuplicateValues != null && uniqueFieldsWithDuplicateValues.Count > 0)
					{
						foreach (Guid guid in uniqueFieldsWithDuplicateValues)
						{
							if (guid == field.Id)
							{
								this.ErrorMessage = SPResource.GetString("HasDuplicatesFormErrorMessage", new object[0]);
								this.IsValid = false;
							}
						}
					}
					if (!this.IsValid && !base.InDesign)
					{
						this.Focus();
					}
				}
			}
		}

		// Token: 0x06015618 RID: 87576 RVA: 0x00839934 File Offset: 0x00837B34
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
		}

		// Token: 0x06015619 RID: 87577 RVA: 0x00839936 File Offset: 0x00837B36
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.ControlMode == SPControlMode.Display && this.DisplayTemplate != null)
			{
				base.Template = this.DisplayTemplate;
			}
			if (base.ControlMode != SPControlMode.Display || this.DisplayTemplate != null)
			{
				base.CreateChildControls();
			}
		}

		// Token: 0x0601561A RID: 87578 RVA: 0x0083996C File Offset: 0x00837B6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			try
			{
				bool flag = false;
				bool flag2 = this.IsEditMode && this.EnableInputFieldLabels;
				bool flag3 = SPContext.Current != null && SPContext.Current.IsDesignTime;
				if (!this.DisableInputFieldLabel && (flag2 || flag3))
				{
					flag = true;
					output.Write("<div align=\"" + SPResource.GetString("AlignLeft", new object[0]) + "\" class=\"ms-formfieldcontainer\">");
					output.Write("<div class=\"ms-formfieldlabelcontainer\" nowrap=\"nowrap\"><span class=\"ms-formfieldlabel\" nowrap=\"nowrap\">");
					string text = this.InputFieldLabel;
					if (string.IsNullOrEmpty(text) && this.Field != null)
					{
						text = this.Field.Title;
					}
					if (string.IsNullOrEmpty(text))
					{
						text = base.FieldName;
					}
					if (string.IsNullOrEmpty(text))
					{
						text = SPResource.GetString("MissingFieldName", new object[0]);
					}
					HttpUtility.HtmlEncode(text, output);
					output.Write("</span></div>");
					output.Write("<div class=\"ms-formfieldvaluecontainer\">");
				}
				if (this.m_hasPrecomputedHtml)
				{
					output.Write(this.m_precomputedHtmlStr);
				}
				else if (base.ControlMode == SPControlMode.Display)
				{
					if (this.IsFieldValueCached)
					{
						output.Write(this.m_strCachedFieldValue);
					}
					else
					{
						HtmlTextWriter htmlTextWriter = output;
						StringBuilder stringBuilder = new StringBuilder();
						bool flag4 = false;
						if (SPContext.Current.FieldControlCacheSetCallback != null)
						{
							flag4 = true;
							TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
							htmlTextWriter = new HtmlTextWriter(textWriter);
						}
						this.RenderFieldForDisplay(htmlTextWriter);
						if (flag4)
						{
							string text2 = stringBuilder.ToString();
							if (this.m_bCanCache)
							{
								SPContext.Current.FieldControlCacheSetCallback(this.UniqueID, text2);
							}
							output.Write(text2);
						}
					}
				}
				else
				{
					if (this.Field == null)
					{
						return;
					}
					output.AddAttribute(HtmlTextWriterAttribute.Dir, SPHttpUtility.HtmlEncode(this.Field.Direction));
					output.RenderBeginTag(HtmlTextWriterTag.Span);
					this.RenderFieldForInput(output);
					output.RenderEndTag();
				}
				if (flag)
				{
					output.Write("</div>");
					output.Write("</div>");
				}
			}
			catch (UnauthorizedAccessException)
			{
				throw;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959473785U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", new object[]
				{
					this.Field.Title,
					this.Field.FieldTypeDefinition.TypeDisplayName,
					ex.Message,
					ex.ToString()
				});
				string @string = SPResource.GetString("RenderFieldControlFail", new object[]
				{
					this.Field.Title,
					this.Field.FieldTypeDefinition.TypeDisplayName,
					ex.Message
				});
				output.Write("<span class=\"ms-formvalidation\">");
				output.Write(SPHttpUtility.HtmlEncode(@string));
				output.Write("</span>");
			}
		}

		// Token: 0x0601561B RID: 87579 RVA: 0x00839C54 File Offset: 0x00837E54
		protected virtual void RenderFieldForDisplay(HtmlTextWriter output)
		{
			if (this.Field == null)
			{
				return;
			}
			if (this.DisplayTemplate != null)
			{
				base.Render(output);
				return;
			}
			if (base.List == null)
			{
				output.Write(this.Field.GetFieldValueAsHtml(this.ItemFieldValue));
				return;
			}
			if (base.ItemId == 0)
			{
				SPField field = this.Field;
				object obj = null;
				if (base.List.HasExternalDataSource)
				{
					SPListItem splistItem = base.Item as SPListItem;
					if (splistItem != null)
					{
						if (splistItem.BdcEntityInstanceInitializationFailed != null && splistItem.BdcEntityInstanceInitializationFailed.Value)
						{
							throw new SPException(SPResource.GetString("ExternalItemFetchFailed", new object[0]));
						}
						obj = SPExternalList.GetFieldValueForListItem(splistItem, field, false);
					}
				}
				else
				{
					obj = field.PreviewValueTyped;
				}
				string fieldValueAsHtml = field.GetFieldValueAsHtml(obj);
				output.Write(fieldValueAsHtml);
				return;
			}
			string text = base.PageUri.ToString();
			string text2 = null;
			string text3 = null;
			string text4 = (string.IsNullOrEmpty(base.RecurrenceID) ? Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) : base.RecurrenceID);
			int itemVersion = base.ItemContext.ItemVersion;
			if (itemVersion > 0)
			{
				this.Web.Request.SetVar(text, "VersionNo", Convert.ToString(itemVersion, CultureInfo.InvariantCulture));
			}
			else
			{
				SPListItem splistItem2 = (SPListItem)base.Item;
			}
			SPStringCallback spstringCallback = new SPStringCallback();
			if (SPContext.Current != null && SPContext.Current.IsDesignTime && SPContext.Current.Item != null)
			{
				output.Write(this.Field.GetFieldValueAsHtml(SPContext.Current.Item[this.Field.InternalName]));
			}
			else
			{
				if (SPContext.RenderingFromCurrentMetainfo)
				{
					text2 = this.GetRenderResultFromPageData();
				}
				else
				{
					SPListItem splistItem3 = base.Item as SPListItem;
					if (splistItem3 != null && splistItem3.ShouldRetrieveFromPageData(this.Field, true))
					{
						text3 = this.GetRenderResultFromPageData();
						if (splistItem3.ShouldRetrieveFromPageData(this.Field, false))
						{
							text2 = text3;
						}
					}
				}
				if (text2 != null)
				{
					output.Write(text2);
				}
				else
				{
					try
					{
						if (SPContext.RenderingFromCurrentMetainfo)
						{
							SPContext.RenderingFromCurrentMetainfo = false;
							SPListItem splistItem4 = base.Item as SPListItem;
							SPListItemCollection listItems = splistItem4.ListItems;
							if (listItems != null)
							{
								listItems.InvalidateFieldMap();
								listItems.SetOnlyListItemsStateAsDirty();
								if (listItems.Count == 0)
								{
									ULS.SendTraceTag(1651799859U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Delayed field fetch failed: field [{0}] caused extra roundtrip due to unhandled field type [{1}].\r\n{2}", new object[]
									{
										this.Field.InternalName,
										this.Field.Type.ToString(),
										SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium)
									});
								}
							}
						}
						this.Web.Request.RenderColumn(text, base.List.InternalName, this.Field.InternalName, this.DisplaySize, true, "ID", text4, "FreeForm", "TRUE", "DisplayMode", "Display", spstringCallback);
					}
					catch
					{
						SPListItem splistItem5 = base.Item as SPListItem;
						if (splistItem5 == null || !splistItem5.IsItemFromContext)
						{
							throw;
						}
					}
					string text5;
					if (!string.IsNullOrEmpty(text3) && string.IsNullOrEmpty(spstringCallback.StringResult))
					{
						text5 = text3;
					}
					else
					{
						text5 = spstringCallback.StringResult;
					}
					if (this.Field.InternalName == "RequestedForDisplayNameDisp" || this.Field.InternalName == "RequestedByDisplayNameDisp")
					{
						output.Write(SPHttpUtility.HtmlEncode(text5));
					}
					else
					{
						output.Write(text5);
					}
					if (this.NoDataRegex.IsMatch(spstringCallback.StringResult))
					{
						output.Write("&#160;");
					}
				}
			}
			if (itemVersion > 0)
			{
				this.Web.Request.SetVar(text, "VersionNo", null);
			}
		}

		// Token: 0x0601561C RID: 87580 RVA: 0x0083A014 File Offset: 0x00838214
		private string GetRenderResultFromPageData()
		{
			string text = null;
			object obj;
			if (SPContext.Current.GetValueFromPageData(this.Field.InternalName, out obj))
			{
				SPFieldType typeOrBaseTypeIfTypeIsInvalid = this.Field.GetTypeOrBaseTypeIfTypeIsInvalid();
				SPFieldType spfieldType = typeOrBaseTypeIfTypeIsInvalid;
				switch (spfieldType)
				{
				case SPFieldType.Integer:
				case SPFieldType.Text:
				case SPFieldType.Choice:
				case SPFieldType.Number:
					break;
				case SPFieldType.Note:
					return this.RenderNoteFieldForDisplay(obj as string);
				case SPFieldType.DateTime:
					return this.RenderDateTimeFieldForDisplay(obj as string);
				case SPFieldType.Counter:
				case SPFieldType.Lookup:
					goto IL_009B;
				case SPFieldType.Boolean:
					return this.RenderBooleanFieldForDisplay(obj as string);
				default:
					if (spfieldType != SPFieldType.Geolocation)
					{
						goto IL_009B;
					}
					break;
				}
				return this.Field.GetFieldValueAsHtml(obj);
				IL_009B:
				ULS.SendTraceTag(1651799857U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "Performance degradation: field [{0}] caused extra roundtrip due to unhandled field type [{1}].\r\n", new object[]
				{
					this.Field.InternalName,
					this.Field.Type.ToString()
				});
			}
			return text;
		}

		// Token: 0x170065A9 RID: 26025
		// (get) Token: 0x0601561D RID: 87581 RVA: 0x0083A105 File Offset: 0x00838305
		// (set) Token: 0x0601561E RID: 87582 RVA: 0x0083A11F File Offset: 0x0083831F
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return (this.IsFieldValueCached || this.Field != null) && base.BaseVisible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601561F RID: 87583 RVA: 0x0083A128 File Offset: 0x00838328
		protected virtual void RenderFieldForInput(HtmlTextWriter output)
		{
			base.Render(output);
			this.RenderValidationMessage(output);
		}

		// Token: 0x06015620 RID: 87584 RVA: 0x0083A138 File Offset: 0x00838338
		protected virtual void RenderValidationMessage(HtmlTextWriter output)
		{
			if (!this.IsValid)
			{
				if (string.IsNullOrEmpty(this.ErrorMessage))
				{
					this.ErrorMessage = SPResource.GetString("InvalidFieldValue", new object[0]);
				}
				output.Write("<span role=\"alert\" class=\"ms-formvalidation\">");
				SPHttpUtility.HtmlEncode(this.ErrorMessage, output);
				output.Write("</span><br/>");
			}
		}

		// Token: 0x06015621 RID: 87585 RVA: 0x0083A194 File Offset: 0x00838394
		internal void PrecomputeHtml(bool display)
		{
			if (!this.CanPrecomputeHtml)
			{
				throw new InvalidOperationException(SPResource.GetString("PrecomputeFieldNotSupported", new object[] { this.Field.Title }));
			}
			StringBuilder stringBuilder = new StringBuilder();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			try
			{
				if (display)
				{
					this.RenderFieldForDisplay(htmlTextWriter);
				}
				else
				{
					this.RenderFieldForInput(htmlTextWriter);
				}
			}
			catch (UnauthorizedAccessException)
			{
				throw;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(897149752U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", new object[]
				{
					this.Field.Title,
					this.Field.FieldTypeDefinition.TypeDisplayName,
					ex.Message,
					ex.ToString()
				});
				string @string = SPResource.GetString("RenderFieldControlFail", new object[]
				{
					this.Field.Title,
					this.Field.FieldTypeDefinition.TypeDisplayName,
					ex.Message
				});
				htmlTextWriter.Write("<span class=\"ms-formvalidation\">");
				htmlTextWriter.Write(SPHttpUtility.HtmlEncode(@string));
				htmlTextWriter.Write("</span>");
			}
			this.m_hasPrecomputedHtml = true;
			this.m_precomputedHtmlStr = stringBuilder.ToString();
		}

		// Token: 0x06015622 RID: 87586 RVA: 0x0083A2F4 File Offset: 0x008384F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Validate()
		{
		}

		// Token: 0x06015623 RID: 87587 RVA: 0x0083A2F8 File Offset: 0x008384F8
		public virtual void UpdateFieldValueInItem()
		{
			if (!this.Visible)
			{
				return;
			}
			try
			{
				object value = this.Value;
				if (this.Parent is FormField)
				{
					object itemFieldValue = this.ItemFieldValue;
					if ((itemFieldValue == null && value != null) || (itemFieldValue != null && value == null) || (itemFieldValue != null && !string.Equals(itemFieldValue.ToString(), value.ToString())) || base.ControlMode != SPControlMode.Edit)
					{
						((FormField)this.Parent).OnValueChanged(EventArgs.Empty);
					}
				}
				this.ItemFieldValue = value;
			}
			catch (SPFieldValidationException ex)
			{
				this.IsValid = false;
				this.ErrorMessage = ex.Message;
			}
		}

		// Token: 0x170065AA RID: 26026
		// (get) Token: 0x06015624 RID: 87588 RVA: 0x0083A398 File Offset: 0x00838598
		internal HttpContext InternalContext
		{
			get
			{
				return this.Context;
			}
		}

		// Token: 0x06015625 RID: 87589 RVA: 0x0083A3A0 File Offset: 0x008385A0
		private string RenderBooleanFieldForDisplay(string strBoolean)
		{
			return SPFieldBoolean.GetFieldValueAsHtml(!(strBoolean == "0"));
		}

		// Token: 0x06015626 RID: 87590 RVA: 0x0083A3B8 File Offset: 0x008385B8
		private string RenderNoteFieldForDisplay(string strValue)
		{
			SPFieldMultiLineText spfieldMultiLineText = this.Field as SPFieldMultiLineText;
			if (spfieldMultiLineText != null && spfieldMultiLineText.RichText)
			{
				return strValue;
			}
			return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(strValue);
		}

		// Token: 0x06015627 RID: 87591 RVA: 0x0083A3E4 File Offset: 0x008385E4
		private string RenderDateTimeFieldForDisplay(string strTime)
		{
			try
			{
				if (string.IsNullOrEmpty(strTime))
				{
					return string.Empty;
				}
				if (this.Field is SPFieldDateTime && ((SPFieldDateTime)this.Field).CalendarType != SPCalendarType.None)
				{
					return null;
				}
				strTime = strTime.TrimEnd(new char[] { 'Z' });
				DateTime dateTime = DateTime.Parse(strTime, DateTimeFormatInfo.InvariantInfo);
				dateTime = this.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
				return this.Field.GetFieldValueAsHtml(dateTime);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1685075811U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Performance degradation: DateTime field [{0}] caused extra roundtrip due to parse failure: {1}.\r\n{2}", new object[]
				{
					this.Field.InternalName,
					ex.Message,
					SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium)
				});
			}
			return null;
		}

		// Token: 0x0400DDD7 RID: 56791
		private readonly Regex NoDataRegex = new Regex("^((<((div)|(span))[^>]*>)|(</((div)|(span))>))*$");

		// Token: 0x0400DDD8 RID: 56792
		private bool m_fIsValid = true;

		// Token: 0x0400DDD9 RID: 56793
		private string m_errorMessage;

		// Token: 0x0400DDDA RID: 56794
		private string m_inputFieldLabel;

		// Token: 0x0400DDDB RID: 56795
		private bool m_disableInputFieldLabel;

		// Token: 0x0400DDDC RID: 56796
		private string m_strCachedFieldValue;

		// Token: 0x0400DDDD RID: 56797
		private bool m_bIsFieldValueCached;

		// Token: 0x0400DDDE RID: 56798
		private bool m_bCanCache = true;

		// Token: 0x0400DDDF RID: 56799
		private string m_displayTemplateName;

		// Token: 0x0400DDE0 RID: 56800
		private ITemplate m_displayTemplate;

		// Token: 0x0400DDE1 RID: 56801
		private string m_cssClass = "ms-input";

		// Token: 0x0400DDE2 RID: 56802
		private short m_tabIndex;

		// Token: 0x0400DDE3 RID: 56803
		private bool m_hasPrecomputedHtml;

		// Token: 0x0400DDE4 RID: 56804
		private string m_precomputedHtmlStr;
	}
}
