using System;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class PageNavigation : SharepointLayoutsPageBase
{
	private const string ChildNavFormat = "{0},{1},{2},{3}, {4};";

	private const string NavValueFormat = "{0}:{1}:{2}:{3}";

	private const string ChildNavValues = "<input type=\"hidden\" id=\"{0}\" value=\"{1}\" />";

	protected HtmlInputHidden changedNavs;

	protected HtmlInputHidden currentNavPosn;

	protected HtmlInputHidden currentNavId;

	protected HtmlInputButton btnCancel;

	protected HtmlInputButton btnSubmit;

	protected HtmlInputButton helpBtn;

	protected HtmlSelect parentSelectBox;

	protected ListBox childrenSelectBox;

	protected HtmlGenericControl testDiv;

	protected ListBox navItems;

	protected string helpHookupScript = string.Empty;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	private void Page_Load(object sender, EventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		SPWeb web = SPContext.Current.Web;
		if (((Page)this).IsPostBack)
		{
			SPUtility.ValidateFormDigest();
			Navigation val = new Navigation(web);
			val.UpdatePageNavigation(Guid.Empty, changedNavs.Value);
			val.Update();
			((Page)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "closeWindow", "commitWindow();", addScriptTags: true);
		}
		SPNavigationNodeCollection globalNodes = web.Navigation.GlobalNodes;
		PopulateControls(globalNodes, web);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)this).OnPreRender(e);
	}

	private void PopulateControls(SPNavigationNodeCollection navNodeCollection, SPWeb web)
	{
		navItems.Items.Clear();
		parentSelectBox.Items.Clear();
		parentSelectBox.Items.Add(new ListItem(Loc.Get("CP_RootNode"), "0"));
		string text = "new";
		string value = "new";
		int num = -1;
		string text2 = null;
		string text3 = "-1";
		string text4 = ((Control)(object)this).Context.Request.QueryString["PBE"];
		if (text4 != null)
		{
			SPFile file = web.GetFile(text4);
			text2 = file.ServerRelativeUrl;
		}
		StringBuilder stringBuilder = new StringBuilder();
		testDiv.InnerHtml = "";
		for (int i = 0; i < ((SPBaseCollection)navNodeCollection).Count; i++)
		{
			SPNavigationNode val = navNodeCollection[i];
			if (!Navigation.IsNavNodeVisible(val))
			{
				continue;
			}
			ListItem item = new ListItem(val.Title, val.Id.ToString(CultureInfo.InvariantCulture));
			parentSelectBox.Items.Add(item);
			HtmlInputHidden htmlInputHidden = new HtmlInputHidden();
			htmlInputHidden.ID = val.Id + "_children";
			string text5 = ((i > 0) ? navNodeCollection[i - 1].Id.ToString() : "-1");
			string value2 = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", val.Id, val.ParentId, i, text5);
			item = new ListItem(val.Title, value2);
			navItems.Items.Add(item);
			if (text2 == val.Url)
			{
				item.Selected = true;
				text3 = text5;
				text = val.ParentId.ToString(CultureInfo.InvariantCulture);
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0},{1},{2},{3}, {4};", val.Title, val.Id, i, val.ParentId, text5);
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int j = 0; j < ((SPBaseCollection)val.Children).Count; j++)
			{
				SPNavigationNode val2 = val.Children[j];
				if (Navigation.IsNavNodeVisible(val2))
				{
					ListItem listItem = new ListItem(val2.Title.PadLeft(val2.Title.Length + 3, Convert.ToChar(160)), val2.Id.ToString(CultureInfo.InvariantCulture) + ":" + val2.ParentId.ToString(CultureInfo.InvariantCulture) + ":" + j.ToString(CultureInfo.InvariantCulture));
					navItems.Items.Add(listItem);
					if (text2 == val2.Url)
					{
						listItem.Selected = true;
					}
					string text6 = ((j > 0) ? val.Children[j - 1].Id.ToString() : "-1");
					stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0},{1},{2},{3}, {4};", val2.Title, val2.Id, j, val2.ParentId, text6);
				}
			}
			htmlInputHidden.Value = stringBuilder2.ToString();
			htmlInputHidden.Visible = true;
			string text7 = string.Format(CultureInfo.InvariantCulture, "<input type=\"hidden\" id=\"{0}\" value=\"{1}\" />", new object[2]
			{
				val.Id + "_children",
				HttpUtility.HtmlEncode(stringBuilder2.ToString())
			});
			testDiv.InnerHtml += text7;
		}
		testDiv.InnerHtml += string.Format(CultureInfo.InvariantCulture, "<input type=\"hidden\" id=\"{0}\" value=\"{1}\" />", new object[2]
		{
			"0_children",
			HttpUtility.HtmlEncode(stringBuilder.ToString())
		});
		currentNavPosn.Value = "old_p=" + text + ";old_psId=" + text3;
		parentSelectBox.Value = text;
		SPNavigationNodeCollection val3 = ((num > -1) ? navNodeCollection[num].Children : navNodeCollection);
		if (((Page)this).Request.QueryString["eid"] != null)
		{
			currentNavId.Value = ((Page)this).Request.QueryString["eid"];
		}
		else
		{
			currentNavId.Value = value;
		}
		childrenSelectBox.Items.Clear();
		for (int k = 0; k < ((SPBaseCollection)val3).Count; k++)
		{
			SPNavigationNode val4 = val3[k];
			ListItem listItem2 = new ListItem(val4.Title, val4.Id.ToString(CultureInfo.InvariantCulture));
			listItem2.Attributes.Add("old_p", val4.ParentId.ToString(CultureInfo.InvariantCulture));
			listItem2.Attributes.Add("old_r", k.ToString(CultureInfo.InvariantCulture));
			childrenSelectBox.Items.Add(listItem2);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		((AdminPageBase)this).OnInit(e);
	}

	private void InitializeComponent()
	{
		((Control)this).Load += Page_Load;
	}
}
