using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:PeopleRendererWebPartBase")]
public abstract class PeopleRendererWebPartBase : WebPartLoc, IDesignTimeHtmlProvider
{
	public sealed class Person
	{
		public readonly string Name;

		public readonly string LinkUrl;

		public readonly string ImageUrl;

		public readonly string Group;

		public readonly string Email;

		public readonly string SipAddress;

		public Person(string name, string linkUrl, string imageUrl, string group, string email, string sipAddress)
		{
			Name = name;
			LinkUrl = linkUrl;
			ImageUrl = imageUrl;
			Group = group;
			Email = email;
			SipAddress = sipAddress;
		}

		public Person(string name, string linkUrl, string imageUrl)
			: this(name, linkUrl, imageUrl, null, null, null)
		{
		}

		public Person(Colleague c)
			: this(c.Title, c.Url, GetThumbnailImage(c.Profile), c.Group, (string)c.Profile["WorkEmail"].Value, (string)c.Profile["SPS-SipAddress"].Value)
		{
		}

		public Person(UserProfile user)
			: this(user.DisplayName, user.PublicUrl.ToString(), GetThumbnailImage(user), null, (string)user["WorkEmail"].Value, (string)user["SPS-SipAddress"].Value)
		{
		}
	}

	private Person[] people;

	protected virtual string ClientRenderFunction => "MySite_RenderPeople";

	protected string DivId => ((Control)(object)this).ClientID + "_div";

	protected virtual string NoPeopleMessage => null;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		people = GetPeople();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		base.RenderWebPart(output);
		output.Write("<div class=\"ms-my-people\" id=\"");
		output.Write(DivId);
		output.Write("\">");
		if (people.Length == 0)
		{
			string noPeopleMessage = NoPeopleMessage;
			if (!string.IsNullOrEmpty(noPeopleMessage))
			{
				output.Write("<center>" + HttpUtility.HtmlEncode(noPeopleMessage) + "</center>");
			}
		}
		output.Write("</div>\n");
	}

	protected abstract Person[] GetPeople();

	private static string GetThumbnailImage(UserProfile profile)
	{
		string text = profile["PictureURL"].Value as string;
		if (!string.IsNullOrEmpty(text))
		{
			return UserProfileGlobal.GetSmallThumbnailUrl(text);
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		if (people == null)
		{
			people = GetPeople();
		}
		return "\r\n      <div class=\"ms-my-people\">\r\n        <table cellspacing=\"0\" cellpadding=\"0\" width=\"100%\"><tr>" + GetPreviewPerson(people, 0) + GetPreviewPerson(people, 1) + GetPreviewPerson(people, 2) + GetPreviewPerson(people, 3) + "</tr></table>\r\n      </div>";
	}

	private static string GetPreviewPerson(Person[] people, int index)
	{
		string text = "<td width=\"25%\" class=\"ms-item\"><a href=\"#\"><img alt=\"\" ";
		string text2 = null;
		string s;
		if (people != null && people.Length > index)
		{
			text2 = people[index].ImageUrl;
			s = people[index].Name;
		}
		else
		{
			s = WCUtil.Text(htmlEncode: false, (LocStringId)(((index & 1) == 0) ? 4390 : 4391));
		}
		text = ((text2 != null) ? (text + "src=\"" + text2 + "\" ") : (text + "src=\"/_layouts/images/no_pic.gif\" width=\"50\" height=\"50\" "));
		return text + "/></a><br/><a href=\"#\">" + HttpUtility.HtmlEncode(s) + "</a></td>";
	}
}
