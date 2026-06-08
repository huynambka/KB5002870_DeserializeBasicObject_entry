using Microsoft.Office.Word.Server.Conversions;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class BatchJob
{
	private ConversionJobSettings m_settings;

	private byte[] m_userToken;

	private string m_inputRoot;

	private string m_outputRoot;

	internal ConversionJobSettings Settings
	{
		get
		{
			return m_settings;
		}
		set
		{
			m_settings = value;
		}
	}

	internal byte[] UserToken
	{
		get
		{
			return m_userToken;
		}
		set
		{
			m_userToken = value;
		}
	}

	internal string InputRoot
	{
		get
		{
			return m_inputRoot;
		}
		set
		{
			m_inputRoot = value;
		}
	}

	internal string OutputRoot
	{
		get
		{
			return m_outputRoot;
		}
		set
		{
			m_outputRoot = value;
		}
	}
}
