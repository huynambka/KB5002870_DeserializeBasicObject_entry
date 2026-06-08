using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedItemWrapper
{
	internal const int ListEmptySize = 40;

	internal const int ListEntrySize = 10;

	internal const int DictionaryEmptySize = 50;

	internal const int DictionaryEntrySize = 30;

	internal const int ThreadSafeCacheEmptySize = 250;

	internal const int ThreadSafeCacheEntrySize = 35;

	internal const int ObjectSize = 4;

	internal const int Int32Size = 4;

	internal const int GuidSize = 16;

	private readonly SharedItem sharedItem;

	private int estimatedSize;

	private readonly ItemType itemType;

	internal int EstimatedSize => estimatedSize;

	internal SharedItem Item => sharedItem;

	internal ItemType Type => itemType;

	private SharedItemWrapper()
	{
	}

	internal SharedItemWrapper(SharedTerm term)
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		sharedItem = term;
		itemType = ItemType.Term;
		InitializeEstimatedSize();
		checked
		{
			estimatedSize += EstimateSize(term.IsDeleted);
			estimatedSize += EstimateSize(term.IsDeprecated);
			estimatedSize += EstimateSize(term.LastUsedTime);
			estimatedSize += EstimateSize(term.Owner);
			estimatedSize += EstimateSize(term.UseCount);
			estimatedSize += 50;
			estimatedSize += 4 * term.DefaultLabels.Count;
			foreach (KeyValuePair<int, string> defaultLabel in term.DefaultLabels)
			{
				estimatedSize += 30;
				estimatedSize += EstimateSize(defaultLabel.Value);
			}
			estimatedSize += 50;
			estimatedSize += 4 * term.NonDefaultLabels.Count;
			foreach (KeyValuePair<int, List<string>> nonDefaultLabel in term.NonDefaultLabels)
			{
				estimatedSize += 30;
				estimatedSize += 40;
				if (nonDefaultLabel.Value == null)
				{
					continue;
				}
				foreach (string item in nonDefaultLabel.Value)
				{
					estimatedSize += 10;
					estimatedSize += EstimateSize(item);
				}
			}
			estimatedSize += 50;
			estimatedSize += 4 * term.Descriptions.Count;
			foreach (KeyValuePair<int, string> description in term.Descriptions)
			{
				estimatedSize += 30;
				estimatedSize += EstimateSize(description.Value);
			}
			estimatedSize += EstimateDictionarySize(term.CustomProperties);
			estimatedSize += 50;
			estimatedSize += 4 * term.Memberships.Count;
			foreach (KeyValuePair<int, SharedTermMembership> membership in term.Memberships)
			{
				estimatedSize += 30;
				SharedTermMembership value = membership.Value;
				if (value != null)
				{
					estimatedSize += EstimateSize(value.TermSetId);
					estimatedSize += EstimateSize(value.TermId);
					estimatedSize += EstimateSize(value.IsAvailableForTagging);
					estimatedSize += EstimateSize(value.CustomSortOrder);
					estimatedSize += EstimateSize(value.IsSource);
					estimatedSize += EstimateSize(value.ParentTermId);
					estimatedSize += 40;
					estimatedSize += 14 * value.ChildTermIds.Count;
					estimatedSize += 50;
					foreach (KeyValuePair<int, List<Guid>> sortedChildUniqueId in value.SortedChildUniqueIds)
					{
						estimatedSize += 30;
						estimatedSize += 4;
						estimatedSize += 40;
						if (sortedChildUniqueId.Value != null)
						{
							estimatedSize += 26 * sortedChildUniqueId.Value.Count;
							continue;
						}
						ULS.SendTraceTag(7356830u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "SortedChildUniqueIds of term {0} for term set {1} and language {2} is null", term.UniqueId, membership.Key, sortedChildUniqueId.Key);
					}
					estimatedSize += EstimateDictionarySize(value.LocalCustomProperties);
					if (value is SharedTermMembershipWithFullPath sharedTermMembershipWithFullPath)
					{
						estimatedSize += sharedTermMembershipWithFullPath.EstimatedExtraSize;
					}
				}
				else
				{
					ULS.SendTraceTag(7356831u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Membership of term {0} for term set {1} is null", term.UniqueId, membership.Key);
				}
			}
		}
	}

	internal SharedItemWrapper(SharedTermSet termSet)
	{
		CommonUtilities.ConfirmNotNull(termSet, "termSet");
		sharedItem = termSet;
		itemType = ItemType.TermSet;
		InitializeEstimatedSize();
		checked
		{
			estimatedSize += EstimateSize(termSet.Description);
			estimatedSize += EstimateSize(termSet.GroupId);
			estimatedSize += EstimateSize(termSet.IsAvailableForTagging);
			estimatedSize += EstimateSize(termSet.IsOpen);
			estimatedSize += EstimateSize(termSet.AllNames);
			estimatedSize += EstimateSize(termSet.Owner);
			estimatedSize += EstimateSize(termSet.CustomSortOrder);
			estimatedSize += EstimateSize(termSet.Stakeholders);
			estimatedSize += EstimateSize(termSet.Contact);
			estimatedSize += EstimateSize(termSet.Type);
			estimatedSize += 40;
			estimatedSize += 14 * termSet.RootTermIds.Count;
			estimatedSize += EstimateDictionarySize(termSet.CustomProperties);
		}
	}

	internal SharedItemWrapper(SharedGroup group)
	{
		CommonUtilities.ConfirmNotNull(group, "group");
		sharedItem = group;
		itemType = ItemType.Group;
		InitializeEstimatedSize();
		checked
		{
			estimatedSize += EstimateSize(group.Description);
			estimatedSize += EstimateSize(group.Name);
			estimatedSize += 40;
			estimatedSize += 14 * group.TermSetIds.Count;
			estimatedSize += 40;
			estimatedSize += 26 * group.SiteCollectionIds.Count;
			estimatedSize += 40;
			foreach (string siteCollectionUrl in group.SiteCollectionUrls)
			{
				estimatedSize += 10;
				estimatedSize += EstimateSize(siteCollectionUrl);
			}
		}
	}

	internal static int EstimateSize(object value)
	{
		if (value != null)
		{
			int result = 0;
			if (value is ValueType)
			{
				result = ((value is DateTime) ? 8 : ((!(value is Enum)) ? Marshal.SizeOf(value) : Marshal.SizeOf(Enum.GetUnderlyingType(value.GetType()))));
			}
			else if (value is string text)
			{
				result = checked(NextPowerOfTwo(text.Length * 2) + 4);
			}
			return result;
		}
		return 0;
	}

	internal static int NextPowerOfTwo(int x)
	{
		checked
		{
			if (x > 0)
			{
				x--;
				x |= x >> 1;
				x |= x >> 2;
				x |= x >> 4;
				x |= x >> 8;
				x |= x >> 16;
				return x + 1;
			}
			return x;
		}
	}

	private void InitializeEstimatedSize()
	{
		checked
		{
			estimatedSize += EstimateSize(sharedItem.CreatedTime);
			estimatedSize += EstimateSize(sharedItem.Id);
			estimatedSize += EstimateSize(sharedItem.LastModifiedTime);
			estimatedSize += EstimateSize(sharedItem.PartitionId);
			estimatedSize += EstimateSize(sharedItem.UniqueId);
		}
	}

	private static int EstimateDictionarySize<KeyType, ValueType>(Dictionary<KeyType, ValueType> dictionary)
	{
		CommonUtilities.ConfirmNotNull(dictionary, "dictionary");
		int num = 0;
		checked
		{
			num += 50;
			num += 30 * dictionary.Count;
			foreach (KeyValuePair<KeyType, ValueType> item in dictionary)
			{
				num += EstimateSize(item.Key);
				num += EstimateSize(item.Value);
			}
			return num;
		}
	}
}
