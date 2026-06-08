using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F8 RID: 9720
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileFieldPropertyLabel : SPMobileFieldProperty
	{
		// Token: 0x17007203 RID: 29187
		// (get) Token: 0x06017ADF RID: 96991 RVA: 0x008FF12A File Offset: 0x008FD32A
		// (set) Token: 0x06017AE0 RID: 96992 RVA: 0x008FF132 File Offset: 0x008FD332
		public string FormatString
		{
			get
			{
				return this.m_FormatString;
			}
			set
			{
				this.m_FormatString = value;
			}
		}

		// Token: 0x17007204 RID: 29188
		// (get) Token: 0x06017AE1 RID: 96993 RVA: 0x008FF13C File Offset: 0x008FD33C
		public override string DisplayName
		{
			get
			{
				if (string.IsNullOrEmpty(this.FormatString))
				{
					return string.Empty;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = base.DisplayName;
				SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
				if (spfieldLookup != null && spfieldLookup.IsDependentLookup)
				{
					int num = 2;
					StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
					string[] array = text.Split(new char[] { ':' }, num, stringSplitOptions);
					string @string = SPResource.GetString("MobileDependentLookupFieldTitle", new object[0]);
					if (array.Length == num)
					{
						text = string.Format(invariantCulture, @string, new object[]
						{
							array[0],
							array[1]
						});
					}
				}
				return string.Format(invariantCulture, this.FormatString, new object[] { text });
			}
		}

		// Token: 0x0400F2A0 RID: 62112
		private string m_FormatString = string.Empty;
	}
}
