using System.Linq;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldMultiChoiceWrapper : SPFieldWrapper, ISPFieldMultiChoiceWrapper, ISPFieldWrapper
{
	private readonly SPFieldMultiChoice m_field;

	public string[] Choices
	{
		get
		{
			return m_field.Choices.OfType<string>().ToArray();
		}
		set
		{
			m_field.Choices.Clear();
			m_field.Choices.AddRange(value);
		}
	}

	public bool FillInChoice
	{
		get
		{
			return m_field.FillInChoice;
		}
		set
		{
			m_field.FillInChoice = value;
		}
	}

	public SPFieldMultiChoiceWrapper(SPFieldMultiChoice field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}
}
