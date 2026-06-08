namespace Microsoft.SharePoint;

internal abstract class AclBase
{
	protected internal SharingBase m_cbap;

	internal AclBase(SharingBase cbap)
	{
		m_cbap = cbap;
	}
}
