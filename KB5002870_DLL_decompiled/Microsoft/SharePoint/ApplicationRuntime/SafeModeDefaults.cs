using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeModeDefaults
{
	private bool m_allowPageLevelTrace;

	private int m_maxControls;

	private int m_directFileDependencies;

	private int m_totalFileDependencies;

	private bool m_controlCompatMode;

	private bool m_callStack;

	private string m_hash;

	internal bool AllowPageLevelTrace => m_allowPageLevelTrace;

	internal int MaxControls => m_maxControls;

	internal int DirectFileDependencies => m_directFileDependencies;

	internal int TotalFileDependencies => m_totalFileDependencies;

	internal bool ControlCompatMode => m_controlCompatMode;

	internal bool CallStack => m_callStack;

	internal string Hash
	{
		get
		{
			if (m_hash == null)
			{
				StringBuilder stringBuilder = new StringBuilder(20);
				stringBuilder.Append("m");
				stringBuilder.Append(MaxControls);
				stringBuilder.Append("d");
				stringBuilder.Append(DirectFileDependencies);
				stringBuilder.Append("t");
				stringBuilder.Append(TotalFileDependencies);
				stringBuilder.Append("P");
				stringBuilder.Append(AllowPageLevelTrace);
				m_hash = stringBuilder.ToString();
			}
			return m_hash;
		}
	}

	internal SafeModeDefaults(SafeModeConfiguration safeModeConfiguration)
	{
		m_allowPageLevelTrace = safeModeConfiguration.AllowPageLevelTrace;
		m_maxControls = safeModeConfiguration.MaxControls;
		m_directFileDependencies = safeModeConfiguration.DirectFileDependencies;
		m_totalFileDependencies = safeModeConfiguration.TotalFileDependencies;
		m_callStack = safeModeConfiguration.CallStack;
		m_controlCompatMode = safeModeConfiguration.ControlCompatMode;
	}
}
