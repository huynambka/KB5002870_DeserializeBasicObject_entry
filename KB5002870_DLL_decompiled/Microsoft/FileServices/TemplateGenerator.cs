using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

internal class TemplateGenerator : ITemplateGenerator
{
	private class KeyCounter
	{
		private int m_currentCount;

		public int NextKeyIdToUse => Interlocked.Increment(ref m_currentCount);
	}

	public const string Telemetry = "?provider=spo&cs=ffNQTW";

	public const string APIBasePath = "/_api/v2.0/drive/";

	public const string MediaBase = "https://media.svc.ms/transform/";

	private Dictionary<string, string> valuesToKeyMapping = new Dictionary<string, string>
	{
		{
			"https://media.svc.ms/transform/",
			PinnedTemplateKeys.mediaBase.ToString()
		},
		{
			"?provider=spo&cs=ffNQTW",
			PinnedTemplateKeys.telemetry.ToString()
		},
		{
			"/_api/v2.0/drive/",
			PinnedTemplateKeys.apiBasePath.ToString()
		}
	};

	private Dictionary<string, string> keysToValuesMapping = new Dictionary<string, string>
	{
		{
			PinnedTemplateKeys.mediaBase.ToString(),
			"https://media.svc.ms/transform/"
		},
		{
			PinnedTemplateKeys.telemetry.ToString(),
			"?provider=spo&cs=ffNQTW"
		},
		{
			PinnedTemplateKeys.apiBasePath.ToString(),
			"/_api/v2.0/drive/"
		}
	};

	private HashSet<string> pinnedKeysLookup = new HashSet<string>
	{
		PinnedTemplateKeys.mediaBase.ToString(),
		PinnedTemplateKeys.telemetry.ToString(),
		PinnedTemplateKeys.apiBasePath.ToString()
	};

	private ConcurrentDictionary<string, KeyCounter> keysCountMapping = new ConcurrentDictionary<string, KeyCounter>();

	private TemplateGenerator()
	{
	}

	public string AddTemplateValue(TemplateKeys keyPrefix, string value)
	{
		string text = keyPrefix.ToString();
		valuesToKeyMapping.TryGetValue(value, out var value2);
		if (string.IsNullOrEmpty(value2))
		{
			KeyCounter orAdd = keysCountMapping.GetOrAdd(text, (string p) => new KeyCounter());
			text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text, orAdd.NextKeyIdToUse });
			keysToValuesMapping.Add(text, value);
			valuesToKeyMapping.Add(value, text);
			return text;
		}
		return value2;
	}

	public string GetJsonKeyValuePairOutput(bool includePinnedTemplateValues = false)
	{
		StringBuilder stringBuilder = new StringBuilder("");
		foreach (string key in keysToValuesMapping.Keys)
		{
			if (includePinnedTemplateValues || !pinnedKeysLookup.Contains(key))
			{
				stringBuilder.AppendFormat("\"{0}\": \"{1}\",", key, keysToValuesMapping[key]);
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "{{ {0} }}", new object[1] { (stringBuilder.Length > 0) ? stringBuilder.ToString(0, stringBuilder.Length - 1) : string.Empty });
	}

	public IDictionary<string, string> GetTemplateValues(bool includePinnedTemplateValues = false)
	{
		return keysToValuesMapping.Where((KeyValuePair<string, string> p) => includePinnedTemplateValues || !pinnedKeysLookup.Contains(p.Key)).ToDictionary((KeyValuePair<string, string> t) => t.Key, (KeyValuePair<string, string> t) => t.Value);
	}

	public string GetPinnedTemplateValue(PinnedTemplateKeys pinnedKey)
	{
		return keysToValuesMapping[pinnedKey.ToString()];
	}

	public static ITemplateGenerator GetTemplateGenerator(IRestRequestProcessor requestProcessor)
	{
		if (requestProcessor != null && requestProcessor.Headers != null && requestProcessor.Headers.ContainsKey("Prefer") && requestProcessor.Headers["Prefer"].Equals("ms-response-templates"))
		{
			return new TemplateGenerator();
		}
		return null;
	}
}
