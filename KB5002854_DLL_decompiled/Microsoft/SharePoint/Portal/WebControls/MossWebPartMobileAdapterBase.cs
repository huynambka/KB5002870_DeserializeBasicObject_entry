using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.Adapters;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.MobileControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

public abstract class MossWebPartMobileAdapterBase : WebPartMobileAdapter
{
	private string m_moreText = SPResource.GetString("HelpUIMoreItems", new object[0]);

	private IMobileControlCreator m_controlCreator;

	private IProfileManipulator m_profileManipulator;

	private UserProfile m_profile;

	private int m_itemCount;

	private int m_itemCountForSummaryView = 3;

	internal IMobileControlCreator ControlCreator
	{
		get
		{
			IMobileControlCreator obj = m_controlCreator ?? new MobileControlCreator();
			IMobileControlCreator result = obj;
			m_controlCreator = obj;
			return result;
		}
	}

	internal IProfileManipulator ProfileManipulator
	{
		get
		{
			IProfileManipulator obj = m_profileManipulator ?? new ProfileManipulator(((ControlAdapter)this).Page);
			IProfileManipulator result = obj;
			m_profileManipulator = obj;
			return result;
		}
	}

	protected virtual UserProfile Profile
	{
		get
		{
			if (m_profile == null)
			{
				ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader((Page)(object)((WebPartMobileAdapter)this).MobilePage);
				m_profile = profilePropertyLoader.ProfileLoaded;
			}
			return m_profile;
		}
	}

	protected virtual int ItemCount
	{
		get
		{
			return m_itemCount;
		}
		set
		{
			m_itemCount = value;
		}
	}

	protected virtual int ItemCountForSummaryView
	{
		get
		{
			return m_itemCountForSummaryView;
		}
		set
		{
			m_itemCountForSummaryView = value;
		}
	}

	protected override string DetailViewPageUrl
	{
		get
		{
			string text = ((WebPartMobileAdapter)this).DetailViewPageUrl;
			if (ProfileManipulator.ProfilePropertyLoader != null && !ProfileManipulator.IsProfileOwner)
			{
				string profileValue = ProfileManipulator.GetProfileValue("AccountName");
				text = text + "&accountname=" + SPHttpUtility.UrlKeyValueEncode(profileValue);
			}
			return text;
		}
	}

	protected virtual void CreateControlsForWebPartHeader(WebPartIconLink iconLink)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		System.Web.UI.MobileControls.Image image = ((WebPartMobileAdapter)this).CreateWebPartIcon(iconLink);
		image.BreakAfter = false;
		LiteralText child = ControlCreator.CreateLiteralTextControl(" ", breakAfter: false);
		System.Web.UI.MobileControls.Label label = CreateMossWebPartLabel();
		if (label != null)
		{
			label.BreakAfter = false;
			string text = Convert.ToString(ItemCount, CultureInfo.InvariantCulture);
			string format = " " + WCUtil.Text(htmlEncode: false, (LocStringId)7664);
			text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
			System.Web.UI.MobileControls.Label label2 = ControlCreator.CreateLabelControl(text, bold: true, breakAfter: true);
			label2.StyleReference = "MobileItemCountLabelStyle";
			((WebPartMobileAdapter)this).Controls.Add(image);
			((WebPartMobileAdapter)this).Controls.Add(child);
			((WebPartMobileAdapter)this).Controls.Add(label);
			((WebPartMobileAdapter)this).Controls.Add(label2);
		}
	}

	protected System.Web.UI.MobileControls.Image CreateBirthDayItemBulletControl()
	{
		return ControlCreator.CreateImageControl(ResourceFilePath.SharedImageUrl("coll_anniv.png"), breakAfter: false);
	}

	protected System.Web.UI.MobileControls.Image CreateItemBulletControl()
	{
		return ControlCreator.CreateImageControl(((WebPartMobileAdapter)this).ItemBulletIconUrl, breakAfter: false);
	}

	protected virtual Link CreateMoreLinkControl()
	{
		System.Web.UI.MobileControls.Image image = ((WebPartMobileAdapter)this).CreateWebPartIcon((WebPartIconLink)1);
		Link link = new Link();
		link.Text = m_moreText;
		link.NavigateUrl = image.NavigateUrl;
		return link;
	}

	protected virtual System.Web.UI.MobileControls.Label CreateMossWebPartLabel()
	{
		return ((WebPartMobileAdapter)this).CreateWebPartLabel();
	}

	protected virtual void CreateControlsForWebPartHeaderAdv(WebPartIconLink iconLink)
	{
		System.Web.UI.WebControls.Label label = CreateMossWebPartLabelAdv();
		if (label != null)
		{
			string text = Convert.ToString(ItemCount, CultureInfo.InvariantCulture);
			string format = " " + WCUtil.Text(htmlEncode: false, (LocStringId)7664);
			text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
			System.Web.UI.WebControls.Label child = CreateLabelControlAdv(text);
			((WebPartMobileAdapter)this).Controls.Add(label);
			((WebPartMobileAdapter)this).Controls.Add(child);
			((WebPartMobileAdapter)this).Controls.Add(new LiteralControl("<br/>"));
		}
	}

	protected virtual System.Web.UI.WebControls.Label CreateMossWebPartLabelAdv()
	{
		return ((WebPartMobileAdapter)this).CreateWebPartLabelAdv();
	}

	protected virtual System.Web.UI.WebControls.Label CreateLabelControlAdv(string text)
	{
		System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
		label.Text = SPHttpUtility.HtmlEncode(MobileUtility.RemoveNewlines(text));
		label.CssClass = "mb-wp-title-text";
		return label;
	}

	protected Literal CreateLiteralTextControlAdv(string text)
	{
		Literal literal = new Literal();
		literal.Text = text;
		return literal;
	}

	protected System.Web.UI.WebControls.Image CreateItemBulletControlAdv()
	{
		System.Web.UI.WebControls.Image image = new System.Web.UI.WebControls.Image();
		image.ImageUrl = ((WebPartMobileAdapter)this).ItemBulletIconUrl;
		return image;
	}

	protected virtual HyperLink CreateMoreLinkControlAdv()
	{
		System.Web.UI.WebControls.Image image = ((WebPartMobileAdapter)this).CreateWebPartIconAdv((WebPartIconLink)1);
		HyperLink hyperLink = new HyperLink();
		hyperLink.Text = m_moreText;
		hyperLink.NavigateUrl = image.ImageUrl;
		hyperLink.CssClass = "mb-wp-more-link";
		return hyperLink;
	}
}
