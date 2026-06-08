using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.Win32;

namespace Microsoft.Data.ConnectionUI;

public class OleDBConnectionUIControl : UserControl, IDataConnectionUIControl
{
	private struct ProviderStruct
	{
		private string _progId;

		private string _description;

		public string ProgId => _progId;

		public string Description => _description;

		public ProviderStruct(string progId, string description)
		{
			_progId = progId;
			_description = description;
		}

		public override string ToString()
		{
			return _description;
		}
	}

	private bool _loading;

	private object[] _catalogs;

	private Thread _uiThread;

	private Thread _catalogEnumerationThread;

	private IDataConnectionProperties _connectionProperties;

	private IContainer components;

	private Label providerLabel;

	private TableLayoutPanel providerTableLayoutPanel;

	private ComboBox providerComboBox;

	private Button dataLinksButton;

	private GroupBox dataSourceGroupBox;

	private TableLayoutPanel dataSourceTableLayoutPanel;

	private Label dataSourceLabel;

	private TextBox dataSourceTextBox;

	private Label locationLabel;

	private TextBox locationTextBox;

	private GroupBox logonGroupBox;

	private RadioButton integratedSecurityRadioButton;

	private RadioButton nativeSecurityRadioButton;

	private TableLayoutPanel loginTableLayoutPanel;

	private TableLayoutPanel subLoginTableLayoutPanel;

	private Label userNameLabel;

	private TextBox userNameTextBox;

	private Label passwordLabel;

	private TextBox passwordTextBox;

	private TableLayoutPanel subSubLoginTableLayoutPanel;

	private CheckBox blankPasswordCheckBox;

	private CheckBox allowSavingPasswordCheckBox;

	private Label initialCatalogLabel;

	private ComboBox initialCatalogComboBox;

	private IDataConnectionProperties Properties => _connectionProperties;

	public OleDBConnectionUIControl()
	{
		InitializeComponent();
		RightToLeft = RightToLeft.Inherit;
	}

	public void Initialize(IDataConnectionProperties connectionProperties)
	{
		Initialize(connectionProperties, disableProviderSelection: false);
	}

	public void Initialize(IDataConnectionProperties connectionProperties, bool disableProviderSelection)
	{
		if (!(connectionProperties is OleDBConnectionProperties))
		{
			throw new ArgumentException(SR.GetString("OleDBConnectionUIControl_InvalidConnectionProperties"));
		}
		EnumerateProviders();
		providerComboBox.Enabled = !disableProviderSelection;
		dataLinksButton.Enabled = false;
		dataSourceGroupBox.Enabled = false;
		logonGroupBox.Enabled = false;
		initialCatalogLabel.Enabled = false;
		initialCatalogComboBox.Enabled = false;
		_connectionProperties = connectionProperties;
	}

	public void LoadProperties()
	{
		_loading = true;
		if (Properties["Provider"] is string { Length: >0 } text)
		{
			object obj = null;
			foreach (ProviderStruct item in providerComboBox.Items)
			{
				if (item.ProgId.Equals(text))
				{
					obj = item;
					break;
				}
				if (item.ProgId.StartsWith(text + ".", StringComparison.OrdinalIgnoreCase) && (obj == null || item.ProgId.CompareTo(((ProviderStruct)obj).ProgId) > 0))
				{
					obj = item;
				}
			}
			providerComboBox.SelectedItem = obj;
		}
		else
		{
			providerComboBox.SelectedItem = null;
		}
		if (Properties.Contains("Data Source") && Properties["Data Source"] is string)
		{
			dataSourceTextBox.Text = Properties["Data Source"] as string;
		}
		else
		{
			dataSourceTextBox.Text = null;
		}
		if (Properties.Contains("Location") && Properties["Location"] is string)
		{
			locationTextBox.Text = Properties["Location"] as string;
		}
		else
		{
			locationTextBox.Text = null;
		}
		if (Properties.Contains("Integrated Security") && Properties["Integrated Security"] is string && (Properties["Integrated Security"] as string).Length > 0)
		{
			integratedSecurityRadioButton.Checked = true;
		}
		else
		{
			nativeSecurityRadioButton.Checked = true;
		}
		if (Properties.Contains("User ID") && Properties["User ID"] is string)
		{
			userNameTextBox.Text = Properties["User ID"] as string;
		}
		else
		{
			userNameTextBox.Text = null;
		}
		if (Properties.Contains("Password") && Properties["Password"] is string)
		{
			passwordTextBox.Text = Properties["Password"] as string;
			blankPasswordCheckBox.Checked = passwordTextBox.Text.Length == 0;
		}
		else
		{
			passwordTextBox.Text = null;
			blankPasswordCheckBox.Checked = false;
		}
		if (Properties.Contains("Persist Security Info") && Properties["Persist Security Info"] is bool)
		{
			allowSavingPasswordCheckBox.Checked = (bool)Properties["Persist Security Info"];
		}
		else
		{
			allowSavingPasswordCheckBox.Checked = false;
		}
		if (Properties.Contains("Initial Catalog") && Properties["Initial Catalog"] is string)
		{
			initialCatalogComboBox.Text = Properties["Initial Catalog"] as string;
		}
		else
		{
			initialCatalogComboBox.Text = null;
		}
		_loading = false;
	}

	public override Size GetPreferredSize(Size proposedSize)
	{
		Size result = base.GetPreferredSize(proposedSize);
		int num = logonGroupBox.Padding.Left + loginTableLayoutPanel.Margin.Left + blankPasswordCheckBox.Margin.Left + blankPasswordCheckBox.Width + blankPasswordCheckBox.Margin.Right + allowSavingPasswordCheckBox.Margin.Left + allowSavingPasswordCheckBox.Width + allowSavingPasswordCheckBox.Margin.Right + loginTableLayoutPanel.Margin.Right + logonGroupBox.Padding.Right;
		if (num > result.Width)
		{
			result = new Size(num, result.Height);
		}
		return result;
	}

	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);
		if (base.ParentForm != null && base.ParentForm.RightToLeftLayout && RightToLeft == RightToLeft.Yes)
		{
			LayoutUtils.MirrorControl(providerLabel, providerTableLayoutPanel);
			LayoutUtils.MirrorControl(integratedSecurityRadioButton);
			LayoutUtils.MirrorControl(nativeSecurityRadioButton);
			LayoutUtils.MirrorControl(loginTableLayoutPanel);
			LayoutUtils.MirrorControl(initialCatalogLabel, initialCatalogComboBox);
		}
		else
		{
			LayoutUtils.UnmirrorControl(initialCatalogLabel, initialCatalogComboBox);
			LayoutUtils.UnmirrorControl(loginTableLayoutPanel);
			LayoutUtils.UnmirrorControl(nativeSecurityRadioButton);
			LayoutUtils.UnmirrorControl(integratedSecurityRadioButton);
			LayoutUtils.UnmirrorControl(providerLabel, providerTableLayoutPanel);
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

	private void EnumerateProviders()
	{
		Cursor current = Cursor.Current;
		OleDbDataReader oleDbDataReader = null;
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			oleDbDataReader = OleDbEnumerator.GetEnumerator(Type.GetTypeFromCLSID(NativeMethods.CLSID_OLEDB_ENUMERATOR));
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			while (oleDbDataReader.Read())
			{
				int @int = oleDbDataReader.GetInt32(oleDbDataReader.GetOrdinal("SOURCES_TYPE"));
				if (@int == 1 || @int == 3)
				{
					string key = oleDbDataReader["SOURCES_CLSID"].ToString();
					string value = oleDbDataReader["SOURCES_DESCRIPTION"].ToString();
					dictionary[key] = value;
				}
			}
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(dictionary.Count);
			RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("CLSID");
			using (registryKey)
			{
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					RegistryKey registryKey2 = registryKey.OpenSubKey(item.Key + "\\ProgID");
					if (registryKey2 == null)
					{
						continue;
					}
					using (registryKey2)
					{
						if (registryKey.OpenSubKey(item.Key + "\\ProgID").GetValue(null) is string text && !text.Equals("MSDASQL", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("MSDASQL.", StringComparison.OrdinalIgnoreCase) && !text.Equals("Microsoft OLE DB Provider for ODBC Drivers"))
						{
							dictionary2[text] = item.Key;
						}
					}
				}
			}
			foreach (KeyValuePair<string, string> item2 in dictionary2)
			{
				providerComboBox.Items.Add(new ProviderStruct(item2.Key, dictionary[item2.Value]));
			}
		}
		finally
		{
			oleDbDataReader?.Dispose();
			Cursor.Current = current;
		}
	}

	private void SetProvider(object sender, EventArgs e)
	{
		if (providerComboBox.SelectedItem is ProviderStruct)
		{
			if (!_loading)
			{
				Properties["Provider"] = ((ProviderStruct)providerComboBox.SelectedItem).ProgId;
			}
			foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(Properties))
			{
				if (property.Category.Equals(CategoryAttribute.Default.Category, StringComparison.CurrentCulture))
				{
					Properties.Remove(property.DisplayName);
				}
			}
			dataLinksButton.Enabled = true;
			dataSourceGroupBox.Enabled = true;
			logonGroupBox.Enabled = true;
			loginTableLayoutPanel.Enabled = true;
			initialCatalogLabel.Enabled = true;
			initialCatalogComboBox.Enabled = true;
			dataSourceLabel.Enabled = false;
			dataSourceTextBox.Enabled = false;
			locationLabel.Enabled = false;
			locationTextBox.Enabled = false;
			integratedSecurityRadioButton.Enabled = false;
			nativeSecurityRadioButton.Enabled = false;
			userNameLabel.Enabled = false;
			userNameTextBox.Enabled = false;
			passwordLabel.Enabled = false;
			passwordTextBox.Enabled = false;
			blankPasswordCheckBox.Enabled = false;
			allowSavingPasswordCheckBox.Enabled = false;
			initialCatalogLabel.Enabled = false;
			initialCatalogComboBox.Enabled = false;
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(Properties);
			PropertyDescriptor propertyDescriptor2 = null;
			if ((propertyDescriptor2 = properties["DataSource"]) != null && propertyDescriptor2.IsBrowsable)
			{
				dataSourceLabel.Enabled = true;
				dataSourceTextBox.Enabled = true;
			}
			if ((propertyDescriptor2 = properties["Location"]) != null && propertyDescriptor2.IsBrowsable)
			{
				locationLabel.Enabled = true;
				locationTextBox.Enabled = true;
			}
			dataSourceGroupBox.Enabled = dataSourceTextBox.Enabled || locationTextBox.Enabled;
			if ((propertyDescriptor2 = properties["Integrated Security"]) != null && propertyDescriptor2.IsBrowsable)
			{
				integratedSecurityRadioButton.Enabled = true;
			}
			if ((propertyDescriptor2 = properties["User ID"]) != null && propertyDescriptor2.IsBrowsable)
			{
				userNameLabel.Enabled = true;
				userNameTextBox.Enabled = true;
			}
			if ((propertyDescriptor2 = properties["Password"]) != null && propertyDescriptor2.IsBrowsable)
			{
				passwordLabel.Enabled = true;
				passwordTextBox.Enabled = true;
				blankPasswordCheckBox.Enabled = true;
			}
			if (passwordTextBox.Enabled && (propertyDescriptor2 = properties["PersistSecurityInfo"]) != null && propertyDescriptor2.IsBrowsable)
			{
				allowSavingPasswordCheckBox.Enabled = true;
			}
			loginTableLayoutPanel.Enabled = userNameTextBox.Enabled || passwordTextBox.Enabled;
			nativeSecurityRadioButton.Enabled = loginTableLayoutPanel.Enabled;
			logonGroupBox.Enabled = integratedSecurityRadioButton.Enabled || nativeSecurityRadioButton.Enabled;
			if ((propertyDescriptor2 = properties["Initial Catalog"]) != null && propertyDescriptor2.IsBrowsable)
			{
				initialCatalogLabel.Enabled = true;
				initialCatalogComboBox.Enabled = true;
			}
		}
		else
		{
			if (!_loading)
			{
				Properties["Provider"] = null;
			}
			dataLinksButton.Enabled = false;
			dataSourceGroupBox.Enabled = false;
			logonGroupBox.Enabled = false;
			initialCatalogLabel.Enabled = false;
			initialCatalogComboBox.Enabled = false;
		}
		if (!_loading)
		{
			LoadProperties();
		}
		initialCatalogComboBox.Items.Clear();
	}

	private void SetProviderDropDownWidth(object sender, EventArgs e)
	{
		if (providerComboBox.Items.Count > 0)
		{
			int num = 0;
			using (Graphics dc = Graphics.FromHwnd(providerComboBox.Handle))
			{
				foreach (ProviderStruct item in providerComboBox.Items)
				{
					int num2 = TextRenderer.MeasureText(dc, item.Description, providerComboBox.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.WordBreak).Width;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			providerComboBox.DropDownWidth = num + 3;
			if (providerComboBox.Items.Count > providerComboBox.MaxDropDownItems)
			{
				providerComboBox.DropDownWidth += SystemInformation.VerticalScrollBarWidth;
			}
		}
		else
		{
			providerComboBox.DropDownWidth = providerComboBox.Width;
		}
	}

	private void ShowDataLinks(object sender, EventArgs e)
	{
		try
		{
			Type typeFromCLSID = Type.GetTypeFromCLSID(NativeMethods.CLSID_DataLinks);
			NativeMethods.IDataInitialize dataInitialize = Activator.CreateInstance(typeFromCLSID) as NativeMethods.IDataInitialize;
			object ppDataSource = null;
			dataInitialize.GetDataSource(null, 1, Properties.ToFullString(), ref NativeMethods.IID_IUnknown, ref ppDataSource);
			NativeMethods.IDBPromptInitialize iDBPromptInitialize = (NativeMethods.IDBPromptInitialize)dataInitialize;
			iDBPromptInitialize.PromptDataSource(null, base.ParentForm.Handle, 18, 0, IntPtr.Zero, null, ref NativeMethods.IID_IUnknown, ref ppDataSource);
			string ppwszInitString = null;
			dataInitialize.GetInitializationString(ppDataSource, fIncludePassword: true, out ppwszInitString);
			Properties.Parse(ppwszInitString);
			LoadProperties();
		}
		catch (Exception ex)
		{
			if (!(ex is COMException { ErrorCode: -2147217842 }))
			{
				if (GetService(typeof(IUIService)) is IUIService iUIService)
				{
					iUIService.ShowError(ex);
				}
				else
				{
					RTLAwareMessageBox.Show(null, ex.Message, MessageBoxIcon.Exclamation);
				}
			}
		}
		catch
		{
		}
	}

	private void SetDataSource(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Data Source"] = ((dataSourceTextBox.Text.Trim().Length > 0) ? dataSourceTextBox.Text.Trim() : null);
		}
		initialCatalogComboBox.Items.Clear();
	}

	private void SetLocation(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Location"] = locationTextBox.Text;
		}
		initialCatalogComboBox.Items.Clear();
	}

	private void SetSecurityOption(object sender, EventArgs e)
	{
		if (!_loading)
		{
			if (integratedSecurityRadioButton.Checked)
			{
				Properties["Integrated Security"] = "SSPI";
				Properties.Reset("User ID");
				Properties.Reset("Password");
				Properties.Reset("Persist Security Info");
			}
			else
			{
				Properties.Reset("Integrated Security");
				SetUserName(sender, e);
				SetPassword(sender, e);
				SetBlankPassword(sender, e);
				SetAllowSavingPassword(sender, e);
			}
		}
		loginTableLayoutPanel.Enabled = !integratedSecurityRadioButton.Checked;
		initialCatalogComboBox.Items.Clear();
	}

	private void SetUserName(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["User ID"] = ((userNameTextBox.Text.Trim().Length > 0) ? userNameTextBox.Text.Trim() : null);
		}
		initialCatalogComboBox.Items.Clear();
	}

	private void SetPassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Password"] = ((passwordTextBox.Text.Length > 0) ? passwordTextBox.Text : null);
			if (passwordTextBox.Text.Length == 0)
			{
				Properties.Remove("Password");
			}
			passwordTextBox.Text = passwordTextBox.Text;
		}
		initialCatalogComboBox.Items.Clear();
	}

	private void SetBlankPassword(object sender, EventArgs e)
	{
		if (blankPasswordCheckBox.Checked)
		{
			if (!_loading)
			{
				Properties["Password"] = string.Empty;
			}
			passwordLabel.Enabled = false;
			passwordTextBox.Enabled = false;
		}
		else
		{
			if (!_loading)
			{
				SetPassword(sender, e);
			}
			passwordLabel.Enabled = true;
			passwordTextBox.Enabled = true;
		}
	}

	private void SetAllowSavingPassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Persist Security Info"] = allowSavingPasswordCheckBox.Checked;
		}
	}

	private void HandleComboBoxDownKey(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Down)
		{
			EnumerateCatalogs(sender, e);
		}
	}

	private void SetInitialCatalog(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Initial Catalog"] = ((initialCatalogComboBox.Text.Trim().Length > 0) ? initialCatalogComboBox.Text.Trim() : null);
			if (initialCatalogComboBox.Items.Count == 0 && _catalogEnumerationThread == null)
			{
				_catalogEnumerationThread = new Thread(EnumerateCatalogs);
				_catalogEnumerationThread.Start();
			}
		}
	}

	private void EnumerateCatalogs(object sender, EventArgs e)
	{
		if (initialCatalogComboBox.Items.Count != 0)
		{
			return;
		}
		Cursor current = Cursor.Current;
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			if (_catalogEnumerationThread == null || _catalogEnumerationThread.ThreadState == ThreadState.Stopped)
			{
				EnumerateCatalogs();
			}
			else if (_catalogEnumerationThread.ThreadState == ThreadState.Running)
			{
				_catalogEnumerationThread.Join();
				PopulateInitialCatalogComboBox();
			}
		}
		finally
		{
			Cursor.Current = current;
		}
	}

	private void TrimControlText(object sender, EventArgs e)
	{
		Control control = sender as Control;
		control.Text = control.Text.Trim();
	}

	private void EnumerateCatalogs()
	{
		DataTable dataTable = null;
		OleDbConnection oleDbConnection = null;
		try
		{
			OleDbConnectionStringBuilder oleDbConnectionStringBuilder = new OleDbConnectionStringBuilder(Properties.ToFullString());
			oleDbConnectionStringBuilder.Remove("Initial Catalog");
			oleDbConnection = new OleDbConnection(oleDbConnectionStringBuilder.ConnectionString);
			oleDbConnection.Open();
			dataTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Catalogs, null);
		}
		catch
		{
			dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
		}
		finally
		{
			oleDbConnection?.Dispose();
		}
		_catalogs = new object[dataTable.Rows.Count];
		for (int i = 0; i < _catalogs.Length; i++)
		{
			_catalogs[i] = dataTable.Rows[i]["CATALOG_NAME"];
		}
		if (Thread.CurrentThread == _uiThread)
		{
			PopulateInitialCatalogComboBox();
		}
		else if (base.IsHandleCreated)
		{
			BeginInvoke(new ThreadStart(PopulateInitialCatalogComboBox));
		}
	}

	private void PopulateInitialCatalogComboBox()
	{
		if (initialCatalogComboBox.Items.Count == 0)
		{
			if (_catalogs.Length > 0)
			{
				initialCatalogComboBox.Items.AddRange(_catalogs);
			}
			else
			{
				initialCatalogComboBox.Items.Add(string.Empty);
			}
		}
		_catalogEnumerationThread = null;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.OleDBConnectionUIControl));
		this.providerLabel = new System.Windows.Forms.Label();
		this.providerTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.providerComboBox = new System.Windows.Forms.ComboBox();
		this.dataLinksButton = new System.Windows.Forms.Button();
		this.dataSourceGroupBox = new System.Windows.Forms.GroupBox();
		this.dataSourceTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.dataSourceLabel = new System.Windows.Forms.Label();
		this.dataSourceTextBox = new System.Windows.Forms.TextBox();
		this.locationLabel = new System.Windows.Forms.Label();
		this.locationTextBox = new System.Windows.Forms.TextBox();
		this.logonGroupBox = new System.Windows.Forms.GroupBox();
		this.loginTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.subLoginTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.userNameLabel = new System.Windows.Forms.Label();
		this.userNameTextBox = new System.Windows.Forms.TextBox();
		this.passwordLabel = new System.Windows.Forms.Label();
		this.passwordTextBox = new System.Windows.Forms.TextBox();
		this.subSubLoginTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.blankPasswordCheckBox = new System.Windows.Forms.CheckBox();
		this.allowSavingPasswordCheckBox = new System.Windows.Forms.CheckBox();
		this.nativeSecurityRadioButton = new System.Windows.Forms.RadioButton();
		this.integratedSecurityRadioButton = new System.Windows.Forms.RadioButton();
		this.initialCatalogLabel = new System.Windows.Forms.Label();
		this.initialCatalogComboBox = new System.Windows.Forms.ComboBox();
		this.providerTableLayoutPanel.SuspendLayout();
		this.dataSourceGroupBox.SuspendLayout();
		this.dataSourceTableLayoutPanel.SuspendLayout();
		this.logonGroupBox.SuspendLayout();
		this.loginTableLayoutPanel.SuspendLayout();
		this.subLoginTableLayoutPanel.SuspendLayout();
		this.subSubLoginTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.providerLabel, "providerLabel");
		this.providerLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.providerLabel.Name = "providerLabel";
		resources.ApplyResources(this.providerTableLayoutPanel, "providerTableLayoutPanel");
		this.providerTableLayoutPanel.Controls.Add(this.providerComboBox, 0, 0);
		this.providerTableLayoutPanel.Controls.Add(this.dataLinksButton, 1, -1);
		this.providerTableLayoutPanel.Name = "providerTableLayoutPanel";
		resources.ApplyResources(this.providerComboBox, "providerComboBox");
		this.providerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.providerComboBox.FormattingEnabled = true;
		this.providerComboBox.Name = "providerComboBox";
		this.providerComboBox.Sorted = true;
		this.providerComboBox.SelectedIndexChanged += new System.EventHandler(SetProvider);
		this.providerComboBox.DropDown += new System.EventHandler(SetProviderDropDownWidth);
		resources.ApplyResources(this.dataLinksButton, "dataLinksButton");
		this.dataLinksButton.MinimumSize = new System.Drawing.Size(83, 23);
		this.dataLinksButton.Name = "dataLinksButton";
		this.dataLinksButton.Click += new System.EventHandler(ShowDataLinks);
		resources.ApplyResources(this.dataSourceGroupBox, "dataSourceGroupBox");
		this.dataSourceGroupBox.Controls.Add(this.dataSourceTableLayoutPanel);
		this.dataSourceGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.dataSourceGroupBox.Name = "dataSourceGroupBox";
		this.dataSourceGroupBox.TabStop = false;
		resources.ApplyResources(this.dataSourceTableLayoutPanel, "dataSourceTableLayoutPanel");
		this.dataSourceTableLayoutPanel.Controls.Add(this.dataSourceLabel, 0, 0);
		this.dataSourceTableLayoutPanel.Controls.Add(this.dataSourceTextBox, 1, 0);
		this.dataSourceTableLayoutPanel.Controls.Add(this.locationLabel, 0, 1);
		this.dataSourceTableLayoutPanel.Controls.Add(this.locationTextBox, 1, 1);
		this.dataSourceTableLayoutPanel.Name = "dataSourceTableLayoutPanel";
		resources.ApplyResources(this.dataSourceLabel, "dataSourceLabel");
		this.dataSourceLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.dataSourceLabel.Name = "dataSourceLabel";
		resources.ApplyResources(this.dataSourceTextBox, "dataSourceTextBox");
		this.dataSourceTextBox.Name = "dataSourceTextBox";
		this.dataSourceTextBox.Leave += new System.EventHandler(TrimControlText);
		this.dataSourceTextBox.TextChanged += new System.EventHandler(SetDataSource);
		resources.ApplyResources(this.locationLabel, "locationLabel");
		this.locationLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.locationLabel.Name = "locationLabel";
		resources.ApplyResources(this.locationTextBox, "locationTextBox");
		this.locationTextBox.Name = "locationTextBox";
		this.locationTextBox.Leave += new System.EventHandler(TrimControlText);
		this.locationTextBox.TextChanged += new System.EventHandler(SetLocation);
		resources.ApplyResources(this.logonGroupBox, "logonGroupBox");
		this.logonGroupBox.Controls.Add(this.loginTableLayoutPanel);
		this.logonGroupBox.Controls.Add(this.nativeSecurityRadioButton);
		this.logonGroupBox.Controls.Add(this.integratedSecurityRadioButton);
		this.logonGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.logonGroupBox.Name = "logonGroupBox";
		this.logonGroupBox.TabStop = false;
		resources.ApplyResources(this.loginTableLayoutPanel, "loginTableLayoutPanel");
		this.loginTableLayoutPanel.Controls.Add(this.subLoginTableLayoutPanel, 0, 0);
		this.loginTableLayoutPanel.Controls.Add(this.subSubLoginTableLayoutPanel, 0, 1);
		this.loginTableLayoutPanel.Name = "loginTableLayoutPanel";
		resources.ApplyResources(this.subLoginTableLayoutPanel, "subLoginTableLayoutPanel");
		this.subLoginTableLayoutPanel.Controls.Add(this.userNameLabel, 0, 0);
		this.subLoginTableLayoutPanel.Controls.Add(this.userNameTextBox, 1, 0);
		this.subLoginTableLayoutPanel.Controls.Add(this.passwordLabel, 0, 1);
		this.subLoginTableLayoutPanel.Controls.Add(this.passwordTextBox, 1, 1);
		this.subLoginTableLayoutPanel.Name = "subLoginTableLayoutPanel";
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
		resources.ApplyResources(this.subSubLoginTableLayoutPanel, "subSubLoginTableLayoutPanel");
		this.subSubLoginTableLayoutPanel.Controls.Add(this.blankPasswordCheckBox, 0, 0);
		this.subSubLoginTableLayoutPanel.Controls.Add(this.allowSavingPasswordCheckBox, 1, 0);
		this.subSubLoginTableLayoutPanel.Name = "subSubLoginTableLayoutPanel";
		resources.ApplyResources(this.blankPasswordCheckBox, "blankPasswordCheckBox");
		this.blankPasswordCheckBox.Name = "blankPasswordCheckBox";
		this.blankPasswordCheckBox.CheckedChanged += new System.EventHandler(SetBlankPassword);
		resources.ApplyResources(this.allowSavingPasswordCheckBox, "allowSavingPasswordCheckBox");
		this.allowSavingPasswordCheckBox.Name = "allowSavingPasswordCheckBox";
		this.allowSavingPasswordCheckBox.CheckedChanged += new System.EventHandler(SetAllowSavingPassword);
		resources.ApplyResources(this.nativeSecurityRadioButton, "nativeSecurityRadioButton");
		this.nativeSecurityRadioButton.Name = "nativeSecurityRadioButton";
		this.nativeSecurityRadioButton.CheckedChanged += new System.EventHandler(SetSecurityOption);
		resources.ApplyResources(this.integratedSecurityRadioButton, "integratedSecurityRadioButton");
		this.integratedSecurityRadioButton.Name = "integratedSecurityRadioButton";
		this.integratedSecurityRadioButton.CheckedChanged += new System.EventHandler(SetSecurityOption);
		resources.ApplyResources(this.initialCatalogLabel, "initialCatalogLabel");
		this.initialCatalogLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.initialCatalogLabel.Name = "initialCatalogLabel";
		resources.ApplyResources(this.initialCatalogComboBox, "initialCatalogComboBox");
		this.initialCatalogComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
		this.initialCatalogComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.initialCatalogComboBox.FormattingEnabled = true;
		this.initialCatalogComboBox.Name = "initialCatalogComboBox";
		this.initialCatalogComboBox.Leave += new System.EventHandler(TrimControlText);
		this.initialCatalogComboBox.TextChanged += new System.EventHandler(SetInitialCatalog);
		this.initialCatalogComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(HandleComboBoxDownKey);
		this.initialCatalogComboBox.DropDown += new System.EventHandler(EnumerateCatalogs);
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.initialCatalogComboBox);
		base.Controls.Add(this.initialCatalogLabel);
		base.Controls.Add(this.logonGroupBox);
		base.Controls.Add(this.dataSourceGroupBox);
		base.Controls.Add(this.providerTableLayoutPanel);
		base.Controls.Add(this.providerLabel);
		this.MinimumSize = new System.Drawing.Size(350, 323);
		base.Name = "OleDBConnectionUIControl";
		this.providerTableLayoutPanel.ResumeLayout(false);
		this.providerTableLayoutPanel.PerformLayout();
		this.dataSourceGroupBox.ResumeLayout(false);
		this.dataSourceGroupBox.PerformLayout();
		this.dataSourceTableLayoutPanel.ResumeLayout(false);
		this.dataSourceTableLayoutPanel.PerformLayout();
		this.logonGroupBox.ResumeLayout(false);
		this.logonGroupBox.PerformLayout();
		this.loginTableLayoutPanel.ResumeLayout(false);
		this.loginTableLayoutPanel.PerformLayout();
		this.subLoginTableLayoutPanel.ResumeLayout(false);
		this.subLoginTableLayoutPanel.PerformLayout();
		this.subSubLoginTableLayoutPanel.ResumeLayout(false);
		this.subSubLoginTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
