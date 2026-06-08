using System;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class AttributeOwnerPair
{
	private Guid m_attributeUid;

	private Guid m_olapEntityOwner;

	internal Guid AttributeUid => m_attributeUid;

	internal Guid OlapEntityOwner => m_olapEntityOwner;

	internal AttributeOwnerPair(Guid attributeUid, Guid olapEntityOwner)
	{
		m_attributeUid = attributeUid;
		m_olapEntityOwner = olapEntityOwner;
	}
}
