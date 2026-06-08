using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

internal class SoapDataSourceView : HierarchicalDataSourceView
{
	private SoapDataSource _owner;

	private string _viewPath;

	internal SoapDataSourceView(SoapDataSource owner, string viewPath)
	{
		_owner = owner;
		_viewPath = viewPath;
	}

	public override IHierarchicalEnumerable Select()
	{
		return HierarchicalViewHelper.SelectInternal(_owner.GetXmlDocument(), _viewPath, _owner.XPath);
	}

	public int Insert()
	{
		return _owner.Insert();
	}

	public int Update()
	{
		return _owner.Update();
	}

	public int Delete()
	{
		return _owner.Delete();
	}
}
