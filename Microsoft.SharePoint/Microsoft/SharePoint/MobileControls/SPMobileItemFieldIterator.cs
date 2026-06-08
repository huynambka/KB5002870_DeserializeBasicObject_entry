using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200261F RID: 9759
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileItemFieldIterator : SPMobileComponent
	{
		// Token: 0x17007280 RID: 29312
		// (get) Token: 0x06017BE7 RID: 97255 RVA: 0x00902F8D File Offset: 0x0090118D
		// (set) Token: 0x06017BE8 RID: 97256 RVA: 0x00902F95 File Offset: 0x00901195
		public virtual string FieldSeparatorTemplateName { get; set; }

		// Token: 0x17007281 RID: 29313
		// (get) Token: 0x06017BE9 RID: 97257 RVA: 0x00902F9E File Offset: 0x0090119E
		protected override string SubControlNumberLimitKey
		{
			get
			{
				return "mobile_fieldnumberlimitforinputform";
			}
		}

		// Token: 0x17007282 RID: 29314
		// (get) Token: 0x06017BEA RID: 97258 RVA: 0x00902FA5 File Offset: 0x009011A5
		protected override bool NeedEllipsisRendering
		{
			get
			{
				return this.IsEllipsisRenderingPageType;
			}
		}

		// Token: 0x17007283 RID: 29315
		// (get) Token: 0x06017BEB RID: 97259 RVA: 0x00902FAD File Offset: 0x009011AD
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileItemFieldIterator";
			}
		}

		// Token: 0x06017BEC RID: 97260 RVA: 0x00902FB4 File Offset: 0x009011B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.View == null || this.List == null)
			{
				return;
			}
			this.Controls.Clear();
			if (this.IsView)
			{
				this.CreateChildControlsForListView();
				return;
			}
			if (this.IsForm)
			{
				this.CreateChildControlsForListForm();
				this.CreateChildControlsForAttachments();
			}
		}

		// Token: 0x17007284 RID: 29316
		// (get) Token: 0x06017BED RID: 97261 RVA: 0x00903000 File Offset: 0x00901200
		protected virtual SPFieldCollection ListFormFields
		{
			get
			{
				if (this.List == null || this.List.Fields == null)
				{
					return null;
				}
				SPFieldCollection fields = this.List.Fields;
				string text = "ContentType";
				bool flag = fields.ContainsField(text);
				if (flag && this.List.ContentTypes != null)
				{
					SPContentType spcontentType = null;
					if (this.PageType == PAGETYPE.PAGE_NEWFORM)
					{
						spcontentType = this.List.ContentTypes[0];
					}
					else if (this.ListItem != null)
					{
						object obj = this.ListItem[text];
						string text2 = Convert.ToString(obj, CultureInfo.InvariantCulture);
						spcontentType = this.List.ContentTypes[text2];
					}
					if (spcontentType != null)
					{
						return spcontentType.Fields;
					}
				}
				return fields;
			}
		}

		// Token: 0x06017BEE RID: 97262 RVA: 0x009030AF File Offset: 0x009012AF
		internal void InstantiateFormFieldSeparator()
		{
			SPMobileUtility.InstantiateSeparatorTemplate(this.FieldSeparatorTemplateName, this.DirectionPanelChildren, true);
		}

		// Token: 0x06017BEF RID: 97263 RVA: 0x009030C4 File Offset: 0x009012C4
		internal void InstantiateFormField(SPField targetField)
		{
			this.TemplateName = this.DefaultTemplateName;
			if (this.Template != null)
			{
				SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
				spmobileTemplateContainer.Field = targetField;
				this.Template.InstantiateIn(spmobileTemplateContainer);
				this.TryCreateFieldDirectionPanel(SPMobileUtility.GetFieldDirection(this.List, targetField));
				this.DirectionPanelChildren.Add(spmobileTemplateContainer);
			}
		}

		// Token: 0x06017BF0 RID: 97264 RVA: 0x0090311C File Offset: 0x0090131C
		protected void TryCreateFieldDirectionPanel(SPMobileTextDirection direction)
		{
			if (direction == SPMobileTextDirection.None)
			{
				this.m_directionPanelChildren = this.Controls;
				return;
			}
			SPMobileControlContainer spmobileControlContainer = new SPMobileControlContainer();
			spmobileControlContainer.Direction = direction;
			this.Controls.Add(spmobileControlContainer);
			this.m_directionPanelChildren = spmobileControlContainer.Controls;
		}

		// Token: 0x17007285 RID: 29317
		// (get) Token: 0x06017BF1 RID: 97265 RVA: 0x0090315E File Offset: 0x0090135E
		protected ControlCollection DirectionPanelChildren
		{
			get
			{
				if (this.m_directionPanelChildren == null)
				{
					return this.Controls;
				}
				return this.m_directionPanelChildren;
			}
		}

		// Token: 0x17007286 RID: 29318
		// (get) Token: 0x06017BF2 RID: 97266 RVA: 0x00903175 File Offset: 0x00901375
		internal virtual bool RenderModerationStatusField
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06017BF3 RID: 97267 RVA: 0x00903178 File Offset: 0x00901378
		protected virtual void CreateChildControlsForModStat()
		{
			if (!this.RenderModerationStatusField || this.List == null || this.List.Fields == null)
			{
				return;
			}
			string text = "_ModerationStatus";
			SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(text, false);
			if (fieldByInternalName == null || !this.List.EnableModeration)
			{
				return;
			}
			string fieldValueAsText = fieldByInternalName.GetFieldValueAsText(this.Item[fieldByInternalName.InternalName]);
			if (!string.IsNullOrEmpty(fieldValueAsText) && this.PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				this.InstantiateFormFieldSeparator();
				this.InstantiateFormField(fieldByInternalName);
			}
		}

		// Token: 0x06017BF4 RID: 97268 RVA: 0x00903204 File Offset: 0x00901404
		protected virtual void CreateChildControlsForAttachments()
		{
			if (this.List != null && this.List.Fields != null)
			{
				string text = "Attachments";
				SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(text, false);
				if (fieldByInternalName == null)
				{
					return;
				}
				string fieldValueAsText = fieldByInternalName.GetFieldValueAsText(this.Item[fieldByInternalName.InternalName]);
				if (!string.IsNullOrEmpty(fieldValueAsText) && Convert.ToBoolean(fieldValueAsText, CultureInfo.InvariantCulture) && (this.PageType == PAGETYPE.PAGE_EDITFORM || this.PageType == PAGETYPE.PAGE_DISPLAYFORM))
				{
					this.InstantiateFormFieldSeparator();
					this.InstantiateFormField(fieldByInternalName);
				}
			}
		}

		// Token: 0x06017BF5 RID: 97269 RVA: 0x00903290 File Offset: 0x00901490
		protected virtual void CreateChildControlsForListForm()
		{
			if (this.ListFormFields == null)
			{
				return;
			}
			int num = 0;
			bool flag = false;
			foreach (object obj in this.ListFormFields)
			{
				SPField spfield = (SPField)obj;
				if (spfield != null && !this.IsFormFieldExcluded(spfield) && spfield.Type != SPFieldType.Attachments)
				{
					if (this.NeedEllipsisRendering && num >= this.SubControlNumberLimit)
					{
						break;
					}
					num++;
					if (flag)
					{
						this.InstantiateFormFieldSeparator();
					}
					else
					{
						flag = true;
					}
					this.InstantiateFormField(spfield);
				}
			}
			if (this.NeedEllipsisRendering && num >= this.SubControlNumberLimit)
			{
				return;
			}
			this.CreateChildControlsForModStat();
		}

		// Token: 0x06017BF6 RID: 97270 RVA: 0x0090334C File Offset: 0x0090154C
		protected virtual bool IsVisibleField(SPField field)
		{
			if (field.Hidden)
			{
				return false;
			}
			bool flag = this.PageType == PAGETYPE.PAGE_NEWFORM && field.ShowInNewForm.Equals(false);
			bool flag2 = this.PageType == PAGETYPE.PAGE_EDITFORM && field.ShowInEditForm.Equals(false);
			bool flag3 = this.PageType == PAGETYPE.PAGE_DISPLAYFORM && field.ShowInDisplayForm.Equals(false);
			if (flag || flag2 || flag3)
			{
				return false;
			}
			bool flag4 = this.PageType == PAGETYPE.PAGE_DISPLAYFORM;
			if (field.ReadOnlyField && (field.Type != SPFieldType.Calculated || !flag4))
			{
				if (field.Type == SPFieldType.Lookup && flag4)
				{
					SPFieldLookup spfieldLookup = field as SPFieldLookup;
					if (spfieldLookup.CountRelated || spfieldLookup.IsDependentLookup)
					{
						return true;
					}
				}
				return field.HasExternalDataSource && field.ShowInDisplayForm != null && field.ShowInDisplayForm.Value;
			}
			return true;
		}

		// Token: 0x06017BF7 RID: 97271 RVA: 0x0090345C File Offset: 0x0090165C
		protected virtual void CreateChildControlsForListView()
		{
			string fieldSeparatorTemplateName = this.FieldSeparatorTemplateName;
			bool flag = SPMobileUtility.IsValidTemplateName(fieldSeparatorTemplateName);
			bool flag2 = false;
			foreach (object obj in this.View.ViewFields)
			{
				string text = (string)obj;
				SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(text);
				if (!SPMobileUtility.IsViewFieldExcluded(fieldByInternalName))
				{
					if (flag2)
					{
						if (flag)
						{
							this.TemplateName = fieldSeparatorTemplateName;
							if (this.Template != null)
							{
								SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
								this.Template.InstantiateIn(spmobileTemplateContainer);
								this.DirectionPanelChildren.Add(spmobileTemplateContainer);
							}
						}
					}
					else
					{
						flag2 = true;
					}
					this.InstantiateFormField(fieldByInternalName);
				}
			}
		}

		// Token: 0x06017BF8 RID: 97272 RVA: 0x00903528 File Offset: 0x00901728
		[Obsolete("Use SPMobileUtility.IsViewFieldExcluded(SPField) instead.")]
		protected virtual bool IsViewFieldExcluded(SPField field)
		{
			return field.Type == SPFieldType.Attachments || field.Type == SPFieldType.CrossProjectLink || field.Type == SPFieldType.Recurrence || (field.Type == SPFieldType.Boolean && field.InternalName == "Confidential") || (field.Type == SPFieldType.Computed && !this.IsComputedFieldSupported(field));
		}

		// Token: 0x06017BF9 RID: 97273 RVA: 0x00903584 File Offset: 0x00901784
		[Obsolete("Use SPMobileUtility.IsSupportedComputedField(SPField) instead.")]
		protected virtual bool IsComputedFieldSupported(SPField field)
		{
			return SPMobileUtility.IsSupportedComputedField(field);
		}

		// Token: 0x06017BFA RID: 97274 RVA: 0x0090358C File Offset: 0x0090178C
		protected virtual bool IsFormFieldExcluded(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (this.m_excludedFormFields.Contains(field.Type))
			{
				return true;
			}
			bool flag = field.Type == SPFieldType.Computed && field.InternalName == "ContentType";
			bool flag2 = field.Type == SPFieldType.Integer && field.InternalName == "RelatedIssue";
			bool flag3 = field.Type == SPFieldType.Computed && field.InternalName == "PreviewOnForm";
			bool flag4 = field.InternalName == "Facilities";
			bool flag5 = field.InternalName == "FreeBusy";
			bool flag6 = field.InternalName == "Overbook";
			return !this.IsVisibleField(field) || flag || flag2 || flag3 || flag4 || flag5 || flag6;
		}

		// Token: 0x0400F2D7 RID: 62167
		private ControlCollection m_directionPanelChildren;

		// Token: 0x0400F2D8 RID: 62168
		private List<SPFieldType> m_excludedFormFields = new List<SPFieldType>
		{
			SPFieldType.CrossProjectLink,
			SPFieldType.GridChoice
		};
	}
}
