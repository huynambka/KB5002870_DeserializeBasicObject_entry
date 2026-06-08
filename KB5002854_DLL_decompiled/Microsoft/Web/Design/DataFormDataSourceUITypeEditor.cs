namespace Microsoft.Web.Design;

internal sealed class DataFormDataSourceUITypeEditor : DataFormUITypeEditor
{
	private DataFormActionList _actionList;

	internal override void SetContent(DataFormActionList actionList)
	{
		_actionList = actionList;
	}

	internal override int ItemCount()
	{
		return _actionList.ItemCount();
	}

	internal override string ItemAt(int index)
	{
		return _actionList.ItemAt(index);
	}
}
