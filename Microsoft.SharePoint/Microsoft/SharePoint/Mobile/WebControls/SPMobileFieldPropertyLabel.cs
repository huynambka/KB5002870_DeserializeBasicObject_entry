using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200253F RID: 9535
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFieldPropertyLabel : SPMobileFieldProperty
	{
		// Token: 0x1700700C RID: 28684
		// (get) Token: 0x06017684 RID: 95876 RVA: 0x008EE3F6 File Offset: 0x008EC5F6
		// (set) Token: 0x06017685 RID: 95877 RVA: 0x008EE3FE File Offset: 0x008EC5FE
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

		// Token: 0x1700700D RID: 28685
		// (get) Token: 0x06017686 RID: 95878 RVA: 0x008EE408 File Offset: 0x008EC608
		public override string DisplayName
		{
			get
			{
				if (string.IsNullOrEmpty(this.FormatString))
				{
					return string.Empty;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = SPHttpUtility.HtmlEncode(base.DisplayName);
				SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
				if (spfieldLookup != null && spfieldLookup.IsDependentLookup)
				{
					int num = 2;
					StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
					string[] array = text.Split(new char[] { ':' }, num, stringSplitOptions);
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileDependentLookupFieldTitle", new object[0]);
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

		// Token: 0x0400F1A2 RID: 61858
		private string m_FormatString = string.Empty;
	}
}
