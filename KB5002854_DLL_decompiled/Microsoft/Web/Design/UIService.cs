using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal class UIService : IUIService
{
	private IDictionary _styles;

	private SmartTasks _invokingSmartTasks;

	private IWin32Window _invokingSmartTasksOwner;

	private IWebDocument _document;

	private List<DocumentProjectItem> _delayedDocuments = new List<DocumentProjectItem>();

	IDictionary IUIService.Styles
	{
		get
		{
			if (_styles == null)
			{
				_styles = new HybridDictionary();
				IntPtr dialogFont = _document.GetDialogFont();
				if (dialogFont != IntPtr.Zero)
				{
					_styles["DialogFont"] = Font.FromHfont(dialogFont);
				}
				else
				{
					_styles["DialogFont"] = SystemFonts.MenuFont;
				}
				_styles["VsColorPanelGradientDark"] = SystemColors.ControlLight;
				_styles["VsColorPanelGradientLight"] = SystemColors.ControlLightLight;
				_styles["VsColorPanelHyperLink"] = SystemColors.HotTrack;
				_styles["VsColorPanelHyperLinkPressed"] = SystemColors.HotTrack;
				_styles["VsColorPanelTitleBar"] = SystemColors.ActiveCaption;
				_styles["VsColorPanelTitleBarUnselected"] = SystemColors.InactiveCaption;
				_styles["VsColorPanelTitleBarText"] = SystemColors.ActiveCaptionText;
				_styles["VsColorPanelBorder"] = SystemColors.ActiveBorder;
				_styles["VsColorPanelSeparator"] = SystemColors.ControlDark;
			}
			return _styles;
		}
	}

	internal UIService(IWebDocument document)
	{
		_document = document;
	}

	internal void SetInvokingActionPanel(DesignerActionPanel panel)
	{
		if (panel == null)
		{
			_invokingSmartTasks = null;
			OpenDelayedDocuments();
		}
		else
		{
			_invokingSmartTasks = panel.Parent as SmartTasks;
		}
		if (_invokingSmartTasks == null)
		{
			if (_invokingSmartTasksOwner is NativeWindow nativeWindow)
			{
				nativeWindow.ReleaseHandle();
			}
			_invokingSmartTasksOwner = null;
		}
		else
		{
			IntPtr hWndOwner = _invokingSmartTasks.HWndOwner;
			NativeWindow nativeWindow2 = new NativeWindow();
			nativeWindow2.AssignHandle(hWndOwner);
			_invokingSmartTasksOwner = _invokingSmartTasks;
		}
	}

	bool IUIService.CanShowComponentEditor(object component)
	{
		return false;
	}

	IWin32Window IUIService.GetDialogOwnerWindow()
	{
		if (_invokingSmartTasks != null)
		{
			return _invokingSmartTasksOwner;
		}
		return null;
	}

	void IUIService.SetUIDirty()
	{
	}

	bool IUIService.ShowComponentEditor(object component, IWin32Window parent)
	{
		return false;
	}

	DialogResult IUIService.ShowDialog(Form form)
	{
		return form.ShowDialog(((IUIService)this).GetDialogOwnerWindow());
	}

	void IUIService.ShowError(Exception ex)
	{
		((IUIService)this).ShowError(ex, ex.Message);
	}

	void IUIService.ShowError(Exception ex, string message)
	{
		if (message == null || message.Length == 0)
		{
			message = ex.ToString();
		}
		((IUIService)this).ShowError(message);
	}

	void IUIService.ShowError(string message)
	{
		InternalShowMessage(message, null, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	void IUIService.ShowMessage(string message)
	{
		((IUIService)this).ShowMessage(message, (string)null, MessageBoxButtons.OK);
	}

	void IUIService.ShowMessage(string message, string caption)
	{
		((IUIService)this).ShowMessage(message, caption, MessageBoxButtons.OK);
	}

	DialogResult IUIService.ShowMessage(string message, string caption, MessageBoxButtons buttons)
	{
		return InternalShowMessage(message, caption, buttons, MessageBoxIcon.Asterisk);
	}

	private DialogResult InternalShowMessage(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
	{
		IntPtr parentWindow = ((IUIService)this).GetDialogOwnerWindow()?.Handle ?? IntPtr.Zero;
		return (DialogResult)_document.ShowMessage(parentWindow, message, caption, (int)buttons, (int)icon, 0, 0);
	}

	bool IUIService.ShowToolWindow(Guid toolWindow)
	{
		return false;
	}

	internal void OpenDocument(DocumentProjectItem document)
	{
		if (_invokingSmartTasks == null)
		{
			document.InternalOpen();
		}
		else
		{
			_delayedDocuments.Add(document);
		}
	}

	private void OpenDelayedDocuments()
	{
		foreach (DocumentProjectItem delayedDocument in _delayedDocuments)
		{
			try
			{
				delayedDocument.InternalOpen();
			}
			catch
			{
			}
		}
		_delayedDocuments.Clear();
	}
}
