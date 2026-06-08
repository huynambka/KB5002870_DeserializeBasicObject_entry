using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200254B RID: 9547
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPMobileSafeSelectionList : SPMobileSelectionList, IPostBackDataHandler
	{
		// Token: 0x060176B9 RID: 95929 RVA: 0x008EECA4 File Offset: 0x008ECEA4
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			if (base.IsEnabled)
			{
				if (this.Items.Count == 1)
				{
					this.SelectedIndex = Convert.ToInt32(text, CultureInfo.InvariantCulture);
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
			return this.Items != null && num2 < this.Items.Count && base.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x060176BA RID: 95930 RVA: 0x008EED2B File Offset: 0x008ECF2B
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			base.RaisePostDataChangedEvent();
		}
	}
}
