using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SortSelectionField
{
	private readonly Label _fieldId;

	private readonly TextBox _displayText;

	private readonly CheckBox _doDisplay;

	private readonly HiddenField _isSS14SortField;

	private readonly HiddenField _supportsSortDirection;

	private readonly HiddenField _fqlFormula;

	private readonly RadioButton _radioButton;

	private readonly HiddenField _type;

	private readonly DropDownList _sortDirectionDropwDown;

	internal SortSelectionField()
	{
		_fieldId = new Label();
		_displayText = new TextBox();
		_displayText.Columns = 15;
		_doDisplay = new CheckBox();
		_isSS14SortField = new HiddenField();
		_supportsSortDirection = new HiddenField();
		_fqlFormula = new HiddenField();
		_sortDirectionDropwDown = new DropDownList();
		_radioButton = new RadioButton
		{
			GroupName = "_dynamicSortDefaultSort"
		};
		_type = new HiddenField();
	}

	internal void AddToRow(TableRow row)
	{
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(_doDisplay);
		row.Cells.Add(tableCell);
		TableCell tableCell2 = new TableCell();
		tableCell2.Controls.Add(_radioButton);
		row.Cells.Add(tableCell2);
		TableCell tableCell3 = new TableCell();
		tableCell3.Controls.Add(_displayText);
		row.Cells.Add(tableCell3);
		TableCell tableCell4 = new TableCell();
		tableCell4.Controls.Add(_sortDirectionDropwDown);
		row.Cells.Add(tableCell4);
		TableCell tableCell5 = new TableCell();
		tableCell5.Controls.Add(_fieldId);
		row.Cells.Add(tableCell5);
		TableCell tableCell6 = new TableCell();
		tableCell6.Controls.Add(_fqlFormula);
		row.Cells.Add(tableCell6);
		TableCell tableCell7 = new TableCell();
		tableCell7.Controls.Add(_isSS14SortField);
		row.Cells.Add(tableCell7);
		TableCell tableCell8 = new TableCell();
		tableCell8.Controls.Add(_supportsSortDirection);
		row.Cells.Add(tableCell8);
		TableCell tableCell9 = new TableCell();
		tableCell9.Controls.Add(_type);
		row.Cells.Add(tableCell9);
	}

	internal void ApplyValues(SortableField sf)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (sf == null)
		{
			return;
		}
		_displayText.Text = sf.DisplayText;
		_fieldId.Text = sf.FieldID;
		_doDisplay.Checked = sf.Display;
		_isSS14SortField.Value = sf.IsSS14RankProfile.ToString();
		_fqlFormula.Value = sf.FQLFormula;
		_supportsSortDirection.Value = sf.SupportsSortDirection.ToString();
		_type.Value = ((object)sf.Type).ToString();
		_radioButton.Checked = sf.Display && sf.IsDefault;
		if (!sf.SupportsSortDirection)
		{
			_sortDirectionDropwDown.Enabled = false;
			_sortDirectionDropwDown.Visible = false;
			return;
		}
		if (_sortDirectionDropwDown.Items.Count <= 0)
		{
			_sortDirectionDropwDown.Items.AddRange(sf.GetLocalizedSortDirectionDropDownItems());
		}
		_sortDirectionDropwDown.SelectedIndex = ((sf.DefaultSortDirection != Microsoft.Office.Server.Search.Query.SortDirection.Ascending) ? 1 : 0);
	}

	internal SortableField PopulateField()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		SortableField sortableField = new SortableField();
		sortableField.FieldID = _fieldId.Text;
		sortableField.DisplayText = _displayText.Text;
		sortableField.Display = _doDisplay.Checked;
		sortableField.SupportsSortDirection = GetHiddenBoolean(_supportsSortDirection, defaultValue: false);
		sortableField.IsSS14RankProfile = GetHiddenBoolean(_isSS14SortField, defaultValue: false);
		sortableField.FQLFormula = _fqlFormula.Value;
		SortableField sortableField2 = sortableField;
		if (_type != null)
		{
			try
			{
				sortableField2.Type = (ManagedType)Enum.Parse(typeof(ManagedType), _type.Value, ignoreCase: true);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1731488055u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Unable to determine ManagedType for value {0}. Ex: {1}", "<PII _type.Value>", ex.GetType());
				sortableField2.Type = (ManagedType)1;
			}
		}
		sortableField2.IsDefault = sortableField2.Display && _radioButton.Checked;
		sortableField2.DefaultSortDirection = ((_sortDirectionDropwDown.SelectedIndex != 0) ? Microsoft.Office.Server.Search.Query.SortDirection.Descending : Microsoft.Office.Server.Search.Query.SortDirection.Ascending);
		return sortableField2;
	}

	private static bool GetHiddenBoolean(HiddenField df, bool defaultValue)
	{
		try
		{
			return bool.Parse(df.Value);
		}
		catch (FormatException ex)
		{
			ULS.SendExceptionTag(1684943981u, ULSCat.msoulscat_SEARCH_Query, ex);
			return defaultValue;
		}
	}
}
