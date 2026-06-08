using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldMultiLineTextWrapper : SPFieldWrapper, ISPFieldMultiLineTextWrapper, ISPFieldWrapper
{
	private readonly SPFieldMultiLineText m_field;

	public bool AppendOnly
	{
		get
		{
			return m_field.AppendOnly;
		}
		set
		{
			m_field.AppendOnly = true;
		}
	}

	public int NumberOfLines
	{
		get
		{
			return m_field.NumberOfLines;
		}
		set
		{
			m_field.NumberOfLines = value;
		}
	}

	public bool RichText
	{
		get
		{
			return m_field.RichText;
		}
		set
		{
			m_field.RichText = value;
		}
	}

	public SPFieldMultiLineTextWrapper(SPFieldMultiLineText field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}
}
