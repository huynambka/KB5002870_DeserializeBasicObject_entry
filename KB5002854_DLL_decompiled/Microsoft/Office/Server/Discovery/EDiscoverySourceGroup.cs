using System;
using System.Collections.Generic;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery;

internal class EDiscoverySourceGroup : BaseSourceGroup
{
	private bool m_endDateSetToNull;

	private bool m_startDateSetToNull;

	internal override List<PickerEntity> AuthorFilter
	{
		get
		{
			return DiscoveryHelper.GetAuthorFilter(m_sourceGroupItem, base.ParentCase.CaseWeb);
		}
		set
		{
			List<PickerEntity> authorFilter = AuthorFilter;
			DiscoveryHelper.SetAuthorFilter(m_sourceGroupItem, base.ParentCase.CaseWeb, value);
			bool flag = true;
			List<PickerEntity> authorFilter2 = AuthorFilter;
			if (authorFilter2 != null && authorFilter != null)
			{
				if (authorFilter2.Count == authorFilter.Count)
				{
					int num = 0;
					foreach (PickerEntity item in authorFilter2)
					{
						bool flag2 = false;
						foreach (PickerEntity item2 in authorFilter)
						{
							if (item2 != null && item != null)
							{
								if (item2.Key == item.Key)
								{
									flag2 = true;
									break;
								}
							}
							else if (item2 == null && item == null)
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							num++;
							continue;
						}
						break;
					}
					if (num == authorFilter2.Count)
					{
						flag = false;
					}
				}
			}
			else if ((authorFilter2 == null || authorFilter2.Count == 0) && (authorFilter == null || authorFilter.Count == 0))
			{
				flag = false;
			}
			if (flag)
			{
				m_queryChanged = true;
			}
		}
	}

	internal override DateTime DateStartFilter
	{
		get
		{
			if (m_startDateSetToNull || m_sourceGroupItem[DlcFieldIds.EDiscoveryStartDateId] == null)
			{
				return DateTime.MinValue;
			}
			return (DateTime)m_sourceGroupItem[DlcFieldIds.EDiscoveryStartDateId];
		}
		set
		{
			UpdateDateProperty(DlcFieldIds.EDiscoveryStartDateId, value, out m_startDateSetToNull);
		}
	}

	internal override DateTime DateEndFilter
	{
		get
		{
			if (m_endDateSetToNull || m_sourceGroupItem[DlcFieldIds.EDiscoveryEndDateId] == null)
			{
				return DateTime.MinValue;
			}
			return (DateTime)m_sourceGroupItem[DlcFieldIds.EDiscoveryEndDateId];
		}
		set
		{
			UpdateDateProperty(DlcFieldIds.EDiscoveryEndDateId, value, out m_endDateSetToNull);
		}
	}

	internal override string DomainFilter
	{
		get
		{
			if (m_sourceGroupItem[DlcFieldIds.EDiscoveryDomainFilterId] == null)
			{
				return string.Empty;
			}
			return (string)m_sourceGroupItem[DlcFieldIds.EDiscoveryDomainFilterId];
		}
		set
		{
			UpdateStringProperty(DlcFieldIds.EDiscoveryDomainFilterId, value);
		}
	}

	internal EDiscoverySourceGroup(SPListItem item, Case parentCase, SourceGroup parent)
		: base(item, parentCase, parent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.SourceGroup))
		{
			throw new ArgumentException("item.ContentTypeId");
		}
	}
}
