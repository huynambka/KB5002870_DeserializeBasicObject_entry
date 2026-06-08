using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class EntityLinksDataSetExtensions
{
	internal static EntityLinkDalBase.EntityLinkInfo2UdtRecord ToUdt2(this EntityLinksDataSet.EntityLinksRow entityLinkRow)
	{
		EntityLinkDalBase.EntityLinkInfo2UdtRecord entityLinkInfo2UdtRecord = new EntityLinkDalBase.EntityLinkInfo2UdtRecord();
		entityLinkInfo2UdtRecord.ENTITY_LINK_UID = entityLinkRow.ENTITY_LINK_UID;
		entityLinkInfo2UdtRecord.ENTITY_UID = entityLinkRow.ENTITY_UID;
		entityLinkInfo2UdtRecord.PROPERTY_TYPE = entityLinkRow.PROPERTY_TYPE;
		entityLinkInfo2UdtRecord.PROPERTY_VALUE = entityLinkRow.PROPERTY_VALUE;
		EntityLinkDalBase.EntityLinkInfo2UdtRecord entityLinkInfo2UdtRecord2 = entityLinkInfo2UdtRecord;
		if (!entityLinkRow.IsENTITY_LINK_LABELNull())
		{
			entityLinkInfo2UdtRecord2.ENTITY_LINK_LABEL = entityLinkRow.ENTITY_LINK_LABEL;
		}
		return entityLinkInfo2UdtRecord2;
	}
}
