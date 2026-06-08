namespace Microsoft.SharePoint.UserCode;

internal enum SPUserCodeContextRole
{
	Client,
	ExecutionHostService,
	WorkerProcess,
	WorkerProcessPartialTrustAppDomain,
	WorkerProcessProxy
}
