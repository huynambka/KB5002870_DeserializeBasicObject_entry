using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal sealed class SmartTasks : Form, IActionPanelHost
{
	private static class SafeNativeMethods
	{
		[DllImport("user32.dll")]
		internal static extern bool IsWindowEnabled(IntPtr hWnd);
	}

	private const int SMARTASKS_MSG_REFRESH = 1036;

	private IWebSmartTasksProvider _smartTaskProvider;

	private IntPtr _hwndOwner;

	private DesignerActionPanel _panel;

	private bool _fRefreshPending;

	internal bool UnableToClose
	{
		get
		{
			if (_panel == null || !_panel.InMethodInvoke)
			{
				return !SafeNativeMethods.IsWindowEnabled(base.Handle);
			}
			return true;
		}
	}

	internal IntPtr HWndOwner => _hwndOwner;

	internal Font PanelFont
	{
		get
		{
			if (_panel == null)
			{
				return null;
			}
			return _panel.Font;
		}
	}

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			if (OSFeature.IsPresent(SystemParameter.DropShadow))
			{
				createParams.ClassStyle |= 131072;
			}
			createParams.Style &= -1073741825;
			createParams.Style |= int.MinValue;
			createParams.Parent = _hwndOwner;
			return createParams;
		}
	}

	internal SmartTasks(IWebSmartTasksProvider provider, IntPtr hwndOwner)
	{
		_smartTaskProvider = provider;
		_hwndOwner = hwndOwner;
		AutoScaleBaseSize = new Size(5, 13);
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.Manual;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ControlBox = false;
		base.Closed += _smartTaskProvider.OnCloseSmartTasks;
		RecreateControls();
		bool isRightToLeft = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
		RightToLeft = (isRightToLeft ? RightToLeft.Yes : RightToLeft.No);
	}

	internal void ComputePreferredDesktopLocation(Rectangle rectangleAnchor, bool rtl, out DockStyle edgeToDock)
	{
		Screen screen = Screen.FromHandle(_hwndOwner);
		Rectangle workingArea = screen.WorkingArea;
		if (rtl)
		{
			int num = workingArea.Right - (rectangleAnchor.Left - workingArea.Left) - rectangleAnchor.Width;
			rectangleAnchor = new Rectangle(new Point(num, rectangleAnchor.Top), rectangleAnchor.Size);
		}
		Point location = DesignerActionPanel.ComputePreferredDesktopLocation(rectangleAnchor, base.Size, out edgeToDock);
		if (rtl)
		{
			location.X = workingArea.Right - (location.X - workingArea.Left) - base.Width;
		}
		base.Location = location;
	}

	internal void RecreateControls()
	{
		SuspendLayout();
		string text = string.Empty;
		try
		{
			if (_panel == null)
			{
				_panel = new DesignerActionPanel(_smartTaskProvider.GetServiceProvider());
				base.Controls.Clear();
				base.Controls.Add(_panel);
			}
			string title = (Text = string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.SmartTasksTitle, CultureInfo.CurrentUICulture), new object[1] { _smartTaskProvider.GetControlTypeName() }));
			string subtitle = (_smartTaskProvider.IsInTemplateMode() ? SR.GetString(SR.Ids.SmartTasksSubTitleTemplateEditing, CultureInfo.CurrentUICulture) : string.Empty);
			DesignerActionListCollection designerActionLists = _smartTaskProvider.GetDesignerActionLists();
			_panel.UpdateTasks(designerActionLists, null, title, subtitle);
		}
		catch (Exception ex)
		{
			text = " : " + ex.Message;
			_panel = null;
		}
		finally
		{
			if (_panel == null)
			{
				Label label = new Label();
				label.Text = string.Format(CultureInfo.InvariantCulture, SR.GetString(SR.Ids.WFDSmartTasksErrorCreatingPanel, CultureInfo.CurrentUICulture), new object[1] { text });
				label.AccessibleRole = AccessibleRole.StaticText;
				Font standardFont = GetStandardFont();
				if (standardFont != null)
				{
					label.Font = standardFont;
				}
				base.Controls.Clear();
				base.Controls.Add(label);
			}
		}
		ResumeLayout(performLayout: true);
		PerformLayout();
	}

	private void RefreshNow()
	{
		if (!_fRefreshPending)
		{
			return;
		}
		try
		{
			bool flag = this == Form.ActiveForm;
			RecreateControls();
			Invalidate();
			if (flag)
			{
				Focus();
			}
		}
		finally
		{
			_fRefreshPending = false;
		}
	}

	internal void RefreshMe()
	{
		if (!_fRefreshPending)
		{
			_fRefreshPending = true;
			NativeMethods.PostMessage(base.Handle, 1036, IntPtr.Zero, IntPtr.Zero);
		}
	}

	private Font GetStandardFont()
	{
		return null;
	}

	protected override void OnLayout(LayoutEventArgs e)
	{
		base.OnLayout(e);
		if (_panel != null)
		{
			Size preferredSize = _panel.GetPreferredSize(new Size(150, int.MaxValue));
			if (_panel.Size == preferredSize)
			{
				_panel.PerformLayout();
			}
			else
			{
				_panel.Size = preferredSize;
			}
			base.ClientSize = preferredSize;
		}
		else
		{
			Label label = base.Controls[0] as Label;
			Size clientSize = (label.Size = label.GetPreferredSize(new Size(150, int.MaxValue)));
			base.ClientSize = clientSize;
		}
	}

	internal void ShowModeless()
	{
		Show(new HWndWrapper(_hwndOwner));
	}

	private void OnDesignerActionPanelSizeChanged(object sender, EventArgs e)
	{
		if (_panel != null)
		{
			base.Size = _panel.Size;
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		try
		{
			_fRefreshPending = false;
			base.OnClosed(e);
		}
		finally
		{
			if (_panel != null)
			{
				_panel.Dispose();
				_panel = null;
			}
		}
	}

	protected override void OnPaint(PaintEventArgs pea)
	{
		base.OnPaint(pea);
		Rectangle bounds = new Rectangle(0, 0, base.Size.Width, base.Size.Height);
		ControlPaint.DrawBorder(pea.Graphics, bounds, SystemColors.ControlDarkDark, ButtonBorderStyle.Solid);
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		bool flag = base.ProcessCmdKey(ref msg, keyData);
		if (!flag)
		{
			MSG msg2 = new MSG
			{
				hwnd = msg.HWnd,
				message = msg.Msg,
				wParam = msg.WParam,
				lParam = msg.LParam
			};
			flag = _smartTaskProvider.TranslateAcceleratorAsACmd(ref msg2);
		}
		return flag;
	}

	protected override bool ProcessDialogKey(Keys keyData)
	{
		if (keyData == Keys.Escape)
		{
			Close();
			return true;
		}
		return base.ProcessDialogKey(keyData);
	}

	protected override void WndProc(ref Message message)
	{
		if (message.Msg == 1036)
		{
			RefreshNow();
		}
		else
		{
			base.WndProc(ref message);
		}
	}

	void IActionPanelHost.OnBeginActionPanelAction()
	{
		_smartTaskProvider.OnBeginSmartTasksAction();
	}

	void IActionPanelHost.OnEndActionPanelAction()
	{
		_smartTaskProvider.OnEndSmartTasksAction();
	}
}
