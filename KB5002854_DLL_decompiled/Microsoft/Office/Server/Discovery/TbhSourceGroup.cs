using System;
using System.Collections.Generic;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery;

internal class TbhSourceGroup : BaseSourceGroup
{
	internal override int ItemHoldPeriod
	{
		get
		{
			if (m_sourceGroupItem[DlcFieldIds.EDiscoveryItemHoldPeriodId] != null)
			{
				return (int)m_sourceGroupItem[DlcFieldIds.EDiscoveryItemHoldPeriodId];
			}
			return 0;
		}
		set
		{
			UpdateNumberProperty(DlcFieldIds.EDiscoveryItemHoldPeriodId, value);
		}
	}

	internal override HoldPeriodType ItemHoldPeriodType
	{
		get
		{
			HoldPeriodType result = HoldPeriodType.Day;
			if (m_sourceGroupItem[DlcFieldIds.EDiscoveryItemHoldPeriodTypeId] != null && !Enum.TryParse<HoldPeriodType>((string)m_sourceGroupItem[DlcFieldIds.EDiscoveryItemHoldPeriodTypeId], out result))
			{
				result = HoldPeriodType.Day;
			}
			return result;
		}
		set
		{
			UpdateStringProperty(DlcFieldIds.EDiscoveryItemHoldPeriodTypeId, value.ToString());
		}
	}

	internal override HoldPeriodSourceColumn ItemHoldPeriodUseCreated
	{
		get
		{
			HoldPeriodSourceColumn result = HoldPeriodSourceColumn.Created;
			if (m_sourceGroupItem[DlcFieldIds.EDiscoveryItemHoldUseCreatedId] != null && !Enum.TryParse<HoldPeriodSourceColumn>((string)m_sourceGroupItem[DlcFieldIds.EDiscoveryItemHoldUseCreatedId], out result))
			{
				result = HoldPeriodSourceColumn.Created;
			}
			return result;
		}
		set
		{
			UpdateStringProperty(DlcFieldIds.EDiscoveryItemHoldUseCreatedId, value.ToString());
		}
	}

	internal override List<PickerEntity> AuthorFilter
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal override DateTime DateStartFilter
	{
		get
		{
			return DateTime.MinValue;
		}
		set
		{
		}
	}

	internal override DateTime DateEndFilter
	{
		get
		{
			return DateTime.MinValue;
		}
		set
		{
		}
	}

	internal override string DomainFilter
	{
		get
		{
			return string.Empty;
		}
		set
		{
		}
	}

	internal TbhSourceGroup(SPListItem item, Case parentCase, SourceGroup parent)
		: base(item, parentCase, parent)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.ComplianceSourceGroup))
		{
			throw new ArgumentException("item.ContentTypeId");
		}
	}
}
