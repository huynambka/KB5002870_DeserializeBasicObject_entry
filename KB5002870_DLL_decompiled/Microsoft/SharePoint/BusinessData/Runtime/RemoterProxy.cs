using System;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class RemoterProxy : ClientBase<IRemoteExecutionService>, IRemoteExecutionService
{
	public RemoterProxy(string address)
		: base(GetBinding(), new EndpointAddress(address))
	{
		base.ClientCredentials.SupportInteractive = true;
		base.ClientCredentials.Windows.AllowedImpersonationLevel = TokenImpersonationLevel.Delegation;
	}

	private static Binding GetBinding()
	{
		BasicHttpBinding basicHttpBinding = new BasicHttpBinding();
		basicHttpBinding.TransferMode = TransferMode.StreamedResponse;
		basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
		basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
		basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Ntlm;
		basicHttpBinding.MaxBufferSize = 1073741824;
		basicHttpBinding.MaxReceivedMessageSize = 1073741824L;
		basicHttpBinding.MessageEncoding = WSMessageEncoding.Mtom;
		basicHttpBinding.AllowCookies = true;
		basicHttpBinding.CloseTimeout = new TimeSpan(1, 0, 0);
		basicHttpBinding.ReceiveTimeout = new TimeSpan(1, 0, 0);
		basicHttpBinding.SendTimeout = new TimeSpan(1, 0, 0);
		return basicHttpBinding;
	}

	public Stream ExecuteBdcMethod(string dataClassNamespace, string dataClassName, string dataClassVersion, string lobSystemInstanceName, string methodInstanceName, int callerLcid, string[] serializedOverrideArgs)
	{
		IRemoteExecutionService val = base.Channel;
		try
		{
			return val.ExecuteBdcMethod(dataClassNamespace, dataClassName, dataClassVersion, lobSystemInstanceName, methodInstanceName, callerLcid, serializedOverrideArgs);
		}
		catch (FaultException<BdcSerializedExceptionState> ex)
		{
			ex.Detail.Rethrow();
			throw new InvalidProgramException();
		}
		catch (FaultException<ArgumentException> ex2)
		{
			ArgumentException detail = ex2.Detail;
			throw new ArgumentException(detail.Message, detail);
		}
		catch (FaultException<InvalidOperationException> ex3)
		{
			InvalidOperationException detail2 = ex3.Detail;
			throw new InvalidOperationException(detail2.Message, detail2);
		}
		catch (FaultException<ArgumentNullException> ex4)
		{
			ArgumentNullException detail3 = ex4.Detail;
			throw new ArgumentNullException(detail3.Message, detail3);
		}
		catch (FaultException<ArgumentOutOfRangeException> ex5)
		{
			ArgumentOutOfRangeException detail4 = ex5.Detail;
			throw new ArgumentOutOfRangeException(detail4.Message, detail4);
		}
	}
}
