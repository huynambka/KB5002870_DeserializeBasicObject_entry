using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClaim
{
	private static readonly Guid HashCodeCaseSensitivityKillSwitch = new Guid("601c710a-a0c6-411b-806d-a2cbbc198c64");

	private string m_Type;

	private string m_Value;

	private string m_ValueType;

	private string m_OriginalIssuer;

	public string ClaimType => m_Type;

	public string Value => m_Value;

	public string ValueType => m_ValueType;

	public string OriginalIssuer => m_OriginalIssuer;

	private SPClaim()
		: this(string.Empty, string.Empty, SPClaimValueTypes.String, "LOCAL AUTHORITY")
	{
	}

	public SPClaim(string type, string value, string valueType, string originalIssuer)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (valueType == null)
		{
			throw new ArgumentNullException("valueType");
		}
		if (string.IsNullOrEmpty(valueType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "valueType");
		}
		if (originalIssuer == null)
		{
			throw new ArgumentNullException("originalIssuer");
		}
		if (string.IsNullOrEmpty(originalIssuer))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "originalIssuer");
		}
		if (!SPOriginalIssuers.IsValidIssuer(originalIssuer))
		{
			throw new ArgumentException(SPResource.GetString("InvalidOriginalIssuerIdentifierArgument"), "originalIssuer");
		}
		m_Type = type;
		m_Value = value;
		m_ValueType = valueType;
		m_OriginalIssuer = originalIssuer;
	}

	public static bool IsClaimXmlSafeCharacter(char character)
	{
		bool flag = false;
		if ('\t' == character)
		{
			flag = true;
		}
		else if (' ' <= character && character <= '\ud7ff')
		{
			flag = true;
		}
		else if ('\ue000' <= character && character <= '\ufffd')
		{
			flag = true;
		}
		else if (65536 <= character && character <= 1114111)
		{
			flag = true;
		}
		if (flag)
		{
			flag = !char.IsControl(character);
		}
		return flag;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		bool result = false;
		if (obj is SPClaim sPClaim)
		{
			result = SPClaimTypes.Equals(m_Type, sPClaim.ClaimType) && SPClaimValueTypes.Equals(m_ValueType, sPClaim.ValueType) && EqualClaimValues(m_Value, sPClaim.Value) && SPOriginalIssuers.Equals(m_OriginalIssuer, sPClaim.OriginalIssuer);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		if (!SPKillSwitch.IsActivated(HashCodeCaseSensitivityKillSwitch, "03/16/2018", "HashCodeCaseSensitivity"))
		{
			return m_Type.GetHashCode() + m_Value.ToLowerInvariant().GetHashCode() + m_ValueType.GetHashCode() + m_OriginalIssuer.ToLowerInvariant().GetHashCode();
		}
		return m_Type.GetHashCode() + m_Value.GetHashCode() + m_ValueType.GetHashCode() + m_OriginalIssuer.GetHashCode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { m_Type, m_Value });
	}

	public string ToString(bool full)
	{
		string text = null;
		if (full)
		{
			return string.Format(CultureInfo.InvariantCulture, "Type: '{0}' Value: '{1}' ValueType: '{2}' OriginalIssuer: '{3}'", m_Type ?? string.Empty, m_Value ?? string.Empty, m_ValueType ?? string.Empty, m_OriginalIssuer ?? string.Empty);
		}
		return ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string ToEncodedString()
	{
		string result = null;
		if (SPClaimEncodingManager.IsClaimEncodable(this))
		{
			result = SPClaimEncodingManager.EncodeClaim(this);
		}
		return result;
	}

	public static bool EqualClaimValues(string claimValueOne, string claimValueTwo)
	{
		bool flag = false;
		if (claimValueOne == null)
		{
			throw new ArgumentNullException("claimValueOne");
		}
		if (claimValueTwo == null)
		{
			throw new ArgumentNullException("claimValueTwo");
		}
		return string.Equals(claimValueOne, claimValueTwo, StringComparison.InvariantCultureIgnoreCase);
	}
}
