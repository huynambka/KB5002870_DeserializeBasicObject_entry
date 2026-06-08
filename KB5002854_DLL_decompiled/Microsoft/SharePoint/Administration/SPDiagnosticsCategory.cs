using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDiagnosticsCategory : SPDiagnosticsItem, IDiagnosticsLevel
{
	private SPDiagnosticsArea m_area;

	private readonly TraceSeverity m_traceDefault;

	private readonly EventSeverity m_eventDefault;

	private TraceSeverity m_traceSeverity;

	private EventSeverity m_eventSeverity;

	private bool m_shadow;

	public TraceSeverity DefaultTraceSeverity => m_traceDefault;

	public EventSeverity DefaultEventSeverity => m_eventDefault;

	public bool Shadow => m_shadow;

	public SPDiagnosticsArea Area
	{
		get
		{
			return m_area;
		}
		internal set
		{
			m_area = value;
		}
	}

	public TraceSeverity TraceSeverity
	{
		get
		{
			return m_traceSeverity;
		}
		set
		{
			m_traceSeverity = SPDiagnosticsService.ValidateSeverity(value);
		}
	}

	public EventSeverity EventSeverity
	{
		get
		{
			return m_eventSeverity;
		}
		set
		{
			m_eventSeverity = SPDiagnosticsService.ValidateSeverity(value);
		}
	}

	[Obsolete("use Name property of SPDiagnoticsCategory")]
	string IDiagnosticsLevel.Id => base.Name;

	public SPDiagnosticsCategory(string name, TraceSeverity traceDefault, EventSeverity eventDefault)
		: this(name, traceDefault, eventDefault, 0u, 0u)
	{
	}

	public SPDiagnosticsCategory(string name, TraceSeverity traceDefault, EventSeverity eventDefault, uint messageId, uint categoryId)
		: this(name, null, traceDefault, eventDefault, messageId, categoryId, hidden: false, shadow: false)
	{
	}

	public SPDiagnosticsCategory(string name, string localizedName, TraceSeverity traceDefault, EventSeverity eventDefault, uint messageId, uint categoryId, bool hidden, bool shadow)
		: base(name, localizedName, messageId, categoryId, hidden)
	{
		m_traceDefault = SPDiagnosticsService.ValidateSeverity(traceDefault);
		m_eventDefault = SPDiagnosticsService.ValidateSeverity(eventDefault);
		TraceSeverity = traceDefault;
		EventSeverity = eventDefault;
		m_shadow = shadow;
	}

	public bool ResetToDefaults()
	{
		if (TraceSeverity != DefaultTraceSeverity || EventSeverity != DefaultEventSeverity)
		{
			TraceSeverity = DefaultTraceSeverity;
			EventSeverity = DefaultEventSeverity;
			return true;
		}
		return false;
	}
}
