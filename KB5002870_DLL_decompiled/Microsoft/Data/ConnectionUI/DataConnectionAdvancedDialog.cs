using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.ComponentModel.Com2Interop;

namespace Microsoft.Data.ConnectionUI;

internal class DataConnectionAdvancedDialog : Form
{
	internal class SpecializedPropertyGrid : PropertyGrid
	{
		private ContextMenuStrip _contextMenu;

		public SpecializedPropertyGrid()
		{
			_contextMenu = new ContextMenuStrip();
			_contextMenu.Items.AddRange(new ToolStripItem[6]
			{
				new ToolStripMenuItem(),
				new ToolStripSeparator(),
				new ToolStripMenuItem(),
				new ToolStripMenuItem(),
				new ToolStripSeparator(),
				new ToolStripMenuItem()
			});
			_contextMenu.Items[0].Text = SR.GetString("DataConnectionAdvancedDialog_Reset");
			_contextMenu.Items[0].Click += ResetProperty;
			_contextMenu.Items[2].Text = SR.GetString("DataConnectionAdvancedDialog_Add");
			_contextMenu.Items[2].Click += AddProperty;
			_contextMenu.Items[3].Text = SR.GetString("DataConnectionAdvancedDialog_Remove");
			_contextMenu.Items[3].Click += RemoveProperty;
			_contextMenu.Items[5].Text = SR.GetString("DataConnectionAdvancedDialog_Description");
			_contextMenu.Items[5].Click += ToggleDescription;
			(_contextMenu.Items[5] as ToolStripMenuItem).Checked = HelpVisible;
			_contextMenu.Opened += SetupContextMenu;
			ContextMenuStrip = _contextMenu;
			base.DrawFlatToolbar = true;
			base.Size = new Size(270, 250);
			MinimumSize = base.Size;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			ProfessionalColorTable professionalColorTable = ((base.ParentForm != null && base.ParentForm.Site != null) ? (base.ParentForm.Site.GetService(typeof(ProfessionalColorTable)) as ProfessionalColorTable) : null);
			if (professionalColorTable != null)
			{
				base.ToolStripRenderer = new ToolStripProfessionalRenderer(professionalColorTable);
			}
			base.OnHandleCreated(e);
		}

		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			base.LargeButtons = (double)Font.SizeInPoints >= 15.0;
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 7)
			{
				Focus();
				((IComPropertyBrowser)this).HandleF4();
			}
			base.WndProc(ref m);
		}

		private void SetupContextMenu(object sender, EventArgs e)
		{
			_contextMenu.Items[0].Enabled = base.SelectedGridItem.GridItemType == GridItemType.Property;
			if (_contextMenu.Items[0].Enabled && base.SelectedGridItem.PropertyDescriptor != null)
			{
				object component = base.SelectedObject;
				if (base.SelectedObject is ICustomTypeDescriptor)
				{
					component = (base.SelectedObject as ICustomTypeDescriptor).GetPropertyOwner(base.SelectedGridItem.PropertyDescriptor);
				}
				ToolStripItem toolStripItem = _contextMenu.Items[0];
				bool enabled = (_contextMenu.Items[3].Enabled = base.SelectedGridItem.PropertyDescriptor.CanResetValue(component));
				toolStripItem.Enabled = enabled;
			}
			ToolStripItem toolStripItem2 = _contextMenu.Items[2];
			bool visible = (_contextMenu.Items[3].Visible = ((IDataConnectionProperties)/*isinst with value type is only supported in some contexts*/).IsExtensible);
			toolStripItem2.Visible = visible;
			if (_contextMenu.Items[3].Visible)
			{
				_contextMenu.Items[3].Enabled = base.SelectedGridItem.GridItemType == GridItemType.Property;
				if (_contextMenu.Items[3].Enabled && base.SelectedGridItem.PropertyDescriptor != null)
				{
					_contextMenu.Items[3].Enabled = !base.SelectedGridItem.PropertyDescriptor.IsReadOnly;
				}
			}
			_contextMenu.Items[1].Visible = _contextMenu.Items[2].Visible || _contextMenu.Items[3].Visible;
		}

		private void ResetProperty(object sender, EventArgs e)
		{
			object value = base.SelectedGridItem.Value;
			object component = base.SelectedObject;
			if (base.SelectedObject is ICustomTypeDescriptor)
			{
				component = (base.SelectedObject as ICustomTypeDescriptor).GetPropertyOwner(base.SelectedGridItem.PropertyDescriptor);
			}
			base.SelectedGridItem.PropertyDescriptor.ResetValue(component);
			Refresh();
			OnPropertyValueChanged(new PropertyValueChangedEventArgs(base.SelectedGridItem, value));
		}

		private void AddProperty(object sender, EventArgs e)
		{
			DataConnectionDialog dataConnectionDialog = base.ParentForm as DataConnectionDialog;
			if (dataConnectionDialog == null)
			{
				dataConnectionDialog = (base.ParentForm as DataConnectionAdvancedDialog)._mainDialog;
			}
			AddPropertyDialog addPropertyDialog = new AddPropertyDialog(dataConnectionDialog);
			try
			{
				if (base.ParentForm.Container != null)
				{
					base.ParentForm.Container.Add(addPropertyDialog);
				}
				DialogResult dialogResult = addPropertyDialog.ShowDialog(base.ParentForm);
				if (dialogResult == DialogResult.OK)
				{
					object selectedObject = base.SelectedObject;
					((IDataConnectionProperties)((selectedObject is IDataConnectionProperties) ? selectedObject : null)).Add(addPropertyDialog.PropertyName);
					Refresh();
					GridItem selectedGridItem = base.SelectedGridItem;
					while (selectedGridItem.Parent != null)
					{
						selectedGridItem = selectedGridItem.Parent;
					}
					GridItem gridItem = LocateGridItem(selectedGridItem, addPropertyDialog.PropertyName);
					if (gridItem != null)
					{
						base.SelectedGridItem = gridItem;
					}
				}
			}
			finally
			{
				if (base.ParentForm.Container != null)
				{
					base.ParentForm.Container.Remove(addPropertyDialog);
				}
				addPropertyDialog.Dispose();
			}
		}

		private void RemoveProperty(object sender, EventArgs e)
		{
			object selectedObject = base.SelectedObject;
			((IDataConnectionProperties)((selectedObject is IDataConnectionProperties) ? selectedObject : null)).Remove(base.SelectedGridItem.Label);
			Refresh();
			OnPropertyValueChanged(new PropertyValueChangedEventArgs(null, null));
		}

		private void ToggleDescription(object sender, EventArgs e)
		{
			HelpVisible = !HelpVisible;
			(_contextMenu.Items[5] as ToolStripMenuItem).Checked = !(_contextMenu.Items[5] as ToolStripMenuItem).Checked;
		}

		private GridItem LocateGridItem(GridItem currentItem, string propertyName)
		{
			if (currentItem.GridItemType == GridItemType.Property && currentItem.Label.Equals(propertyName, StringComparison.CurrentCulture))
			{
				return currentItem;
			}
			GridItem gridItem = null;
			foreach (GridItem gridItem2 in currentItem.GridItems)
			{
				gridItem = LocateGridItem(gridItem2, propertyName);
				if (gridItem != null)
				{
					break;
				}
			}
			return gridItem;
		}
	}

	private string _savedConnectionString;

	private DataConnectionDialog _mainDialog;

	private IContainer components;

	private TextBox textBox;

	private TableLayoutPanel buttonsTableLayoutPanel;

	private Button okButton;

	private Button cancelButton;

	private SpecializedPropertyGrid propertyGrid;

	public DataConnectionAdvancedDialog()
	{
		InitializeComponent();
		if (components == null)
		{
			components = new Container();
		}
		components.Add(new UserPreferenceChangedHandler(this));
	}

	public DataConnectionAdvancedDialog(IDataConnectionProperties connectionProperties, DataConnectionDialog mainDialog)
		: this()
	{
		_savedConnectionString = connectionProperties.ToFullString();
		propertyGrid.SelectedObject = connectionProperties;
		_mainDialog = mainDialog;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ConfigureTextBox();
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		propertyGrid.Focus();
	}

	protected override void OnFontChanged(EventArgs e)
	{
		base.OnFontChanged(e);
		textBox.Width = propertyGrid.Width;
	}

	protected override void OnHelpRequested(HelpEventArgs hevent)
	{
		Control control = this;
		ContainerControl containerControl = null;
		while (control is ContainerControl containerControl2 && containerControl2 != propertyGrid && containerControl2.ActiveControl != null)
		{
			control = containerControl2.ActiveControl;
		}
		DataConnectionDialogContext context = DataConnectionDialogContext.Advanced;
		if (control == propertyGrid)
		{
			context = DataConnectionDialogContext.AdvancedPropertyGrid;
		}
		if (control == textBox)
		{
			context = DataConnectionDialogContext.AdvancedTextBox;
		}
		if (control == okButton)
		{
			context = DataConnectionDialogContext.AdvancedOkButton;
		}
		if (control == cancelButton)
		{
			context = DataConnectionDialogContext.AdvancedCancelButton;
		}
		ContextHelpEventArgs e = new ContextHelpEventArgs(context, hevent.MousePos);
		_mainDialog.OnContextHelpRequested(e);
		hevent.Handled = e.Handled;
		if (!e.Handled)
		{
			base.OnHelpRequested(hevent);
		}
	}

	protected override void WndProc(ref Message m)
	{
		if (_mainDialog.TranslateHelpButton && HelpUtils.IsContextHelpMessage(ref m))
		{
			HelpUtils.TranslateContextHelpMessage(this, ref m);
		}
		base.WndProc(ref m);
	}

	private void SetTextBox(object s, PropertyValueChangedEventArgs e)
	{
		ConfigureTextBox();
	}

	private void ConfigureTextBox()
	{
		if (propertyGrid.SelectedObject is IDataConnectionProperties)
		{
			try
			{
				TextBox obj = textBox;
				object selectedObject = propertyGrid.SelectedObject;
				obj.Text = ((IDataConnectionProperties)((selectedObject is IDataConnectionProperties) ? selectedObject : null)).ToDisplayString();
				return;
			}
			catch
			{
				textBox.Text = null;
				return;
			}
		}
		textBox.Text = null;
	}

	private void RevertProperties(object sender, EventArgs e)
	{
		try
		{
			object selectedObject = propertyGrid.SelectedObject;
			((IDataConnectionProperties)((selectedObject is IDataConnectionProperties) ? selectedObject : null)).Parse(_savedConnectionString);
		}
		catch
		{
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.DataConnectionAdvancedDialog));
		this.propertyGrid = new Microsoft.Data.ConnectionUI.DataConnectionAdvancedDialog.SpecializedPropertyGrid();
		this.textBox = new System.Windows.Forms.TextBox();
		this.buttonsTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.okButton = new System.Windows.Forms.Button();
		this.cancelButton = new System.Windows.Forms.Button();
		this.buttonsTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.propertyGrid, "propertyGrid");
		this.propertyGrid.CommandsActiveLinkColor = System.Drawing.SystemColors.ActiveCaption;
		this.propertyGrid.CommandsDisabledLinkColor = System.Drawing.SystemColors.ControlDark;
		this.propertyGrid.CommandsLinkColor = System.Drawing.SystemColors.ActiveCaption;
		this.propertyGrid.MinimumSize = new System.Drawing.Size(270, 250);
		this.propertyGrid.Name = "propertyGrid";
		this.propertyGrid.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(SetTextBox);
		resources.ApplyResources(this.textBox, "textBox");
		this.textBox.Name = "textBox";
		this.textBox.ReadOnly = true;
		this.textBox.TabStop = false;
		resources.ApplyResources(this.buttonsTableLayoutPanel, "buttonsTableLayoutPanel");
		this.buttonsTableLayoutPanel.Controls.Add(this.okButton, 0, 0);
		this.buttonsTableLayoutPanel.Controls.Add(this.cancelButton, 1, 0);
		this.buttonsTableLayoutPanel.Name = "buttonsTableLayoutPanel";
		resources.ApplyResources(this.okButton, "okButton");
		this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.okButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.okButton.Name = "okButton";
		resources.ApplyResources(this.cancelButton, "cancelButton");
		this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cancelButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.cancelButton.Name = "cancelButton";
		this.cancelButton.Click += new System.EventHandler(RevertProperties);
		base.AcceptButton = this.okButton;
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.cancelButton;
		base.Controls.Add(this.buttonsTableLayoutPanel);
		base.Controls.Add(this.textBox);
		base.Controls.Add(this.propertyGrid);
		base.HelpButton = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DataConnectionAdvancedDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		this.buttonsTableLayoutPanel.ResumeLayout(false);
		this.buttonsTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
