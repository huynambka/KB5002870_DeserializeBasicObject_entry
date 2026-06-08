using System;
using System.Security.Permissions;
using Microsoft.Office.Access.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.ReportingServices.DataProcessing;
using Microsoft.ReportingServices.Interfaces;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Reports.Local.DataProcessing;

public sealed class AdsConnection : IDbConnectionExtension, IDbConnection, IDisposable, IExtension
{
	private string m_connString;

	private string m_localizedName;

	private bool m_integratedSecurity;

	private SPUserToken m_userToken;

	string IExtension.LocalizedName
	{
		[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736ad6e5f9586bac2d531eabc3acc666c2f8ec879fa94f8f7b0327d2ff2ed523448f83c3d5c5dd2dfc7bc99c5286b2c125117bf5cbe242b9d41750732b2bdffe649c6efb8e5526d526fdd130095ecdb7bf210809c6cdad8824faa9ac0310ac3cba2aa0523567b2dfa7fe250b30facbd62d4ec99b94ac47c7d3b28f1f6e4c8")]
		get
		{
			return m_localizedName;
		}
	}

	string IDbConnection.ConnectionString
	{
		get
		{
			return m_connString;
		}
		set
		{
			ULS.SendTraceTag(963802221u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsConnection.set_ConnectString: {0}", value);
			m_connString = value;
		}
	}

	int IDbConnection.ConnectionTimeout => 0;

	bool IDbConnectionExtension.IntegratedSecurity
	{
		get
		{
			return m_integratedSecurity;
		}
		set
		{
			ULS.SendTraceTag(963802222u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsConnection.set_IntegratedSecurity: {0}", value);
			m_integratedSecurity = value;
		}
	}

	string IDbConnectionExtension.UserName
	{
		set
		{
			ULS.SendTraceTag(963802223u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsConnection.set_UserName");
		}
	}

	string IDbConnectionExtension.Password
	{
		set
		{
			ULS.SendTraceTag(963802224u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsConnection.set_Password");
		}
	}

	string IDbConnectionExtension.Impersonate
	{
		set
		{
			ULS.SendTraceTag(963802225u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsConnection.set_Impersonate: {0}", value);
		}
	}

	internal SPUserToken UserToken => m_userToken;

	public AdsConnection()
	{
		ULS.SendTraceTag(963802220u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AdsConnection.AdsConnection");
		m_connString = string.Empty;
		m_localizedName = BrandStrings.AccessServices;
		m_userToken = null;
	}

	IDbTransaction IDbConnection.BeginTransaction()
	{
		throw new NotSupportedException();
	}

	IDbCommand IDbConnection.CreateCommand()
	{
		return (IDbCommand)(object)new AdsCommand(this);
	}

	void IDbConnection.Open()
	{
	}

	void IDbConnection.Close()
	{
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736ad6e5f9586bac2d531eabc3acc666c2f8ec879fa94f8f7b0327d2ff2ed523448f83c3d5c5dd2dfc7bc99c5286b2c125117bf5cbe242b9d41750732b2bdffe649c6efb8e5526d526fdd130095ecdb7bf210809c6cdad8824faa9ac0310ac3cba2aa0523567b2dfa7fe250b30facbd62d4ec99b94ac47c7d3b28f1f6e4c8")]
	void IExtension.SetConfiguration(string configuration)
	{
	}

	public void Dispose()
	{
	}
}
