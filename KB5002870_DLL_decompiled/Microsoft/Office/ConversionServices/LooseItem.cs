using System.Text;

namespace Microsoft.Office.ConversionServices;

internal class LooseItem
{
	private string m_inputUrl;

	private string m_outputUrl;

	private int m_byteCount;

	internal string InputUrl => m_inputUrl;

	internal string OutputUrl => m_outputUrl;

	internal int ByteCount => m_byteCount;

	internal LooseItem(string inputUrl, string outputUrl)
	{
		m_inputUrl = inputUrl;
		m_outputUrl = outputUrl;
		m_byteCount = Encoding.UTF8.GetByteCount(inputUrl) + Encoding.UTF8.GetByteCount(outputUrl);
	}
}
