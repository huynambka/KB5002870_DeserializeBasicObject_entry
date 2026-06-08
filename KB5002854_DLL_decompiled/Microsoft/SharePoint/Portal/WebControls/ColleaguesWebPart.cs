using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ColleaguesWebPart : PeopleRendererWebPartBase
{
	private PeopleRenderer m_PeopleRenderer = new PeopleRenderer();

	private UserProfile profile;

	private bool hasColleagues;

	private bool isMySpace;

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("PeopleRendererWebPart_MaxRows_PropertyName", "", "")]
	[WebBrowsable(true)]
	public int MaxRows
	{
		get
		{
			return m_PeopleRenderer.DisplayStyle.MaxRows;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentOutOfRangeException("MaxRows", "Cannot be less than one.");
			}
			m_PeopleRenderer.DisplayStyle.MaxRows = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("PeopleRendererWebPart_ShowNames_PropertyName", "", "")]
	[WebBrowsable(true)]
	public bool ShowNames
	{
		get
		{
			return m_PeopleRenderer.DisplayStyle.ShowCaption;
		}
		set
		{
			m_PeopleRenderer.DisplayStyle.ShowCaption = value;
		}
	}

	protected override string NoPeopleMessage
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			LocStringId locId = (LocStringId)(isMySpace ? 1973 : 1972);
			return WCUtil.Text(htmlEncode: false, locId);
		}
	}

	protected override string ClientRenderFunction => "MySite_ColleaguesWpRender";

	protected override void OnPreRender(EventArgs e)
	{
		m_PeopleRenderer.Initialize(((Control)(object)this).Page);
		m_PeopleRenderer.DisplayStyle.MaxRows = MaxRows;
		base.OnPreRender(e);
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		base.RenderWebPart(output);
		if (hasColleagues || isMySpace)
		{
			if (hasColleagues)
			{
				Person[] array = GetPeople();
				ULS.SendTraceTag(3541027u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, $"FeatureUsageEvent: Rendering CollaguesWebPart with {array.Length} colleagues");
				m_PeopleRenderer.AttachDataSource(array);
				m_PeopleRenderer.RenderPeople(((Control)(object)this).ClientID, ClientRenderFunction);
			}
			else
			{
				ULS.SendTraceTag(3541056u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "FeatureUsageEvent: Rendering CollaguesWebPart with no colleagues");
			}
			output.Write("<div id=\"" + ((Control)(object)this).ClientID + "_div_managelink\"");
			if (!isMySpace)
			{
				output.Write(" style=\"display:none;\"");
			}
			output.Write(">");
			output.Write("<div class=\"ms-wpendline\"></div>");
			output.Write("<div>");
			output.Write("<span style=\"height:8px;width:8px;position:relative;display:inline-block;overflow:hidden;\"><img src=\"/_layouts/15/images/mossfgimg.png?rev=43\" alt=\"\" style=\"left:-0px !important;top:-364px !important;position:absolute;\"  /></span>");
			output.Write("<a style=\"padding-left:5px;\" class=\"ms-addnew\" href=\"");
			string mySitePortalLayoutsUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(ProfileLoader.GetProfileLoader().GetUserProfile(), "MyContactLinks.aspx");
			mySitePortalLayoutsUrl = UrlUtility.SafeAppendQueryStringParameter(mySitePortalLayoutsUrl, "accountname", (string)profile["AccountName"].Value);
			output.Write(HttpUtility.HtmlAttributeEncode(mySitePortalLayoutsUrl));
			output.Write("\">");
			output.Write(WCUtil.Text((LocStringId)(isMySpace ? 1896 : 1897)));
			output.Write("</a>");
			output.Write("</div>");
			output.Write("</div>");
		}
	}

	protected override Person[] GetPeople()
	{
		if (profile == null)
		{
			IPersonalPage personalPage = ((Control)(object)this).Page as IPersonalPage;
			profile = ((personalPage != null && personalPage.Profile != null) ? personalPage.Profile : MySiteUserControlHelpers.GetUserProfile());
			isMySpace = profile != null && profile.IsSelf;
		}
		if (profile == null)
		{
			hasColleagues = false;
			return new Person[0];
		}
		ContactLinkProvider contactLinkProvider = new ContactLinkProvider();
		contactLinkProvider.EnableSampleData = false;
		contactLinkProvider.OnInit(profile);
		PrivacyItem[] items = contactLinkProvider.GetItems(((Control)(object)this).Page);
		Person[] array = new Person[items.Length];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i] = new Person((Colleague)items[i]);
		}
		hasColleagues = array.Length != 0;
		return array;
	}
}
