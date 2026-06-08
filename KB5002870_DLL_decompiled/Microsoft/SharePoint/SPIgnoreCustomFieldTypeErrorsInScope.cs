using System;

namespace Microsoft.SharePoint;

internal class SPIgnoreCustomFieldTypeErrorsInScope : IDisposable
{
	private SPFieldCollection m_collection;

	private bool m_prevValue;

	public SPIgnoreCustomFieldTypeErrorsInScope(SPFieldCollection collection)
	{
		m_collection = collection;
		m_prevValue = m_collection.IgnoreCustomFieldTypeErrors;
		m_collection.IgnoreCustomFieldTypeErrors = true;
	}

	public void Dispose()
	{
		m_collection.IgnoreCustomFieldTypeErrors = m_prevValue;
	}
}
