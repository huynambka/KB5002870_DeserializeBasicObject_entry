using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security;
using System.Text;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

internal class SecureStoreManager : ISecureStoreManager
{
	private const int CredentialSegSequenceLength = 1;

	private const int CredentialSegMaxLength = 511;

	private const int CredentialSegMaxCount = 10;

	private readonly LoginType m_loginType;

	private readonly SPServiceContext m_context;

	private ISecureStore m_secureStore;

	protected ISecureStore SecureStore
	{
		get
		{
			if (m_secureStore == null)
			{
				try
				{
					SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreServiceProxy>();
					m_secureStore = value.GetSecureStore(m_context);
				}
				catch (Exception ex)
				{
					ULSEvent.eventAccSrvCannotConnectToSecureStore.Send(m_loginType.ToString(), ex.ToString());
					throw new InvalidOperationException("Secure Store Services is unavailable");
				}
			}
			return m_secureStore;
		}
	}

	internal SecureStoreManager(LoginType loginType, SPServiceContext context)
	{
		m_loginType = loginType;
		m_context = context;
	}

	public static void VerifySecureStoreForProvisioning()
	{
		SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
		SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(SecureStoreServiceApplicationProxy));
		if ((SPPersistedObject)(object)defaultProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4325633u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SecureStoreManager.VerifySecureStoreForProvisioning: Failed to get the Secure Store interface during provisioning.");
			throw new ProvisioningException(AccessServerMessageId.ProvisioningSecureStoreIsRequiredAndMissing);
		}
	}

	public bool TryGetLogin(string loginTargetApplicationId, out LoginConfiguration loginConfiguration)
	{
		bool exists = false;
		LoginConfiguration tempLoginConfiguration = null;
		ExecuteSecureStoreOperation(delegate
		{
			try
			{
				SecureStoreCredentialCollection restrictedCredentials = SecureStore.GetRestrictedCredentials(loginTargetApplicationId);
				tempLoginConfiguration = GetLogin(loginTargetApplicationId, restrictedCredentials);
				exists = true;
			}
			catch (SecureStoreTargetApplicationNotFoundException)
			{
			}
			catch (SecureStoreCredentialsNotFoundException)
			{
			}
			ULS.SendTraceTag(4764171u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SecureStoreManager.LoginExists: TargetApplicationId='{0}'; Exists='{1}'", loginTargetApplicationId, exists);
		}, SecureStoreOperationType.TryGetLogin);
		loginConfiguration = tempLoginConfiguration;
		return exists;
	}

	public void CreateLongCredential(string id, string credential)
	{
		try
		{
			ExecuteSecureStoreOperation(delegate
			{
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Expected O, but got Unknown
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Expected O, but got Unknown
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Expected O, but got Unknown
				IList<TargetApplicationField> list = new List<TargetApplicationField>();
				int credentialSegCount = GetCredentialSegCount(credential);
				for (int i = 0; i < credentialSegCount; i++)
				{
					list.Add(new TargetApplicationField("credential" + i, false, (SecureStoreCredentialType)1));
				}
				List<SecureStoreServiceClaim> list2 = new List<SecureStoreServiceClaim> { SecureStoreServiceClaim.SystemClaim };
				TargetApplicationClaims val = new TargetApplicationClaims((IList<SecureStoreServiceClaim>)list2, (IList<SecureStoreServiceClaim>)list2, (IList<SecureStoreServiceClaim>)null);
				TargetApplication val2 = new TargetApplication(id, id, (string)null, 1, (TargetApplicationType)5, (Uri)null);
				SecureStore.CreateApplication(val2, list, val);
			}, SecureStoreOperationType.CreateLongCredential);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(7649123u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SecureStoreManager.CreateLongCredential: Failed to create target credential id '{0}' with expected exception {1}", id, ex);
		}
		SetLongCredential(id, credential);
	}

	public void DeleteLongCredential(string id)
	{
		ExecuteSecureStoreOperation(delegate
		{
			SecureStore.DeleteApplication(id);
		}, SecureStoreOperationType.DeleteLongCredential);
	}

	public void SetLongCredential(string id, string credential)
	{
		ExecuteSecureStoreOperation(delegate
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			List<ISecureStoreCredential> list = new List<ISecureStoreCredential>();
			int credentialSegCount = GetCredentialSegCount(credential);
			for (int i = 0; i < credentialSegCount; i++)
			{
				string insecureString = i + ((credentialSegCount > i + 1) ? credential.Substring(i * 511, 511) : credential.Substring(i * 511));
				SecureStoreCredential item = new SecureStoreCredential(PasswordManager.ToSecureString(insecureString), (SecureStoreCredentialType)1);
				list.Add((ISecureStoreCredential)(object)item);
			}
			SecureStoreCredentialCollection val = new SecureStoreCredentialCollection((IList<ISecureStoreCredential>)list);
			SecureStore.SetGroupCredentials(id, val);
		}, SecureStoreOperationType.SetLongCredential);
	}

	public string GetLongCredential(string id)
	{
		string credential = null;
		ExecuteSecureStoreOperation(delegate
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Invalid comparison between Unknown and I4
			try
			{
				SecureStoreCredentialCollection restrictedCredentials = SecureStore.GetRestrictedCredentials(id);
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					Dictionary<int, string> dictionary = new Dictionary<int, string>();
					foreach (SecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
					{
						SecureStoreCredential val = item;
						if (val != null && (int)val.CredentialType == 1)
						{
							string text = val.Credential.Copy().ToInsecureString();
							if (!string.IsNullOrEmpty(text))
							{
								int key = int.Parse(text.Substring(0, 1), CultureInfo.InvariantCulture);
								dictionary.Add(key, text.Substring(1));
							}
						}
					}
					for (int i = 0; i < ((ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials).Count; i++)
					{
						if (dictionary.TryGetValue(i, out var value))
						{
							stringBuilder.Append(value);
						}
					}
					credential = stringBuilder.ToString();
				}
				finally
				{
					((IDisposable)restrictedCredentials)?.Dispose();
				}
			}
			catch (SecureStoreTargetApplicationNotFoundException)
			{
			}
			catch (SecureStoreCredentialsNotFoundException)
			{
			}
		}, SecureStoreOperationType.GetLongCredential);
		return credential;
	}

	public bool LoginExists(string loginTargetApplicationId)
	{
		LoginConfiguration loginConfiguration;
		return TryGetLogin(loginTargetApplicationId, out loginConfiguration);
	}

	public void CreateLogin(string loginTargetApplicationId, string userName, SecureString password)
	{
		try
		{
			CreateLogin(loginTargetApplicationId);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(4507658u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "SecureStoreManager.CreateLogin: Failed to create target application id '{0}' with expected exception {1}", loginTargetApplicationId, ex);
		}
		SetLogin(loginTargetApplicationId, userName, password);
	}

	public void DeleteLogin(string loginTargetApplicationId)
	{
		ExecuteSecureStoreOperation(delegate
		{
			SecureStore.DeleteApplication(loginTargetApplicationId);
		}, SecureStoreOperationType.DeleteLogin);
	}

	public void SetLogin(string loginTargetApplicationId, string userName, SecureString password)
	{
		ExecuteSecureStoreOperation(delegate
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected O, but got Unknown
			SecureStoreCredential item = new SecureStoreCredential(PasswordManager.ToSecureString(userName), (SecureStoreCredentialType)0);
			SecureStoreCredential item2 = new SecureStoreCredential(password, (SecureStoreCredentialType)1);
			List<ISecureStoreCredential> list = new List<ISecureStoreCredential>
			{
				(ISecureStoreCredential)(object)item,
				(ISecureStoreCredential)(object)item2
			};
			SecureStoreCredentialCollection val = new SecureStoreCredentialCollection((IList<ISecureStoreCredential>)list);
			SecureStore.SetGroupCredentials(loginTargetApplicationId, val);
		}, SecureStoreOperationType.SetLogin);
	}

	public LoginConfiguration GetLogin(string loginTargetApplicationId)
	{
		LoginConfiguration loginConfiguration = null;
		ExecuteSecureStoreOperation(delegate
		{
			SecureStoreCredentialCollection restrictedCredentials = SecureStore.GetRestrictedCredentials(loginTargetApplicationId);
			try
			{
				loginConfiguration = GetLogin(loginTargetApplicationId, restrictedCredentials);
			}
			finally
			{
				((IDisposable)restrictedCredentials)?.Dispose();
			}
		}, SecureStoreOperationType.GetLogin);
		return loginConfiguration;
	}

	private LoginConfiguration GetLogin(string loginTargetApplicationId, SecureStoreCredentialCollection creds)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected I4, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		string userName = null;
		SecureString securePassword = null;
		if (creds != null)
		{
			int num = 0;
			foreach (SecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)creds)
			{
				SecureStoreCredential val = item;
				if (val == null)
				{
					continue;
				}
				if (m_loginType == LoginType.LocalDBApplicationLogin)
				{
					if ((int)val.CredentialType == 4)
					{
						num++;
						switch (num)
						{
						case 1:
							userName = val.Credential.ToInsecureString();
							break;
						case 2:
							securePassword = val.Credential.Copy();
							break;
						}
					}
				}
				else
				{
					SecureStoreCredentialType credentialType = val.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
						userName = val.Credential.ToInsecureString();
						break;
					case 1:
						securePassword = val.Credential.Copy();
						break;
					}
				}
			}
		}
		return new LoginConfiguration(loginTargetApplicationId, userName, securePassword);
	}

	private void CreateLogin(string targetApplicationId)
	{
		ExecuteSecureStoreOperation(delegate
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected O, but got Unknown
			IList<TargetApplicationField> list = new List<TargetApplicationField>
			{
				new TargetApplicationField("Username", false, (SecureStoreCredentialType)0),
				new TargetApplicationField("Password", true, (SecureStoreCredentialType)1)
			};
			List<SecureStoreServiceClaim> list2 = new List<SecureStoreServiceClaim> { SecureStoreServiceClaim.SystemClaim };
			TargetApplicationClaims val = new TargetApplicationClaims((IList<SecureStoreServiceClaim>)list2, (IList<SecureStoreServiceClaim>)list2, (IList<SecureStoreServiceClaim>)null);
			TargetApplication val2 = new TargetApplication(targetApplicationId, targetApplicationId, (string)null, 1, (TargetApplicationType)5, (Uri)null);
			SecureStore.CreateApplication(val2, list, val);
		}, SecureStoreOperationType.CreateLogin);
	}

	private void ExecuteSecureStoreOperation(Action operation, SecureStoreOperationType operationType)
	{
		//IL_0087: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(4325636u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SecureStoreManager.{0}: loginType='{1}'; Begin.", operationType, m_loginType);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SecureStore, operationType))
		{
			monitoredScopeToLogResponseData.AppendNote("LoginType", m_loginType.ToString());
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						operation();
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			catch (SecureStoreException ex)
			{
				SecureStoreException ex2 = ex;
				ULS.SendTraceTag(4325637u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Monitorable, "SecureStoreManager.{0}: Failed with exception: {1}", operationType, ex2);
				monitoredScopeToLogResponseData.SetErrorDetails((Exception)(object)ex2);
				ULSEvent.eventAccSrvSecureStoreOperationFailed.Send(operationType.ToString(), m_loginType.ToString(), ((object)ex2).ToString());
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not execute '{0}' Secure Store operation for login type '{1}' ", new object[2] { operationType, m_loginType }));
			}
		}
		ULS.SendTraceTag(4325638u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SecureStoreManager.{0}: loginType='{1}'; End.", operationType, m_loginType);
	}

	private static int GetCredentialSegCount(string credential)
	{
		int num = (int)Math.Ceiling((double)credential.Length / 511.0);
		if (num > 10)
		{
			throw new NotSupportedException("Credential length is out of SSS capacity.");
		}
		return num;
	}
}
