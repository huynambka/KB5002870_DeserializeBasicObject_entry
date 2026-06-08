namespace Cobalt;

[AutoRandomEnum]
public enum ComponentId : uint
{
	Nil = 0u,
	Unknown = 1u,
	Untracked = 2u,
	CobaltStart = 100u,
	Cobalt = 101u,
	Graph = 102u,
	PersistedGraph = 103u,
	BxStore = 104u,
	CommitBuffer = 105u,
	BlobAggregator = 106u,
	ProtocolDeserialization = 107u,
	ProtocolSerialization = 108u,
	XorHashing = 109u,
	GenericFda = 110u,
	CellStorage = 111u,
	HttpRequestHandling = 112u,
	RequestProcessing = 113u,
	CobaltFile = 114u,
	CobaltRequests = 115u,
	LocalBackingStore = 116u,
	PluggableFda = 117u,
	StreamFda = 118u,
	FileSystemHostBlobStore = 119u,
	HostBlobStoreEmptyOverride = 120u,
	HostBlobStorePreSeeded = 121u,
	LocalHostBlobStore = 122u,
	PackagingFda = 123u,
	DataElementGraph = 124u,
	DataElementDeserialization = 125u,
	Memory = 126u,
	RequestBatch = 127u,
	GuidTable = 128u,
	FdaManager = 129u,
	HashedGuid = 130u,
	FileHashing = 131u,
	FilterMax = 132u,
	CellGraph = 133u,
	StreamStorage = 134u,
	DebugTrace = 135u,
	GenericFdaDoctor = 136u,
	CellDoctor = 137u,
	Repair = 138u,
	ZipCheck = 139u,
	CoherencyFailure = 140u,
	LocksAndCoauth = 141u,
	ExceptionLogging = 142u,
	DataElementGraphBlobStore = 143u,
	CellStorageNew = 144u,
	DataElementGraphNew = 145u,
	PerformanceTracing = 146u,
	StreamGraphStore = 147u,
	RequestBatchExecutor = 148u,
	UnitOfChangeAnalysis = 149u,
	ZipUnitOfChangeAnalysis = 150u,
	FilterMaxUnitOfChangeAnalysis = 151u,
	BxStoreEmptyOverride = 152u,
	StreamGraph = 153u,
	TemporaryBufferBytes = 154u,
	StreamCopy = 155u,
	BxBtree = 156u,
	Btree = 157u,
	RealtimeChannel = 158u,
	Context = 159u,
	Instrumentation = 160u,
	GenericDataElementGraphStore = 161u,
	ParallelHostBlobStore = 162u,
	CacheHostBlobStore = 163u,
	TwoPhaseJobQueue = 164u,
	CobaltFinish = 165u,
	[Component(ComponentCategory.Network)]
	BlockedOnReceivingChunks = 166u,
	[Component(ComponentCategory.Network)]
	ResponseTransmission = 167u,
	SharePointIdsStart = 10000u,
	[Component(ComponentCategory.SharePoint)]
	SharePoint = 10001u,
	[Component(ComponentCategory.SharePoint)]
	SharePointMonitoredScopes = 10002u,
	[Component(ComponentCategory.SharePoint)]
	SavePipeline = 10003u,
	[Component(ComponentCategory.SharePoint)]
	SharePointTempBytes = 10004u,
	[Component(ComponentCategory.SharePoint)]
	SharePointAvScanning = 10005u,
	[Component(ComponentCategory.SharePoint)]
	SharePointShreddedUpgrade = 10006u,
	[Component(ComponentCategory.SharePoint)]
	SharePointCobaltRequestProcessing = 10007u,
	[Component(ComponentCategory.SharePoint)]
	SharePointHostBlobStore = 10008u,
	[Component(ComponentCategory.SharePoint)]
	SharePointRequestModule = 10009u,
	[Component(ComponentCategory.SharePoint)]
	SharePointFileSyncService = 10010u,
	[Component(ComponentCategory.SharePoint)]
	SharePointCoauthProcessing = 10011u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuth = 10012u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuthExtractValidateToken = 10013u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuthCreateProofToken = 10014u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuthReadToken = 10015u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuthValidateToken = 10016u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuthValidatePolicies = 10017u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuthSignInProofToken = 10018u,
	[Component(ComponentCategory.SharePointAuthentication)]
	OAuthReadSessionTokenFromCache = 10019u,
	[Component(ComponentCategory.SharePoint)]
	SharePointInstrumentation = 10020u,
	[Component(ComponentCategory.SharePoint)]
	SharePointStreamIO = 10021u,
	[Component(ComponentCategory.SharePoint)]
	SharePointXorHashing = 10022u,
	[Component(ComponentCategory.SharePoint)]
	SqlBlobStore = 10023u,
	[Component(ComponentCategory.SharePoint)]
	RbsBlobStore = 10024u,
	[Component(ComponentCategory.SharePoint)]
	AbsBlobStore = 10025u,
	[Component(ComponentCategory.SharePoint)]
	FileStoreBlobReader = 10026u,
	[Component(ComponentCategory.SharePoint)]
	AzureBlobRead = 10027u,
	[Component(ComponentCategory.SharePoint)]
	AzureBlobWrite = 10028u,
	[Component(ComponentCategory.SharePoint)]
	SPRequestModuleBeginRequestHandler = 10029u,
	[Component(ComponentCategory.SharePoint)]
	SPRequestModuleEndRequestHandler = 10030u,
	[Component(ComponentCategory.SharePoint)]
	InitializeSPRequest = 10031u,
	[Component(ComponentCategory.SharePoint)]
	OpenWebInternal = 10032u,
	[Component(ComponentCategory.SharePoint)]
	SPSqlClient = 10033u,
	[Component(ComponentCategory.SharePoint)]
	SPMonitoredScope = 10034u,
	[Component(ComponentCategory.SharePoint)]
	SPReliabilityMonitor = 10035u,
	[Component(ComponentCategory.SharePointClientService)]
	PreClientSvc = 10036u,
	[Component(ComponentCategory.SharePointClientService)]
	PostClientSvc = 10037u,
	[Component(ComponentCategory.SharePointClientService)]
	ClientSvcProcessRestQuery = 10038u,
	[Component(ComponentCategory.SharePointClientService)]
	ClientSvcHostBeginRequest = 10039u,
	[Component(ComponentCategory.SharePointClientService)]
	ClientSvcHostEndRequest = 10040u,
	[Component(ComponentCategory.SharePointClientService)]
	ClientSvcWcfStreamCopy = 10041u,
	[Component(ComponentCategory.SharePointClientService)]
	ClientSvcWcfRead = 10042u,
	[Component(ComponentCategory.SharePointClientService)]
	ClientSvcWcfWrite = 10043u,
	[Component(ComponentCategory.SharePointFileSystem)]
	Fsv2GetStreamContent = 10044u,
	[Component(ComponentCategory.SharePointFileSystem)]
	Fsv2GetDriveById = 10045u,
	[Component(ComponentCategory.SharePointFileSystem)]
	Fsv2GetItemById = 10046u,
	[Component(ComponentCategory.SharePointFileSystem)]
	Fsv2GetItemVersions = 10047u,
	[Component(ComponentCategory.SharePoint)]
	FsmGetBlobsByIdFilling = 10048u,
	[Component(ComponentCategory.SharePoint)]
	FsmGetBlobsAfterBSN = 10049u,
	[Component(ComponentCategory.SharePoint)]
	FsmGenerateXorHash = 10050u,
	[Component(ComponentCategory.SharePoint)]
	FsmGetStreamInfo = 10051u,
	[Component(ComponentCategory.SharePoint)]
	FsmComputeStreamsToWrite = 10052u,
	[Component(ComponentCategory.SharePoint)]
	FsmSetStreams = 10053u,
	[Component(ComponentCategory.SharePoint)]
	FsmCopyLockBytes = 10054u,
	[Component(ComponentCategory.SharePoint)]
	BlobLocatorRetrieval = 10055u,
	[Component(ComponentCategory.SharePoint)]
	BlockedOnHostBlobRetrieval = 10056u,
	SharePointIdsFinish = 10057u,
	CobaltDebuggerStart = 20000u,
	[Component(ComponentCategory.CobaltDebugger)]
	CobaltDebugger = 20001u,
	CobaltDebuggerFinish = 1000u,
	TestsStart = 30000u,
	Tests = 30001u,
	TestEnd = 30002u,
	CustomStart = 10000000u
}
