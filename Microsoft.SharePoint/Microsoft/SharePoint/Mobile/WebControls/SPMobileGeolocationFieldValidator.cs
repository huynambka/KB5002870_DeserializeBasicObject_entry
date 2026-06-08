using System;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025E3 RID: 9699
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileGeolocationFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x1700717C RID: 29052
		// (get) Token: 0x060179E9 RID: 96745 RVA: 0x008FBC2C File Offset: 0x008F9E2C
		internal SPFieldGeolocation GeolocationField
		{
			get
			{
				return this.Field as SPFieldGeolocation;
			}
		}

		// Token: 0x060179EA RID: 96746 RVA: 0x008FBC3C File Offset: 0x008F9E3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			SPFieldGeolocation spfieldGeolocation = this.Field as SPFieldGeolocation;
			if (spfieldGeolocation == null)
			{
				return;
			}
			try
			{
				if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
				{
					throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent", new object[0]));
				}
				spfieldGeolocation.GetValidatedString(this.FieldControl.Value);
			}
			catch (SPFieldValidationException ex)
			{
				base.IsValid = false;
				base.ErrorMessage = ex.Message;
			}
		}
	}
}
