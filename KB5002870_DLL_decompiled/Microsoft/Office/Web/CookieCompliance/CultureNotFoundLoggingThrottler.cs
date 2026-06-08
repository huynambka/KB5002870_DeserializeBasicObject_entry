using System.Collections.Concurrent;
using System.Globalization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.CookieCompliance;

public static class CultureNotFoundLoggingThrottler
{
	private const string LoggingFrequencyBrsName = "CookieComplianceInvalidCultureLoggingFrequency";

	private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, uint>> InvalidCultureOccuranceMaps = new ConcurrentDictionary<string, ConcurrentDictionary<string, uint>>();

	public static void LogCultureNotFoundException(string logCaller, CultureNotFoundException ce)
	{
		if (logCaller == null)
		{
			Log.TraceTag(24945813u, (LogCategory)901, Log.Level.Error, "Null logCaller passed to LogCultureNotFoundException");
			return;
		}
		uint num;
		string text;
		uint num2;
		checked
		{
			num = (uint)Config.GetValue("CookieComplianceInvalidCultureLoggingFrequency", 1000);
			ConcurrentDictionary<string, uint> orAdd = InvalidCultureOccuranceMaps.GetOrAdd(logCaller, new ConcurrentDictionary<string, uint>());
			text = ce.InvalidCultureName + ":" + ce.InvalidCultureId;
			num2 = orAdd.AddOrUpdate(text, 1u, (string _, uint count) => (count >= uint.MaxValue) ? 2u : (count + 1));
		}
		if (num2 == 1)
		{
			Log.TraceTag(24945814u, (LogCategory)901, Log.Level.Warning, "{0} - CultureNotFoundException for culture key '{1}':{2}", logCaller, text, ce.Message);
		}
		else if (num2 % num == 0)
		{
			Log.TraceTag(24945815u, (LogCategory)901, Log.Level.Warning, "{0} - CultureNotFoundException for culture key '{1}': {2} hits (will log again on every {3} hits for this locale)", logCaller, text, num2, num);
		}
	}
}
