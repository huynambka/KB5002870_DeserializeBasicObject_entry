using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.DirectorySoap
{
	// Token: 0x0200133C RID: 4924
	[DebuggerStepThrough]
	[GeneratedCode("wsdl", "2.0.50727.42")]
	[DesignerCategory("code")]
	[WebServiceBinding(Name = "SharepointEmailWSSoap", Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
	internal class SPDirectoryManagementProxy : SoapHttpClientProtocol
	{
		// Token: 0x0600C525 RID: 50469 RVA: 0x004F85CA File Offset: 0x004F67CA
		public SPDirectoryManagementProxy(string url, int version)
		{
			base.Url = url;
			base.Credentials = CredentialCache.DefaultCredentials;
			this.m_Version = version;
		}

		// Token: 0x0600C526 RID: 50470 RVA: 0x004F85EC File Offset: 0x004F67EC
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/CreateContact", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestStatus CreateContact(string Alias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags, string Requestor)
		{
			object[] array;
			if (this.m_Version == 1)
			{
				array = new object[] { Alias, FirstName, LastName, ForwardingEmail, Flags };
			}
			else
			{
				array = new object[] { Alias, FirstName, LastName, ForwardingEmail, Flags, Requestor };
			}
			object[] array2 = base.Invoke("CreateContact", array);
			return (RequestStatus)array2[0];
		}

		// Token: 0x0600C527 RID: 50471 RVA: 0x004F8668 File Offset: 0x004F6868
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/DeleteContact", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestStatus DeleteContact(string Alias, string Requestor)
		{
			object[] array;
			if (this.m_Version == 1)
			{
				array = new object[] { Alias };
			}
			else
			{
				array = new object[] { Alias, Requestor };
			}
			object[] array2 = base.Invoke("DeleteContact", array);
			return (RequestStatus)array2[0];
		}

		// Token: 0x0600C528 RID: 50472 RVA: 0x004F86B4 File Offset: 0x004F68B4
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ModifyContact", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestStatus ModifyContact(string OldAlias, string NewAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
		{
			object[] array = base.Invoke("ModifyContact", new object[] { OldAlias, NewAlias, FirstName, LastName, ForwardingEmail, Flags });
			return (RequestStatus)array[0];
		}

		// Token: 0x0600C529 RID: 50473 RVA: 0x004F8700 File Offset: 0x004F6900
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/CreateDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestResponse CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
		{
			object[] array = base.Invoke("CreateDistributionGroup", new object[] { Alias, Name, Description, ContactCN, Info, Flags });
			return (RequestResponse)array[0];
		}

		// Token: 0x0600C52A RID: 50474 RVA: 0x004F874C File Offset: 0x004F694C
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/DeleteDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestResponse DeleteDistributionGroup(string Alias, RequestInfo Info)
		{
			object[] array = base.Invoke("DeleteDistributionGroup", new object[] { Alias, Info });
			return (RequestResponse)array[0];
		}

		// Token: 0x0600C52B RID: 50475 RVA: 0x004F8780 File Offset: 0x004F6980
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/RenameDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestResponse RenameDistributionGroup(string OldAlias, string NewAlias, RequestInfo Info)
		{
			object[] array = base.Invoke("RenameDistributionGroup", new object[] { OldAlias, NewAlias, Info });
			return (RequestResponse)array[0];
		}

		// Token: 0x0600C52C RID: 50476 RVA: 0x004F87B8 File Offset: 0x004F69B8
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ModifyDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestResponse ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
		{
			object[] array = base.Invoke("ModifyDistributionGroup", new object[] { Alias, Name, Description, ContactCN, Info, Flags });
			return (RequestResponse)array[0];
		}

		// Token: 0x0600C52D RID: 50477 RVA: 0x004F8804 File Offset: 0x004F6A04
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/GetJobStatus", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestResponse GetJobStatus(int JobId)
		{
			object[] array = base.Invoke("GetJobStatus", new object[] { JobId });
			return (RequestResponse)array[0];
		}

		// Token: 0x0600C52E RID: 50478 RVA: 0x004F8838 File Offset: 0x004F6A38
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ChangeUsersMembershipInDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestStatus ChangeUsersMembershipInDistributionGroup(string Alias, string[] AddNt4NameList, string[] DeleteNt4NameList, bool DeleteAllCurrentMembers)
		{
			object[] array = base.Invoke("ChangeUsersMembershipInDistributionGroup", new object[] { Alias, AddNt4NameList, DeleteNt4NameList, DeleteAllCurrentMembers });
			return (RequestStatus)array[0];
		}

		// Token: 0x0600C52F RID: 50479 RVA: 0x004F8878 File Offset: 0x004F6A78
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ChangeContactsMembershipInDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public RequestStatus ChangeContactsMembershipInDistributionGroup(string Alias, string[] AddListForContacts, string[] DeleteListForContacts, bool DeleteAllCurrentMembers)
		{
			object[] array = base.Invoke("ChangeContactsMembershipInDistributionGroup", new object[] { Alias, AddListForContacts, DeleteListForContacts, DeleteAllCurrentMembers });
			return (RequestStatus)array[0];
		}

		// Token: 0x0600C530 RID: 50480 RVA: 0x004F88B8 File Offset: 0x004F6AB8
		[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/GetVersion", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public int GetVersion()
		{
			object[] array = base.Invoke("GetVersion", new object[0]);
			return (int)array[0];
		}

		// Token: 0x0400740D RID: 29709
		private int m_Version;
	}
}
