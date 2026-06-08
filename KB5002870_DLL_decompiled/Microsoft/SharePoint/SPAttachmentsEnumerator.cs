using System.Collections;

namespace Microsoft.SharePoint;

internal class SPAttachmentsEnumerator : IEnumerator
{
	private IEnumerator m_Enum;

	public object Current => SPResourcePath.GetDecodedUrlOrDefault(((SPAttachment)m_Enum.Current).FileName);

	internal SPAttachmentsEnumerator(IEnumerator enumerator)
	{
		m_Enum = enumerator;
	}

	public bool MoveNext()
	{
		return m_Enum.MoveNext();
	}

	public void Reset()
	{
		m_Enum.Reset();
	}
}
