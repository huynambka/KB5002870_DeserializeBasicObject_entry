using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003575 RID: 13685
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DateTimeSRField : DateTimeField
	{
		// Token: 0x1700A37F RID: 41855
		// (get) Token: 0x0601FD65 RID: 130405 RVA: 0x00B095BB File Offset: 0x00B077BB
		// (set) Token: 0x0601FD66 RID: 130406 RVA: 0x00B095C3 File Offset: 0x00B077C3
		public DateTimeSRField.OuterValidate ValidateDelegate
		{
			get
			{
				return this.m_validateDelegate;
			}
			set
			{
				this.m_validateDelegate = value;
			}
		}

		// Token: 0x1700A380 RID: 41856
		// (get) Token: 0x0601FD67 RID: 130407 RVA: 0x00B095CC File Offset: 0x00B077CC
		// (set) Token: 0x0601FD68 RID: 130408 RVA: 0x00B095D4 File Offset: 0x00B077D4
		public DateTime DefaultDateTime
		{
			get
			{
				return this.m_defaultDateTime;
			}
			set
			{
				this.m_defaultDateSet = true;
				this.m_defaultDateTime = value;
			}
		}

		// Token: 0x0601FD69 RID: 130409 RVA: 0x00B095E4 File Offset: 0x00B077E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			base.Validate();
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			if (this.ValidateDelegate != null)
			{
				OuterValidateResult outerValidateResult = this.ValidateDelegate(this.ListItem, base.ControlMode);
				if (!outerValidateResult.IsValid)
				{
					base.IsValid = false;
					base.ErrorMessage = outerValidateResult.ErrorMessage;
				}
			}
		}

		// Token: 0x1700A381 RID: 41857
		// (get) Token: 0x0601FD6A RID: 130410 RVA: 0x00B09644 File Offset: 0x00B07844
		private bool IsFirstNewItemRender
		{
			get
			{
				return !this.Page.IsPostBack && base.ControlMode == SPControlMode.New;
			}
		}

		// Token: 0x0601FD6B RID: 130411 RVA: 0x00B09660 File Offset: 0x00B07860
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.IsFirstNewItemRender && this.m_defaultDateSet)
			{
				DateTimeControl dateTimeControl = (DateTimeControl)this.TemplateContainer.FindControl("DateTimeField");
				GroupBoardUtility.Assert(dateTimeControl != null);
				dateTimeControl.SelectedDate = this.DefaultDateTime;
			}
			base.OnPreRender(e);
		}

		// Token: 0x04019FC1 RID: 106433
		private DateTimeSRField.OuterValidate m_validateDelegate;

		// Token: 0x04019FC2 RID: 106434
		private bool m_defaultDateSet;

		// Token: 0x04019FC3 RID: 106435
		private DateTime m_defaultDateTime;

		// Token: 0x02003576 RID: 13686
		// (Invoke) Token: 0x0601FD6E RID: 130414
		public delegate OuterValidateResult OuterValidate(SPItem current, SPControlMode mode);
	}
}
