using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyUser : BpmProperty, ICloneable
{
	private string login;

	[XmlAttribute]
	public virtual string Login
	{
		get
		{
			return login;
		}
		set
		{
			login = value;
		}
	}

	public override string ToString()
	{
		if (login != null)
		{
			return login.ToString();
		}
		return null;
	}

	public override object Clone()
	{
		return MemberwiseClone();
	}

	public override void CopyFrom(BpmProperty value)
	{
		InternalCopyFrom(value);
		if (value is BpmPropertyUser)
		{
			Login = ((BpmPropertyUser)value).Login;
		}
	}

	protected override Diff DiffProperty(BpmProperty oldProperty)
	{
		if (oldProperty is BpmPropertyUser)
		{
			return Helper.GetDiff(DisplayName, Login, ((BpmPropertyUser)oldProperty).Login);
		}
		return new Diff(DisplayName, oldProperty.ToString(), ToString());
	}

	public override void Validate()
	{
		base.Validate();
		if (Required && (Login == null || Login.Trim().Length == 0))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2] { "Login", UniqueName }), ErrorCode.InvalidTextLength);
		}
		if (Login != null && Login.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2] { "Login", UniqueName }), ErrorCode.InvalidTextLength);
		}
	}

	public override string GetFieldsString()
	{
		if (Login != null)
		{
			return ToString() + ";" + base.GetFieldsString();
		}
		return "";
	}
}
