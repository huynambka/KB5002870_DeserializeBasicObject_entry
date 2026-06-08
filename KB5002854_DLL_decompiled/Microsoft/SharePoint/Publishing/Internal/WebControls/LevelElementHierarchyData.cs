using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class LevelElementHierarchyData : IHierarchyData
{
	private SiteMapNode siteMapNode;

	private LevelHierarchyDataSourceView view;

	private int level;

	public SiteMapNode SiteMapNode => siteMapNode;

	public LevelHierarchyDataSourceView View => view;

	public int Level => level;

	public string LevelNumber => level.ToString(CultureInfo.InvariantCulture);

	public string LevelTemplate
	{
		get
		{
			string result = string.Empty;
			switch (Level)
			{
			case 1:
				result = View.Level1StyleTemplate;
				break;
			case 2:
				result = View.Level2StyleTemplate;
				break;
			case 3:
				result = View.Level3StyleTemplate;
				break;
			}
			return result;
		}
	}

	public string Path => siteMapNode.Url;

	public object Item => siteMapNode;

	public virtual bool HasChildren => false;

	public abstract string Type { get; }

	public string Title => siteMapNode.Title;

	public string Description => siteMapNode.Description;

	protected LevelElementHierarchyData(SiteMapNode siteMapNode, LevelHierarchyDataSourceView view, int level)
	{
		this.view = view;
		this.siteMapNode = siteMapNode;
		this.level = level;
	}

	public virtual IHierarchicalEnumerable GetChildren()
	{
		return new LevelHierarchyEnumerableCollection();
	}

	public virtual IHierarchyData GetParent()
	{
		return null;
	}

	internal virtual void WriteAttributes(XmlWriter writer)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		writer.WriteAttributeString("Description", SPHttpUtility.HtmlDecode(Description));
		writer.WriteAttributeString("LevelNumber", LevelNumber.ToString());
		writer.WriteAttributeString("LevelTemplate", LevelTemplate);
		writer.WriteAttributeString("Path", Path);
		writer.WriteAttributeString("Title", SPHttpUtility.HtmlDecode(Title));
	}
}
