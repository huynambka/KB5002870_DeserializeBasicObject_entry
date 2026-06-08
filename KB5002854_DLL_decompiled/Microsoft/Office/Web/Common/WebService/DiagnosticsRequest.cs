using System;
using System.Collections.Generic;
using Common;

namespace Microsoft.Office.Web.Common.WebService;

internal class DiagnosticsRequest : IWireDeserializable
{
	internal string Message { get; private set; }

	internal string File { get; private set; }

	internal int Line { get; private set; }

	internal int Column { get; private set; }

	internal string Stack { get; private set; }

	internal string ClientAppVersion { get; private set; }

	internal OfficeAppType AppType { get; private set; }

	internal OfficeAppMode AppMode { get; private set; }

	internal string SessionStartInfoJson { get; private set; }

	internal string DataPlumber { get; private set; }

	internal bool IsShuttingDown { get; private set; }

	internal string Flight { get; private set; }

	internal bool DeobfuscateWithSourceMaps { get; private set; }

	public void Deserialize(WireDeserializer deserializer)
	{
		using IEnumerator<string> enumerator = deserializer.GetKeys().GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case "Message":
				Message = deserializer.GetString();
				break;
			case "File":
				File = deserializer.GetString();
				break;
			case "Line":
				Line = deserializer.GetInt();
				break;
			case "Column":
				Column = deserializer.GetInt();
				break;
			case "Stack":
				Stack = deserializer.GetString();
				break;
			case "ClientAppVersion":
				ClientAppVersion = deserializer.GetString();
				break;
			case "AppType":
			{
				int num2 = deserializer.GetInt();
				AppType = (Enum.IsDefined(typeof(OfficeAppType), num2) ? ((OfficeAppType)num2) : OfficeAppType.Unknown);
				break;
			}
			case "AppMode":
			{
				int num = deserializer.GetInt();
				AppMode = (Enum.IsDefined(typeof(OfficeAppMode), num) ? ((OfficeAppMode)num) : OfficeAppMode.Unknown);
				break;
			}
			case "DeobfuscateWithSourceMaps":
				DeobfuscateWithSourceMaps = deserializer.GetBoolean();
				break;
			case "SessionStartInfoJson":
				SessionStartInfoJson = deserializer.GetString();
				break;
			case "DataPlumber":
				DataPlumber = deserializer.GetString();
				break;
			case "IsShuttingDown":
				IsShuttingDown = deserializer.GetBoolean();
				break;
			case "Flight":
				Flight = deserializer.GetString();
				break;
			}
		}
	}

	public static DiagnosticsRequest Deserialize(string serialization)
	{
		return new WireDeserializer(serialization).GetObject<DiagnosticsRequest>();
	}
}
