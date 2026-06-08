using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldUserWrapper : SPFieldLookupWrapper, ISPFieldUserWrapper, ISPFieldLookupWrapper, ISPFieldWrapper
{
	private readonly SPFieldUser m_field;

	public SPFieldUserSelectionMode SelectionMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return m_field.SelectionMode;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			m_field.SelectionMode = value;
		}
	}

	public SPFieldUserWrapper(SPFieldUser field)
		: base((SPFieldLookup)(object)field)
	{
		m_field = field;
	}
}
