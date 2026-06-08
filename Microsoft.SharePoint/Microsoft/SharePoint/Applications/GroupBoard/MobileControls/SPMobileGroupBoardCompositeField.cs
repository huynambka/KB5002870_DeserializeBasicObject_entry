using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034EA RID: 13546
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardCompositeField : SPMobileFieldMetaData
	{
		// Token: 0x1700A286 RID: 41606
		// (get) Token: 0x0601F96D RID: 129389 RVA: 0x00AF706C File Offset: 0x00AF526C
		public override string DefaultTemplateName
		{
			get
			{
				string text = "MobileCompositeField";
				if (!(this.Field is SPFieldFacilities))
				{
					SPFieldLookup spfieldLookup = this.Field as SPFieldLookup;
					if (spfieldLookup != null && spfieldLookup.AllowMultipleValues && this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
					{
						text = "MobileMultiValueCompositeField";
					}
				}
				return text;
			}
		}
	}
}
