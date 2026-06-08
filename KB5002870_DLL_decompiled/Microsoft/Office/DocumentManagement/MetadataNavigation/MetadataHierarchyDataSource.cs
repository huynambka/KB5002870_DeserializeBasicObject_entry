using System;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal class MetadataHierarchyDataSource : IHierarchicalDataSource, IDisposable
{
	private SPHierarchyDataSourceControl underlyingSPHierarchyDSControl;

	private SPHierarchyDataSourceControl UnderlyingSPDataSource
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (underlyingSPHierarchyDSControl == null)
			{
				underlyingSPHierarchyDSControl = new SPHierarchyDataSourceControl();
			}
			return underlyingSPHierarchyDSControl;
		}
	}

	public SPWeb Web => UnderlyingSPDataSource.Web;

	public event EventHandler DataSourceChanged
	{
		add
		{
			((IHierarchicalDataSource)this).DataSourceChanged += value;
		}
		remove
		{
			((IHierarchicalDataSource)this).DataSourceChanged -= value;
		}
	}

	public MetadataHierarchyDataSource()
	{
	}

	public MetadataHierarchyDataSource(SPHierarchyDataSourceControl underlyingSPHierarchyDataSource)
	{
		underlyingSPHierarchyDSControl = underlyingSPHierarchyDataSource;
	}

	public HierarchicalDataSourceView GetHierarchicalView(string viewName)
	{
		HierarchicalDataSourceView hierarchicalDataSourceView = null;
		if (MetadataHierarchyDataView.IsMetadataVirtualViewPath(viewName))
		{
			return new MetadataHierarchyDataView(viewName, this, null);
		}
		HierarchicalDataSourceView hierarchicalViewPublic = UnderlyingSPDataSource.GetHierarchicalViewPublic(viewName);
		return new MetadataHierarchyDataView(viewName, this, hierarchicalViewPublic);
	}

	public void Dispose()
	{
		if (underlyingSPHierarchyDSControl != null)
		{
			((Control)(object)underlyingSPHierarchyDSControl).Dispose();
		}
	}
}
