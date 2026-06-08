using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Infrastructure;

public interface IExceptionHelper : ISerializable
{
	string GetLocalizedMessage(StandardExceptionMessageTags tag);

	void TraceMessage(string message);

	void LogEvent(string message);
}
