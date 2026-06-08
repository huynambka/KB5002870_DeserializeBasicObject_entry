using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectWindowPerformanceLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string HostName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PathName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long NavigationStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UnloadEventStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UnloadEventEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RedirectStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RedirectEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long FetchStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomainLookupStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomainLookupEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ConnectStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ConnectEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RequestStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ResponseStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ResponseEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomLoading { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomInteractive { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomContentLoadedEventStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomContentLoadedEventEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomComplete { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LoadEventStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LoadEventEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RedirectCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int NavigationType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ScriptResourceCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ScriptResourceDownloadStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ScriptResourceDownloadEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ThemeResourceCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ThemeResourceDownloadStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ThemeResourceDownloadEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ImageResourceCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ImageResourceDownloadStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ImageResourceDownloadEnd { get; private set; }

	public ProjectWindowPerformanceLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("UserAgent", out var value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HostName", out value))
		{
			HostName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PathName", out value))
		{
			PathName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("NavigationStart", out value) && value is long)
		{
			NavigationStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("UnloadEventStart", out value) && value is long)
		{
			UnloadEventStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("UnloadEventEnd", out value) && value is long)
		{
			UnloadEventEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RedirectStart", out value) && value is long)
		{
			RedirectStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RedirectEnd", out value) && value is long)
		{
			RedirectEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("FetchStart", out value) && value is long)
		{
			FetchStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DomainLookupStart", out value) && value is long)
		{
			DomainLookupStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DomainLookupEnd", out value) && value is long)
		{
			DomainLookupEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ConnectStart", out value) && value is long)
		{
			ConnectStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ConnectEnd", out value) && value is long)
		{
			ConnectEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RequestStart", out value) && value is long)
		{
			RequestStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ResponseStart", out value) && value is long)
		{
			ResponseStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ResponseEnd", out value) && value is long)
		{
			ResponseEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DomLoading", out value) && value is long)
		{
			DomLoading = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DomInteractive", out value) && value is long)
		{
			DomInteractive = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DomContentLoadedEventStart", out value) && value is long)
		{
			DomContentLoadedEventStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DomContentLoadedEventEnd", out value) && value is long)
		{
			DomContentLoadedEventEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DomComplete", out value) && value is long)
		{
			DomComplete = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LoadEventStart", out value) && value is long)
		{
			LoadEventStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LoadEventEnd", out value) && value is long)
		{
			LoadEventEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RedirectCount", out value) && value is int)
		{
			RedirectCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("NavigationType", out value) && value is int)
		{
			NavigationType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ScriptResourceCount", out value) && value is int)
		{
			ScriptResourceCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ScriptResourceDownloadStart", out value) && value is long)
		{
			ScriptResourceDownloadStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ScriptResourceDownloadEnd", out value) && value is long)
		{
			ScriptResourceDownloadEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ThemeResourceCount", out value) && value is int)
		{
			ThemeResourceCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ThemeResourceDownloadStart", out value) && value is long)
		{
			ThemeResourceDownloadStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ThemeResourceDownloadEnd", out value) && value is long)
		{
			ThemeResourceDownloadEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ImageResourceCount", out value) && value is int)
		{
			ImageResourceCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ImageResourceDownloadStart", out value) && value is long)
		{
			ImageResourceDownloadStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ImageResourceDownloadEnd", out value) && value is long)
		{
			ImageResourceDownloadEnd = (long)value;
		}
	}
}
