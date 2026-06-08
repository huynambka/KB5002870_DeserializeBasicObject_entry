using System;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026C6 RID: 9926
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileGeolocationFieldValidator : SPMobileFieldValidator
	{
		// Token: 0x170073C5 RID: 29637
		// (get) Token: 0x06017EE2 RID: 98018 RVA: 0x0090D180 File Offset: 0x0090B380
		internal SPFieldGeolocation GeolocationField
		{
			get
			{
				return this.Field as SPFieldGeolocation;
			}
		}

		// Token: 0x06017EE3 RID: 98019 RVA: 0x0090D190 File Offset: 0x0090B390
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
