using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.MicroService.Internal;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "89E8FF5D-851C-468C-A716-B0D09EDCF0D2", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ThumbnailSet), CollectionIndexerMethodClientName = "GetById", OnRESTfulQueryingMethodName = "GetRESTfulQueryResult")]
internal sealed class ThumbnailSetEntitySet : IEnumerable<ThumbnailSet>, IEnumerable
{
	private readonly bool m_allowEnumerationToReadBlobs;

	private readonly FileSystemItem m_item;

	private List<ThumbnailSet> m_thumbnailSetList;

	private static readonly Guid GetOriginalDimensionsFromMediaServiceMetadataKillSwitch = Guid.Parse("728cd98d-a1a5-4978-83dc-3eb575e0d36e");

	private static readonly Guid UseExclusionListForThumbnailsKillSwitch = Guid.Parse("00973476-8333-4fc4-ba29-acc028096e2c");

	internal ThumbnailSetEntitySet(FileSystemItem item, bool allowEnumerationToReadBlobs)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		m_allowEnumerationToReadBlobs = allowEnumerationToReadBlobs;
		m_item = item;
		m_thumbnailSetList = new List<ThumbnailSet>();
	}

	public IEnumerator<ThumbnailSet> GetEnumerator()
	{
		return m_thumbnailSetList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ThumbnailSet GetById(string id)
	{
		if (m_item.IsFolder || id != "0")
		{
			string message = "The specified thumbnail set does not exist.";
			throw new ItemNotFoundFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		return GetFileThumbnail();
	}

	internal void GetRESTfulQueryResult(RESTfulQuery query)
	{
		ThumbnailSet fileThumbnail = GetFileThumbnail();
		if (fileThumbnail != null)
		{
			m_thumbnailSetList.Add(fileThumbnail);
		}
	}

	private ThumbnailSet GetFileThumbnail()
	{
		bool flag = FeatureHelper.Instance.IsEnabled(ExpFeatureId.MediaTAForThumbnail);
		if (!flag && m_item.Item == null)
		{
			return null;
		}
		if (!m_item.IsFolder)
		{
			bool flag2 = false;
			string extension = Path.GetExtension(m_item.Name);
			string item = ((extension.Length > 0 && extension[0] == '.') ? extension.Substring(1) : extension);
			bool flag3 = flag && !MediaTAUrlGenerator.ThumbnailTypesExclusionList.Contains(item);
			bool flag4 = flag3;
			if (FeatureHelper.Instance.IsKilled(UseExclusionListForThumbnailsKillSwitch, "20180124", "UseExclusionListForThumbnailsKillSwitch"))
			{
				ExpFeatureId? value = null;
				flag4 = FileServiceConstants.ExtensionsWithThumbnails.TryGetValue(extension, out value) && (!value.HasValue || FeatureHelper.Instance.IsEnabled(value.GetValueOrDefault()));
			}
			if ((m_item.Item != null && Image.HasAnyValidImageProperty(m_item.Item)) || flag4)
			{
				flag2 = true;
			}
			Lazy<Tuple<int, int>> lazy = null;
			if (m_item.Item != null && !FeatureHelper.Instance.IsKilled(GetOriginalDimensionsFromMediaServiceMetadataKillSwitch, "20180124", "GetOriginalDimensionsFromMediaServiceMetadataKillSwitch"))
			{
				uint? height = null;
				uint? width = null;
				Image fromListItem = Image.GetFromListItem(m_item.Item);
				if (fromListItem != null && fromListItem.Height.HasValue && fromListItem.Width.HasValue)
				{
					height = fromListItem.Height;
					width = fromListItem.Width;
				}
				else
				{
					VideoFacet fromListItem2 = VideoFacet.GetFromListItem(new SPListItemWrapper(m_item.Item));
					if (fromListItem2 != null && fromListItem2.Height.HasValue && fromListItem2.Width.HasValue)
					{
						height = fromListItem2.Height;
						width = fromListItem2.Width;
					}
				}
				if (height.HasValue && width.HasValue)
				{
					lazy = new Lazy<Tuple<int, int>>(() => Tuple.Create((int)width.GetValueOrDefault(), (int)height.GetValueOrDefault()));
				}
			}
			if (lazy == null && m_allowEnumerationToReadBlobs)
			{
				lazy = new Lazy<Tuple<int, int>>(delegate
				{
					FileServiceHelper.GetPreviewImageDimensions(m_item.Item.File, out var width2, out var height2);
					return Tuple.Create(width2, height2);
				});
				if (!flag)
				{
					flag2 = lazy.Value.Item1 != 0;
				}
			}
			if (flag2 && (!flag || flag3))
			{
				return new ThumbnailSet(m_item, lazy);
			}
		}
		return null;
	}
}
