using System.Globalization;

namespace Microsoft.Web.Design;

internal sealed class DataFormPreviewUITypeEditor : DataFormUITypeEditor
{
	internal static string[] s_rgszPreview = new string[8]
	{
		SR.GetString(SR.Ids.PreviewDefault, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.PreviewAll, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.PreviewOne, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.PreviewFive, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.PreviewTen, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.PreviewNone, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.PreviewFormEdit, CultureInfo.CurrentUICulture),
		SR.GetString(SR.Ids.PreviewFormInsert, CultureInfo.CurrentUICulture)
	};

	private int _dataViewMode;

	private bool _enableEdit;

	private bool _enableInsert;

	internal override int ItemCount()
	{
		if (_dataViewMode == 2)
		{
			int num = 8;
			if (!_enableEdit)
			{
				num--;
			}
			if (!_enableInsert)
			{
				num--;
			}
			return num;
		}
		return 6;
	}

	internal override string ItemAt(int index)
	{
		index = ItemIndex(index);
		return s_rgszPreview[index];
	}

	public override int ItemIndex(int index)
	{
		if (index <= 5)
		{
			return index;
		}
		int num = index - 5;
		if (_enableEdit)
		{
			num--;
		}
		if (num == 0)
		{
			return 6;
		}
		if (_enableInsert)
		{
			num--;
		}
		if (num == 0)
		{
			return 7;
		}
		return index;
	}

	public override int ItemFromIndex(int index)
	{
		if (index <= 5)
		{
			return index;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 2; i++)
		{
			if (i == 0 && _enableEdit)
			{
				num++;
				num2++;
			}
			else if (i == 1 && _enableInsert)
			{
				num++;
				num2++;
			}
			if (num2 == index - 5)
			{
				break;
			}
		}
		return 5 + num;
	}

	internal override void SetContent(DataFormActionList actionList)
	{
		_dataViewMode = actionList.DataViewMode;
		_enableEdit = actionList.EnableEdit;
		_enableInsert = actionList.EnableInsert;
	}
}
