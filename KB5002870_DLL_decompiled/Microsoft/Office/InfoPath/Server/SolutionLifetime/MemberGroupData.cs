using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
public class MemberGroupData
{
	private Guid m_SourceInternal;

	private string m_SourceReference;

	public Guid SourceInternal
	{
		get
		{
			return m_SourceInternal;
		}
		set
		{
			m_SourceInternal = value;
		}
	}

	public string SourceReference
	{
		get
		{
			return m_SourceReference;
		}
		set
		{
			m_SourceReference = value;
		}
	}
}
