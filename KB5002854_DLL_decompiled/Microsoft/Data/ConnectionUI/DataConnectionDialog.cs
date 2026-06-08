using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Microsoft.Data.ConnectionUI;

public class DataConnectionDialog : Form
{
	private class DataSourceCollection : ICollection<DataSource>, IEnumerable<DataSource>, IEnumerable
	{
		private List<DataSource> _list = new List<DataSource>();

		private DataConnectionDialog _dialog;

		public int Count => _list.Count;

		public bool IsReadOnly => _dialog._showingDialog;

		public DataSourceCollection(DataConnectionDialog dialog)
		{
			_dialog = dialog;
		}

		public void Add(DataSource item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (_dialog._showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if (!_list.Contains(item))
			{
				_list.Add(item);
			}
		}

		public bool Contains(DataSource item)
		{
			return _list.Contains(item);
		}

		public bool Remove(DataSource item)
		{
			if (_dialog._showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			bool result = _list.Remove(item);
			if (item == _dialog.SelectedDataSource)
			{
				_dialog.SetSelectedDataSource(null, noSingleItemCheck: true);
			}
			return result;
		}

		public void Clear()
		{
			if (_dialog._showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			_list.Clear();
			_dialog.SetSelectedDataSource(null, noSingleItemCheck: true);
		}

		public void CopyTo(DataSource[] array, int arrayIndex)
		{
			_list.CopyTo(array, arrayIndex);
		}

		public IEnumerator<DataSource> GetEnumerator()
		{
			return _list.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _list.GetEnumerator();
		}
	}

	private class PropertyGridUIControl : UserControl, IDataConnectionUIControl
	{
		private IDataConnectionProperties connectionProperties;

		private DataConnectionAdvancedDialog.SpecializedPropertyGrid propertyGrid;

		public PropertyGridUIControl()
		{
			propertyGrid = new DataConnectionAdvancedDialog.SpecializedPropertyGrid();
			SuspendLayout();
			propertyGrid.CommandsVisibleIfAvailable = true;
			propertyGrid.Dock = DockStyle.Fill;
			propertyGrid.Location = Point.Empty;
			propertyGrid.Margin = new Padding(0);
			propertyGrid.Name = "propertyGrid";
			propertyGrid.TabIndex = 0;
			base.Controls.Add(propertyGrid);
			base.Name = "PropertyGridUIControl";
			ResumeLayout(performLayout: false);
			PerformLayout();
		}

		public void Initialize(IDataConnectionProperties dataConnectionProperties)
		{
			connectionProperties = dataConnectionProperties;
		}

		public void LoadProperties()
		{
			propertyGrid.SelectedObject = connectionProperties;
		}

		public override Size GetPreferredSize(Size proposedSize)
		{
			return propertyGrid.GetPreferredSize(proposedSize);
		}
	}

	private class BasicConnectionProperties : IDataConnectionProperties
	{
		private string _s;

		[Browsable(false)]
		public bool IsExtensible => false;

		public object this[string propertyName]
		{
			get
			{
				if (propertyName == "ConnectionString")
				{
					return ConnectionString;
				}
				return null;
			}
			set
			{
				if (propertyName == "ConnectionString")
				{
					ConnectionString = value as string;
				}
			}
		}

		[Browsable(false)]
		public bool IsComplete => true;

		public string ConnectionString
		{
			get
			{
				return ToFullString();
			}
			set
			{
				Parse(value);
			}
		}

		public event EventHandler PropertyChanged;

		public void Reset()
		{
			_s = string.Empty;
		}

		public void Parse(string s)
		{
			_s = s;
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, EventArgs.Empty);
			}
		}

		public void Add(string propertyName)
		{
			throw new NotImplementedException();
		}

		public bool Contains(string propertyName)
		{
			return propertyName == "ConnectionString";
		}

		public void Remove(string propertyName)
		{
			throw new NotImplementedException();
		}

		public void Reset(string propertyName)
		{
			_s = string.Empty;
		}

		public void Test()
		{
		}

		public string ToFullString()
		{
			return _s;
		}

		public string ToDisplayString()
		{
			return _s;
		}
	}

	private Size _initialContainerControlSize = Size.Empty;

	private bool _showingDialog;

	private Label _headerLabel;

	private bool _translateHelpButton = true;

	private string _chooseDataSourceTitle;

	private string _chooseDataSourceHeaderLabel = string.Empty;

	private string _chooseDataSourceAcceptText;

	private string _changeDataSourceTitle;

	private string _changeDataSourceHeaderLabel = string.Empty;

	private ICollection<DataSource> _dataSources;

	private DataSource _unspecifiedDataSource = DataSource.CreateUnspecified();

	private DataSource _selectedDataSource;

	private IDictionary<DataSource, DataProvider> _dataProviderSelections = new Dictionary<DataSource, DataProvider>();

	private bool _saveSelection = true;

	private IDictionary<DataSource, IDictionary<DataProvider, IDataConnectionUIControl>> _connectionUIControlTable = new Dictionary<DataSource, IDictionary<DataProvider, IDataConnectionUIControl>>();

	private IDictionary<DataSource, IDictionary<DataProvider, IDataConnectionProperties>> _connectionPropertiesTable = new Dictionary<DataSource, IDictionary<DataProvider, IDataConnectionProperties>>();

	private IContainer components;

	private Label dataSourceLabel;

	private TableLayoutPanel dataSourceTableLayoutPanel;

	private TextBox dataSourceTextBox;

	private ToolTip dataProviderToolTip;

	private Button changeDataSourceButton;

	private ContainerControl containerControl;

	private Button advancedButton;

	private Panel separatorPanel;

	private Button testConnectionButton;

	private TableLayoutPanel buttonsTableLayoutPanel;

	private Button acceptButton;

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
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if ((_headerLabel == null && (value == null || value.Length == 0)) || (_headerLabel != null && value == _headerLabel.Text))
			{
				return;
			}
			if (value != null && value.Length > 0)
			{
				if (_headerLabel == null)
				{
					_headerLabel = new Label();
					_headerLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
					_headerLabel.FlatStyle = FlatStyle.System;
					_headerLabel.Location = new Point(12, 12);
					_headerLabel.Margin = new Padding(3);
					_headerLabel.Name = "dataSourceLabel";
					_headerLabel.Width = dataSourceTableLayoutPanel.Width;
					_headerLabel.TabIndex = 100;
					base.Controls.Add(_headerLabel);
				}
				_headerLabel.Text = value;
				MinimumSize = Size.Empty;
				_headerLabel.Height = LayoutUtils.GetPreferredLabelHeight(_headerLabel);
				int num = _headerLabel.Bottom + _headerLabel.Margin.Bottom + dataSourceLabel.Margin.Top - dataSourceLabel.Top;
				containerControl.Anchor &= ~AnchorStyles.Bottom;
				base.Height += num;
				containerControl.Anchor |= AnchorStyles.Bottom;
				containerControl.Top += num;
				dataSourceTableLayoutPanel.Top += num;
				dataSourceLabel.Top += num;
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
				dataSourceLabel.Top -= num2;
				dataSourceTableLayoutPanel.Top -= num2;
				containerControl.Top -= num2;
				containerControl.Anchor &= ~AnchorStyles.Bottom;
				base.Height -= num2;
				containerControl.Anchor |= AnchorStyles.Bottom;
				MinimumSize = base.Size;
			}
		}
	}

	public bool TranslateHelpButton
	{
		get
		{
			return _translateHelpButton;
		}
		set
		{
			_translateHelpButton = value;
		}
	}

	public string ChooseDataSourceTitle
	{
		get
		{
			return _chooseDataSourceTitle;
		}
		set
		{
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if (value == null)
			{
				value = string.Empty;
			}
			if (!(value == _chooseDataSourceTitle))
			{
				_chooseDataSourceTitle = value;
			}
		}
	}

	public string ChooseDataSourceHeaderLabel
	{
		get
		{
			return _chooseDataSourceHeaderLabel;
		}
		set
		{
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if (value == null)
			{
				value = string.Empty;
			}
			if (!(value == _chooseDataSourceHeaderLabel))
			{
				_chooseDataSourceHeaderLabel = value;
			}
		}
	}

	public string ChooseDataSourceAcceptText
	{
		get
		{
			return _chooseDataSourceAcceptText;
		}
		set
		{
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if (value == null)
			{
				value = string.Empty;
			}
			if (!(value == _chooseDataSourceAcceptText))
			{
				_chooseDataSourceAcceptText = value;
			}
		}
	}

	public string ChangeDataSourceTitle
	{
		get
		{
			return _changeDataSourceTitle;
		}
		set
		{
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if (value == null)
			{
				value = string.Empty;
			}
			if (!(value == _changeDataSourceTitle))
			{
				_changeDataSourceTitle = value;
			}
		}
	}

	public string ChangeDataSourceHeaderLabel
	{
		get
		{
			return _changeDataSourceHeaderLabel;
		}
		set
		{
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if (value == null)
			{
				value = string.Empty;
			}
			if (!(value == _changeDataSourceHeaderLabel))
			{
				_changeDataSourceHeaderLabel = value;
			}
		}
	}

	[CLSCompliant(false)]
	public ICollection<DataSource> DataSources => _dataSources;

	public DataSource UnspecifiedDataSource => _unspecifiedDataSource;

	public DataSource SelectedDataSource
	{
		get
		{
			if (_dataSources == null)
			{
				return null;
			}
			switch (_dataSources.Count)
			{
			case 0:
				return null;
			case 1:
			{
				IEnumerator<DataSource> enumerator = _dataSources.GetEnumerator();
				enumerator.MoveNext();
				return enumerator.Current;
			}
			default:
				return _selectedDataSource;
			}
		}
		set
		{
			if (SelectedDataSource != value)
			{
				if (_showingDialog)
				{
					throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
				}
				SetSelectedDataSource(value, noSingleItemCheck: false);
			}
		}
	}

	public DataProvider SelectedDataProvider
	{
		get
		{
			return GetSelectedDataProvider(SelectedDataSource);
		}
		set
		{
			if (SelectedDataProvider != value)
			{
				if (SelectedDataSource == null)
				{
					throw new InvalidOperationException(SR.GetString("DataConnectionDialog_NoDataSourceSelected"));
				}
				SetSelectedDataProvider(SelectedDataSource, value);
			}
		}
	}

	public bool SaveSelection
	{
		get
		{
			return _saveSelection;
		}
		set
		{
			_saveSelection = value;
		}
	}

	public string DisplayConnectionString
	{
		get
		{
			string text = null;
			if (ConnectionProperties != null)
			{
				try
				{
					text = ConnectionProperties.ToDisplayString();
				}
				catch
				{
				}
			}
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}
	}

	public string ConnectionString
	{
		get
		{
			string text = null;
			if (ConnectionProperties != null)
			{
				try
				{
					text = ((object)ConnectionProperties).ToString();
				}
				catch
				{
				}
			}
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}
		set
		{
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			if (SelectedDataProvider == null)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_NoDataProviderSelected"));
			}
			if (ConnectionProperties != null)
			{
				ConnectionProperties.Parse(value);
			}
		}
	}

	public string AcceptButtonText
	{
		get
		{
			return acceptButton.Text;
		}
		set
		{
			acceptButton.Text = value;
		}
	}

	internal UserControl ConnectionUIControl
	{
		get
		{
			if (SelectedDataProvider == null)
			{
				return null;
			}
			if (!_connectionUIControlTable.ContainsKey(SelectedDataSource))
			{
				_connectionUIControlTable[SelectedDataSource] = new Dictionary<DataProvider, IDataConnectionUIControl>();
			}
			if (!_connectionUIControlTable[SelectedDataSource].ContainsKey(SelectedDataProvider))
			{
				IDataConnectionUIControl val = null;
				UserControl userControl = null;
				try
				{
					val = ((SelectedDataSource != UnspecifiedDataSource) ? SelectedDataProvider.CreateConnectionUIControl(SelectedDataSource) : SelectedDataProvider.CreateConnectionUIControl());
					userControl = val as UserControl;
				}
				catch
				{
				}
				if (val == null || userControl == null)
				{
					val = (IDataConnectionUIControl)(object)new PropertyGridUIControl();
					userControl = val as UserControl;
				}
				userControl.Location = Point.Empty;
				userControl.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				userControl.AutoSize = false;
				try
				{
					val.Initialize(ConnectionProperties);
				}
				catch
				{
				}
				_connectionUIControlTable[SelectedDataSource][SelectedDataProvider] = val;
				components.Add(userControl);
			}
			return _connectionUIControlTable[SelectedDataSource][SelectedDataProvider] as UserControl;
		}
	}

	internal IDataConnectionProperties ConnectionProperties
	{
		get
		{
			if (SelectedDataProvider == null)
			{
				return null;
			}
			if (!_connectionPropertiesTable.ContainsKey(SelectedDataSource))
			{
				_connectionPropertiesTable[SelectedDataSource] = new Dictionary<DataProvider, IDataConnectionProperties>();
			}
			if (!_connectionPropertiesTable[SelectedDataSource].ContainsKey(SelectedDataProvider))
			{
				IDataConnectionProperties val = null;
				try
				{
					val = ((SelectedDataSource != UnspecifiedDataSource) ? SelectedDataProvider.CreateConnectionProperties(SelectedDataSource) : SelectedDataProvider.CreateConnectionProperties());
				}
				catch
				{
				}
				if (val == null)
				{
					val = (IDataConnectionProperties)(object)new BasicConnectionProperties();
				}
				try
				{
					val.PropertyChanged += ConfigureAcceptButton;
				}
				catch
				{
				}
				_connectionPropertiesTable[SelectedDataSource][SelectedDataProvider] = val;
			}
			return _connectionPropertiesTable[SelectedDataSource][SelectedDataProvider];
		}
	}

	public event EventHandler VerifySettings;

	[CLSCompliant(false)]
	public event EventHandler<ContextHelpEventArgs> ContextHelpRequested;

	public event ThreadExceptionEventHandler DialogException;

	public DataConnectionDialog()
	{
		InitializeComponent();
		dataSourceTextBox.Width = 0;
		components.Add(new UserPreferenceChangedHandler(this));
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(DataConnectionSourceDialog));
		_chooseDataSourceTitle = componentResourceManager.GetString("$this.Text");
		_chooseDataSourceAcceptText = componentResourceManager.GetString("okButton.Text");
		_changeDataSourceTitle = SR.GetString("DataConnectionDialog_ChangeDataSourceTitle");
		_dataSources = new DataSourceCollection(this);
	}

	public static DialogResult Show(DataConnectionDialog dialog)
	{
		return Show(dialog, null);
	}

	public static DialogResult Show(DataConnectionDialog dialog, IWin32Window owner)
	{
		if (dialog == null)
		{
			throw new ArgumentNullException("dialog");
		}
		if (dialog.DataSources.Count == 0)
		{
			throw new InvalidOperationException(SR.GetString("DataConnectionDialog_NoDataSourcesAvailable"));
		}
		foreach (DataSource dataSource in dialog.DataSources)
		{
			if (dataSource.Providers.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_NoDataProvidersForDataSource", dataSource.DisplayName.Replace("'", "''")));
			}
		}
		Application.ThreadException += dialog.HandleDialogException;
		dialog._showingDialog = true;
		try
		{
			if (dialog.SelectedDataSource == null || dialog.SelectedDataProvider == null)
			{
				DataConnectionSourceDialog dataConnectionSourceDialog = new DataConnectionSourceDialog(dialog);
				dataConnectionSourceDialog.Title = dialog.ChooseDataSourceTitle;
				dataConnectionSourceDialog.HeaderLabel = dialog.ChooseDataSourceHeaderLabel;
				(dataConnectionSourceDialog.AcceptButton as Button).Text = dialog.ChooseDataSourceAcceptText;
				if (dialog.Container != null)
				{
					dialog.Container.Add(dataConnectionSourceDialog);
				}
				try
				{
					if (owner == null)
					{
						dataConnectionSourceDialog.StartPosition = FormStartPosition.CenterScreen;
					}
					dataConnectionSourceDialog.ShowDialog(owner);
					if (dialog.SelectedDataSource == null || dialog.SelectedDataProvider == null)
					{
						return DialogResult.Cancel;
					}
				}
				finally
				{
					if (dialog.Container != null)
					{
						dialog.Container.Remove(dataConnectionSourceDialog);
					}
					dataConnectionSourceDialog.Dispose();
				}
			}
			else
			{
				dialog._saveSelection = false;
			}
			if (owner == null)
			{
				dialog.StartPosition = FormStartPosition.CenterScreen;
			}
			DialogResult dialogResult;
			while (true)
			{
				dialogResult = dialog.ShowDialog(owner);
				if (dialogResult != DialogResult.Ignore)
				{
					break;
				}
				DataConnectionSourceDialog dataConnectionSourceDialog2 = new DataConnectionSourceDialog(dialog);
				dataConnectionSourceDialog2.Title = dialog.ChangeDataSourceTitle;
				dataConnectionSourceDialog2.HeaderLabel = dialog.ChangeDataSourceHeaderLabel;
				if (dialog.Container != null)
				{
					dialog.Container.Add(dataConnectionSourceDialog2);
				}
				try
				{
					if (owner == null)
					{
						dataConnectionSourceDialog2.StartPosition = FormStartPosition.CenterScreen;
					}
					dialogResult = dataConnectionSourceDialog2.ShowDialog(owner);
				}
				finally
				{
					if (dialog.Container != null)
					{
						dialog.Container.Remove(dataConnectionSourceDialog2);
					}
					dataConnectionSourceDialog2.Dispose();
				}
			}
			return dialogResult;
		}
		finally
		{
			dialog._showingDialog = false;
			Application.ThreadException -= dialog.HandleDialogException;
		}
	}

	public DataProvider GetSelectedDataProvider(DataSource dataSource)
	{
		if (dataSource == null)
		{
			return null;
		}
		switch (dataSource.Providers.Count)
		{
		case 0:
			return null;
		case 1:
		{
			IEnumerator<DataProvider> enumerator = dataSource.Providers.GetEnumerator();
			enumerator.MoveNext();
			return enumerator.Current;
		}
		default:
			if (!_dataProviderSelections.ContainsKey(dataSource))
			{
				return null;
			}
			return _dataProviderSelections[dataSource];
		}
	}

	public void SetSelectedDataProvider(DataSource dataSource, DataProvider dataProvider)
	{
		if (GetSelectedDataProvider(dataSource) != dataProvider)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			if (_showingDialog)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotModifyState"));
			}
			SetSelectedDataProvider(dataSource, dataProvider, noSingleItemCheck: false);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!_showingDialog)
		{
			throw new NotSupportedException(SR.GetString("DataConnectionDialog_ShowDialogNotSupported"));
		}
		ConfigureDataSourceTextBox();
		ConfigureChangeDataSourceButton();
		ConfigureContainerControl();
		ConfigureAcceptButton(this, EventArgs.Empty);
		base.OnLoad(e);
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		if (ConnectionUIControl != null)
		{
			ConnectionUIControl.Focus();
		}
	}

	protected override void OnFontChanged(EventArgs e)
	{
		base.OnFontChanged(e);
		dataSourceTableLayoutPanel.Anchor &= ~AnchorStyles.Right;
		containerControl.Anchor &= ~(AnchorStyles.Bottom | AnchorStyles.Right);
		advancedButton.Anchor |= AnchorStyles.Top | AnchorStyles.Left;
		advancedButton.Anchor &= ~(AnchorStyles.Bottom | AnchorStyles.Right);
		separatorPanel.Anchor |= AnchorStyles.Top;
		separatorPanel.Anchor &= ~(AnchorStyles.Bottom | AnchorStyles.Right);
		testConnectionButton.Anchor |= AnchorStyles.Top;
		testConnectionButton.Anchor &= ~AnchorStyles.Bottom;
		buttonsTableLayoutPanel.Anchor |= AnchorStyles.Top | AnchorStyles.Left;
		buttonsTableLayoutPanel.Anchor &= ~(AnchorStyles.Bottom | AnchorStyles.Right);
		Size clientSize = new Size(containerControl.Right + containerControl.Margin.Right + base.Padding.Right, buttonsTableLayoutPanel.Bottom + buttonsTableLayoutPanel.Margin.Bottom + base.Padding.Bottom);
		clientSize = SizeFromClientSize(clientSize);
		Size size = base.Size - clientSize;
		MinimumSize -= size;
		base.Size -= size;
		buttonsTableLayoutPanel.Anchor |= AnchorStyles.Bottom | AnchorStyles.Right;
		buttonsTableLayoutPanel.Anchor &= ~(AnchorStyles.Top | AnchorStyles.Left);
		testConnectionButton.Anchor |= AnchorStyles.Bottom;
		testConnectionButton.Anchor &= ~AnchorStyles.Top;
		separatorPanel.Anchor |= AnchorStyles.Bottom | AnchorStyles.Right;
		separatorPanel.Anchor &= ~AnchorStyles.Top;
		advancedButton.Anchor |= AnchorStyles.Bottom | AnchorStyles.Right;
		advancedButton.Anchor &= ~(AnchorStyles.Top | AnchorStyles.Left);
		containerControl.Anchor |= AnchorStyles.Bottom | AnchorStyles.Right;
		dataSourceTableLayoutPanel.Anchor |= AnchorStyles.Right;
	}

	protected virtual void OnVerifySettings(EventArgs e)
	{
		if (this.VerifySettings != null)
		{
			this.VerifySettings(this, e);
		}
	}

	protected internal virtual void OnContextHelpRequested(ContextHelpEventArgs e)
	{
		if (this.ContextHelpRequested != null)
		{
			this.ContextHelpRequested(this, e);
		}
		if (!e.Handled)
		{
			ShowError(null, SR.GetString("DataConnectionDialog_NoHelpAvailable"));
			e.Handled = true;
		}
	}

	protected override void OnHelpRequested(HelpEventArgs hevent)
	{
		Control control = this;
		ContainerControl containerControl = null;
		while (control is ContainerControl containerControl2 && !(containerControl2 is IDataConnectionUIControl) && containerControl2.ActiveControl != null)
		{
			control = containerControl2.ActiveControl;
		}
		DataConnectionDialogContext context = DataConnectionDialogContext.Main;
		if (control == dataSourceTextBox)
		{
			context = DataConnectionDialogContext.MainDataSourceTextBox;
		}
		if (control == changeDataSourceButton)
		{
			context = DataConnectionDialogContext.MainChangeDataSourceButton;
		}
		if (control is IDataConnectionUIControl)
		{
			context = DataConnectionDialogContext.MainConnectionUIControl;
			if (ConnectionUIControl is SqlConnectionUIControl)
			{
				context = DataConnectionDialogContext.MainSqlConnectionUIControl;
			}
			if (ConnectionUIControl is SqlFileConnectionUIControl)
			{
				context = DataConnectionDialogContext.MainSqlFileConnectionUIControl;
			}
			if (ConnectionUIControl is OracleConnectionUIControl)
			{
				context = DataConnectionDialogContext.MainOracleConnectionUIControl;
			}
			if (ConnectionUIControl is AccessConnectionUIControl)
			{
				context = DataConnectionDialogContext.MainAccessConnectionUIControl;
			}
			if (ConnectionUIControl is OleDBConnectionUIControl)
			{
				context = DataConnectionDialogContext.MainOleDBConnectionUIControl;
			}
			if (ConnectionUIControl is OdbcConnectionUIControl)
			{
				context = DataConnectionDialogContext.MainOdbcConnectionUIControl;
			}
			if (ConnectionUIControl is PropertyGridUIControl)
			{
				context = DataConnectionDialogContext.MainGenericConnectionUIControl;
			}
		}
		if (control == advancedButton)
		{
			context = DataConnectionDialogContext.MainAdvancedButton;
		}
		if (control == testConnectionButton)
		{
			context = DataConnectionDialogContext.MainTestConnectionButton;
		}
		if (control == acceptButton)
		{
			context = DataConnectionDialogContext.MainAcceptButton;
		}
		if (control == cancelButton)
		{
			context = DataConnectionDialogContext.MainCancelButton;
		}
		ContextHelpEventArgs e = new ContextHelpEventArgs(context, hevent.MousePos);
		OnContextHelpRequested(e);
		hevent.Handled = e.Handled;
		if (!e.Handled)
		{
			base.OnHelpRequested(hevent);
		}
	}

	protected virtual void OnDialogException(ThreadExceptionEventArgs e)
	{
		if (this.DialogException != null)
		{
			this.DialogException(this, e);
		}
		else
		{
			ShowError(null, e.Exception);
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (base.DialogResult == DialogResult.OK)
		{
			try
			{
				OnVerifySettings(EventArgs.Empty);
			}
			catch (Exception ex)
			{
				if (!(ex is ExternalException { ErrorCode: -2147217842 }))
				{
					ShowError(null, ex.Message);
				}
				e.Cancel = true;
			}
			catch
			{
				ShowError((string)null, (string)null);
				e.Cancel = true;
			}
		}
		base.OnFormClosing(e);
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	protected override void WndProc(ref Message m)
	{
		if (_translateHelpButton && HelpUtils.IsContextHelpMessage(ref m))
		{
			HelpUtils.TranslateContextHelpMessage(this, ref m);
			DefWndProc(ref m);
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	internal void SetSelectedDataSourceInternal(DataSource value)
	{
		SetSelectedDataSource(value, noSingleItemCheck: false);
	}

	internal void SetSelectedDataProviderInternal(DataSource dataSource, DataProvider value)
	{
		SetSelectedDataProvider(dataSource, value, noSingleItemCheck: false);
	}

	private void SetSelectedDataSource(DataSource value, bool noSingleItemCheck)
	{
		if (!noSingleItemCheck && _dataSources.Count == 1 && _selectedDataSource != value)
		{
			IEnumerator<DataSource> enumerator = _dataSources.GetEnumerator();
			enumerator.MoveNext();
			if (value != enumerator.Current)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotChangeSingleDataSource"));
			}
		}
		if (_selectedDataSource == value)
		{
			return;
		}
		if (value != null)
		{
			if (!_dataSources.Contains(value))
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_DataSourceNotFound"));
			}
			_selectedDataSource = value;
			switch (_selectedDataSource.Providers.Count)
			{
			case 0:
				SetSelectedDataProvider(_selectedDataSource, null, noSingleItemCheck);
				break;
			case 1:
			{
				IEnumerator<DataProvider> enumerator2 = _selectedDataSource.Providers.GetEnumerator();
				enumerator2.MoveNext();
				SetSelectedDataProvider(_selectedDataSource, enumerator2.Current, noSingleItemCheck: true);
				break;
			}
			default:
			{
				DataProvider value2 = _selectedDataSource.DefaultProvider;
				if (_dataProviderSelections.ContainsKey(_selectedDataSource))
				{
					value2 = _dataProviderSelections[_selectedDataSource];
				}
				SetSelectedDataProvider(_selectedDataSource, value2, noSingleItemCheck);
				break;
			}
			}
		}
		else
		{
			_selectedDataSource = null;
		}
		if (_showingDialog)
		{
			ConfigureDataSourceTextBox();
		}
	}

	private void SetSelectedDataProvider(DataSource dataSource, DataProvider value, bool noSingleItemCheck)
	{
		if (!noSingleItemCheck && dataSource.Providers.Count == 1 && ((_dataProviderSelections.ContainsKey(dataSource) && _dataProviderSelections[dataSource] != value) || (!_dataProviderSelections.ContainsKey(dataSource) && value != null)))
		{
			IEnumerator<DataProvider> enumerator = dataSource.Providers.GetEnumerator();
			enumerator.MoveNext();
			if (value != enumerator.Current)
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_CannotChangeSingleDataProvider"));
			}
		}
		if ((!_dataProviderSelections.ContainsKey(dataSource) || _dataProviderSelections[dataSource] == value) && (_dataProviderSelections.ContainsKey(dataSource) || value == null))
		{
			return;
		}
		if (value != null)
		{
			if (!dataSource.Providers.Contains(value))
			{
				throw new InvalidOperationException(SR.GetString("DataConnectionDialog_DataSourceNoAssociation"));
			}
			_dataProviderSelections[dataSource] = value;
		}
		else if (_dataProviderSelections.ContainsKey(dataSource))
		{
			_dataProviderSelections.Remove(dataSource);
		}
		if (_showingDialog)
		{
			ConfigureContainerControl();
		}
	}

	private void ConfigureDataSourceTextBox()
	{
		if (SelectedDataSource != null)
		{
			if (SelectedDataSource == UnspecifiedDataSource)
			{
				if (SelectedDataProvider != null)
				{
					dataSourceTextBox.Text = SelectedDataProvider.DisplayName;
				}
				else
				{
					dataSourceTextBox.Text = null;
				}
				dataProviderToolTip.SetToolTip(dataSourceTextBox, null);
				return;
			}
			dataSourceTextBox.Text = SelectedDataSource.DisplayName;
			if (SelectedDataProvider != null)
			{
				if (SelectedDataProvider.ShortDisplayName != null)
				{
					dataSourceTextBox.Text = SR.GetString("DataConnectionDialog_DataSourceWithShortProvider", dataSourceTextBox.Text, SelectedDataProvider.ShortDisplayName);
				}
				dataProviderToolTip.SetToolTip(dataSourceTextBox, SelectedDataProvider.DisplayName);
			}
			else
			{
				dataProviderToolTip.SetToolTip(dataSourceTextBox, null);
			}
		}
		else
		{
			dataSourceTextBox.Text = null;
			dataProviderToolTip.SetToolTip(dataSourceTextBox, null);
		}
	}

	private void ConfigureChangeDataSourceButton()
	{
		changeDataSourceButton.Enabled = DataSources.Count > 1 || SelectedDataSource.Providers.Count > 1;
	}

	private void ChangeDataSource(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Ignore;
		Close();
	}

	private void ConfigureContainerControl()
	{
		if (containerControl.Controls.Count == 0)
		{
			_initialContainerControlSize = containerControl.Size;
		}
		if ((containerControl.Controls.Count == 0 && ConnectionUIControl != null) || (containerControl.Controls.Count > 0 && ConnectionUIControl != containerControl.Controls[0]))
		{
			containerControl.Controls.Clear();
			if (ConnectionUIControl != null && ConnectionUIControl.PreferredSize.Width > 0 && ConnectionUIControl.PreferredSize.Height > 0)
			{
				containerControl.Controls.Add(ConnectionUIControl);
				MinimumSize = Size.Empty;
				Size size = containerControl.Size;
				containerControl.Size = _initialContainerControlSize;
				Size preferredSize = ConnectionUIControl.PreferredSize;
				containerControl.Size = size;
				int val = _initialContainerControlSize.Width - (base.Width - base.ClientSize.Width) - base.Padding.Left - containerControl.Margin.Left - containerControl.Margin.Right - base.Padding.Right;
				val = Math.Max(val, testConnectionButton.Width + testConnectionButton.Margin.Right + buttonsTableLayoutPanel.Margin.Left + buttonsTableLayoutPanel.Width + buttonsTableLayoutPanel.Margin.Right);
				preferredSize.Width = Math.Max(preferredSize.Width, val);
				base.Size += preferredSize - containerControl.Size;
				if (containerControl.Bottom == advancedButton.Top)
				{
					containerControl.Margin = new Padding(containerControl.Margin.Left, dataSourceTableLayoutPanel.Margin.Bottom, containerControl.Margin.Right, advancedButton.Margin.Top);
					base.Height += containerControl.Margin.Bottom + advancedButton.Margin.Top;
					containerControl.Height -= containerControl.Margin.Bottom + advancedButton.Margin.Top;
				}
				Size size2 = SystemInformation.PrimaryMonitorMaximizedWindowSize - SystemInformation.FrameBorderSize - SystemInformation.FrameBorderSize;
				if (base.Width > size2.Width)
				{
					base.Width = size2.Width;
					if (base.Height + SystemInformation.HorizontalScrollBarHeight <= size2.Height)
					{
						base.Height += SystemInformation.HorizontalScrollBarHeight;
					}
				}
				if (base.Height > size2.Height)
				{
					if (base.Width + SystemInformation.VerticalScrollBarWidth <= size2.Width)
					{
						base.Width += SystemInformation.VerticalScrollBarWidth;
					}
					base.Height = size2.Height;
				}
				MinimumSize = base.Size;
				advancedButton.Enabled = !(ConnectionUIControl is PropertyGridUIControl);
			}
			else
			{
				MinimumSize = Size.Empty;
				if (containerControl.Bottom != advancedButton.Top)
				{
					containerControl.Height += containerControl.Margin.Bottom + advancedButton.Margin.Top;
					base.Height -= containerControl.Margin.Bottom + advancedButton.Margin.Top;
					containerControl.Margin = new Padding(containerControl.Margin.Left, 0, containerControl.Margin.Right, 0);
				}
				base.Size -= containerControl.Size - new Size(300, 0);
				MinimumSize = base.Size;
				advancedButton.Enabled = true;
			}
		}
		if (ConnectionUIControl != null)
		{
			try
			{
				UserControl connectionUIControl = ConnectionUIControl;
				((IDataConnectionUIControl)((connectionUIControl is IDataConnectionUIControl) ? connectionUIControl : null)).LoadProperties();
			}
			catch
			{
			}
		}
	}

	private void SetConnectionUIControlDockStyle(object sender, EventArgs e)
	{
		if (containerControl.Controls.Count > 0)
		{
			DockStyle dock = DockStyle.None;
			Size size = containerControl.Size;
			Size minimumSize = containerControl.Controls[0].MinimumSize;
			if (size.Width >= minimumSize.Width && size.Height >= minimumSize.Height)
			{
				dock = DockStyle.Fill;
			}
			if (size.Width - SystemInformation.VerticalScrollBarWidth >= minimumSize.Width && size.Height < minimumSize.Height)
			{
				dock = DockStyle.Top;
			}
			if (size.Width < minimumSize.Width && size.Height - SystemInformation.HorizontalScrollBarHeight >= minimumSize.Height)
			{
				dock = DockStyle.Left;
			}
			containerControl.Controls[0].Dock = dock;
		}
	}

	private void ShowAdvanced(object sender, EventArgs e)
	{
		DataConnectionAdvancedDialog dataConnectionAdvancedDialog = new DataConnectionAdvancedDialog(ConnectionProperties, this);
		DialogResult dialogResult = DialogResult.None;
		try
		{
			if (base.Container != null)
			{
				base.Container.Add(dataConnectionAdvancedDialog);
			}
			dialogResult = dataConnectionAdvancedDialog.ShowDialog(this);
		}
		finally
		{
			if (base.Container != null)
			{
				base.Container.Remove(dataConnectionAdvancedDialog);
			}
			dataConnectionAdvancedDialog.Dispose();
		}
		if (dialogResult == DialogResult.OK && ConnectionUIControl != null)
		{
			try
			{
				UserControl connectionUIControl = ConnectionUIControl;
				((IDataConnectionUIControl)((connectionUIControl is IDataConnectionUIControl) ? connectionUIControl : null)).LoadProperties();
			}
			catch
			{
			}
			ConfigureAcceptButton(this, EventArgs.Empty);
		}
	}

	private void TestConnection(object sender, EventArgs e)
	{
		Cursor current = Cursor.Current;
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			ConnectionProperties.Test();
		}
		catch (Exception ex)
		{
			Cursor.Current = current;
			ShowError(SR.GetString("DataConnectionDialog_TestResults"), ex);
			return;
		}
		catch
		{
			Cursor.Current = current;
			ShowError(SR.GetString("DataConnectionDialog_TestResults"), (string)null);
			return;
		}
		Cursor.Current = current;
		ShowMessage(SR.GetString("DataConnectionDialog_TestResults"), SR.GetString("DataConnectionDialog_TestConnectionSucceeded"));
	}

	private void ConfigureAcceptButton(object sender, EventArgs e)
	{
		try
		{
			acceptButton.Enabled = ConnectionProperties != null && ConnectionProperties.IsComplete;
		}
		catch
		{
			acceptButton.Enabled = true;
		}
	}

	private void HandleAccept(object sender, EventArgs e)
	{
		acceptButton.Focus();
	}

	private void PaintSeparator(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		Pen pen = new Pen(ControlPaint.Dark(BackColor, 0f));
		Pen pen2 = new Pen(ControlPaint.Light(BackColor, 1f));
		int x = separatorPanel.Width;
		graphics.DrawLine(pen, 0, 0, x, 0);
		graphics.DrawLine(pen2, 0, 1, x, 1);
	}

	private void HandleDialogException(object sender, ThreadExceptionEventArgs e)
	{
		OnDialogException(e);
	}

	private void ShowMessage(string title, string message)
	{
		if (GetService(typeof(IUIService)) is IUIService iUIService)
		{
			iUIService.ShowMessage(message);
		}
		else
		{
			RTLAwareMessageBox.Show(title, message, MessageBoxIcon.Asterisk);
		}
	}

	private void ShowError(string title, Exception ex)
	{
		if (GetService(typeof(IUIService)) is IUIService iUIService)
		{
			iUIService.ShowError(ex);
		}
		else
		{
			RTLAwareMessageBox.Show(title, ex.Message, MessageBoxIcon.Exclamation);
		}
	}

	private void ShowError(string title, string message)
	{
		if (GetService(typeof(IUIService)) is IUIService iUIService)
		{
			iUIService.ShowError(message);
		}
		else
		{
			RTLAwareMessageBox.Show(title, message, MessageBoxIcon.Exclamation);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.DataConnectionDialog));
		this.dataSourceLabel = new System.Windows.Forms.Label();
		this.dataSourceTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.dataSourceTextBox = new System.Windows.Forms.TextBox();
		this.changeDataSourceButton = new System.Windows.Forms.Button();
		this.containerControl = new System.Windows.Forms.ContainerControl();
		this.advancedButton = new System.Windows.Forms.Button();
		this.separatorPanel = new System.Windows.Forms.Panel();
		this.testConnectionButton = new System.Windows.Forms.Button();
		this.buttonsTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.acceptButton = new System.Windows.Forms.Button();
		this.cancelButton = new System.Windows.Forms.Button();
		this.dataProviderToolTip = new System.Windows.Forms.ToolTip(this.components);
		this.dataSourceTableLayoutPanel.SuspendLayout();
		this.buttonsTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.dataSourceLabel, "dataSourceLabel");
		this.dataSourceLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.dataSourceLabel.Name = "dataSourceLabel";
		resources.ApplyResources(this.dataSourceTableLayoutPanel, "dataSourceTableLayoutPanel");
		this.dataSourceTableLayoutPanel.Controls.Add(this.dataSourceTextBox, 0, 0);
		this.dataSourceTableLayoutPanel.Controls.Add(this.changeDataSourceButton, 1, 0);
		this.dataSourceTableLayoutPanel.Name = "dataSourceTableLayoutPanel";
		resources.ApplyResources(this.dataSourceTextBox, "dataSourceTextBox");
		this.dataSourceTextBox.Name = "dataSourceTextBox";
		this.dataSourceTextBox.ReadOnly = true;
		resources.ApplyResources(this.changeDataSourceButton, "changeDataSourceButton");
		this.changeDataSourceButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.changeDataSourceButton.Name = "changeDataSourceButton";
		this.changeDataSourceButton.Click += new System.EventHandler(ChangeDataSource);
		resources.ApplyResources(this.containerControl, "containerControl");
		this.containerControl.Name = "containerControl";
		this.containerControl.SizeChanged += new System.EventHandler(SetConnectionUIControlDockStyle);
		resources.ApplyResources(this.advancedButton, "advancedButton");
		this.advancedButton.MinimumSize = new System.Drawing.Size(81, 23);
		this.advancedButton.Name = "advancedButton";
		this.advancedButton.Click += new System.EventHandler(ShowAdvanced);
		resources.ApplyResources(this.separatorPanel, "separatorPanel");
		this.separatorPanel.Name = "separatorPanel";
		this.separatorPanel.Paint += new System.Windows.Forms.PaintEventHandler(PaintSeparator);
		resources.ApplyResources(this.testConnectionButton, "testConnectionButton");
		this.testConnectionButton.MinimumSize = new System.Drawing.Size(101, 23);
		this.testConnectionButton.Name = "testConnectionButton";
		this.testConnectionButton.Click += new System.EventHandler(TestConnection);
		resources.ApplyResources(this.buttonsTableLayoutPanel, "buttonsTableLayoutPanel");
		this.buttonsTableLayoutPanel.Controls.Add(this.acceptButton, 0, 0);
		this.buttonsTableLayoutPanel.Controls.Add(this.cancelButton, 1, 0);
		this.buttonsTableLayoutPanel.Name = "buttonsTableLayoutPanel";
		resources.ApplyResources(this.acceptButton, "acceptButton");
		this.acceptButton.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.acceptButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.acceptButton.Name = "acceptButton";
		this.acceptButton.Click += new System.EventHandler(HandleAccept);
		resources.ApplyResources(this.cancelButton, "cancelButton");
		this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cancelButton.MinimumSize = new System.Drawing.Size(75, 23);
		this.cancelButton.Name = "cancelButton";
		base.AcceptButton = this.acceptButton;
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.cancelButton;
		base.Controls.Add(this.buttonsTableLayoutPanel);
		base.Controls.Add(this.testConnectionButton);
		base.Controls.Add(this.separatorPanel);
		base.Controls.Add(this.advancedButton);
		base.Controls.Add(this.containerControl);
		base.Controls.Add(this.dataSourceTableLayoutPanel);
		base.Controls.Add(this.dataSourceLabel);
		base.HelpButton = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DataConnectionDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		this.dataSourceTableLayoutPanel.ResumeLayout(false);
		this.dataSourceTableLayoutPanel.PerformLayout();
		this.buttonsTableLayoutPanel.ResumeLayout(false);
		this.buttonsTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
