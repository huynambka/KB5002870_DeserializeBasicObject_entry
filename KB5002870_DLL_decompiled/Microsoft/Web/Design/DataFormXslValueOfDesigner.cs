using System;
using System.ComponentModel.Design;
using System.Drawing;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal class DataFormXslValueOfDesigner : IWebSmartTasksProvider
{
	private SmartTasks _smartTasks;

	private IServiceProvider _serviceProvider;

	private IWebDataFormElementCallback _callback;

	public DataFormXslValueOfDesigner(IServiceProvider serviceProvider, IWebDataFormElementCallback callback)
	{
		_serviceProvider = serviceProvider;
		_callback = callback;
	}

	string IWebSmartTasksProvider.GetControlTypeName()
	{
		return "xsl:value-of";
	}

	IServiceProvider IWebSmartTasksProvider.GetServiceProvider()
	{
		return _serviceProvider;
	}

	void IWebSmartTasksProvider.OnBeginSmartTasksAction()
	{
		((IWebSmartTasksSite)_callback).OnBeginSmartTasksAction();
	}

	void IWebSmartTasksProvider.OnCloseSmartTasks(object sender, EventArgs e)
	{
		if (_smartTasks != null)
		{
			_smartTasks = null;
		}
		((IWebSmartTasksSite)_callback).OnCloseSmartTasks();
	}

	void IWebSmartTasksProvider.OnEndSmartTasksAction()
	{
		((IWebSmartTasksSite)_callback).OnEndSmartTasksAction();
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

	DesignerActionListCollection IWebSmartTasksProvider.GetDesignerActionLists()
	{
		DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
		designerActionListCollection.Add(new DataFormElementActionList(this, null, _callback));
		return designerActionListCollection;
	}

	bool IWebSmartTasksProvider.HasActions()
	{
		return true;
	}

	void IWebSmartTasksProvider.LaunchActionPanel(IntPtr hwndOwner, RECT rcAnchor, bool rtl, out int dockEdge)
	{
		dockEdge = -1;
		if (_smartTasks == null)
		{
			_smartTasks = new SmartTasks(this, hwndOwner);
			((IWebSmartTasksProvider)this).MoveActionPanel(rcAnchor, rtl, out dockEdge);
			_smartTasks.ShowModeless();
		}
	}

	void IWebSmartTasksProvider.MoveActionPanel(RECT rcAnchor, bool rtl, out int dockEdge)
	{
		dockEdge = -1;
		if (_smartTasks != null)
		{
			Rectangle rectangleAnchor = new Rectangle(rcAnchor.left, rcAnchor.top, rcAnchor.right - rcAnchor.left, rcAnchor.bottom - rcAnchor.top);
			_smartTasks.ComputePreferredDesktopLocation(rectangleAnchor, rtl, out var _);
		}
	}

	void IWebSmartTasksProvider.Destroy()
	{
		((IWebSmartTasksProvider)this).CloseActionPanel();
		_smartTasks = null;
		_serviceProvider = null;
		_callback = null;
	}

	void IWebSmartTasksProvider.CloseActionPanel()
	{
		if (_smartTasks != null)
		{
			_smartTasks.Close();
		}
	}

	Font IWebSmartTasksProvider.GetPanelFont()
	{
		if (_smartTasks == null)
		{
			return null;
		}
		return _smartTasks.PanelFont;
	}

	bool IWebSmartTasksProvider.TranslateAcceleratorAsACmd(ref MSG msg)
	{
		return ((IWebSmartTasksSite)_callback).TranslateAcceleratorAsACmd(ref msg);
	}
}
