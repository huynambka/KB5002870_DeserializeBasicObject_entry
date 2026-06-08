using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePostsListItemIterator : SPMobileListItemIterator
{
	public override SPList List => MoblogUtility.GetPostsList(MobileContext);

	public override string DefaultTemplateName => "MobilePostsListItemIterator";

	internal override SPQuery ListItemQuery
	{
		get
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = QueryString;
			sPQuery.RowLimit = (uint)base.RowLimit;
			sPQuery.ViewFields = "<FieldRef Name=\"PublishedDate\"/><FieldRef Name=\"PostCategory\"/><FieldRef Name=\"Author\"/><FieldRef Name=\"NumComments\"/><FieldRef Name=\"_Level\"/><FieldRef Name=\"Title\"/>";
			return sPQuery;
		}
	}

	internal string TargetCategory => MoblogUtility.GetCategory();

	private string CurrentUserName
	{
		get
		{
			if (Web != null && Web.CurrentUser != null)
			{
				return Web.CurrentUser.Name;
			}
			return string.Empty;
		}
	}

	public override string QueryString
	{
		get
		{
			string text = "<OrderBy><FieldRef Name='PublishedDate' Ascending='FALSE' /><FieldRef Name='ID' Ascending='FALSE' /></OrderBy>";
			string text2 = "<Eq><FieldRef Name='_Level' /><Value Type='Text'>" + 1.ToString(CultureInfo.InvariantCulture) + "</Value></Eq>";
			string text3 = "<Eq><FieldRef Name='PostCategory' /><Value Type='Text'>" + SPHttpUtility.HtmlEncode(TargetCategory) + "</Value></Eq>";
			string text4 = "<Eq><FieldRef Name='Author' /><Value Type='Text'>" + SPHttpUtility.HtmlEncode(CurrentUserName) + "</Value></Eq>";
			string text5 = "<Leq><FieldRef Name='PublishedDate' /><Value Type='DateTime'><Today/></Value></Leq>";
			string urlKey = "ViewType";
			int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(Context, urlKey);
			if (urlKeyValueAsInt != 2)
			{
				if (!string.IsNullOrEmpty(TargetCategory))
				{
					string text6 = text;
					return text6 + "<Where><And><And>" + text2 + text3 + "</And>" + text5 + "</And></Where>";
				}
				string text7 = text;
				return text7 + "<Where><And>" + text2 + text5 + "</And></Where>";
			}
			if (string.IsNullOrEmpty(TargetCategory))
			{
				string text8 = text;
				return text8 + "<Where><And><And>" + text2 + text4 + "</And>" + text5 + "</And></Where>";
			}
			string text9 = text;
			return text9 + "<Where><And><And>" + text2 + text3 + "</And><And>" + text4 + text5 + "</And></And></Where>";
		}
	}
}
