using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200227F RID: 8831
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CrossProjectLinkField : BaseFieldControl
	{
		// Token: 0x17006720 RID: 26400
		// (get) Token: 0x06015B0D RID: 88845 RVA: 0x0084FE0C File Offset: 0x0084E00C
		private string LinkUrlFieldName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_linkUrlFieldName))
				{
					this.m_linkUrlFieldName = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", "LinkURL");
				}
				return this.m_linkUrlFieldName;
			}
		}

		// Token: 0x17006721 RID: 26401
		// (get) Token: 0x06015B0E RID: 88846 RVA: 0x0084FE44 File Offset: 0x0084E044
		private string LinkUrl
		{
			get
			{
				string text = null;
				if (this.ListItem != null)
				{
					object obj = this.ListItem[this.LinkUrlFieldName];
					if (obj is string)
					{
						SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(obj as string);
						text = spfieldUrlValue.Url;
						if (!string.IsNullOrEmpty(text))
						{
							text = text.Replace(", ", ",, ");
						}
					}
				}
				return text;
			}
		}

		// Token: 0x17006722 RID: 26402
		// (get) Token: 0x06015B0F RID: 88847 RVA: 0x0084FEA2 File Offset: 0x0084E0A2
		// (set) Token: 0x06015B10 RID: 88848 RVA: 0x0084FED0 File Offset: 0x0084E0D0
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode != SPControlMode.Display && this.m_checkboxControl.Checked)
				{
					return true;
				}
				return false;
			}
			set
			{
				if (value != null)
				{
					this.EnsureChildControls();
					if ((bool)value && (this.ListItem == null || this.ListItem[this.LinkUrlFieldName] != null))
					{
						this.m_checkboxControl.Checked = true;
						return;
					}
					this.m_checkboxControl.Checked = false;
				}
			}
		}

		// Token: 0x17006723 RID: 26403
		// (get) Token: 0x06015B11 RID: 88849 RVA: 0x0084FF22 File Offset: 0x0084E122
		protected override string DefaultTemplateName
		{
			get
			{
				return "CrossProjectLinkField";
			}
		}

		// Token: 0x06015B12 RID: 88850 RVA: 0x0084FF29 File Offset: 0x0084E129
		public override void UpdateFieldValueInItem()
		{
			this.EnsureChildControls();
			if (this.m_checkboxControl != null && base.ControlMode != SPControlMode.Display && this.Page.IsPostBack)
			{
				this.PostBackProcessHelper();
			}
			base.UpdateFieldValueInItem();
		}

		// Token: 0x06015B13 RID: 88851 RVA: 0x0084FF5B File Offset: 0x0084E15B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			this.EnsureChildControls();
			this.m_checkboxControl.Focus();
		}

		// Token: 0x06015B14 RID: 88852 RVA: 0x0084FF70 File Offset: 0x0084E170
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			SPField field = this.Field;
			if (field == null)
			{
				return;
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				if (this.Page.IsPostBack && !string.IsNullOrEmpty(this.LinkUrl))
				{
					this.ListItem.SetExtraInfo(this.LinkUrlFieldName, this.LinkUrl, "CPLink#");
				}
				return;
			}
			base.CreateChildControls();
			string text = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "ID");
			if (this.ListItem != null && !string.IsNullOrEmpty(this.ListItem.RecurrenceID))
			{
				text = this.ListItem.RecurrenceID;
			}
			this.m_bInstanceItem = SPUtility.IsInstanceID(text);
			this.m_bExceptionItem = SPUtility.IsExceptionID(text) || SPUtility.IsDeletedExceptionID(text);
			this.m_checkboxControl = (CheckBox)this.TemplateContainer.FindControl("CrossProjectLinkField");
			if (this.m_checkboxControl == null)
			{
				throw new ArgumentException("Corrupted CrossProjectLinkField template.");
			}
			this.m_checkboxControl.ToolTip = field.Title;
			this.m_checkboxControl.TabIndex = this.TabIndex;
			this.m_checkboxControl.Visible = !this.m_bInstanceItem && !this.m_bExceptionItem;
			this.m_panel = (Panel)this.TemplateContainer.FindControl("CrossProjectLinkModifyPanel");
			if (this.m_panel == null)
			{
				throw new ArgumentException("Corrupted CrossProjectLinkField template.");
			}
			if (!this.m_bInstanceItem && !this.m_bExceptionItem)
			{
				string fieldRefValueByType = SPGlobal.GetFieldRefValueByType(this.Field.Node, "LinkURL");
				this.m_checkboxControl.Text = fieldRefValueByType;
				this.m_panel.Visible = true;
			}
			else
			{
				this.m_panel.Visible = false;
			}
			if (base.ControlMode == SPControlMode.Edit && !this.Page.IsPostBack)
			{
				string fieldAttributeValue = field.GetFieldAttributeValue("Format");
				if (fieldAttributeValue == "EventList")
				{
					string linkUrlFieldName = this.LinkUrlFieldName;
					string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", "EventType");
					string fieldRefAttrValueByType2 = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", "RecurrenceId");
					if (this.ListItem != null)
					{
						object obj = this.ListItem[linkUrlFieldName];
						object obj2 = this.ListItem[fieldRefAttrValueByType];
						object obj3 = this.ListItem[fieldRefAttrValueByType2];
						if (obj is string && !string.IsNullOrEmpty(obj as string))
						{
							this.m_hyperLinkControl = (HyperLink)this.TemplateContainer.FindControl("ProjectLink");
							if (this.m_hyperLinkControl == null)
							{
								throw new ArgumentException("Corrupted CrossProjectLinkField template. Can't find ProjectLink control.");
							}
							SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(obj as string);
							string text2 = spfieldUrlValue.Url;
							SPRecurrenceEventType sprecurrenceEventType;
							if (obj2 != null && (sprecurrenceEventType = (SPRecurrenceEventType)Convert.ToInt32(obj2)) != SPRecurrenceEventType.Event_Single && sprecurrenceEventType != SPRecurrenceEventType.Event_None)
							{
								string text3 = ((this.ListItem.IsInstanceId || this.ListItem.IsExceptionId) ? this.ListItem.RecurrenceID : string.Empty);
								if (!string.IsNullOrEmpty(text3) && obj3 != null)
								{
									text3 = string.Format("{0:d4}{1:d2}{2:d2}", ((DateTime)obj3).Year, ((DateTime)obj3).Month, ((DateTime)obj3).Day);
								}
								if (!string.IsNullOrEmpty(text3) && Convert.ToInt32(text3) > 0)
								{
									if (-1 < text2.IndexOf("?"))
									{
										text2 += "&";
									}
									else
									{
										text2 += "?";
									}
									text2 += "InstanceID";
									text2 += "=";
									text2 += text3;
								}
							}
							this.m_hyperLinkControl.Visible = true;
							this.m_hyperLinkControl.NavigateUrl = text2.ToString();
							this.m_hyperLinkControl.Text = spfieldUrlValue.Url;
						}
					}
				}
			}
		}

		// Token: 0x06015B15 RID: 88853 RVA: 0x00850370 File Offset: 0x0084E570
		private void PostBackProcessHelper()
		{
			string text = null;
			string linkUrlFieldName = this.LinkUrlFieldName;
			if (base.ControlMode == SPControlMode.Edit && this.ListItem != null)
			{
				text = this.LinkUrl;
			}
			if (this.m_checkboxControl.Checked)
			{
				this.ListItem.SetExtraInfo("NewForms", "1", "NewForms#");
				if (string.IsNullOrEmpty(text))
				{
					base.RedirectUrl = this.ConstructLink();
				}
				else
				{
					this.ListItem.SetExtraInfo(linkUrlFieldName, text, "CPLink#");
				}
			}
			if (!this.m_checkboxControl.Checked && !string.IsNullOrEmpty(text) && this.ListItem != null)
			{
				this.ListItem[linkUrlFieldName] = string.Empty;
			}
		}

		// Token: 0x06015B16 RID: 88854 RVA: 0x0085041C File Offset: 0x0084E61C
		private string ConstructLink()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", "LinkURL");
			string fieldRefAttrValueByType2 = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "CreateURL", "LinkURL");
			if (!string.IsNullOrEmpty(fieldRefAttrValueByType2))
			{
				stringBuilder.Append(base.List.ParentWebUrl);
				if (!SPUtilityInternal.StsEndsWith(base.List.ParentWebUrl, "/"))
				{
					stringBuilder.Append("/");
				}
				stringBuilder.Append(SPUtility.GetLayoutsFolder(base.List.ParentWeb) + "/");
				stringBuilder.Append(fieldRefAttrValueByType2);
				stringBuilder.Append("?FieldSource=");
				stringBuilder.Append(this.Field.InternalName);
				stringBuilder.Append("&CPLinkSource=");
				stringBuilder.Append(fieldRefAttrValueByType);
				stringBuilder.Append("&List=");
				stringBuilder.Append(base.List.InternalName);
				if (this.ListItem.ID != 0)
				{
					stringBuilder.Append("&Item=");
					stringBuilder.Append(this.ListItem.ID);
				}
				else
				{
					base.ItemContext.FormContext.NeedIDForNewMWS = true;
				}
				base.ItemContext.FormContext.WantRedirectForMWS = true;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400DFB5 RID: 57269
		private CheckBox m_checkboxControl;

		// Token: 0x0400DFB6 RID: 57270
		private HyperLink m_hyperLinkControl;

		// Token: 0x0400DFB7 RID: 57271
		private Panel m_panel;

		// Token: 0x0400DFB8 RID: 57272
		private bool m_bInstanceItem;

		// Token: 0x0400DFB9 RID: 57273
		private bool m_bExceptionItem;

		// Token: 0x0400DFBA RID: 57274
		private string m_linkUrlFieldName;
	}
}
