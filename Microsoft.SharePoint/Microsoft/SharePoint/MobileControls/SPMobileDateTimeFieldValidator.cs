using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026C0 RID: 9920
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileDateTimeFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x170073C0 RID: 29632
		// (get) Token: 0x06017ED1 RID: 98001 RVA: 0x0090CD0C File Offset: 0x0090AF0C
		internal SPFieldDateTime DateField
		{
			get
			{
				return this.Field as SPFieldDateTime;
			}
		}

		// Token: 0x06017ED2 RID: 98002 RVA: 0x0090CD1C File Offset: 0x0090AF1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			base.Validate();
			object value = this.FieldControl.Value;
			if (value == null && this.DateField != null)
			{
				base.IsValid = !this.DateField.Required;
				return;
			}
			SPCalendarType currentCalendarType = ((SPMobileDateTimeField)this.FieldControl).CurrentCalendarType;
			if (value is DateTime)
			{
				bool flag = SPMobileDateTimeCommon.IsValidDate((DateTime)value, currentCalendarType);
				if (flag && this.Field.Id == SPBuiltInFieldId.EndDate)
				{
					DateTime? dateTime = null;
					DateTime dateTime2 = (DateTime)value;
					foreach (object obj in SPContext.Current.FormContext.FieldControlCollection)
					{
						Control control = (Control)obj;
						SPMobileDateTimeField spmobileDateTimeField = control as SPMobileDateTimeField;
						if (spmobileDateTimeField != null && spmobileDateTimeField.Field.Id == SPBuiltInFieldId.StartDate && spmobileDateTimeField.Value is DateTime)
						{
							dateTime = new DateTime?((DateTime)spmobileDateTimeField.Value);
						}
					}
					if (dateTime != null && dateTime2 < dateTime)
					{
						base.IsValid = false;
						base.ErrorMessage = SPResource.GetString("StartDateAfterEndDate", new object[0]);
						return;
					}
				}
				base.IsValid = flag;
			}
			else
			{
				string text = value as string;
				if (text != null)
				{
					base.IsValid = !text.Equals("#VALUE!");
				}
			}
			if (!base.IsValid)
			{
				base.ErrorMessage = SPMobileDateTimeCommon.GetDateTimeOutOfRangeErrorMessage(currentCalendarType);
			}
		}
	}
}
