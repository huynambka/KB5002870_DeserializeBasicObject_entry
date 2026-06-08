using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200265D RID: 9821
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsListItemIterator : SPMobileListItemIterator
	{
		// Token: 0x170072C9 RID: 29385
		// (get) Token: 0x06017CD9 RID: 97497 RVA: 0x00906974 File Offset: 0x00904B74
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileCommentsListItemIterator";
			}
		}

		// Token: 0x170072CA RID: 29386
		// (get) Token: 0x06017CDA RID: 97498 RVA: 0x0090697C File Offset: 0x00904B7C
		internal override SPQuery ListItemQuery
		{
			get
			{
				return new SPQuery
				{
					Query = this.QueryString,
					RowLimit = (uint)base.RowLimit,
					ViewFields = "<FieldRef Name=\"PostTitle\"/><FieldRef Name=\"Body\"/><FieldRef Name=\"Author\"/><FieldRef Name=\"Modified\"/><FieldRef Name=\"Title\"/>"
				};
			}
		}

		// Token: 0x170072CB RID: 29387
		// (get) Token: 0x06017CDB RID: 97499 RVA: 0x009069B8 File Offset: 0x00904BB8
		internal string TargetPostTitle
		{
			get
			{
				SPList postsList = MoblogUtility.GetPostsList(this.MobileContext);
				int postId = MoblogUtility.GetPostId();
				if (postsList != null && postId != -1)
				{
					try
					{
						SPListItem itemByIdSelectedFields = postsList.GetItemByIdSelectedFields(postId, new string[] { "Title" });
						return itemByIdSelectedFields.Title;
					}
					catch (ArgumentException)
					{
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x170072CC RID: 29388
		// (get) Token: 0x06017CDC RID: 97500 RVA: 0x00906A1C File Offset: 0x00904C1C
		public override string QueryString
		{
			get
			{
				return "<OrderBy><FieldRef Name='Modified' Ascending='FALSE' /></OrderBy><Where><Eq><FieldRef Name='PostTitle' /><Value Type='Text'>" + SPHttpUtility.HtmlEncode(this.TargetPostTitle) + "</Value></Eq></Where>";
			}
		}
	}
}
