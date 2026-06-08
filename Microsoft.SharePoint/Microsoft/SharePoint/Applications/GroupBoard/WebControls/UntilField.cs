using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003594 RID: 13716
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class UntilField : DateTimeField
	{
		// Token: 0x1700A3C8 RID: 41928
		// (get) Token: 0x0601FE47 RID: 130631 RVA: 0x00B0D453 File Offset: 0x00B0B653
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardUntilField";
			}
		}

		// Token: 0x1700A3C9 RID: 41929
		// (get) Token: 0x0601FE48 RID: 130632 RVA: 0x00B0D45C File Offset: 0x00B0B65C
		// (set) Token: 0x0601FE49 RID: 130633 RVA: 0x00B0D4D0 File Offset: 0x00B0B6D0
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				if (!this.m_until.Checked || this.m_dateTimeControl.IsDateEmpty)
				{
					return null;
				}
				if (this.m_dateTimeControl.SelectedDate == DateTime.MaxValue)
				{
					return null;
				}
				DateTime selectedDate = this.m_dateTimeControl.SelectedDate;
				return timeZone.UTCToLocalTime(selectedDate);
			}
			set
			{
				this.EnsureChildControls();
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				DateTime dateTime;
				if (value != null)
				{
					dateTime = timeZone.LocalTimeToUTC((DateTime)value);
					this.m_until.Checked = true;
				}
				else
				{
					dateTime = DateTime.UtcNow;
					this.m_until.Checked = false;
				}
				this.m_dateTimeControl.SelectedDate = dateTime;
			}
		}

		// Token: 0x0601FE4A RID: 130634 RVA: 0x00B0D530 File Offset: 0x00B0B730
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.m_until != null && !this.m_until.Checked)
			{
				this.Page.Validators.Remove(this.m_dateTimeControl);
			}
		}

		// Token: 0x0601FE4B RID: 130635 RVA: 0x00B0D564 File Offset: 0x00B0B764
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (base.ControlMode != SPControlMode.Display)
			{
				GroupBoardUtility.RegisterGroupBoardScript(this.Web, this.Page);
				if (!SPPageContentManager.IsStartupScriptRegistered(this.Page, base.GetType(), "page_ready_until_field"))
				{
					SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "page_ready_until_field", GroupBoardUtility.GetPageReadyScript("SPUntil", this.m_until.ClientID));
				}
				if (!this.m_until.Checked)
				{
					this.m_dateTimeControl.Enabled = false;
					DateTime utcNow = DateTime.UtcNow;
					DateTime dateTime = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute - utcNow.Minute % 5, 0);
					dateTime = dateTime.AddMinutes(30.0);
					this.m_dateTimeControl.SelectedDate = dateTime;
				}
			}
		}

		// Token: 0x0601FE4C RID: 130636 RVA: 0x00B0D64C File Offset: 0x00B0B84C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if ((SPFieldDateTime)this.Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.m_until = (CheckBox)this.TemplateContainer.FindControl("chkUntil");
			if (this.m_until == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "chkUntil" }));
			}
			this.m_until.Attributes["onclick"] = "Whereabouts_ToggleDateTimeControl('SPUntil','" + this.m_until.ClientID + "');";
			this.m_dateTimeControl = (DateTimeControl)this.TemplateContainer.FindControl("DateTimeField");
			if (this.m_dateTimeControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "DateTimeField" }));
			}
		}

		// Token: 0x0601FE4D RID: 130637 RVA: 0x00B0D740 File Offset: 0x00B0B940
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			if (this.m_until.Checked)
			{
				if (this.m_dateTimeControl.IsDateEmpty && this.m_dateTimeControl.SelectedDate != DateTime.MaxValue)
				{
					base.IsValid = false;
					base.ErrorMessage = SPResource.GetString("WAUntilFieldValidateErrorMessage", new object[0]);
					return;
				}
				object obj = null;
				foreach (object obj2 in base.ItemContext.FormContext.FieldControlCollection)
				{
					Control control = (Control)obj2;
					DateTimeField dateTimeField = control as DateTimeField;
					if (dateTimeField != null && dateTimeField.Field.InternalName == "From")
					{
						obj = dateTimeField.Value;
						break;
					}
				}
				if (obj != null && this.Value != null)
				{
					DateTime dateTime = (DateTime)obj;
					DateTime dateTime2 = (DateTime)this.Value;
					if (dateTime > dateTime2)
					{
						base.IsValid = false;
						base.ErrorMessage = SPResource.GetString("WAFromUntilFieldValidateErrorMessage", new object[0]);
						return;
					}
				}
			}
			base.Validate();
		}

		// Token: 0x04019FFA RID: 106490
		private CheckBox m_until;

		// Token: 0x04019FFB RID: 106491
		private DateTimeControl m_dateTimeControl;
	}
}
