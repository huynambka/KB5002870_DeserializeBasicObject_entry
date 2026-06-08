using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Windows.Forms.VisualStyles;

namespace Microsoft.Web.Design;

internal sealed class DesignerActionPanel : ContainerControl
{
	private class LineInfo
	{
		public Line Line;

		public DesignerActionItem Item;

		public DesignerActionList List;

		public LineInfo(DesignerActionList list, DesignerActionItem item, Line line)
		{
			Line = line;
			Item = item;
			List = list;
		}
	}

	internal sealed class TypeDescriptorContext : ITypeDescriptorContext, IServiceProvider
	{
		private IServiceProvider _serviceProvider;

		private PropertyDescriptor _propDesc;

		private object _instance;

		private IComponentChangeService ComponentChangeService => (IComponentChangeService)_serviceProvider.GetService(typeof(IComponentChangeService));

		public IContainer Container => (IContainer)_serviceProvider.GetService(typeof(IContainer));

		public object Instance => _instance;

		public PropertyDescriptor PropertyDescriptor => _propDesc;

		public TypeDescriptorContext(IServiceProvider serviceProvider, PropertyDescriptor propDesc, object instance)
		{
			_serviceProvider = serviceProvider;
			_propDesc = propDesc;
			_instance = instance;
		}

		public object GetService(Type serviceType)
		{
			return _serviceProvider.GetService(serviceType);
		}

		public bool OnComponentChanging()
		{
			if (ComponentChangeService != null)
			{
				try
				{
					ComponentChangeService.OnComponentChanging(_instance, _propDesc);
				}
				catch (CheckoutException ex)
				{
					if (ex == CheckoutException.Canceled)
					{
						return false;
					}
					throw ex;
				}
			}
			return true;
		}

		public void OnComponentChanged()
		{
			if (ComponentChangeService != null)
			{
				ComponentChangeService.OnComponentChanged(_instance, _propDesc, null, null);
			}
		}
	}

	private abstract class Line
	{
		private DesignerActionPanel _actionPanel;

		private List<Control> _addedControls;

		private IServiceProvider _serviceProvider;

		protected DesignerActionPanel ActionPanel => _actionPanel;

		public abstract string FocusId { get; }

		protected IServiceProvider ServiceProvider => _serviceProvider;

		public Line(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
		{
			if (actionPanel == null)
			{
				throw new ArgumentNullException("actionPanel");
			}
			_serviceProvider = serviceProvider;
			_actionPanel = actionPanel;
		}

		protected abstract void AddControls(List<Control> controls);

		internal List<Control> GetControls()
		{
			_addedControls = new List<Control>();
			AddControls(_addedControls);
			foreach (Control addedControl in _addedControls)
			{
				addedControl.Tag = this;
			}
			return _addedControls;
		}

		public abstract void Focus();

		public abstract Size LayoutControls(int top, int width, bool measureOnly);

		public virtual void PaintLine(Graphics g, int lineWidth, int lineHeight)
		{
		}

		protected internal virtual bool ProcessDialogKey(Keys keyData)
		{
			return false;
		}

		internal void RemoveControls(ControlCollection controls)
		{
			for (int i = 0; i < _addedControls.Count; i++)
			{
				Control control = _addedControls[i];
				control.Tag = null;
				controls.Remove(control);
			}
		}

		internal abstract void UpdateActionItem(DesignerActionList actionList, DesignerActionItem actionItem, ToolTip toolTip, ref int currentTabIndex);
	}

	private sealed class DesignerActionPanelHeaderItem : DesignerActionItem
	{
		private string _subtitle;

		public string Subtitle => _subtitle;

		public DesignerActionPanelHeaderItem(string title, string subtitle)
			: base(title, null, null)
		{
			_subtitle = subtitle;
		}
	}

	private sealed class PanelHeaderLine : Line
	{
		private DesignerActionList _actionList;

		private DesignerActionPanelHeaderItem _panelHeaderItem;

		private Label _titleLabel;

		private Label _subtitleLabel;

		private bool _formActive;

		public sealed override string FocusId => string.Empty;

		public PanelHeaderLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
			actionPanel.FontChanged += OnParentControlFontChanged;
		}

		protected override void AddControls(List<Control> controls)
		{
			_titleLabel = new Label();
			_titleLabel.RightToLeft = base.ActionPanel.RightToLeft;
			_titleLabel.BackColor = Color.Transparent;
			_titleLabel.ForeColor = base.ActionPanel.TitleBarTextColor;
			_titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			_titleLabel.UseMnemonic = false;
			_subtitleLabel = new Label();
			_subtitleLabel.RightToLeft = base.ActionPanel.RightToLeft;
			_subtitleLabel.BackColor = Color.Transparent;
			_subtitleLabel.ForeColor = base.ActionPanel.TitleBarTextColor;
			_subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			_subtitleLabel.UseMnemonic = false;
			controls.Add(_titleLabel);
			controls.Add(_subtitleLabel);
			base.ActionPanel.FormActivated += OnFormActivated;
			base.ActionPanel.FormDeactivate += OnFormDeactivate;
		}

		public sealed override void Focus()
		{
		}

		public override Size LayoutControls(int top, int width, bool measureOnly)
		{
			Size preferredSize = _titleLabel.GetPreferredSize(new Size(int.MaxValue, int.MaxValue));
			Size size = Size.Empty;
			if (!string.IsNullOrEmpty(_panelHeaderItem.Subtitle))
			{
				size = _subtitleLabel.GetPreferredSize(new Size(int.MaxValue, int.MaxValue));
			}
			if (!measureOnly)
			{
				if (base.ActionPanel.RightToLeft == RightToLeft.Yes)
				{
					_titleLabel.Location = new Point(width - 5 - preferredSize.Width, top + 3);
					_subtitleLabel.Location = new Point(width - 5 - size.Width, top + 6 + preferredSize.Height);
				}
				else
				{
					_titleLabel.Location = new Point(5, top + 3);
					_subtitleLabel.Location = new Point(5, top + 6 + preferredSize.Height);
				}
				_titleLabel.Size = preferredSize;
				_subtitleLabel.Size = size;
			}
			int num = Math.Max(preferredSize.Width, size.Width) + 10;
			int num2 = (size.IsEmpty ? (preferredSize.Height + 6) : (preferredSize.Height + size.Height + 9));
			return new Size(num + 2, num2 + 1);
		}

		private void OnFormActivated(object sender, EventArgs e)
		{
			_formActive = true;
			base.ActionPanel.Invalidate();
		}

		private void OnFormDeactivate(object sender, EventArgs e)
		{
			_formActive = false;
			base.ActionPanel.Invalidate();
		}

		private void OnParentControlFontChanged(object sender, EventArgs e)
		{
			if (_titleLabel != null && _subtitleLabel != null)
			{
				_titleLabel.Font = new Font(base.ActionPanel.Font, FontStyle.Bold);
				_subtitleLabel.Font = base.ActionPanel.Font;
			}
		}

		public override void PaintLine(Graphics g, int lineWidth, int lineHeight)
		{
			Color color = ((!_formActive && !base.ActionPanel.DropDownActive) ? base.ActionPanel.TitleBarUnselectedColor : (color = base.ActionPanel.TitleBarColor));
			using (SolidBrush brush = new SolidBrush(color))
			{
				g.FillRectangle(brush, 1, 1, lineWidth - 2, lineHeight - 1);
			}
			using Pen pen = new Pen(base.ActionPanel.BorderColor);
			g.DrawLine(pen, 0, lineHeight - 1, lineWidth, lineHeight - 1);
		}

		internal override void UpdateActionItem(DesignerActionList actionList, DesignerActionItem actionItem, ToolTip toolTip, ref int currentTabIndex)
		{
			_actionList = actionList;
			_panelHeaderItem = (DesignerActionPanelHeaderItem)actionItem;
			_titleLabel.Text = _panelHeaderItem.DisplayName;
			_titleLabel.TabIndex = currentTabIndex++;
			_subtitleLabel.Text = _panelHeaderItem.Subtitle;
			_subtitleLabel.TabIndex = currentTabIndex++;
			_subtitleLabel.Visible = _subtitleLabel.Text.Length != 0;
			OnParentControlFontChanged(null, EventArgs.Empty);
		}
	}

	private sealed class MethodLine : Line
	{
		private sealed class MethodItemLinkLabel : LinkLabel
		{
			protected override bool ProcessDialogKey(Keys keyData)
			{
				if ((keyData & Keys.Control) == Keys.Control)
				{
					Keys keys = keyData & Keys.KeyCode;
					Keys keys2 = keys;
					if (keys2 == Keys.Tab)
					{
						return false;
					}
				}
				return base.ProcessDialogKey(keyData);
			}
		}

		private DesignerActionList _actionList;

		private DesignerActionMethodItem _methodItem;

		private MethodItemLinkLabel _linkLabel;

		public sealed override string FocusId => "METHOD:" + _actionList.GetType().FullName + "." + _methodItem.MemberName;

		public MethodLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
		}

		protected override void AddControls(List<Control> controls)
		{
			_linkLabel = new MethodItemLinkLabel();
			_linkLabel.RightToLeft = base.ActionPanel.RightToLeft;
			_linkLabel.ActiveLinkColor = base.ActionPanel.ActiveLinkColor;
			_linkLabel.AutoSize = false;
			_linkLabel.BackColor = Color.Transparent;
			_linkLabel.LinkBehavior = LinkBehavior.HoverUnderline;
			_linkLabel.LinkColor = base.ActionPanel.LinkColor;
			_linkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			_linkLabel.UseMnemonic = false;
			_linkLabel.VisitedLinkColor = base.ActionPanel.LinkColor;
			_linkLabel.LinkClicked += OnLinkLabelLinkClicked;
			controls.Add(_linkLabel);
		}

		public sealed override void Focus()
		{
			_linkLabel.Focus();
		}

		public override Size LayoutControls(int top, int width, bool measureOnly)
		{
			Size preferredSize = _linkLabel.GetPreferredSize(new Size(int.MaxValue, int.MaxValue));
			if (!measureOnly)
			{
				if (base.ActionPanel.RightToLeft == RightToLeft.Yes)
				{
					_linkLabel.Location = new Point(width - 4 - preferredSize.Width, top + 3);
				}
				else
				{
					_linkLabel.Location = new Point(5, top + 3);
				}
				_linkLabel.Size = preferredSize;
			}
			return preferredSize + new Size(9, 7);
		}

		private void OnLinkLabelLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			base.ActionPanel.InMethodInvoke = true;
			UIService uIService = base.ServiceProvider.GetService(typeof(IUIService)) as UIService;
			try
			{
				uIService.SetInvokingActionPanel(base.ActionPanel);
				_methodItem.Invoke();
			}
			catch (Exception ex)
			{
				if (IsCriticalException(ex))
				{
					throw;
				}
				base.ActionPanel.ShowError(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.DesignerActionPanelErrorInvokingAction, CultureInfo.CurrentUICulture), new object[2]
				{
					_methodItem.DisplayName,
					Environment.NewLine + ex.Message
				}));
			}
			finally
			{
				base.ActionPanel.InMethodInvoke = false;
				uIService.SetInvokingActionPanel(null);
			}
		}

		internal override void UpdateActionItem(DesignerActionList actionList, DesignerActionItem actionItem, ToolTip toolTip, ref int currentTabIndex)
		{
			_actionList = actionList;
			_methodItem = (DesignerActionMethodItem)actionItem;
			toolTip.SetToolTip(_linkLabel, _methodItem.Description);
			_linkLabel.Text = StripAmpersands(_methodItem.DisplayName);
			_linkLabel.AccessibleDescription = actionItem.Description;
			_linkLabel.TabIndex = currentTabIndex++;
		}
	}

	private abstract class PropertyLine : Line
	{
		private DesignerActionList _actionList;

		private DesignerActionPropertyItem _propertyItem;

		private object _value;

		private bool _pushingValue;

		private PropertyDescriptor _propDesc;

		private ITypeDescriptorContext _typeDescriptorContext;

		public sealed override string FocusId => "PROPERTY:" + _actionList.GetType().FullName + "." + _propertyItem.MemberName;

		protected PropertyDescriptor PropertyDescriptor
		{
			get
			{
				if (_propDesc == null)
				{
					_propDesc = TypeDescriptor.GetProperties(_actionList)[_propertyItem.MemberName];
				}
				return _propDesc;
			}
		}

		protected DesignerActionPropertyItem PropertyItem => _propertyItem;

		protected ITypeDescriptorContext TypeDescriptorContext
		{
			get
			{
				if (_typeDescriptorContext == null)
				{
					_typeDescriptorContext = new TypeDescriptorContext(base.ServiceProvider, PropertyDescriptor, _actionList);
				}
				return _typeDescriptorContext;
			}
		}

		protected object Value => _value;

		public PropertyLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
		}

		protected abstract void OnPropertyTaskItemUpdated(ToolTip toolTip, ref int currentTabIndex);

		protected abstract void OnValueChanged();

		protected void SetValue(object newValue)
		{
			if (_pushingValue || base.ActionPanel.DropDownActive)
			{
				return;
			}
			base.ActionPanel.InMethodInvoke = true;
			UIService uIService = base.ServiceProvider.GetService(typeof(IUIService)) as UIService;
			_pushingValue = true;
			try
			{
				uIService.SetInvokingActionPanel(base.ActionPanel);
				if (newValue != null)
				{
					Type type = newValue.GetType();
					if (!PropertyDescriptor.PropertyType.IsAssignableFrom(type) && PropertyDescriptor.Converter != null)
					{
						if (!PropertyDescriptor.Converter.CanConvertFrom(_typeDescriptorContext, type))
						{
							base.ActionPanel.ShowError(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.DesignerActionPanelCouldNotConvertValue, CultureInfo.CurrentUICulture), new object[2] { newValue, _propDesc.PropertyType }));
							return;
						}
						newValue = PropertyDescriptor.Converter.ConvertFrom(_typeDescriptorContext, CultureInfo.CurrentCulture, newValue);
					}
				}
				if (!object.Equals(_value, newValue))
				{
					PropertyDescriptor.SetValue(_actionList, newValue);
					_value = PropertyDescriptor.GetValue(_actionList);
					OnValueChanged();
				}
			}
			catch (Exception innerException)
			{
				if (innerException is TargetInvocationException)
				{
					innerException = innerException.InnerException;
				}
				if (IsCriticalException(innerException))
				{
					throw;
				}
				if (!(innerException is NullReferenceException))
				{
					base.ActionPanel.ShowError(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.DesignerActionPanelErrorSettingValue, CultureInfo.CurrentUICulture), new object[3] { newValue, PropertyDescriptor.Name, innerException.Message }));
				}
			}
			finally
			{
				_pushingValue = false;
				base.ActionPanel.InMethodInvoke = false;
				uIService?.SetInvokingActionPanel(null);
			}
		}

		internal sealed override void UpdateActionItem(DesignerActionList actionList, DesignerActionItem actionItem, ToolTip toolTip, ref int currentTabIndex)
		{
			_actionList = actionList;
			_propertyItem = (DesignerActionPropertyItem)actionItem;
			_propDesc = null;
			_typeDescriptorContext = null;
			_value = PropertyDescriptor.GetValue(actionList);
			OnPropertyTaskItemUpdated(toolTip, ref currentTabIndex);
			_pushingValue = true;
			try
			{
				OnValueChanged();
			}
			finally
			{
				_pushingValue = false;
			}
		}
	}

	private sealed class CheckBoxPropertyLine : PropertyLine
	{
		private CheckBox _checkBox;

		public CheckBoxPropertyLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
		}

		protected override void AddControls(List<Control> controls)
		{
			_checkBox = new CheckBox();
			_checkBox.RightToLeft = base.ActionPanel.RightToLeft;
			_checkBox.BackColor = Color.Transparent;
			_checkBox.CheckAlign = System.Drawing.ContentAlignment.MiddleLeft;
			_checkBox.CheckedChanged += OnCheckBoxCheckedChanged;
			_checkBox.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			_checkBox.UseMnemonic = false;
			controls.Add(_checkBox);
		}

		public sealed override void Focus()
		{
			_checkBox.Focus();
		}

		public override Size LayoutControls(int top, int width, bool measureOnly)
		{
			Size preferredSize = _checkBox.GetPreferredSize(new Size(int.MaxValue, int.MaxValue));
			if (!measureOnly)
			{
				if (base.ActionPanel.RightToLeft == RightToLeft.Yes)
				{
					_checkBox.Location = new Point(width - 5 - preferredSize.Width, top + 3);
				}
				else
				{
					_checkBox.Location = new Point(5, top + 3);
				}
				_checkBox.Size = preferredSize;
			}
			return preferredSize + new Size(9, 7);
		}

		private void OnCheckBoxCheckedChanged(object sender, EventArgs e)
		{
			SetValue(_checkBox.Checked);
		}

		protected override void OnPropertyTaskItemUpdated(ToolTip toolTip, ref int currentTabIndex)
		{
			_checkBox.Text = StripAmpersands(base.PropertyItem.DisplayName);
			_checkBox.AccessibleDescription = base.PropertyItem.Description;
			_checkBox.TabIndex = currentTabIndex++;
			toolTip.SetToolTip(_checkBox, base.PropertyItem.Description);
		}

		protected override void OnValueChanged()
		{
			_checkBox.Checked = (bool)base.Value;
		}
	}

	private class TextBoxPropertyLine : PropertyLine
	{
		private sealed class EditorLabel : Label
		{
			private sealed class EditorLabelAccessibleObject : ControlAccessibleObject
			{
				public override string Value => base.Owner.Text;

				public EditorLabelAccessibleObject(EditorLabel owner)
					: base(owner)
				{
				}
			}

			public EditorLabel()
			{
				SetStyle(ControlStyles.Selectable, value: true);
			}

			protected override AccessibleObject CreateAccessibilityInstance()
			{
				return new EditorLabelAccessibleObject(this);
			}

			protected override void OnGotFocus(EventArgs e)
			{
				base.OnGotFocus(e);
				if (base.AccessibilityObject is ControlAccessibleObject controlAccessibleObject)
				{
					controlAccessibleObject.NotifyClients(AccessibleEvents.Focus);
				}
			}

			protected override bool IsInputKey(Keys keyData)
			{
				if (keyData == Keys.Down || keyData == Keys.Up)
				{
					return true;
				}
				return base.IsInputKey(keyData);
			}
		}

		private TextBox _textBox;

		private EditorLabel _readOnlyTextBoxLabel;

		private Control _editControl;

		private Label _label;

		private int _editXPos;

		private bool _textBoxDirty;

		private Point _editRegionLocation;

		private Point _editRegionRelativeLocation;

		private Size _editRegionSize;

		protected Control EditControl => _editControl;

		protected Point EditRegionLocation => _editRegionLocation;

		protected Point EditRegionRelativeLocation => _editRegionRelativeLocation;

		protected Size EditRegionSize => _editRegionSize;

		public TextBoxPropertyLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
		}

		protected override void AddControls(List<Control> controls)
		{
			_label = new Label();
			_label.RightToLeft = base.ActionPanel.RightToLeft;
			_label.BackColor = Color.Transparent;
			_label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			_label.UseMnemonic = false;
			_readOnlyTextBoxLabel = new EditorLabel();
			_readOnlyTextBoxLabel.RightToLeft = base.ActionPanel.RightToLeft;
			_readOnlyTextBoxLabel.BackColor = Color.Transparent;
			_readOnlyTextBoxLabel.TabStop = true;
			_readOnlyTextBoxLabel.TextAlign = System.Drawing.ContentAlignment.TopLeft;
			_readOnlyTextBoxLabel.UseMnemonic = false;
			_readOnlyTextBoxLabel.Visible = false;
			_readOnlyTextBoxLabel.MouseClick += OnReadOnlyTextBoxLabelClick;
			_readOnlyTextBoxLabel.Enter += OnReadOnlyTextBoxLabelEnter;
			_readOnlyTextBoxLabel.Leave += OnReadOnlyTextBoxLabelLeave;
			_readOnlyTextBoxLabel.KeyDown += OnReadOnlyTextBoxLabelKeyDown;
			_textBox = new TextBox();
			_textBox.RightToLeft = base.ActionPanel.RightToLeft;
			_textBox.BorderStyle = BorderStyle.None;
			_textBox.TextAlign = HorizontalAlignment.Left;
			_textBox.Visible = false;
			_textBox.TextChanged += OnTextBoxTextChanged;
			_textBox.KeyDown += OnTextBoxKeyDown;
			_textBox.LostFocus += OnTextBoxLostFocus;
			controls.Add(_readOnlyTextBoxLabel);
			controls.Add(_textBox);
			controls.Add(_label);
		}

		public sealed override void Focus()
		{
			_editControl.Focus();
		}

		internal int GetEditRegionXPos()
		{
			if (string.IsNullOrEmpty(_label.Text))
			{
				return 5;
			}
			return 5 + _label.GetPreferredSize(new Size(int.MaxValue, int.MaxValue)).Width + 5;
		}

		protected virtual int GetTextBoxLeftPadding(int textBoxHeight)
		{
			return 1;
		}

		protected virtual int GetTextBoxRightPadding(int textBoxHeight)
		{
			return 1;
		}

		public override Size LayoutControls(int top, int width, bool measureOnly)
		{
			int height = _textBox.GetPreferredSize(new Size(int.MaxValue, int.MaxValue)).Height;
			height += 2;
			int height2 = height + 7 + 2 + 2;
			int num = Math.Max(_editXPos, GetEditRegionXPos());
			int num2 = num + 150 + 4;
			width = Math.Max(width, num2);
			int num3 = width - num2;
			if (!measureOnly)
			{
				_editRegionLocation = new Point((base.ActionPanel.RightToLeft == RightToLeft.Yes) ? 5 : num, top + 4);
				_editRegionRelativeLocation = new Point((base.ActionPanel.RightToLeft == RightToLeft.Yes) ? 5 : num, 4);
				_editRegionSize = new Size(150 + num3, height + 2);
				int width2 = _label.GetPreferredSize(new Size(int.MaxValue, int.MaxValue)).Width;
				_label.Size = new Size(width2, height2);
				if (base.ActionPanel.RightToLeft == RightToLeft.Yes)
				{
					_label.Location = new Point(width - 5 - width2, top);
				}
				else
				{
					_label.Location = new Point(5, top);
				}
				int num4 = 0;
				if (_editControl is TextBox)
				{
					num4 = 2;
				}
				_editControl.Width = _editRegionSize.Width - GetTextBoxRightPadding(height) - GetTextBoxLeftPadding(height) - num4;
				_editControl.Height = _editRegionSize.Height - 2 - 1;
				if (base.ActionPanel.RightToLeft == RightToLeft.Yes)
				{
					_editControl.Location = new Point(_editRegionLocation.X + _editRegionSize.Width - _editControl.Width - GetTextBoxLeftPadding(height) - num4, _editRegionLocation.Y + 1 + 1);
				}
				else
				{
					_editControl.Location = new Point(_editRegionLocation.X + GetTextBoxLeftPadding(height) + 1 + num4, _editRegionLocation.Y + 1 + 1);
				}
			}
			return new Size(width, height2);
		}

		protected virtual bool IsReadOnly()
		{
			return IsReadOnlyProperty(base.PropertyDescriptor);
		}

		protected override void OnPropertyTaskItemUpdated(ToolTip toolTip, ref int currentTabIndex)
		{
			_label.Text = StripAmpersands(base.PropertyItem.DisplayName);
			_label.TabIndex = currentTabIndex++;
			toolTip.SetToolTip(_label, base.PropertyItem.Description);
			_textBoxDirty = false;
			if (IsReadOnly())
			{
				_readOnlyTextBoxLabel.Visible = true;
				_textBox.Visible = false;
				_textBox.Location = new Point(int.MaxValue, int.MaxValue);
				_editControl = _readOnlyTextBoxLabel;
			}
			else
			{
				_readOnlyTextBoxLabel.Visible = false;
				_readOnlyTextBoxLabel.Location = new Point(int.MaxValue, int.MaxValue);
				_textBox.Visible = true;
				_editControl = _textBox;
			}
			_editControl.AccessibleDescription = base.PropertyItem.Description;
			_editControl.AccessibleName = StripAmpersands(base.PropertyItem.DisplayName);
			_editControl.TabIndex = currentTabIndex++;
			_editControl.BringToFront();
		}

		protected virtual void OnReadOnlyTextBoxLabelClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Focus();
			}
		}

		private void OnReadOnlyTextBoxLabelEnter(object sender, EventArgs e)
		{
			_readOnlyTextBoxLabel.ForeColor = SystemColors.HighlightText;
			_readOnlyTextBoxLabel.BackColor = SystemColors.Highlight;
		}

		private void OnReadOnlyTextBoxLabelLeave(object sender, EventArgs e)
		{
			_readOnlyTextBoxLabel.ForeColor = SystemColors.WindowText;
			_readOnlyTextBoxLabel.BackColor = SystemColors.Window;
		}

		protected TypeConverter.StandardValuesCollection GetStandardValues()
		{
			TypeConverter converter = base.PropertyDescriptor.Converter;
			if (converter != null && converter.GetStandardValuesSupported(base.TypeDescriptorContext))
			{
				return converter.GetStandardValues(base.TypeDescriptorContext);
			}
			return null;
		}

		private void OnEditControlKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Down)
			{
				e.Handled = true;
				TypeConverter.StandardValuesCollection standardValues = GetStandardValues();
				if (standardValues == null)
				{
					return;
				}
				for (int i = 0; i < standardValues.Count; i++)
				{
					if (object.Equals(base.Value, standardValues[i]))
					{
						if (i < standardValues.Count - 1)
						{
							SetValue(standardValues[i + 1]);
						}
						return;
					}
				}
				if (standardValues.Count > 0)
				{
					SetValue(standardValues[0]);
				}
			}
			else
			{
				if (e.KeyCode != Keys.Up)
				{
					return;
				}
				e.Handled = true;
				TypeConverter.StandardValuesCollection standardValues2 = GetStandardValues();
				if (standardValues2 == null)
				{
					return;
				}
				for (int j = 0; j < standardValues2.Count; j++)
				{
					if (object.Equals(base.Value, standardValues2[j]))
					{
						if (j > 0)
						{
							SetValue(standardValues2[j - 1]);
						}
						return;
					}
				}
				if (standardValues2.Count > 0)
				{
					SetValue(standardValues2[standardValues2.Count - 1]);
				}
			}
		}

		private void OnReadOnlyTextBoxLabelKeyDown(object sender, KeyEventArgs e)
		{
			OnEditControlKeyDown(e);
		}

		private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
		{
			if (!base.ActionPanel.DropDownActive)
			{
				if (e.KeyCode == Keys.Return)
				{
					UpdateValue();
					e.Handled = true;
				}
				else
				{
					OnEditControlKeyDown(e);
				}
			}
		}

		private void OnTextBoxLostFocus(object sender, EventArgs e)
		{
			if (!base.ActionPanel.DropDownActive)
			{
				UpdateValue();
			}
		}

		private void OnTextBoxTextChanged(object sender, EventArgs e)
		{
			_textBoxDirty = true;
		}

		protected override void OnValueChanged()
		{
			_editControl.Text = base.PropertyDescriptor.Converter.ConvertToString(base.TypeDescriptorContext, base.Value);
		}

		public override void PaintLine(Graphics g, int lineWidth, int lineHeight)
		{
			Rectangle rect = new Rectangle(EditRegionRelativeLocation, EditRegionSize);
			g.FillRectangle(SystemBrushes.Window, rect);
			g.DrawRectangle(SystemPens.ControlDark, rect);
		}

		internal void SetEditRegionXPos(int xPos)
		{
			if (!string.IsNullOrEmpty(_label.Text))
			{
				_editXPos = xPos;
			}
			else
			{
				_editXPos = 5;
			}
		}

		private void UpdateValue()
		{
			if (_textBoxDirty)
			{
				SetValue(_editControl.Text);
				_textBoxDirty = false;
			}
		}
	}

	private sealed class EditorPropertyLine : TextBoxPropertyLine, IWindowsFormsEditorService, IServiceProvider
	{
		internal class FlyoutDialog : Form
		{
			private Control _hostedControl;

			private Control _parentControl;

			protected override CreateParams CreateParams
			{
				get
				{
					CreateParams createParams = base.CreateParams;
					createParams.ExStyle |= 128;
					createParams.Style |= -2139095040;
					createParams.ClassStyle |= 2048;
					if (_parentControl != null && !_parentControl.IsDisposed)
					{
						createParams.Parent = _parentControl.Handle;
					}
					return createParams;
				}
			}

			public FlyoutDialog(Control hostedControl, Control parentControl, Color borderColor, Font font)
			{
				_hostedControl = hostedControl;
				_parentControl = parentControl;
				BackColor = SystemColors.Window;
				base.ControlBox = false;
				Font = font;
				base.FormBorderStyle = FormBorderStyle.None;
				base.MinimizeBox = false;
				base.MaximizeBox = false;
				base.ShowInTaskbar = false;
				base.StartPosition = FormStartPosition.Manual;
				Text = string.Empty;
				SuspendLayout();
				try
				{
					base.Controls.Add(hostedControl);
					int num = Math.Max(_hostedControl.Width, SystemInformation.MinimumWindowSize.Width);
					int num2 = Math.Max(_hostedControl.Height, SystemInformation.MinimizedWindowSize.Height);
					if (!borderColor.IsEmpty)
					{
						base.DockPadding.All = 1;
						BackColor = borderColor;
						num += 2;
						num2 += 4;
					}
					_hostedControl.Dock = DockStyle.Fill;
					base.Width = num;
					base.Height = num2;
				}
				finally
				{
					ResumeLayout();
				}
			}

			public virtual void FocusComponent()
			{
				if (_hostedControl != null && base.Visible)
				{
					_hostedControl.Focus();
				}
			}

			public void DoModalLoop()
			{
				while (base.Visible)
				{
					Application.DoEvents();
					UnsafeNativeMethods.MsgWaitForMultipleObjects(0, IntPtr.Zero, fWaitAll: true, 250, 255);
				}
			}

			private bool OwnsWindow(IntPtr hWnd)
			{
				while (hWnd != IntPtr.Zero)
				{
					hWnd = UnsafeNativeMethods.GetWindowLong(new HandleRef(null, hWnd), -8);
					if (hWnd == IntPtr.Zero)
					{
						return false;
					}
					if (hWnd == base.Handle)
					{
						return true;
					}
				}
				return false;
			}

			protected override bool ProcessDialogKey(Keys keyData)
			{
				if (keyData == (Keys.Down | Keys.Alt) || keyData == (Keys.Up | Keys.Alt) || keyData == Keys.F4)
				{
					base.Visible = false;
					return true;
				}
				return base.ProcessDialogKey(keyData);
			}

			public void ShowDropDown(Control parent)
			{
				try
				{
					UnsafeNativeMethods.SetWindowLong(new HandleRef(this, base.Handle), -8, new HandleRef(parent, parent.Handle));
					IntPtr capture = UnsafeNativeMethods.GetCapture();
					if (capture != IntPtr.Zero)
					{
						UnsafeNativeMethods.SendMessage(new HandleRef(null, capture), 31, 0, 0);
						SafeNativeMethods.ReleaseCapture();
					}
					base.Visible = true;
					FocusComponent();
					DoModalLoop();
				}
				finally
				{
					UnsafeNativeMethods.SetWindowLong(new HandleRef(this, base.Handle), -8, new HandleRef(null, IntPtr.Zero));
					if (parent != null && parent.Visible)
					{
						parent.Focus();
					}
				}
			}

			protected override void WndProc(ref Message m)
			{
				if (m.Msg == 6 && base.Visible && NativeMethods.Util.LOWORD((int)m.WParam) == 0 && !OwnsWindow(m.LParam))
				{
					base.Visible = false;
					if (m.LParam == IntPtr.Zero)
					{
						Control topLevelControl = _parentControl.TopLevelControl;
						if (topLevelControl is ToolStripDropDown toolStripDropDown)
						{
							toolStripDropDown.Close();
						}
						else if (topLevelControl != null)
						{
							topLevelControl.Visible = false;
						}
					}
				}
				else
				{
					base.WndProc(ref m);
				}
			}
		}

		private class DropDownHolder : FlyoutDialog
		{
			private EditorPropertyLine _parent;

			public DropDownHolder(Control hostedControl, Control parentControl, Color borderColor, Font font, EditorPropertyLine parent)
				: base(hostedControl, parentControl, borderColor, font)
			{
				_parent = parent;
				_parent.ActionPanel.SetDropDownActive(active: true);
			}

			protected override void OnClosed(EventArgs e)
			{
				base.OnClosed(e);
				_parent.ActionPanel.SetDropDownActive(active: false);
			}

			protected override bool ProcessDialogKey(Keys keyData)
			{
				if (keyData == Keys.Escape)
				{
					_parent._ignoreDropDownValue = true;
					base.Visible = false;
					return true;
				}
				return base.ProcessDialogKey(keyData);
			}
		}

		private static class NativeMethods
		{
			internal static class Util
			{
				public static int LOWORD(int n)
				{
					return n & 0xFFFF;
				}
			}

			public static class CommonHandles
			{
				public static HandleCollector GdiHandleCollector = new HandleCollector("GDI", 500);

				public static HandleCollector HdcHandleCollector = new HandleCollector("HDC", 2);
			}

			[StructLayout(LayoutKind.Sequential)]
			public class SIZE
			{
				public int cx;

				public int cy;
			}

			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			public struct TEXTMETRIC
			{
				public int tmHeight;

				public int tmAscent;

				public int tmDescent;

				public int tmInternalLeading;

				public int tmExternalLeading;

				public int tmAveCharWidth;

				public int tmMaxCharWidth;

				public int tmWeight;

				public int tmOverhang;

				public int tmDigitizedAspectX;

				public int tmDigitizedAspectY;

				public char tmFirstChar;

				public char tmLastChar;

				public char tmDefaultChar;

				public char tmBreakChar;

				public byte tmItalic;

				public byte tmUnderlined;

				public byte tmStruckOut;

				public byte tmPitchAndFamily;

				public byte tmCharSet;
			}

			public struct TEXTMETRICA
			{
				public int tmHeight;

				public int tmAscent;

				public int tmDescent;

				public int tmInternalLeading;

				public int tmExternalLeading;

				public int tmAveCharWidth;

				public int tmMaxCharWidth;

				public int tmWeight;

				public int tmOverhang;

				public int tmDigitizedAspectX;

				public int tmDigitizedAspectY;

				public byte tmFirstChar;

				public byte tmLastChar;

				public byte tmDefaultChar;

				public byte tmBreakChar;

				public byte tmItalic;

				public byte tmUnderlined;

				public byte tmStruckOut;

				public byte tmPitchAndFamily;

				public byte tmCharSet;
			}

			public const int WM_ACTIVATE = 6;

			public const int WM_CANCELMODE = 31;

			public const int WM_MOUSEACTIVATE = 33;

			public const int WM_NCLBUTTONDOWN = 161;

			public const int WM_NCRBUTTONDOWN = 164;

			public const int WM_NCMBUTTONDOWN = 167;

			public const int WM_LBUTTONDOWN = 513;

			public const int WM_RBUTTONDOWN = 516;

			public const int WM_MBUTTONDOWN = 519;

			public const int WA_INACTIVE = 0;

			public const int WA_ACTIVE = 1;

			public const int WS_EX_TOOLWINDOW = 128;

			public const int WS_POPUP = int.MinValue;

			public const int WS_BORDER = 8388608;

			public const int GWL_HWNDPARENT = -8;

			public const int QS_KEY = 1;

			public const int QS_MOUSEMOVE = 2;

			public const int QS_MOUSEBUTTON = 4;

			public const int QS_POSTMESSAGE = 8;

			public const int QS_TIMER = 16;

			public const int QS_PAINT = 32;

			public const int QS_SENDMESSAGE = 64;

			public const int QS_HOTKEY = 128;

			public const int QS_ALLPOSTMESSAGE = 256;

			public const int QS_MOUSE = 6;

			public const int QS_INPUT = 7;

			public const int QS_ALLEVENTS = 191;

			public const int QS_ALLINPUT = 255;

			public const int CS_SAVEBITS = 2048;
		}

		private static class SafeNativeMethods
		{
			[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "DeleteObject", ExactSpelling = true, SetLastError = true)]
			private static extern bool IntDeleteObject(HandleRef hObject);

			public static bool DeleteObject(HandleRef hObject)
			{
				NativeMethods.CommonHandles.GdiHandleCollector.Remove();
				return IntDeleteObject(hObject);
			}

			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern bool ReleaseCapture();

			[DllImport("gdi32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
			public static extern IntPtr SelectObject(HandleRef hDC, HandleRef hObject);

			[DllImport("gdi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
			public static extern int GetTextExtentPoint32(HandleRef hDC, string str, int len, [In][Out] NativeMethods.SIZE size);

			[DllImport("gdi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
			public static extern int GetTextMetricsW(HandleRef hDC, [In][Out] ref NativeMethods.TEXTMETRIC lptm);

			[DllImport("gdi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
			public static extern int GetTextMetricsA(HandleRef hDC, [In][Out] ref NativeMethods.TEXTMETRICA lptm);

			public static int GetTextMetrics(HandleRef hDC, ref NativeMethods.TEXTMETRIC lptm)
			{
				if (Marshal.SystemDefaultCharSize == 1)
				{
					NativeMethods.TEXTMETRICA lptm2 = default(NativeMethods.TEXTMETRICA);
					int textMetricsA = GetTextMetricsA(hDC, ref lptm2);
					lptm.tmHeight = lptm2.tmHeight;
					lptm.tmAscent = lptm2.tmAscent;
					lptm.tmDescent = lptm2.tmDescent;
					lptm.tmInternalLeading = lptm2.tmInternalLeading;
					lptm.tmExternalLeading = lptm2.tmExternalLeading;
					lptm.tmAveCharWidth = lptm2.tmAveCharWidth;
					lptm.tmMaxCharWidth = lptm2.tmMaxCharWidth;
					lptm.tmWeight = lptm2.tmWeight;
					lptm.tmOverhang = lptm2.tmOverhang;
					lptm.tmDigitizedAspectX = lptm2.tmDigitizedAspectX;
					lptm.tmDigitizedAspectY = lptm2.tmDigitizedAspectY;
					lptm.tmFirstChar = (char)lptm2.tmFirstChar;
					lptm.tmLastChar = (char)lptm2.tmLastChar;
					lptm.tmDefaultChar = (char)lptm2.tmDefaultChar;
					lptm.tmBreakChar = (char)lptm2.tmBreakChar;
					lptm.tmItalic = lptm2.tmItalic;
					lptm.tmUnderlined = lptm2.tmUnderlined;
					lptm.tmStruckOut = lptm2.tmStruckOut;
					lptm.tmPitchAndFamily = lptm2.tmPitchAndFamily;
					lptm.tmCharSet = lptm2.tmCharSet;
					return textMetricsA;
				}
				return GetTextMetricsW(hDC, ref lptm);
			}
		}

		private static class UnsafeNativeMethods
		{
			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern IntPtr GetWindowLong(HandleRef hWnd, int nIndex);

			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern IntPtr SetWindowLong(HandleRef hWnd, int nIndex, HandleRef dwNewLong);

			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern int MsgWaitForMultipleObjects(int nCount, IntPtr pHandles, bool fWaitAll, int dwMilliseconds, int dwWakeMask);

			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern IntPtr SendMessage(HandleRef hWnd, int msg, int wParam, int lParam);

			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern IntPtr GetCapture();

			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetDC", ExactSpelling = true)]
			private static extern IntPtr IntGetDC(HandleRef hWnd);

			public static IntPtr GetDC(HandleRef hWnd)
			{
				NativeMethods.CommonHandles.HdcHandleCollector.Add();
				return IntGetDC(hWnd);
			}

			[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "ReleaseDC", ExactSpelling = true)]
			private static extern int IntReleaseDC(HandleRef hWnd, HandleRef hDC);

			public static int ReleaseDC(HandleRef hWnd, HandleRef hDC)
			{
				NativeMethods.CommonHandles.HdcHandleCollector.Remove();
				return IntReleaseDC(hWnd, hDC);
			}
		}

		internal sealed class EditorButton : Button
		{
			private bool _mouseOver;

			private bool _mouseDown;

			private bool _ellipsis;

			public bool Ellipsis
			{
				get
				{
					return _ellipsis;
				}
				set
				{
					_ellipsis = value;
				}
			}

			protected override void OnMouseDown(MouseEventArgs e)
			{
				base.OnMouseDown(e);
				if (e.Button == MouseButtons.Left)
				{
					_mouseDown = true;
				}
			}

			protected override void OnMouseEnter(EventArgs e)
			{
				base.OnMouseEnter(e);
				_mouseOver = true;
			}

			protected override void OnMouseLeave(EventArgs e)
			{
				base.OnMouseLeave(e);
				_mouseOver = false;
			}

			protected override void OnMouseUp(MouseEventArgs e)
			{
				base.OnMouseUp(e);
				if (e.Button == MouseButtons.Left)
				{
					_mouseDown = false;
				}
			}

			protected override void OnPaint(PaintEventArgs e)
			{
				Graphics graphics = e.Graphics;
				if (_ellipsis)
				{
					PushButtonState pushButtonState = PushButtonState.Normal;
					if (_mouseDown)
					{
						pushButtonState = PushButtonState.Pressed;
					}
					else if (_mouseOver)
					{
						pushButtonState = PushButtonState.Hot;
					}
					ButtonRenderer.DrawButton(graphics, new Rectangle(-1, -1, base.Width + 2, base.Height + 2), "…", Font, Focused, pushButtonState);
					return;
				}
				if (ComboBoxRenderer.IsSupported)
				{
					ComboBoxState comboBoxState = ComboBoxState.Normal;
					if (base.Enabled)
					{
						if (_mouseDown)
						{
							comboBoxState = ComboBoxState.Pressed;
						}
						else if (_mouseOver)
						{
							comboBoxState = ComboBoxState.Hot;
						}
					}
					else
					{
						comboBoxState = ComboBoxState.Disabled;
					}
					ComboBoxRenderer.DrawDropDownButton(graphics, new Rectangle(0, 0, base.Width, base.Height), comboBoxState);
				}
				else
				{
					PushButtonState pushButtonState2 = PushButtonState.Normal;
					if (base.Enabled)
					{
						if (_mouseDown)
						{
							pushButtonState2 = PushButtonState.Pressed;
						}
						else if (_mouseOver)
						{
							pushButtonState2 = PushButtonState.Hot;
						}
					}
					else
					{
						pushButtonState2 = PushButtonState.Disabled;
					}
					ButtonRenderer.DrawButton(graphics, new Rectangle(-1, -1, base.Width + 2, base.Height + 2), string.Empty, Font, Focused, pushButtonState2);
					try
					{
						Icon icon = (Icon)SR.ResourceManager.GetObject("arrow");
						try
						{
							Bitmap bitmap = icon.ToBitmap();
							ImageAttributes imageAttributes = new ImageAttributes();
							try
							{
								ColorMap colorMap = new ColorMap();
								colorMap.OldColor = Color.Black;
								colorMap.NewColor = SystemColors.WindowText;
								imageAttributes.SetRemapTable(new ColorMap[1] { colorMap }, ColorAdjustType.Bitmap);
								int num = bitmap.Width;
								int num2 = bitmap.Height;
								graphics.DrawImage(bitmap, new Rectangle((base.Width - num + 1) / 2, (base.Height - num2 + 1) / 2, num, num2), 0, 0, num, num, GraphicsUnit.Pixel, imageAttributes, null, IntPtr.Zero);
							}
							finally
							{
								imageAttributes?.Dispose();
							}
						}
						finally
						{
							icon?.Dispose();
						}
					}
					catch
					{
					}
				}
				if (Focused)
				{
					ControlPaint.DrawFocusRectangle(graphics, new Rectangle(2, 2, base.Width - 5, base.Height - 5));
				}
			}

			public void ResetMouseStates()
			{
				_mouseDown = false;
				_mouseOver = false;
				Invalidate();
			}
		}

		private EditorButton _button;

		private UITypeEditor _editor;

		private bool _hasSwatch;

		private Image _swatch;

		private FlyoutDialog _dropDownHolder;

		private bool _ignoreNextSelectChange;

		private bool _ignoreDropDownValue;

		public EditorPropertyLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
		}

		private void ActivateDropDown()
		{
			if (_editor != null)
			{
				object value = _editor.EditValue(base.TypeDescriptorContext, this, base.Value);
				SetValue(value);
				return;
			}
			ListBox listBox = new ListBox();
			listBox.RightToLeft = base.ActionPanel.RightToLeft;
			listBox.BorderStyle = BorderStyle.None;
			listBox.IntegralHeight = false;
			listBox.Font = base.ActionPanel.Font;
			listBox.SelectedIndexChanged += OnListBoxSelectedIndexChanged;
			listBox.KeyDown += OnListBoxKeyDown;
			TypeConverter.StandardValuesCollection standardValues = GetStandardValues();
			if (standardValues != null)
			{
				foreach (object item in standardValues)
				{
					string text = base.PropertyDescriptor.Converter.ConvertToString(base.TypeDescriptorContext, CultureInfo.CurrentCulture, item);
					listBox.Items.Add(text);
					if (item != null && item.Equals(base.Value))
					{
						listBox.SelectedItem = text;
					}
				}
			}
			int num = 0;
			IntPtr dC = UnsafeNativeMethods.GetDC(new HandleRef(listBox, listBox.Handle));
			IntPtr handle = listBox.Font.ToHfont();
			NativeMethods.CommonHandles.GdiHandleCollector.Add();
			NativeMethods.TEXTMETRIC lptm = default(NativeMethods.TEXTMETRIC);
			try
			{
				handle = SafeNativeMethods.SelectObject(new HandleRef(listBox, dC), new HandleRef(listBox.Font, handle));
				if (listBox.Items.Count > 0)
				{
					NativeMethods.SIZE sIZE = new NativeMethods.SIZE();
					foreach (string item2 in listBox.Items)
					{
						SafeNativeMethods.GetTextExtentPoint32(new HandleRef(listBox, dC), item2, item2.Length, sIZE);
						num = Math.Max(sIZE.cx, num);
					}
				}
				SafeNativeMethods.GetTextMetrics(new HandleRef(listBox, dC), ref lptm);
				num += 2 + lptm.tmMaxCharWidth + SystemInformation.VerticalScrollBarWidth;
				handle = SafeNativeMethods.SelectObject(new HandleRef(listBox, dC), new HandleRef(listBox.Font, handle));
			}
			finally
			{
				SafeNativeMethods.DeleteObject(new HandleRef(listBox.Font, handle));
				UnsafeNativeMethods.ReleaseDC(new HandleRef(listBox, listBox.Handle), new HandleRef(listBox, dC));
			}
			listBox.Height = Math.Max(lptm.tmHeight + 2, Math.Min(200, listBox.PreferredHeight));
			listBox.Width = Math.Max(num, base.EditRegionSize.Width);
			_ignoreDropDownValue = false;
			try
			{
				ShowDropDown(listBox, SystemColors.ControlDark);
			}
			finally
			{
				listBox.SelectedIndexChanged -= OnListBoxSelectedIndexChanged;
				listBox.KeyDown -= OnListBoxKeyDown;
			}
			if (!_ignoreDropDownValue && listBox.SelectedItem != null)
			{
				SetValue(listBox.SelectedItem);
			}
		}

		protected override void AddControls(List<Control> controls)
		{
			base.AddControls(controls);
			_button = new EditorButton();
			_button.Click += OnButtonClick;
			_button.GotFocus += OnButtonGotFocus;
			controls.Add(_button);
		}

		private void CloseDropDown()
		{
			if (_dropDownHolder != null)
			{
				_dropDownHolder.Visible = false;
			}
		}

		protected override int GetTextBoxLeftPadding(int textBoxHeight)
		{
			if (_hasSwatch)
			{
				return base.GetTextBoxLeftPadding(textBoxHeight) + textBoxHeight + 2;
			}
			return base.GetTextBoxLeftPadding(textBoxHeight);
		}

		protected override int GetTextBoxRightPadding(int textBoxHeight)
		{
			return base.GetTextBoxRightPadding(textBoxHeight) + textBoxHeight + 2;
		}

		protected override bool IsReadOnly()
		{
			if (base.IsReadOnly())
			{
				return true;
			}
			bool flag = !base.PropertyDescriptor.Converter.CanConvertFrom(base.TypeDescriptorContext, typeof(string));
			bool result = base.PropertyDescriptor.Converter.GetStandardValuesSupported(base.TypeDescriptorContext) && base.PropertyDescriptor.Converter.GetStandardValuesExclusive(base.TypeDescriptorContext);
			if (!flag)
			{
				return result;
			}
			return true;
		}

		public override Size LayoutControls(int top, int width, bool measureOnly)
		{
			Size result = base.LayoutControls(top, width, measureOnly);
			if (!measureOnly)
			{
				int num = base.EditRegionSize.Height - 2 - 1;
				if (base.ActionPanel.RightToLeft == RightToLeft.Yes)
				{
					_button.Location = new Point(7, base.EditRegionLocation.Y + 1 + 1);
				}
				else
				{
					_button.Location = new Point(base.EditRegionLocation.X + base.EditRegionSize.Width - num - 1, base.EditRegionLocation.Y + 1 + 1);
				}
				_button.Size = new Size(num, num);
			}
			return result;
		}

		private void OnButtonClick(object sender, EventArgs e)
		{
			ActivateDropDown();
		}

		private void OnButtonGotFocus(object sender, EventArgs e)
		{
			if (!_button.Ellipsis)
			{
				Focus();
			}
		}

		private void OnListBoxKeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Return)
			{
				_ignoreNextSelectChange = false;
				CloseDropDown();
				e.Handled = true;
			}
			else
			{
				_ignoreNextSelectChange = true;
			}
		}

		private void OnListBoxSelectedIndexChanged(object sender, EventArgs e)
		{
			if (_ignoreNextSelectChange)
			{
				_ignoreNextSelectChange = false;
			}
			else
			{
				CloseDropDown();
			}
		}

		protected override void OnPropertyTaskItemUpdated(ToolTip toolTip, ref int currentTabIndex)
		{
			_editor = (UITypeEditor)base.PropertyDescriptor.GetEditor(typeof(UITypeEditor));
			base.OnPropertyTaskItemUpdated(toolTip, ref currentTabIndex);
			if (_editor != null)
			{
				_button.Ellipsis = _editor.GetEditStyle(base.TypeDescriptorContext) == UITypeEditorEditStyle.Modal;
				_hasSwatch = _editor.GetPaintValueSupported(base.TypeDescriptorContext);
			}
			else
			{
				_button.Ellipsis = false;
			}
			if (_button.Ellipsis)
			{
				base.EditControl.AccessibleRole = (IsReadOnly() ? AccessibleRole.StaticText : AccessibleRole.Text);
			}
			else
			{
				base.EditControl.AccessibleRole = (IsReadOnly() ? AccessibleRole.DropList : AccessibleRole.ComboBox);
			}
			_button.TabStop = _button.Ellipsis;
			_button.TabIndex = currentTabIndex++;
			_button.AccessibleRole = (_button.Ellipsis ? AccessibleRole.PushButton : AccessibleRole.ButtonDropDown);
			_button.AccessibleDescription = base.EditControl.AccessibleDescription;
			_button.AccessibleName = base.EditControl.AccessibleName;
		}

		protected override void OnReadOnlyTextBoxLabelClick(object sender, MouseEventArgs e)
		{
			base.OnReadOnlyTextBoxLabelClick(sender, e);
			if (e.Button == MouseButtons.Left)
			{
				if (_editor != null)
				{
					_editor.GetEditStyle(base.TypeDescriptorContext);
				}
				if (base.ActionPanel.DropDownActive)
				{
					_ignoreDropDownValue = true;
					CloseDropDown();
				}
				else
				{
					ActivateDropDown();
				}
			}
		}

		protected override void OnValueChanged()
		{
			base.OnValueChanged();
			_swatch = null;
			if (_hasSwatch)
			{
				base.ActionPanel.Invalidate(new Rectangle(base.EditRegionLocation, base.EditRegionSize), invalidateChildren: false);
			}
		}

		public override void PaintLine(Graphics g, int lineWidth, int lineHeight)
		{
			base.PaintLine(g, lineWidth, lineHeight);
			if (!_hasSwatch)
			{
				return;
			}
			if (_swatch == null)
			{
				int num = base.EditRegionSize.Height - 2;
				int num2 = num - 1;
				_swatch = new Bitmap(num, num2);
				Rectangle rectangle = new Rectangle(1, 1, num - 2, num2 - 2);
				using Graphics graphics = Graphics.FromImage(_swatch);
				_editor.PaintValue(base.Value, graphics, rectangle);
				graphics.DrawRectangle(SystemPens.ControlDark, new Rectangle(0, 0, num - 1, num2 - 1));
			}
			g.DrawImage(_swatch, new Point(base.EditRegionRelativeLocation.X + 2, 6));
		}

		protected internal override bool ProcessDialogKey(Keys keyData)
		{
			if (!_button.Focused && !_button.Ellipsis && !base.ActionPanel.DropDownActive && (keyData == (Keys.Down | Keys.Alt) || keyData == (Keys.Up | Keys.Alt) || keyData == Keys.F4))
			{
				ActivateDropDown();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		private void ShowDropDown(Control hostedControl, Color borderColor)
		{
			hostedControl.Width = Math.Max(hostedControl.Width, base.EditRegionSize.Width - 2);
			_dropDownHolder = new DropDownHolder(hostedControl, base.ActionPanel, borderColor, base.ActionPanel.Font, this);
			if (base.ActionPanel.RightToLeft != RightToLeft.Yes)
			{
				Rectangle r = new Rectangle(Point.Empty, base.EditRegionSize);
				Size size = _dropDownHolder.Size;
				Point location = base.ActionPanel.PointToScreen(base.EditRegionLocation);
				Rectangle workingArea = Screen.FromRectangle(base.ActionPanel.RectangleToScreen(r)).WorkingArea;
				size.Width = Math.Max(r.Width + 1, size.Width);
				location.X = Math.Min(workingArea.Right - size.Width, Math.Max(workingArea.X, location.X + r.Right - size.Width));
				location.Y += r.Y;
				if (workingArea.Bottom < size.Height + location.Y + r.Height)
				{
					location.Y -= size.Height + 1;
				}
				else
				{
					location.Y += r.Height;
				}
				_dropDownHolder.Location = location;
			}
			else
			{
				_dropDownHolder.RightToLeft = base.ActionPanel.RightToLeft;
				Rectangle r2 = new Rectangle(Point.Empty, base.EditRegionSize);
				Size size2 = _dropDownHolder.Size;
				Point location2 = base.ActionPanel.PointToScreen(new Point(base.EditRegionLocation.X + base.EditRegionSize.Width, base.EditRegionLocation.Y));
				Rectangle workingArea2 = Screen.FromRectangle(base.ActionPanel.RectangleToScreen(r2)).WorkingArea;
				size2.Width = Math.Max(r2.Width + 1, size2.Width);
				location2.X = Math.Min(workingArea2.Right - size2.Width, Math.Max(workingArea2.X, location2.X - r2.Width));
				location2.Y += r2.Y;
				if (workingArea2.Bottom < size2.Height + location2.Y + r2.Height)
				{
					location2.Y -= size2.Height + 1;
				}
				else
				{
					location2.Y += r2.Height;
				}
				_dropDownHolder.Location = location2;
			}
			base.ActionPanel.SetDropDownActive(active: true);
			try
			{
				_dropDownHolder.ShowDropDown(_button);
			}
			finally
			{
				_button.ResetMouseStates();
				base.ActionPanel.SetDropDownActive(active: false);
			}
		}

		void IWindowsFormsEditorService.CloseDropDown()
		{
			CloseDropDown();
		}

		void IWindowsFormsEditorService.DropDownControl(Control control)
		{
			ShowDropDown(control, base.ActionPanel.BorderColor);
		}

		DialogResult IWindowsFormsEditorService.ShowDialog(Form dialog)
		{
			return ((IUIService)base.ServiceProvider.GetService(typeof(IUIService)))?.ShowDialog(dialog) ?? dialog.ShowDialog();
		}

		object IServiceProvider.GetService(Type serviceType)
		{
			if (serviceType == typeof(IWindowsFormsEditorService))
			{
				return this;
			}
			return base.ServiceProvider.GetService(serviceType);
		}
	}

	private class TextLine : Line
	{
		private Label _label;

		private DesignerActionTextItem _textItem;

		public sealed override string FocusId => string.Empty;

		public TextLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
			actionPanel.FontChanged += OnParentControlFontChanged;
		}

		protected override void AddControls(List<Control> controls)
		{
			_label = new Label();
			_label.RightToLeft = base.ActionPanel.RightToLeft;
			_label.BackColor = Color.Transparent;
			_label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			_label.UseMnemonic = false;
			controls.Add(_label);
		}

		public sealed override void Focus()
		{
		}

		public override Size LayoutControls(int top, int width, bool measureOnly)
		{
			Size preferredSize = _label.GetPreferredSize(new Size(int.MaxValue, int.MaxValue));
			if (!measureOnly)
			{
				if (base.ActionPanel.RightToLeft == RightToLeft.Yes)
				{
					_label.Location = new Point(width - 5, top + 3);
				}
				else
				{
					_label.Location = new Point(5, top + 3);
				}
				_label.Size = preferredSize;
			}
			return preferredSize + new Size(9, 7);
		}

		private void OnParentControlFontChanged(object sender, EventArgs e)
		{
			if (_label.Font != null)
			{
				_label.Font = GetFont();
			}
		}

		protected virtual Font GetFont()
		{
			return base.ActionPanel.Font;
		}

		internal override void UpdateActionItem(DesignerActionList actionList, DesignerActionItem actionItem, ToolTip toolTip, ref int currentTabIndex)
		{
			_textItem = (DesignerActionTextItem)actionItem;
			_label.Text = StripAmpersands(_textItem.DisplayName);
			_label.Font = GetFont();
			_label.TabIndex = currentTabIndex++;
			toolTip.SetToolTip(_label, _textItem.Description);
		}
	}

	private sealed class HeaderLine : TextLine
	{
		public HeaderLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: base(serviceProvider, actionPanel)
		{
		}

		protected override Font GetFont()
		{
			return new Font(base.ActionPanel.Font, FontStyle.Bold);
		}
	}

	private sealed class SeparatorLine : Line
	{
		private bool _isSubSeparator;

		public sealed override string FocusId => string.Empty;

		public SeparatorLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel)
			: this(serviceProvider, actionPanel, isSubSeparator: false)
		{
		}

		public SeparatorLine(IServiceProvider serviceProvider, DesignerActionPanel actionPanel, bool isSubSeparator)
			: base(serviceProvider, actionPanel)
		{
			_isSubSeparator = isSubSeparator;
		}

		protected override void AddControls(List<Control> controls)
		{
		}

		public sealed override void Focus()
		{
		}

		public override Size LayoutControls(int top, int width, bool measureOnly)
		{
			return new Size(150, 1);
		}

		public override void PaintLine(Graphics g, int lineWidth, int lineHeight)
		{
			using Pen pen = new Pen(base.ActionPanel.SeparatorColor);
			g.DrawLine(pen, 3, 0, lineWidth - 4, 0);
		}

		internal override void UpdateActionItem(DesignerActionList actionList, DesignerActionItem actionItem, ToolTip toolTip, ref int currentTabIndex)
		{
		}
	}

	public const string ExternDllGdi32 = "gdi32.dll";

	public const string ExternDllUser32 = "user32.dll";

	private const int EditInputWidth = 150;

	private const int ListBoxMaximumHeight = 200;

	private const int MinimumWidth = 150;

	private const int BottomPadding = 2;

	private const int TopPadding = 2;

	private const int LineLeftMargin = 5;

	private const int LineRightMargin = 4;

	private const int LineVerticalPadding = 7;

	private const int TextBoxTopPadding = 4;

	private const int SeparatorHorizontalPadding = 3;

	private const int TextBoxLineCenterMargin = 5;

	private const int TextBoxLineInnerPadding = 1;

	private const int EditorLineSwatchPadding = 1;

	private const int EditorLineButtonPadding = 1;

	private const int PanelHeaderVerticalPadding = 3;

	private const int PanelHeaderHorizontalPadding = 5;

	private const int TextBoxHeightFixup = 2;

	private static readonly object EventFormActivated = new object();

	private static readonly object EventFormDeactivate = new object();

	private CommandID[] _filteredCommandIDs;

	private ToolTip _toolTip;

	private List<Line> _lines;

	private List<int> _lineYPositions;

	private List<int> _lineHeights;

	private Color _gradientLightColor = SystemColors.Control;

	private Color _gradientDarkColor = SystemColors.Control;

	private Color _titleBarColor = SystemColors.ActiveCaption;

	private Color _titleBarUnselectedColor = SystemColors.InactiveCaption;

	private Color _titleBarTextColor = SystemColors.ActiveCaptionText;

	private Color _separatorColor = SystemColors.ControlDark;

	private Color _borderColor = SystemColors.ActiveBorder;

	private Color _linkColor = SystemColors.HotTrack;

	private Color _activeLinkColor = SystemColors.HotTrack;

	private IServiceProvider _serviceProvider;

	private bool _inMethodInvoke;

	private bool _updatingTasks;

	private bool _dropDownActive;

	public Color ActiveLinkColor => _activeLinkColor;

	public Color BorderColor => _borderColor;

	private bool DropDownActive => _dropDownActive;

	public CommandID[] FilteredCommandIDs
	{
		get
		{
			if (_filteredCommandIDs == null)
			{
				_filteredCommandIDs = new CommandID[33]
				{
					StandardCommands.Copy,
					StandardCommands.Cut,
					StandardCommands.Delete,
					StandardCommands.F1Help,
					StandardCommands.Paste,
					StandardCommands.Redo,
					StandardCommands.SelectAll,
					StandardCommands.Undo,
					MenuCommands.KeyCancel,
					MenuCommands.KeyReverseCancel,
					MenuCommands.KeyDefaultAction,
					MenuCommands.KeyEnd,
					MenuCommands.KeyHome,
					MenuCommands.KeyMoveDown,
					MenuCommands.KeyMoveLeft,
					MenuCommands.KeyMoveRight,
					MenuCommands.KeyMoveUp,
					MenuCommands.KeyNudgeDown,
					MenuCommands.KeyNudgeHeightDecrease,
					MenuCommands.KeyNudgeHeightIncrease,
					MenuCommands.KeyNudgeLeft,
					MenuCommands.KeyNudgeRight,
					MenuCommands.KeyNudgeUp,
					MenuCommands.KeyNudgeWidthDecrease,
					MenuCommands.KeyNudgeWidthIncrease,
					MenuCommands.KeySizeHeightDecrease,
					MenuCommands.KeySizeHeightIncrease,
					MenuCommands.KeySizeWidthDecrease,
					MenuCommands.KeySizeWidthIncrease,
					MenuCommands.KeySelectNext,
					MenuCommands.KeySelectPrevious,
					MenuCommands.KeyShiftEnd,
					MenuCommands.KeyShiftHome
				};
			}
			return _filteredCommandIDs;
		}
	}

	private Line FocusedLine
	{
		get
		{
			Control control = base.ActiveControl;
			if (control != null)
			{
				return control.Tag as Line;
			}
			return null;
		}
	}

	public Color GradientDarkColor => _gradientDarkColor;

	public Color GradientLightColor => _gradientLightColor;

	public bool InMethodInvoke
	{
		get
		{
			return _inMethodInvoke;
		}
		internal set
		{
			_inMethodInvoke = value;
			if (base.Disposing)
			{
				return;
			}
			if (base.TopLevelControl is IActionPanelHost)
			{
				if (value)
				{
					((IActionPanelHost)base.TopLevelControl).OnBeginActionPanelAction();
				}
				else
				{
					((IActionPanelHost)base.TopLevelControl).OnEndActionPanelAction();
				}
			}
			else
			{
				_ = base.TopLevelControl;
			}
		}
	}

	public Color LinkColor => _linkColor;

	public Color SeparatorColor => _separatorColor;

	private IServiceProvider ServiceProvider => _serviceProvider;

	public Color TitleBarColor => _titleBarColor;

	public Color TitleBarTextColor => _titleBarTextColor;

	public Color TitleBarUnselectedColor => _titleBarUnselectedColor;

	private event EventHandler FormActivated
	{
		add
		{
			base.Events.AddHandler(EventFormActivated, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventFormActivated, value);
		}
	}

	private event EventHandler FormDeactivate
	{
		add
		{
			base.Events.AddHandler(EventFormDeactivate, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventFormDeactivate, value);
		}
	}

	public DesignerActionPanel(IServiceProvider serviceProvider)
	{
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.Opaque, value: true);
		SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
		SetStyle(ControlStyles.ResizeRedraw, value: true);
		SetStyle(ControlStyles.UserPaint, value: true);
		_serviceProvider = serviceProvider;
		_lines = new List<Line>();
		_lineHeights = new List<int>();
		_lineYPositions = new List<int>();
		_toolTip = new ToolTip();
		IUIService iUIService = (IUIService)ServiceProvider.GetService(typeof(IUIService));
		if (iUIService != null)
		{
			Font = (Font)iUIService.Styles["DialogFont"];
			if (iUIService.Styles["VsColorPanelGradientDark"] is Color)
			{
				_gradientDarkColor = (Color)iUIService.Styles["VsColorPanelGradientDark"];
			}
			if (iUIService.Styles["VsColorPanelGradientLight"] is Color)
			{
				_gradientLightColor = (Color)iUIService.Styles["VsColorPanelGradientLight"];
			}
			if (iUIService.Styles["VsColorPanelHyperLink"] is Color)
			{
				_linkColor = (Color)iUIService.Styles["VsColorPanelHyperLink"];
			}
			if (iUIService.Styles["VsColorPanelHyperLinkPressed"] is Color)
			{
				_activeLinkColor = (Color)iUIService.Styles["VsColorPanelHyperLinkPressed"];
			}
			if (iUIService.Styles["VsColorPanelTitleBar"] is Color)
			{
				_titleBarColor = (Color)iUIService.Styles["VsColorPanelTitleBar"];
			}
			if (iUIService.Styles["VsColorPanelTitleBarUnselected"] is Color)
			{
				_titleBarUnselectedColor = (Color)iUIService.Styles["VsColorPanelTitleBarUnselected"];
			}
			if (iUIService.Styles["VsColorPanelTitleBarText"] is Color)
			{
				_titleBarTextColor = (Color)iUIService.Styles["VsColorPanelTitleBarText"];
			}
			if (iUIService.Styles["VsColorPanelBorder"] is Color)
			{
				_borderColor = (Color)iUIService.Styles["VsColorPanelBorder"];
			}
			if (iUIService.Styles["VsColorPanelSeparator"] is Color)
			{
				_separatorColor = (Color)iUIService.Styles["VsColorPanelSeparator"];
			}
		}
		MinimumSize = new Size(150, 0);
		bool isRightToLeft = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
		RightToLeft = (isRightToLeft ? RightToLeft.Yes : RightToLeft.No);
	}

	private void AddToCategories(LineInfo lineInfo, ListDictionary categories)
	{
		string text = lineInfo.Item.Category;
		if (text == null)
		{
			text = string.Empty;
		}
		ListDictionary listDictionary = (ListDictionary)categories[text];
		if (listDictionary == null)
		{
			listDictionary = new ListDictionary();
			categories.Add(text, listDictionary);
		}
		List<LineInfo> list = (List<LineInfo>)listDictionary[lineInfo.List];
		if (list == null)
		{
			list = new List<LineInfo>();
			listDictionary.Add(lineInfo.List, list);
		}
		list.Add(lineInfo);
	}

	public static Point ComputePreferredDesktopLocation(Rectangle rectangleAnchor, Size sizePanel, out DockStyle edgeToDock)
	{
		Rectangle workingArea = Screen.FromPoint(rectangleAnchor.Location).WorkingArea;
		bool flag = true;
		bool flag2 = false;
		if (rectangleAnchor.Right + sizePanel.Width > workingArea.Right)
		{
			flag = false;
			if (rectangleAnchor.Left - sizePanel.Width < workingArea.Left)
			{
				flag2 = true;
			}
		}
		bool flag3 = (flag ? true : false);
		bool flag4 = false;
		if (flag3)
		{
			if (rectangleAnchor.Bottom + sizePanel.Height > workingArea.Bottom)
			{
				flag3 = false;
				if (rectangleAnchor.Top - sizePanel.Height < workingArea.Top)
				{
					flag4 = true;
				}
			}
		}
		else if (rectangleAnchor.Top - sizePanel.Height < workingArea.Top)
		{
			flag3 = true;
			if (rectangleAnchor.Bottom + sizePanel.Height > workingArea.Bottom)
			{
				flag4 = true;
			}
		}
		if (flag4)
		{
			flag2 = false;
		}
		int num = 0;
		int num2 = 0;
		edgeToDock = DockStyle.None;
		if (flag2 && flag3)
		{
			num = workingArea.Left;
			num2 = rectangleAnchor.Bottom;
			edgeToDock = DockStyle.Bottom;
		}
		else if (flag2 && !flag3)
		{
			num = workingArea.Left;
			num2 = rectangleAnchor.Top - sizePanel.Height;
			edgeToDock = DockStyle.Top;
		}
		else if (flag && flag4)
		{
			num = rectangleAnchor.Right;
			num2 = workingArea.Top;
			edgeToDock = DockStyle.Right;
		}
		else if (flag && flag3)
		{
			num = rectangleAnchor.Right;
			num2 = rectangleAnchor.Top;
			edgeToDock = DockStyle.Right;
		}
		else if (flag && !flag3)
		{
			num = rectangleAnchor.Right;
			num2 = rectangleAnchor.Bottom - sizePanel.Height;
			edgeToDock = DockStyle.Right;
		}
		else if (!flag && flag4)
		{
			num = rectangleAnchor.Left - sizePanel.Width;
			num2 = workingArea.Top;
			edgeToDock = DockStyle.Left;
		}
		else if (!flag && flag3)
		{
			num = rectangleAnchor.Left - sizePanel.Width;
			num2 = rectangleAnchor.Top;
			edgeToDock = DockStyle.Left;
		}
		else if (!flag && !flag3)
		{
			num = rectangleAnchor.Right - sizePanel.Width;
			num2 = rectangleAnchor.Top - sizePanel.Height;
			edgeToDock = DockStyle.Top;
		}
		return new Point(num, num2);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_toolTip.Dispose();
		}
		base.Dispose(disposing);
	}

	private Size DoLayout(Size proposedSize, bool measureOnly)
	{
		if (base.Disposing || base.IsDisposed)
		{
			return Size.Empty;
		}
		int val = 150;
		int num = 0;
		SuspendLayout();
		try
		{
			_lineYPositions.Clear();
			_lineHeights.Clear();
			for (int i = 0; i < _lines.Count; i++)
			{
				Line line = _lines[i];
				_lineYPositions.Add(num);
				Size size = line.LayoutControls(num, proposedSize.Width, measureOnly);
				val = Math.Max(val, size.Width);
				_lineHeights.Add(size.Height);
				num += size.Height;
			}
		}
		finally
		{
			ResumeLayout(!measureOnly);
		}
		return new Size(val, num + 2);
	}

	public override Size GetPreferredSize(Size proposedSize)
	{
		if (proposedSize.IsEmpty)
		{
			return proposedSize;
		}
		return DoLayout(proposedSize, measureOnly: true);
	}

	private static bool IsReadOnlyProperty(PropertyDescriptor pd)
	{
		if (pd.IsReadOnly)
		{
			return true;
		}
		return pd.ComponentType.GetProperty(pd.Name).GetSetMethod() == null;
	}

	private static bool IsCriticalException(Exception ex)
	{
		if (!(ex is StackOverflowException) && !(ex is OutOfMemoryException))
		{
			return ex is ThreadAbortException;
		}
		return true;
	}

	protected override void OnFontChanged(EventArgs e)
	{
		base.OnFontChanged(e);
		UpdateEditXPos();
	}

	private void OnFormActivated(object sender, EventArgs e)
	{
		((EventHandler)base.Events[EventFormActivated])?.Invoke(sender, e);
	}

	private void OnFormClosing(object sender, CancelEventArgs e)
	{
		if (!e.Cancel && base.TopLevelControl != null)
		{
			Form form = (Form)base.TopLevelControl;
			if (form != null)
			{
				form.Activated -= OnFormActivated;
				form.Deactivate -= OnFormDeactivate;
				form.Closing -= OnFormClosing;
			}
		}
	}

	private void OnFormDeactivate(object sender, EventArgs e)
	{
		((EventHandler)base.Events[EventFormDeactivate])?.Invoke(sender, e);
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		if (base.TopLevelControl is Form form)
		{
			form.Activated += OnFormActivated;
			form.Deactivate += OnFormDeactivate;
			form.Closing += OnFormClosing;
		}
	}

	protected override void OnLayout(LayoutEventArgs levent)
	{
		if (!_updatingTasks)
		{
			DoLayout(base.Size, measureOnly: false);
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		if (_updatingTasks)
		{
			return;
		}
		Rectangle bounds = base.Bounds;
		if (RightToLeft == RightToLeft.Yes)
		{
			using LinearGradientBrush brush = new LinearGradientBrush(bounds, GradientDarkColor, GradientLightColor, LinearGradientMode.Horizontal);
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
		}
		else
		{
			using LinearGradientBrush brush2 = new LinearGradientBrush(bounds, GradientLightColor, GradientDarkColor, LinearGradientMode.Horizontal);
			e.Graphics.FillRectangle(brush2, base.ClientRectangle);
		}
		using (Pen pen = new Pen(BorderColor))
		{
			e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
		}
		Rectangle clipRectangle = e.ClipRectangle;
		int i;
		for (i = 0; i < _lineYPositions.Count - 1 && _lineYPositions[i + 1] <= clipRectangle.Top; i++)
		{
		}
		Graphics graphics = e.Graphics;
		for (int j = i; j < _lineYPositions.Count; j++)
		{
			Line line = _lines[j];
			int num = _lineYPositions[j];
			int num2 = _lineHeights[j];
			int lineWidth = base.Width;
			graphics.SetClip(new Rectangle(0, num, lineWidth, num2));
			graphics.TranslateTransform(0f, num);
			line.PaintLine(graphics, lineWidth, num2);
			graphics.ResetTransform();
			if (num + num2 > clipRectangle.Bottom)
			{
				break;
			}
		}
	}

	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);
		PerformLayout();
	}

	protected override bool ProcessDialogKey(Keys keyData)
	{
		Line focusedLine = FocusedLine;
		if (focusedLine != null && focusedLine.ProcessDialogKey(keyData))
		{
			return true;
		}
		return base.ProcessDialogKey(keyData);
	}

	protected override bool ProcessTabKey(bool forward)
	{
		return SelectNextControl(base.ActiveControl, forward, tabStopOnly: true, nested: true, wrap: true);
	}

	private void ProcessLists(DesignerActionListCollection lists, ListDictionary categories)
	{
		if (lists == null)
		{
			return;
		}
		foreach (DesignerActionList list in lists)
		{
			if (list == null)
			{
				continue;
			}
			IEnumerable sortedActionItems = list.GetSortedActionItems();
			if (sortedActionItems == null)
			{
				continue;
			}
			foreach (DesignerActionItem item in sortedActionItems)
			{
				if (item == null)
				{
					continue;
				}
				LineInfo lineInfo = ProcessTaskItem(list, item);
				if (lineInfo == null)
				{
					continue;
				}
				AddToCategories(lineInfo, categories);
				IComponent component = null;
				if (item is DesignerActionPropertyItem designerActionPropertyItem)
				{
					component = designerActionPropertyItem.RelatedComponent;
				}
				else if (item is DesignerActionMethodItem designerActionMethodItem)
				{
					component = designerActionMethodItem.RelatedComponent;
				}
				if (component == null)
				{
					continue;
				}
				IEnumerable<LineInfo> enumerable = ProcessRelatedTaskItems(component);
				if (enumerable == null)
				{
					continue;
				}
				foreach (LineInfo item2 in enumerable)
				{
					AddToCategories(item2, categories);
				}
			}
		}
	}

	private IEnumerable<LineInfo> ProcessRelatedTaskItems(IComponent relatedComponent)
	{
		DesignerActionListCollection designerActionListCollection = null;
		DesignerActionService designerActionService = (DesignerActionService)ServiceProvider.GetService(typeof(DesignerActionService));
		if (designerActionService != null)
		{
			designerActionListCollection = designerActionService.GetComponentActions(relatedComponent);
		}
		else
		{
			IServiceProvider serviceProvider = relatedComponent.Site;
			if (serviceProvider == null)
			{
				serviceProvider = ServiceProvider;
			}
			IDesignerHost designerHost = (IDesignerHost)serviceProvider.GetService(typeof(IDesignerHost));
			if (designerHost != null && designerHost.GetDesigner(relatedComponent) is ComponentDesigner componentDesigner)
			{
				designerActionListCollection = componentDesigner.ActionLists;
			}
		}
		List<LineInfo> list = new List<LineInfo>();
		if (designerActionListCollection != null)
		{
			foreach (DesignerActionList item in designerActionListCollection)
			{
				if (item == null)
				{
					continue;
				}
				item.GetType();
				IEnumerable sortedActionItems = item.GetSortedActionItems();
				if (sortedActionItems == null)
				{
					continue;
				}
				foreach (DesignerActionItem item2 in sortedActionItems)
				{
					if (item2 != null && item2.AllowAssociate)
					{
						LineInfo lineInfo = ProcessTaskItem(item, item2);
						if (lineInfo != null)
						{
							list.Add(lineInfo);
						}
					}
				}
			}
		}
		return list;
	}

	private LineInfo ProcessTaskItem(DesignerActionList list, DesignerActionItem item)
	{
		Line line = null;
		if (item is DesignerActionMethodItem)
		{
			line = new MethodLine(_serviceProvider, this);
		}
		else if (item is DesignerActionPropertyItem)
		{
			DesignerActionPropertyItem designerActionPropertyItem = (DesignerActionPropertyItem)item;
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(list)[designerActionPropertyItem.MemberName];
			if (propertyDescriptor == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SR.GetString(SR.Ids.DesignerActionPanelCouldNotFindProperty, CultureInfo.CurrentUICulture), new object[2]
				{
					designerActionPropertyItem.MemberName,
					list.GetType().FullName
				}));
			}
			TypeDescriptorContext context = new TypeDescriptorContext(_serviceProvider, propertyDescriptor, list);
			UITypeEditor uITypeEditor = (UITypeEditor)propertyDescriptor.GetEditor(typeof(UITypeEditor));
			bool standardValuesSupported = propertyDescriptor.Converter.GetStandardValuesSupported(context);
			line = ((uITypeEditor != null) ? new EditorPropertyLine(_serviceProvider, this) : ((propertyDescriptor.PropertyType == typeof(bool)) ? ((!IsReadOnlyProperty(propertyDescriptor)) ? ((PropertyLine)new CheckBoxPropertyLine(_serviceProvider, this)) : ((PropertyLine)new TextBoxPropertyLine(_serviceProvider, this))) : ((!standardValuesSupported) ? new TextBoxPropertyLine(_serviceProvider, this) : new EditorPropertyLine(_serviceProvider, this))));
		}
		else
		{
			if (!(item is DesignerActionTextItem))
			{
				return null;
			}
			line = ((!(item is DesignerActionHeaderItem)) ? new TextLine(_serviceProvider, this) : new HeaderLine(_serviceProvider, this));
		}
		return new LineInfo(list, item, line);
	}

	private void SetDropDownActive(bool active)
	{
		_dropDownActive = active;
	}

	private void ShowError(string errorMessage)
	{
		IUIService iUIService = (IUIService)ServiceProvider.GetService(typeof(IUIService));
		if (iUIService != null)
		{
			iUIService.ShowError(errorMessage);
			return;
		}
		MessageBoxOptions options = (MessageBoxOptions)0;
		if (SR.GetString(SR.Ids.RTL, CultureInfo.CurrentUICulture) != "RTL_False")
		{
			options = MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading;
		}
		MessageBox.Show(this, errorMessage, SR.GetString(SR.Ids.UIServiceHelperErrorCaption, CultureInfo.CurrentUICulture), MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, options);
	}

	private static string StripAmpersands(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '&')
			{
				i++;
				if (i == s.Length)
				{
					stringBuilder.Append('&');
					break;
				}
			}
			stringBuilder.Append(s[i]);
		}
		return stringBuilder.ToString();
	}

	private void UpdateEditXPos()
	{
		int num = 0;
		for (int i = 0; i < _lines.Count; i++)
		{
			if (_lines[i] is TextBoxPropertyLine textBoxPropertyLine)
			{
				num = Math.Max(num, textBoxPropertyLine.GetEditRegionXPos());
			}
		}
		for (int j = 0; j < _lines.Count; j++)
		{
			if (_lines[j] is TextBoxPropertyLine textBoxPropertyLine2)
			{
				textBoxPropertyLine2.SetEditRegionXPos(num);
			}
		}
	}

	public void UpdateTasks(DesignerActionListCollection actionLists, DesignerActionListCollection serviceActionLists, string title, string subtitle)
	{
		_updatingTasks = true;
		SuspendLayout();
		try
		{
			base.AccessibleName = title;
			base.AccessibleDescription = subtitle;
			string text = string.Empty;
			Line focusedLine = FocusedLine;
			ListDictionary listDictionary = new ListDictionary();
			ProcessLists(actionLists, listDictionary);
			ProcessLists(serviceActionLists, listDictionary);
			List<LineInfo> list = new List<LineInfo>();
			list.Add(new LineInfo(null, new DesignerActionPanelHeaderItem(title, subtitle), new PanelHeaderLine(_serviceProvider, this)));
			int num = 0;
			foreach (ListDictionary value in listDictionary.Values)
			{
				int num2 = 0;
				foreach (List<LineInfo> value2 in value.Values)
				{
					for (int i = 0; i < value2.Count; i++)
					{
						list.Add(value2[i]);
					}
					num2++;
					if (num2 < value.Count)
					{
						list.Add(new LineInfo(null, null, new SeparatorLine(_serviceProvider, this, isSubSeparator: true)));
					}
				}
				num++;
				if (num < listDictionary.Count)
				{
					list.Add(new LineInfo(null, null, new SeparatorLine(_serviceProvider, this)));
				}
			}
			int currentTabIndex = 0;
			for (int j = 0; j < list.Count; j++)
			{
				LineInfo lineInfo = list[j];
				Line line = lineInfo.Line;
				bool flag = false;
				if (j < _lines.Count)
				{
					Line line2 = _lines[j];
					if (line2.GetType() == line.GetType())
					{
						line2.UpdateActionItem(lineInfo.List, lineInfo.Item, _toolTip, ref currentTabIndex);
						flag = true;
					}
					else
					{
						line2.RemoveControls(base.Controls);
						_lines.RemoveAt(j);
						if (focusedLine == line2)
						{
							text = focusedLine.FocusId;
						}
					}
				}
				if (!flag)
				{
					List<Control> controls = line.GetControls();
					Control[] array = new Control[controls.Count];
					controls.CopyTo(array);
					base.Controls.AddRange(array);
					line.UpdateActionItem(lineInfo.List, lineInfo.Item, _toolTip, ref currentTabIndex);
					_lines.Insert(j, line);
				}
			}
			for (int num3 = _lines.Count - 1; num3 >= list.Count; num3--)
			{
				Line line3 = _lines[num3];
				line3.RemoveControls(base.Controls);
				_lines.RemoveAt(num3);
			}
			if (!string.IsNullOrEmpty(text))
			{
				foreach (Line line4 in _lines)
				{
					if (string.Equals(line4.FocusId, text, StringComparison.Ordinal))
					{
						line4.Focus();
					}
				}
			}
		}
		finally
		{
			UpdateEditXPos();
			_updatingTasks = false;
			ResumeLayout(performLayout: true);
		}
		Invalidate();
	}
}
