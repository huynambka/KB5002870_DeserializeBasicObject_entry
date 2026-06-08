using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

internal class DataConnectionSourceDialog : Form
{
	private Label _headerLabel;

	private Dictionary<DataSource, DataProvider> _providerSelections = new Dictionary<DataSource, DataProvider>();

	private DataConnectionDialog _mainDialog;

	private IContainer components;

	private TableLayoutPanel mainTableLayoutPanel;

	private Panel leftPanel;

	private Label dataSourceLabel;

	private ListBox dataSourceListBox;

	private Label dataProviderLabel;

	private ComboBox dataProviderComboBox;

	private GroupBox descriptionGroupBox;

	private Label descriptionLabel;

	private CheckBox saveSelectionCheckBox;

	private TableLayoutPanel buttonsTableLayoutPanel;

	private Button okButton;

	private Button cancelButton;

	public string Title
	{
		get
		{
			return Text;
		}
		set
		{
			Text = value;
		}
	}

	public string HeaderLabel
	{
		get
		{
			if (_headerLabel == null)
			{
				return string.Empty;
			}
			return _headerLabel.Text;
		}
		set
		{
			if ((_headerLabel == null && (value == null || value.Length == 0)) || (_headerLabel != null && value == _headerLabel.Text))
			{
				return;
			}
			if (value != null)
			{
				if (_headerLabel == null)
				{
					_headerLabel = new Label();
					_headerLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
					_headerLabel.FlatStyle = FlatStyle.System;
					_headerLabel.Location = new Point(12, 12);
					_headerLabel.Margin = new Padding(3);
					_headerLabel.Name = "dataSourceLabel";
					_headerLabel.Width = mainTableLayoutPanel.Width;
					_headerLabel.TabIndex = 100;
					base.Controls.Add(_headerLabel);
				}
				_headerLabel.Text = value;
				MinimumSize = Size.Empty;
				_headerLabel.Height = LayoutUtils.GetPreferredLabelHeight(_headerLabel);
				int num = _headerLabel.Bottom + _headerLabel.Margin.Bottom + mainTableLayoutPanel.Margin.Top - mainTableLayoutPanel.Top;
				mainTableLayoutPanel.Anchor &= ~AnchorStyles.Bottom;
				base.Height += num;
				mainTableLayoutPanel.Anchor |= AnchorStyles.Bottom;
				mainTableLayoutPanel.Top += num;
				MinimumSize = base.Size;
			}
			else if (_headerLabel != null)
			{
				int num2 = _headerLabel.Height;
				try
				{
					base.Controls.Remove(_headerLabel);
				}
				finally
				{
					_headerLabel.Dispose();
					_headerLabel = null;
				}
				MinimumSize = Size.Empty;
				mainTableLayoutPanel.Top -= num2;
				mainTableLayoutPanel.Anchor &= ~AnchorStyles.Bottom;
				base.Height -= num2;
				mainTableLayoutPanel.Anchor |= AnchorStyles.Bottom;
				MinimumSize = base.Size;
			}
		}
	}

	public DataConnectionSourceDialog()
	{
		InitializeComponent();
		if (components == null)
		{
			components = new Container();
		}
		components.Add(new UserPreferenceChangedHandler(this));
	}

	public DataConnectionSourceDialog(DataConnectionDialog mainDialog)
		: this()
	{
		_mainDialog = mainDialog;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (_mainDialog != null)
		{
			foreach (DataSource dataSource2 in _mainDialog.DataSources)
			{
				if (dataSource2 != _mainDialog.UnspecifiedDataSource)
				{
					dataSourceListBox.Items.Add(dataSource2);
				}
			}
			if (_mainDialog.DataSources.Contains(_mainDialog.UnspecifiedDataSource))
			{
				dataSourceListBox.Sorted = false;
				dataSourceListBox.Items.Add(_mainDialog.UnspecifiedDataSource);
			}
			int num = dataSourceListBox.Width - (dataSourceListBox.Width - dataSourceListBox.ClientSize.Width);
			foreach (object item in dataSourceListBox.Items)
			{
				Size size = TextRenderer.MeasureText((item as DataSource).DisplayName, dataSourceListBox.Font);
				size.Width += 3;
				num = Math.Max(num, size.Width);
			}
			num += dataSourceListBox.Width - dataSourceListBox.ClientSize.Width;
			num = Math.Max(num, dataSourceListBox.MinimumSize.Width);
			int num2 = num - dataSourceListBox.Size.Width;
			base.Width += num2 * 2;
			MinimumSize = base.Size;
			if (_mainDialog.SelectedDataSource != null)
			{
				dataSourceListBox.SelectedItem = _mainDialog.SelectedDataSource;
				if (_mainDialog.SelectedDataProvider != null)
				{
					dataProviderComboBox.SelectedItem = _mainDialog.SelectedDataProvider;
				}
			}
			foreach (DataSource item2 in dataSourceListBox.Items)
			{
				DataProvider selectedDataProvider = _mainDialog.GetSelectedDataProvider(item2);
				if (selectedDataProvider != null)
				{
					_providerSelections[item2] = selectedDataProvider;
				}
			}
		}
		saveSelectionCheckBox.Checked = _mainDialog.SaveSelection;
		SetOkButtonStatus();
		base.OnLoad(e);
	}

	protected override void OnFontChanged(EventArgs e)
	{
		base.OnFontChanged(e);
		dataProviderComboBox.Top = leftPanel.Height - leftPanel.Padding.Bottom - dataProviderComboBox.Margin.Bottom - dataProviderComboBox.Height;
		dataProviderLabel.Top = dataProviderComboBox.Top - dataProviderComboBox.Margin.Top - dataProviderLabel.Margin.Bottom - dataProviderLabel.Height;
		int num = saveSelectionCheckBox.Right + saveSelectionCheckBox.Margin.Right - (buttonsTableLayoutPanel.Left - buttonsTableLayoutPanel.Margin.Left);
		if (num > 0)
		{
			base.Width += num;
			MinimumSize = new Size(MinimumSize.Width + num, MinimumSize.Height);
		}
		mainTableLayoutPanel.Anchor &= ~AnchorStyles.Bottom;
		saveSelectionCheckBox.Anchor &= ~AnchorStyles.Bottom;
		saveSelectionCheckBox.Anchor |= AnchorStyles.Top;
		buttonsTableLayoutPanel.Anchor &= ~AnchorStyles.Bottom;
		buttonsTableLayoutPanel.Anchor |= AnchorStyles.Top;
		int num2 = buttonsTableLayoutPanel.Top + buttonsTableLayoutPanel.Height + buttonsTableLayoutPanel.Margin.Bottom + base.Padding.Bottom;
		int num3 = base.Height - SizeFromClientSize(new Size(0, num2)).Height;
		MinimumSize = new Size(MinimumSize.Width, MinimumSize.Height - num3);
		base.Height -= num3;
		buttonsTableLayoutPanel.Anchor &= ~AnchorStyles.Top;
		buttonsTableLayoutPanel.Anchor |= AnchorStyles.Bottom;
		saveSelectionCheckBox.Anchor &= ~AnchorStyles.Top;
		saveSelectionCheckBox.Anchor |= AnchorStyles.Bottom;
		mainTableLayoutPanel.Anchor |= AnchorStyles.Bottom;
	}

	protected override void OnRightToLeftLayoutChanged(EventArgs e)
	{
		base.OnRightToLeftLayoutChanged(e);
		if (RightToLeftLayout && RightToLeft == RightToLeft.Yes)
		{
			LayoutUtils.MirrorControl(dataSourceLabel, dataSourceListBox);
			LayoutUtils.MirrorControl(dataProviderLabel, dataProviderComboBox);
		}
		else
		{
			LayoutUtils.UnmirrorControl(dataProviderLabel, dataProviderComboBox);
			LayoutUtils.UnmirrorControl(dataSourceLabel, dataSourceListBox);
		}
	}

	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);
		if (RightToLeftLayout && RightToLeft == RightToLeft.Yes)
		{
			LayoutUtils.MirrorControl(dataSourceLabel, dataSourceListBox);
			LayoutUtils.MirrorControl(dataProviderLabel, dataProviderComboBox);
		}
		else
		{
			LayoutUtils.UnmirrorControl(dataProviderLabel, dataProviderComboBox);
			LayoutUtils.UnmirrorControl(dataSourceLabel, dataSourceListBox);
		}
	}

	protected override void OnHelpRequested(HelpEventArgs hevent)
	{
		Control control = HelpUtils.GetActiveControl(this);
		DataConnectionDialogContext context = DataConnectionDialogContext.Source;
		if (control == dataSourceListBox)
		{
			context = DataConnectionDialogContext.SourceListBox;
		}
		if (control == dataProviderComboBox)
		{
			context = DataConnectionDialogContext.SourceProviderComboBox;
		}
		if (control == okButton)
		{
			context = DataConnectionDialogContext.SourceOkButton;
		}
		if (control == cancelButton)
		{
			context = DataConnectionDialogContext.SourceCancelButton;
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

	private void FormatDataSource(object sender, ListControlConvertEventArgs e)
	{
		if (e.DesiredType == typeof(string))
		{
			e.Value = (e.ListItem as DataSource).DisplayName;
		}
	}

	private void ChangeDataSource(object sender, EventArgs e)
	{
		DataSource dataSource = dataSourceListBox.SelectedItem as DataSource;
		dataProviderComboBox.Items.Clear();
		if (dataSource != null)
		{
			foreach (DataProvider provider in dataSource.Providers)
			{
				dataProviderComboBox.Items.Add(provider);
			}
			if (!_providerSelections.ContainsKey(dataSource))
			{
				_providerSelections.Add(dataSource, dataSource.DefaultProvider);
			}
			dataProviderComboBox.SelectedItem = _providerSelections[dataSource];
		}
		else
		{
			dataProviderComboBox.Items.Add(string.Empty);
		}
		ConfigureDescription();
		SetOkButtonStatus();
	}

	private void SelectDataSource(object sender, EventArgs e)
	{
		if (okButton.Enabled)
		{
			base.DialogResult = DialogResult.OK;
			DoOk(sender, e);
			Close();
		}
	}

	private void FormatDataProvider(object sender, ListControlConvertEventArgs e)
	{
		if (e.DesiredType == typeof(string))
		{
			e.Value = ((e.ListItem is DataProvider) ? (e.ListItem as DataProvider).DisplayName : e.ListItem.ToString());
		}
	}

	private void SetDataProviderDropDownWidth(object sender, EventArgs e)
	{
		if (dataProviderComboBox.Items.Count > 0 && !(dataProviderComboBox.Items[0] is string))
		{
			int num = 0;
			using (Graphics dc = Graphics.FromHwnd(dataProviderComboBox.Handle))
			{
				foreach (DataProvider item in dataProviderComboBox.Items)
				{
					int num2 = TextRenderer.MeasureText(dc, item.DisplayName, dataProviderComboBox.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.WordBreak).Width;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			dataProviderComboBox.DropDownWidth = num + 3;
			if (dataProviderComboBox.Items.Count > dataProviderComboBox.MaxDropDownItems)
			{
				dataProviderComboBox.DropDownWidth += SystemInformation.VerticalScrollBarWidth;
			}
		}
		else
		{
			dataProviderComboBox.DropDownWidth = dataProviderComboBox.Width;
		}
	}

	private void ChangeDataProvider(object sender, EventArgs e)
	{
		if (dataSourceListBox.SelectedItem != null)
		{
			_providerSelections[dataSourceListBox.SelectedItem as DataSource] = dataProviderComboBox.SelectedItem as DataProvider;
		}
		ConfigureDescription();
		SetOkButtonStatus();
	}

	private void ConfigureDescription()
	{
		if (dataProviderComboBox.SelectedItem is DataProvider)
		{
			if (dataSourceListBox.SelectedItem == _mainDialog.UnspecifiedDataSource)
			{
				descriptionLabel.Text = (dataProviderComboBox.SelectedItem as DataProvider).Description;
			}
			else
			{
				descriptionLabel.Text = (dataProviderComboBox.SelectedItem as DataProvider).GetDescription(dataSourceListBox.SelectedItem as DataSource);
			}
		}
		else
		{
			descriptionLabel.Text = null;
		}
	}

	private void SetSaveSelection(object sender, EventArgs e)
	{
		_mainDialog.SaveSelection = saveSelectionCheckBox.Checked;
	}

	private void SetOkButtonStatus()
	{
		okButton.Enabled = dataSourceListBox.SelectedItem is DataSource && dataProviderComboBox.SelectedItem is DataProvider;
	}

	private void DoOk(object sender, EventArgs e)
	{
		_mainDialog.SetSelectedDataSourceInternal(dataSourceListBox.SelectedItem as DataSource);
		foreach (DataSource item in dataSourceListBox.Items)
		{
			DataProvider value = (_providerSelections.ContainsKey(item) ? _providerSelections[item] : null);
			_mainDialog.SetSelectedDataProviderInternal(item, value);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.DataConnectionSourceDialog));
		this.mainTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.leftPanel = new System.Windows.Forms.Panel();
		this.dataSourceLabel = new System.Windows.Forms.Label();
		this.dataSourceListBox = new System.Windows.Forms.ListBox();
		this.dataProviderLabel = new System.Windows.Forms.Label();
		this.dataProviderComboBox = new System.Windows.Forms.ComboBox();
		this.descriptionGroupBox = new System.Windows.Forms.GroupBox();
		this.descriptionLabel = new System.Windows.Forms.Label();
		this.saveSelectionCheckBox = new System.Windows.Forms.CheckBox();
		this.buttonsTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.okButton = new System.Windows.Forms.Button();
		this.cancelButton = new System.Windows.Forms.Button();
		this.mainTableLayoutPanel.SuspendLayout();
		this.leftPanel.SuspendLayout();
		this.descriptionGroupBox.SuspendLayout();
		this.buttonsTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.mainTableLayoutPanel, "mainTableLayoutPanel");
		this.mainTableLayoutPanel.Controls.Add(this.leftPanel, 0, 0);
		this.mainTableLayoutPanel.Controls.Add(this.descriptionGroupBox, 1, 0);
		this.mainTableLayoutPanel.Name = "mainTableLayoutPanel";
		this.leftPanel.Controls.Add(this.dataSourceLabel);
		this.leftPanel.Controls.Add(this.dataSourceListBox);
		this.leftPanel.Controls.Add(this.dataProviderLabel);
		this.leftPanel.Controls.Add(this.dataProviderComboBox);
		resources.ApplyResources(this.leftPanel, "leftPanel");
		this.leftPanel.Name = "leftPanel";
		resources.ApplyResources(this.dataSourceLabel, "dataSourceLabel");
		this.dataSourceLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.dataSourceLabel.Name = "dataSourceLabel";
		resources.ApplyResources(this.dataSourceListBox, "dataSourceListBox");
		this.dataSourceListBox.FormattingEnabled = true;
		this.dataSourceListBox.MinimumSize = new System.Drawing.Size(200, 108);
		this.dataSourceListBox.Name = "dataSourceListBox";
		this.dataSourceListBox.Sorted = true;
		this.dataSourceListBox.DoubleClick += new System.EventHandler(SelectDataSource);
		this.dataSourceListBox.SelectedIndexChanged += new System.EventHandler(ChangeDataSource);
		this.dataSourceListBox.Format += new System.Windows.Forms.ListControlConvertEventHandler(FormatDataSource);
		resources.ApplyResources(this.dataProviderLabel, "dataProviderLabel");
		this.dataProviderLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.dataProviderLabel.Name = "dataProviderLabel";
		resources.ApplyResources(this.dataProviderComboBox, "dataProviderComboBox");
		this.dataProviderComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.dataProviderComboBox.FormattingEnabled = true;
		this.dataProviderComboBox.Items.AddRange(new object[1] { resources.GetString("dataProviderComboBox.Items") });
		this.dataProviderComboBox.Name = "dataProviderComboBox";
		this.dataProviderComboBox.Sorted = true;
		this.dataProviderComboBox.SelectedIndexChanged += new System.EventHandler(ChangeDataProvider);
		this.dataProviderComboBox.DropDown += new System.EventHandler(SetDataProviderDropDownWidth);
		this.dataProviderComboBox.Format += new System.Windows.Forms.ListControlConvertEventHandler(FormatDataProvider);
		resources.ApplyResources(this.descriptionGroupBox, "descriptionGroupBox");
		this.descriptionGroupBox.Controls.Add(this.descriptionLabel);
		this.descriptionGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.descriptionGroupBox.Name = "descriptionGroupBox";
		this.descriptionGroupBox.TabStop = false;
		resources.ApplyResources(this.descriptionLabel, "descriptionLabel");
		this.descriptionLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.descriptionLabel.Name = "descriptionLabel";
		resources.ApplyResources(this.saveSelectionCheckBox, "saveSelectionCheckBox");
		this.saveSelectionCheckBox.Name = "saveSelectionCheckBox";
		this.saveSelectionCheckBox.CheckedChanged += new System.EventHandler(SetSaveSelection);
		resources.ApplyResources(this.buttonsTableLayoutPanel, "buttonsTableLayoutPanel");
		this.buttonsTableLayoutPanel.Controls.Add(this.okButton, 0, 0);
		this.buttonsTableLayoutPanel.Controls.Add(this.cancelButton, 1, 0);
		this.buttonsTableLayoutPanel.Name = "buttonsTableLayoutPanel";
		resources.ApplyResources(this.okButton, "okButton");
		this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.okButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.okButton.Name = "okButton";
		this.okButton.Click += new System.EventHandler(DoOk);
		resources.ApplyResources(this.cancelButton, "cancelButton");
		this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cancelButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.cancelButton.Name = "cancelButton";
		base.AcceptButton = this.okButton;
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.cancelButton;
		base.Controls.Add(this.mainTableLayoutPanel);
		base.Controls.Add(this.saveSelectionCheckBox);
		base.Controls.Add(this.buttonsTableLayoutPanel);
		base.HelpButton = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DataConnectionSourceDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		this.mainTableLayoutPanel.ResumeLayout(false);
		this.leftPanel.ResumeLayout(false);
		this.leftPanel.PerformLayout();
		this.descriptionGroupBox.ResumeLayout(false);
		this.buttonsTableLayoutPanel.ResumeLayout(false);
		this.buttonsTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
