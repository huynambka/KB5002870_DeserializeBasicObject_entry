using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public sealed class InEditResourcesParams : InBaseRenderParams
{
	private uint[] m_masterIdsToBeRendered;

	private bool m_isInHighContrastMode;

	private string m_clientColorSettings;

	public uint[] MasterIdsToBeRendered
	{
		get
		{
			return m_masterIdsToBeRendered;
		}
		set
		{
			m_masterIdsToBeRendered = value;
		}
	}

	public bool IsInHighContrastMode
	{
		get
		{
			return m_isInHighContrastMode;
		}
		set
		{
			m_isInHighContrastMode = value;
		}
	}

	public string ClientColorSettings
	{
		get
		{
			return m_clientColorSettings;
		}
		set
		{
			m_clientColorSettings = value;
		}
	}
}
