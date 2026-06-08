using Microsoft.IdentityModel;
using Microsoft.IdentityModel.Protocols.WSTrust;

namespace Microsoft.SharePoint;

internal sealed class SPRequestSecurityToken : RequestSecurityToken
{
	private SPRequestSecurityTokenProperties m_Properties;

	public SPRequestSecurityTokenProperties Properties
	{
		get
		{
			if (m_Properties == null)
			{
				m_Properties = new SPRequestSecurityTokenProperties(((OpenObject)this).Properties);
			}
			return m_Properties;
		}
	}

	public SPRequestSecurityToken()
	{
	}

	public SPRequestSecurityToken(string requestType)
		: base(requestType)
	{
	}
}
