using Microsoft.Ceres.DocParsing.Runtime.Client;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

internal class GlobalParsingConfiguration : IGlobalParsingConfiguration
{
	public string ParserSandboxExe { get; set; }

	public string SystemId { get; set; }

	public int MaxSandboxMemory { get; set; }

	public int SandboxConnectionTimeout { get; set; }

	public int SandboxStartRetries { get; set; }

	public string TemporaryFolder { get; set; }

	public int MaxSessionManagerWorkerPoolSize { get; set; }

	public int SandboxDataChunkSize { get; set; }

	public bool SandboxDebug { get; set; }

	public bool SandboxWaitForDebugger { get; set; }

	public int SandboxParseRetries { get; set; }

	public int SandboxPackTextBufferSize { get; set; }

	public string AuthorizedGroup { get; set; }

	public string AuthorizedAdministratorsGroup { get; set; }

	public int MaxPoolSize { get; set; }

	public int MaxInactiveTime { get; set; }

	public int TimeShare { get; set; }

	public int SessionMaxInactiveTime { get; set; }

	public int MaxSandboxRequestWaitTime { get; set; }

	public int MaxNestedDocuments { get; set; }

	public int ParsingTimeout { get; set; }
}
