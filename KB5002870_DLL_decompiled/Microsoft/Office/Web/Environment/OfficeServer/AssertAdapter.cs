using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class AssertAdapter : AssertAdapterBase
{
	public override void DebugAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
	}

	public override void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
	}

	public override void ShipAssertTag(uint tag, LogCategory category, bool condition, string message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(tag, UlsMapping.LogCategoryToUlsCategory(category), condition, message);
	}

	public override void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(tag, UlsMapping.LogCategoryToUlsCategory(category), condition, formatString, data);
	}

	public override void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, string formatString, params object[] data)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.ShipAssertTagRemoteProcess(process, nativeThreadId, tag, UlsMapping.LogCategoryToUlsCategory(category), string.Format(CultureInfo.InvariantCulture, formatString, data), null);
		}
		catch (ArgumentNullException)
		{
			Log.ShipAssertTag(tag, (LogCategory)385, condition: false, "This ship assert in ShipAssertTagRemoteProcess occurred with an invalid log string");
			Log.ShipAssertTag(885146u, (LogCategory)385, condition: false, "An invalid log string was passed to the ship assert system.");
		}
		catch (FormatException)
		{
			Log.ShipAssertTag(tag, (LogCategory)385, condition: false, "This ship assert occurred with an invalid log string");
			Log.ShipAssertTag(885147u, (LogCategory)385, condition: false, "An invalid log string was passed to the ship assert system.");
		}
	}
}
