using System;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200371C RID: 14108
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class RemoterProxy : ClientBase<IRemoteExecutionService>, IRemoteExecutionService
	{
		// Token: 0x06020A40 RID: 133696 RVA: 0x00B552AA File Offset: 0x00B534AA
		public RemoterProxy(string address)
			: base(RemoterProxy.GetBinding(), new EndpointAddress(address))
		{
			base.ClientCredentials.SupportInteractive = true;
			base.ClientCredentials.Windows.AllowedImpersonationLevel = TokenImpersonationLevel.Delegation;
		}

		// Token: 0x06020A41 RID: 133697 RVA: 0x00B552DC File Offset: 0x00B534DC
		private static Binding GetBinding()
		{
			return new BasicHttpBinding
			{
				TransferMode = TransferMode.StreamedResponse,
				Security = 
				{
					Mode = BasicHttpSecurityMode.TransportCredentialOnly,
					Transport = 
					{
						ClientCredentialType = HttpClientCredentialType.Ntlm,
						ProxyCredentialType = HttpProxyCredentialType.Ntlm
					}
				},
				MaxBufferSize = 1073741824,
				MaxReceivedMessageSize = 1073741824L,
				MessageEncoding = WSMessageEncoding.Mtom,
				AllowCookies = true,
				CloseTimeout = new TimeSpan(1, 0, 0),
				ReceiveTimeout = new TimeSpan(1, 0, 0),
				SendTimeout = new TimeSpan(1, 0, 0)
			};
		}

		// Token: 0x06020A42 RID: 133698 RVA: 0x00B55374 File Offset: 0x00B53574
		public Stream ExecuteBdcMethod(string dataClassNamespace, string dataClassName, string dataClassVersion, string lobSystemInstanceName, string methodInstanceName, int callerLcid, string[] serializedOverrideArgs)
		{
			IRemoteExecutionService channel = base.Channel;
			Stream stream;
			try
			{
				stream = channel.ExecuteBdcMethod(dataClassNamespace, dataClassName, dataClassVersion, lobSystemInstanceName, methodInstanceName, callerLcid, serializedOverrideArgs);
			}
			catch (FaultException<BdcSerializedExceptionState> faultException)
			{
				faultException.Detail.Rethrow();
				throw new InvalidProgramException();
			}
			catch (FaultException<ArgumentException> faultException2)
			{
				ArgumentException detail = faultException2.Detail;
				throw new ArgumentException(detail.Message, detail);
			}
			catch (FaultException<InvalidOperationException> faultException3)
			{
				InvalidOperationException detail2 = faultException3.Detail;
				throw new InvalidOperationException(detail2.Message, detail2);
			}
			catch (FaultException<ArgumentNullException> faultException4)
			{
				ArgumentNullException detail3 = faultException4.Detail;
				throw new ArgumentNullException(detail3.Message, detail3);
			}
			catch (FaultException<ArgumentOutOfRangeException> faultException5)
			{
				ArgumentOutOfRangeException detail4 = faultException5.Detail;
				throw new ArgumentOutOfRangeException(detail4.Message, detail4);
			}
			return stream;
		}
	}
}
