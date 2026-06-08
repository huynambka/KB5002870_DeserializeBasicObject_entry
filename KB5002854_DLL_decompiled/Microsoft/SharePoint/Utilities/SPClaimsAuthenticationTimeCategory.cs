namespace Microsoft.SharePoint.Utilities;

public enum SPClaimsAuthenticationTimeCategory
{
	None,
	CacheMemoryMiss,
	CacheMemoryHit,
	CacheMemoryHitWithTimeOut,
	CacheVelocityMiss,
	CacheVelocityHit,
	CacheVelocityHitWithTimeOut,
	ClaimsIdentityNotSet
}
