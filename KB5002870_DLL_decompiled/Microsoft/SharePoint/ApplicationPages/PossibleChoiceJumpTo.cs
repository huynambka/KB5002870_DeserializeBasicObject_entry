using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class PossibleChoiceJumpTo
{
	private int m_index;

	private JumpToFieldType m_jumpToFieldType;

	private string m_choiceName;

	private string m_selectedValue;

	public string SelectedValue
	{
		get
		{
			return m_selectedValue;
		}
		set
		{
			m_selectedValue = ((value != null) ? value : string.Empty);
		}
	}

	public string ChoiceName
	{
		get
		{
			return m_choiceName;
		}
		set
		{
			m_choiceName = value;
		}
	}

	public PossibleChoiceJumpTo(ListItemCollection jumpToQuestions, string choiceName, string selectedValue, JumpToFieldType jumpToFieldType)
	{
		Init(jumpToQuestions, choiceName, selectedValue, jumpToFieldType, -1);
	}

	public PossibleChoiceJumpTo(ListItemCollection jumpToQuestions, string choiceName, string selectedValue, int index)
	{
		Init(jumpToQuestions, choiceName, selectedValue, JumpToFieldType.JumpToChoiceField, index);
	}

	private void Init(ListItemCollection jumpToQuestions, string choiceName, string selectedValue, JumpToFieldType jumpToFieldType, int index)
	{
		ChoiceName = choiceName;
		SelectedValue = (IsValidSelectedValue(jumpToQuestions, selectedValue) ? selectedValue : string.Empty);
		m_jumpToFieldType = jumpToFieldType;
		m_index = index;
	}

	private bool IsValidSelectedValue(ListItemCollection validValues, string selectedValue)
	{
		foreach (ListItem validValue in validValues)
		{
			if (validValue.Value == selectedValue)
			{
				return true;
			}
		}
		return false;
	}

	public void updateFieldJumpToProperty(SPField field)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		switch (m_jumpToFieldType)
		{
		case JumpToFieldType.JumpToField:
			field.JumpToField = SelectedValue;
			break;
		case JumpToFieldType.JumpToNoField:
		{
			SPFieldBoolean val4 = (SPFieldBoolean)field;
			val4.JumpToNoField = SelectedValue;
			break;
		}
		case JumpToFieldType.JumpToYesField:
		{
			SPFieldBoolean val3 = (SPFieldBoolean)field;
			val3.JumpToYesField = SelectedValue;
			break;
		}
		case JumpToFieldType.JumpToChoiceField:
		{
			SPFieldChoice val2 = (SPFieldChoice)field;
			val2.ChoicesJumpTo[m_index] = SelectedValue;
			break;
		}
		case JumpToFieldType.JumpToFillinChoiceField:
		{
			SPFieldChoice val = (SPFieldChoice)field;
			val.FillinChoiceJumpTo = SelectedValue;
			break;
		}
		}
	}
}
