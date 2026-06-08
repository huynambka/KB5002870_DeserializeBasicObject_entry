using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022C7 RID: 8903
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListFieldIterator : FormComponent
	{
		// Token: 0x170067F8 RID: 26616
		// (get) Token: 0x06015D90 RID: 89488 RVA: 0x0085EFE9 File Offset: 0x0085D1E9
		// (set) Token: 0x06015D91 RID: 89489 RVA: 0x0085EFF1 File Offset: 0x0085D1F1
		public string ExcludeFields
		{
			get
			{
				return this.m_strExcludeFields;
			}
			set
			{
				this.m_strExcludeFields = value;
			}
		}

		// Token: 0x170067F9 RID: 26617
		// (get) Token: 0x06015D92 RID: 89490 RVA: 0x0085EFFA File Offset: 0x0085D1FA
		protected override string DefaultTemplateName
		{
			get
			{
				return "ListFieldIterator";
			}
		}

		// Token: 0x170067FA RID: 26618
		// (get) Token: 0x06015D93 RID: 89491 RVA: 0x0085F001 File Offset: 0x0085D201
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015D94 RID: 89492 RVA: 0x0085F004 File Offset: 0x0085D204
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException("Could not find ListFieldIterator control template.");
			}
			for (int i = 0; i < base.Fields.Count; i++)
			{
				SPField spfield = base.Fields[i];
				if (!this.IsFieldExcluded(spfield))
				{
					TemplateContainer templateContainer = new TemplateContainer();
					this.Controls.Add(templateContainer);
					templateContainer.ControlMode = base.ControlMode;
					templateContainer.FieldName = spfield.InternalName;
					this.ControlTemplate.InstantiateIn(templateContainer);
				}
			}
		}

		// Token: 0x06015D95 RID: 89493 RVA: 0x0085F094 File Offset: 0x0085D294
		protected virtual bool IsFieldExcluded(SPField field)
		{
			string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "OnlyIncludeOneField");
			if (!string.IsNullOrEmpty(value) && value != field.InternalName)
			{
				return true;
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				if (field.ShowInDisplayForm != null && !field.ShowInDisplayForm.Value)
				{
					return true;
				}
				if (field.ShowInDisplayForm != null && field.ShowInDisplayForm.Value)
				{
					return false;
				}
			}
			if (field.Hidden || field.Type == SPFieldType.Attachments || (field.ReadOnlyField && !field.HasExternalDataSource && (field.Type != SPFieldType.Calculated || base.ControlMode != SPControlMode.Display)))
			{
				if (field.Type == SPFieldType.Lookup && base.ControlMode == SPControlMode.Display)
				{
					SPFieldLookup spfieldLookup = field as SPFieldLookup;
					if (spfieldLookup.CountRelated)
					{
						return false;
					}
					if (spfieldLookup.IsDependentLookup)
					{
						return false;
					}
				}
				return true;
			}
			if (field.HasExternalDataSource)
			{
				if (base.ControlMode == SPControlMode.Edit && field.ShowInEditForm == false)
				{
					return true;
				}
				if (base.ControlMode == SPControlMode.New && field.ShowInNewForm == false)
				{
					return true;
				}
			}
			if (field.Type == SPFieldType.PageSeparator && base.ControlMode == SPControlMode.Display)
			{
				return true;
			}
			if (field.InternalName == "ContentType")
			{
				return true;
			}
			SPContentType spcontentType = null;
			if (base.Item is SPListItem)
			{
				spcontentType = base.ItemContext.ContentType;
			}
			if (base.Item is SPListItem && field.Id == SPBuiltInFieldId.FileLeafRef && ((spcontentType != null && !spcontentType.CanBeFileOrFolder) || base.List == null || (base.List.BaseType != SPBaseType.DocumentLibrary && base.ControlMode != SPControlMode.New)))
			{
				return true;
			}
			if (!SPKillSwitch.IsActivated(ListFieldIterator.DipMinimizedKillSwitchId, "03/29/2017", "InfoPath_DipReplacement") && field.Id == SPBuiltInFieldId.FileLeafRef && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
			{
				return true;
			}
			if (base.ControlMode != SPControlMode.Display)
			{
				SPFieldLookup spfieldLookup2 = field as SPFieldLookup;
				if (spfieldLookup2 != null && spfieldLookup2.IsDependentLookup)
				{
					return true;
				}
			}
			if (base.ControlMode == SPControlMode.New && field.ShowInNewForm != null && field.ShowInNewForm == false)
			{
				return true;
			}
			if (base.ControlMode == SPControlMode.Edit && field.ShowInEditForm != null && field.ShowInEditForm == false)
			{
				return true;
			}
			if (base.ControlMode == SPControlMode.Edit && base.List != null && base.List.BaseType == SPBaseType.DocumentLibrary && field.InternalName == "Title")
			{
				SPListItem listItem = base.ItemContext.ListItem;
				if (listItem != null && (string)listItem["HTML_x0020_File_x0020_Type"] == "SharePoint.WebPartPage.Document")
				{
					return true;
				}
			}
			if (base.ControlMode != SPControlMode.Display)
			{
				SPFieldLookup spfieldLookup3 = field as SPFieldLookup;
				if (spfieldLookup3 != null && spfieldLookup3.CountRelated)
				{
					return true;
				}
			}
			if (base.ControlMode != SPControlMode.Display)
			{
				SPFieldCalculated spfieldCalculated = field as SPFieldCalculated;
				if (spfieldCalculated != null)
				{
					return true;
				}
			}
			if (base.ClientFormManager != null && base.ClientFormManager.ClientControlRegistered(field.InternalName, base.ControlMode))
			{
				return true;
			}
			foreach (object obj in base.FieldControlCollection)
			{
				Control control = (Control)obj;
				if (control is BaseFieldControl)
				{
					BaseFieldControl baseFieldControl = (BaseFieldControl)control;
					if (baseFieldControl.Field != null && baseFieldControl.Field.InternalName == field.InternalName && baseFieldControl.ControlMode == base.ControlMode && baseFieldControl.Visible)
					{
						return true;
					}
				}
			}
			if (this.ExcludeFields == null)
			{
				return false;
			}
			string text = ";#" + this.ExcludeFields + ";#";
			string text2 = ";#" + field.InternalName + ";#";
			if (text.IndexOf(text2) != -1)
			{
				return true;
			}
			text2 = ";#" + field.Title + ";#";
			return text.IndexOf(text2) != -1;
		}

		// Token: 0x0400E0A6 RID: 57510
		private static readonly Guid DipMinimizedKillSwitchId = new Guid("7f4afae9-d8df-43e7-a992-93a6337eede7");

		// Token: 0x0400E0A7 RID: 57511
		private string m_strExcludeFields;
	}
}
