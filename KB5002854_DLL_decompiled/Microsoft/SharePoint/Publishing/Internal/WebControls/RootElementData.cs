using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Publishing.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[DefaultProperty("ElementName")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class RootElementData : LevelElementHierarchyData
{
	private string headerText = string.Empty;

	private string headerTemplate = string.Empty;

	public override bool HasChildren => true;

	public override string Type => "Root";

	public string ElementName => "Levels";

	public string Group
	{
		get
		{
			return headerText;
		}
		set
		{
			headerText = value;
		}
	}

	public string HeaderTemplate => headerTemplate;

	public RootElementData(SiteMapNode siteMapNode, LevelHierarchyDataSourceView view, int level, string headerText, string headerTemplate)
		: base(siteMapNode, view, level)
	{
		this.headerText = headerText;
		this.headerTemplate = headerTemplate;
	}

	public override IHierarchicalEnumerable GetChildren()
	{
		return base.View.GetRootLevelElements(this);
	}

	internal override void WriteAttributes(XmlWriter writer)
	{
		base.WriteAttributes(writer);
		writer.WriteAttributeString("Group", Group);
		writer.WriteAttributeString("GroupStyle", HeaderTemplate);
	}
}
