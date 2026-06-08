using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Online.Administration.WebService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
internal class BecWebServiceClient : ClientBase<IBecWebService>, IBecWebService
{
	public BecWebServiceClient()
	{
	}

	public BecWebServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public BecWebServiceClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public BecWebServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public BecWebServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public ReadApplicationPasswordsResponse ReadApplicationPasswords(ReadApplicationPasswordsRequest request)
	{
		return base.Channel.ReadApplicationPasswords(request);
	}

	public IAsyncResult BeginReadApplicationPasswords(ReadApplicationPasswordsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginReadApplicationPasswords(request, callback, asyncState);
	}

	public ReadApplicationPasswordsResponse EndReadApplicationPasswords(IAsyncResult result)
	{
		return base.Channel.EndReadApplicationPasswords(result);
	}

	public Response DeleteApplicationPassword(DeleteApplicationPasswordRequest request)
	{
		return base.Channel.DeleteApplicationPassword(request);
	}

	public IAsyncResult BeginDeleteApplicationPassword(DeleteApplicationPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginDeleteApplicationPassword(request, callback, asyncState);
	}

	public Response EndDeleteApplicationPassword(IAsyncResult result)
	{
		return base.Channel.EndDeleteApplicationPassword(result);
	}

	public UpdateUserCredentialsResponse UpdateUserCredentials(UpdateUserCredentialsRequest request)
	{
		return base.Channel.UpdateUserCredentials(request);
	}

	public IAsyncResult BeginUpdateUserCredentials(UpdateUserCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateUserCredentials(request, callback, asyncState);
	}

	public UpdateUserCredentialsResponse EndUpdateUserCredentials(IAsyncResult result)
	{
		return base.Channel.EndUpdateUserCredentials(result);
	}

	public Response SetO365ShellUserCustomization(SetO365ShellUserCustomizationRequest request)
	{
		return base.Channel.SetO365ShellUserCustomization(request);
	}

	public IAsyncResult BeginSetO365ShellUserCustomization(SetO365ShellUserCustomizationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetO365ShellUserCustomization(request, callback, asyncState);
	}

	public Response EndSetO365ShellUserCustomization(IAsyncResult result)
	{
		return base.Channel.EndSetO365ShellUserCustomization(result);
	}

	public Response SetUserStrongAuthenticationProofTime(SetUserStrongAuthenticationProofTimeRequest request)
	{
		return base.Channel.SetUserStrongAuthenticationProofTime(request);
	}

	public IAsyncResult BeginSetUserStrongAuthenticationProofTime(SetUserStrongAuthenticationProofTimeRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserStrongAuthenticationProofTime(request, callback, asyncState);
	}

	public Response EndSetUserStrongAuthenticationProofTime(IAsyncResult result)
	{
		return base.Channel.EndSetUserStrongAuthenticationProofTime(result);
	}

	public Response SetUserStrongAuthenticationRememberDevicesNotIssuedBefore(SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest request)
	{
		return base.Channel.SetUserStrongAuthenticationRememberDevicesNotIssuedBefore(request);
	}

	public IAsyncResult BeginSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(request, callback, asyncState);
	}

	public Response EndSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(IAsyncResult result)
	{
		return base.Channel.EndSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(result);
	}

	public Response AddUserView(AddUserViewRequest request)
	{
		return base.Channel.AddUserView(request);
	}

	public IAsyncResult BeginAddUserView(AddUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUserView(request, callback, asyncState);
	}

	public Response EndAddUserView(IAsyncResult result)
	{
		return base.Channel.EndAddUserView(result);
	}

	public GetUserViewResponse GetUserView(GetUserViewRequest request)
	{
		return base.Channel.GetUserView(request);
	}

	public IAsyncResult BeginGetUserView(GetUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserView(request, callback, asyncState);
	}

	public GetUserViewResponse EndGetUserView(IAsyncResult result)
	{
		return base.Channel.EndGetUserView(result);
	}

	public GetUserViewByNameResponse GetUserViewByName(GetUserViewByNameRequest request)
	{
		return base.Channel.GetUserViewByName(request);
	}

	public IAsyncResult BeginGetUserViewByName(GetUserViewByNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserViewByName(request, callback, asyncState);
	}

	public GetUserViewByNameResponse EndGetUserViewByName(IAsyncResult result)
	{
		return base.Channel.EndGetUserViewByName(result);
	}

	public ListUserViewsResponse ListUserViews(Request request)
	{
		return base.Channel.ListUserViews(request);
	}

	public IAsyncResult BeginListUserViews(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUserViews(request, callback, asyncState);
	}

	public ListUserViewsResponse EndListUserViews(IAsyncResult result)
	{
		return base.Channel.EndListUserViews(result);
	}

	public Response RemoveUserView(RemoveUserViewRequest request)
	{
		return base.Channel.RemoveUserView(request);
	}

	public IAsyncResult BeginRemoveUserView(RemoveUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUserView(request, callback, asyncState);
	}

	public Response EndRemoveUserView(IAsyncResult result)
	{
		return base.Channel.EndRemoveUserView(result);
	}

	public Response RemoveUserViewByName(RemoveUserViewByNameRequest request)
	{
		return base.Channel.RemoveUserViewByName(request);
	}

	public IAsyncResult BeginRemoveUserViewByName(RemoveUserViewByNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUserViewByName(request, callback, asyncState);
	}

	public Response EndRemoveUserViewByName(IAsyncResult result)
	{
		return base.Channel.EndRemoveUserViewByName(result);
	}

	public Response SetUserView(SetUserViewRequest request)
	{
		return base.Channel.SetUserView(request);
	}

	public IAsyncResult BeginSetUserView(SetUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserView(request, callback, asyncState);
	}

	public Response EndSetUserView(IAsyncResult result)
	{
		return base.Channel.EndSetUserView(result);
	}

	public AddServicePrincipalResponse AddServicePrincipal(AddServicePrincipalRequest request)
	{
		return base.Channel.AddServicePrincipal(request);
	}

	public IAsyncResult BeginAddServicePrincipal(AddServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipal(request, callback, asyncState);
	}

	public AddServicePrincipalResponse EndAddServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipal(result);
	}

	public AddServicePrincipalFromTemplateResponse AddServicePrincipalFromTemplate(AddServicePrincipalFromTemplateRequest request)
	{
		return base.Channel.AddServicePrincipalFromTemplate(request);
	}

	public IAsyncResult BeginAddServicePrincipalFromTemplate(AddServicePrincipalFromTemplateRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalFromTemplate(request, callback, asyncState);
	}

	public AddServicePrincipalFromTemplateResponse EndAddServicePrincipalFromTemplate(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalFromTemplate(result);
	}

	public Response AddServicePrincipalCredentials(AddServicePrincipalCredentialsRequest request)
	{
		return base.Channel.AddServicePrincipalCredentials(request);
	}

	public IAsyncResult BeginAddServicePrincipalCredentials(AddServicePrincipalCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalCredentials(request, callback, asyncState);
	}

	public Response EndAddServicePrincipalCredentials(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalCredentials(result);
	}

	public Response AddServicePrincipalCredentialsBySpn(AddServicePrincipalCredentialsBySpnRequest request)
	{
		return base.Channel.AddServicePrincipalCredentialsBySpn(request);
	}

	public IAsyncResult BeginAddServicePrincipalCredentialsBySpn(AddServicePrincipalCredentialsBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalCredentialsBySpn(request, callback, asyncState);
	}

	public Response EndAddServicePrincipalCredentialsBySpn(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalCredentialsBySpn(result);
	}

	public Response AddServicePrincipalCredentialsByAppPrincipalId(AddServicePrincipalCredentialsByAppPrincipalIdRequest request)
	{
		return base.Channel.AddServicePrincipalCredentialsByAppPrincipalId(request);
	}

	public IAsyncResult BeginAddServicePrincipalCredentialsByAppPrincipalId(AddServicePrincipalCredentialsByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalCredentialsByAppPrincipalId(request, callback, asyncState);
	}

	public Response EndAddServicePrincipalCredentialsByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalCredentialsByAppPrincipalId(result);
	}

	public Response RemoveFirstPartyServicePrincipal(RemoveFirstPartyServicePrincipalRequest request)
	{
		return base.Channel.RemoveFirstPartyServicePrincipal(request);
	}

	public IAsyncResult BeginRemoveFirstPartyServicePrincipal(RemoveFirstPartyServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveFirstPartyServicePrincipal(request, callback, asyncState);
	}

	public Response EndRemoveFirstPartyServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndRemoveFirstPartyServicePrincipal(result);
	}

	public Response RemoveServicePrincipal(RemoveServicePrincipalRequest request)
	{
		return base.Channel.RemoveServicePrincipal(request);
	}

	public IAsyncResult BeginRemoveServicePrincipal(RemoveServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipal(request, callback, asyncState);
	}

	public Response EndRemoveServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipal(result);
	}

	public Response RemoveServicePrincipalByAppPrincipalId(RemoveServicePrincipalByAppPrincipalIdRequest request)
	{
		return base.Channel.RemoveServicePrincipalByAppPrincipalId(request);
	}

	public IAsyncResult BeginRemoveServicePrincipalByAppPrincipalId(RemoveServicePrincipalByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalByAppPrincipalId(request, callback, asyncState);
	}

	public Response EndRemoveServicePrincipalByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalByAppPrincipalId(result);
	}

	public Response RemoveServicePrincipalBySpn(RemoveServicePrincipalBySpnRequest request)
	{
		return base.Channel.RemoveServicePrincipalBySpn(request);
	}

	public IAsyncResult BeginRemoveServicePrincipalBySpn(RemoveServicePrincipalBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalBySpn(request, callback, asyncState);
	}

	public Response EndRemoveServicePrincipalBySpn(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalBySpn(result);
	}

	public GetServicePrincipalResponse GetServicePrincipal(GetServicePrincipalRequest request)
	{
		return base.Channel.GetServicePrincipal(request);
	}

	public IAsyncResult BeginGetServicePrincipal(GetServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetServicePrincipal(request, callback, asyncState);
	}

	public GetServicePrincipalResponse EndGetServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndGetServicePrincipal(result);
	}

	public GetServicePrincipalByAppPrincipalIdResponse GetServicePrincipalByAppPrincipalId(GetServicePrincipalByAppPrincipalIdRequest request)
	{
		return base.Channel.GetServicePrincipalByAppPrincipalId(request);
	}

	public IAsyncResult BeginGetServicePrincipalByAppPrincipalId(GetServicePrincipalByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetServicePrincipalByAppPrincipalId(request, callback, asyncState);
	}

	public GetServicePrincipalByAppPrincipalIdResponse EndGetServicePrincipalByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndGetServicePrincipalByAppPrincipalId(result);
	}

	public GetServicePrincipalBySpnResponse GetServicePrincipalBySpn(GetServicePrincipalBySpnRequest request)
	{
		return base.Channel.GetServicePrincipalBySpn(request);
	}

	public IAsyncResult BeginGetServicePrincipalBySpn(GetServicePrincipalBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetServicePrincipalBySpn(request, callback, asyncState);
	}

	public GetServicePrincipalBySpnResponse EndGetServicePrincipalBySpn(IAsyncResult result)
	{
		return base.Channel.EndGetServicePrincipalBySpn(result);
	}

	public Response RemoveServicePrincipalCredentials(RemoveServicePrincipalCredentialsRequest request)
	{
		return base.Channel.RemoveServicePrincipalCredentials(request);
	}

	public IAsyncResult BeginRemoveServicePrincipalCredentials(RemoveServicePrincipalCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalCredentials(request, callback, asyncState);
	}

	public Response EndRemoveServicePrincipalCredentials(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalCredentials(result);
	}

	public Response RemoveServicePrincipalCredentialsBySpn(RemoveServicePrincipalCredentialsBySpnRequest request)
	{
		return base.Channel.RemoveServicePrincipalCredentialsBySpn(request);
	}

	public IAsyncResult BeginRemoveServicePrincipalCredentialsBySpn(RemoveServicePrincipalCredentialsBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalCredentialsBySpn(request, callback, asyncState);
	}

	public Response EndRemoveServicePrincipalCredentialsBySpn(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalCredentialsBySpn(result);
	}

	public Response RemoveServicePrincipalCredentialsByAppPrincipalId(RemoveServicePrincipalCredentialsByAppPrincipalIdRequest request)
	{
		return base.Channel.RemoveServicePrincipalCredentialsByAppPrincipalId(request);
	}

	public IAsyncResult BeginRemoveServicePrincipalCredentialsByAppPrincipalId(RemoveServicePrincipalCredentialsByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalCredentialsByAppPrincipalId(request, callback, asyncState);
	}

	public Response EndRemoveServicePrincipalCredentialsByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalCredentialsByAppPrincipalId(result);
	}

	public Response SetServicePrincipal(SetServicePrincipalRequest request)
	{
		return base.Channel.SetServicePrincipal(request);
	}

	public IAsyncResult BeginSetServicePrincipal(SetServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetServicePrincipal(request, callback, asyncState);
	}

	public Response EndSetServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndSetServicePrincipal(result);
	}

	public ListServicePrincipalsResponse ListServicePrincipals(ListServicePrincipalsRequest request)
	{
		return base.Channel.ListServicePrincipals(request);
	}

	public IAsyncResult BeginListServicePrincipals(ListServicePrincipalsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipals(request, callback, asyncState);
	}

	public ListServicePrincipalsResponse EndListServicePrincipals(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipals(result);
	}

	public NavigateServicePrincipalResultsResponse NavigateServicePrincipalResults(NavigateServicePrincipalResultsRequest request)
	{
		return base.Channel.NavigateServicePrincipalResults(request);
	}

	public IAsyncResult BeginNavigateServicePrincipalResults(NavigateServicePrincipalResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateServicePrincipalResults(request, callback, asyncState);
	}

	public NavigateServicePrincipalResultsResponse EndNavigateServicePrincipalResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateServicePrincipalResults(result);
	}

	public ListServicePrincipalCredentialsResponse ListServicePrincipalCredentials(ListServicePrincipalCredentialsRequest request)
	{
		return base.Channel.ListServicePrincipalCredentials(request);
	}

	public IAsyncResult BeginListServicePrincipalCredentials(ListServicePrincipalCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipalCredentials(request, callback, asyncState);
	}

	public ListServicePrincipalCredentialsResponse EndListServicePrincipalCredentials(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipalCredentials(result);
	}

	public ListServicePrincipalCredentialsByAppPrincipalIdResponse ListServicePrincipalCredentialsByAppPrincipalId(ListServicePrincipalCredentialsByAppPrincipalIdRequest request)
	{
		return base.Channel.ListServicePrincipalCredentialsByAppPrincipalId(request);
	}

	public IAsyncResult BeginListServicePrincipalCredentialsByAppPrincipalId(ListServicePrincipalCredentialsByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipalCredentialsByAppPrincipalId(request, callback, asyncState);
	}

	public ListServicePrincipalCredentialsByAppPrincipalIdResponse EndListServicePrincipalCredentialsByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipalCredentialsByAppPrincipalId(result);
	}

	public ListServicePrincipalCredentialsBySpnResponse ListServicePrincipalCredentialsBySpn(ListServicePrincipalCredentialsBySpnRequest request)
	{
		return base.Channel.ListServicePrincipalCredentialsBySpn(request);
	}

	public IAsyncResult BeginListServicePrincipalCredentialsBySpn(ListServicePrincipalCredentialsBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipalCredentialsBySpn(request, callback, asyncState);
	}

	public ListServicePrincipalCredentialsBySpnResponse EndListServicePrincipalCredentialsBySpn(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipalCredentialsBySpn(result);
	}

	public CreateDelegationEntryResponse CreateDelegationEntry(CreateDelegationEntryRequest request)
	{
		return base.Channel.CreateDelegationEntry(request);
	}

	public IAsyncResult BeginCreateDelegationEntry(CreateDelegationEntryRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCreateDelegationEntry(request, callback, asyncState);
	}

	public CreateDelegationEntryResponse EndCreateDelegationEntry(IAsyncResult result)
	{
		return base.Channel.EndCreateDelegationEntry(result);
	}

	public Response DeleteDelegationEntry(DeleteDelegationEntryRequest request)
	{
		return base.Channel.DeleteDelegationEntry(request);
	}

	public IAsyncResult BeginDeleteDelegationEntry(DeleteDelegationEntryRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginDeleteDelegationEntry(request, callback, asyncState);
	}

	public Response EndDeleteDelegationEntry(IAsyncResult result)
	{
		return base.Channel.EndDeleteDelegationEntry(result);
	}

	public Response UpdateDelegationEntry(UpdateDelegationEntryRequest request)
	{
		return base.Channel.UpdateDelegationEntry(request);
	}

	public IAsyncResult BeginUpdateDelegationEntry(UpdateDelegationEntryRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateDelegationEntry(request, callback, asyncState);
	}

	public Response EndUpdateDelegationEntry(IAsyncResult result)
	{
		return base.Channel.EndUpdateDelegationEntry(result);
	}

	public AddOrUpdateKeyGroupResponse AddOrUpdateKeyGroup(AddOrUpdateKeyGroupRequest request)
	{
		return base.Channel.AddOrUpdateKeyGroup(request);
	}

	public IAsyncResult BeginAddOrUpdateKeyGroup(AddOrUpdateKeyGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddOrUpdateKeyGroup(request, callback, asyncState);
	}

	public AddOrUpdateKeyGroupResponse EndAddOrUpdateKeyGroup(IAsyncResult result)
	{
		return base.Channel.EndAddOrUpdateKeyGroup(result);
	}

	public Response RemoveKeyGroup(RemoveKeyGroupRequest request)
	{
		return base.Channel.RemoveKeyGroup(request);
	}

	public IAsyncResult BeginRemoveKeyGroup(RemoveKeyGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveKeyGroup(request, callback, asyncState);
	}

	public Response EndRemoveKeyGroup(IAsyncResult result)
	{
		return base.Channel.EndRemoveKeyGroup(result);
	}

	public GetKeyGroupResponse GetKeyGroup(GetKeyGroupRequest request)
	{
		return base.Channel.GetKeyGroup(request);
	}

	public IAsyncResult BeginGetKeyGroup(GetKeyGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetKeyGroup(request, callback, asyncState);
	}

	public GetKeyGroupResponse EndGetKeyGroup(IAsyncResult result)
	{
		return base.Channel.EndGetKeyGroup(result);
	}

	public Response RemoveKeys(RemoveKeysRequest request)
	{
		return base.Channel.RemoveKeys(request);
	}

	public IAsyncResult BeginRemoveKeys(RemoveKeysRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveKeys(request, callback, asyncState);
	}

	public Response EndRemoveKeys(IAsyncResult result)
	{
		return base.Channel.EndRemoveKeys(result);
	}

	public AddGroupResponse AddGroup(AddGroupRequest request)
	{
		return base.Channel.AddGroup(request);
	}

	public IAsyncResult BeginAddGroup(AddGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddGroup(request, callback, asyncState);
	}

	public AddGroupResponse EndAddGroup(IAsyncResult result)
	{
		return base.Channel.EndAddGroup(result);
	}

	public AddWellKnownGroupResponse AddWellKnownGroup(AddWellKnownGroupRequest request)
	{
		return base.Channel.AddWellKnownGroup(request);
	}

	public IAsyncResult BeginAddWellKnownGroup(AddWellKnownGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddWellKnownGroup(request, callback, asyncState);
	}

	public AddWellKnownGroupResponse EndAddWellKnownGroup(IAsyncResult result)
	{
		return base.Channel.EndAddWellKnownGroup(result);
	}

	public Response RemoveGroup(RemoveGroupRequest request)
	{
		return base.Channel.RemoveGroup(request);
	}

	public IAsyncResult BeginRemoveGroup(RemoveGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveGroup(request, callback, asyncState);
	}

	public Response EndRemoveGroup(IAsyncResult result)
	{
		return base.Channel.EndRemoveGroup(result);
	}

	public Response SetGroup(SetGroupRequest request)
	{
		return base.Channel.SetGroup(request);
	}

	public IAsyncResult BeginSetGroup(SetGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetGroup(request, callback, asyncState);
	}

	public Response EndSetGroup(IAsyncResult result)
	{
		return base.Channel.EndSetGroup(result);
	}

	public GetGroupResponse GetGroup(GetGroupRequest request)
	{
		return base.Channel.GetGroup(request);
	}

	public IAsyncResult BeginGetGroup(GetGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroup(request, callback, asyncState);
	}

	public GetGroupResponse EndGetGroup(IAsyncResult result)
	{
		return base.Channel.EndGetGroup(result);
	}

	public ListGroupsResponse ListGroups(ListGroupsRequest request)
	{
		return base.Channel.ListGroups(request);
	}

	public IAsyncResult BeginListGroups(ListGroupsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListGroups(request, callback, asyncState);
	}

	public ListGroupsResponse EndListGroups(IAsyncResult result)
	{
		return base.Channel.EndListGroups(result);
	}

	public NavigateGroupResultsResponse NavigateGroupResults(NavigateGroupResultsRequest request)
	{
		return base.Channel.NavigateGroupResults(request);
	}

	public IAsyncResult BeginNavigateGroupResults(NavigateGroupResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateGroupResults(request, callback, asyncState);
	}

	public NavigateGroupResultsResponse EndNavigateGroupResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateGroupResults(result);
	}

	public Response AddGroupMembers(AddGroupMembersRequest request)
	{
		return base.Channel.AddGroupMembers(request);
	}

	public IAsyncResult BeginAddGroupMembers(AddGroupMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddGroupMembers(request, callback, asyncState);
	}

	public Response EndAddGroupMembers(IAsyncResult result)
	{
		return base.Channel.EndAddGroupMembers(result);
	}

	public Response RemoveGroupMembers(RemoveGroupMembersRequest request)
	{
		return base.Channel.RemoveGroupMembers(request);
	}

	public IAsyncResult BeginRemoveGroupMembers(RemoveGroupMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveGroupMembers(request, callback, asyncState);
	}

	public Response EndRemoveGroupMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveGroupMembers(result);
	}

	public ListGroupMembersResponse ListGroupMembers(ListGroupMembersRequest request)
	{
		return base.Channel.ListGroupMembers(request);
	}

	public IAsyncResult BeginListGroupMembers(ListGroupMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListGroupMembers(request, callback, asyncState);
	}

	public ListGroupMembersResponse EndListGroupMembers(IAsyncResult result)
	{
		return base.Channel.EndListGroupMembers(result);
	}

	public NavigateGroupMemberResultsResponse NavigateGroupMemberResults(NavigateGroupMemberResultsRequest request)
	{
		return base.Channel.NavigateGroupMemberResults(request);
	}

	public IAsyncResult BeginNavigateGroupMemberResults(NavigateGroupMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateGroupMemberResults(request, callback, asyncState);
	}

	public NavigateGroupMemberResultsResponse EndNavigateGroupMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateGroupMemberResults(result);
	}

	public ListGroupReferencesResponse ListGroupReferences(ListGroupReferencesRequest request)
	{
		return base.Channel.ListGroupReferences(request);
	}

	public IAsyncResult BeginListGroupReferences(ListGroupReferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListGroupReferences(request, callback, asyncState);
	}

	public ListGroupReferencesResponse EndListGroupReferences(IAsyncResult result)
	{
		return base.Channel.EndListGroupReferences(result);
	}

	public NavigateGroupReferenceResultsResponse NavigateGroupReferenceResults(NavigateGroupReferenceResultsRequest request)
	{
		return base.Channel.NavigateGroupReferenceResults(request);
	}

	public IAsyncResult BeginNavigateGroupReferenceResults(NavigateGroupReferenceResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateGroupReferenceResults(request, callback, asyncState);
	}

	public NavigateGroupReferenceResultsResponse EndNavigateGroupReferenceResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateGroupReferenceResults(result);
	}

	public GetGroupErrorsResponse GetGroupErrors(GetGroupErrorsRequest request)
	{
		return base.Channel.GetGroupErrors(request);
	}

	public IAsyncResult BeginGetGroupErrors(GetGroupErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroupErrors(request, callback, asyncState);
	}

	public GetGroupErrorsResponse EndGetGroupErrors(IAsyncResult result)
	{
		return base.Channel.EndGetGroupErrors(result);
	}

	public Response RetryGroupProvisioning(RetryGroupProvisioningRequest request)
	{
		return base.Channel.RetryGroupProvisioning(request);
	}

	public IAsyncResult BeginRetryGroupProvisioning(RetryGroupProvisioningRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRetryGroupProvisioning(request, callback, asyncState);
	}

	public Response EndRetryGroupProvisioning(IAsyncResult result)
	{
		return base.Channel.EndRetryGroupProvisioning(result);
	}

	public GetGroupMembershipForPrincipalResponse GetGroupMembershipForPrincipal(GetGroupMembershipForPrincipalRequest request)
	{
		return base.Channel.GetGroupMembershipForPrincipal(request);
	}

	public IAsyncResult BeginGetGroupMembershipForPrincipal(GetGroupMembershipForPrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroupMembershipForPrincipal(request, callback, asyncState);
	}

	public GetGroupMembershipForPrincipalResponse EndGetGroupMembershipForPrincipal(IAsyncResult result)
	{
		return base.Channel.EndGetGroupMembershipForPrincipal(result);
	}

	public GetConfigurationSettingsResponse GetConfigurationSettings(GetConfigurationSettingsRequest request)
	{
		return base.Channel.GetConfigurationSettings(request);
	}

	public IAsyncResult BeginGetConfigurationSettings(GetConfigurationSettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetConfigurationSettings(request, callback, asyncState);
	}

	public GetConfigurationSettingsResponse EndGetConfigurationSettings(IAsyncResult result)
	{
		return base.Channel.EndGetConfigurationSettings(result);
	}

	public GetUsageLocationsResponse GetUsageLocations(GetUsageLocationsRequest request)
	{
		return base.Channel.GetUsageLocations(request);
	}

	public IAsyncResult BeginGetUsageLocations(GetUsageLocationsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUsageLocations(request, callback, asyncState);
	}

	public GetUsageLocationsResponse EndGetUsageLocations(IAsyncResult result)
	{
		return base.Channel.EndGetUsageLocations(result);
	}

	public ListPartitionIdsResponse ListPartitionIds(ListPartitionIdsRequest request)
	{
		return base.Channel.ListPartitionIds(request);
	}

	public IAsyncResult BeginListPartitionIds(ListPartitionIdsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListPartitionIds(request, callback, asyncState);
	}

	public ListPartitionIdsResponse EndListPartitionIds(IAsyncResult result)
	{
		return base.Channel.EndListPartitionIds(result);
	}

	public GetRoleResponse GetRole(GetRoleRequest request)
	{
		return base.Channel.GetRole(request);
	}

	public IAsyncResult BeginGetRole(GetRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRole(request, callback, asyncState);
	}

	public GetRoleResponse EndGetRole(IAsyncResult result)
	{
		return base.Channel.EndGetRole(result);
	}

	public GetRoleByNameResponse GetRoleByName(GetRoleByNameRequest request)
	{
		return base.Channel.GetRoleByName(request);
	}

	public IAsyncResult BeginGetRoleByName(GetRoleByNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRoleByName(request, callback, asyncState);
	}

	public GetRoleByNameResponse EndGetRoleByName(IAsyncResult result)
	{
		return base.Channel.EndGetRoleByName(result);
	}

	public ListRolesResponse ListRoles(Request request)
	{
		return base.Channel.ListRoles(request);
	}

	public IAsyncResult BeginListRoles(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRoles(request, callback, asyncState);
	}

	public ListRolesResponse EndListRoles(IAsyncResult result)
	{
		return base.Channel.EndListRoles(result);
	}

	public ListRolesForUserResponse ListRolesForUser(ListRolesForUserRequest request)
	{
		return base.Channel.ListRolesForUser(request);
	}

	public IAsyncResult BeginListRolesForUser(ListRolesForUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRolesForUser(request, callback, asyncState);
	}

	public ListRolesForUserResponse EndListRolesForUser(IAsyncResult result)
	{
		return base.Channel.EndListRolesForUser(result);
	}

	public ListRolesForUserByUpnResponse ListRolesForUserByUpn(ListRolesForUserByUpnRequest request)
	{
		return base.Channel.ListRolesForUserByUpn(request);
	}

	public IAsyncResult BeginListRolesForUserByUpn(ListRolesForUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRolesForUserByUpn(request, callback, asyncState);
	}

	public ListRolesForUserByUpnResponse EndListRolesForUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndListRolesForUserByUpn(result);
	}

	public ListRolesForCurrentUserResponse ListRolesForCurrentUser(Request request)
	{
		return base.Channel.ListRolesForCurrentUser(request);
	}

	public IAsyncResult BeginListRolesForCurrentUser(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRolesForCurrentUser(request, callback, asyncState);
	}

	public ListRolesForCurrentUserResponse EndListRolesForCurrentUser(IAsyncResult result)
	{
		return base.Channel.EndListRolesForCurrentUser(result);
	}

	public ListTasksForCurrentUserResponse ListTasksForCurrentUser(Request request)
	{
		return base.Channel.ListTasksForCurrentUser(request);
	}

	public IAsyncResult BeginListTasksForCurrentUser(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListTasksForCurrentUser(request, callback, asyncState);
	}

	public ListTasksForCurrentUserResponse EndListTasksForCurrentUser(IAsyncResult result)
	{
		return base.Channel.EndListTasksForCurrentUser(result);
	}

	public ListTasksForCurrentUser2Response ListTasksForCurrentUser2(Request request)
	{
		return base.Channel.ListTasksForCurrentUser2(request);
	}

	public IAsyncResult BeginListTasksForCurrentUser2(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListTasksForCurrentUser2(request, callback, asyncState);
	}

	public ListTasksForCurrentUser2Response EndListTasksForCurrentUser2(IAsyncResult result)
	{
		return base.Channel.EndListTasksForCurrentUser2(result);
	}

	public CheckAccessResponse CheckAccess(CheckAccessRequest request)
	{
		return base.Channel.CheckAccess(request);
	}

	public IAsyncResult BeginCheckAccess(CheckAccessRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCheckAccess(request, callback, asyncState);
	}

	public CheckAccessResponse EndCheckAccess(IAsyncResult result)
	{
		return base.Channel.EndCheckAccess(result);
	}

	public Response AddRoleMembers(AddRoleMembersRequest request)
	{
		return base.Channel.AddRoleMembers(request);
	}

	public IAsyncResult BeginAddRoleMembers(AddRoleMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddRoleMembers(request, callback, asyncState);
	}

	public Response EndAddRoleMembers(IAsyncResult result)
	{
		return base.Channel.EndAddRoleMembers(result);
	}

	public Response AddRoleMembersByRoleName(AddRoleMembersByRoleNameRequest request)
	{
		return base.Channel.AddRoleMembersByRoleName(request);
	}

	public IAsyncResult BeginAddRoleMembersByRoleName(AddRoleMembersByRoleNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddRoleMembersByRoleName(request, callback, asyncState);
	}

	public Response EndAddRoleMembersByRoleName(IAsyncResult result)
	{
		return base.Channel.EndAddRoleMembersByRoleName(result);
	}

	public Response RemoveRoleMembers(RemoveRoleMembersRequest request)
	{
		return base.Channel.RemoveRoleMembers(request);
	}

	public IAsyncResult BeginRemoveRoleMembers(RemoveRoleMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveRoleMembers(request, callback, asyncState);
	}

	public Response EndRemoveRoleMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveRoleMembers(result);
	}

	public Response RemoveRoleMembersByRoleName(RemoveRoleMembersByRoleNameRequest request)
	{
		return base.Channel.RemoveRoleMembersByRoleName(request);
	}

	public IAsyncResult BeginRemoveRoleMembersByRoleName(RemoveRoleMembersByRoleNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveRoleMembersByRoleName(request, callback, asyncState);
	}

	public Response EndRemoveRoleMembersByRoleName(IAsyncResult result)
	{
		return base.Channel.EndRemoveRoleMembersByRoleName(result);
	}

	public ListRoleMembersResponse ListRoleMembers(ListRoleMembersRequest request)
	{
		return base.Channel.ListRoleMembers(request);
	}

	public IAsyncResult BeginListRoleMembers(ListRoleMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRoleMembers(request, callback, asyncState);
	}

	public ListRoleMembersResponse EndListRoleMembers(IAsyncResult result)
	{
		return base.Channel.EndListRoleMembers(result);
	}

	public NavigateRoleMemberResultsResponse NavigateRoleMemberResults(NavigateRoleMemberResultsRequest request)
	{
		return base.Channel.NavigateRoleMemberResults(request);
	}

	public IAsyncResult BeginNavigateRoleMemberResults(NavigateRoleMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateRoleMemberResults(request, callback, asyncState);
	}

	public NavigateRoleMemberResultsResponse EndNavigateRoleMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateRoleMemberResults(result);
	}

	public Response AddForeignGroupToRole(AddForeignGroupToRoleRequest request)
	{
		return base.Channel.AddForeignGroupToRole(request);
	}

	public IAsyncResult BeginAddForeignGroupToRole(AddForeignGroupToRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddForeignGroupToRole(request, callback, asyncState);
	}

	public Response EndAddForeignGroupToRole(IAsyncResult result)
	{
		return base.Channel.EndAddForeignGroupToRole(result);
	}

	public Response RemoveForeignGroupFromRole(RemoveForeignGroupFromRoleRequest request)
	{
		return base.Channel.RemoveForeignGroupFromRole(request);
	}

	public IAsyncResult BeginRemoveForeignGroupFromRole(RemoveForeignGroupFromRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveForeignGroupFromRole(request, callback, asyncState);
	}

	public Response EndRemoveForeignGroupFromRole(IAsyncResult result)
	{
		return base.Channel.EndRemoveForeignGroupFromRole(result);
	}

	public Response AddRoleScopedMembers(AddRoleScopedMembersRequest request)
	{
		return base.Channel.AddRoleScopedMembers(request);
	}

	public IAsyncResult BeginAddRoleScopedMembers(AddRoleScopedMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddRoleScopedMembers(request, callback, asyncState);
	}

	public Response EndAddRoleScopedMembers(IAsyncResult result)
	{
		return base.Channel.EndAddRoleScopedMembers(result);
	}

	public Response RemoveRoleScopedMembers(RemoveRoleScopedMembersRequest request)
	{
		return base.Channel.RemoveRoleScopedMembers(request);
	}

	public IAsyncResult BeginRemoveRoleScopedMembers(RemoveRoleScopedMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveRoleScopedMembers(request, callback, asyncState);
	}

	public Response EndRemoveRoleScopedMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveRoleScopedMembers(result);
	}

	public ListRoleScopedMembersResponse ListRoleScopedMembers(ListRoleScopedMembersRequest request)
	{
		return base.Channel.ListRoleScopedMembers(request);
	}

	public IAsyncResult BeginListRoleScopedMembers(ListRoleScopedMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRoleScopedMembers(request, callback, asyncState);
	}

	public ListRoleScopedMembersResponse EndListRoleScopedMembers(IAsyncResult result)
	{
		return base.Channel.EndListRoleScopedMembers(result);
	}

	public NavigateRoleScopedMemberResultsResponse NavigateRoleScopedMemberResults(NavigateRoleScopedMemberResultsRequest request)
	{
		return base.Channel.NavigateRoleScopedMemberResults(request);
	}

	public IAsyncResult BeginNavigateRoleScopedMemberResults(NavigateRoleScopedMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateRoleScopedMemberResults(request, callback, asyncState);
	}

	public NavigateRoleScopedMemberResultsResponse EndNavigateRoleScopedMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateRoleScopedMemberResults(result);
	}

	public AddUserResponse AddUser(AddUserRequest request)
	{
		return base.Channel.AddUser(request);
	}

	public IAsyncResult BeginAddUser(AddUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUser(request, callback, asyncState);
	}

	public AddUserResponse EndAddUser(IAsyncResult result)
	{
		return base.Channel.EndAddUser(result);
	}

	public AddUser2Response AddUser2(AddUser2Request request)
	{
		return base.Channel.AddUser2(request);
	}

	public IAsyncResult BeginAddUser2(AddUser2Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUser2(request, callback, asyncState);
	}

	public AddUser2Response EndAddUser2(IAsyncResult result)
	{
		return base.Channel.EndAddUser2(result);
	}

	public Response RemoveUser(RemoveUserRequest request)
	{
		return base.Channel.RemoveUser(request);
	}

	public IAsyncResult BeginRemoveUser(RemoveUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUser(request, callback, asyncState);
	}

	public Response EndRemoveUser(IAsyncResult result)
	{
		return base.Channel.EndRemoveUser(result);
	}

	public Response RemoveUserByUpn(RemoveUserByUpnRequest request)
	{
		return base.Channel.RemoveUserByUpn(request);
	}

	public IAsyncResult BeginRemoveUserByUpn(RemoveUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUserByUpn(request, callback, asyncState);
	}

	public Response EndRemoveUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndRemoveUserByUpn(result);
	}

	public Response SetUser(SetUserRequest request)
	{
		return base.Channel.SetUser(request);
	}

	public IAsyncResult BeginSetUser(SetUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUser(request, callback, asyncState);
	}

	public Response EndSetUser(IAsyncResult result)
	{
		return base.Channel.EndSetUser(result);
	}

	public ChangeUserPrincipalNameResponse ChangeUserPrincipalName(ChangeUserPrincipalNameRequest request)
	{
		return base.Channel.ChangeUserPrincipalName(request);
	}

	public IAsyncResult BeginChangeUserPrincipalName(ChangeUserPrincipalNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginChangeUserPrincipalName(request, callback, asyncState);
	}

	public ChangeUserPrincipalNameResponse EndChangeUserPrincipalName(IAsyncResult result)
	{
		return base.Channel.EndChangeUserPrincipalName(result);
	}

	public ChangeUserPrincipalNameByUpnResponse ChangeUserPrincipalNameByUpn(ChangeUserPrincipalNameByUpnRequest request)
	{
		return base.Channel.ChangeUserPrincipalNameByUpn(request);
	}

	public IAsyncResult BeginChangeUserPrincipalNameByUpn(ChangeUserPrincipalNameByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginChangeUserPrincipalNameByUpn(request, callback, asyncState);
	}

	public ChangeUserPrincipalNameByUpnResponse EndChangeUserPrincipalNameByUpn(IAsyncResult result)
	{
		return base.Channel.EndChangeUserPrincipalNameByUpn(result);
	}

	public Response ChangeUserPassword(ChangeUserPasswordRequest request)
	{
		return base.Channel.ChangeUserPassword(request);
	}

	public IAsyncResult BeginChangeUserPassword(ChangeUserPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginChangeUserPassword(request, callback, asyncState);
	}

	public Response EndChangeUserPassword(IAsyncResult result)
	{
		return base.Channel.EndChangeUserPassword(result);
	}

	public ResetUserPasswordResponse ResetUserPassword(ResetUserPasswordRequest request)
	{
		return base.Channel.ResetUserPassword(request);
	}

	public IAsyncResult BeginResetUserPassword(ResetUserPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginResetUserPassword(request, callback, asyncState);
	}

	public ResetUserPasswordResponse EndResetUserPassword(IAsyncResult result)
	{
		return base.Channel.EndResetUserPassword(result);
	}

	public ResetUserPasswordByUpnResponse ResetUserPasswordByUpn(ResetUserPasswordByUpnRequest request)
	{
		return base.Channel.ResetUserPasswordByUpn(request);
	}

	public IAsyncResult BeginResetUserPasswordByUpn(ResetUserPasswordByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginResetUserPasswordByUpn(request, callback, asyncState);
	}

	public ResetUserPasswordByUpnResponse EndResetUserPasswordByUpn(IAsyncResult result)
	{
		return base.Channel.EndResetUserPasswordByUpn(result);
	}

	public GetUserResponse GetUser(GetUserRequest request)
	{
		return base.Channel.GetUser(request);
	}

	public IAsyncResult BeginGetUser(GetUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUser(request, callback, asyncState);
	}

	public GetUserResponse EndGetUser(IAsyncResult result)
	{
		return base.Channel.EndGetUser(result);
	}

	public GetUserByUpnResponse GetUserByUpn(GetUserByUpnRequest request)
	{
		return base.Channel.GetUserByUpn(request);
	}

	public IAsyncResult BeginGetUserByUpn(GetUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserByUpn(request, callback, asyncState);
	}

	public GetUserByUpnResponse EndGetUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndGetUserByUpn(result);
	}

	public GetUserByUpnForStrongAuthenticationResponse GetUserByUpnForStrongAuthentication(GetUserByUpnForStrongAuthenticationRequest request)
	{
		return base.Channel.GetUserByUpnForStrongAuthentication(request);
	}

	public IAsyncResult BeginGetUserByUpnForStrongAuthentication(GetUserByUpnForStrongAuthenticationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserByUpnForStrongAuthentication(request, callback, asyncState);
	}

	public GetUserByUpnForStrongAuthenticationResponse EndGetUserByUpnForStrongAuthentication(IAsyncResult result)
	{
		return base.Channel.EndGetUserByUpnForStrongAuthentication(result);
	}

	public ActivateUserResponse ActivateUser(ActivateUserRequest request)
	{
		return base.Channel.ActivateUser(request);
	}

	public IAsyncResult BeginActivateUser(ActivateUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginActivateUser(request, callback, asyncState);
	}

	public ActivateUserResponse EndActivateUser(IAsyncResult result)
	{
		return base.Channel.EndActivateUser(result);
	}

	public GetUserByLiveIdResponse GetUserByLiveId(GetUserByLiveIdRequest request)
	{
		return base.Channel.GetUserByLiveId(request);
	}

	public IAsyncResult BeginGetUserByLiveId(GetUserByLiveIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserByLiveId(request, callback, asyncState);
	}

	public GetUserByLiveIdResponse EndGetUserByLiveId(IAsyncResult result)
	{
		return base.Channel.EndGetUserByLiveId(result);
	}

	public ListUsersResponse ListUsers(ListUsersRequest request)
	{
		return base.Channel.ListUsers(request);
	}

	public IAsyncResult BeginListUsers(ListUsersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUsers(request, callback, asyncState);
	}

	public ListUsersResponse EndListUsers(IAsyncResult result)
	{
		return base.Channel.EndListUsers(result);
	}

	public ListUsersByStrongAuthenticationResponse ListUsersByStrongAuthentication(ListUsersByStrongAuthenticationRequest request)
	{
		return base.Channel.ListUsersByStrongAuthentication(request);
	}

	public IAsyncResult BeginListUsersByStrongAuthentication(ListUsersByStrongAuthenticationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUsersByStrongAuthentication(request, callback, asyncState);
	}

	public ListUsersByStrongAuthenticationResponse EndListUsersByStrongAuthentication(IAsyncResult result)
	{
		return base.Channel.EndListUsersByStrongAuthentication(result);
	}

	public ListUserReferencesResponse ListUserReferences(ListUserReferencesRequest request)
	{
		return base.Channel.ListUserReferences(request);
	}

	public IAsyncResult BeginListUserReferences(ListUserReferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUserReferences(request, callback, asyncState);
	}

	public ListUserReferencesResponse EndListUserReferences(IAsyncResult result)
	{
		return base.Channel.EndListUserReferences(result);
	}

	public NavigateUserReferenceResultsResponse NavigateUserReferenceResults(NavigateUserReferenceResultsRequest request)
	{
		return base.Channel.NavigateUserReferenceResults(request);
	}

	public IAsyncResult BeginNavigateUserReferenceResults(NavigateUserReferenceResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateUserReferenceResults(request, callback, asyncState);
	}

	public NavigateUserReferenceResultsResponse EndNavigateUserReferenceResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateUserReferenceResults(result);
	}

	public NavigateUserResultsResponse NavigateUserResults(NavigateUserResultsRequest request)
	{
		return base.Channel.NavigateUserResults(request);
	}

	public IAsyncResult BeginNavigateUserResults(NavigateUserResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateUserResults(request, callback, asyncState);
	}

	public NavigateUserResultsResponse EndNavigateUserResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateUserResults(result);
	}

	public CheckLicensesResponse CheckLicenses(CheckLicensesRequest request)
	{
		return base.Channel.CheckLicenses(request);
	}

	public IAsyncResult BeginCheckLicenses(CheckLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCheckLicenses(request, callback, asyncState);
	}

	public CheckLicensesResponse EndCheckLicenses(IAsyncResult result)
	{
		return base.Channel.EndCheckLicenses(result);
	}

	public Response SetUserLicenses(SetUserLicensesRequest request)
	{
		return base.Channel.SetUserLicenses(request);
	}

	public IAsyncResult BeginSetUserLicenses(SetUserLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserLicenses(request, callback, asyncState);
	}

	public Response EndSetUserLicenses(IAsyncResult result)
	{
		return base.Channel.EndSetUserLicenses(result);
	}

	public Response SetUserLicensesByUpn(SetUserLicensesByUpnRequest request)
	{
		return base.Channel.SetUserLicensesByUpn(request);
	}

	public IAsyncResult BeginSetUserLicensesByUpn(SetUserLicensesByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserLicensesByUpn(request, callback, asyncState);
	}

	public Response EndSetUserLicensesByUpn(IAsyncResult result)
	{
		return base.Channel.EndSetUserLicensesByUpn(result);
	}

	public GetUserLicensesResponse GetUserLicenses(GetUserLicensesRequest request)
	{
		return base.Channel.GetUserLicenses(request);
	}

	public IAsyncResult BeginGetUserLicenses(GetUserLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserLicenses(request, callback, asyncState);
	}

	public GetUserLicensesResponse EndGetUserLicenses(IAsyncResult result)
	{
		return base.Channel.EndGetUserLicenses(result);
	}

	public GetUserLicensesByUpnResponse GetUserLicensesByUpn(GetUserLicensesByUpnRequest request)
	{
		return base.Channel.GetUserLicensesByUpn(request);
	}

	public IAsyncResult BeginGetUserLicensesByUpn(GetUserLicensesByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserLicensesByUpn(request, callback, asyncState);
	}

	public GetUserLicensesByUpnResponse EndGetUserLicensesByUpn(IAsyncResult result)
	{
		return base.Channel.EndGetUserLicensesByUpn(result);
	}

	public GetUserErrorsResponse GetUserErrors(GetUserErrorsRequest request)
	{
		return base.Channel.GetUserErrors(request);
	}

	public IAsyncResult BeginGetUserErrors(GetUserErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserErrors(request, callback, asyncState);
	}

	public GetUserErrorsResponse EndGetUserErrors(IAsyncResult result)
	{
		return base.Channel.EndGetUserErrors(result);
	}

	public Response RetryUserProvisioning(RetryUserProvisioningRequest request)
	{
		return base.Channel.RetryUserProvisioning(request);
	}

	public IAsyncResult BeginRetryUserProvisioning(RetryUserProvisioningRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRetryUserProvisioning(request, callback, asyncState);
	}

	public Response EndRetryUserProvisioning(IAsyncResult result)
	{
		return base.Channel.EndRetryUserProvisioning(result);
	}

	public ConvertFederatedUserToManagedResponse ConvertFederatedUserToManaged(ConvertFederatedUserToManagedRequest request)
	{
		return base.Channel.ConvertFederatedUserToManaged(request);
	}

	public IAsyncResult BeginConvertFederatedUserToManaged(ConvertFederatedUserToManagedRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginConvertFederatedUserToManaged(request, callback, asyncState);
	}

	public ConvertFederatedUserToManagedResponse EndConvertFederatedUserToManaged(IAsyncResult result)
	{
		return base.Channel.EndConvertFederatedUserToManaged(result);
	}

	public Response SetUserPreferences(SetUserPreferencesRequest request)
	{
		return base.Channel.SetUserPreferences(request);
	}

	public IAsyncResult BeginSetUserPreferences(SetUserPreferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserPreferences(request, callback, asyncState);
	}

	public Response EndSetUserPreferences(IAsyncResult result)
	{
		return base.Channel.EndSetUserPreferences(result);
	}

	public Response SetUserPhoto(SetUserPhotoRequest request)
	{
		return base.Channel.SetUserPhoto(request);
	}

	public IAsyncResult BeginSetUserPhoto(SetUserPhotoRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserPhoto(request, callback, asyncState);
	}

	public Response EndSetUserPhoto(IAsyncResult result)
	{
		return base.Channel.EndSetUserPhoto(result);
	}

	public GetUserPhotoResponse GetUserPhoto(GetUserPhotoRequest request)
	{
		return base.Channel.GetUserPhoto(request);
	}

	public IAsyncResult BeginGetUserPhoto(GetUserPhotoRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserPhoto(request, callback, asyncState);
	}

	public GetUserPhotoResponse EndGetUserPhoto(IAsyncResult result)
	{
		return base.Channel.EndGetUserPhoto(result);
	}

	public Response SetUserLicenseProperties(SetUserLicensePropertiesRequest request)
	{
		return base.Channel.SetUserLicenseProperties(request);
	}

	public IAsyncResult BeginSetUserLicenseProperties(SetUserLicensePropertiesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserLicenseProperties(request, callback, asyncState);
	}

	public Response EndSetUserLicenseProperties(IAsyncResult result)
	{
		return base.Channel.EndSetUserLicenseProperties(result);
	}

	public GetClientConfigurationParametersResponse GetClientConfigurationParameters(Request request)
	{
		return base.Channel.GetClientConfigurationParameters(request);
	}

	public IAsyncResult BeginGetClientConfigurationParameters(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetClientConfigurationParameters(request, callback, asyncState);
	}

	public GetClientConfigurationParametersResponse EndGetClientConfigurationParameters(IAsyncResult result)
	{
		return base.Channel.EndGetClientConfigurationParameters(result);
	}

	public RestoreUserResponse RestoreUser(RestoreUserRequest request)
	{
		return base.Channel.RestoreUser(request);
	}

	public IAsyncResult BeginRestoreUser(RestoreUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRestoreUser(request, callback, asyncState);
	}

	public RestoreUserResponse EndRestoreUser(IAsyncResult result)
	{
		return base.Channel.EndRestoreUser(result);
	}

	public RestoreUserByUpnResponse RestoreUserByUpn(RestoreUserByUpnRequest request)
	{
		return base.Channel.RestoreUserByUpn(request);
	}

	public IAsyncResult BeginRestoreUserByUpn(RestoreUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRestoreUserByUpn(request, callback, asyncState);
	}

	public RestoreUserByUpnResponse EndRestoreUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndRestoreUserByUpn(result);
	}

	public LookupObjectIdByPrincipalNameResponse LookupObjectIdByPrincipalName(LookupObjectIdByPrincipalNameRequest request)
	{
		return base.Channel.LookupObjectIdByPrincipalName(request);
	}

	public IAsyncResult BeginLookupObjectIdByPrincipalName(LookupObjectIdByPrincipalNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLookupObjectIdByPrincipalName(request, callback, asyncState);
	}

	public LookupObjectIdByPrincipalNameResponse EndLookupObjectIdByPrincipalName(IAsyncResult result)
	{
		return base.Channel.EndLookupObjectIdByPrincipalName(result);
	}

	public LookupObjectIdByEmailAddressResponse LookupObjectIdByEmailAddress(LookupObjectIdByEmailAddressRequest request)
	{
		return base.Channel.LookupObjectIdByEmailAddress(request);
	}

	public IAsyncResult BeginLookupObjectIdByEmailAddress(LookupObjectIdByEmailAddressRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLookupObjectIdByEmailAddress(request, callback, asyncState);
	}

	public LookupObjectIdByEmailAddressResponse EndLookupObjectIdByEmailAddress(IAsyncResult result)
	{
		return base.Channel.EndLookupObjectIdByEmailAddress(result);
	}

	public LookupObjectNameByIdResponse LookupObjectNameById(LookupObjectNameByIdRequest request)
	{
		return base.Channel.LookupObjectNameById(request);
	}

	public IAsyncResult BeginLookupObjectNameById(LookupObjectNameByIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLookupObjectNameById(request, callback, asyncState);
	}

	public LookupObjectNameByIdResponse EndLookupObjectNameById(IAsyncResult result)
	{
		return base.Channel.EndLookupObjectNameById(result);
	}

	public Response SetRightsManagementUserKey(SetRightsManagementUserKeyRequest request)
	{
		return base.Channel.SetRightsManagementUserKey(request);
	}

	public IAsyncResult BeginSetRightsManagementUserKey(SetRightsManagementUserKeyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetRightsManagementUserKey(request, callback, asyncState);
	}

	public Response EndSetRightsManagementUserKey(IAsyncResult result)
	{
		return base.Channel.EndSetRightsManagementUserKey(result);
	}

	public GetRightsManagementUserKeyResponse GetRightsManagementUserKey(GetRightsManagementUserKeyRequest request)
	{
		return base.Channel.GetRightsManagementUserKey(request);
	}

	public IAsyncResult BeginGetRightsManagementUserKey(GetRightsManagementUserKeyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRightsManagementUserKey(request, callback, asyncState);
	}

	public GetRightsManagementUserKeyResponse EndGetRightsManagementUserKey(IAsyncResult result)
	{
		return base.Channel.EndGetRightsManagementUserKey(result);
	}

	public GetGroupMembershipForUserByNetIdResponse GetGroupMembershipForUserByNetId(GetGroupMembershipForUserByNetIdRequest request)
	{
		return base.Channel.GetGroupMembershipForUserByNetId(request);
	}

	public IAsyncResult BeginGetGroupMembershipForUserByNetId(GetGroupMembershipForUserByNetIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroupMembershipForUserByNetId(request, callback, asyncState);
	}

	public GetGroupMembershipForUserByNetIdResponse EndGetGroupMembershipForUserByNetId(IAsyncResult result)
	{
		return base.Channel.EndGetGroupMembershipForUserByNetId(result);
	}

	public GetWellKnownGroupMembershipForUserByUpnResponse GetWellKnownGroupMembershipForUserByUpn(GetWellKnownGroupMembershipForUserByUpnRequest request)
	{
		return base.Channel.GetWellKnownGroupMembershipForUserByUpn(request);
	}

	public IAsyncResult BeginGetWellKnownGroupMembershipForUserByUpn(GetWellKnownGroupMembershipForUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetWellKnownGroupMembershipForUserByUpn(request, callback, asyncState);
	}

	public GetWellKnownGroupMembershipForUserByUpnResponse EndGetWellKnownGroupMembershipForUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndGetWellKnownGroupMembershipForUserByUpn(result);
	}

	public GetMembershipForUserByNetIdResponse GetMembershipForUserByNetId(GetMembershipForUserByNetIdRequest request)
	{
		return base.Channel.GetMembershipForUserByNetId(request);
	}

	public IAsyncResult BeginGetMembershipForUserByNetId(GetMembershipForUserByNetIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetMembershipForUserByNetId(request, callback, asyncState);
	}

	public GetMembershipForUserByNetIdResponse EndGetMembershipForUserByNetId(IAsyncResult result)
	{
		return base.Channel.EndGetMembershipForUserByNetId(result);
	}

	public Response ResetStrongAuthenticationMethodByUpn(ResetStrongAuthenticationMethodByUpnRequest request)
	{
		return base.Channel.ResetStrongAuthenticationMethodByUpn(request);
	}

	public IAsyncResult BeginResetStrongAuthenticationMethodByUpn(ResetStrongAuthenticationMethodByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginResetStrongAuthenticationMethodByUpn(request, callback, asyncState);
	}

	public Response EndResetStrongAuthenticationMethodByUpn(IAsyncResult result)
	{
		return base.Channel.EndResetStrongAuthenticationMethodByUpn(result);
	}

	public CreateApplicationPasswordResponse CreateApplicationPassword(CreateApplicationPasswordRequest request)
	{
		return base.Channel.CreateApplicationPassword(request);
	}

	public IAsyncResult BeginCreateApplicationPassword(CreateApplicationPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCreateApplicationPassword(request, callback, asyncState);
	}

	public CreateApplicationPasswordResponse EndCreateApplicationPassword(IAsyncResult result)
	{
		return base.Channel.EndCreateApplicationPassword(result);
	}

	public TestConnectionResponse TestConnection(Request request)
	{
		return base.Channel.TestConnection(request);
	}

	public IAsyncResult BeginTestConnection(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginTestConnection(request, callback, asyncState);
	}

	public TestConnectionResponse EndTestConnection(IAsyncResult result)
	{
		return base.Channel.EndTestConnection(result);
	}

	public GetHeaderInfoResponse GetHeaderInfo(Request request)
	{
		return base.Channel.GetHeaderInfo(request);
	}

	public IAsyncResult BeginGetHeaderInfo(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetHeaderInfo(request, callback, asyncState);
	}

	public GetHeaderInfoResponse EndGetHeaderInfo(IAsyncResult result)
	{
		return base.Channel.EndGetHeaderInfo(result);
	}

	public LoginUserResponse LoginUser(LoginUserRequest request)
	{
		return base.Channel.LoginUser(request);
	}

	public IAsyncResult BeginLoginUser(LoginUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLoginUser(request, callback, asyncState);
	}

	public LoginUserResponse EndLoginUser(IAsyncResult result)
	{
		return base.Channel.EndLoginUser(result);
	}

	public Response FirstLoginCreateContext(Request request)
	{
		return base.Channel.FirstLoginCreateContext(request);
	}

	public IAsyncResult BeginFirstLoginCreateContext(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginFirstLoginCreateContext(request, callback, asyncState);
	}

	public Response EndFirstLoginCreateContext(IAsyncResult result)
	{
		return base.Channel.EndFirstLoginCreateContext(result);
	}

	public CheckAccessForTenantResponse CheckAccessForTenant(CheckAccessForTenantRequest request)
	{
		return base.Channel.CheckAccessForTenant(request);
	}

	public IAsyncResult BeginCheckAccessForTenant(CheckAccessForTenantRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCheckAccessForTenant(request, callback, asyncState);
	}

	public CheckAccessForTenantResponse EndCheckAccessForTenant(IAsyncResult result)
	{
		return base.Channel.EndCheckAccessForTenant(result);
	}

	public AddUserResponse AddUserWithRole(AddUserWithRoleRequest request)
	{
		return base.Channel.AddUserWithRole(request);
	}

	public IAsyncResult BeginAddUserWithRole(AddUserWithRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUserWithRole(request, callback, asyncState);
	}

	public AddUserResponse EndAddUserWithRole(IAsyncResult result)
	{
		return base.Channel.EndAddUserWithRole(result);
	}

	public GetPartnerInformationResponse GetPartnerInformation(Request request)
	{
		return base.Channel.GetPartnerInformation(request);
	}

	public IAsyncResult BeginGetPartnerInformation(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetPartnerInformation(request, callback, asyncState);
	}

	public GetPartnerInformationResponse EndGetPartnerInformation(IAsyncResult result)
	{
		return base.Channel.EndGetPartnerInformation(result);
	}

	public AddAdministrativeUnitResponse AddAdministrativeUnit(AddAdministrativeUnitRequest request)
	{
		return base.Channel.AddAdministrativeUnit(request);
	}

	public IAsyncResult BeginAddAdministrativeUnit(AddAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddAdministrativeUnit(request, callback, asyncState);
	}

	public AddAdministrativeUnitResponse EndAddAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndAddAdministrativeUnit(result);
	}

	public GetAdministrativeUnitResponse GetAdministrativeUnit(GetAdministrativeUnitRequest request)
	{
		return base.Channel.GetAdministrativeUnit(request);
	}

	public IAsyncResult BeginGetAdministrativeUnit(GetAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetAdministrativeUnit(request, callback, asyncState);
	}

	public GetAdministrativeUnitResponse EndGetAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndGetAdministrativeUnit(result);
	}

	public Response SetAdministrativeUnit(SetAdministrativeUnitRequest request)
	{
		return base.Channel.SetAdministrativeUnit(request);
	}

	public IAsyncResult BeginSetAdministrativeUnit(SetAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetAdministrativeUnit(request, callback, asyncState);
	}

	public Response EndSetAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndSetAdministrativeUnit(result);
	}

	public Response RemoveAdministrativeUnit(RemoveAdministrativeUnitRequest request)
	{
		return base.Channel.RemoveAdministrativeUnit(request);
	}

	public IAsyncResult BeginRemoveAdministrativeUnit(RemoveAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveAdministrativeUnit(request, callback, asyncState);
	}

	public Response EndRemoveAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndRemoveAdministrativeUnit(result);
	}

	public ListAdministrativeUnitsResponse ListAdministrativeUnits(ListAdministrativeUnitsRequest request)
	{
		return base.Channel.ListAdministrativeUnits(request);
	}

	public IAsyncResult BeginListAdministrativeUnits(ListAdministrativeUnitsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListAdministrativeUnits(request, callback, asyncState);
	}

	public ListAdministrativeUnitsResponse EndListAdministrativeUnits(IAsyncResult result)
	{
		return base.Channel.EndListAdministrativeUnits(result);
	}

	public NavigateAdministrativeUnitResultsResponse NavigateAdministrativeUnitResults(NavigateAdministrativeUnitResultsRequest request)
	{
		return base.Channel.NavigateAdministrativeUnitResults(request);
	}

	public IAsyncResult BeginNavigateAdministrativeUnitResults(NavigateAdministrativeUnitResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateAdministrativeUnitResults(request, callback, asyncState);
	}

	public NavigateAdministrativeUnitResultsResponse EndNavigateAdministrativeUnitResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateAdministrativeUnitResults(result);
	}

	public Response AddAdministrativeUnitMembers(AddAdministrativeUnitMembersRequest request)
	{
		return base.Channel.AddAdministrativeUnitMembers(request);
	}

	public IAsyncResult BeginAddAdministrativeUnitMembers(AddAdministrativeUnitMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddAdministrativeUnitMembers(request, callback, asyncState);
	}

	public Response EndAddAdministrativeUnitMembers(IAsyncResult result)
	{
		return base.Channel.EndAddAdministrativeUnitMembers(result);
	}

	public Response RemoveAdministrativeUnitMembers(RemoveAdministrativeUnitMembersRequest request)
	{
		return base.Channel.RemoveAdministrativeUnitMembers(request);
	}

	public IAsyncResult BeginRemoveAdministrativeUnitMembers(RemoveAdministrativeUnitMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveAdministrativeUnitMembers(request, callback, asyncState);
	}

	public Response EndRemoveAdministrativeUnitMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveAdministrativeUnitMembers(result);
	}

	public ListAdministrativeUnitMembersResponse ListAdministrativeUnitMembers(ListAdministrativeUnitMembersRequest request)
	{
		return base.Channel.ListAdministrativeUnitMembers(request);
	}

	public IAsyncResult BeginListAdministrativeUnitMembers(ListAdministrativeUnitMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListAdministrativeUnitMembers(request, callback, asyncState);
	}

	public ListAdministrativeUnitMembersResponse EndListAdministrativeUnitMembers(IAsyncResult result)
	{
		return base.Channel.EndListAdministrativeUnitMembers(result);
	}

	public NavigateAdministrativeUnitMemberResultsResponse NavigateAdministrativeUnitMemberResults(NavigateAdministrativeUnitMemberResultsRequest request)
	{
		return base.Channel.NavigateAdministrativeUnitMemberResults(request);
	}

	public IAsyncResult BeginNavigateAdministrativeUnitMemberResults(NavigateAdministrativeUnitMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateAdministrativeUnitMemberResults(request, callback, asyncState);
	}

	public NavigateAdministrativeUnitMemberResultsResponse EndNavigateAdministrativeUnitMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateAdministrativeUnitMemberResults(result);
	}

	public GetApplicationInfoByAppIdResponse GetApplicationInfoByAppId(GetApplicationInfoByAppIdRequest request)
	{
		return base.Channel.GetApplicationInfoByAppId(request);
	}

	public IAsyncResult BeginGetApplicationInfoByAppId(GetApplicationInfoByAppIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetApplicationInfoByAppId(request, callback, asyncState);
	}

	public GetApplicationInfoByAppIdResponse EndGetApplicationInfoByAppId(IAsyncResult result)
	{
		return base.Channel.EndGetApplicationInfoByAppId(result);
	}

	public GetApplicationByAppIdResponse GetApplicationByAppId(GetApplicationByAppIdRequest request)
	{
		return base.Channel.GetApplicationByAppId(request);
	}

	public IAsyncResult BeginGetApplicationByAppId(GetApplicationByAppIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetApplicationByAppId(request, callback, asyncState);
	}

	public GetApplicationByAppIdResponse EndGetApplicationByAppId(IAsyncResult result)
	{
		return base.Channel.EndGetApplicationByAppId(result);
	}

	public AddApplicationResponse AddApplication(AddApplicationRequest request)
	{
		return base.Channel.AddApplication(request);
	}

	public IAsyncResult BeginAddApplication(AddApplicationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddApplication(request, callback, asyncState);
	}

	public AddApplicationResponse EndAddApplication(IAsyncResult result)
	{
		return base.Channel.EndAddApplication(result);
	}

	public Response UpdateApplication(UpdateApplicationRequest request)
	{
		return base.Channel.UpdateApplication(request);
	}

	public IAsyncResult BeginUpdateApplication(UpdateApplicationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateApplication(request, callback, asyncState);
	}

	public Response EndUpdateApplication(IAsyncResult result)
	{
		return base.Channel.EndUpdateApplication(result);
	}

	public GetCompanyInformationResponse GetCompanyInformation(Request request)
	{
		return base.Channel.GetCompanyInformation(request);
	}

	public IAsyncResult BeginGetCompanyInformation(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetCompanyInformation(request, callback, asyncState);
	}

	public GetCompanyInformationResponse EndGetCompanyInformation(IAsyncResult result)
	{
		return base.Channel.EndGetCompanyInformation(result);
	}

	public GetSubscriptionResponse GetSubscription(GetSubscriptionRequest request)
	{
		return base.Channel.GetSubscription(request);
	}

	public IAsyncResult BeginGetSubscription(GetSubscriptionRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetSubscription(request, callback, asyncState);
	}

	public GetSubscriptionResponse EndGetSubscription(IAsyncResult result)
	{
		return base.Channel.EndGetSubscription(result);
	}

	public ListSubscriptionsResponse ListSubscriptions(Request request)
	{
		return base.Channel.ListSubscriptions(request);
	}

	public IAsyncResult BeginListSubscriptions(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListSubscriptions(request, callback, asyncState);
	}

	public ListSubscriptionsResponse EndListSubscriptions(IAsyncResult result)
	{
		return base.Channel.EndListSubscriptions(result);
	}

	public ListAccountSkusResponse ListAccountSkus(ListAccountSkusRequest request)
	{
		return base.Channel.ListAccountSkus(request);
	}

	public IAsyncResult BeginListAccountSkus(ListAccountSkusRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListAccountSkus(request, callback, asyncState);
	}

	public ListAccountSkusResponse EndListAccountSkus(IAsyncResult result)
	{
		return base.Channel.EndListAccountSkus(result);
	}

	public Response SetPartnerContract(SetPartnerContractRequest request)
	{
		return base.Channel.SetPartnerContract(request);
	}

	public IAsyncResult BeginSetPartnerContract(SetPartnerContractRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPartnerContract(request, callback, asyncState);
	}

	public Response EndSetPartnerContract(IAsyncResult result)
	{
		return base.Channel.EndSetPartnerContract(result);
	}

	public Response SetPartnerInformation(SetPartnerInformationRequest request)
	{
		return base.Channel.SetPartnerInformation(request);
	}

	public IAsyncResult BeginSetPartnerInformation(SetPartnerInformationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPartnerInformation(request, callback, asyncState);
	}

	public Response EndSetPartnerInformation(IAsyncResult result)
	{
		return base.Channel.EndSetPartnerInformation(result);
	}

	public GetCompanyStrongAuthenticationDetailsResponse GetCompanyStrongAuthenticationDetails(Request request)
	{
		return base.Channel.GetCompanyStrongAuthenticationDetails(request);
	}

	public IAsyncResult BeginGetCompanyStrongAuthenticationDetails(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetCompanyStrongAuthenticationDetails(request, callback, asyncState);
	}

	public GetCompanyStrongAuthenticationDetailsResponse EndGetCompanyStrongAuthenticationDetails(IAsyncResult result)
	{
		return base.Channel.EndGetCompanyStrongAuthenticationDetails(result);
	}

	public Response SetCompanyStrongAuthenticationDetails(SetCompanyStrongAuthenticationDetailsRequest request)
	{
		return base.Channel.SetCompanyStrongAuthenticationDetails(request);
	}

	public IAsyncResult BeginSetCompanyStrongAuthenticationDetails(SetCompanyStrongAuthenticationDetailsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyStrongAuthenticationDetails(request, callback, asyncState);
	}

	public Response EndSetCompanyStrongAuthenticationDetails(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyStrongAuthenticationDetails(result);
	}

	public GetCompanyStrongAuthenticationPolicyResponse GetCompanyStrongAuthenticationPolicy(Request request)
	{
		return base.Channel.GetCompanyStrongAuthenticationPolicy(request);
	}

	public IAsyncResult BeginGetCompanyStrongAuthenticationPolicy(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetCompanyStrongAuthenticationPolicy(request, callback, asyncState);
	}

	public GetCompanyStrongAuthenticationPolicyResponse EndGetCompanyStrongAuthenticationPolicy(IAsyncResult result)
	{
		return base.Channel.EndGetCompanyStrongAuthenticationPolicy(result);
	}

	public Response SetCompanyStrongAuthenticationPolicy(SetCompanyStrongAuthenticationPolicyRequest request)
	{
		return base.Channel.SetCompanyStrongAuthenticationPolicy(request);
	}

	public IAsyncResult BeginSetCompanyStrongAuthenticationPolicy(SetCompanyStrongAuthenticationPolicyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyStrongAuthenticationPolicy(request, callback, asyncState);
	}

	public Response EndSetCompanyStrongAuthenticationPolicy(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyStrongAuthenticationPolicy(result);
	}

	public Response SetCompanyContactInformation(SetCompanyContactInformationRequest request)
	{
		return base.Channel.SetCompanyContactInformation(request);
	}

	public IAsyncResult BeginSetCompanyContactInformation(SetCompanyContactInformationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyContactInformation(request, callback, asyncState);
	}

	public Response EndSetCompanyContactInformation(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyContactInformation(result);
	}

	public Response SetCompanySecurityComplianceContactInformation(SetCompanySecurityComplianceContactInformationRequest request)
	{
		return base.Channel.SetCompanySecurityComplianceContactInformation(request);
	}

	public IAsyncResult BeginSetCompanySecurityComplianceContactInformation(SetCompanySecurityComplianceContactInformationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanySecurityComplianceContactInformation(request, callback, asyncState);
	}

	public Response EndSetCompanySecurityComplianceContactInformation(IAsyncResult result)
	{
		return base.Channel.EndSetCompanySecurityComplianceContactInformation(result);
	}

	public Response SetCompanyDirSyncEnabled(SetCompanyDirSyncEnabledRequest request)
	{
		return base.Channel.SetCompanyDirSyncEnabled(request);
	}

	public IAsyncResult BeginSetCompanyDirSyncEnabled(SetCompanyDirSyncEnabledRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyDirSyncEnabled(request, callback, asyncState);
	}

	public Response EndSetCompanyDirSyncEnabled(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyDirSyncEnabled(result);
	}

	public Response SetAccidentalDeletionThreshold(SetAccidentalDeletionThresholdRequest request)
	{
		return base.Channel.SetAccidentalDeletionThreshold(request);
	}

	public IAsyncResult BeginSetAccidentalDeletionThreshold(SetAccidentalDeletionThresholdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetAccidentalDeletionThreshold(request, callback, asyncState);
	}

	public Response EndSetAccidentalDeletionThreshold(IAsyncResult result)
	{
		return base.Channel.EndSetAccidentalDeletionThreshold(result);
	}

	public GetAccidentalDeletionInformationResponse GetAccidentalDeletionInformation(Request request)
	{
		return base.Channel.GetAccidentalDeletionInformation(request);
	}

	public IAsyncResult BeginGetAccidentalDeletionInformation(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetAccidentalDeletionInformation(request, callback, asyncState);
	}

	public GetAccidentalDeletionInformationResponse EndGetAccidentalDeletionInformation(IAsyncResult result)
	{
		return base.Channel.EndGetAccidentalDeletionInformation(result);
	}

	public Response SetCompanyPasswordSyncEnabled(SetCompanyPasswordSyncEnabledRequest request)
	{
		return base.Channel.SetCompanyPasswordSyncEnabled(request);
	}

	public IAsyncResult BeginSetCompanyPasswordSyncEnabled(SetCompanyPasswordSyncEnabledRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyPasswordSyncEnabled(request, callback, asyncState);
	}

	public Response EndSetCompanyPasswordSyncEnabled(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyPasswordSyncEnabled(result);
	}

	public Response PromoteTenant(PromoteTenantRequest request)
	{
		return base.Channel.PromoteTenant(request);
	}

	public IAsyncResult BeginPromoteTenant(PromoteTenantRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginPromoteTenant(request, callback, asyncState);
	}

	public Response EndPromoteTenant(IAsyncResult result)
	{
		return base.Channel.EndPromoteTenant(result);
	}

	public Response DemotePartner(Request request)
	{
		return base.Channel.DemotePartner(request);
	}

	public IAsyncResult BeginDemotePartner(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginDemotePartner(request, callback, asyncState);
	}

	public Response EndDemotePartner(IAsyncResult result)
	{
		return base.Channel.EndDemotePartner(result);
	}

	public Response SetPartnerDapEnabled(SetPartnerDapEnabledRequest request)
	{
		return base.Channel.SetPartnerDapEnabled(request);
	}

	public IAsyncResult BeginSetPartnerDapEnabled(SetPartnerDapEnabledRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPartnerDapEnabled(request, callback, asyncState);
	}

	public Response EndSetPartnerDapEnabled(IAsyncResult result)
	{
		return base.Channel.EndSetPartnerDapEnabled(result);
	}

	public Response SetCompanySettings(SetCompanySettingsRequest request)
	{
		return base.Channel.SetCompanySettings(request);
	}

	public IAsyncResult BeginSetCompanySettings(SetCompanySettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanySettings(request, callback, asyncState);
	}

	public Response EndSetCompanySettings(IAsyncResult result)
	{
		return base.Channel.EndSetCompanySettings(result);
	}

	public ListPartnerContractsResponse ListPartnerContracts(ListPartnerContractsRequest request)
	{
		return base.Channel.ListPartnerContracts(request);
	}

	public IAsyncResult BeginListPartnerContracts(ListPartnerContractsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListPartnerContracts(request, callback, asyncState);
	}

	public ListPartnerContractsResponse EndListPartnerContracts(IAsyncResult result)
	{
		return base.Channel.EndListPartnerContracts(result);
	}

	public NavigatePartnerContractsResponse NavigatePartnerContracts(NavigatePartnerContractsRequest request)
	{
		return base.Channel.NavigatePartnerContracts(request);
	}

	public IAsyncResult BeginNavigatePartnerContracts(NavigatePartnerContractsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigatePartnerContracts(request, callback, asyncState);
	}

	public NavigatePartnerContractsResponse EndNavigatePartnerContracts(IAsyncResult result)
	{
		return base.Channel.EndNavigatePartnerContracts(result);
	}

	public ListPartnersResponse ListPartners(Request request)
	{
		return base.Channel.ListPartners(request);
	}

	public IAsyncResult BeginListPartners(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListPartners(request, callback, asyncState);
	}

	public ListPartnersResponse EndListPartners(IAsyncResult result)
	{
		return base.Channel.EndListPartners(result);
	}

	public Response AddPartner(AddPartnerRequest request)
	{
		return base.Channel.AddPartner(request);
	}

	public IAsyncResult BeginAddPartner(AddPartnerRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddPartner(request, callback, asyncState);
	}

	public Response EndAddPartner(IAsyncResult result)
	{
		return base.Channel.EndAddPartner(result);
	}

	public Response RemovePartner(RemovePartnerRequest request)
	{
		return base.Channel.RemovePartner(request);
	}

	public IAsyncResult BeginRemovePartner(RemovePartnerRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemovePartner(request, callback, asyncState);
	}

	public Response EndRemovePartner(IAsyncResult result)
	{
		return base.Channel.EndRemovePartner(result);
	}

	public Response SetApplicationData(SetApplicationDataRequest request)
	{
		return base.Channel.SetApplicationData(request);
	}

	public IAsyncResult BeginSetApplicationData(SetApplicationDataRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetApplicationData(request, callback, asyncState);
	}

	public Response EndSetApplicationData(IAsyncResult result)
	{
		return base.Channel.EndSetApplicationData(result);
	}

	public GetApplicationDataResponse GetApplicationData(GetApplicationDataRequest request)
	{
		return base.Channel.GetApplicationData(request);
	}

	public IAsyncResult BeginGetApplicationData(GetApplicationDataRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetApplicationData(request, callback, asyncState);
	}

	public GetApplicationDataResponse EndGetApplicationData(IAsyncResult result)
	{
		return base.Channel.EndGetApplicationData(result);
	}

	public GetPasswordPolicyResponse GetPasswordPolicy(GetPasswordPolicyRequest request)
	{
		return base.Channel.GetPasswordPolicy(request);
	}

	public IAsyncResult BeginGetPasswordPolicy(GetPasswordPolicyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetPasswordPolicy(request, callback, asyncState);
	}

	public GetPasswordPolicyResponse EndGetPasswordPolicy(IAsyncResult result)
	{
		return base.Channel.EndGetPasswordPolicy(result);
	}

	public Response SetPasswordPolicy(SetPasswordPolicyRequest request)
	{
		return base.Channel.SetPasswordPolicy(request);
	}

	public IAsyncResult BeginSetPasswordPolicy(SetPasswordPolicyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPasswordPolicy(request, callback, asyncState);
	}

	public Response EndSetPasswordPolicy(IAsyncResult result)
	{
		return base.Channel.EndSetPasswordPolicy(result);
	}

	public Response SetRightsManagementCompanyProperties(SetRightsManagementCompanyPropertiesRequest request)
	{
		return base.Channel.SetRightsManagementCompanyProperties(request);
	}

	public IAsyncResult BeginSetRightsManagementCompanyProperties(SetRightsManagementCompanyPropertiesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetRightsManagementCompanyProperties(request, callback, asyncState);
	}

	public Response EndSetRightsManagementCompanyProperties(IAsyncResult result)
	{
		return base.Channel.EndSetRightsManagementCompanyProperties(result);
	}

	public Response PurgeRightsManagementCompanyProperties(Request request)
	{
		return base.Channel.PurgeRightsManagementCompanyProperties(request);
	}

	public IAsyncResult BeginPurgeRightsManagementCompanyProperties(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginPurgeRightsManagementCompanyProperties(request, callback, asyncState);
	}

	public Response EndPurgeRightsManagementCompanyProperties(IAsyncResult result)
	{
		return base.Channel.EndPurgeRightsManagementCompanyProperties(result);
	}

	public GetRightsManagementCompanyPropertiesResponse GetRightsManagementCompanyProperties(Request request)
	{
		return base.Channel.GetRightsManagementCompanyProperties(request);
	}

	public IAsyncResult BeginGetRightsManagementCompanyProperties(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRightsManagementCompanyProperties(request, callback, asyncState);
	}

	public GetRightsManagementCompanyPropertiesResponse EndGetRightsManagementCompanyProperties(IAsyncResult result)
	{
		return base.Channel.EndGetRightsManagementCompanyProperties(result);
	}

	public GetTenantsByAlternativeSecurityIdResponse GetTenantsByAlternativeSecurityId(GetTenantsByAlternativeSecurityIdRequest request)
	{
		return base.Channel.GetTenantsByAlternativeSecurityId(request);
	}

	public IAsyncResult BeginGetTenantsByAlternativeSecurityId(GetTenantsByAlternativeSecurityIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetTenantsByAlternativeSecurityId(request, callback, asyncState);
	}

	public GetTenantsByAlternativeSecurityIdResponse EndGetTenantsByAlternativeSecurityId(IAsyncResult result)
	{
		return base.Channel.EndGetTenantsByAlternativeSecurityId(result);
	}

	public Response SetTenantCustomizationData(SetTenantCustomizationDataRequest request)
	{
		return base.Channel.SetTenantCustomizationData(request);
	}

	public IAsyncResult BeginSetTenantCustomizationData(SetTenantCustomizationDataRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetTenantCustomizationData(request, callback, asyncState);
	}

	public Response EndSetTenantCustomizationData(IAsyncResult result)
	{
		return base.Channel.EndSetTenantCustomizationData(result);
	}

	public GetTenantCustomizationDataResponse GetTenantCustomizationData(Request request)
	{
		return base.Channel.GetTenantCustomizationData(request);
	}

	public IAsyncResult BeginGetTenantCustomizationData(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetTenantCustomizationData(request, callback, asyncState);
	}

	public GetTenantCustomizationDataResponse EndGetTenantCustomizationData(IAsyncResult result)
	{
		return base.Channel.EndGetTenantCustomizationData(result);
	}

	public GetTenantTakeoverDataResponse GetTenantTakeoverData(Request request)
	{
		return base.Channel.GetTenantTakeoverData(request);
	}

	public IAsyncResult BeginGetTenantTakeoverData(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetTenantTakeoverData(request, callback, asyncState);
	}

	public GetTenantTakeoverDataResponse EndGetTenantTakeoverData(IAsyncResult result)
	{
		return base.Channel.EndGetTenantTakeoverData(result);
	}

	public ListDirSyncProvisioningErrorsResponse ListDirSyncProvisioningErrors(ListDirSyncProvisioningErrorsRequest request)
	{
		return base.Channel.ListDirSyncProvisioningErrors(request);
	}

	public IAsyncResult BeginListDirSyncProvisioningErrors(ListDirSyncProvisioningErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListDirSyncProvisioningErrors(request, callback, asyncState);
	}

	public ListDirSyncProvisioningErrorsResponse EndListDirSyncProvisioningErrors(IAsyncResult result)
	{
		return base.Channel.EndListDirSyncProvisioningErrors(result);
	}

	public NavigateDirSyncProvisioningErrorsResponse NavigateDirSyncProvisioningErrors(NavigateDirSyncProvisioningErrorsRequest request)
	{
		return base.Channel.NavigateDirSyncProvisioningErrors(request);
	}

	public IAsyncResult BeginNavigateDirSyncProvisioningErrors(NavigateDirSyncProvisioningErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateDirSyncProvisioningErrors(request, callback, asyncState);
	}

	public NavigateDirSyncProvisioningErrorsResponse EndNavigateDirSyncProvisioningErrors(IAsyncResult result)
	{
		return base.Channel.EndNavigateDirSyncProvisioningErrors(result);
	}

	public Response RemoveContact(RemoveContactRequest request)
	{
		return base.Channel.RemoveContact(request);
	}

	public IAsyncResult BeginRemoveContact(RemoveContactRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveContact(request, callback, asyncState);
	}

	public Response EndRemoveContact(IAsyncResult result)
	{
		return base.Channel.EndRemoveContact(result);
	}

	public GetContactResponse GetContact(GetContactRequest request)
	{
		return base.Channel.GetContact(request);
	}

	public IAsyncResult BeginGetContact(GetContactRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetContact(request, callback, asyncState);
	}

	public GetContactResponse EndGetContact(IAsyncResult result)
	{
		return base.Channel.EndGetContact(result);
	}

	public ListContactsResponse ListContacts(ListContactsRequest request)
	{
		return base.Channel.ListContacts(request);
	}

	public IAsyncResult BeginListContacts(ListContactsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListContacts(request, callback, asyncState);
	}

	public ListContactsResponse EndListContacts(IAsyncResult result)
	{
		return base.Channel.EndListContacts(result);
	}

	public ListContactReferencesResponse ListContactReferences(ListContactReferencesRequest request)
	{
		return base.Channel.ListContactReferences(request);
	}

	public IAsyncResult BeginListContactReferences(ListContactReferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListContactReferences(request, callback, asyncState);
	}

	public ListContactReferencesResponse EndListContactReferences(IAsyncResult result)
	{
		return base.Channel.EndListContactReferences(result);
	}

	public NavigateContactReferenceResultsResponse NavigateContactReferenceResults(NavigateContactReferenceResultsRequest request)
	{
		return base.Channel.NavigateContactReferenceResults(request);
	}

	public IAsyncResult BeginNavigateContactReferenceResults(NavigateContactReferenceResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateContactReferenceResults(request, callback, asyncState);
	}

	public NavigateContactReferenceResultsResponse EndNavigateContactReferenceResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateContactReferenceResults(result);
	}

	public NavigateContactResultsResponse NavigateContactResults(NavigateContactResultsRequest request)
	{
		return base.Channel.NavigateContactResults(request);
	}

	public IAsyncResult BeginNavigateContactResults(NavigateContactResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateContactResults(request, callback, asyncState);
	}

	public NavigateContactResultsResponse EndNavigateContactResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateContactResults(result);
	}

	public GetContactErrorsResponse GetContactErrors(GetContactErrorsRequest request)
	{
		return base.Channel.GetContactErrors(request);
	}

	public IAsyncResult BeginGetContactErrors(GetContactErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetContactErrors(request, callback, asyncState);
	}

	public GetContactErrorsResponse EndGetContactErrors(IAsyncResult result)
	{
		return base.Channel.EndGetContactErrors(result);
	}

	public Response RetryContactProvisioning(RetryContactProvisioningRequest request)
	{
		return base.Channel.RetryContactProvisioning(request);
	}

	public IAsyncResult BeginRetryContactProvisioning(RetryContactProvisioningRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRetryContactProvisioning(request, callback, asyncState);
	}

	public Response EndRetryContactProvisioning(IAsyncResult result)
	{
		return base.Channel.EndRetryContactProvisioning(result);
	}

	public AddDomainResponse AddDomain(AddDomainRequest request)
	{
		return base.Channel.AddDomain(request);
	}

	public IAsyncResult BeginAddDomain(AddDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddDomain(request, callback, asyncState);
	}

	public AddDomainResponse EndAddDomain(IAsyncResult result)
	{
		return base.Channel.EndAddDomain(result);
	}

	public Response VerifyDomain(VerifyDomainRequest request)
	{
		return base.Channel.VerifyDomain(request);
	}

	public IAsyncResult BeginVerifyDomain(VerifyDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyDomain(request, callback, asyncState);
	}

	public Response EndVerifyDomain(IAsyncResult result)
	{
		return base.Channel.EndVerifyDomain(result);
	}

	public VerifyDomain2Response VerifyDomain2(VerifyDomain2Request request)
	{
		return base.Channel.VerifyDomain2(request);
	}

	public IAsyncResult BeginVerifyDomain2(VerifyDomain2Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyDomain2(request, callback, asyncState);
	}

	public VerifyDomain2Response EndVerifyDomain2(IAsyncResult result)
	{
		return base.Channel.EndVerifyDomain2(result);
	}

	public VerifyEmailVerifiedDomainResponse VerifyEmailVerifiedDomain(VerifyEmailVerifiedDomainRequest request)
	{
		return base.Channel.VerifyEmailVerifiedDomain(request);
	}

	public IAsyncResult BeginVerifyEmailVerifiedDomain(VerifyEmailVerifiedDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyEmailVerifiedDomain(request, callback, asyncState);
	}

	public VerifyEmailVerifiedDomainResponse EndVerifyEmailVerifiedDomain(IAsyncResult result)
	{
		return base.Channel.EndVerifyEmailVerifiedDomain(result);
	}

	public Response RemoveDomain(RemoveDomainRequest request)
	{
		return base.Channel.RemoveDomain(request);
	}

	public IAsyncResult BeginRemoveDomain(RemoveDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveDomain(request, callback, asyncState);
	}

	public Response EndRemoveDomain(IAsyncResult result)
	{
		return base.Channel.EndRemoveDomain(result);
	}

	public Response SetDomain(SetDomainRequest request)
	{
		return base.Channel.SetDomain(request);
	}

	public IAsyncResult BeginSetDomain(SetDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetDomain(request, callback, asyncState);
	}

	public Response EndSetDomain(IAsyncResult result)
	{
		return base.Channel.EndSetDomain(result);
	}

	public Response SetDomainAuthentication(SetDomainAuthenticationRequest request)
	{
		return base.Channel.SetDomainAuthentication(request);
	}

	public IAsyncResult BeginSetDomainAuthentication(SetDomainAuthenticationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetDomainAuthentication(request, callback, asyncState);
	}

	public Response EndSetDomainAuthentication(IAsyncResult result)
	{
		return base.Channel.EndSetDomainAuthentication(result);
	}

	public GetDomainFederationSettingsResponse GetDomainFederationSettings(GetDomainFederationSettingsRequest request)
	{
		return base.Channel.GetDomainFederationSettings(request);
	}

	public IAsyncResult BeginGetDomainFederationSettings(GetDomainFederationSettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomainFederationSettings(request, callback, asyncState);
	}

	public GetDomainFederationSettingsResponse EndGetDomainFederationSettings(IAsyncResult result)
	{
		return base.Channel.EndGetDomainFederationSettings(result);
	}

	public Response SetDomainFederationSettings(SetDomainFederationSettingsRequest request)
	{
		return base.Channel.SetDomainFederationSettings(request);
	}

	public IAsyncResult BeginSetDomainFederationSettings(SetDomainFederationSettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetDomainFederationSettings(request, callback, asyncState);
	}

	public Response EndSetDomainFederationSettings(IAsyncResult result)
	{
		return base.Channel.EndSetDomainFederationSettings(result);
	}

	public GetDomainResponse GetDomain(GetDomainRequest request)
	{
		return base.Channel.GetDomain(request);
	}

	public IAsyncResult BeginGetDomain(GetDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomain(request, callback, asyncState);
	}

	public GetDomainResponse EndGetDomain(IAsyncResult result)
	{
		return base.Channel.EndGetDomain(result);
	}

	public ListDomainsResponse ListDomains(ListDomainsRequest request)
	{
		return base.Channel.ListDomains(request);
	}

	public IAsyncResult BeginListDomains(ListDomainsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListDomains(request, callback, asyncState);
	}

	public ListDomainsResponse EndListDomains(IAsyncResult result)
	{
		return base.Channel.EndListDomains(result);
	}

	public GetDomainCapabilityDnsResponse GetDomainCapabilityDns(GetDomainCapabilityDnsRequest request)
	{
		return base.Channel.GetDomainCapabilityDns(request);
	}

	public IAsyncResult BeginGetDomainCapabilityDns(GetDomainCapabilityDnsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomainCapabilityDns(request, callback, asyncState);
	}

	public GetDomainCapabilityDnsResponse EndGetDomainCapabilityDns(IAsyncResult result)
	{
		return base.Channel.EndGetDomainCapabilityDns(result);
	}

	public GetDomainVerificationDnsResponse GetDomainVerificationDns(GetDomainVerificationDnsRequest request)
	{
		return base.Channel.GetDomainVerificationDns(request);
	}

	public IAsyncResult BeginGetDomainVerificationDns(GetDomainVerificationDnsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomainVerificationDns(request, callback, asyncState);
	}

	public GetDomainVerificationDnsResponse EndGetDomainVerificationDns(IAsyncResult result)
	{
		return base.Channel.EndGetDomainVerificationDns(result);
	}

	public VerifyDomainCapabilityResponse VerifyDomainCapability(VerifyDomainCapabilityRequest request)
	{
		return base.Channel.VerifyDomainCapability(request);
	}

	public IAsyncResult BeginVerifyDomainCapability(VerifyDomainCapabilityRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyDomainCapability(request, callback, asyncState);
	}

	public VerifyDomainCapabilityResponse EndVerifyDomainCapability(IAsyncResult result)
	{
		return base.Channel.EndVerifyDomainCapability(result);
	}

	public AddVerifiedDomainResponse AddVerifiedDomain(AddVerifiedDomainRequest request)
	{
		return base.Channel.AddVerifiedDomain(request);
	}

	public IAsyncResult BeginAddVerifiedDomain(AddVerifiedDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddVerifiedDomain(request, callback, asyncState);
	}

	public AddVerifiedDomainResponse EndAddVerifiedDomain(IAsyncResult result)
	{
		return base.Channel.EndAddVerifiedDomain(result);
	}

	public Response UpdateDomainProperties(UpdateDomainPropertiesRequest request)
	{
		return base.Channel.UpdateDomainProperties(request);
	}

	public IAsyncResult BeginUpdateDomainProperties(UpdateDomainPropertiesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateDomainProperties(request, callback, asyncState);
	}

	public Response EndUpdateDomainProperties(IAsyncResult result)
	{
		return base.Channel.EndUpdateDomainProperties(result);
	}

	public Response RemoveGroupLicenses(RemoveGroupLicensesRequest request)
	{
		return base.Channel.RemoveGroupLicenses(request);
	}

	public IAsyncResult BeginRemoveGroupLicenses(RemoveGroupLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveGroupLicenses(request, callback, asyncState);
	}

	public Response EndRemoveGroupLicenses(IAsyncResult result)
	{
		return base.Channel.EndRemoveGroupLicenses(result);
	}

	public Response SetGroupLicenses(SetGroupLicensesRequest request)
	{
		return base.Channel.SetGroupLicenses(request);
	}

	public IAsyncResult BeginSetGroupLicenses(SetGroupLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetGroupLicenses(request, callback, asyncState);
	}

	public Response EndSetGroupLicenses(IAsyncResult result)
	{
		return base.Channel.EndSetGroupLicenses(result);
	}
}
