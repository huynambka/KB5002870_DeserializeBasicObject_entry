using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ComponentPreviewControl : ComponentControl
{
	internal const string PreviewNodeName = "previewplaceholdernode";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Literal literal = new Literal();
		string text = base.Component.Snippet;
		XElement markupNode = new XElement("markup");
		XElement xElement = DesignUtilities.SetMarkupTree(markupNode, text);
		bool flag = false;
		foreach (XNode item in xElement.DescendantNodes())
		{
			if (item.NodeType != XmlNodeType.Comment)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			text = Resources.GetString("HtmlDesignPreviewNoPreviewAvailable");
		}
		literal.Text = text;
		Controls.Add(literal);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Component component = base.Component;
		if (component.ErrorMessages.Count <= 0)
		{
			return;
		}
		Literal literal = new Literal();
		literal.Text = "<h2>" + SPHttpUtility.HtmlEncode(Resources.GetString("HtmlDesignPreviewErrorHeader")) + "</h2>";
		foreach (string errorMessage in component.ErrorMessages)
		{
			literal.Text = literal.Text + SPHttpUtility.HtmlEncode(errorMessage) + "<br/>";
		}
		Controls.Add(literal);
	}
}
