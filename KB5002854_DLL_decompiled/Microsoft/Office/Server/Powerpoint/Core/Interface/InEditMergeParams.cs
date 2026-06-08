using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public sealed class InEditMergeParams : InBaseRenderParams
{
	private bool m_fOverwriteWorkingFile;

	private bool m_fUseModernMerge;

	private bool m_updateDocCopy;

	private bool m_fStreamPreventCrossThreadReading;

	public bool FOverwriteWorkingFile
	{
		get
		{
			return m_fOverwriteWorkingFile;
		}
		set
		{
			m_fOverwriteWorkingFile = value;
		}
	}

	public bool FUseModernMerge
	{
		get
		{
			return m_fUseModernMerge;
		}
		set
		{
			m_fUseModernMerge = value;
		}
	}

	public bool FStreamPreventCrossThreadReading
	{
		get
		{
			return m_fStreamPreventCrossThreadReading;
		}
		set
		{
			m_fStreamPreventCrossThreadReading = value;
		}
	}

	public string BaseFile { get; set; }

	public string RevFile { get; set; }

	public bool UpdateDocDopy
	{
		get
		{
			return m_updateDocCopy;
		}
		set
		{
			m_updateDocCopy = value;
		}
	}
}
