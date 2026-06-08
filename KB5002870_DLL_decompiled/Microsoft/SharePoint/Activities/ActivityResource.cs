using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

internal abstract class ActivityResource
{
	public abstract Guid UniqueId { get; }

	public abstract Guid ListId { get; }

	public abstract Guid WebId { get; }

	public abstract Guid SiteId { get; }

	public abstract Guid OrgId { get; }

	public abstract long? BSN { get; }

	public abstract bool HaveItemId { get; }

	public abstract int ItemId { get; }

	public abstract bool IsFolder { get; }

	public abstract string Title { get; }

	public abstract string ContentTypeId { get; }

	public abstract SPResourcePath Path { get; }

	public abstract SPResourcePath WebPath { get; }

	public abstract string SiteCollectionUrl { get; }

	public abstract SPResourcePath ServerRelativePath { get; }

	public abstract Uri LinkingUri { get; }

	public SPResourcePath FullPath => SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(WebPath.DecodedUrl, Path.DecodedUrl));

	public string Name => System.IO.Path.GetFileName(SPResourcePath.ToDecodedUrl(Path));

	public abstract string GetDirectUrl(bool encode);
}
