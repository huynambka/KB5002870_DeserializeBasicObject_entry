using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileDateTimeFieldValidator : SPMobileFieldValidator
{
	internal SPFieldDateTime DateField => Field as SPFieldDateTime;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		base.Validate();
		object value = FieldControl.Value;
		if (value == null && DateField != null)
		{
			base.IsValid = !DateField.Required;
			return;
		}
		SPCalendarType currentCalendarType = ((SPMobileDateTimeField)FieldControl).CurrentCalendarType;
		if (value is DateTime)
		{
			bool flag = SPMobileDateTimeCommon.IsValidDate((DateTime)value, currentCalendarType);
			if (flag && Field.Id == SPBuiltInFieldId.EndDate)
			{
				DateTime? dateTime = null;
				DateTime dateTime2 = (DateTime)value;
				foreach (Control item in SPContext.Current.FormContext.FieldControlCollection)
				{
					if (item is SPMobileDateTimeField sPMobileDateTimeField && sPMobileDateTimeField.Field.Id == SPBuiltInFieldId.StartDate && sPMobileDateTimeField.Value is DateTime)
					{
						dateTime = (DateTime)sPMobileDateTimeField.Value;
					}
				}
				if (dateTime.HasValue)
				{
					DateTime value2 = dateTime2;
					DateTime? dateTime3 = dateTime;
					if (value2 < dateTime3)
					{
						base.IsValid = false;
						base.ErrorMessage = SPResource.GetString("StartDateAfterEndDate");
						return;
					}
				}
			}
			base.IsValid = flag;
		}
		else if (value is string text)
		{
			base.IsValid = !text.Equals("#VALUE!");
		}
		if (!base.IsValid)
		{
			base.ErrorMessage = SPMobileDateTimeCommon.GetDateTimeOutOfRangeErrorMessage(currentCalendarType);
		}
	}
}
