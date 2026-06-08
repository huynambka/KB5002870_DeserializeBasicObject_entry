using System;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class ViewInfoHost : ViewInfo
{
	private Document _mainDocument;

	private View _view;

	private ViewInfoCollectionHost _viewCollection;

	public override string Name
	{
		get
		{
			if (_view.Name == null)
			{
				return string.Empty;
			}
			return _view.Name;
		}
	}

	public override string Caption
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool HideName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal bool Default
	{
		get
		{
			bool defaultView = false;
			OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				defaultView = (object)this == ((ViewInfoCollection)_viewCollection).Default;
			});
			return defaultView;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				if (value)
				{
					_viewCollection.SetDefaultViewInternal((ViewInfo)(object)this);
				}
			});
		}
	}

	internal ViewInfoHost(Document document, View view, ViewInfoCollectionHost viewCollection)
	{
		_mainDocument = document;
		_view = view;
		_viewCollection = viewCollection;
	}
}
