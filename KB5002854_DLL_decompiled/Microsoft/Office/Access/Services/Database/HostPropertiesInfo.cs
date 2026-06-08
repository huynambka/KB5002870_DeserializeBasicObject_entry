using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Access.Services.Database;

internal class HostPropertiesInfo : IDisposable
{
	public const string hostPropertiesTable = "HostProperties";

	public Dictionary<HostProperty, string> HostProperties;

	public HostPropertiesInfo()
	{
		HostProperties = new Dictionary<HostProperty, string>();
	}

	public SqlString GetSQLCommandTextToCreateHostPropertiesTable()
	{
		string text = string.Join(",", HostProperties.Select((KeyValuePair<HostProperty, string> record) => string.Format(CultureInfo.InvariantCulture, "({0}, {1})", new object[2]
		{
			SqlString.Value(record.Key),
			SqlString.Value(record.Value)
		})));
		return SqlString.Format("IF OBJECT_ID(N'{0}') IS NOT NULL INSERT INTO {0} VALUES {1};", SqlString.QualifiedIdentifier("AccessSystem", "HostProperties"), SqlString.Constant(text));
	}

	public string GetULSEntry()
	{
		return string.Format(CultureInfo.InvariantCulture, "HostProperties.HostPropertiesInfo: {0}", new object[1] { string.Join(";", HostProperties.Select((KeyValuePair<HostProperty, string> record) => string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { record.Key, record.Value }))) });
	}

	public void Dispose()
	{
		HostProperties = null;
	}
}
