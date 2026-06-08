using Cobalt.Serialization;
using Cobalt.SerializationElements.UserAgent;

namespace Cobalt;

public class CompactUserAgent : ICobaltSerializable, IDiagnosticDumpable
{
	public UserAgentClient.Known.Id ClientId { get; private set; }

	public UserAgentPlatform.Known.Id PlatformId { get; private set; }

	public int MajorClientVersion { get; private set; }

	public int ClientBuildVersion { get; private set; }

	public FormattedString DiagnosticDumpName => "UserAgent";

	public CompactUserAgent(UserAgent userAgent)
	{
		ClientId = userAgent.Client.KnownId;
		PlatformId = userAgent.Platform.KnownId;
		MajorClientVersion = userAgent.ClientBuildNumber.Major;
		ClientBuildVersion = userAgent.ClientBuildNumber.Build;
	}

	public static CompactUserAgent Deserialize(SerializationReader reader)
	{
		CompactUserAgentElement element = CompactUserAgentElement.Deserialize(reader);
		return new CompactUserAgent(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new CompactUserAgentElement
		{
			ClientId = (ulong)ClientId,
			PlatformId = (ulong)PlatformId,
			MajorClientVersion = checked((ulong)MajorClientVersion),
			ClientBuildVersion = checked((ulong)ClientBuildVersion)
		}, idOfRootElement);
	}

	private CompactUserAgent(CompactUserAgentElement element)
	{
		ClientId = (UserAgentClient.Known.Id)checked((uint)element.ClientId);
		PlatformId = (UserAgentPlatform.Known.Id)checked((uint)element.PlatformId);
		checked
		{
			MajorClientVersion = (int)element.MajorClientVersion;
			ClientBuildVersion = (int)element.ClientBuildVersion;
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Client", ClientId);
		diagnosticDumpTable.AddRow("Platform", PlatformId);
		diagnosticDumpTable.AddRow("Version", $"{MajorClientVersion}.{ClientBuildVersion}");
		return diagnosticDumpTable;
	}
}
