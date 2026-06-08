using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Publishing.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[DefaultProperty("ElementName")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class LeafTypeAElementData : LevelElementHierarchyData
{
	private bool shouldStartNewColumn;

	public override string Type => "LeafTypeAElementData";

	public string ElementName => "Item";

	public bool ShouldStartNewColumn
	{
		get
		{
			return shouldStartNewColumn;
		}
		set
		{
			shouldStartNewColumn = value;
		}
	}

	public string BeginColumn
	{
		get
		{
			if (ShouldStartNewColumn)
			{
				return "true";
			}
			return "false";
		}
	}

	public LeafTypeAElementData(SiteMapNode siteMapNode, LevelHierarchyDataSourceView view, int level)
		: base(siteMapNode, view, level)
	{
	}

	internal override void WriteAttributes(XmlWriter writer)
	{
		base.WriteAttributes(writer);
		writer.WriteAttributeString("BeginColumn", BeginColumn);
	}
}
