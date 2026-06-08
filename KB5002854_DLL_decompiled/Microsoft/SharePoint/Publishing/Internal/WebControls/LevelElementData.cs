using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[DefaultProperty("ElementName")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class LevelElementData : LevelElementHierarchyData
{
	private bool shouldStartNewColumn;

	public override bool HasChildren => true;

	public override string Type => "Level";

	public string ElementName => "Level";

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

	public LevelElementData(SiteMapNode siteMapNode, LevelHierarchyDataSourceView view, int level)
		: base(siteMapNode, view, level)
	{
	}

	public override IHierarchicalEnumerable GetChildren()
	{
		return base.View.GetChildren(this);
	}

	internal override void WriteAttributes(XmlWriter writer)
	{
		base.WriteAttributes(writer);
		if (SPUtility.ContextCompatibilityLevel == 14)
		{
			writer.WriteAttributeString("BeginColumn", BeginColumn);
		}
	}
}
