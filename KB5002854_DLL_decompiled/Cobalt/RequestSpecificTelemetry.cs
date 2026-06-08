using Cobalt.Serialization;

namespace Cobalt;

public abstract class RequestSpecificTelemetry : ICobaltSerializable, IDiagnosticDumpable
{
	public FormattedString DiagnosticDumpName => "RequestSpecific";

	public abstract void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0);

	public abstract object ToDiagnosticDump();
}
