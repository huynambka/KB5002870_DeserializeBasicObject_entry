using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class RUMUsage : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long NavigationStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UnloadEventStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UnloadEventEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long FetchStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RedirectStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long RedirectEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomainLookupStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DomainLookupEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ConnectStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SecureConnectStart { get; private set; }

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
	public long DomLoadEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LoadEventStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LoadEventEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TTLBFirst { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TTLBLast { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long DownloadStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ParseDeltaStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ParseDeltaEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GCStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long GCEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CSSStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CSSEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long InnerHTMLStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ScriptLoaderStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ScriptLoaderEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long AnimationStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long AnimationEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int PageTransitionType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ClientPLT { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ParallelDownloadStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ParallelDownloadEnd { get; private set; }

	public RUMUsage(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("NavigationStart", out var value) && value is long)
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
		if (entry.CustomProperties.TryGetValue("FetchStart", out value) && value is long)
		{
			FetchStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RedirectStart", out value) && value is long)
		{
			RedirectStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("RedirectEnd", out value) && value is long)
		{
			RedirectEnd = (long)value;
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
		if (entry.CustomProperties.TryGetValue("SecureConnectStart", out value) && value is long)
		{
			SecureConnectStart = (long)value;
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
		if (entry.CustomProperties.TryGetValue("DomLoadEnd", out value) && value is long)
		{
			DomLoadEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LoadEventStart", out value) && value is long)
		{
			LoadEventStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LoadEventEnd", out value) && value is long)
		{
			LoadEventEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TTLBFirst", out value) && value is long)
		{
			TTLBFirst = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TTLBLast", out value) && value is long)
		{
			TTLBLast = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("DownloadStart", out value) && value is long)
		{
			DownloadStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ParseDeltaStart", out value) && value is long)
		{
			ParseDeltaStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ParseDeltaEnd", out value) && value is long)
		{
			ParseDeltaEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GCStart", out value) && value is long)
		{
			GCStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("GCEnd", out value) && value is long)
		{
			GCEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CSSStart", out value) && value is long)
		{
			CSSStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CSSEnd", out value) && value is long)
		{
			CSSEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("InnerHTMLStart", out value) && value is long)
		{
			InnerHTMLStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ScriptLoaderStart", out value) && value is long)
		{
			ScriptLoaderStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ScriptLoaderEnd", out value) && value is long)
		{
			ScriptLoaderEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("AnimationStart", out value) && value is long)
		{
			AnimationStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("AnimationEnd", out value) && value is long)
		{
			AnimationEnd = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("PageTransitionType", out value) && value is int)
		{
			PageTransitionType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ClientPLT", out value) && value is int)
		{
			ClientPLT = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ParallelDownloadStart", out value) && value is long)
		{
			ParallelDownloadStart = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ParallelDownloadEnd", out value) && value is long)
		{
			ParallelDownloadEnd = (long)value;
		}
	}
}
