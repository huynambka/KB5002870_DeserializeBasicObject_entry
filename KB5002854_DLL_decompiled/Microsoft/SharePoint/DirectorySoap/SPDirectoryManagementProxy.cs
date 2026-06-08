using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.DirectorySoap;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[WebServiceBinding(Name = "SharepointEmailWSSoap", Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
internal class SPDirectoryManagementProxy : SoapHttpClientProtocol
{
	private int m_Version;

	public SPDirectoryManagementProxy(string url, int version)
	{
		base.Url = url;
		base.Credentials = CredentialCache.DefaultCredentials;
		m_Version = version;
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/CreateContact", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestStatus CreateContact(string Alias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags, string Requestor)
	{
		object[] parameters = ((m_Version != 1) ? new object[6] { Alias, FirstName, LastName, ForwardingEmail, Flags, Requestor } : new object[5] { Alias, FirstName, LastName, ForwardingEmail, Flags });
		object[] array = Invoke("CreateContact", parameters);
		return (RequestStatus)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/DeleteContact", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestStatus DeleteContact(string Alias, string Requestor)
	{
		object[] parameters = ((m_Version != 1) ? new object[2] { Alias, Requestor } : new object[1] { Alias });
		object[] array = Invoke("DeleteContact", parameters);
		return (RequestStatus)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ModifyContact", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestStatus ModifyContact(string OldAlias, string NewAlias, string FirstName, string LastName, string ForwardingEmail, ContactFlags Flags)
	{
		object[] array = Invoke("ModifyContact", new object[6] { OldAlias, NewAlias, FirstName, LastName, ForwardingEmail, Flags });
		return (RequestStatus)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/CreateDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestResponse CreateDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
	{
		object[] array = Invoke("CreateDistributionGroup", new object[6] { Alias, Name, Description, ContactCN, Info, Flags });
		return (RequestResponse)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/DeleteDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestResponse DeleteDistributionGroup(string Alias, RequestInfo Info)
	{
		object[] array = Invoke("DeleteDistributionGroup", new object[2] { Alias, Info });
		return (RequestResponse)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/RenameDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestResponse RenameDistributionGroup(string OldAlias, string NewAlias, RequestInfo Info)
	{
		object[] array = Invoke("RenameDistributionGroup", new object[3] { OldAlias, NewAlias, Info });
		return (RequestResponse)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ModifyDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestResponse ModifyDistributionGroup(string Alias, string Name, string Description, string ContactCN, RequestInfo Info, DistributionGroupFlags Flags)
	{
		object[] array = Invoke("ModifyDistributionGroup", new object[6] { Alias, Name, Description, ContactCN, Info, Flags });
		return (RequestResponse)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/GetJobStatus", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestResponse GetJobStatus(int JobId)
	{
		object[] array = Invoke("GetJobStatus", new object[1] { JobId });
		return (RequestResponse)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ChangeUsersMembershipInDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestStatus ChangeUsersMembershipInDistributionGroup(string Alias, string[] AddNt4NameList, string[] DeleteNt4NameList, bool DeleteAllCurrentMembers)
	{
		object[] array = Invoke("ChangeUsersMembershipInDistributionGroup", new object[4] { Alias, AddNt4NameList, DeleteNt4NameList, DeleteAllCurrentMembers });
		return (RequestStatus)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/ChangeContactsMembershipInDistributionGroup", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RequestStatus ChangeContactsMembershipInDistributionGroup(string Alias, string[] AddListForContacts, string[] DeleteListForContacts, bool DeleteAllCurrentMembers)
	{
		object[] array = Invoke("ChangeContactsMembershipInDistributionGroup", new object[4] { Alias, AddListForContacts, DeleteListForContacts, DeleteAllCurrentMembers });
		return (RequestStatus)array[0];
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePoint/SharepointEmailWS/GetVersion", RequestNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", ResponseNamespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int GetVersion()
	{
		object[] array = Invoke("GetVersion", new object[0]);
		return (int)array[0];
	}
}
