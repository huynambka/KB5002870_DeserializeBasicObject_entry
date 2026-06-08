using System;
using System.ComponentModel.Design;
using System.Drawing;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal class DataFormDesigner : IWebSmartTasksProvider, IWebDataFormDesigner
{
	private SmartTasks _smartTasks;

	private IServiceProvider _serviceProvider;

	private IWebDataFormCallback _callback;

	private DataFormActionList _actionList;

	public DataFormDesigner(IServiceProvider provider, IWebDataFormCallback Callback)
	{
		_serviceProvider = provider;
		_callback = Callback;
		_actionList = new DataFormActionList(_callback, this);
	}

	public void OnCloseSmartTasks(object sender, EventArgs e)
	{
		if (_smartTasks != null)
		{
			_smartTasks = null;
		}
		((IWebSmartTasksSite)_callback).OnCloseSmartTasks();
	}

	Font IWebSmartTasksProvider.GetPanelFont()
	{
		if (_smartTasks == null)
		{
			return new Font("Tahoma", 10f);
		}
		return _smartTasks.PanelFont;
	}

	string IWebSmartTasksProvider.GetControlTypeName()
	{
		return "Data View";
	}

	bool IWebSmartTasksProvider.ActionPanelCannotBeClosed()
	{
		if (_smartTasks != null)
		{
			return _smartTasks.UnableToClose;
		}
		return false;
	}

	bool IWebSmartTasksProvider.IsInTemplateMode()
	{
		return false;
	}

	IServiceProvider IWebSmartTasksProvider.GetServiceProvider()
	{
		return _serviceProvider;
	}

	DesignerActionListCollection IWebSmartTasksProvider.GetDesignerActionLists()
	{
		DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
		if (_actionList != null)
		{
			designerActionListCollection.Add(_actionList);
		}
		return designerActionListCollection;
	}

	void IWebDataFormDesigner.SetFilterText(string filterText)
	{
		if (_actionList != null)
		{
			_actionList.FilterText = filterText;
		}
	}

	void IWebDataFormDesigner.SetDataViewMode(int dataViewMode, bool enableEdit, bool enableInsert)
	{
		if (_actionList != null)
		{
			_actionList.DataViewMode = dataViewMode;
			_actionList.EnableEdit = enableEdit;
			_actionList.EnableInsert = enableInsert;
		}
	}

	void IWebDataFormDesigner.SetSortGroupText(string sortGroupText)
	{
		if (_actionList != null)
		{
			_actionList.SortGroupText = sortGroupText;
		}
	}

	void IWebDataFormDesigner.SetPagingText(string pagingText)
	{
		if (_actionList != null)
		{
			_actionList.PagingText = pagingText;
		}
	}

	void IWebDataFormDesigner.SetWebPartExist(bool bWebPartExist)
	{
		if (_actionList != null)
		{
			if (bWebPartExist)
			{
				_actionList.NoWebPartSupport = false;
			}
			else
			{
				_actionList.NoWebPartSupport = true;
			}
		}
	}

	void IWebDataFormDesigner.SetDisableOption(int disableOption)
	{
		if (_actionList != null)
		{
			switch (disableOption)
			{
			case 1:
				_actionList.NoEditColumn = false;
				break;
			case -1:
				_actionList.NoEditColumn = true;
				break;
			case 2:
				_actionList.BadWebPart = false;
				break;
			case -2:
				_actionList.BadWebPart = true;
				break;
			case -3:
				_actionList.InvalidDataSource = true;
				break;
			case 3:
				_actionList.InvalidDataSource = false;
				break;
			case -4:
				_actionList.DisablePaging = true;
				break;
			case 4:
				_actionList.DisablePaging = false;
				break;
			case -5:
				_actionList.DFWPSafeEditingRestricted = true;
				break;
			case 5:
				_actionList.DFWPSafeEditingRestricted = false;
				break;
			case -6:
				_actionList.NoMoreOption = true;
				break;
			case 6:
				_actionList.NoMoreOption = false;
				break;
			case -7:
				_actionList.NoSort = true;
				break;
			case 7:
				_actionList.NoSort = false;
				break;
			case -8:
				_actionList.NoFilter = true;
				break;
			case 8:
				_actionList.NoFilter = false;
				break;
			}
		}
	}

	void IWebDataFormDesigner.SetCurrentPreviewMode(int previewMode)
	{
		if (_actionList != null)
		{
			if (previewMode > 7 || previewMode < 0)
			{
				_actionList.BadWebPart = true;
			}
			else
			{
				_actionList.SetCurrentPreview(previewMode);
			}
		}
	}

	void IWebDataFormDesigner.SetEnableSampleData(bool enableSampleData)
	{
		if (_actionList != null)
		{
			_actionList.EnableSampleData = enableSampleData;
		}
	}

	void IWebDataFormDesigner.SetShowWithSampleData(bool showWithSampleData)
	{
		if (_actionList != null)
		{
			_actionList.ShowWithSampleData = showWithSampleData;
		}
	}

	void IWebDataFormDesigner.SetFormEditMode(int previewMode)
	{
	}

	void IWebDataFormDesigner.SetAvailableDataSource(string dataSourceText, int index)
	{
		if (_actionList != null)
		{
			_actionList.SetAvailableDataSource(dataSourceText, index);
		}
	}

	void IWebDataFormDesigner.ResetActionPanel()
	{
		if (_smartTasks != null)
		{
			_smartTasks.RecreateControls();
		}
	}

	bool IWebSmartTasksProvider.HasActions()
	{
		return true;
	}

	void IWebSmartTasksProvider.LaunchActionPanel(IntPtr hwndOwner, RECT rcAnchor, bool rtl, out int dockEdge)
	{
		if (_smartTasks != null)
		{
			dockEdge = 0;
			return;
		}
		_smartTasks = new SmartTasks(this, hwndOwner);
		((IWebSmartTasksProvider)this).MoveActionPanel(rcAnchor, rtl, out dockEdge);
		_smartTasks.ShowModeless();
	}

	void IWebSmartTasksProvider.MoveActionPanel(RECT rcAnchor, bool rtl, out int dockEdge)
	{
		if (_smartTasks == null)
		{
			dockEdge = 0;
			return;
		}
		Rectangle rectangleAnchor = new Rectangle(rcAnchor.left, rcAnchor.top, rcAnchor.right - rcAnchor.left, rcAnchor.bottom - rcAnchor.top);
		_smartTasks.ComputePreferredDesktopLocation(rectangleAnchor, rtl, out var edgeToDock);
		dockEdge = (int)edgeToDock;
	}

	void IWebSmartTasksProvider.Destroy()
	{
		((IWebSmartTasksProvider)this).CloseActionPanel();
		_serviceProvider = null;
		_callback = null;
		_actionList = null;
	}

	void IWebSmartTasksProvider.CloseActionPanel()
	{
		if (_smartTasks != null)
		{
			_smartTasks.Close();
			_actionList.Reset();
		}
	}

	void IWebSmartTasksProvider.OnBeginSmartTasksAction()
	{
		((IWebSmartTasksSite)_callback).OnBeginSmartTasksAction();
	}

	void IWebSmartTasksProvider.OnEndSmartTasksAction()
	{
		((IWebSmartTasksSite)_callback).OnEndSmartTasksAction();
	}

	bool IWebSmartTasksProvider.TranslateAcceleratorAsACmd(ref MSG msg)
	{
		return ((IWebSmartTasksSite)_callback).TranslateAcceleratorAsACmd(ref msg);
	}
}
