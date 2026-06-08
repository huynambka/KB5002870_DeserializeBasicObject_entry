using System.Collections;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class InfoPathDataSourceControl : DataSourceControl
{
	private string _xpath;

	private InfoPathDataSourceView _dataSourceView;

	private static string _defaultView = "";

	internal Document Document
	{
		set
		{
			_dataSourceView.Document = value;
		}
	}

	internal string XPath
	{
		get
		{
			return _xpath;
		}
		set
		{
			_xpath = value;
		}
	}

	internal InfoPathDataSourceView DataSourceView => _dataSourceView;

	internal InfoPathDataSourceControl()
	{
		ID = "InfoPathDataSourceControl";
		_dataSourceView = new InfoPathDataSourceView(this, _defaultView);
	}

	internal void NotifyDataSourceChanged()
	{
		RaiseDataSourceChangedEvent(null);
	}

	internal void InitDataSourceView(Document document)
	{
		_dataSourceView.InitDataSourceView(document);
	}

	protected override ICollection GetViewNames()
	{
		return _dataSourceView.ViewNames;
	}

	protected override DataSourceView GetView(string viewName)
	{
		return _dataSourceView;
	}
}
