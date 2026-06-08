namespace Microsoft.SharePoint.ApplicationPages;

internal abstract class CBaseAcl
{
	protected CBaseAclPage m_cbap;

	public CBaseAcl(CBaseAclPage cbap)
	{
		m_cbap = cbap;
	}
}
