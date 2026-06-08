using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class LevelHierarchyDataSourceView : HierarchicalDataSourceView
{
	private string headerText;

	private string headerTemplate;

	private int numLevels;

	private string level1StyleTemplate;

	private string level2StyleTemplate;

	private string level3StyleTemplate;

	private int numColumns;

	public string HeaderText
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

	public string HeaderTemplate
	{
		get
		{
			return headerTemplate;
		}
		set
		{
			headerTemplate = value;
		}
	}

	public int NumLevels
	{
		get
		{
			return numLevels;
		}
		set
		{
			numLevels = value;
		}
	}

	public string Level1StyleTemplate
	{
		get
		{
			return level1StyleTemplate;
		}
		set
		{
			level1StyleTemplate = value;
		}
	}

	public string Level2StyleTemplate
	{
		get
		{
			return level2StyleTemplate;
		}
		set
		{
			level2StyleTemplate = value;
		}
	}

	public string Level3StyleTemplate
	{
		get
		{
			return level3StyleTemplate;
		}
		set
		{
			level3StyleTemplate = value;
		}
	}

	[DefaultValue(1)]
	public int NumColumns
	{
		get
		{
			return numColumns;
		}
		set
		{
			numColumns = value;
		}
	}

	public abstract IHierarchicalEnumerable GetChildren(LevelElementHierarchyData levelElementData);

	public abstract IHierarchicalEnumerable GetRootLevelElements(RootElementData rootElementData);
}
