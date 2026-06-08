using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

internal class Template : IDisposable
{
	private Stream m_stream;

	private string m_culture;

	private bool m_isCaseSensitive;

	private bool m_isAccentSensitive;

	private bool m_isKanaSensitive;

	private bool m_isWidthSensitive;

	private bool m_useSupplementaryCharacters;

	private string m_fileNamePendingDelete;

	public Stream Stream => m_stream;

	public string Culture
	{
		get
		{
			return m_culture;
		}
		set
		{
			m_culture = value;
		}
	}

	public bool IsCaseSensitive
	{
		get
		{
			return m_isCaseSensitive;
		}
		set
		{
			m_isCaseSensitive = value;
		}
	}

	public bool IsAccentSensitive
	{
		get
		{
			return m_isAccentSensitive;
		}
		set
		{
			m_isAccentSensitive = value;
		}
	}

	public bool IsKanaSensitive
	{
		get
		{
			return m_isKanaSensitive;
		}
		set
		{
			m_isKanaSensitive = value;
		}
	}

	public bool IsWidthSensitive
	{
		get
		{
			return m_isWidthSensitive;
		}
		set
		{
			m_isWidthSensitive = value;
		}
	}

	public bool UseSupplementaryCharacters
	{
		get
		{
			return m_useSupplementaryCharacters;
		}
		set
		{
			m_useSupplementaryCharacters = value;
		}
	}

	public Template()
	{
		m_stream = new MemoryStream();
	}

	public Template(string fileName)
	{
		m_stream = File.Open(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
	}

	public Template(byte[] templateData)
	{
		m_stream = new MemoryStream(templateData);
	}

	public static Template LoadFromFileAndDelete(string fileName)
	{
		Template template = new Template();
		template.m_stream = File.OpenRead(fileName);
		template.m_fileNamePendingDelete = fileName;
		return template;
	}

	public void Dispose()
	{
		if (m_stream != null)
		{
			m_stream.Dispose();
		}
		if (m_fileNamePendingDelete != null)
		{
			File.Delete(m_fileNamePendingDelete);
			ULS.SendTraceTag(2159372u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Template.Dispose: Deleted temporary package file: {0}.", m_fileNamePendingDelete);
			m_fileNamePendingDelete = null;
		}
	}
}
