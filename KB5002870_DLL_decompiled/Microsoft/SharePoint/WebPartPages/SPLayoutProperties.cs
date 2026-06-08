using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPLayoutProperties
{
	private enum DirtyFlags : byte
	{
		Reset = 0,
		IsClosed = 1,
		ZoneID = 2,
		ZoneIndex = 4,
		ChromeState = 8
	}

	private SPWebPartManager m_manager;

	private System.Web.UI.WebControls.WebParts.WebPart m_webPart;

	private byte m_isDirty;

	private bool m_isClosed;

	private string m_zoneID;

	private int m_zoneIndex;

	private bool m_isClosedValidate;

	private bool m_zoneIDValidate;

	private PartChromeState m_chromeState;

	internal bool IsClosed => m_isClosed;

	internal string ZoneID => m_zoneID;

	internal string PersistedZoneID => m_manager.MapToPersistedZoneID(m_zoneID);

	internal int ZoneIndex
	{
		get
		{
			return m_zoneIndex;
		}
		set
		{
			m_zoneIndex = value;
			m_isDirty |= 4;
		}
	}

	internal PartChromeState ChromeState
	{
		get
		{
			return m_chromeState;
		}
		set
		{
			m_chromeState = value;
			m_isDirty |= 8;
		}
	}

	internal bool IsClosedDirty => (m_isDirty & 1) != 0;

	internal bool ZoneIDDirty => (m_isDirty & 2) != 0;

	internal bool ZoneIndexDirty => (m_isDirty & 4) != 0;

	internal bool ChromeStateDirty => (m_isDirty & 8) != 0;

	internal SPWebPartManager WebPartManager => m_manager;

	internal System.Web.UI.WebControls.WebParts.WebPart WebPart => m_webPart;

	internal bool IsDirty => m_isDirty != 0;

	internal SPLayoutProperties(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (manager == null || webPart == null)
		{
			throw new ArgumentNullException();
		}
		m_manager = manager;
		m_webPart = webPart;
		m_isDirty = 0;
		m_isClosed = m_webPart.IsClosed;
		m_zoneID = m_manager.GetZoneID(m_webPart);
		m_zoneIndex = m_webPart.ZoneIndex;
		m_chromeState = m_webPart.ChromeState;
	}

	internal void Commit()
	{
		if (ZoneIDDirty)
		{
			m_manager.SetZoneID(m_webPart, m_zoneID, m_zoneIDValidate);
		}
		if (ChromeStateDirty)
		{
			m_webPart.ChromeState = m_chromeState;
		}
		if (ZoneIndexDirty)
		{
			m_manager.SetZoneIndex(m_webPart, m_zoneIndex);
		}
		if (IsClosedDirty)
		{
			m_manager.SetIsClosed(m_webPart, m_isClosed, m_isClosedValidate);
			if (m_isClosed)
			{
				m_manager.DisconnectWebPartInternal(m_webPart);
			}
			else
			{
				m_manager.LoadConnectionsState(m_webPart);
			}
		}
	}

	internal void SetIsClosed(bool isClosed, bool validate)
	{
		m_isClosed = isClosed;
		m_isDirty |= 1;
		m_isClosedValidate = validate;
	}

	internal void SetZoneID(string zoneID, bool validate)
	{
		m_zoneID = zoneID;
		m_isDirty |= 2;
		m_zoneIDValidate = validate;
	}
}
