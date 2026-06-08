using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Security;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SecureStoreService.Server;

[Guid("482523D7-BBF9-4EB7-A113-C4601AF34333")]
[IisWebServiceApplicationProxyBackupBehavior]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceApplicationProxy : SPIisWebServiceApplicationProxy
{
	private delegate T ExecuteDelegate<T>(ISecureStoreServiceApplication ssssa);

	private const int ClientMaxArrayLength = 16384;

	private const int ClientMaxReadPoolSize = 1073741824;

	private const int ClientMaxReceivedMessageSize = 1073741824;

	private const int ClientMaxStringContentLength = 1073741824;

	private const int StsMaxReceivedMessageSize = 1073741824;

	private const int StsMaxBufferPoolSize = 1073741824;

	private const string webclientPath = "WebClients\\SecureStore";

	[Persisted]
	private SPServiceLoadBalancer loadBalancer;

	private string m_EndpointConfigurationName;

	private ChannelFactory<ISecureStoreServiceApplication> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	private static StackTraceLogger<string> _stackLogger = new StackTraceLogger<string>(delegate(StackTrace stack, string stackStr, string hash)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((SPSimpleUsageEvent)new StackTraceHash(stackStr, hash)).WriteLog();
	}, delegate(string hash, string op)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		((SPSimpleUsageEvent)new StackTraceLog(hash, "SecureStoreApplicationProxy", op, (string)null, (string)null)).WriteLog();
	});

	public override string TypeName => Resources.ResourceManager.GetString("SharedServiceApplicationProxy_TypeName");

	public override SPAdministrationLink ManageLink => new SPAdministrationLink("/_admin/sssvc/ManageSSSvcApplication.aspx?AppId=" + ((SPPersistedObject)this).Id.ToString());

	public SecureStoreServiceApplicationProxy()
	{
	}

	internal SecureStoreServiceApplicationProxy(string name, SecureStoreServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPServiceApplicationProxyUtilities.SetPartitionOptions((SPServiceApplicationProxy)(object)this, partitionOptions);
		loadBalancer = (SPServiceLoadBalancer)new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	internal ISecureStoreProvider GetSecureStoreProvider()
	{
		return (ISecureStoreProvider)(object)new SecureStoreProvider(this);
	}

	internal void CreateApplication(Guid rawPartitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		Execute("CreateApplication", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.CreateApplication(rawPartitionId, application, applicationFields, applicationClaims);
			return (object)null;
		});
		if (SPAuditLog.Enabled)
		{
			SharePointAuditRecord val = new SharePointAuditRecord();
			((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)21).ToString();
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
		}
	}

	internal void UpdateApplication(Guid rawPartitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		Execute("UpdateApplication", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.UpdateApplication(rawPartitionId, application, applicationFields, applicationClaims);
			return (object)null;
		});
		if (SPAuditLog.Enabled)
		{
			SharePointAuditRecord val = new SharePointAuditRecord();
			((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)78).ToString();
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
		}
	}

	internal void DeleteApplication(Guid rawPartitionId, string applicationId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		Execute("DeleteApplication", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.DeleteApplication(rawPartitionId, applicationId);
			return (object)null;
		});
		if (SPAuditLog.Enabled)
		{
			SharePointAuditRecord val = new SharePointAuditRecord();
			((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)24).ToString();
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
		}
	}

	internal TargetApplicationClaims GetApplicationClaims(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplicationClaims", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetApplicationClaims(rawPartitionId, applicationId));
	}

	internal IList<SecureStoreServiceClaim> GetApplicationGroupClaims(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplicationGroupClaims", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetApplicationGroupClaims(rawPartitionId, applicationId));
	}

	internal IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplicationAdministratorClaims", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetApplicationAdministratorClaims(rawPartitionId, applicationId));
	}

	internal IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplicationTicketRedeemerClaims", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetApplicationTicketRedeemerClaims(rawPartitionId, applicationId));
	}

	internal TargetApplication GetApplication(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplication", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetApplication(rawPartitionId, applicationId));
	}

	internal IList<TargetApplicationField> GetApplicationFields(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplicationFields", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetApplicationFields(rawPartitionId, applicationId));
	}

	internal IList<TargetApplication> GetApplications(Guid rawPartitionId)
	{
		return Execute("GetApplications", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetApplications(rawPartitionId));
	}

	internal TargetApplication GetUserApplication(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplication", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetUserApplication(rawPartitionId, applicationId));
	}

	internal IList<TargetApplicationField> GetUserApplicationFields(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetApplicationFields", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetUserApplicationFields(rawPartitionId, applicationId));
	}

	internal IList<TargetApplication> GetUserApplications(Guid rawPartitionId)
	{
		return Execute("GetUserApplications", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetUserApplications(rawPartitionId));
	}

	internal IList<TargetApplication> GetSystemApplications(Guid rawPartitionId)
	{
		return Execute("GetSystemApplications", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetSystemApplications(rawPartitionId));
	}

	internal void SetUserCredentials(Guid rawPartitionId, string applicationId, SecureStoreServiceClaim claim, SecureStoreCredentialCollection credentials)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		Execute("SetUserCredentials", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			using (SerializableSecureStoreCredentialCollection credentials2 = SerializableSecureStoreCredentialCollection.FromSecureStoreCredentialCollection(credentials))
			{
				serviceApplication.SetUserCredentials(rawPartitionId, applicationId, claim, credentials2);
			}
			return (object)null;
		});
		if (SPAuditLog.Enabled)
		{
			SharePointAuditRecord val = new SharePointAuditRecord();
			((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)63).ToString();
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
		}
	}

	internal void SetGroupCredentials(Guid rawPartitionId, string applicationId, SecureStoreCredentialCollection credentials)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		Execute("SetGroupCredentials", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			using (SerializableSecureStoreCredentialCollection credentials2 = SerializableSecureStoreCredentialCollection.FromSecureStoreCredentialCollection(credentials))
			{
				serviceApplication.SetGroupCredentials(rawPartitionId, applicationId, credentials2);
			}
			return (object)null;
		});
		if (SPAuditLog.Enabled)
		{
			SharePointAuditRecord val = new SharePointAuditRecord();
			((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)62).ToString();
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
		}
	}

	internal void DeleteUserCredentials(Guid rawPartitionId, string applicationId, SecureStoreServiceClaim claim)
	{
		Execute("DeleteUserCredentials", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.DeleteUserCredentials(rawPartitionId, applicationId, claim);
			return (object)null;
		});
	}

	internal void DeleteAllUserCredentials(Guid rawPartitionId, SecureStoreServiceClaim claim)
	{
		Execute("DeleteAllUserCredentials", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.DeleteAllUserCredentials(rawPartitionId, claim);
			return (object)null;
		});
	}

	internal string IssueTicket(Guid rawPartitionId)
	{
		return Execute("IssueTicket", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.IssueTicket(rawPartitionId));
	}

	internal SecureStoreCredentialCollection RedeemTicket(Guid rawPartitionId, string applicationId, string base64EncodedTicket)
	{
		return Execute("RedeemTicket", validateCanary: false, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			using SerializableSecureStoreCredentialCollection serializableSecureStoreCredentialCollection = serviceApplication.RedeemTicket(rawPartitionId, applicationId, base64EncodedTicket);
			return serializableSecureStoreCredentialCollection.ToSecureStoreCredentialCollection();
		});
	}

	internal SecureStoreCredentialCollection GetCredentials(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetCredentials", validateCanary: false, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			using SerializableSecureStoreCredentialCollection serializableSecureStoreCredentialCollection = serviceApplication.GetCredentials(rawPartitionId, applicationId);
			return serializableSecureStoreCredentialCollection.ToSecureStoreCredentialCollection();
		});
	}

	internal SecureStoreCredentialCollection GetRestrictedCredentials(Guid rawPartitionId, string applicationId)
	{
		return Execute("GetRestrictedCredentials", validateCanary: false, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			using SerializableSecureStoreCredentialCollection serializableSecureStoreCredentialCollection = serviceApplication.GetRestrictedCredentials(rawPartitionId, applicationId);
			return serializableSecureStoreCredentialCollection.ToSecureStoreCredentialCollection();
		});
	}

	internal void SetCredentials(Guid rawPartitionId, string applicationId, SecureStoreCredentialCollection credentials)
	{
		Execute("SetCredentials", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			using (SerializableSecureStoreCredentialCollection credentials2 = SerializableSecureStoreCredentialCollection.FromSecureStoreCredentialCollection(credentials))
			{
				serviceApplication.SetCredentials(rawPartitionId, applicationId, credentials2);
			}
			return (object)null;
		});
	}

	internal void DeleteCredentials(Guid rawPartitionId, string applicationId)
	{
		Execute("DeleteCredentials", validateCanary: false, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.DeleteCredentials(rawPartitionId, applicationId);
			return (object)null;
		});
	}

	internal void CreateConnectionSettings(Guid rawPartitionId, ConnectionSettings connectionSettings)
	{
		Execute("CreateConnectionSettings", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.CreateConnectionSettings(rawPartitionId, connectionSettings);
			return (object)null;
		});
	}

	internal ConnectionSettings GetChildConnectionSettings(Guid rawPartitionId, string parentName)
	{
		return Execute("GetChildConnectionSettings", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetChildConnectionSettings(rawPartitionId, parentName));
	}

	internal ConnectionSettings GetConnectionSettings(Guid rawPartitionId, string name, bool includeCredentials)
	{
		SerializableSecureStoreCredentialCollection targetCredentials = null;
		SerializableSecureStoreCredentialCollection proxyCredentials = null;
		ConnectionSettings val = Execute("GetConnectionSettings", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetConnectionSettings(rawPartitionId, name, includeCredentials, out targetCredentials, out proxyCredentials));
		if (targetCredentials != null)
		{
			val.SetTargetCredentials(targetCredentials.ToSecureStoreCredentialCollection());
		}
		if (proxyCredentials != null)
		{
			val.SetProxyCredentials(proxyCredentials.ToSecureStoreCredentialCollection());
		}
		return val;
	}

	internal IEnumerable<ConnectionSettings> GetAllConnectionSettings(Guid rawPartitionId, ConnectionSettingsType type)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return Execute("GetAllConnectionSettings", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetAllConnectionSettings(rawPartitionId, type));
	}

	internal void UpdateConnectionSettings(Guid rawPartitionId, ConnectionSettings connectionSettings)
	{
		Execute("UpdateConnectionSettings", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.UpdateConnectionSettings(rawPartitionId, connectionSettings);
			return (object)null;
		});
	}

	internal void DeleteConnectionSettings(Guid rawPartitionId, string name)
	{
		Execute("DeleteConnectionSettings", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.DeleteConnectionSettings(rawPartitionId, name);
			return (object)null;
		});
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void CreateApplication(TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		CreateApplication(GetRawPartitionId(SPServiceContext.Current), application, applicationFields, applicationClaims);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void UpdateApplication(TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims)
	{
		UpdateApplication(GetRawPartitionId(SPServiceContext.Current), application, applicationFields, applicationClaims);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void DeleteApplication(string applicationId)
	{
		DeleteApplication(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public TargetApplicationClaims GetApplicationClaims(string applicationId)
	{
		return GetApplicationClaims(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public IList<SecureStoreServiceClaim> GetApplicationGroupClaims(string applicationId)
	{
		return GetApplicationGroupClaims(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(string applicationId)
	{
		return GetApplicationAdministratorClaims(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(string applicationId)
	{
		return GetApplicationTicketRedeemerClaims(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public TargetApplication GetApplication(string applicationId)
	{
		return GetApplication(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public IList<TargetApplicationField> GetApplicationFields(string applicationId)
	{
		return GetApplicationFields(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public IList<TargetApplication> GetApplications()
	{
		return GetApplications(GetRawPartitionId(SPServiceContext.Current));
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public IList<TargetApplication> GetUserApplications()
	{
		return GetUserApplications(GetRawPartitionId(SPServiceContext.Current));
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void SetUserCredentials(string applicationId, SecureStoreServiceClaim claim, SecureStoreCredentialCollection credentials)
	{
		SetUserCredentials(GetRawPartitionId(SPServiceContext.Current), applicationId, claim, credentials);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void SetGroupCredentials(string applicationId, SecureStoreCredentialCollection credentials)
	{
		SetGroupCredentials(GetRawPartitionId(SPServiceContext.Current), applicationId, credentials);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void DeleteUserCredentials(string applicationId, SecureStoreServiceClaim claim)
	{
		DeleteUserCredentials(GetRawPartitionId(SPServiceContext.Current), applicationId, claim);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void DeleteAllUserCredentials(SecureStoreServiceClaim claim)
	{
		DeleteAllUserCredentials(GetRawPartitionId(SPServiceContext.Current), claim);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public string IssueTicket()
	{
		return IssueTicket(GetRawPartitionId(SPServiceContext.Current));
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public SecureStoreCredentialCollection RedeemTicket(string applicationId, string base64EncodedTicket)
	{
		return RedeemTicket(GetRawPartitionId(SPServiceContext.Current), applicationId, base64EncodedTicket);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public SecureStoreCredentialCollection GetCredentials(string applicationId)
	{
		return GetCredentials(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public SecureStoreCredentialCollection GetRestrictedCredentials(string applicationId)
	{
		return GetRestrictedCredentials(GetRawPartitionId(SPServiceContext.Current), applicationId);
	}

	[Obsolete("Use the ISecureStore interface to call into the SSS OM")]
	public void SetCredentials(string applicationId, SecureStoreCredentialCollection credentials)
	{
		SetCredentials(GetRawPartitionId(SPServiceContext.Current), applicationId, credentials);
	}

	public void ChangeKey(string token, string passPhrase)
	{
		ValidateProposedPassphraseComplexity(passPhrase);
		Execute("ChangeMasterSecretKey", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.ChangeMasterSecretKey(token, CryptoHelper.GetPassPhraseHash(passPhrase));
			return (object)null;
		});
	}

	internal void ChangeKey(string token, SecureString passPhrase)
	{
		ValidateProposedPassphraseComplexity(passPhrase);
		Execute("ChangeMasterSecretKey", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.ChangeMasterSecretKey(token, CryptoHelper.GetPassPhraseHash(passPhrase));
			return (object)null;
		});
	}

	public string GetChangeKeyToken()
	{
		return Execute("GetChangeKeyToken", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.GetChangeMasterSecretKeyToken());
	}

	internal bool IsMasterSecretKeyPopulated()
	{
		return Execute("IsMasterSecretKeyPopulated", validateCanary: false, (ISecureStoreServiceApplication serviceApplication) => serviceApplication.IsMasterSecretKeyPopulated());
	}

	internal void SetKey(string passPhrase)
	{
		ValidateProposedPassphraseComplexity(passPhrase);
		Execute("SetMasterSecretKey", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.SetMasterSecretKey(CryptoHelper.GetPassPhraseHash(passPhrase));
			return (object)null;
		});
	}

	internal void SetKeyforAllServiceAppsInstances(string passPhrase)
	{
		ValidateProposedPassphraseComplexity(passPhrase);
		ExecuteOnAllServiceAppInstances("SetKeyforAllServiceAppsInstances", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.SetMasterSecretKey(CryptoHelper.GetPassPhraseHash(passPhrase));
			return (object)null;
		});
	}

	internal void SetKey(SecureString passPhrase)
	{
		ValidateProposedPassphraseComplexity(passPhrase);
		Execute("SetMasterSecretKey", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.SetMasterSecretKey(CryptoHelper.GetPassPhraseHash(passPhrase));
			return (object)null;
		});
	}

	internal void SetKeyforAllServiceAppsInstances(SecureString passPhrase)
	{
		ValidateProposedPassphraseComplexity(passPhrase);
		ExecuteOnAllServiceAppInstances("SetKeyforAllServiceAppsInstances", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.SetMasterSecretKey(CryptoHelper.GetPassPhraseHash(passPhrase));
			return (object)null;
		});
	}

	internal void SetChangeKeyPassphrase(string passPhrase)
	{
		ValidateProposedPassphraseComplexity(passPhrase);
		Execute("SetChangeKeyPassphrase", validateCanary: true, delegate(ISecureStoreServiceApplication serviceApplication)
		{
			serviceApplication.SetChangeKeyPassphrase(CryptoHelper.GetPassPhraseHash(passPhrase));
			return (object)null;
		});
	}

	public override void Provision()
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		loadBalancer.Provision();
		((SPServiceApplicationProxy)this).Provision();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
	}

	public override void Unprovision(bool deleteData)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)3;
		loadBalancer.Unprovision();
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		((SPPersistedObject)this).Update();
	}

	private T Execute<T>(string operationName, bool validateCanary, ExecuteDelegate<T> operation)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		ValidateLicense();
		if (validateCanary)
		{
			ValidateCanary();
		}
		ValidateProxyStatusIsOnline();
		_stackLogger.LogStack(2, operationName);
		ISecureStoreServiceApplication secureStoreServiceApplication = null;
		SPServiceLoadBalancerContext val = null;
		Uri uri = null;
		int num = 0;
		bool flag = false;
		T result = default(T);
		do
		{
			try
			{
				SPMonitoredScope val2 = new SPMonitoredScope("ExecuteOnChannel: " + operationName);
				try
				{
					flag = false;
					val = loadBalancer.BeginOperation();
					uri = val.EndpointAddress;
					secureStoreServiceApplication = GetChannel(uri);
					using (new OperationContextScope(secureStoreServiceApplication as IContextChannel))
					{
						if (IsOnTenantAdminSite())
						{
							MessageHeader<bool> messageHeader = new MessageHeader<bool>(content: true);
							OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader.GetUntypedHeader("IsTenantAdmin", "SSS"));
						}
						MessageHeader<string> messageHeader2 = new MessageHeader<string>(SecureStoreProviderInformation.CurrentBuildFileVersion.ToString());
						OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader2.GetUntypedHeader("ProxyVersion", "SecureStore"));
						result = operation(secureStoreServiceApplication);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (FaultException<SecureStoreServiceCredentialsNotFoundFault> ex)
			{
				throw ex.Detail.GetSecureStoreServiceCredentialsNotFoundException();
			}
			catch (FaultException<SecureStoreServiceTargetApplicationNotFoundFault> ex2)
			{
				throw ex2.Detail.GetSecureStoreServiceTargetApplicationNotFoundException();
			}
			catch (FaultException<SecureStoreServiceFault> ex3)
			{
				SecureStoreServiceFault detail = ex3.Detail;
				if (detail.ErrorCode == SecureStoreErrorCode.InvalidUserInput)
				{
					ExceptionDetail innerExceptionDetail = detail.InnerExceptionDetail;
					throw new FaultException<ExceptionDetail>(innerExceptionDetail, ex3.Reason, ex3.Code, ex3.Action);
				}
				throw ex3.Detail.GetSecureStoreServiceException();
			}
			catch (FaultException<SecureStoreServiceConnectionSettingsAlreadyExistFault> ex4)
			{
				throw ex4.Detail.GetSecureStoreServiceConnectionSettingsAlreadyExistException();
			}
			catch (FaultException<ConnectionSettingsNotFoundFault> ex5)
			{
				throw ex5.Detail.GetConnectionSettingsNotFoundException();
			}
			catch (FaultException<ArgumentException> ex6)
			{
				ArgumentException detail2 = ex6.Detail;
				throw new ArgumentException(detail2.Message, detail2);
			}
			catch (FaultException<InvalidOperationException> ex7)
			{
				InvalidOperationException detail3 = ex7.Detail;
				throw new InvalidOperationException(detail3.Message, detail3);
			}
			catch (FaultException<ArgumentNullException> ex8)
			{
				ArgumentNullException detail4 = ex8.Detail;
				throw new ArgumentNullException(detail4.Message, detail4);
			}
			catch (FaultException<ArgumentOutOfRangeException> ex9)
			{
				ArgumentOutOfRangeException detail5 = ex9.Detail;
				throw new ArgumentOutOfRangeException(detail5.Message, detail5);
			}
			catch (CommunicationException ex10)
			{
				ULSEvent.eventSECURESTORE_PROXY_UNEXPECTED_EXCEPTION.Send(((SPPersistedObject)this).Name, ex10.Message);
				ULS.SendTraceTag(2425926u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unexpected exception from endpoint address : {0}", uri);
				ULS.SendTraceTag(2425927u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Logging unknown/unexpected client side exception: {0}. This will cause this application server to be removed from the load balancer queue. Exception: {1}.", ex10.GetType().Name, ex10.ToString());
				if (ex10 is ServerTooBusyException || ex10 is EndpointNotFoundException)
				{
					flag = true;
				}
				val.Status = (SPServiceLoadBalancerStatus)1;
				if (!flag || num + 1 >= 2)
				{
					throw FilteredCommunicationException(ex10, Resources.ResourceManager.GetString("Sss_GenericError"));
				}
				ULS.SendTraceTag(2762752u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Retriable exception has occured. Retry number {0}. Maximum number of retries are {1}", num + 1, 2);
			}
			catch (Exception ex11)
			{
				ULSEvent.eventSECURESTORE_PROXY_UNEXPECTED_EXCEPTION.Send(((SPPersistedObject)this).Name, ex11.Message);
				ULS.SendTraceTag(1681484900u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unexpected exception from endpoint address : {0}", uri);
				ULS.SendTraceTag(1681484901u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Logging unknown/unexpected client side exception: {0}. This will cause this application server to be removed from the load balancer queue. Exception: {1}.", ex11.GetType().Name, ex11.ToString());
				if (val != null)
				{
					val.Status = (SPServiceLoadBalancerStatus)1;
				}
				throw;
			}
			finally
			{
				num++;
				if (secureStoreServiceApplication != null && secureStoreServiceApplication is IChannel { State: CommunicationState.Opened } channel)
				{
					channel.Close();
				}
				if (val != null)
				{
					val.EndOperation();
				}
			}
		}
		while (num < 2 && flag);
		return result;
	}

	private T ExecuteOnAllServiceAppInstances<T>(string operationName, bool validateCanary, ExecuteDelegate<T> operation)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		ULS.SendTraceTag(6049937u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Operation {0} is called within ExecuteOnAllServiceAppInstances, current proxy name is {1}.", operationName, ((SPPersistedObject)this).Name);
		ValidateLicense();
		if (validateCanary)
		{
			ValidateCanary();
		}
		ValidateProxyStatusIsOnline();
		T result = default(T);
		SecureStoreServiceApplication secureStoreServiceApplication = null;
		IServiceEndpoint val = null;
		int num = 0;
		int num2 = 0;
		SecureStoreService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null || ((SPService)value).Applications == null)
		{
			ULS.SendTraceTag(6049938u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "No Secure Store Service Application is found on this farm.");
			throw new ArgumentException("secureStoreService.Applications");
		}
		foreach (SecureStoreServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)
		{
			if ((SPPersistedObject)(object)item != (SPPersistedObject)null && ((SPIisWebServiceApplication)item).Uri == ((SPIisWebServiceApplicationProxy)this).ServiceEndpointUri)
			{
				secureStoreServiceApplication = SPFarm.Local.GetObject(((SPPersistedObject)item).Id) as SecureStoreServiceApplication;
				break;
			}
		}
		if ((SPPersistedObject)(object)secureStoreServiceApplication == (SPPersistedObject)null || ((SPIisWebServiceApplication)secureStoreServiceApplication).Endpoints == null)
		{
			ULS.SendTraceTag(6049939u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "No Secure Store Service Application endpoints is found.");
			throw new ArgumentException("app.Endpoints");
		}
		val = ((SPIisWebServiceApplication)secureStoreServiceApplication).Endpoints.First();
		if (val == null || val.ListenUris == null)
		{
			ULS.SendTraceTag(6049940u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "No Secure Store Service Application endpoint Uris is found.");
			throw new ArgumentException("sssEndpoint.ListenUris");
		}
		SPMonitoredScope val2 = new SPMonitoredScope("ExecuteOnAllEndpointsChannel: " + operationName);
		try
		{
			num2 = val.ListenUris.Count() - 1;
			foreach (Uri listenUri in val.ListenUris)
			{
				ISecureStoreServiceApplication secureStoreServiceApplication3 = null;
				Uri uri = null;
				try
				{
					uri = listenUri;
					secureStoreServiceApplication3 = GetChannel(uri);
					ULS.SendTraceTag(6049941u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "EndPoint {0} is touched during {1}.", uri.AbsoluteUri, operationName);
					using (new OperationContextScope(secureStoreServiceApplication3 as IContextChannel))
					{
						if (IsOnTenantAdminSite())
						{
							MessageHeader<bool> messageHeader = new MessageHeader<bool>(content: true);
							OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader.GetUntypedHeader("IsTenantAdmin", "SSS"));
						}
						MessageHeader<string> messageHeader2 = new MessageHeader<string>(SecureStoreProviderInformation.CurrentBuildFileVersion.ToString());
						OperationContext.Current.OutgoingMessageHeaders.Add(messageHeader2.GetUntypedHeader("ProxyVersion", "SecureStore"));
						result = operation(secureStoreServiceApplication3);
					}
				}
				catch (Exception ex)
				{
					num++;
					ULS.SendTraceTag(6049942u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "A failure {0} happens during ExecuteOnAllServiceAppInstances for endpoint {1}. Detailed exception: {2}.", ex.GetType().Name, uri.AbsoluteUri, ex.ToString());
					if (num > num2)
					{
						throw;
					}
				}
				finally
				{
					if (secureStoreServiceApplication3 != null && secureStoreServiceApplication3 is IChannel { State: CommunicationState.Opened } channel)
					{
						channel.Close();
					}
				}
			}
			return result;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		return "https";
	}

	private ISecureStoreServiceApplication GetChannel(Uri address)
	{
		EndpointAddress endpointAddress = new EndpointAddress(address);
		string endpointConfigurationName = GetEndpointConfigurationName(address);
		if (m_ChannelFactory == null || endpointConfigurationName != m_EndpointConfigurationName)
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelFactory == null || endpointConfigurationName != m_EndpointConfigurationName)
				{
					if (m_ChannelFactory != null)
					{
						((IDisposable)m_ChannelFactory).Dispose();
					}
					m_ChannelFactory = CreateChannelFactory<ISecureStoreServiceApplication>(endpointConfigurationName);
					m_EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		return SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<ISecureStoreServiceApplication>(m_ChannelFactory, endpointAddress);
	}

	private ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\SecureStore");
		Configuration configuration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(currentGenericSetupPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		SPChannelFactoryOperations.ConfigureCredentials<T>((ChannelFactory<T>)configurationChannelFactory, (SPServiceAuthenticationMode)0);
		return configurationChannelFactory;
	}

	private static void ValidateCanary()
	{
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1731211382u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Access Denied: Canary check failed");
			SecureStoreServiceException ex = new SecureStoreServiceException(Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore"));
			ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
			throw ex;
		}
	}

	private static void ValidateLicense()
	{
		if (Licensing.HasExpired)
		{
			ULS.SendTraceTag(1731227190u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "The trial period for this product has expired or this feature is not supported in this SKU.");
			throw new ProductExpiredException(Resources.ResourceManager.GetString("Sss_InvalidSku"));
		}
	}

	private void ValidateProxyStatusIsOnline()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)this).Status != 0)
		{
			throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("SharedService_Error_ProxyNotOnline"), new object[1] { ((SPPersistedObject)this).Name }));
		}
	}

	private Guid GetRawPartitionId(SPServiceContext context)
	{
		if (context == (SPServiceContext)null)
		{
			context = SPServiceContext.Current;
		}
		Guid siteSubscriptionId = Guid.Empty;
		if ((SPServiceContext)null != context)
		{
			siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId);
		}
		return SPServiceApplicationProxyUtilities.GetRawPartitionId((SPServiceApplicationProxy)(object)this, siteSubscriptionId);
	}

	internal static Guid GetRawPartitionId(SPServiceContext context, SecureStoreServiceApplicationProxy proxy)
	{
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		if (context == (SPServiceContext)null)
		{
			context = SPServiceContext.Current;
		}
		Guid siteSubscriptionId = Guid.Empty;
		if ((SPServiceContext)null != context)
		{
			siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscriptionId);
		}
		return SPServiceApplicationProxyUtilities.GetRawPartitionId((SPServiceApplicationProxy)(object)proxy, siteSubscriptionId);
	}

	internal static void ValidateProposedPassphraseComplexity(string masterPassphrase)
	{
		ValidateProposedPassphraseComplexity(SecureStringHelper.MakeSecureString(masterPassphrase));
	}

	internal static void ValidateProposedPassphraseComplexity(SecureString masterPassphrase)
	{
		bool flag = true;
		if (masterPassphrase == null || masterPassphrase.Length == 0)
		{
			flag = false;
		}
		else
		{
			char[] chars = SecureStringHelper.GetChars(masterPassphrase);
			int num = 0;
			for (int i = 0; i < chars.Length; i++)
			{
				if ('a' <= chars[i] && chars[i] <= 'z')
				{
					num++;
					break;
				}
			}
			for (int i = 0; i < chars.Length; i++)
			{
				if ('A' <= chars[i] && chars[i] <= 'Z')
				{
					num++;
					break;
				}
			}
			for (int i = 0; i < chars.Length; i++)
			{
				if ('0' <= chars[i] && chars[i] <= '9')
				{
					num++;
					break;
				}
			}
			for (int i = 0; i < chars.Length; i++)
			{
				if (('a' > chars[i] || chars[i] > 'z') && ('A' > chars[i] || chars[i] > 'Z') && ('0' > chars[i] || chars[i] > '9'))
				{
					num++;
					break;
				}
			}
			if (num < 3 || chars.Length < 8)
			{
				flag = false;
			}
			SecureStringHelper.ClearChars(chars);
		}
		if (!flag)
		{
			throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("SecureStore_KM_PassphraseNotComplexEnough"), new object[1] { 8 }));
		}
	}

	internal static bool IsOnTenantAdminSite()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between I4 and Unknown
		if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.Site == null)
		{
			return false;
		}
		return 1 == (int)SPContext.Current.Web.Site.AdministrationSiteType;
	}

	private Exception FilteredCommunicationException(CommunicationException ex, string message)
	{
		if (ex is FaultException)
		{
			ULS.SendTraceTag(2425928u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "exception is faultexception");
			return new FaultException(message);
		}
		return ex.GetType().Name switch
		{
			"ActionNotSupportedException" => new ActionNotSupportedException(message), 
			"AddressAccessDeniedException" => new AddressAccessDeniedException(message), 
			"AddressAlreadyInUseException" => new AddressAlreadyInUseException(message), 
			"ChannelTerminatedException" => new ChannelTerminatedException(message), 
			"CommunicationObjectAbortedException" => new CommunicationObjectAbortedException(message), 
			"CommunicationObjectFaultedException" => new CommunicationObjectFaultedException(message), 
			"MessageFilterException" => new MessageFilterException(message), 
			"EndpointNotFoundException" => new EndpointNotFoundException(message), 
			"FaultException" => new FaultException(message), 
			"PoisonMessageException" => new PoisonMessageException(message), 
			"ProtocolException" => new ProtocolException(message), 
			"MessageSecurityException" => new MessageSecurityException(message), 
			"SecurityAccessDeniedException" => new SecurityAccessDeniedException(message), 
			"SecurityNegotiationException" => new SecurityNegotiationException(message), 
			"ServerTooBusyException" => new ServerTooBusyException(message), 
			"ServiceActivationException" => new AddressAccessDeniedException(message), 
			_ => new CommunicationException(message), 
		};
	}
}
