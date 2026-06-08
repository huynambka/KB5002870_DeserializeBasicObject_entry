using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public class ImpersonationInfo : ICloneable
{
	private ImpersonationMode impersonationMode;

	private string account;

	private string password;

	private ImpersonationInfoSecurity impersonationInfoSecurity = ImpersonationInfoSecurity.Unchanged;

	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public ImpersonationMode ImpersonationMode
	{
		get
		{
			return impersonationMode;
		}
		set
		{
			impersonationMode = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public string Account
	{
		get
		{
			return account;
		}
		set
		{
			account = value;
		}
	}

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public string Password
	{
		get
		{
			return password;
		}
		set
		{
			password = value;
		}
	}

	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public ImpersonationInfoSecurity ImpersonationInfoSecurity
	{
		get
		{
			return impersonationInfoSecurity;
		}
		set
		{
			impersonationInfoSecurity = value;
		}
	}

	public ImpersonationInfo()
	{
		impersonationMode = ImpersonationMode.Default;
		account = null;
		password = null;
	}

	public ImpersonationInfo(ImpersonationMode mode)
	{
		impersonationMode = mode;
		account = null;
		password = null;
	}

	public ImpersonationInfo(string account, string password)
	{
		impersonationMode = ImpersonationMode.ImpersonateAccount;
		this.account = account;
		this.password = password;
	}

	public ImpersonationInfo(ImpersonationMode mode, string account, string password)
	{
		impersonationMode = mode;
		this.account = account;
		this.password = password;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public ImpersonationInfo CopyTo(ImpersonationInfo obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		obj.ImpersonationMode = ImpersonationMode;
		obj.Account = Account;
		obj.Password = Password;
		obj.ImpersonationInfoSecurity = ImpersonationInfoSecurity;
		return obj;
	}

	public ImpersonationInfo Clone()
	{
		return CopyTo(new ImpersonationInfo());
	}

	public override string ToString()
	{
		return string.Empty;
	}
}
