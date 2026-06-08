using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldLookupValue", ServerTypeId = "f1d34cc0-9b50-4a78-be78-d5facfcccfb7", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldLookupValue
{
	private const string delimiter = ";#";

	private int m_lookupId;

	private string m_lookupValue;

	private bool m_secretFieldValue;

	[ClientCallable]
	public int LookupId
	{
		get
		{
			return m_lookupId;
		}
		set
		{
			m_lookupId = value;
			m_lookupValue = null;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public virtual string LookupValue
	{
		get
		{
			if (IsSecretFieldValue)
			{
				return "***";
			}
			return m_lookupValue;
		}
		protected set
		{
			m_lookupValue = value;
		}
	}

	internal bool IsSecretFieldValue => m_secretFieldValue;

	public SPFieldLookupValue()
	{
	}

	public SPFieldLookupValue(string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return;
		}
		if (fieldValue == "***")
		{
			m_secretFieldValue = true;
			return;
		}
		int num = fieldValue.IndexOf(";#", StringComparison.Ordinal);
		if (num < 0)
		{
			m_lookupId = ParseLookupId(fieldValue);
			m_lookupValue = string.Empty;
			return;
		}
		m_lookupId = ParseLookupId(fieldValue.Substring(0, num));
		num += 2;
		if (num >= fieldValue.Length)
		{
			return;
		}
		try
		{
			m_lookupValue = fieldValue.Substring(num, fieldValue.Length - num);
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(18494403u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "SPFieldLookupValue method. fieldValue SubString extraction failed. idx = {0}, fieldValue = {1}", num.ToString(), fieldValue);
			throw;
		}
	}

	public SPFieldLookupValue(int lookupId, string lookupValue)
	{
		m_lookupId = lookupId;
		m_lookupValue = lookupValue;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		if (IsSecretFieldValue)
		{
			return "***";
		}
		if (m_lookupId == 0)
		{
			return null;
		}
		return m_lookupId.ToString(SPCodeReader.FormatProvider) + ";#" + m_lookupValue;
	}

	private int ParseLookupId(string fieldValue)
	{
		if (!int.TryParse(fieldValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			throw new ArgumentException(fieldValue);
		}
		return result;
	}
}
