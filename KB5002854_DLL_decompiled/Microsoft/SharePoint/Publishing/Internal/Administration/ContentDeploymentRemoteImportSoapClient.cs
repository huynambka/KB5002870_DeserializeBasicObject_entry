using System;
using System.Net;
using System.Reflection;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing.Administration.WebServices;
using Microsoft.SharePoint.Publishing.Internal.Xml;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

[Obfuscation(ApplyToMembers = true, Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[WebServiceBinding(Name = "RemoteBinding", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
internal class ContentDeploymentRemoteImportSoapClient : SoapHttpClientProtocol
{
	public ContentDeploymentRemoteImportSoapClient(string adminPortUrl)
	{
		base.Url = ContentDeploymentRemoteImport.GetWebServiceUrl(adminPortUrl);
		base.Credentials = CredentialCache.DefaultCredentials;
	}

	internal string GetRemoteAdminServerUrl()
	{
		string fullBuildVersion = OfficeVersion.FullBuildVersion;
		return GetRemoteAdminServerUrl(fullBuildVersion);
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetRemoteAdminServerUrl", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetRemoteAdminServerUrl(string clientVersion)
	{
		object[] array = InvokeInternal("GetRemoteAdminServerUrl", new object[1] { clientVersion });
		string result = string.Empty;
		if (array.Length == 1)
		{
			result = (string)array[0];
		}
		return result;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetVirtualServersInformation", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public VirtualServerInformation[] GetVirtualServersInformation()
	{
		object[] array = InvokeInternal("GetVirtualServersInformation", new object[0]);
		VirtualServerInformation[] result = new VirtualServerInformation[0];
		if (array.Length == 1)
		{
			result = (VirtualServerInformation[])array[0];
		}
		return result;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetSiteCollectionNames", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string[] GetSiteCollectionNames(string virtualServerUrl)
	{
		object[] array = InvokeInternal("GetSiteCollectionNames", new object[1] { virtualServerUrl });
		string[] result = new string[0];
		if (array.Length == 1)
		{
			result = (string[])array[0];
		}
		return result;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/CreateJob", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Guid CreateJob(string description, Guid sourceId, string destinationServerUrl, string destinationSiteCollection, SPIncludeSecurity includeSecurity, SPImportUserInfoDateTimeOption includeUserInfoDateTime, bool enableEventReceivers, bool fileCompression)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		object[] array = InvokeInternal("CreateJob", new object[8] { description, sourceId, destinationServerUrl, destinationSiteCollection, includeSecurity, includeUserInfoDateTime, enableEventReceivers, fileCompression });
		Guid result = Guid.Empty;
		if (array.Length == 1)
		{
			result = (Guid)array[0];
		}
		return result;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetJobStatus", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public ContentDeploymentRemoteJobStatus GetJobStatus(Guid jobId)
	{
		object[] array = InvokeInternal("GetJobStatus", new object[1] { jobId });
		return (ContentDeploymentRemoteJobStatus)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/RunJob", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void RunJob(Guid jobId)
	{
		InvokeInternal("RunJob", new object[1] { jobId });
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DeleteJob", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteJob(Guid jobId)
	{
		InvokeInternal("DeleteJob", new object[1] { jobId });
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/CancelJob", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void CancelJob(Guid jobId)
	{
		InvokeInternal("CancelJob", new object[1] { jobId });
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DeleteImportLogs", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteImportLogs(Guid sourceJobId)
	{
		InvokeInternal("DeleteImportLogs", new object[1] { sourceJobId });
	}

	private object[] InvokeInternal(string methodName, object[] parameters)
	{
		try
		{
			return Invoke(methodName, parameters);
		}
		catch (InvalidOperationException ex)
		{
			int num = ex.Message.IndexOf(Environment.NewLine, StringComparison.Ordinal);
			throw new SoapException((num == -1) ? ex.Message : ex.Message.Substring(0, checked(num + 1)), SoapException.ServerFaultCode, ex);
		}
		catch (NotSupportedException ex2)
		{
			throw new SoapException(ex2.Message, SoapException.ClientFaultCode, ex2);
		}
	}
}
