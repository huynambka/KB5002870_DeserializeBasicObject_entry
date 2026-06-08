using System;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Microsoft.Data.ConnectionUI;

public class OdbcConnectionUIControl : UserControl, IDataConnectionUIControl
{
	private bool _loading;

	private object[] _dataSourceNames;

	private Thread _uiThread;

	private Thread _dataSourceNameEnumerationThread;

	private IDataConnectionProperties _connectionProperties;

	private IContainer components;

	private GroupBox dataSourceGroupBox;

	private RadioButton useDataSourceNameRadioButton;

	private TableLayoutPanel dataSourceNameTableLayoutPanel;

	private ComboBox dataSourceNameComboBox;

	private Button refreshButton;

	private RadioButton useConnectionStringRadioButton;

	private TableLayoutPanel connectionStringTableLayoutPanel;

	private TextBox connectionStringTextBox;

	private Button buildButton;

	private GroupBox loginGroupBox;

	private TableLayoutPanel loginTableLayoutPanel;

	private Label userNameLabel;

	private TextBox userNameTextBox;

	private Label passwordLabel;

	private TextBox passwordTextBox;

	private IDataConnectionProperties Properties => _connectionProperties;

	public OdbcConnectionUIControl()
	{
		InitializeComponent();
		RightToLeft = RightToLeft.Inherit;
		dataSourceNameComboBox.AccessibleName = TextWithoutMnemonics(useDataSourceNameRadioButton.Text);
		connectionStringTextBox.AccessibleName = TextWithoutMnemonics(useConnectionStringRadioButton.Text);
		_uiThread = Thread.CurrentThread;
	}

	public void Initialize(IDataConnectionProperties connectionProperties)
	{
		if (!(connectionProperties is OdbcConnectionProperties))
		{
			throw new ArgumentException(SR.GetString("OdbcConnectionUIControl_InvalidConnectionProperties"));
		}
		_connectionProperties = connectionProperties;
	}

	public void LoadProperties()
	{
		_loading = true;
		EnumerateDataSourceNames();
		if (Properties.ToFullString().Length == 0 || (Properties["Dsn"] is string && (Properties["Dsn"] as string).Length > 0))
		{
			useDataSourceNameRadioButton.Checked = true;
		}
		else
		{
			useConnectionStringRadioButton.Checked = true;
		}
		UpdateControls();
		_loading = false;
	}

	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);
		if (base.ParentForm != null && base.ParentForm.RightToLeftLayout && RightToLeft == RightToLeft.Yes)
		{
			LayoutUtils.MirrorControl(useDataSourceNameRadioButton);
			LayoutUtils.MirrorControl(dataSourceNameTableLayoutPanel);
			LayoutUtils.MirrorControl(useConnectionStringRadioButton);
			LayoutUtils.MirrorControl(connectionStringTableLayoutPanel);
		}
		else
		{
			LayoutUtils.UnmirrorControl(connectionStringTableLayoutPanel);
			LayoutUtils.UnmirrorControl(useConnectionStringRadioButton);
			LayoutUtils.UnmirrorControl(dataSourceNameTableLayoutPanel);
			LayoutUtils.UnmirrorControl(useDataSourceNameRadioButton);
		}
	}

	protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
	{
		Size size = base.Size;
		MinimumSize = Size.Empty;
		base.ScaleControl(factor, specified);
		MinimumSize = new Size((int)Math.Round((float)size.Width * factor.Width), (int)Math.Round((float)size.Height * factor.Height));
	}

	protected override bool ProcessDialogKey(Keys keyData)
	{
		if (base.ActiveControl == useDataSourceNameRadioButton && (keyData & Keys.KeyCode) == Keys.Down)
		{
			useConnectionStringRadioButton.Focus();
			return true;
		}
		if (base.ActiveControl == useConnectionStringRadioButton && (keyData & Keys.KeyCode) == Keys.Down)
		{
			useDataSourceNameRadioButton.Focus();
			return true;
		}
		return base.ProcessDialogKey(keyData);
	}

	protected override void OnParentChanged(EventArgs e)
	{
		base.OnParentChanged(e);
		if (base.Parent == null)
		{
			OnFontChanged(e);
		}
	}

	private void SetDataSourceOption(object sender, EventArgs e)
	{
		if (useDataSourceNameRadioButton.Checked)
		{
			dataSourceNameTableLayoutPanel.Enabled = true;
			if (!_loading)
			{
				string text = Properties["Dsn"] as string;
				string text2 = (Properties.Contains("uid") ? (Properties["uid"] as string) : null);
				string text3 = (Properties.Contains("pwd") ? (Properties["pwd"] as string) : null);
				Properties.Parse(string.Empty);
				Properties["Dsn"] = text;
				Properties["uid"] = text2;
				Properties["pwd"] = text3;
			}
			UpdateControls();
			connectionStringTableLayoutPanel.Enabled = false;
		}
		else
		{
			dataSourceNameTableLayoutPanel.Enabled = false;
			if (!_loading)
			{
				string text4 = Properties["Dsn"] as string;
				string text5 = (Properties.Contains("uid") ? (Properties["uid"] as string) : null);
				string text6 = (Properties.Contains("pwd") ? (Properties["pwd"] as string) : null);
				Properties.Parse(connectionStringTextBox.Text);
				Properties["Dsn"] = text4;
				Properties["uid"] = text5;
				Properties["pwd"] = text6;
			}
			UpdateControls();
			connectionStringTableLayoutPanel.Enabled = true;
		}
	}

	private void HandleComboBoxDownKey(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Down)
		{
			EnumerateDataSourceNames(sender, e);
		}
	}

	private void EnumerateDataSourceNames(object sender, EventArgs e)
	{
		if (dataSourceNameComboBox.Items.Count != 0)
		{
			return;
		}
		Cursor current = Cursor.Current;
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			if (_dataSourceNameEnumerationThread == null || _dataSourceNameEnumerationThread.ThreadState == ThreadState.Stopped)
			{
				EnumerateDataSourceNames();
			}
			else if (_dataSourceNameEnumerationThread.ThreadState == ThreadState.Running)
			{
				_dataSourceNameEnumerationThread.Join();
				PopulateDataSourceNameComboBox();
			}
		}
		finally
		{
			Cursor.Current = current;
		}
	}

	private void SetDataSourceName(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Dsn"] = ((dataSourceNameComboBox.Text.Length > 0) ? dataSourceNameComboBox.Text : null);
		}
		UpdateControls();
	}

	private void RefreshDataSourceNames(object sender, EventArgs e)
	{
		dataSourceNameComboBox.Items.Clear();
		EnumerateDataSourceNames(sender, e);
	}

	private void SetConnectionString(object sender, EventArgs e)
	{
		if (!_loading)
		{
			string text = (Properties.Contains("pwd") ? (Properties["pwd"] as string) : null);
			try
			{
				Properties.Parse(connectionStringTextBox.Text.Trim());
			}
			catch (ArgumentException ex)
			{
				IUIService iUIService = null;
				if (base.ParentForm != null && base.ParentForm.Site != null)
				{
					iUIService = base.ParentForm.Site.GetService(typeof(IUIService)) as IUIService;
				}
				if (iUIService != null)
				{
					iUIService.ShowError(ex);
				}
				else
				{
					RTLAwareMessageBox.Show(null, ex.Message, MessageBoxIcon.Exclamation);
				}
			}
			if (connectionStringTextBox.Text.Trim().Length > 0 && !Properties.Contains("pwd") && text != null)
			{
				Properties["pwd"] = text;
			}
			connectionStringTextBox.Text = Properties.ToDisplayString();
		}
		UpdateControls();
	}

	private void BuildConnectionString(object sender, EventArgs e)
	{
		IntPtr EnvironmentHandle = IntPtr.Zero;
		IntPtr ConnectionHandle = IntPtr.Zero;
		short num = 0;
		try
		{
			num = NativeMethods.SQLAllocEnv(out EnvironmentHandle);
			if (!NativeMethods.SQL_SUCCEEDED(num))
			{
				throw new ApplicationException(SR.GetString("OdbcConnectionUIControl_SQLAllocEnvFailed"));
			}
			num = NativeMethods.SQLAllocConnect(EnvironmentHandle, out ConnectionHandle);
			if (!NativeMethods.SQL_SUCCEEDED(num))
			{
				throw new ApplicationException(SR.GetString("OdbcConnectionUIControl_SQLAllocConnectFailed"));
			}
			string text = Properties.ToFullString();
			StringBuilder stringBuilder = new StringBuilder(1024);
			short pcbConnStrOut = 0;
			num = NativeMethods.SQLDriverConnect(ConnectionHandle, base.ParentForm.Handle, text, (short)text.Length, stringBuilder, 1024, out pcbConnStrOut, 2);
			if (!NativeMethods.SQL_SUCCEEDED(num) && num != 100)
			{
				num = NativeMethods.SQLDriverConnect(ConnectionHandle, base.ParentForm.Handle, null, 0, stringBuilder, 1024, out pcbConnStrOut, 2);
			}
			if (!NativeMethods.SQL_SUCCEEDED(num) && num != 100)
			{
				throw new ApplicationException(SR.GetString("OdbcConnectionUIControl_SQLDriverConnectFailed"));
			}
			NativeMethods.SQLDisconnect(ConnectionHandle);
			if (pcbConnStrOut > 0)
			{
				RefreshDataSourceNames(sender, e);
				Properties.Parse(stringBuilder.ToString());
				UpdateControls();
			}
		}
		finally
		{
			if (ConnectionHandle != IntPtr.Zero)
			{
				NativeMethods.SQLFreeConnect(ConnectionHandle);
			}
			if (EnvironmentHandle != IntPtr.Zero)
			{
				NativeMethods.SQLFreeEnv(EnvironmentHandle);
			}
		}
	}

	private void SetUserName(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["uid"] = ((userNameTextBox.Text.Trim().Length > 0) ? userNameTextBox.Text.Trim() : null);
		}
		UpdateControls();
	}

	private void SetPassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["pwd"] = ((passwordTextBox.Text.Length > 0) ? passwordTextBox.Text : null);
			passwordTextBox.Text = passwordTextBox.Text;
		}
		UpdateControls();
	}

	private void TrimControlText(object sender, EventArgs e)
	{
		Control control = sender as Control;
		control.Text = control.Text.Trim();
		UpdateControls();
	}

	private void UpdateControls()
	{
		if (Properties["Dsn"] is string && (Properties["Dsn"] as string).Length > 0 && dataSourceNameComboBox.Items.Contains(Properties["Dsn"]))
		{
			dataSourceNameComboBox.Text = Properties["Dsn"] as string;
		}
		else
		{
			dataSourceNameComboBox.Text = null;
		}
		connectionStringTextBox.Text = Properties.ToDisplayString();
		if (Properties.Contains("uid"))
		{
			userNameTextBox.Text = Properties["uid"] as string;
		}
		else
		{
			userNameTextBox.Text = null;
		}
		if (Properties.Contains("pwd"))
		{
			passwordTextBox.Text = Properties["pwd"] as string;
		}
		else
		{
			passwordTextBox.Text = null;
		}
	}

	private void EnumerateDataSourceNames()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			OleDbDataReader enumerator = OleDbEnumerator.GetEnumerator(Type.GetTypeFromCLSID(NativeMethods.CLSID_MSDASQL_ENUMERATOR));
			using (enumerator)
			{
				dataTable.Load(enumerator);
			}
		}
		catch
		{
		}
		_dataSourceNames = new object[dataTable.Rows.Count];
		for (int i = 0; i < _dataSourceNames.Length; i++)
		{
			_dataSourceNames[i] = dataTable.Rows[i]["SOURCES_NAME"] as string;
		}
		Array.Sort(_dataSourceNames);
		if (Thread.CurrentThread == _uiThread)
		{
			PopulateDataSourceNameComboBox();
		}
		else if (base.IsHandleCreated)
		{
			BeginInvoke(new ThreadStart(PopulateDataSourceNameComboBox));
		}
	}

	private void PopulateDataSourceNameComboBox()
	{
		if (dataSourceNameComboBox.Items.Count == 0)
		{
			if (_dataSourceNames.Length > 0)
			{
				dataSourceNameComboBox.Items.AddRange(_dataSourceNames);
			}
			else
			{
				dataSourceNameComboBox.Items.Add(string.Empty);
			}
		}
	}

	private static string TextWithoutMnemonics(string text)
	{
		if (text == null)
		{
			return null;
		}
		int i = text.IndexOf('&');
		if (i == -1)
		{
			return text;
		}
		StringBuilder stringBuilder = new StringBuilder(text.Substring(0, i));
		for (; i < text.Length; i++)
		{
			if (text[i] == '&')
			{
				i++;
			}
			if (i < text.Length)
			{
				stringBuilder.Append(text[i]);
			}
		}
		return stringBuilder.ToString();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.OdbcConnectionUIControl));
		this.dataSourceGroupBox = new System.Windows.Forms.GroupBox();
		this.connectionStringTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.connectionStringTextBox = new System.Windows.Forms.TextBox();
		this.buildButton = new System.Windows.Forms.Button();
		this.useConnectionStringRadioButton = new System.Windows.Forms.RadioButton();
		this.dataSourceNameTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.dataSourceNameComboBox = new System.Windows.Forms.ComboBox();
		this.refreshButton = new System.Windows.Forms.Button();
		this.useDataSourceNameRadioButton = new System.Windows.Forms.RadioButton();
		this.loginGroupBox = new System.Windows.Forms.GroupBox();
		this.loginTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.userNameLabel = new System.Windows.Forms.Label();
		this.userNameTextBox = new System.Windows.Forms.TextBox();
		this.passwordLabel = new System.Windows.Forms.Label();
		this.passwordTextBox = new System.Windows.Forms.TextBox();
		this.dataSourceGroupBox.SuspendLayout();
		this.connectionStringTableLayoutPanel.SuspendLayout();
		this.dataSourceNameTableLayoutPanel.SuspendLayout();
		this.loginGroupBox.SuspendLayout();
		this.loginTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.dataSourceGroupBox, "dataSourceGroupBox");
		this.dataSourceGroupBox.Controls.Add(this.connectionStringTableLayoutPanel);
		this.dataSourceGroupBox.Controls.Add(this.useConnectionStringRadioButton);
		this.dataSourceGroupBox.Controls.Add(this.dataSourceNameTableLayoutPanel);
		this.dataSourceGroupBox.Controls.Add(this.useDataSourceNameRadioButton);
		this.dataSourceGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.dataSourceGroupBox.Name = "dataSourceGroupBox";
		this.dataSourceGroupBox.TabStop = false;
		resources.ApplyResources(this.connectionStringTableLayoutPanel, "connectionStringTableLayoutPanel");
		this.connectionStringTableLayoutPanel.Controls.Add(this.connectionStringTextBox, 0, 0);
		this.connectionStringTableLayoutPanel.Controls.Add(this.buildButton, 1, 0);
		this.connectionStringTableLayoutPanel.Name = "connectionStringTableLayoutPanel";
		resources.ApplyResources(this.connectionStringTextBox, "connectionStringTextBox");
		this.connectionStringTextBox.Name = "connectionStringTextBox";
		this.connectionStringTextBox.Leave += new System.EventHandler(SetConnectionString);
		resources.ApplyResources(this.buildButton, "buildButton");
		this.buildButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.buildButton.Name = "buildButton";
		this.buildButton.Click += new System.EventHandler(BuildConnectionString);
		resources.ApplyResources(this.useConnectionStringRadioButton, "useConnectionStringRadioButton");
		this.useConnectionStringRadioButton.Name = "useConnectionStringRadioButton";
		this.useConnectionStringRadioButton.CheckedChanged += new System.EventHandler(SetDataSourceOption);
		resources.ApplyResources(this.dataSourceNameTableLayoutPanel, "dataSourceNameTableLayoutPanel");
		this.dataSourceNameTableLayoutPanel.Controls.Add(this.dataSourceNameComboBox, 0, 0);
		this.dataSourceNameTableLayoutPanel.Controls.Add(this.refreshButton, 1, 0);
		this.dataSourceNameTableLayoutPanel.Name = "dataSourceNameTableLayoutPanel";
		resources.ApplyResources(this.dataSourceNameComboBox, "dataSourceNameComboBox");
		this.dataSourceNameComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
		this.dataSourceNameComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.dataSourceNameComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.dataSourceNameComboBox.FormattingEnabled = true;
		this.dataSourceNameComboBox.Name = "dataSourceNameComboBox";
		this.dataSourceNameComboBox.Leave += new System.EventHandler(SetDataSourceName);
		this.dataSourceNameComboBox.SelectedIndexChanged += new System.EventHandler(SetDataSourceName);
		this.dataSourceNameComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(HandleComboBoxDownKey);
		this.dataSourceNameComboBox.DropDown += new System.EventHandler(EnumerateDataSourceNames);
		resources.ApplyResources(this.refreshButton, "refreshButton");
		this.refreshButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.refreshButton.Name = "refreshButton";
		this.refreshButton.Click += new System.EventHandler(RefreshDataSourceNames);
		resources.ApplyResources(this.useDataSourceNameRadioButton, "useDataSourceNameRadioButton");
		this.useDataSourceNameRadioButton.Name = "useDataSourceNameRadioButton";
		this.useDataSourceNameRadioButton.CheckedChanged += new System.EventHandler(SetDataSourceOption);
		resources.ApplyResources(this.loginGroupBox, "loginGroupBox");
		this.loginGroupBox.Controls.Add(this.loginTableLayoutPanel);
		this.loginGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.loginGroupBox.Name = "loginGroupBox";
		this.loginGroupBox.TabStop = false;
		resources.ApplyResources(this.loginTableLayoutPanel, "loginTableLayoutPanel");
		this.loginTableLayoutPanel.Controls.Add(this.userNameLabel, 0, 0);
		this.loginTableLayoutPanel.Controls.Add(this.userNameTextBox, 1, 0);
		this.loginTableLayoutPanel.Controls.Add(this.passwordLabel, 0, 1);
		this.loginTableLayoutPanel.Controls.Add(this.passwordTextBox, 1, 1);
		this.loginTableLayoutPanel.Name = "loginTableLayoutPanel";
		resources.ApplyResources(this.userNameLabel, "userNameLabel");
		this.userNameLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.userNameLabel.Name = "userNameLabel";
		resources.ApplyResources(this.userNameTextBox, "userNameTextBox");
		this.userNameTextBox.Name = "userNameTextBox";
		this.userNameTextBox.Leave += new System.EventHandler(SetUserName);
		resources.ApplyResources(this.passwordLabel, "passwordLabel");
		this.passwordLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.passwordLabel.Name = "passwordLabel";
		resources.ApplyResources(this.passwordTextBox, "passwordTextBox");
		this.passwordTextBox.Name = "passwordTextBox";
		this.passwordTextBox.UseSystemPasswordChar = true;
		this.passwordTextBox.Leave += new System.EventHandler(SetPassword);
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.loginGroupBox);
		base.Controls.Add(this.dataSourceGroupBox);
		this.MinimumSize = new System.Drawing.Size(350, 215);
		base.Name = "OdbcConnectionUIControl";
		this.dataSourceGroupBox.ResumeLayout(false);
		this.dataSourceGroupBox.PerformLayout();
		this.connectionStringTableLayoutPanel.ResumeLayout(false);
		this.connectionStringTableLayoutPanel.PerformLayout();
		this.dataSourceNameTableLayoutPanel.ResumeLayout(false);
		this.dataSourceNameTableLayoutPanel.PerformLayout();
		this.loginGroupBox.ResumeLayout(false);
		this.loginGroupBox.PerformLayout();
		this.loginTableLayoutPanel.ResumeLayout(false);
		this.loginTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
	}
}
