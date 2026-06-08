using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

public class SqlFileConnectionUIControl : UserControl, IDataConnectionUIControl
{
	private bool _loading;

	private IDataConnectionProperties _connectionProperties;

	private IContainer components;

	private Label databaseFileLabel;

	private TableLayoutPanel databaseFileTableLayoutPanel;

	private TextBox databaseFileTextBox;

	private Button browseButton;

	private GroupBox logonGroupBox;

	private RadioButton windowsAuthenticationRadioButton;

	private RadioButton sqlAuthenticationRadioButton;

	private TableLayoutPanel loginTableLayoutPanel;

	private Label userNameLabel;

	private TextBox userNameTextBox;

	private Label passwordLabel;

	private TextBox passwordTextBox;

	private CheckBox savePasswordCheckBox;

	private IDataConnectionProperties Properties => _connectionProperties;

	public SqlFileConnectionUIControl()
	{
		InitializeComponent();
		RightToLeft = RightToLeft.Inherit;
	}

	public void Initialize(IDataConnectionProperties connectionProperties)
	{
		if (!(connectionProperties is SqlFileConnectionProperties))
		{
			throw new ArgumentException(SR.GetString("SqlFileConnectionUIControl_InvalidConnectionProperties"));
		}
		_connectionProperties = connectionProperties;
	}

	public void LoadProperties()
	{
		_loading = true;
		databaseFileTextBox.Text = Properties["AttachDbFilename"] as string;
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		if (databaseFileTextBox.Text.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
		{
			databaseFileTextBox.Text = databaseFileTextBox.Text.Substring(folderPath.Length + 1);
		}
		if ((bool)Properties["Integrated Security"])
		{
			windowsAuthenticationRadioButton.Checked = true;
		}
		else
		{
			sqlAuthenticationRadioButton.Checked = true;
		}
		userNameTextBox.Text = Properties["User ID"] as string;
		passwordTextBox.Text = Properties["Password"] as string;
		savePasswordCheckBox.Checked = (bool)Properties["Persist Security Info"];
		_loading = false;
	}

	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);
		if (base.ParentForm != null && base.ParentForm.RightToLeftLayout && RightToLeft == RightToLeft.Yes)
		{
			LayoutUtils.MirrorControl(databaseFileLabel, databaseFileTableLayoutPanel);
			LayoutUtils.MirrorControl(windowsAuthenticationRadioButton);
			LayoutUtils.MirrorControl(sqlAuthenticationRadioButton);
			LayoutUtils.MirrorControl(loginTableLayoutPanel);
		}
		else
		{
			LayoutUtils.UnmirrorControl(loginTableLayoutPanel);
			LayoutUtils.UnmirrorControl(sqlAuthenticationRadioButton);
			LayoutUtils.UnmirrorControl(windowsAuthenticationRadioButton);
			LayoutUtils.UnmirrorControl(databaseFileLabel, databaseFileTableLayoutPanel);
		}
	}

	protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
	{
		Size size = base.Size;
		MinimumSize = Size.Empty;
		base.ScaleControl(factor, specified);
		MinimumSize = new Size((int)Math.Round((float)size.Width * factor.Width), (int)Math.Round((float)size.Height * factor.Height));
	}

	protected override void OnParentChanged(EventArgs e)
	{
		base.OnParentChanged(e);
		if (base.Parent == null)
		{
			OnFontChanged(e);
		}
	}

	private void SetDatabaseFile(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["AttachDbFilename"] = ((databaseFileTextBox.Text.Trim().Length > 0) ? databaseFileTextBox.Text.Trim() : null);
		}
	}

	private void UpdateDatabaseFile(object sender, EventArgs e)
	{
		if (_loading)
		{
			return;
		}
		string text = ((databaseFileTextBox.Text.Trim().Length > 0) ? databaseFileTextBox.Text.Trim() : null);
		if (text != null)
		{
			if (!text.EndsWith(".mdf", StringComparison.OrdinalIgnoreCase))
			{
				text += ".mdf";
			}
			try
			{
				if (!Path.IsPathRooted(text))
				{
					text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), text);
				}
			}
			catch
			{
			}
		}
		Properties["AttachDbFilename"] = text;
	}

	private void Browse(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = SR.GetString("SqlConnectionUIControl_BrowseFileTitle");
		openFileDialog.Multiselect = false;
		openFileDialog.CheckFileExists = false;
		openFileDialog.RestoreDirectory = true;
		openFileDialog.Filter = SR.GetString("SqlConnectionUIControl_BrowseFileFilter");
		openFileDialog.DefaultExt = SR.GetString("SqlConnectionUIControl_BrowseFileDefaultExt");
		openFileDialog.FileName = Properties["AttachDbFilename"] as string;
		if (base.Container != null)
		{
			base.Container.Add(openFileDialog);
		}
		try
		{
			DialogResult dialogResult = openFileDialog.ShowDialog(base.ParentForm);
			if (dialogResult == DialogResult.OK)
			{
				databaseFileTextBox.Text = openFileDialog.FileName.Trim();
			}
		}
		finally
		{
			if (base.Container != null)
			{
				base.Container.Remove(openFileDialog);
			}
			openFileDialog.Dispose();
		}
	}

	private void SetAuthenticationOption(object sender, EventArgs e)
	{
		if (windowsAuthenticationRadioButton.Checked)
		{
			if (!_loading)
			{
				Properties["Integrated Security"] = true;
				Properties.Reset("User ID");
				Properties.Reset("Password");
				Properties.Reset("Persist Security Info");
			}
			loginTableLayoutPanel.Enabled = false;
		}
		else
		{
			if (!_loading)
			{
				Properties["Integrated Security"] = false;
				SetUserName(sender, e);
				SetPassword(sender, e);
				SetSavePassword(sender, e);
			}
			loginTableLayoutPanel.Enabled = true;
		}
	}

	private void SetUserName(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["User ID"] = ((userNameTextBox.Text.Trim().Length > 0) ? userNameTextBox.Text.Trim() : null);
		}
	}

	private void SetPassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Password"] = ((passwordTextBox.Text.Length > 0) ? passwordTextBox.Text : null);
			passwordTextBox.Text = passwordTextBox.Text;
		}
	}

	private void SetSavePassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Persist Security Info"] = savePasswordCheckBox.Checked;
		}
	}

	private void TrimControlText(object sender, EventArgs e)
	{
		Control control = sender as Control;
		control.Text = control.Text.Trim();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.SqlFileConnectionUIControl));
		this.databaseFileLabel = new System.Windows.Forms.Label();
		this.databaseFileTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.databaseFileTextBox = new System.Windows.Forms.TextBox();
		this.browseButton = new System.Windows.Forms.Button();
		this.logonGroupBox = new System.Windows.Forms.GroupBox();
		this.loginTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.userNameLabel = new System.Windows.Forms.Label();
		this.userNameTextBox = new System.Windows.Forms.TextBox();
		this.passwordLabel = new System.Windows.Forms.Label();
		this.passwordTextBox = new System.Windows.Forms.TextBox();
		this.savePasswordCheckBox = new System.Windows.Forms.CheckBox();
		this.sqlAuthenticationRadioButton = new System.Windows.Forms.RadioButton();
		this.windowsAuthenticationRadioButton = new System.Windows.Forms.RadioButton();
		this.databaseFileTableLayoutPanel.SuspendLayout();
		this.logonGroupBox.SuspendLayout();
		this.loginTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.databaseFileLabel, "databaseFileLabel");
		this.databaseFileLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.databaseFileLabel.Name = "databaseFileLabel";
		resources.ApplyResources(this.databaseFileTableLayoutPanel, "databaseFileTableLayoutPanel");
		this.databaseFileTableLayoutPanel.Controls.Add(this.databaseFileTextBox, 0, 0);
		this.databaseFileTableLayoutPanel.Controls.Add(this.browseButton, 1, 0);
		this.databaseFileTableLayoutPanel.Name = "databaseFileTableLayoutPanel";
		resources.ApplyResources(this.databaseFileTextBox, "databaseFileTextBox");
		this.databaseFileTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.databaseFileTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
		this.databaseFileTextBox.Name = "databaseFileTextBox";
		this.databaseFileTextBox.Leave += new System.EventHandler(UpdateDatabaseFile);
		this.databaseFileTextBox.TextChanged += new System.EventHandler(SetDatabaseFile);
		resources.ApplyResources(this.browseButton, "browseButton");
		this.browseButton.Name = "browseButton";
		this.browseButton.Click += new System.EventHandler(Browse);
		resources.ApplyResources(this.logonGroupBox, "logonGroupBox");
		this.logonGroupBox.Controls.Add(this.loginTableLayoutPanel);
		this.logonGroupBox.Controls.Add(this.sqlAuthenticationRadioButton);
		this.logonGroupBox.Controls.Add(this.windowsAuthenticationRadioButton);
		this.logonGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.logonGroupBox.Name = "logonGroupBox";
		this.logonGroupBox.TabStop = false;
		resources.ApplyResources(this.loginTableLayoutPanel, "loginTableLayoutPanel");
		this.loginTableLayoutPanel.Controls.Add(this.userNameLabel, 0, 0);
		this.loginTableLayoutPanel.Controls.Add(this.userNameTextBox, 1, 0);
		this.loginTableLayoutPanel.Controls.Add(this.passwordLabel, 0, 1);
		this.loginTableLayoutPanel.Controls.Add(this.passwordTextBox, 1, 1);
		this.loginTableLayoutPanel.Controls.Add(this.savePasswordCheckBox, 1, 2);
		this.loginTableLayoutPanel.Name = "loginTableLayoutPanel";
		resources.ApplyResources(this.userNameLabel, "userNameLabel");
		this.userNameLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.userNameLabel.Name = "userNameLabel";
		resources.ApplyResources(this.userNameTextBox, "userNameTextBox");
		this.userNameTextBox.Name = "userNameTextBox";
		this.userNameTextBox.Leave += new System.EventHandler(TrimControlText);
		this.userNameTextBox.TextChanged += new System.EventHandler(SetUserName);
		resources.ApplyResources(this.passwordLabel, "passwordLabel");
		this.passwordLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.passwordLabel.Name = "passwordLabel";
		resources.ApplyResources(this.passwordTextBox, "passwordTextBox");
		this.passwordTextBox.Name = "passwordTextBox";
		this.passwordTextBox.UseSystemPasswordChar = true;
		this.passwordTextBox.TextChanged += new System.EventHandler(SetPassword);
		resources.ApplyResources(this.savePasswordCheckBox, "savePasswordCheckBox");
		this.savePasswordCheckBox.Name = "savePasswordCheckBox";
		this.savePasswordCheckBox.CheckedChanged += new System.EventHandler(SetSavePassword);
		resources.ApplyResources(this.sqlAuthenticationRadioButton, "sqlAuthenticationRadioButton");
		this.sqlAuthenticationRadioButton.Name = "sqlAuthenticationRadioButton";
		this.sqlAuthenticationRadioButton.CheckedChanged += new System.EventHandler(SetAuthenticationOption);
		resources.ApplyResources(this.windowsAuthenticationRadioButton, "windowsAuthenticationRadioButton");
		this.windowsAuthenticationRadioButton.Name = "windowsAuthenticationRadioButton";
		this.windowsAuthenticationRadioButton.CheckedChanged += new System.EventHandler(SetAuthenticationOption);
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.logonGroupBox);
		base.Controls.Add(this.databaseFileTableLayoutPanel);
		base.Controls.Add(this.databaseFileLabel);
		this.MinimumSize = new System.Drawing.Size(300, 191);
		base.Name = "SqlFileConnectionUIControl";
		this.databaseFileTableLayoutPanel.ResumeLayout(false);
		this.databaseFileTableLayoutPanel.PerformLayout();
		this.logonGroupBox.ResumeLayout(false);
		this.logonGroupBox.PerformLayout();
		this.loginTableLayoutPanel.ResumeLayout(false);
		this.loginTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
