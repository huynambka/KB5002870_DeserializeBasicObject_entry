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
	// Token: 0x02003579 RID: 13689
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FromField : DateTimeField
	{
		// Token: 0x1700A385 RID: 41861
		// (get) Token: 0x0601FD7D RID: 130429 RVA: 0x00B09FBA File Offset: 0x00B081BA
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardFromField";
			}
		}

		// Token: 0x1700A386 RID: 41862
		// (get) Token: 0x0601FD7E RID: 130430 RVA: 0x00B09FC4 File Offset: 0x00B081C4
		// (set) Token: 0x0601FD7F RID: 130431 RVA: 0x00B0A038 File Offset: 0x00B08238
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				if (!this.m_from.Checked || this.m_dateTimeControl.IsDateEmpty)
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
					this.m_from.Checked = true;
				}
				else
				{
					dateTime = DateTime.UtcNow;
					this.m_from.Checked = false;
				}
				this.m_dateTimeControl.SelectedDate = dateTime;
			}
		}

		// Token: 0x0601FD80 RID: 130432 RVA: 0x00B0A098 File Offset: 0x00B08298
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.m_from != null && !this.m_from.Checked)
			{
				this.Page.Validators.Remove(this.m_dateTimeControl);
			}
		}

		// Token: 0x0601FD81 RID: 130433 RVA: 0x00B0A0CC File Offset: 0x00B082CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (base.ControlMode != SPControlMode.Display)
			{
				GroupBoardUtility.RegisterGroupBoardScript(this.Web, this.Page);
				if (!SPPageContentManager.IsStartupScriptRegistered(this.Page, base.GetType(), "page_ready_from_field"))
				{
					SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "page_ready_from_field", GroupBoardUtility.GetPageReadyScript("SPFrom", this.m_from.ClientID));
				}
				if (!this.m_from.Checked)
				{
					this.m_dateTimeControl.Enabled = false;
					DateTime utcNow = DateTime.UtcNow;
					DateTime dateTime = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute - utcNow.Minute % 5, 0);
					this.m_dateTimeControl.SelectedDate = dateTime;
				}
			}
		}

		// Token: 0x0601FD82 RID: 130434 RVA: 0x00B0A1A0 File Offset: 0x00B083A0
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
			this.m_from = (CheckBox)this.TemplateContainer.FindControl("chkFrom");
			if (this.m_from == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "chkFrom" }));
			}
			this.m_from.Attributes["onclick"] = "Whereabouts_ToggleDateTimeControl('SPFrom','" + this.m_from.ClientID + "');";
			this.m_dateTimeControl = (DateTimeControl)this.TemplateContainer.FindControl("DateTimeField");
			if (this.m_dateTimeControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "DateTimeField" }));
			}
		}

		// Token: 0x0601FD83 RID: 130435 RVA: 0x00B0A294 File Offset: 0x00B08494
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			if (this.m_from.Checked)
			{
				if (this.m_dateTimeControl.IsDateEmpty && this.m_dateTimeControl.SelectedDate != DateTime.MaxValue)
				{
					base.IsValid = false;
					base.ErrorMessage = SPResource.GetString("WAFromFieldValidateErrorMessage", new object[0]);
					return;
				}
				object obj = null;
				foreach (object obj2 in base.ItemContext.FormContext.FieldControlCollection)
				{
					Control control = (Control)obj2;
					DateTimeField dateTimeField = control as DateTimeField;
					if (dateTimeField != null && dateTimeField.Field.InternalName == "Until")
					{
						obj = dateTimeField.Value;
						break;
					}
				}
				if (obj != null && this.Value != null)
				{
					DateTime dateTime = (DateTime)this.Value;
					DateTime dateTime2 = (DateTime)obj;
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

		// Token: 0x04019FC9 RID: 106441
		private CheckBox m_from;

		// Token: 0x04019FCA RID: 106442
		private DateTimeControl m_dateTimeControl;
	}
}
