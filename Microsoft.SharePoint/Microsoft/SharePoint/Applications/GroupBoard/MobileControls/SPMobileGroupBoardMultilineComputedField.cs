using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F0 RID: 13552
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileGroupBoardMultilineComputedField : SPMobileComputedField
	{
		// Token: 0x0601F98A RID: 129418 RVA: 0x00AF7654 File Offset: 0x00AF5854
		protected override MobileControl CreateControlAsLabel()
		{
			if (this.Field == null)
			{
				return null;
			}
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (!string.IsNullOrEmpty(text))
			{
				if (this.NeedEllipsisRendering)
				{
					text = this.GetEllipsisString(text);
				}
				int num = text.IndexOf('\r');
				if (num != -1)
				{
					text = SPMobileUtility.GetEllipsisString(text, num);
				}
				this.LabelControl.Text = text;
			}
			return this.LabelControl;
		}
	}
}
