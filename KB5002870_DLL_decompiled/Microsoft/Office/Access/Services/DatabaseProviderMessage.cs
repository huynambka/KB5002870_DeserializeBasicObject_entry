using System.Runtime.Serialization;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services;

[DataContract]
public sealed class DatabaseProviderMessage
{
	[DataMember]
	public string Message { get; set; }

	[DataMember]
	public DatabaseProviderError Error { get; set; }

	[DataMember]
	public string OriginalStackTrace { get; set; }

	[DataMember]
	public ServerHealthInformation HealthInformation { get; set; }

	public DatabaseProviderMessage()
	{
	}

	public DatabaseProviderMessage(string message, DatabaseProviderError error, string originalStackTrace, ServerHealthInformation healthInformation)
	{
		Message = message;
		Error = error;
		OriginalStackTrace = originalStackTrace;
		HealthInformation = healthInformation;
	}
}
