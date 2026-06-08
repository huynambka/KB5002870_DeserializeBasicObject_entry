using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003504 RID: 13572
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhereaboutListDispFormNavigation : SPMobileDispFormNavigation
	{
		// Token: 0x1700A2C3 RID: 41667
		// (get) Token: 0x0601F9E7 RID: 129511 RVA: 0x00AF86A5 File Offset: 0x00AF68A5
		protected override string TextLengthLimitKey
		{
			get
			{
				if (this.PageType == PAGETYPE.PAGE_VIEW)
				{
					return "mobile_fieldtextlimitforview";
				}
				return base.TextLengthLimitKey;
			}
		}

		// Token: 0x1700A2C4 RID: 41668
		// (get) Token: 0x0601F9E8 RID: 129512 RVA: 0x00AF86BC File Offset: 0x00AF68BC
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A2C5 RID: 41669
		// (get) Token: 0x0601F9E9 RID: 129513 RVA: 0x00AF86C0 File Offset: 0x00AF68C0
		// (set) Token: 0x0601F9EA RID: 129514 RVA: 0x00AF8726 File Offset: 0x00AF6926
		public override string Text
		{
			get
			{
				string text = base.Text;
				if (string.IsNullOrEmpty(text))
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string text2 = "Name";
					bool flag = SPMobileUtility.IsValidField(this.Item, text2);
					if (flag)
					{
						string text3 = Convert.ToString(this.Item[text2], invariantCulture);
						text = this.ExtractUserName(text3);
						if (this.NeedEllipsisRendering)
						{
							text = this.GetEllipsisString(text);
						}
					}
				}
				return text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x0601F9EB RID: 129515 RVA: 0x00AF8730 File Offset: 0x00AF6930
		internal string ExtractUserName(string source)
		{
			string text = ";#";
			string[] array = new string[] { text };
			StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
			int num = 2;
			string[] array2 = source.Split(array, num, stringSplitOptions);
			if (array2.Length == num)
			{
				return array2[num - 1];
			}
			return source;
		}
	}
}
