using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldBooleanWrapper : SPFieldWrapper, ISPFieldBooleanWrapper, ISPFieldWrapper
{
	private readonly SPFieldBoolean m_field;

	public SPFieldBooleanWrapper(SPFieldBoolean field)
		: base((SPField)(object)field)
	{
		m_field = field;
	}
}
