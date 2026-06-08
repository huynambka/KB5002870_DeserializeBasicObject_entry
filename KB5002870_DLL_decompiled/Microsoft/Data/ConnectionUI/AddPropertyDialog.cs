using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

internal class AddPropertyDialog : Form
{
	private DataConnectionDialog _mainDialog;

	private IContainer components;

	private Label propertyLabel;

	private TextBox propertyTextBox;

	private TableLayoutPanel buttonsTableLayoutPanel;

	private Button okButton;

	private Button cancelButton;

	public string PropertyName => propertyTextBox.Text;

	public AddPropertyDialog()
	{
		InitializeComponent();
		if (components == null)
		{
			components = new Container();
		}
		components.Add(new UserPreferenceChangedHandler(this));
	}

	public AddPropertyDialog(DataConnectionDialog mainDialog)
		: this()
	{
		_mainDialog = mainDialog;
	}

	protected override void OnFontChanged(EventArgs e)
	{
		base.OnFontChanged(e);
		propertyTextBox.Width = buttonsTableLayoutPanel.Right - propertyTextBox.Left;
		int num = base.Padding.Left + buttonsTableLayoutPanel.Margin.Left + buttonsTableLayoutPanel.Width + buttonsTableLayoutPanel.Margin.Right + base.Padding.Right;
		if (base.ClientSize.Width < num)
		{
			base.ClientSize = new Size(num, base.ClientSize.Height);
		}
	}

	protected override void OnHelpRequested(HelpEventArgs hevent)
	{
		Control control = HelpUtils.GetActiveControl(this);
		DataConnectionDialogContext context = DataConnectionDialogContext.AddProperty;
		if (control == propertyTextBox)
		{
			context = DataConnectionDialogContext.AddPropertyTextBox;
		}
		if (control == okButton)
		{
			context = DataConnectionDialogContext.AddPropertyOkButton;
		}
		if (control == cancelButton)
		{
			context = DataConnectionDialogContext.AddPropertyCancelButton;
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

	private void SetOkButtonStatus(object sender, EventArgs e)
	{
		okButton.Enabled = propertyTextBox.Text.Trim().Length > 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.AddPropertyDialog));
		this.propertyLabel = new System.Windows.Forms.Label();
		this.propertyTextBox = new System.Windows.Forms.TextBox();
		this.buttonsTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.okButton = new System.Windows.Forms.Button();
		this.cancelButton = new System.Windows.Forms.Button();
		this.buttonsTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.propertyLabel, "propertyLabel");
		this.propertyLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.propertyLabel.Name = "propertyLabel";
		resources.ApplyResources(this.propertyTextBox, "propertyTextBox");
		this.propertyTextBox.Name = "propertyTextBox";
		this.propertyTextBox.TextChanged += new System.EventHandler(SetOkButtonStatus);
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
		base.AcceptButton = this.okButton;
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.cancelButton;
		base.Controls.Add(this.buttonsTableLayoutPanel);
		base.Controls.Add(this.propertyTextBox);
		base.Controls.Add(this.propertyLabel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.HelpButton = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "AddPropertyDialog";
		base.ShowInTaskbar = false;
		this.buttonsTableLayoutPanel.ResumeLayout(false);
		this.buttonsTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
