using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Web.Common.AnonymousCreation;

[CLSCompliant(true)]
public class AnonymousCreationSaveToHostResponse : IWireDeserializable, IWireSerializable
{
	protected string _responseNameForLogging;

	private const string RedirectUrlKey = "RedirectUrl";

	private const string StatusCodeKey = "StatusCode";

	public string RedirectUrl { get; set; }

	public AnonymousCreationSaveToHostStatusCode StatusCode { get; set; }

	public AnonymousCreationSaveToHostResponse()
	{
		_responseNameForLogging = "AnonymousCreationSaveToHostResponse";
	}

	public AnonymousCreationSaveToHostResponse(AnonymousCreationSaveToHostStatusCode statusCode, string redirectUrl)
		: this()
	{
		StatusCode = statusCode;
		RedirectUrl = redirectUrl;
	}

	public string Serialize()
	{
		return WireSerializer.Serialize(this);
	}

	public virtual void Serialize(IWireSerializer serializer)
	{
		serializer.AddValue("RedirectUrl", RedirectUrl);
		serializer.AddValue("StatusCode", (int)StatusCode);
	}

	public virtual void Deserialize(WireDeserializer deserializer)
	{
		foreach (string key in deserializer.GetKeys())
		{
			DeserializeKey(deserializer, key);
		}
	}

	protected virtual void DeserializeKey(WireDeserializer deserializer, string key)
	{
		if (!(key == "RedirectUrl"))
		{
			if (key == "StatusCode")
			{
				StatusCode = (AnonymousCreationSaveToHostStatusCode)deserializer.GetInt();
				return;
			}
			Log.TraceTag(6070795u, (LogCategory)485, Log.Level.Error, "AnonymousCreationSaveToHostResponse deserialization failed on unexpected [Key: {0}].  Is this from a future version?", key.GetFirstXChars(50));
		}
		else
		{
			RedirectUrl = deserializer.GetString();
		}
	}

	public void LogToUls()
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildUlsStatement(stringBuilder);
		Log.TraceTag(6070796u, (LogCategory)485, Log.Level.Info, stringBuilder.ToString());
	}

	protected virtual void BuildUlsStatement(StringBuilder sb)
	{
		sb.AppendFormat(CultureInfo.InvariantCulture, "{0}: [StatusCode: {1}]", new object[2] { _responseNameForLogging, StatusCode });
	}
}
