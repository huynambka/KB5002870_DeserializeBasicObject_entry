using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldUrlValue", ValueObject = true, ServerTypeId = "{FA8B44AF-7B43-43f2-904A-BD319497011E}")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldUrlValue
{
	private const string delimiter = ", ";

	private string m_url;

	private string m_description;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "a", Value = "It MUST be an URL of the absolute or server relative form")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			if (SPUtility.StsCompareStrings(m_url, m_description))
			{
				m_url = value;
				m_description = value;
			}
			else
			{
				m_url = value;
			}
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	public SPFieldUrlValue()
	{
	}

	public SPFieldUrlValue(string fieldValue)
	{
		SPFieldUrlValueConstructor(fieldValue);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPFieldUrlValue(SPResourcePath path)
	{
		if (!SPResourcePath.IsNullOrEmpty(path))
		{
			SPFieldUrlValueConstructor(SPHttpUtility.UrlPathEncode(path.DecodedUrl, allowHashParameter: false));
		}
	}

	private void SPFieldUrlValueConstructor(string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return;
		}
		int i;
		for (i = 0; i < fieldValue.Length; i++)
		{
			if (fieldValue[i] == ',')
			{
				if (i == fieldValue.Length - 1)
				{
					fieldValue = fieldValue.Substring(0, fieldValue.Length - 1);
					break;
				}
				if (i + 1 < fieldValue.Length && fieldValue[i + 1] == ' ')
				{
					break;
				}
				i++;
			}
		}
		if (i < fieldValue.Length)
		{
			m_url = fieldValue.Substring(0, i);
			m_url = m_url.Replace(",,", ",");
			i += 2;
			if (i < fieldValue.Length)
			{
				m_description = fieldValue.Substring(i, fieldValue.Length - i);
			}
		}
		else
		{
			m_url = fieldValue.Replace(",,", ",");
			m_description = fieldValue.Replace(",,", ",");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		if (string.IsNullOrEmpty(m_url) && string.IsNullOrEmpty(m_description))
		{
			return string.Empty;
		}
		if (m_url.EndsWith(","))
		{
			m_url = m_url.Substring(0, m_url.Length - 1);
		}
		return m_url.Replace(",", ",,") + ", " + m_description;
	}
}
