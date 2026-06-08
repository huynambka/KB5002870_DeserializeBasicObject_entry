using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Utility;

public class JSGridPropertyGroup : IPropertyGroup
{
	private long? _utcOffsetTicks = null;

	[PWAProperty(PersistenceType.Never)]
	public string TemplateContainerClientId { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string PWASitePath { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string WebControlId { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string WebServiceName { get; set; }

	[PWAProperty(PersistenceType.IfChanged)]
	public bool ShowTimeWithDates { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public bool ServerInReadOnlyMode { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public string SiteId { get; set; }

	[PWAProperty(PersistenceType.Never)]
	public long UtcOffsetTicks
	{
		get
		{
			if (!_utcOffsetTicks.HasValue)
			{
				if (SPContext.Current != null && SPContext.Current.RegionalSettings != null && SPContext.Current.RegionalSettings.TimeZone != null)
				{
					_utcOffsetTicks = SPUtility.GetTimeSpanFromTimeZone(SPContext.Current.RegionalSettings.TimeZone).Ticks;
				}
				else
				{
					ULS.SendTraceWithCallStackTag(17926344u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Cannot obtain time zone offset from context.  Using default value of 0.");
					_utcOffsetTicks = 0L;
				}
			}
			return _utcOffsetTicks.Value;
		}
		set
		{
			_utcOffsetTicks = value;
		}
	}

	public JSGridPropertyGroup()
	{
		WebServiceName = "PWA.ASMX";
	}
}
