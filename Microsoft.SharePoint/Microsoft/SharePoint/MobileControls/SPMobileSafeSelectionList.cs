using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002602 RID: 9730
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPMobileSafeSelectionList : SPMobileSelectionList, IPostBackDataHandler
	{
		// Token: 0x06017B0E RID: 97038 RVA: 0x008FF9B0 File Offset: 0x008FDBB0
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			if (base.IsMultiSelect)
			{
				if (base.Items.Count == 1)
				{
					base.SelectedIndex = Convert.ToInt32(text, CultureInfo.InvariantCulture);
					return true;
				}
				int num = text.LastIndexOf(",", StringComparison.Ordinal);
				if (num != -1)
				{
					text = text.Substring(num + 1);
				}
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			int num2 = Convert.ToInt32(text, invariantCulture);
			return base.Items != null && num2 < base.Items.Count && base.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06017B0F RID: 97039 RVA: 0x008FFA37 File Offset: 0x008FDC37
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			base.RaisePostDataChangedEvent();
		}
	}
}
