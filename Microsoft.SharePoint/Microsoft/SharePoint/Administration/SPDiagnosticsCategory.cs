using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200085B RID: 2139
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDiagnosticsCategory : SPDiagnosticsItem, IDiagnosticsLevel
	{
		// Token: 0x060057BA RID: 22458 RVA: 0x002A42C9 File Offset: 0x002A24C9
		public SPDiagnosticsCategory(string name, TraceSeverity traceDefault, EventSeverity eventDefault)
			: this(name, traceDefault, eventDefault, 0U, 0U)
		{
		}

		// Token: 0x060057BB RID: 22459 RVA: 0x002A42D8 File Offset: 0x002A24D8
		public SPDiagnosticsCategory(string name, TraceSeverity traceDefault, EventSeverity eventDefault, uint messageId, uint categoryId)
			: this(name, null, traceDefault, eventDefault, messageId, categoryId, false, false)
		{
		}

		// Token: 0x060057BC RID: 22460 RVA: 0x002A42F5 File Offset: 0x002A24F5
		public SPDiagnosticsCategory(string name, string localizedName, TraceSeverity traceDefault, EventSeverity eventDefault, uint messageId, uint categoryId, bool hidden, bool shadow)
			: base(name, localizedName, messageId, categoryId, hidden)
		{
			this.m_traceDefault = SPDiagnosticsService.ValidateSeverity(traceDefault);
			this.m_eventDefault = SPDiagnosticsService.ValidateSeverity(eventDefault);
			this.TraceSeverity = traceDefault;
			this.EventSeverity = eventDefault;
			this.m_shadow = shadow;
		}

		// Token: 0x17001877 RID: 6263
		// (get) Token: 0x060057BD RID: 22461 RVA: 0x002A4335 File Offset: 0x002A2535
		public TraceSeverity DefaultTraceSeverity
		{
			get
			{
				return this.m_traceDefault;
			}
		}

		// Token: 0x17001878 RID: 6264
		// (get) Token: 0x060057BE RID: 22462 RVA: 0x002A433D File Offset: 0x002A253D
		public EventSeverity DefaultEventSeverity
		{
			get
			{
				return this.m_eventDefault;
			}
		}

		// Token: 0x17001879 RID: 6265
		// (get) Token: 0x060057BF RID: 22463 RVA: 0x002A4345 File Offset: 0x002A2545
		public bool Shadow
		{
			get
			{
				return this.m_shadow;
			}
		}

		// Token: 0x1700187A RID: 6266
		// (get) Token: 0x060057C0 RID: 22464 RVA: 0x002A434D File Offset: 0x002A254D
		// (set) Token: 0x060057C1 RID: 22465 RVA: 0x002A4355 File Offset: 0x002A2555
		public SPDiagnosticsArea Area
		{
			get
			{
				return this.m_area;
			}
			internal set
			{
				this.m_area = value;
			}
		}

		// Token: 0x1700187B RID: 6267
		// (get) Token: 0x060057C2 RID: 22466 RVA: 0x002A435E File Offset: 0x002A255E
		// (set) Token: 0x060057C3 RID: 22467 RVA: 0x002A4366 File Offset: 0x002A2566
		public TraceSeverity TraceSeverity
		{
			get
			{
				return this.m_traceSeverity;
			}
			set
			{
				this.m_traceSeverity = SPDiagnosticsService.ValidateSeverity(value);
			}
		}

		// Token: 0x1700187C RID: 6268
		// (get) Token: 0x060057C4 RID: 22468 RVA: 0x002A4374 File Offset: 0x002A2574
		// (set) Token: 0x060057C5 RID: 22469 RVA: 0x002A437C File Offset: 0x002A257C
		public EventSeverity EventSeverity
		{
			get
			{
				return this.m_eventSeverity;
			}
			set
			{
				this.m_eventSeverity = SPDiagnosticsService.ValidateSeverity(value);
			}
		}

		// Token: 0x060057C6 RID: 22470 RVA: 0x002A438A File Offset: 0x002A258A
		public bool ResetToDefaults()
		{
			if (this.TraceSeverity != this.DefaultTraceSeverity || this.EventSeverity != this.DefaultEventSeverity)
			{
				this.TraceSeverity = this.DefaultTraceSeverity;
				this.EventSeverity = this.DefaultEventSeverity;
				return true;
			}
			return false;
		}

		// Token: 0x1700187D RID: 6269
		// (get) Token: 0x060057C7 RID: 22471 RVA: 0x002A43C3 File Offset: 0x002A25C3
		[Obsolete("use Name property of SPDiagnoticsCategory")]
		string IDiagnosticsLevel.Id
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x04003567 RID: 13671
		private SPDiagnosticsArea m_area;

		// Token: 0x04003568 RID: 13672
		private readonly TraceSeverity m_traceDefault;

		// Token: 0x04003569 RID: 13673
		private readonly EventSeverity m_eventDefault;

		// Token: 0x0400356A RID: 13674
		private TraceSeverity m_traceSeverity;

		// Token: 0x0400356B RID: 13675
		private EventSeverity m_eventSeverity;

		// Token: 0x0400356C RID: 13676
		private bool m_shadow;
	}
}
