using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025DD RID: 9693
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileDateTimeFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x17007177 RID: 29047
		// (get) Token: 0x060179D8 RID: 96728 RVA: 0x008FB7AC File Offset: 0x008F99AC
		internal SPFieldDateTime DateField
		{
			get
			{
				return this.Field as SPFieldDateTime;
			}
		}

		// Token: 0x060179D9 RID: 96729 RVA: 0x008FB7BC File Offset: 0x008F99BC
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
						base.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "StartDateAfterEndDate", new object[0]);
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
