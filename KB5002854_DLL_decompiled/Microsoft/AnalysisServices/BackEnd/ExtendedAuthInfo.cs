using System;
using Microsoft.SqlServer.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class ExtendedAuthInfo : IDisposable
{
	private readonly ExtendedAuthInfoType type;

	private SqlSecureString accountId;

	private SqlSecureString password;

	private SqlSecureString cookies;

	private bool disposed;

	private bool addDBUserPwd = true;

	public ExtendedAuthInfoType Type => type;

	public SqlSecureString AccountId => accountId;

	public SqlSecureString Password => password;

	public SqlSecureString Cookies => cookies;

	public bool AddDBUserPwd
	{
		get
		{
			return addDBUserPwd;
		}
		set
		{
			addDBUserPwd = value;
		}
	}

	internal bool Impersonate
	{
		get
		{
			if ((type == ExtendedAuthInfoType.WindowsAuth || type == ExtendedAuthInfoType.WindowsAuthSSPI) && accountId != (SqlSecureString)null)
			{
				return accountId.Length > 0;
			}
			return false;
		}
	}

	internal bool SetSSPI => type == ExtendedAuthInfoType.Cookie;

	public ExtendedAuthInfo(string id, string pwd, string cookies, ExtendedAuthInfoType authType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (id != null)
		{
			accountId = new SqlSecureString(id);
		}
		if (pwd != null)
		{
			password = new SqlSecureString(pwd);
		}
		if (cookies != null)
		{
			this.cookies = new SqlSecureString(cookies);
		}
		type = authType;
	}

	~ExtendedAuthInfo()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			if (accountId != (SqlSecureString)null)
			{
				accountId.Dispose();
				accountId = null;
			}
			if (password != (SqlSecureString)null)
			{
				password.Dispose();
				password = null;
			}
			if (cookies != (SqlSecureString)null)
			{
				cookies.Dispose();
				cookies = null;
			}
		}
		disposed = true;
	}
}
