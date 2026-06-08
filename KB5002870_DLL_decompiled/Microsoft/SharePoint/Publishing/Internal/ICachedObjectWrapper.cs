namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedObjectWrapper : ICacheAble
{
	ICachedObject MajorVersion { get; }

	ICachedListItem MinorVersion { get; }
}
