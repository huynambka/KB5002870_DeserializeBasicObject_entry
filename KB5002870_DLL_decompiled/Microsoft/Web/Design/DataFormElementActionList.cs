using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class DataFormElementActionList : DesignerActionList
{
	internal sealed class DataFormDataFieldOption
	{
		private string _name;

		private string _xpath;

		public string Name => _name;

		public string XPath => _xpath;

		public DataFormDataFieldOption(string name, string xpath)
		{
			_name = name;
			_xpath = xpath;
		}

		public static bool operator ==(DataFormDataFieldOption lhs, DataFormDataFieldOption rhs)
		{
			if ((object)lhs == null)
			{
				return (object)rhs == null;
			}
			if ((object)rhs == null)
			{
				return false;
			}
			return lhs.XPath == rhs.XPath;
		}

		public static bool operator !=(DataFormDataFieldOption lhs, DataFormDataFieldOption rhs)
		{
			return !(lhs == rhs);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is DataFormDataFieldOption))
			{
				return false;
			}
			return this == (DataFormDataFieldOption)obj;
		}

		public override int GetHashCode()
		{
			return XPath.GetHashCode();
		}

		public override string ToString()
		{
			return Name;
		}
	}

	internal sealed class DataFormFormatAsOption
	{
		private string _name;

		private int _formatOption;

		public string Name => _name;

		public int FormatOption => _formatOption;

		public DataFormFormatAsOption(string name, int formatOption)
		{
			_name = name;
			_formatOption = formatOption;
		}

		public static bool operator ==(DataFormFormatAsOption lhs, DataFormFormatAsOption rhs)
		{
			if ((object)lhs == null)
			{
				return (object)rhs == null;
			}
			if ((object)rhs == null)
			{
				return false;
			}
			return lhs.FormatOption == rhs.FormatOption;
		}

		public static bool operator !=(DataFormFormatAsOption lhs, DataFormFormatAsOption rhs)
		{
			return !(lhs == rhs);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is DataFormFormatAsOption))
			{
				return false;
			}
			return this == (DataFormFormatAsOption)obj;
		}

		public override int GetHashCode()
		{
			return FormatOption;
		}

		public override string ToString()
		{
			return Name;
		}
	}

	internal abstract class DataFormDropDownUITypeEditor : UITypeEditor
	{
		private sealed class DataFormDropDownListBox : System.Windows.Forms.ListBox
		{
			private const int MAX_ITEMS = 10;

			private static Graphics measureGraphics;

			private IWindowsFormsEditorService _edSvc;

			private object _value;

			public object Value => _value;

			internal int CustomWidth
			{
				get
				{
					int num = 0;
					if (measureGraphics == null)
					{
						Bitmap image = new Bitmap(1, 1);
						measureGraphics = Graphics.FromImage(image);
					}
					foreach (object item in base.Items)
					{
						num = Math.Max(num, measureGraphics.MeasureString(item.ToString(), Font).ToSize().Width);
					}
					if (base.Items.Count > 10)
					{
						num += SystemInformation.VerticalScrollBarWidth;
					}
					return num + 10;
				}
			}

			internal int CustomHeight
			{
				get
				{
					int num = base.Items.Count;
					if (num > 10)
					{
						num = 10;
					}
					return num * ItemHeight;
				}
			}

			internal DataFormDropDownListBox(IWindowsFormsEditorService edSvc, Font font)
			{
				_edSvc = edSvc;
				if (font != null)
				{
					Font = font;
				}
				base.BorderStyle = System.Windows.Forms.BorderStyle.None;
				DrawMode = DrawMode.OwnerDrawFixed;
				ItemHeight = Font.Height;
			}

			internal void SetWidthHeight()
			{
				base.Width = CustomWidth;
				base.Height = CustomHeight;
			}

			internal void End()
			{
				_edSvc = null;
			}

			protected override void OnDrawItem(DrawItemEventArgs args)
			{
				base.OnDrawItem(args);
				if (args.Index >= 0 && args.Index < base.Items.Count)
				{
					StringFormat format = new StringFormat((RightToLeft == RightToLeft.Yes) ? StringFormatFlags.DirectionRightToLeft : ((StringFormatFlags)0));
					object obj = base.Items[args.Index];
					Font font = args.Font;
					args.Graphics.FillRectangle(new SolidBrush(args.BackColor), args.Bounds);
					args.Graphics.DrawString(obj.ToString(), font, new SolidBrush(args.ForeColor), args.Bounds, format);
				}
				else
				{
					args.Graphics.FillRectangle(new SolidBrush(args.BackColor), args.Bounds);
				}
			}

			protected override void OnClick(EventArgs e)
			{
				base.OnClick(e);
				CloseDropDown(fPushValue: true);
			}

			protected override void OnKeyDown(KeyEventArgs e)
			{
				base.OnKeyDown(e);
				if (e.KeyCode == Keys.Return)
				{
					CloseDropDown(fPushValue: true);
				}
			}

			private void CloseDropDown(bool fPushValue)
			{
				if (fPushValue)
				{
					_value = base.SelectedItem;
				}
				_edSvc.CloseDropDown();
			}
		}

		protected abstract void PopulateItems(System.Windows.Forms.ListBox listBox, DataFormElementActionList actionList);

		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null && context != null && context.Instance != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					DataFormElementActionList dataFormElementActionList = (DataFormElementActionList)context.Instance;
					DataFormDropDownListBox dataFormDropDownListBox = new DataFormDropDownListBox(windowsFormsEditorService, dataFormElementActionList.ParentFont);
					PopulateItems(dataFormDropDownListBox, dataFormElementActionList);
					dataFormDropDownListBox.SetWidthHeight();
					windowsFormsEditorService.DropDownControl(dataFormDropDownListBox);
					if (dataFormDropDownListBox.Value != null && dataFormDropDownListBox.Value != value)
					{
						value = dataFormDropDownListBox.Value;
					}
					dataFormDropDownListBox.End();
				}
			}
			return value;
		}

		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}
	}

	internal sealed class DataFormDataFieldUITypeEditor : DataFormDropDownUITypeEditor
	{
		protected override void PopulateItems(System.Windows.Forms.ListBox listBox, DataFormElementActionList actionList)
		{
			DataFormDataFieldOption[] dataFieldOptions = actionList.DataFieldOptions;
			foreach (DataFormDataFieldOption dataFormDataFieldOption in dataFieldOptions)
			{
				listBox.Items.Add(dataFormDataFieldOption);
				if (dataFormDataFieldOption == actionList.CurrentDataField)
				{
					listBox.SelectedItem = dataFormDataFieldOption;
				}
			}
		}
	}

	internal sealed class DataFormFormatAsUITypeEditor : DataFormDropDownUITypeEditor
	{
		protected override void PopulateItems(System.Windows.Forms.ListBox listBox, DataFormElementActionList actionList)
		{
			DataFormFormatAsOption[] formatAsOptions = actionList.FormatAsOptions;
			foreach (DataFormFormatAsOption dataFormFormatAsOption in formatAsOptions)
			{
				listBox.Items.Add(dataFormFormatAsOption);
				if (dataFormFormatAsOption == actionList.CurrentFormatAs)
				{
					listBox.SelectedItem = dataFormFormatAsOption;
				}
			}
		}
	}

	internal sealed class DataFormDropDownItemConverter : TypeConverter
	{
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}
	}

	internal static string[] FormatAsStrings = new string[22]
	{
		"",
		SR.GetString(SR.Ids.FormatAsText, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsRichText, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsBoolean, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsNumber, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsCurrency, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsDateTime, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsHyperlink, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsPicture, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsLabel, CultureInfo.CurrentCulture),
		SR.GetString(SR.Ids.FormatAsListFormField, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsTextBox, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsMultilineTextBox, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsPasswordTextBox, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsDropDownList, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsListBox, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsDatePicker, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsCheckBox, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsCheckBoxList, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsRadioButton, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.FormatAsRadioButtonList, CultureInfo.CurrentUICulture),
		"Unknown"
	};

	private IWebSmartTasksProvider _smartTaskProvider;

	private System.Web.UI.Control _control;

	private IWebDataFormElementCallback _callback;

	private DataFormDataFieldOption _dataField;

	private DataFormDataFieldOption[] _dataFieldOptions;

	private DataFormFormatAsOption _formatAs;

	private DataFormFormatAsOption[] _formatAsOptions;

	private bool _haveXlvFieldOptions;

	private bool _showXlvFieldOptions;

	private bool _showField;

	private bool _showFormatAs;

	private bool _showEcbMenu;

	private bool _enableEcbMenu;

	private bool _showLinkToItem;

	private bool _enableLinkToItem;

	internal Font ParentFont => SmartTasksProvider.GetPanelFont();

	private IWebSmartTasksProvider SmartTasksProvider => _smartTaskProvider;

	private IWebDataFormElementCallback Callback => _callback;

	private System.Web.UI.Control Control => _control;

	private bool ControlIsSupported
	{
		get
		{
			if (!ControlUsesDataFieldDropDown)
			{
				return ControlUsesDataBindingDialog;
			}
			return true;
		}
	}

	private bool ControlUsesDataFieldDropDown
	{
		get
		{
			if (Control == null)
			{
				return true;
			}
			string fullName = Control.GetType().FullName;
			if (!(fullName == typeof(System.Web.UI.WebControls.Label).FullName) && !(fullName == typeof(System.Web.UI.WebControls.TextBox).FullName) && !(fullName == typeof(System.Web.UI.WebControls.CheckBox).FullName) && !(fullName == typeof(System.Web.UI.WebControls.RadioButton).FullName) && !(fullName == "Microsoft.SharePoint.WebControls.FormField"))
			{
				return fullName == "Microsoft.SharePoint.WebControls.DateTimeControl";
			}
			return true;
		}
	}

	private bool ControlUsesDataBindingDialog
	{
		get
		{
			if (Control == null)
			{
				return false;
			}
			string fullName = Control.GetType().FullName;
			switch (fullName)
			{
			default:
				return fullName == "Microsoft.SharePoint.WebControls.DVRadioButtonList";
			case "Microsoft.SharePoint.WebControls.DVCheckBoxList":
			case "Microsoft.SharePoint.WebControls.DVDropDownList":
			case "Microsoft.SharePoint.WebControls.DVListBox":
				return true;
			}
		}
	}

	[Editor(typeof(DataFormDataFieldUITypeEditor), typeof(UITypeEditor))]
	[TypeConverter(typeof(DataFormDropDownItemConverter))]
	public DataFormDataFieldOption CurrentDataField
	{
		get
		{
			if (_dataField == null)
			{
				string dataFieldName = null;
				string dataFieldXPath = null;
				Callback.GetCurrentDataField(out dataFieldName, out dataFieldXPath);
				if (string.IsNullOrEmpty(dataFieldXPath))
				{
					dataFieldName = SR.GetString(SR.Ids.DataFieldNone, CultureInfo.CurrentUICulture);
				}
				_dataField = new DataFormDataFieldOption(dataFieldName, dataFieldXPath);
			}
			return _dataField;
		}
		set
		{
			if (_dataField != value)
			{
				_dataField = value;
				Callback.SetCurrentDataField(_dataField.XPath);
				SmartTasksProvider.CloseActionPanel();
			}
		}
	}

	public bool ShowField
	{
		get
		{
			GetXlvFieldOptions();
			return _showField;
		}
	}

	public DataFormDataFieldOption[] DataFieldOptions
	{
		get
		{
			if (_dataFieldOptions == null)
			{
				List<DataFormDataFieldOption> list = new List<DataFormDataFieldOption>();
				string[] displayNames = null;
				string[] internalNames = null;
				Callback.GetDataFields(out displayNames, out internalNames);
				if (displayNames != null && internalNames != null && displayNames.Length == internalNames.Length)
				{
					for (int i = 0; i < displayNames.Length; i++)
					{
						list.Add(new DataFormDataFieldOption(displayNames[i], internalNames[i]));
					}
				}
				if (Control != null)
				{
					list.Add(new DataFormDataFieldOption(SR.GetString(SR.Ids.DataFieldNone, CultureInfo.CurrentUICulture), string.Empty));
				}
				_dataFieldOptions = list.ToArray();
			}
			return _dataFieldOptions;
		}
	}

	[Editor(typeof(DataFormFormatAsUITypeEditor), typeof(UITypeEditor))]
	[TypeConverter(typeof(DataFormDropDownItemConverter))]
	public DataFormFormatAsOption CurrentFormatAs
	{
		get
		{
			if (_formatAs == null)
			{
				int currentFormatAs = Callback.GetCurrentFormatAs();
				_formatAs = new DataFormFormatAsOption(FormatAsStrings[currentFormatAs], currentFormatAs);
			}
			return _formatAs;
		}
		set
		{
			if (_formatAs != value)
			{
				_formatAs = value;
				Callback.SetCurrentFormatAs(_formatAs.FormatOption);
				SmartTasksProvider.CloseActionPanel();
			}
		}
	}

	public bool ShowFormatAs
	{
		get
		{
			GetXlvFieldOptions();
			return _showFormatAs;
		}
	}

	public bool ShowXlvFieldOptions
	{
		get
		{
			GetXlvFieldOptions();
			return _showXlvFieldOptions;
		}
	}

	public bool EnableEcbMenu
	{
		get
		{
			GetXlvFieldOptions();
			return _enableEcbMenu;
		}
	}

	public bool EnableLinkToItem
	{
		get
		{
			GetXlvFieldOptions();
			return _enableLinkToItem;
		}
	}

	public bool ShowEcbMenu
	{
		get
		{
			GetXlvFieldOptions();
			return _showEcbMenu;
		}
		set
		{
			if (_enableEcbMenu)
			{
				_showEcbMenu = value;
				Callback.SetShowEcbMenu(value ? 1 : 0);
				SmartTasksProvider.CloseActionPanel();
			}
		}
	}

	public bool ShowLinkToItem
	{
		get
		{
			GetXlvFieldOptions();
			return _showLinkToItem;
		}
		set
		{
			if (_enableLinkToItem)
			{
				_showLinkToItem = value;
				Callback.SetShowLinkToItem(value ? 1 : 0);
				SmartTasksProvider.CloseActionPanel();
			}
		}
	}

	public DataFormFormatAsOption[] FormatAsOptions
	{
		get
		{
			if (_formatAsOptions == null)
			{
				List<DataFormFormatAsOption> list = new List<DataFormFormatAsOption>();
				int[] formatAsOptions = null;
				Callback.GetFormatAsOptions(out formatAsOptions);
				if (formatAsOptions != null)
				{
					int[] array = formatAsOptions;
					foreach (int num in array)
					{
						list.Add(new DataFormFormatAsOption(FormatAsStrings[num], num));
					}
				}
				_formatAsOptions = list.ToArray();
			}
			return _formatAsOptions;
		}
	}

	public DataFormElementActionList(IWebSmartTasksProvider smartTaskProvider, System.Web.UI.Control control, IWebDataFormElementCallback callback)
		: base(control)
	{
		_smartTaskProvider = smartTaskProvider;
		_control = control;
		_callback = callback;
	}

	private void GetXlvFieldOptions()
	{
		if (!_haveXlvFieldOptions)
		{
			_haveXlvFieldOptions = true;
			_showXlvFieldOptions = Callback.GetShowXlvFieldOptions() != 0;
			_showEcbMenu = Callback.GetShowEcbMenu() != 0;
			_showLinkToItem = Callback.GetShowLinkToItem() != 0;
			_enableEcbMenu = Callback.GetEnableEcbMenu() != 0;
			_enableLinkToItem = 7 != CurrentFormatAs.FormatOption && Callback.GetEnableLinkToItem() != 0;
			_showFormatAs = Callback.GetShowFormatAs() != 0;
			_showField = Callback.GetShowField() != 0;
		}
	}

	public override DesignerActionItemCollection GetSortedActionItems()
	{
		DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
		if (ControlIsSupported)
		{
			if (ControlUsesDataFieldDropDown)
			{
				if (ShowField)
				{
					designerActionItemCollection.Add(new DesignerActionPropertyItem("CurrentDataField", SR.GetString(SR.Ids.OOUIDataFieldLabel, CultureInfo.CurrentUICulture), "DataFormDataBind"));
				}
			}
			else if (ControlUsesDataBindingDialog)
			{
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ShowDataBindingDialog", SR.GetString(SR.Ids.OOUIDataFieldsLabel, CultureInfo.CurrentUICulture), "DataFormDataBind"));
			}
			if (ShowFormatAs)
			{
				designerActionItemCollection.Add(new DesignerActionPropertyItem("CurrentFormatAs", SR.GetString(SR.Ids.OOUIFormatAsLabel, CultureInfo.CurrentUICulture), "DataFormEdit"));
			}
			if (ShowXlvFieldOptions)
			{
				if (EnableEcbMenu)
				{
					designerActionItemCollection.Add(new DesignerActionPropertyItem("ShowEcbMenu", SR.GetString(SR.Ids.OOUIShowEcbMenu, CultureInfo.CurrentUICulture), "DataFormEdit"));
				}
				if (EnableLinkToItem)
				{
					designerActionItemCollection.Add(new DesignerActionPropertyItem("ShowLinkToItem", SR.GetString(SR.Ids.OOUIShowLinkToItem, CultureInfo.CurrentUICulture), "DataFormEdit"));
				}
			}
			switch (CurrentFormatAs.FormatOption)
			{
			case 4:
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ShowNumberDialog", SR.GetString(SR.Ids.FormatAsNumberOptions, CultureInfo.CurrentUICulture), "DataFormEdit"));
				break;
			case 5:
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ShowCurrencyDialog", SR.GetString(SR.Ids.FormatAsCurrencyOptions, CultureInfo.CurrentUICulture), "DataFormEdit"));
				break;
			case 6:
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ShowDateTimeDialog", SR.GetString(SR.Ids.FormatAsDateTimeOptions, CultureInfo.CurrentUICulture), "DataFormEdit"));
				break;
			case 7:
				designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ShowHyperlinkDialog", SR.GetString(SR.Ids.FormatAsHyperlinkOptions, CultureInfo.CurrentUICulture), "DataFormEdit"));
				break;
			}
		}
		return designerActionItemCollection;
	}

	public static void ModifyActionListsForListControl(DesignerActionListCollection lists, DataFormElementActionList dataformElementActionList)
	{
		if (!dataformElementActionList.ControlUsesDataBindingDialog)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < lists.Count; i++)
		{
			DesignerActionList designerActionList = lists[i];
			if (designerActionList.GetType().FullName == "System.Web.UI.Design.WebControls.ListControlActionList")
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			lists.RemoveAt(num);
		}
	}

	public void ShowDataBindingDialog()
	{
		Callback.ShowDataBindingDialog();
		SmartTasksProvider.CloseActionPanel();
	}

	public void ShowNumberDialog()
	{
		Callback.SetCurrentFormatAs(4);
		SmartTasksProvider.CloseActionPanel();
	}

	public void ShowCurrencyDialog()
	{
		Callback.SetCurrentFormatAs(5);
		SmartTasksProvider.CloseActionPanel();
	}

	public void ShowDateTimeDialog()
	{
		Callback.SetCurrentFormatAs(6);
		SmartTasksProvider.CloseActionPanel();
	}

	public void ShowHyperlinkDialog()
	{
		Callback.SetCurrentFormatAs(7);
		SmartTasksProvider.CloseActionPanel();
	}
}
