using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.SoapServer;

[DataContract]
public sealed class SPClaim
{
	private string m_Type;

	private string m_Value;

	private string m_ValueType;

	private string m_OriginalIssuer;

	[DataMember]
	public string ClaimType
	{
		get
		{
			return m_Type;
		}
		set
		{
			m_Type = value;
		}
	}

	[DataMember]
	public string Value
	{
		get
		{
			return m_Value;
		}
		set
		{
			m_Value = value;
		}
	}

	[DataMember]
	public string ValueType
	{
		get
		{
			return m_ValueType;
		}
		set
		{
			m_Value = value;
		}
	}

	[DataMember]
	public string OriginalIssuer
	{
		get
		{
			return m_OriginalIssuer;
		}
		set
		{
			m_OriginalIssuer = value;
		}
	}

	internal SPClaim Claim => new SPClaim(ClaimType, Value, ValueType, OriginalIssuer);

	public SPClaim()
	{
		m_Type = string.Empty;
		m_Value = string.Empty;
		m_ValueType = SPClaimValueTypes.String;
		m_OriginalIssuer = "SharePoint";
	}
}
