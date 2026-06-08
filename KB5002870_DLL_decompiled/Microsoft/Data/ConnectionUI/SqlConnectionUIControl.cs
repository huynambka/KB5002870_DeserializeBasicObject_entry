using System;
using System.ComponentModel;
using System.Data;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

public class SqlConnectionUIControl : UserControl, IDataConnectionUIControl
{
	private class ControlProperties
	{
		private IDataConnectionProperties _properties;

		public string Provider
		{
			get
			{
				if (_properties is OleDBSqlConnectionProperties)
				{
					return _properties["Provider"] as string;
				}
				return null;
			}
		}

		public string ServerName
		{
			get
			{
				return _properties[ServerNameProperty] as string;
			}
			set
			{
				if (value != null && value.Trim().Length > 0)
				{
					_properties[ServerNameProperty] = value.Trim();
				}
				else
				{
					_properties.Reset(ServerNameProperty);
				}
			}
		}

		public bool UseWindowsAuthentication
		{
			get
			{
				if (_properties is SqlConnectionProperties)
				{
					return (bool)_properties["Integrated Security"];
				}
				if (_properties is OleDBConnectionProperties)
				{
					if (_properties.Contains("Integrated Security") && _properties["Integrated Security"] is string)
					{
						return (_properties["Integrated Security"] as string).Equals("SSPI", StringComparison.OrdinalIgnoreCase);
					}
					return false;
				}
				if (_properties is OdbcConnectionProperties)
				{
					if (_properties.Contains("Trusted_Connection") && _properties["Trusted_Connection"] is string)
					{
						return (_properties["Trusted_Connection"] as string).Equals("Yes", StringComparison.OrdinalIgnoreCase);
					}
					return false;
				}
				return false;
			}
			set
			{
				if (_properties is SqlConnectionProperties)
				{
					if (value)
					{
						_properties["Integrated Security"] = value;
					}
					else
					{
						_properties.Reset("Integrated Security");
					}
				}
				if (_properties is OleDBConnectionProperties)
				{
					if (value)
					{
						_properties["Integrated Security"] = "SSPI";
					}
					else
					{
						_properties.Reset("Integrated Security");
					}
				}
				if (_properties is OdbcConnectionProperties)
				{
					if (value)
					{
						_properties["Trusted_Connection"] = "Yes";
					}
					else
					{
						_properties.Remove("Trusted_Connection");
					}
				}
			}
		}

		public string UserName
		{
			get
			{
				return _properties[UserNameProperty] as string;
			}
			set
			{
				if (value != null && value.Trim().Length > 0)
				{
					_properties[UserNameProperty] = value.Trim();
				}
				else
				{
					_properties.Reset(UserNameProperty);
				}
			}
		}

		public string Password
		{
			get
			{
				return _properties[PasswordProperty] as string;
			}
			set
			{
				if (value != null && value.Length > 0)
				{
					_properties[PasswordProperty] = value;
				}
				else
				{
					_properties.Reset(PasswordProperty);
				}
			}
		}

		public bool SavePassword
		{
			get
			{
				if (_properties is OdbcConnectionProperties)
				{
					return false;
				}
				return (bool)_properties["Persist Security Info"];
			}
			set
			{
				if (value)
				{
					_properties["Persist Security Info"] = value;
				}
				else
				{
					_properties.Reset("Persist Security Info");
				}
			}
		}

		public string DatabaseName
		{
			get
			{
				return _properties[DatabaseNameProperty] as string;
			}
			set
			{
				if (value != null && value.Trim().Length > 0)
				{
					_properties[DatabaseNameProperty] = value.Trim();
				}
				else
				{
					_properties.Reset(DatabaseNameProperty);
				}
			}
		}

		public string DatabaseFile
		{
			get
			{
				return _properties[DatabaseFileProperty] as string;
			}
			set
			{
				if (value != null && value.Trim().Length > 0)
				{
					_properties[DatabaseFileProperty] = value.Trim();
				}
				else
				{
					_properties.Reset(DatabaseFileProperty);
				}
			}
		}

		public string LogicalDatabaseName
		{
			get
			{
				return DatabaseName;
			}
			set
			{
				DatabaseName = value;
			}
		}

		private string ServerNameProperty
		{
			get
			{
				if (!(_properties is SqlConnectionProperties))
				{
					if (!(_properties is OleDBConnectionProperties))
					{
						if (!(_properties is OdbcConnectionProperties))
						{
							return null;
						}
						return "SERVER";
					}
					return "Data Source";
				}
				return "Data Source";
			}
		}

		private string UserNameProperty
		{
			get
			{
				if (!(_properties is SqlConnectionProperties))
				{
					if (!(_properties is OleDBConnectionProperties))
					{
						if (!(_properties is OdbcConnectionProperties))
						{
							return null;
						}
						return "UID";
					}
					return "User ID";
				}
				return "User ID";
			}
		}

		private string PasswordProperty
		{
			get
			{
				if (!(_properties is SqlConnectionProperties))
				{
					if (!(_properties is OleDBConnectionProperties))
					{
						if (!(_properties is OdbcConnectionProperties))
						{
							return null;
						}
						return "PWD";
					}
					return "Password";
				}
				return "Password";
			}
		}

		private string DatabaseNameProperty
		{
			get
			{
				if (!(_properties is SqlConnectionProperties))
				{
					if (!(_properties is OleDBConnectionProperties))
					{
						if (!(_properties is OdbcConnectionProperties))
						{
							return null;
						}
						return "DATABASE";
					}
					return "Initial Catalog";
				}
				return "Initial Catalog";
			}
		}

		private string DatabaseFileProperty
		{
			get
			{
				if (!(_properties is SqlConnectionProperties))
				{
					if (!(_properties is OleDBConnectionProperties))
					{
						if (!(_properties is OdbcConnectionProperties))
						{
							return null;
						}
						return "AttachDBFileName";
					}
					return "Initial File Name";
				}
				return "AttachDbFilename";
			}
		}

		public ControlProperties(IDataConnectionProperties properties)
		{
			_properties = properties;
		}

		public IDbConnection GetBasicConnection()
		{
			IDbConnection result = null;
			string text = string.Empty;
			if (_properties is SqlConnectionProperties || _properties is OleDBConnectionProperties)
			{
				if (_properties is OleDBConnectionProperties)
				{
					text = text + "Provider=" + _properties["Provider"].ToString() + ";";
				}
				text = text + "Data Source='" + ServerName.Replace("'", "''") + "';";
				if (UseWindowsAuthentication)
				{
					text = text + "Integrated Security=" + _properties["Integrated Security"].ToString() + ";";
				}
				else
				{
					text = text + "User ID='" + UserName.Replace("'", "''") + "';";
					text = text + "Password='" + Password.Replace("'", "''") + "';";
				}
				if (_properties is SqlConnectionProperties)
				{
					text += "Pooling=False;";
				}
			}
			if (_properties is OdbcConnectionProperties)
			{
				text += "DRIVER={SQL Server};";
				text = text + "SERVER={" + ServerName.Replace("}", "}}") + "};";
				if (UseWindowsAuthentication)
				{
					text += "Trusted_Connection=Yes;";
				}
				else
				{
					text = text + "UID={" + UserName.Replace("}", "}}") + "};";
					text = text + "PWD={" + Password.Replace("}", "}}") + "};";
				}
			}
			if (_properties is SqlConnectionProperties)
			{
				result = new SqlConnection(text);
			}
			if (_properties is OleDBConnectionProperties)
			{
				result = new OleDbConnection(text);
			}
			if (_properties is OdbcConnectionProperties)
			{
				result = new OdbcConnection(text);
			}
			return result;
		}
	}

	private bool _loading;

	private object[] _servers;

	private object[] _databases;

	private Thread _uiThread;

	private Thread _serverEnumerationThread;

	private Thread _databaseEnumerationThread;

	private string currentOleDBProvider;

	private ControlProperties _controlProperties;

	private IContainer components;

	private Label serverLabel;

	private TableLayoutPanel serverTableLayoutPanel;

	private ComboBox serverComboBox;

	private Button refreshButton;

	private GroupBox logonGroupBox;

	private RadioButton windowsAuthenticationRadioButton;

	private RadioButton sqlAuthenticationRadioButton;

	private TableLayoutPanel loginTableLayoutPanel;

	private Label userNameLabel;

	private TextBox userNameTextBox;

	private Label passwordLabel;

	private TextBox passwordTextBox;

	private CheckBox savePasswordCheckBox;

	private GroupBox databaseGroupBox;

	private RadioButton selectDatabaseRadioButton;

	private ComboBox selectDatabaseComboBox;

	private RadioButton attachDatabaseRadioButton;

	private TableLayoutPanel attachDatabaseTableLayoutPanel;

	private TextBox attachDatabaseTextBox;

	private Button browseButton;

	private Label logicalDatabaseNameLabel;

	private TextBox logicalDatabaseNameTextBox;

	private ControlProperties Properties => _controlProperties;

	public SqlConnectionUIControl()
	{
		InitializeComponent();
		RightToLeft = RightToLeft.Inherit;
		selectDatabaseComboBox.AccessibleName = TextWithoutMnemonics(selectDatabaseRadioButton.Text);
		attachDatabaseTextBox.AccessibleName = TextWithoutMnemonics(attachDatabaseRadioButton.Text);
		_uiThread = Thread.CurrentThread;
	}

	public void Initialize(IDataConnectionProperties connectionProperties)
	{
		if (connectionProperties == null)
		{
			throw new ArgumentNullException("connectionProperties");
		}
		if (!(connectionProperties is SqlConnectionProperties) && !(connectionProperties is OleDBSqlConnectionProperties))
		{
			throw new ArgumentException(SR.GetString("SqlConnectionUIControl_InvalidConnectionProperties"));
		}
		if (connectionProperties is OleDBSqlConnectionProperties)
		{
			currentOleDBProvider = connectionProperties["Provider"] as string;
		}
		if (connectionProperties is OdbcConnectionProperties)
		{
			savePasswordCheckBox.Enabled = false;
		}
		_controlProperties = new ControlProperties(connectionProperties);
	}

	public void LoadProperties()
	{
		_loading = true;
		if (currentOleDBProvider != Properties.Provider)
		{
			selectDatabaseComboBox.Items.Clear();
			currentOleDBProvider = Properties.Provider;
		}
		serverComboBox.Text = Properties.ServerName;
		if (Properties.UseWindowsAuthentication)
		{
			windowsAuthenticationRadioButton.Checked = true;
		}
		else
		{
			sqlAuthenticationRadioButton.Checked = true;
		}
		userNameTextBox.Text = Properties.UserName;
		passwordTextBox.Text = Properties.Password;
		savePasswordCheckBox.Checked = Properties.SavePassword;
		if (Properties.DatabaseFile == null || Properties.DatabaseFile.Length == 0)
		{
			selectDatabaseRadioButton.Checked = true;
			selectDatabaseComboBox.Text = Properties.DatabaseName;
			attachDatabaseTextBox.Text = null;
			logicalDatabaseNameTextBox.Text = null;
		}
		else
		{
			attachDatabaseRadioButton.Checked = true;
			selectDatabaseComboBox.Text = null;
			attachDatabaseTextBox.Text = Properties.DatabaseFile;
			logicalDatabaseNameTextBox.Text = Properties.LogicalDatabaseName;
		}
		_loading = false;
	}

	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);
		if (base.ParentForm != null && base.ParentForm.RightToLeftLayout && RightToLeft == RightToLeft.Yes)
		{
			LayoutUtils.MirrorControl(serverLabel, serverTableLayoutPanel);
			LayoutUtils.MirrorControl(windowsAuthenticationRadioButton);
			LayoutUtils.MirrorControl(sqlAuthenticationRadioButton);
			LayoutUtils.MirrorControl(loginTableLayoutPanel);
			LayoutUtils.MirrorControl(selectDatabaseRadioButton);
			LayoutUtils.MirrorControl(selectDatabaseComboBox);
			LayoutUtils.MirrorControl(attachDatabaseRadioButton);
			LayoutUtils.MirrorControl(attachDatabaseTableLayoutPanel);
			LayoutUtils.MirrorControl(logicalDatabaseNameLabel);
			LayoutUtils.MirrorControl(logicalDatabaseNameTextBox);
		}
		else
		{
			LayoutUtils.UnmirrorControl(logicalDatabaseNameTextBox);
			LayoutUtils.UnmirrorControl(logicalDatabaseNameLabel);
			LayoutUtils.UnmirrorControl(attachDatabaseTableLayoutPanel);
			LayoutUtils.UnmirrorControl(attachDatabaseRadioButton);
			LayoutUtils.UnmirrorControl(selectDatabaseComboBox);
			LayoutUtils.UnmirrorControl(selectDatabaseRadioButton);
			LayoutUtils.UnmirrorControl(loginTableLayoutPanel);
			LayoutUtils.UnmirrorControl(sqlAuthenticationRadioButton);
			LayoutUtils.UnmirrorControl(windowsAuthenticationRadioButton);
			LayoutUtils.UnmirrorControl(serverLabel, serverTableLayoutPanel);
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
		if (base.ActiveControl == selectDatabaseRadioButton && (keyData & Keys.KeyCode) == Keys.Down)
		{
			attachDatabaseRadioButton.Focus();
			return true;
		}
		if (base.ActiveControl == attachDatabaseRadioButton && (keyData & Keys.KeyCode) == Keys.Down)
		{
			selectDatabaseRadioButton.Focus();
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

	private void HandleComboBoxDownKey(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Down)
		{
			if (sender == serverComboBox)
			{
				EnumerateServers(sender, e);
			}
			if (sender == selectDatabaseComboBox)
			{
				EnumerateDatabases(sender, e);
			}
		}
	}

	private void EnumerateServers(object sender, EventArgs e)
	{
		if (serverComboBox.Items.Count != 0)
		{
			return;
		}
		Cursor current = Cursor.Current;
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			if (_serverEnumerationThread == null || _serverEnumerationThread.ThreadState == ThreadState.Stopped)
			{
				EnumerateServers();
			}
			else if (_serverEnumerationThread.ThreadState == ThreadState.Running)
			{
				_serverEnumerationThread.Join();
				PopulateServerComboBox();
			}
		}
		finally
		{
			Cursor.Current = current;
		}
	}

	private void SetServer(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties.ServerName = serverComboBox.Text;
			if (serverComboBox.Items.Count == 0 && _serverEnumerationThread == null)
			{
				_serverEnumerationThread = new Thread(EnumerateServers);
				_serverEnumerationThread.Start();
			}
		}
		SetDatabaseGroupBoxStatus(sender, e);
		selectDatabaseComboBox.Items.Clear();
	}

	private void RefreshServers(object sender, EventArgs e)
	{
		serverComboBox.Items.Clear();
		EnumerateServers(sender, e);
	}

	private void SetAuthenticationOption(object sender, EventArgs e)
	{
		if (windowsAuthenticationRadioButton.Checked)
		{
			if (!_loading)
			{
				Properties.UseWindowsAuthentication = true;
				Properties.UserName = null;
				Properties.Password = null;
				Properties.SavePassword = false;
			}
			loginTableLayoutPanel.Enabled = false;
		}
		else
		{
			if (!_loading)
			{
				Properties.UseWindowsAuthentication = false;
				SetUserName(sender, e);
				SetPassword(sender, e);
				SetSavePassword(sender, e);
			}
			loginTableLayoutPanel.Enabled = true;
		}
		SetDatabaseGroupBoxStatus(sender, e);
		selectDatabaseComboBox.Items.Clear();
	}

	private void SetUserName(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties.UserName = userNameTextBox.Text;
		}
		SetDatabaseGroupBoxStatus(sender, e);
		selectDatabaseComboBox.Items.Clear();
	}

	private void SetPassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties.Password = passwordTextBox.Text;
			passwordTextBox.Text = passwordTextBox.Text;
		}
		selectDatabaseComboBox.Items.Clear();
	}

	private void SetSavePassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties.SavePassword = savePasswordCheckBox.Checked;
		}
	}

	private void SetDatabaseGroupBoxStatus(object sender, EventArgs e)
	{
		if (serverComboBox.Text.Trim().Length > 0 && (windowsAuthenticationRadioButton.Checked || userNameTextBox.Text.Trim().Length > 0))
		{
			databaseGroupBox.Enabled = true;
		}
		else
		{
			databaseGroupBox.Enabled = false;
		}
	}

	private void SetDatabaseOption(object sender, EventArgs e)
	{
		if (selectDatabaseRadioButton.Checked)
		{
			SetDatabase(sender, e);
			SetAttachDatabase(sender, e);
			selectDatabaseComboBox.Enabled = true;
			attachDatabaseTableLayoutPanel.Enabled = false;
			logicalDatabaseNameLabel.Enabled = false;
			logicalDatabaseNameTextBox.Enabled = false;
		}
		else
		{
			SetAttachDatabase(sender, e);
			SetLogicalFilename(sender, e);
			selectDatabaseComboBox.Enabled = false;
			attachDatabaseTableLayoutPanel.Enabled = true;
			logicalDatabaseNameLabel.Enabled = true;
			logicalDatabaseNameTextBox.Enabled = true;
		}
	}

	private void SetDatabase(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties.DatabaseName = selectDatabaseComboBox.Text;
			if (selectDatabaseComboBox.Items.Count == 0 && _databaseEnumerationThread == null)
			{
				_databaseEnumerationThread = new Thread(EnumerateDatabases);
				_databaseEnumerationThread.Start();
			}
		}
	}

	private void EnumerateDatabases(object sender, EventArgs e)
	{
		if (selectDatabaseComboBox.Items.Count != 0)
		{
			return;
		}
		Cursor current = Cursor.Current;
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			if (_databaseEnumerationThread == null || _databaseEnumerationThread.ThreadState == ThreadState.Stopped)
			{
				EnumerateDatabases();
			}
			else if (_databaseEnumerationThread.ThreadState == ThreadState.Running)
			{
				_databaseEnumerationThread.Join();
				PopulateDatabaseComboBox();
			}
		}
		finally
		{
			Cursor.Current = current;
		}
	}

	private void SetAttachDatabase(object sender, EventArgs e)
	{
		if (!_loading)
		{
			if (selectDatabaseRadioButton.Checked)
			{
				Properties.DatabaseFile = null;
			}
			else
			{
				Properties.DatabaseFile = attachDatabaseTextBox.Text;
			}
		}
	}

	private void SetLogicalFilename(object sender, EventArgs e)
	{
		if (!_loading)
		{
			if (selectDatabaseRadioButton.Checked)
			{
				Properties.LogicalDatabaseName = null;
			}
			else
			{
				Properties.LogicalDatabaseName = logicalDatabaseNameTextBox.Text;
			}
		}
	}

	private void Browse(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = SR.GetString("SqlConnectionUIControl_BrowseFileTitle");
		openFileDialog.Multiselect = false;
		openFileDialog.RestoreDirectory = true;
		openFileDialog.Filter = SR.GetString("SqlConnectionUIControl_BrowseFileFilter");
		openFileDialog.DefaultExt = SR.GetString("SqlConnectionUIControl_BrowseFileDefaultExt");
		if (base.Container != null)
		{
			base.Container.Add(openFileDialog);
		}
		try
		{
			DialogResult dialogResult = openFileDialog.ShowDialog(base.ParentForm);
			if (dialogResult == DialogResult.OK)
			{
				attachDatabaseTextBox.Text = openFileDialog.FileName.Trim();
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

	private void TrimControlText(object sender, EventArgs e)
	{
		Control control = sender as Control;
		control.Text = control.Text.Trim();
	}

	private void EnumerateServers()
	{
		DataTable dataTable = null;
		try
		{
			dataTable = SqlDataSourceEnumerator.Instance.GetDataSources();
		}
		catch
		{
			dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
		}
		_servers = new object[dataTable.Rows.Count];
		for (int i = 0; i < _servers.Length; i++)
		{
			string text = dataTable.Rows[i]["ServerName"].ToString();
			string text2 = dataTable.Rows[i]["InstanceName"].ToString();
			if (text2.Length == 0)
			{
				_servers[i] = text;
			}
			else
			{
				_servers[i] = text + "\\" + text2;
			}
		}
		Array.Sort(_servers);
		if (Thread.CurrentThread == _uiThread)
		{
			PopulateServerComboBox();
		}
		else if (base.IsHandleCreated)
		{
			BeginInvoke(new ThreadStart(PopulateServerComboBox));
		}
	}

	private void PopulateServerComboBox()
	{
		if (serverComboBox.Items.Count == 0)
		{
			if (_servers.Length > 0)
			{
				serverComboBox.Items.AddRange(_servers);
			}
			else
			{
				serverComboBox.Items.Add(string.Empty);
			}
		}
	}

	private void EnumerateDatabases()
	{
		DataTable dataTable = null;
		IDbConnection dbConnection = null;
		IDataReader dataReader = null;
		try
		{
			dbConnection = Properties.GetBasicConnection();
			IDbCommand dbCommand = dbConnection.CreateCommand();
			dbCommand.CommandText = "SELECT name FROM master.dbo.sysdatabases WHERE HAS_DBACCESS(name) = 1 ORDER BY name";
			dbConnection.Open();
			dataReader = dbCommand.ExecuteReader();
			dataTable = new DataTable();
			dataTable.Locale = CultureInfo.CurrentCulture;
			dataTable.Load(dataReader);
		}
		catch
		{
			dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
		}
		finally
		{
			dataReader?.Dispose();
			dbConnection?.Dispose();
		}
		_databases = new object[dataTable.Rows.Count];
		for (int i = 0; i < _databases.Length; i++)
		{
			_databases[i] = dataTable.Rows[i]["name"];
		}
		if (Thread.CurrentThread == _uiThread)
		{
			PopulateDatabaseComboBox();
		}
		else if (base.IsHandleCreated)
		{
			BeginInvoke(new ThreadStart(PopulateDatabaseComboBox));
		}
	}

	private void PopulateDatabaseComboBox()
	{
		if (selectDatabaseComboBox.Items.Count == 0)
		{
			if (_databases.Length > 0)
			{
				selectDatabaseComboBox.Items.AddRange(_databases);
			}
			else
			{
				selectDatabaseComboBox.Items.Add(string.Empty);
			}
		}
		_databaseEnumerationThread = null;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.SqlConnectionUIControl));
		this.serverLabel = new System.Windows.Forms.Label();
		this.serverTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.serverComboBox = new System.Windows.Forms.ComboBox();
		this.refreshButton = new System.Windows.Forms.Button();
		this.logonGroupBox = new System.Windows.Forms.GroupBox();
		this.loginTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.userNameLabel = new System.Windows.Forms.Label();
		this.userNameTextBox = new System.Windows.Forms.TextBox();
		this.passwordLabel = new System.Windows.Forms.Label();
		this.passwordTextBox = new System.Windows.Forms.TextBox();
		this.savePasswordCheckBox = new System.Windows.Forms.CheckBox();
		this.sqlAuthenticationRadioButton = new System.Windows.Forms.RadioButton();
		this.windowsAuthenticationRadioButton = new System.Windows.Forms.RadioButton();
		this.databaseGroupBox = new System.Windows.Forms.GroupBox();
		this.logicalDatabaseNameTextBox = new System.Windows.Forms.TextBox();
		this.logicalDatabaseNameLabel = new System.Windows.Forms.Label();
		this.attachDatabaseTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.attachDatabaseTextBox = new System.Windows.Forms.TextBox();
		this.browseButton = new System.Windows.Forms.Button();
		this.attachDatabaseRadioButton = new System.Windows.Forms.RadioButton();
		this.selectDatabaseComboBox = new System.Windows.Forms.ComboBox();
		this.selectDatabaseRadioButton = new System.Windows.Forms.RadioButton();
		this.serverTableLayoutPanel.SuspendLayout();
		this.logonGroupBox.SuspendLayout();
		this.loginTableLayoutPanel.SuspendLayout();
		this.databaseGroupBox.SuspendLayout();
		this.attachDatabaseTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.serverLabel, "serverLabel");
		this.serverLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.serverLabel.Name = "serverLabel";
		resources.ApplyResources(this.serverTableLayoutPanel, "serverTableLayoutPanel");
		this.serverTableLayoutPanel.Controls.Add(this.serverComboBox, 0, 0);
		this.serverTableLayoutPanel.Controls.Add(this.refreshButton, 1, 0);
		this.serverTableLayoutPanel.Name = "serverTableLayoutPanel";
		resources.ApplyResources(this.serverComboBox, "serverComboBox");
		this.serverComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
		this.serverComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.serverComboBox.FormattingEnabled = true;
		this.serverComboBox.Name = "serverComboBox";
		this.serverComboBox.Leave += new System.EventHandler(TrimControlText);
		this.serverComboBox.TextChanged += new System.EventHandler(SetServer);
		this.serverComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(HandleComboBoxDownKey);
		this.serverComboBox.DropDown += new System.EventHandler(EnumerateServers);
		resources.ApplyResources(this.refreshButton, "refreshButton");
		this.refreshButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.refreshButton.Name = "refreshButton";
		this.refreshButton.Click += new System.EventHandler(RefreshServers);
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
		resources.ApplyResources(this.databaseGroupBox, "databaseGroupBox");
		this.databaseGroupBox.Controls.Add(this.logicalDatabaseNameTextBox);
		this.databaseGroupBox.Controls.Add(this.logicalDatabaseNameLabel);
		this.databaseGroupBox.Controls.Add(this.attachDatabaseTableLayoutPanel);
		this.databaseGroupBox.Controls.Add(this.attachDatabaseRadioButton);
		this.databaseGroupBox.Controls.Add(this.selectDatabaseComboBox);
		this.databaseGroupBox.Controls.Add(this.selectDatabaseRadioButton);
		this.databaseGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.databaseGroupBox.Name = "databaseGroupBox";
		this.databaseGroupBox.TabStop = false;
		resources.ApplyResources(this.logicalDatabaseNameTextBox, "logicalDatabaseNameTextBox");
		this.logicalDatabaseNameTextBox.Name = "logicalDatabaseNameTextBox";
		this.logicalDatabaseNameTextBox.Leave += new System.EventHandler(TrimControlText);
		this.logicalDatabaseNameTextBox.TextChanged += new System.EventHandler(SetLogicalFilename);
		resources.ApplyResources(this.logicalDatabaseNameLabel, "logicalDatabaseNameLabel");
		this.logicalDatabaseNameLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.logicalDatabaseNameLabel.Name = "logicalDatabaseNameLabel";
		resources.ApplyResources(this.attachDatabaseTableLayoutPanel, "attachDatabaseTableLayoutPanel");
		this.attachDatabaseTableLayoutPanel.Controls.Add(this.attachDatabaseTextBox, 0, 0);
		this.attachDatabaseTableLayoutPanel.Controls.Add(this.browseButton, 1, 0);
		this.attachDatabaseTableLayoutPanel.Name = "attachDatabaseTableLayoutPanel";
		resources.ApplyResources(this.attachDatabaseTextBox, "attachDatabaseTextBox");
		this.attachDatabaseTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.attachDatabaseTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
		this.attachDatabaseTextBox.Name = "attachDatabaseTextBox";
		this.attachDatabaseTextBox.Leave += new System.EventHandler(TrimControlText);
		this.attachDatabaseTextBox.TextChanged += new System.EventHandler(SetAttachDatabase);
		resources.ApplyResources(this.browseButton, "browseButton");
		this.browseButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.browseButton.Name = "browseButton";
		this.browseButton.Click += new System.EventHandler(Browse);
		resources.ApplyResources(this.attachDatabaseRadioButton, "attachDatabaseRadioButton");
		this.attachDatabaseRadioButton.Name = "attachDatabaseRadioButton";
		this.attachDatabaseRadioButton.CheckedChanged += new System.EventHandler(SetDatabaseOption);
		resources.ApplyResources(this.selectDatabaseComboBox, "selectDatabaseComboBox");
		this.selectDatabaseComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
		this.selectDatabaseComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.selectDatabaseComboBox.FormattingEnabled = true;
		this.selectDatabaseComboBox.Name = "selectDatabaseComboBox";
		this.selectDatabaseComboBox.Leave += new System.EventHandler(TrimControlText);
		this.selectDatabaseComboBox.TextChanged += new System.EventHandler(SetDatabase);
		this.selectDatabaseComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(HandleComboBoxDownKey);
		this.selectDatabaseComboBox.DropDown += new System.EventHandler(EnumerateDatabases);
		resources.ApplyResources(this.selectDatabaseRadioButton, "selectDatabaseRadioButton");
		this.selectDatabaseRadioButton.Name = "selectDatabaseRadioButton";
		this.selectDatabaseRadioButton.CheckedChanged += new System.EventHandler(SetDatabaseOption);
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.databaseGroupBox);
		base.Controls.Add(this.logonGroupBox);
		base.Controls.Add(this.serverTableLayoutPanel);
		base.Controls.Add(this.serverLabel);
		this.MinimumSize = new System.Drawing.Size(350, 360);
		base.Name = "SqlConnectionUIControl";
		this.serverTableLayoutPanel.ResumeLayout(false);
		this.serverTableLayoutPanel.PerformLayout();
		this.logonGroupBox.ResumeLayout(false);
		this.logonGroupBox.PerformLayout();
		this.loginTableLayoutPanel.ResumeLayout(false);
		this.loginTableLayoutPanel.PerformLayout();
		this.databaseGroupBox.ResumeLayout(false);
		this.databaseGroupBox.PerformLayout();
		this.attachDatabaseTableLayoutPanel.ResumeLayout(false);
		this.attachDatabaseTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
