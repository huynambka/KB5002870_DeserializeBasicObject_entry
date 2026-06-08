using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient.MsoID;

internal sealed class MsoIDAuthenticationProvider : CriticalFinalizerObject
{
	private enum ExtendedNameFormat
	{
		NameUnknown = 0,
		NameFullyQualifiedDN = 1,
		NameSamCompatible = 2,
		NameDisplay = 3,
		NameUniqueId = 6,
		NameCanonical = 7,
		NameUserPrincipal = 8,
		NameCanonicalEx = 9,
		NameServicePrincipal = 10,
		NameDnsDomain = 12
	}

	private const string AzureAnalysisServicesTargetName = "analysis.windows.net";

	private const string AzureAnalysisServicesPolicy = "MBI_SSL";

	private static readonly Guid XmlaClientApplicationID = new Guid("CB0AA5A2-A483-499d-9521-C3CEB6E5AB23");

	private static readonly MsoIDAuthenticationProvider instance = new MsoIDAuthenticationProvider();

	private readonly object idcrlLock = new object();

	private MsoIDCRL idcrl;

	public static MsoIDAuthenticationProvider Instance => instance;

	private MsoIDAuthenticationProvider()
	{
	}

	public string Authenticate(string userName, string password)
	{
		if (idcrl == null)
		{
			lock (idcrlLock)
			{
				if (idcrl == null)
				{
					Guid appGuid = XmlaClientApplicationID;
					try
					{
						MsoIDCRL msoIDCRL = new MsoIDCRL();
						msoIDCRL.InitializeEx(ref appGuid, 1, 2u);
						idcrl = msoIDCRL;
					}
					catch (BadImageFormatException innerException)
					{
						throw new AdomdConnectionException(XmlaSR.Authentication_MsoID_MissingSignInAssistant, innerException);
					}
				}
			}
		}
		bool flag;
		if (string.IsNullOrEmpty(userName))
		{
			flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			int userNameSize = 0;
			GetUserNameEx(ExtendedNameFormat.NameUserPrincipal, stringBuilder, ref userNameSize);
			stringBuilder.Capacity = userNameSize;
			GetUserNameEx(ExtendedNameFormat.NameUserPrincipal, stringBuilder, ref userNameSize);
			userName = stringBuilder.ToString();
			if (string.IsNullOrEmpty(userName))
			{
				throw new AdomdConnectionException(XmlaSR.Authentication_MsoID_SsoFailedNonDomainUser);
			}
		}
		else
		{
			if (string.IsNullOrEmpty(password))
			{
				throw new AdomdConnectionException(XmlaSR.ConnectionString_MissingPassword);
			}
			flag = false;
		}
		IntPtr hIdentity = IntPtr.Zero;
		string text = null;
		try
		{
			MsoIDCRL.RSTParams[] array = new MsoIDCRL.RSTParams[1];
			array[0].cbSize = (uint)Marshal.SizeOf(typeof(MsoIDCRL.RSTParams));
			array[0].serviceName = "analysis.windows.net";
			array[0].servicePolicy = "MBI_SSL";
			try
			{
				idcrl.CreateIdentityHandle(userName, 255u, out hIdentity);
				if (!flag)
				{
					idcrl.SetCredential(hIdentity, "ps:password", password);
				}
				idcrl.LogonIdentityEx(hIdentity, null, 0u, array, 1u);
				idcrl.GetAuthState(hIdentity, out var state);
				if (state.AuthState != 296963)
				{
					if (flag)
					{
						throw new AdomdConnectionException(XmlaSR.Authentication_MsoID_SsoFailed);
					}
					throw new AdomdConnectionException(XmlaSR.Authentication_MsoID_InvalidCredentials);
				}
			}
			catch (IDCRLException innerException2)
			{
				throw new AdomdConnectionException(XmlaSR.Authentication_MsoID_InternalError, innerException2);
			}
			try
			{
				idcrl.AuthIdentityToService(hIdentity, "analysis.windows.net", "MBI_SSL", 65536u, out var authState);
				return authState.Token;
			}
			catch (IDCRLException innerException3)
			{
				throw new AdomdConnectionException(XmlaSR.Authentication_MsoID_InternalError, innerException3);
			}
		}
		finally
		{
			if (hIdentity != IntPtr.Zero)
			{
				idcrl.CloseIdentityHandle(hIdentity);
			}
		}
	}

	~MsoIDAuthenticationProvider()
	{
		lock (idcrlLock)
		{
			if (idcrl != null)
			{
				idcrl.Uninitialize();
				idcrl = null;
			}
		}
	}

	[DllImport("Secur32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool GetUserNameEx(ExtendedNameFormat extendedNameFormat, StringBuilder userName, ref int userNameSize);
}
