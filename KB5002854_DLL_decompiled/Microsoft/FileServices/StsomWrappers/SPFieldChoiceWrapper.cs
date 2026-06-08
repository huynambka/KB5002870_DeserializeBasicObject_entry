using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldChoiceWrapper : SPFieldMultiChoiceWrapper, ISPFieldChoiceWrapper, ISPFieldMultiChoiceWrapper, ISPFieldWrapper
{
	private readonly SPFieldChoice m_field;

	public SPChoiceFormatType EditFormat
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return m_field.EditFormat;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			m_field.EditFormat = value;
		}
	}

	public SPFieldChoiceWrapper(SPFieldChoice field)
		: base((SPFieldMultiChoice)(object)field)
	{
		m_field = field;
	}
}
