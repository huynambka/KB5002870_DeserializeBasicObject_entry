using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002575 RID: 9589
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileItemFieldIterator : SPMobileComponent
	{
		// Token: 0x170070B1 RID: 28849
		// (get) Token: 0x060177C7 RID: 96199 RVA: 0x008F2CA7 File Offset: 0x008F0EA7
		// (set) Token: 0x060177C8 RID: 96200 RVA: 0x008F2CAF File Offset: 0x008F0EAF
		protected bool IsCustomizedRender
		{
			get
			{
				return this.m_customRender;
			}
			set
			{
				this.m_customRender = value;
			}
		}

		// Token: 0x170070B2 RID: 28850
		// (get) Token: 0x060177C9 RID: 96201 RVA: 0x008F2CB8 File Offset: 0x008F0EB8
		// (set) Token: 0x060177CA RID: 96202 RVA: 0x008F2CC0 File Offset: 0x008F0EC0
		public virtual string FieldSeparatorTemplateName { get; set; }

		// Token: 0x170070B3 RID: 28851
		// (get) Token: 0x060177CB RID: 96203 RVA: 0x008F2CC9 File Offset: 0x008F0EC9
		protected override string SubControlNumberLimitKey
		{
			get
			{
				return "mobile_fieldnumberlimitforinputform";
			}
		}

		// Token: 0x170070B4 RID: 28852
		// (get) Token: 0x060177CC RID: 96204 RVA: 0x008F2CD0 File Offset: 0x008F0ED0
		protected override bool NeedEllipsisRendering
		{
			get
			{
				return this.IsEllipsisRenderingPageType;
			}
		}

		// Token: 0x170070B5 RID: 28853
		// (get) Token: 0x060177CD RID: 96205 RVA: 0x008F2CD8 File Offset: 0x008F0ED8
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileItemFieldIterator";
			}
		}

		// Token: 0x060177CE RID: 96206 RVA: 0x008F2CE0 File Offset: 0x008F0EE0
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

		// Token: 0x170070B6 RID: 28854
		// (get) Token: 0x060177CF RID: 96207 RVA: 0x008F2D2C File Offset: 0x008F0F2C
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

		// Token: 0x060177D0 RID: 96208 RVA: 0x008F2DDB File Offset: 0x008F0FDB
		internal void InstantiateFormFieldSeparator()
		{
			SPMobileUtility.InstantiateSeparatorTemplateAdv(this.FieldSeparatorTemplateName, this.DirectionPanelChildren);
		}

		// Token: 0x060177D1 RID: 96209 RVA: 0x008F2DF0 File Offset: 0x008F0FF0
		internal void InstantiateFormField(SPField targetField)
		{
			this.TemplateName = this.DefaultTemplateName;
			if (this.Template != null)
			{
				SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
				spmobileTemplateContainer.Field = targetField;
				this.Template.InstantiateIn(spmobileTemplateContainer);
				this.TryCreateFieldDirectionPanel((SPMobileTextDirection)SPMobileUtility.GetFieldDirection(this.List, targetField));
				this.DirectionPanelChildren.Add(spmobileTemplateContainer);
			}
		}

		// Token: 0x060177D2 RID: 96210 RVA: 0x008F2E48 File Offset: 0x008F1048
		protected void TryCreateFieldDirectionPanel(SPMobileTextDirection direction)
		{
			if (direction == SPMobileTextDirection.None)
			{
				this.m_directionPanelChildren = this.Controls;
				return;
			}
			SPMobileControlContainer spmobileControlContainer = new SPMobileControlContainer();
			this.Controls.Add(spmobileControlContainer);
			this.m_directionPanelChildren = spmobileControlContainer.Controls;
		}

		// Token: 0x170070B7 RID: 28855
		// (get) Token: 0x060177D3 RID: 96211 RVA: 0x008F2E83 File Offset: 0x008F1083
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

		// Token: 0x170070B8 RID: 28856
		// (get) Token: 0x060177D4 RID: 96212 RVA: 0x008F2E9A File Offset: 0x008F109A
		internal virtual bool RenderModerationStatusField
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060177D5 RID: 96213 RVA: 0x008F2EA0 File Offset: 0x008F10A0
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

		// Token: 0x060177D6 RID: 96214 RVA: 0x008F2F2C File Offset: 0x008F112C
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

		// Token: 0x060177D7 RID: 96215 RVA: 0x008F2FB8 File Offset: 0x008F11B8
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

		// Token: 0x060177D8 RID: 96216 RVA: 0x008F3074 File Offset: 0x008F1274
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

		// Token: 0x060177D9 RID: 96217 RVA: 0x008F3184 File Offset: 0x008F1384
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

		// Token: 0x060177DA RID: 96218 RVA: 0x008F3250 File Offset: 0x008F1450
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
			bool flag7 = field.InternalName == "Predecessors";
			return !this.IsVisibleField(field) || flag || flag2 || flag3 || flag4 || flag5 || flag6 || flag7;
		}

		// Token: 0x0400F1FB RID: 61947
		private bool m_customRender;

		// Token: 0x0400F1FC RID: 61948
		private ControlCollection m_directionPanelChildren;

		// Token: 0x0400F1FD RID: 61949
		private List<SPFieldType> m_excludedFormFields = new List<SPFieldType>
		{
			SPFieldType.CrossProjectLink,
			SPFieldType.GridChoice
		};
	}
}
