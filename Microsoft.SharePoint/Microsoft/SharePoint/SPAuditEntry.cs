using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001294 RID: 4756
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAuditEntry
	{
		// Token: 0x0600BC58 RID: 48216 RVA: 0x004C6E58 File Offset: 0x004C5058
		internal SPAuditEntry(Guid siteId, Guid itemId, SPAuditItemType itemType, int userId, string machineName, string machineIP, string docLocation, SPAuditLocationType locationType, DateTime occurred, SPAuditEventType eventType, string eventName, SPAuditEventSource eventSource, string sourceName, string eventData, int? appPrincipalId)
		{
			this.m_guidSiteId = siteId;
			this.m_guidItemId = itemId;
			this.m_itemType = itemType;
			this.m_userId = userId;
			this.m_appPrincipalId = appPrincipalId;
			this.m_strMachineName = machineName;
			this.m_strMachineIP = machineIP;
			this.m_strDocLocation = docLocation;
			this.m_locationType = locationType;
			this.m_dtOccurred = occurred;
			this.m_event = eventType;
			this.m_strEventName = eventName;
			this.m_eventSource = eventSource;
			this.m_strSourceName = sourceName;
			this.m_strEventData = eventData;
		}

		// Token: 0x17003848 RID: 14408
		// (get) Token: 0x0600BC59 RID: 48217 RVA: 0x004C6EE0 File Offset: 0x004C50E0
		public Guid SiteId
		{
			get
			{
				return this.m_guidSiteId;
			}
		}

		// Token: 0x17003849 RID: 14409
		// (get) Token: 0x0600BC5A RID: 48218 RVA: 0x004C6EE8 File Offset: 0x004C50E8
		public Guid ItemId
		{
			get
			{
				return this.m_guidItemId;
			}
		}

		// Token: 0x1700384A RID: 14410
		// (get) Token: 0x0600BC5B RID: 48219 RVA: 0x004C6EF0 File Offset: 0x004C50F0
		public SPAuditItemType ItemType
		{
			get
			{
				return this.m_itemType;
			}
		}

		// Token: 0x1700384B RID: 14411
		// (get) Token: 0x0600BC5C RID: 48220 RVA: 0x004C6EF8 File Offset: 0x004C50F8
		public int UserId
		{
			get
			{
				return this.m_userId;
			}
		}

		// Token: 0x1700384C RID: 14412
		// (get) Token: 0x0600BC5D RID: 48221 RVA: 0x004C6F00 File Offset: 0x004C5100
		public int? AppPrincipalId
		{
			get
			{
				return this.m_appPrincipalId;
			}
		}

		// Token: 0x1700384D RID: 14413
		// (get) Token: 0x0600BC5E RID: 48222 RVA: 0x004C6F08 File Offset: 0x004C5108
		public string MachineName
		{
			get
			{
				return this.m_strMachineName;
			}
		}

		// Token: 0x1700384E RID: 14414
		// (get) Token: 0x0600BC5F RID: 48223 RVA: 0x004C6F10 File Offset: 0x004C5110
		public string MachineIP
		{
			get
			{
				return this.m_strMachineIP;
			}
		}

		// Token: 0x1700384F RID: 14415
		// (get) Token: 0x0600BC60 RID: 48224 RVA: 0x004C6F18 File Offset: 0x004C5118
		public string DocLocation
		{
			get
			{
				return this.m_strDocLocation;
			}
		}

		// Token: 0x17003850 RID: 14416
		// (get) Token: 0x0600BC61 RID: 48225 RVA: 0x004C6F20 File Offset: 0x004C5120
		public SPAuditLocationType LocationType
		{
			get
			{
				return this.m_locationType;
			}
		}

		// Token: 0x17003851 RID: 14417
		// (get) Token: 0x0600BC62 RID: 48226 RVA: 0x004C6F28 File Offset: 0x004C5128
		public DateTime Occurred
		{
			get
			{
				return this.m_dtOccurred;
			}
		}

		// Token: 0x17003852 RID: 14418
		// (get) Token: 0x0600BC63 RID: 48227 RVA: 0x004C6F30 File Offset: 0x004C5130
		public SPAuditEventType Event
		{
			get
			{
				return this.m_event;
			}
		}

		// Token: 0x17003853 RID: 14419
		// (get) Token: 0x0600BC64 RID: 48228 RVA: 0x004C6F38 File Offset: 0x004C5138
		public string EventName
		{
			get
			{
				return this.m_strEventName;
			}
		}

		// Token: 0x17003854 RID: 14420
		// (get) Token: 0x0600BC65 RID: 48229 RVA: 0x004C6F40 File Offset: 0x004C5140
		public SPAuditEventSource EventSource
		{
			get
			{
				return this.m_eventSource;
			}
		}

		// Token: 0x17003855 RID: 14421
		// (get) Token: 0x0600BC66 RID: 48230 RVA: 0x004C6F48 File Offset: 0x004C5148
		public string SourceName
		{
			get
			{
				return this.m_strSourceName;
			}
		}

		// Token: 0x17003856 RID: 14422
		// (get) Token: 0x0600BC67 RID: 48231 RVA: 0x004C6F50 File Offset: 0x004C5150
		public string EventData
		{
			get
			{
				return this.m_strEventData;
			}
		}

		// Token: 0x0600BC68 RID: 48232 RVA: 0x004C6F58 File Offset: 0x004C5158
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("<AuditEntry>");
			stringBuilder.AppendFormat("<SiteId>{0}</SiteId><ItemId>{1}</ItemId><ItemType>{2}</ItemType>", this.SiteId, this.ItemId, this.ItemType);
			if (this.UserId >= 0)
			{
				stringBuilder.AppendFormat("<UserId>{0}</UserId>", this.UserId);
			}
			if (this.MachineName != null)
			{
				stringBuilder.AppendFormat("<MachineName>{0}</MachineName>", this.MachineName);
			}
			if (this.MachineIP != null)
			{
				stringBuilder.AppendFormat("<MachineIP>{0}</MachineIP>", this.MachineIP);
			}
			if (this.DocLocation != null)
			{
				stringBuilder.AppendFormat("<DocLocation>{0}</DocLocation>", this.DocLocation);
			}
			if (this.LocationType != SPAuditLocationType.Invalid)
			{
				stringBuilder.AppendFormat("<LocationType>{0}</LocationType>", this.LocationType);
			}
			stringBuilder.AppendFormat("<Occurred>{0}</Occurred><Event>{1}</Event>", this.Occurred, this.Event);
			if (this.EventName != null)
			{
				stringBuilder.AppendFormat("<EventName>{0}</EventName>", this.EventName);
			}
			stringBuilder.AppendFormat("<EventSource>{0}</EventSource>", this.EventSource);
			if (this.SourceName != null)
			{
				stringBuilder.AppendFormat("<SourceName>{0}</SourceName>", this.SourceName);
			}
			if (this.EventData != null)
			{
				stringBuilder.AppendFormat("<EventData>{0}</EventData>", this.EventData);
			}
			if (this.AppPrincipalId != null)
			{
				stringBuilder.AppendFormat("<AppPrincipalId>{0}</AppPrincipalId>", this.AppPrincipalId.Value);
			}
			stringBuilder.Append("</AuditEntry>");
			return stringBuilder.ToString();
		}

		// Token: 0x04006F21 RID: 28449
		private Guid m_guidSiteId;

		// Token: 0x04006F22 RID: 28450
		private Guid m_guidItemId;

		// Token: 0x04006F23 RID: 28451
		private SPAuditItemType m_itemType;

		// Token: 0x04006F24 RID: 28452
		private int m_userId;

		// Token: 0x04006F25 RID: 28453
		private int? m_appPrincipalId;

		// Token: 0x04006F26 RID: 28454
		private string m_strMachineName;

		// Token: 0x04006F27 RID: 28455
		private string m_strMachineIP;

		// Token: 0x04006F28 RID: 28456
		private string m_strDocLocation;

		// Token: 0x04006F29 RID: 28457
		private SPAuditLocationType m_locationType;

		// Token: 0x04006F2A RID: 28458
		private DateTime m_dtOccurred;

		// Token: 0x04006F2B RID: 28459
		private SPAuditEventType m_event;

		// Token: 0x04006F2C RID: 28460
		private string m_strEventName;

		// Token: 0x04006F2D RID: 28461
		private SPAuditEventSource m_eventSource;

		// Token: 0x04006F2E RID: 28462
		private string m_strSourceName;

		// Token: 0x04006F2F RID: 28463
		private string m_strEventData;
	}
}
