using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200226B RID: 8811
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AllDayEventField : BaseFieldControl
	{
		// Token: 0x1700669A RID: 26266
		// (get) Token: 0x0601597C RID: 88444 RVA: 0x00848A95 File Offset: 0x00846C95
		protected override string DefaultTemplateName
		{
			get
			{
				return "AllDayEventField";
			}
		}

		// Token: 0x1700669B RID: 26267
		// (get) Token: 0x0601597D RID: 88445 RVA: 0x00848A9C File Offset: 0x00846C9C
		// (set) Token: 0x0601597E RID: 88446 RVA: 0x00848AC8 File Offset: 0x00846CC8
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode != SPControlMode.Display && this.m_checkboxControl.Checked)
				{
					return 1;
				}
				return 0;
			}
			set
			{
				if (value != null)
				{
					this.EnsureChildControls();
					bool flag = (bool)value;
					if (!this.Page.IsPostBack && base.ControlMode == SPControlMode.New && base.List != null && base.List.BaseTemplate == SPListTemplateType.Events)
					{
						bool? flag2 = SPRequestParameterUtility.TryGetValue<bool?>(this.Context.Request, "CalendarAllday");
						if (flag2 != null)
						{
							flag = flag2.Value;
						}
					}
					this.m_checkboxControl.Checked = flag;
				}
			}
		}

		// Token: 0x0601597F RID: 88447 RVA: 0x00848B45 File Offset: 0x00846D45
		public override void UpdateFieldValueInItem()
		{
			this.EnsureChildControls();
			if (this.m_checkboxControl.Checked && base.ControlMode != SPControlMode.Display && this.Page.IsPostBack)
			{
				this.PostBackProcessHelper();
			}
			base.UpdateFieldValueInItem();
		}

		// Token: 0x06015980 RID: 88448 RVA: 0x00848B7C File Offset: 0x00846D7C
		private void PostBackProcessHelper()
		{
		}

		// Token: 0x06015981 RID: 88449 RVA: 0x00848B80 File Offset: 0x00846D80
		private void SetDateTimeFieldProperties()
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			int num = 0;
			foreach (object obj in base.FieldControlCollection)
			{
				Control control = (Control)obj;
				if (base.ControlMode == SPControlMode.Edit && control is CrossProjectLinkField)
				{
					CrossProjectLinkField crossProjectLinkField = (CrossProjectLinkField)control;
					string fieldRefAttrValueByType = SPGlobal.GetFieldRefAttrValueByType(crossProjectLinkField.Field.Node, "Name", "LinkURL");
					this.m_checkboxControl.Enabled = !(bool)crossProjectLinkField.Value || this.ListItem.GetValue(fieldRefAttrValueByType, false) == null;
					num++;
				}
				else if (control is DateTimeField)
				{
					DateTimeField dateTimeField = (DateTimeField)control;
					if ((dateTimeField.Field.InternalName == this.m_startFieldName || dateTimeField.Field.Id == SPBuiltInFieldId.StartDate || dateTimeField.Field.InternalName == this.m_endFieldName || dateTimeField.Field.Id == SPBuiltInFieldId.EndDate) && dateTimeField.ControlMode == base.ControlMode)
					{
						bool timeOnly = dateTimeField.TimeOnly;
						object obj2 = null;
						if (this.Page.IsPostBack)
						{
							obj2 = dateTimeField.Value;
						}
						if (obj2 == null)
						{
							obj2 = dateTimeField.ItemFieldValue;
						}
						if (obj2 != null && !(obj2 is DateTime))
						{
							throw new ArgumentException();
						}
						Control parentControl = SPUtility.GetParentControl(dateTimeField, Type.GetType("Microsoft.SharePoint.WebControls.CompositeField"));
						if (this.m_checkboxControl.Checked)
						{
							if (dateTimeField.TimeOnly)
							{
								if (parentControl != null)
								{
									parentControl.Visible = false;
								}
							}
							else
							{
								dateTimeField.DateOnly = true;
							}
						}
						else
						{
							if (parentControl != null && !parentControl.Visible)
							{
								parentControl.Visible = true;
							}
							else
							{
								dateTimeField.DateOnly = false;
							}
							if (this.Page.IsPostBack)
							{
								if (timeOnly && obj2 != null)
								{
									object itemFieldValue = dateTimeField.ItemFieldValue;
									if (itemFieldValue != null && itemFieldValue is DateTime)
									{
										DateTime dateTime = (DateTime)itemFieldValue;
										DateTime dateTime2 = (DateTime)obj2;
										obj2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime2.Hour, dateTime2.Minute, 0, 0, new GregorianCalendar());
									}
								}
								dateTimeField.Value = ((obj2 == null) ? dateTimeField.ItemFieldValue : obj2);
							}
						}
						num++;
					}
					if (num > 2)
					{
						break;
					}
				}
			}
		}

		// Token: 0x06015982 RID: 88450 RVA: 0x00848E24 File Offset: 0x00847024
		private void SetStartEndTimeFields()
		{
			if (this.m_checkboxControl.Checked && base.ControlMode != SPControlMode.Display)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				foreach (object obj in base.FieldControlCollection)
				{
					Control control = (Control)obj;
					if (control is BaseFieldControl)
					{
						BaseFieldControl baseFieldControl = (BaseFieldControl)control;
						DateTimeField dateTimeField = baseFieldControl as DateTimeField;
						if (dateTimeField != null && baseFieldControl.ControlMode == base.ControlMode && (baseFieldControl.Field.InternalName == this.m_startFieldName || baseFieldControl.Field.InternalName == this.m_endFieldName))
						{
							DateTime dateTime;
							if (dateTimeField.Visible)
							{
								dateTime = (DateTime)dateTimeField.Value;
							}
							else if (this.ListItem[dateTimeField.Field.InternalName] != null)
							{
								dateTime = (DateTime)this.ListItem[dateTimeField.Field.InternalName];
							}
							else
							{
								dateTime = DateTime.UtcNow;
								dateTime = this.Web.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
							}
							if (dateTimeField.Field.InternalName == this.m_endFieldName)
							{
								num2 = 23;
								num3 = 59;
							}
							this.ListItem[dateTimeField.Field.InternalName] = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, num2, num3, num4, new GregorianCalendar());
							num++;
							if (num > 1)
							{
								break;
							}
						}
					}
				}
				this.ListItem[this.m_timezoneFieldName] = 0;
			}
		}

		// Token: 0x06015983 RID: 88451 RVA: 0x0084900C File Offset: 0x0084720C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.RegisterRequiresControlState(this);
			this.Page.LoadComplete += this.OnLoadComplete;
		}

		// Token: 0x06015984 RID: 88452 RVA: 0x00849039 File Offset: 0x00847239
		protected virtual void OnLoadComplete(object sender, EventArgs e)
		{
			if (this.Field != null && base.ControlMode != SPControlMode.Display)
			{
				this.SetDateTimeFieldProperties();
			}
		}

		// Token: 0x06015985 RID: 88453 RVA: 0x00849052 File Offset: 0x00847252
		internal void CompleteItemLoad()
		{
			if (this.Field != null && this.Page.IsPostBack)
			{
				this.EnsureChildControls();
				this.SetStartEndTimeFields();
			}
		}

		// Token: 0x06015986 RID: 88454 RVA: 0x00849075 File Offset: 0x00847275
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			this.EnsureChildControls();
			this.m_checkboxControl.Focus();
		}

		// Token: 0x06015987 RID: 88455 RVA: 0x00849088 File Offset: 0x00847288
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			SPField field = this.Field;
			if (field == null)
			{
				return;
			}
			this.m_startFieldName = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", "StartDate");
			this.m_endFieldName = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", "EndDate");
			this.m_timezoneFieldName = SPGlobal.GetFieldRefAttrValueByType(this.Field.Node, "Name", "TimeZone");
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			base.CreateChildControls();
			base.ItemContext.FormContext.NeedCompleteRecurrence = true;
			this.m_descriptionLabel = (Label)this.TemplateContainer.FindControl("AllDayEventFieldDescription");
			if (this.m_descriptionLabel == null)
			{
				throw new ArgumentException("Corrupted AllDayEventField template.");
			}
			this.m_checkboxControl = (CheckBox)this.TemplateContainer.FindControl("AllDayEventField");
			if (this.m_checkboxControl == null)
			{
				throw new ArgumentException("Corrupted AllDayEventField template.");
			}
			this.m_checkboxControl.ToolTip = field.Title;
			this.m_checkboxControl.Visible = true;
			this.m_checkboxControl.TabIndex = this.TabIndex;
		}

		// Token: 0x0400DF32 RID: 57138
		private Label m_descriptionLabel;

		// Token: 0x0400DF33 RID: 57139
		private CheckBox m_checkboxControl;

		// Token: 0x0400DF34 RID: 57140
		private string m_startFieldName;

		// Token: 0x0400DF35 RID: 57141
		private string m_endFieldName;

		// Token: 0x0400DF36 RID: 57142
		private string m_timezoneFieldName;
	}
}
