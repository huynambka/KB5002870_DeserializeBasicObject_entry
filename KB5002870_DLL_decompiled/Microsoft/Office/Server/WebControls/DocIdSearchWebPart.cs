using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

[XmlRoot(Namespace = "urn:schemas-microsoft-com:DocIdSearch")]
public class DocIdSearchWebPart : WebPart
{
	private TextBox searchTextBox = new TextBox();

	private LinkButton searchButton = new LinkButton();

	private Image searchButtonImage = new Image();

	private bool m_visible = true;

	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
	}

	protected override void CreateChildControls()
	{
		m_visible = DocumentId.IsFeatureEnabled(SPContext.Current.Site);
		if (m_visible)
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
			ICachedArea rootArea = objectFactory.RootArea;
			DocumentIdProvider provider = DocumentId.GetProvider(rootArea.Properties);
			if (provider is OobProvider)
			{
				searchTextBox.Text = OobProvider.GetSampleDocumentIdTextFromWebProperties(rootArea.Properties);
			}
			else
			{
				searchTextBox.Text = provider.GetSampleDocumentIdText(SPContext.Current.Site);
			}
			searchTextBox.Attributes.Add("onFocus", "this.select();this.style.color='';this.style.fontStyle='normal';");
			searchTextBox.Attributes.Add("onBlur", "var sampleValue='" + searchTextBox.Text + "';if(this.value==sampleValue){this.style.color='gray';this.style.fontStyle='italic';}");
			searchTextBox.ToolTip = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocIdLookupWebpart_Tooltip);
			searchTextBox.TextMode = TextBoxMode.SingleLine;
			searchTextBox.Width = Unit.Pixel(180);
			searchTextBox.MaxLength = 200;
			searchTextBox.AutoPostBack = false;
			searchTextBox.CssClass = "ms-sbplain";
			searchTextBox.Style["COLOR"] = "gray";
			searchButton.Click += SearchButtonClick;
			searchButton.AccessKey = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocIdLookupWebpart_AccessKey);
			searchButtonImage.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/DocIdLookup.png";
			searchButtonImage.AlternateText = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocIdLookupWebpart_AlternateText);
			searchButtonImage.CssClass = "srch-gosearchimg";
			searchButtonImage.BorderWidth = 0;
			searchButton.Controls.Add(searchButtonImage);
		}
		((Control)(object)this).Controls.Add(searchTextBox);
		((Control)(object)this).Controls.Add(searchButton);
		searchTextBox.Attributes.Add("onKeyPress", string.Format(CultureInfo.InvariantCulture, "javascript:if(event.keyCode==13){{var el=document.getElementById('{0}');if(el.click){{el.click();}}else{{document.location=el.href;}}return false;}}", new object[1] { searchButton.ClientID }));
		searchButton.OnClientClick = string.Format(CultureInfo.InvariantCulture, "var txt=$get('{0}');if(txt != null && txt.value != null && txt.value != '') {{txt.value = txt.value.trim(); _spFormOnSubmitCalled = false; return true;}} alert('{1}'); return false;", new object[2]
		{
			searchTextBox.ClientID,
			SPHttpUtility.EcmaScriptStringLiteralEncode(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocIdLookupWebpart_InputEmptyPopup))
		});
	}

	public virtual void SearchButtonClick(object sender, EventArgs e)
	{
		SPUtility.Redirect("DocIdRedir.aspx?ID=" + searchTextBox.Text, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (m_visible)
		{
			writer.Write("<br/><table cellspacing=\"0\" cellpadding=\"0\" class=\"ms-sbtable-ex\" border=\"0\">");
			writer.Write("<TR class=\"ms-sbrow s4-search\"><TD class=\"ms-sbcell\">");
			searchTextBox.RenderControl(writer);
			writer.Write("</TD><TD class=\"ms-sbgo ms-sbcell\">");
			searchButton.RenderControl(writer);
			writer.Write("</TD><TD class=\"ms-sbLastcell\"></TD></TR>");
			writer.Write("<TR class=\"ms-sbrow\"><TD><p style=\"margin-top:0;\">" + SPUtility.GetLocalizedString("$Resources:dlccore,DocIdLookupWebpart_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "</p></TD></TR>");
			writer.Write("</table><br/><br/>");
		}
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
