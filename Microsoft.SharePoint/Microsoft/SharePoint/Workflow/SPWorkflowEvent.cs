using System;
using System.Reflection;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024F6 RID: 9462
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Serializable]
	internal class SPWorkflowEvent : SPAutoSerializingObject
	{
		// Token: 0x060172D3 RID: 94931 RVA: 0x008D8170 File Offset: 0x008D6370
		public SPWorkflowEvent()
		{
			this.Init(Guid.Empty, "", typeof(SPWorkflowEvent), null, false);
		}

		// Token: 0x060172D4 RID: 94932 RVA: 0x008D819B File Offset: 0x008D639B
		public SPWorkflowEvent(Guid eventId)
		{
			this.Init(eventId, "", typeof(SPWorkflowEvent), null, false);
		}

		// Token: 0x060172D5 RID: 94933 RVA: 0x008D81C2 File Offset: 0x008D63C2
		public SPWorkflowEvent(string eventName, Type eventType, object[] eventParameters, bool isActivation)
		{
			this.Init(Guid.Empty, eventName, eventType, eventParameters, isActivation);
		}

		// Token: 0x060172D6 RID: 94934 RVA: 0x008D81E1 File Offset: 0x008D63E1
		public SPWorkflowEvent(Guid eventId, string eventName, Type eventType, object[] eventParameters, bool isActivation)
		{
			this.Init(eventId, eventName, eventType, eventParameters, isActivation);
		}

		// Token: 0x060172D7 RID: 94935 RVA: 0x008D81FD File Offset: 0x008D63FD
		private void Init(Guid Id, string eventName, Type eventType, object[] eventParameters, bool isActivation)
		{
			this.m_eventId = Id;
			this.m_eventName = eventName;
			this.m_typeGuid = eventType.GUID;
			this.m_eventData = eventParameters;
			this.m_isActivation = isActivation;
		}

		// Token: 0x17006EDF RID: 28383
		// (get) Token: 0x060172D8 RID: 94936 RVA: 0x008D8229 File Offset: 0x008D6429
		public Guid Id
		{
			get
			{
				return this.m_eventId;
			}
		}

		// Token: 0x17006EE0 RID: 28384
		// (get) Token: 0x060172D9 RID: 94937 RVA: 0x008D8231 File Offset: 0x008D6431
		// (set) Token: 0x060172DA RID: 94938 RVA: 0x008D8239 File Offset: 0x008D6439
		public SPWorkItem WorkItem
		{
			get
			{
				return this.m_workItem;
			}
			set
			{
				this.m_workItem = value;
			}
		}

		// Token: 0x17006EE1 RID: 28385
		// (get) Token: 0x060172DB RID: 94939 RVA: 0x008D8242 File Offset: 0x008D6442
		// (set) Token: 0x060172DC RID: 94940 RVA: 0x008D824A File Offset: 0x008D644A
		internal int UpdatedTaskId
		{
			get
			{
				return this.m_updatedTaskId;
			}
			set
			{
				this.m_updatedTaskId = value;
			}
		}

		// Token: 0x17006EE2 RID: 28386
		// (get) Token: 0x060172DD RID: 94941 RVA: 0x008D8253 File Offset: 0x008D6453
		// (set) Token: 0x060172DE RID: 94942 RVA: 0x008D825B File Offset: 0x008D645B
		public bool IsActivation
		{
			get
			{
				return this.m_isActivation;
			}
			set
			{
				this.m_isActivation = value;
			}
		}

		// Token: 0x17006EE3 RID: 28387
		// (get) Token: 0x060172DF RID: 94943 RVA: 0x008D8264 File Offset: 0x008D6464
		// (set) Token: 0x060172E0 RID: 94944 RVA: 0x008D826C File Offset: 0x008D646C
		internal bool IsAutostart
		{
			get
			{
				return this.m_isAutostart;
			}
			set
			{
				this.m_isAutostart = value;
			}
		}

		// Token: 0x17006EE4 RID: 28388
		// (get) Token: 0x060172E1 RID: 94945 RVA: 0x008D8275 File Offset: 0x008D6475
		// (set) Token: 0x060172E2 RID: 94946 RVA: 0x008D827D File Offset: 0x008D647D
		public Guid EventType
		{
			get
			{
				return this.m_typeGuid;
			}
			set
			{
				this.m_typeGuid = value;
			}
		}

		// Token: 0x17006EE5 RID: 28389
		// (get) Token: 0x060172E3 RID: 94947 RVA: 0x008D8286 File Offset: 0x008D6486
		// (set) Token: 0x060172E4 RID: 94948 RVA: 0x008D828E File Offset: 0x008D648E
		public string EventName
		{
			get
			{
				return this.m_eventName;
			}
			set
			{
				this.m_eventName = value;
			}
		}

		// Token: 0x17006EE6 RID: 28390
		// (get) Token: 0x060172E5 RID: 94949 RVA: 0x008D8297 File Offset: 0x008D6497
		// (set) Token: 0x060172E6 RID: 94950 RVA: 0x008D829F File Offset: 0x008D649F
		public object[] EventData
		{
			get
			{
				return this.m_eventData;
			}
			set
			{
				this.m_eventData = value;
			}
		}

		// Token: 0x17006EE7 RID: 28391
		// (get) Token: 0x060172E7 RID: 94951 RVA: 0x008D82A8 File Offset: 0x008D64A8
		// (set) Token: 0x060172E8 RID: 94952 RVA: 0x008D82B0 File Offset: 0x008D64B0
		public int RunAsUserId
		{
			get
			{
				return this.m_runAsUserId;
			}
			set
			{
				this.m_runAsUserId = value;
			}
		}

		// Token: 0x0400F019 RID: 61465
		[Persisted]
		private Guid m_eventId;

		// Token: 0x0400F01A RID: 61466
		[NonSerialized]
		private SPWorkItem m_workItem;

		// Token: 0x0400F01B RID: 61467
		[Persisted]
		private int m_updatedTaskId = -1;

		// Token: 0x0400F01C RID: 61468
		[Persisted]
		private bool m_isActivation;

		// Token: 0x0400F01D RID: 61469
		[Persisted]
		private bool m_isAutostart;

		// Token: 0x0400F01E RID: 61470
		[Persisted]
		private Guid m_typeGuid;

		// Token: 0x0400F01F RID: 61471
		[Persisted]
		private string m_eventName;

		// Token: 0x0400F020 RID: 61472
		[Persisted]
		private object[] m_eventData;

		// Token: 0x0400F021 RID: 61473
		[Persisted]
		private int m_runAsUserId;
	}
}
