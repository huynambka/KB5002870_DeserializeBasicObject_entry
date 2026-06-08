using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("AE9FF81E-2E5A-48AF-99CF-A4BE302FA881")]
internal sealed class SPFileServiceKnownAppId : SPPersistedObject
{
	internal const string AppScope_WOPI = "wopi";

	internal const string AppScope_FileAlternateStream = "fileStreams";

	[Persisted]
	private string appId;

	[Persisted]
	private string appScope;

	public string AppId
	{
		get
		{
			return appId;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(null, value);
			}
			appId = value;
		}
	}

	public string AppScope
	{
		get
		{
			return appScope;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException(null, value);
			}
			appScope = value;
		}
	}

	public SPFileServiceKnownAppId()
		: this(default(Guid).ToString())
	{
	}

	public SPFileServiceKnownAppId(string appId)
		: this(appId, "wopi")
	{
	}

	public SPFileServiceKnownAppId(string appId, string appScope)
		: base(string.IsNullOrWhiteSpace(appScope) ? appId : string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { appId, appScope }), SPWebService.ContentService)
	{
		this.appId = appId;
		if (string.IsNullOrWhiteSpace(appScope))
		{
			throw new ArgumentNullException("appScope");
		}
		this.appScope = appScope;
	}
}
