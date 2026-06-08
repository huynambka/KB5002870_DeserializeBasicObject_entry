namespace AbsBlobStore;

internal enum BlobConsistencyCheckResult : uint
{
	Md5CheckOnly = 1u,
	Fail,
	Pass
}
