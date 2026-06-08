using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Client;

public static class SchemaVersions
{
	public static readonly Version Version14 = new Version("14.0.0.0");

	public static readonly Version Version15 = new Version("15.0.0.0");

	public static readonly Version CurrentVersion = new Version("15.0.0.0");

	private static ReadOnlyCollection<Version> s_supportedRequestSchemaVersions = new ReadOnlyCollection<Version>(new Version[2]
	{
		new Version("14.0.0.0"),
		new Version("15.0.0.0")
	});

	internal static ReadOnlyCollection<Version> SupportedRequestSchemaVersions => s_supportedRequestSchemaVersions;
}
