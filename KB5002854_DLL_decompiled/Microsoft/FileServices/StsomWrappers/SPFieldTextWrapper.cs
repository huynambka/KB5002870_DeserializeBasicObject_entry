using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldTextWrapper : SPFieldWrapper, ISPFieldTextWrapper, ISPFieldWrapper
{
	private readonly SPFieldText m_field;

	public int MaxLength
	{
		get
		{
			return m_field.MaxLength;
		}
		set
		{
			m_field.MaxLength = value;
		}
	}

	public SPFieldTextWrapper(SPFieldText field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}
}
