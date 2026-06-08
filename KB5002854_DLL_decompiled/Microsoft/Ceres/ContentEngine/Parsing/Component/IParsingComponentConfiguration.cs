namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

public interface IParsingComponentConfiguration
{
	int MaxSandboxMemory { get; }

	int SandboxConnectionTimeout { get; }

	int SandboxStartRetries { get; }

	int MaxSessionManagerWorkerPoolSize { get; }

	int SandboxDataChunkSize { get; }

	int SandboxParseRetries { get; }

	int SandboxPackTextBufferSize { get; }

	string AuthorizedGroup { get; }

	string AuthorizedAdministratorsGroup { get; }

	int MaxPoolSize { get; }

	int MaxInactiveTime { get; }

	int TimeShare { get; }

	int SessionMaxInactiveTime { get; }

	int MaxNestedDocuments { get; }
}
