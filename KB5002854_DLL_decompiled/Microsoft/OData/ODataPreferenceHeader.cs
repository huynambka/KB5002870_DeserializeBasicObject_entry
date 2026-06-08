using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.OData;

public class ODataPreferenceHeader
{
	private const string ReturnPreferenceTokenName = "return";

	private const string ReturnRepresentationPreferenceTokenValue = "representation";

	private const string ReturnMinimalPreferenceTokenValue = "minimal";

	private const string ODataAnnotationPreferenceToken = "odata.include-annotations";

	private const string RespondAsyncPreferenceToken = "respond-async";

	private const string WaitPreferenceTokenName = "wait";

	private const string ODataContinueOnErrorPreferenceToken = "odata.continue-on-error";

	private const string ODataMaxPageSizePreferenceToken = "odata.maxpagesize";

	private const string ODataTrackChangesPreferenceToken = "odata.track-changes";

	private const string PreferHeaderName = "Prefer";

	private const string PreferenceAppliedHeaderName = "Preference-Applied";

	private static readonly KeyValuePair<string, string>[] EmptyParameters = new KeyValuePair<string, string>[0];

	private static readonly HttpHeaderValueElement ContinueOnErrorPreference = new HttpHeaderValueElement("odata.continue-on-error", null, EmptyParameters);

	private static readonly HttpHeaderValueElement ReturnMinimalPreference = new HttpHeaderValueElement("return", "minimal", EmptyParameters);

	private static readonly HttpHeaderValueElement ReturnRepresentationPreference = new HttpHeaderValueElement("return", "representation", EmptyParameters);

	private static readonly HttpHeaderValueElement RespondAsyncPreference = new HttpHeaderValueElement("respond-async", null, EmptyParameters);

	private static readonly HttpHeaderValueElement TrackChangesPreference = new HttpHeaderValueElement("odata.track-changes", null, EmptyParameters);

	private readonly ODataMessage message;

	private readonly string preferenceHeaderName;

	private HttpHeaderValue preferences;

	public bool? ReturnContent
	{
		get
		{
			HttpHeaderValueElement httpHeaderValueElement = Get("return");
			if (httpHeaderValueElement != null)
			{
				if (httpHeaderValueElement.Value.ToLowerInvariant().Equals("representation"))
				{
					return true;
				}
				if (httpHeaderValueElement.Value.ToLowerInvariant().Equals("minimal"))
				{
					return false;
				}
			}
			return null;
		}
		set
		{
			Clear("return");
			if (value == true)
			{
				Set(ReturnRepresentationPreference);
			}
			if (value == false)
			{
				Set(ReturnMinimalPreference);
			}
		}
	}

	public string AnnotationFilter
	{
		get
		{
			return Get("odata.include-annotations")?.Value.Trim('"');
		}
		set
		{
			ExceptionUtils.CheckArgumentStringNotEmpty(value, "AnnotationFilter");
			if (value == null)
			{
				Clear("odata.include-annotations");
			}
			else
			{
				Set(new HttpHeaderValueElement("odata.include-annotations", AddQuotes(value), EmptyParameters));
			}
		}
	}

	public bool RespondAsync
	{
		get
		{
			return Get("respond-async") != null;
		}
		set
		{
			if (value)
			{
				Set(RespondAsyncPreference);
			}
			else
			{
				Clear("respond-async");
			}
		}
	}

	public int? Wait
	{
		get
		{
			HttpHeaderValueElement httpHeaderValueElement = Get("wait");
			if (httpHeaderValueElement != null)
			{
				if (int.TryParse(httpHeaderValueElement.Value, out var result))
				{
					return result;
				}
				throw new ODataException(string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for {1} preference header found. The {1} preference header requires an integer value.", new object[2] { httpHeaderValueElement.Value, "wait" }));
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				Set(new HttpHeaderValueElement("wait", string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value }), EmptyParameters));
			}
			else
			{
				Clear("wait");
			}
		}
	}

	public bool ContinueOnError
	{
		get
		{
			return Get("odata.continue-on-error") != null;
		}
		set
		{
			if (value)
			{
				Set(ContinueOnErrorPreference);
			}
			else
			{
				Clear("odata.continue-on-error");
			}
		}
	}

	public int? MaxPageSize
	{
		get
		{
			HttpHeaderValueElement httpHeaderValueElement = Get("odata.maxpagesize");
			if (httpHeaderValueElement != null)
			{
				if (int.TryParse(httpHeaderValueElement.Value, out var result))
				{
					return result;
				}
				throw new ODataException(string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for {1} preference header found. The {1} preference header requires an integer value.", new object[2] { httpHeaderValueElement.Value, "odata.maxpagesize" }));
			}
			return null;
		}
		set
		{
			if (value.HasValue)
			{
				Set(new HttpHeaderValueElement("odata.maxpagesize", string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { value.Value }), EmptyParameters));
			}
			else
			{
				Clear("odata.maxpagesize");
			}
		}
	}

	public bool TrackChanges
	{
		get
		{
			return Get("odata.track-changes") != null;
		}
		set
		{
			if (value)
			{
				Set(TrackChangesPreference);
			}
			else
			{
				Clear("odata.track-changes");
			}
		}
	}

	private HttpHeaderValue Preferences => preferences ?? (preferences = ParsePreferences());

	internal ODataPreferenceHeader(IODataRequestMessage requestMessage)
	{
		message = new ODataRequestMessage(requestMessage, writing: true, enableMessageStreamDisposal: false, -1L);
		preferenceHeaderName = "Prefer";
	}

	internal ODataPreferenceHeader(IODataResponseMessage responseMessage)
	{
		message = new ODataResponseMessage(responseMessage, writing: true, enableMessageStreamDisposal: false, -1L);
		preferenceHeaderName = "Preference-Applied";
	}

	protected void Clear(string preference)
	{
		if (Preferences.Remove(preference))
		{
			SetPreferencesToMessageHeader();
		}
	}

	protected void Set(HttpHeaderValueElement preference)
	{
		Preferences[preference.Name] = preference;
		SetPreferencesToMessageHeader();
	}

	protected HttpHeaderValueElement Get(string preferenceName)
	{
		if (!Preferences.TryGetValue(preferenceName, out var value))
		{
			return null;
		}
		return value;
	}

	private static string AddQuotes(string text)
	{
		return "\"" + text + "\"";
	}

	private HttpHeaderValue ParsePreferences()
	{
		string header = message.GetHeader(preferenceHeaderName);
		HttpHeaderValueLexer httpHeaderValueLexer = HttpHeaderValueLexer.Create(preferenceHeaderName, header);
		return httpHeaderValueLexer.ToHttpHeaderValue();
	}

	private void SetPreferencesToMessageHeader()
	{
		message.SetHeader(preferenceHeaderName, Preferences.ToString());
	}
}
