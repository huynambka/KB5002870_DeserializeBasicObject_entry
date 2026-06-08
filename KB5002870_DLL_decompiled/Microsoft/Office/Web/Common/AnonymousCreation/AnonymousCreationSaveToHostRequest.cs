using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Web.Common.AnonymousCreation;

[CLSCompliant(true)]
public abstract class AnonymousCreationSaveToHostRequest : IWireSerializable, IWireDeserializable
{
	protected string _requestNameForLogging;

	private const string FileIdKey = "FileId";

	private const string LcidKey = "Lcid";

	private const string HostKey = "Host";

	public int Lcid { get; set; }

	public string FileId { get; set; }

	public AnonymousCreationDestinationHost Host { get; set; }

	protected AnonymousCreationSaveToHostRequest()
	{
		_requestNameForLogging = "AnonymousCreationSaveToHostRequest";
	}

	public string Serialize()
	{
		return WireSerializer.Serialize(this);
	}

	public virtual void Serialize(IWireSerializer serializer)
	{
		serializer.AddValue("FileId", FileId);
		serializer.AddValue("Lcid", Lcid);
		serializer.AddValue("Host", Host);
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
		switch (key)
		{
		case "FileId":
			FileId = deserializer.GetString();
			break;
		case "Lcid":
			Lcid = deserializer.GetInt();
			break;
		case "Host":
			Host = (AnonymousCreationDestinationHost)checked((int)deserializer.GetEnum());
			break;
		default:
			Log.TraceTag(6070793u, (LogCategory)485, Log.Level.Error, "AnonymousCreationSaveToHostRequest deserialization failed on unexpected [Key: {0}].  Request processing will likely throw.  Is this from a future version?", key.GetFirstXChars(50));
			break;
		}
	}

	public void LogToUls()
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildUlsStatement(stringBuilder);
		Log.TraceTag(6070794u, (LogCategory)485, Log.Level.Info, stringBuilder.ToString());
	}

	protected virtual void BuildUlsStatement(StringBuilder sb)
	{
		sb.AppendFormat(CultureInfo.InvariantCulture, "{0}: [Lcid: {1}] [Host: {2}]", new object[3] { _requestNameForLogging, Lcid, Host });
	}
}
