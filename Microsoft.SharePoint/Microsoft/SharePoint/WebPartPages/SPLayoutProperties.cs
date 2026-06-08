using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F0F RID: 12047
	internal sealed class SPLayoutProperties
	{
		// Token: 0x0601D1F3 RID: 119283 RVA: 0x009F7A88 File Offset: 0x009F5C88
		internal SPLayoutProperties(SPWebPartManager manager, WebPart webPart)
		{
			if (manager == null || webPart == null)
			{
				throw new ArgumentNullException();
			}
			this.m_manager = manager;
			this.m_webPart = webPart;
			this.m_isDirty = 0;
			this.m_isClosed = this.m_webPart.IsClosed;
			this.m_zoneID = this.m_manager.GetZoneID(this.m_webPart);
			this.m_zoneIndex = this.m_webPart.ZoneIndex;
			this.m_chromeState = this.m_webPart.ChromeState;
		}

		// Token: 0x0601D1F4 RID: 119284 RVA: 0x009F7B08 File Offset: 0x009F5D08
		internal void Commit()
		{
			if (this.ZoneIDDirty)
			{
				this.m_manager.SetZoneID(this.m_webPart, this.m_zoneID, this.m_zoneIDValidate);
			}
			if (this.ChromeStateDirty)
			{
				this.m_webPart.ChromeState = this.m_chromeState;
			}
			if (this.ZoneIndexDirty)
			{
				this.m_manager.SetZoneIndex(this.m_webPart, this.m_zoneIndex);
			}
			if (this.IsClosedDirty)
			{
				this.m_manager.SetIsClosed(this.m_webPart, this.m_isClosed, this.m_isClosedValidate);
				if (this.m_isClosed)
				{
					this.m_manager.DisconnectWebPartInternal(this.m_webPart);
					return;
				}
				this.m_manager.LoadConnectionsState(this.m_webPart);
			}
		}

		// Token: 0x1700967E RID: 38526
		// (get) Token: 0x0601D1F5 RID: 119285 RVA: 0x009F7BC2 File Offset: 0x009F5DC2
		internal bool IsClosed
		{
			get
			{
				return this.m_isClosed;
			}
		}

		// Token: 0x0601D1F6 RID: 119286 RVA: 0x009F7BCA File Offset: 0x009F5DCA
		internal void SetIsClosed(bool isClosed, bool validate)
		{
			this.m_isClosed = isClosed;
			this.m_isDirty |= 1;
			this.m_isClosedValidate = validate;
		}

		// Token: 0x1700967F RID: 38527
		// (get) Token: 0x0601D1F7 RID: 119287 RVA: 0x009F7BE9 File Offset: 0x009F5DE9
		internal string ZoneID
		{
			get
			{
				return this.m_zoneID;
			}
		}

		// Token: 0x17009680 RID: 38528
		// (get) Token: 0x0601D1F8 RID: 119288 RVA: 0x009F7BF1 File Offset: 0x009F5DF1
		internal string PersistedZoneID
		{
			get
			{
				return this.m_manager.MapToPersistedZoneID(this.m_zoneID);
			}
		}

		// Token: 0x0601D1F9 RID: 119289 RVA: 0x009F7C04 File Offset: 0x009F5E04
		internal void SetZoneID(string zoneID, bool validate)
		{
			this.m_zoneID = zoneID;
			this.m_isDirty |= 2;
			this.m_zoneIDValidate = validate;
		}

		// Token: 0x17009681 RID: 38529
		// (get) Token: 0x0601D1FA RID: 119290 RVA: 0x009F7C23 File Offset: 0x009F5E23
		// (set) Token: 0x0601D1FB RID: 119291 RVA: 0x009F7C2B File Offset: 0x009F5E2B
		internal int ZoneIndex
		{
			get
			{
				return this.m_zoneIndex;
			}
			set
			{
				this.m_zoneIndex = value;
				this.m_isDirty |= 4;
			}
		}

		// Token: 0x17009682 RID: 38530
		// (get) Token: 0x0601D1FC RID: 119292 RVA: 0x009F7C43 File Offset: 0x009F5E43
		// (set) Token: 0x0601D1FD RID: 119293 RVA: 0x009F7C4B File Offset: 0x009F5E4B
		internal PartChromeState ChromeState
		{
			get
			{
				return this.m_chromeState;
			}
			set
			{
				this.m_chromeState = value;
				this.m_isDirty |= 8;
			}
		}

		// Token: 0x17009683 RID: 38531
		// (get) Token: 0x0601D1FE RID: 119294 RVA: 0x009F7C63 File Offset: 0x009F5E63
		internal bool IsClosedDirty
		{
			get
			{
				return (this.m_isDirty & 1) != 0;
			}
		}

		// Token: 0x17009684 RID: 38532
		// (get) Token: 0x0601D1FF RID: 119295 RVA: 0x009F7C73 File Offset: 0x009F5E73
		internal bool ZoneIDDirty
		{
			get
			{
				return (this.m_isDirty & 2) != 0;
			}
		}

		// Token: 0x17009685 RID: 38533
		// (get) Token: 0x0601D200 RID: 119296 RVA: 0x009F7C83 File Offset: 0x009F5E83
		internal bool ZoneIndexDirty
		{
			get
			{
				return (this.m_isDirty & 4) != 0;
			}
		}

		// Token: 0x17009686 RID: 38534
		// (get) Token: 0x0601D201 RID: 119297 RVA: 0x009F7C93 File Offset: 0x009F5E93
		internal bool ChromeStateDirty
		{
			get
			{
				return (this.m_isDirty & 8) != 0;
			}
		}

		// Token: 0x17009687 RID: 38535
		// (get) Token: 0x0601D202 RID: 119298 RVA: 0x009F7CA3 File Offset: 0x009F5EA3
		internal SPWebPartManager WebPartManager
		{
			get
			{
				return this.m_manager;
			}
		}

		// Token: 0x17009688 RID: 38536
		// (get) Token: 0x0601D203 RID: 119299 RVA: 0x009F7CAB File Offset: 0x009F5EAB
		internal WebPart WebPart
		{
			get
			{
				return this.m_webPart;
			}
		}

		// Token: 0x17009689 RID: 38537
		// (get) Token: 0x0601D204 RID: 119300 RVA: 0x009F7CB3 File Offset: 0x009F5EB3
		internal bool IsDirty
		{
			get
			{
				return this.m_isDirty != 0;
			}
		}

		// Token: 0x04018784 RID: 100228
		private SPWebPartManager m_manager;

		// Token: 0x04018785 RID: 100229
		private WebPart m_webPart;

		// Token: 0x04018786 RID: 100230
		private byte m_isDirty;

		// Token: 0x04018787 RID: 100231
		private bool m_isClosed;

		// Token: 0x04018788 RID: 100232
		private string m_zoneID;

		// Token: 0x04018789 RID: 100233
		private int m_zoneIndex;

		// Token: 0x0401878A RID: 100234
		private bool m_isClosedValidate;

		// Token: 0x0401878B RID: 100235
		private bool m_zoneIDValidate;

		// Token: 0x0401878C RID: 100236
		private PartChromeState m_chromeState;

		// Token: 0x02002F10 RID: 12048
		private enum DirtyFlags : byte
		{
			// Token: 0x0401878E RID: 100238
			Reset,
			// Token: 0x0401878F RID: 100239
			IsClosed,
			// Token: 0x04018790 RID: 100240
			ZoneID,
			// Token: 0x04018791 RID: 100241
			ZoneIndex = 4,
			// Token: 0x04018792 RID: 100242
			ChromeState = 8
		}
	}
}
