using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.PeopleSoapProxy;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[WebServiceBinding(Name = "PeopleSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class People : SoapHttpClientProtocol
{
	private SendOrPostCallback ResolvePrincipalsOperationCompleted;

	private SendOrPostCallback SearchPrincipalsOperationCompleted;

	public event ResolvePrincipalsCompletedEventHandler ResolvePrincipalsCompleted;

	public event SearchPrincipalsCompletedEventHandler SearchPrincipalsCompleted;

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/ResolvePrincipals", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArrayItem(IsNullable = false)]
	public PrincipalInfo[] ResolvePrincipals(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList)
	{
		object[] array = Invoke("ResolvePrincipals", new object[3] { principalKeys, principalType, addToUserInfoList });
		return (PrincipalInfo[])array[0];
	}

	public IAsyncResult BeginResolvePrincipals(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ResolvePrincipals", new object[3] { principalKeys, principalType, addToUserInfoList }, callback, asyncState);
	}

	public PrincipalInfo[] EndResolvePrincipals(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PrincipalInfo[])array[0];
	}

	public void ResolvePrincipalsAsync(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList)
	{
		ResolvePrincipalsAsync(principalKeys, principalType, addToUserInfoList, null);
	}

	public void ResolvePrincipalsAsync(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList, object userState)
	{
		if (ResolvePrincipalsOperationCompleted == null)
		{
			ResolvePrincipalsOperationCompleted = OnResolvePrincipalsOperationCompleted;
		}
		InvokeAsync("ResolvePrincipals", new object[3] { principalKeys, principalType, addToUserInfoList }, ResolvePrincipalsOperationCompleted, userState);
	}

	private void OnResolvePrincipalsOperationCompleted(object arg)
	{
		if (this.ResolvePrincipalsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ResolvePrincipalsCompleted(this, new ResolvePrincipalsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/SearchPrincipals", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArrayItem(IsNullable = false)]
	public PrincipalInfo[] SearchPrincipals(string searchText, int maxResults, SPPrincipalType principalType)
	{
		object[] array = Invoke("SearchPrincipals", new object[3] { searchText, maxResults, principalType });
		return (PrincipalInfo[])array[0];
	}

	public IAsyncResult BeginSearchPrincipals(string searchText, int maxResults, SPPrincipalType principalType, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SearchPrincipals", new object[3] { searchText, maxResults, principalType }, callback, asyncState);
	}

	public PrincipalInfo[] EndSearchPrincipals(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PrincipalInfo[])array[0];
	}

	public void SearchPrincipalsAsync(string searchText, int maxResults, SPPrincipalType principalType)
	{
		SearchPrincipalsAsync(searchText, maxResults, principalType, null);
	}

	public void SearchPrincipalsAsync(string searchText, int maxResults, SPPrincipalType principalType, object userState)
	{
		if (SearchPrincipalsOperationCompleted == null)
		{
			SearchPrincipalsOperationCompleted = OnSearchPrincipalsOperationCompleted;
		}
		InvokeAsync("SearchPrincipals", new object[3] { searchText, maxResults, principalType }, SearchPrincipalsOperationCompleted, userState);
	}

	private void OnSearchPrincipalsOperationCompleted(object arg)
	{
		if (this.SearchPrincipalsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SearchPrincipalsCompleted(this, new SearchPrincipalsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
