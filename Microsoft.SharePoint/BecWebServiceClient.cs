using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Online.Administration.WebService;

// Token: 0x0200061E RID: 1566
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
internal class BecWebServiceClient : ClientBase<IBecWebService>, IBecWebService
{
	// Token: 0x06003BB4 RID: 15284 RVA: 0x001FA7BB File Offset: 0x001F89BB
	public BecWebServiceClient()
	{
	}

	// Token: 0x06003BB5 RID: 15285 RVA: 0x001FA7C3 File Offset: 0x001F89C3
	public BecWebServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	// Token: 0x06003BB6 RID: 15286 RVA: 0x001FA7CC File Offset: 0x001F89CC
	public BecWebServiceClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	// Token: 0x06003BB7 RID: 15287 RVA: 0x001FA7D6 File Offset: 0x001F89D6
	public BecWebServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	// Token: 0x06003BB8 RID: 15288 RVA: 0x001FA7E0 File Offset: 0x001F89E0
	public BecWebServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	// Token: 0x06003BB9 RID: 15289 RVA: 0x001FA7EA File Offset: 0x001F89EA
	public ReadApplicationPasswordsResponse ReadApplicationPasswords(ReadApplicationPasswordsRequest request)
	{
		return base.Channel.ReadApplicationPasswords(request);
	}

	// Token: 0x06003BBA RID: 15290 RVA: 0x001FA7F8 File Offset: 0x001F89F8
	public IAsyncResult BeginReadApplicationPasswords(ReadApplicationPasswordsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginReadApplicationPasswords(request, callback, asyncState);
	}

	// Token: 0x06003BBB RID: 15291 RVA: 0x001FA808 File Offset: 0x001F8A08
	public ReadApplicationPasswordsResponse EndReadApplicationPasswords(IAsyncResult result)
	{
		return base.Channel.EndReadApplicationPasswords(result);
	}

	// Token: 0x06003BBC RID: 15292 RVA: 0x001FA816 File Offset: 0x001F8A16
	public Response DeleteApplicationPassword(DeleteApplicationPasswordRequest request)
	{
		return base.Channel.DeleteApplicationPassword(request);
	}

	// Token: 0x06003BBD RID: 15293 RVA: 0x001FA824 File Offset: 0x001F8A24
	public IAsyncResult BeginDeleteApplicationPassword(DeleteApplicationPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginDeleteApplicationPassword(request, callback, asyncState);
	}

	// Token: 0x06003BBE RID: 15294 RVA: 0x001FA834 File Offset: 0x001F8A34
	public Response EndDeleteApplicationPassword(IAsyncResult result)
	{
		return base.Channel.EndDeleteApplicationPassword(result);
	}

	// Token: 0x06003BBF RID: 15295 RVA: 0x001FA842 File Offset: 0x001F8A42
	public UpdateUserCredentialsResponse UpdateUserCredentials(UpdateUserCredentialsRequest request)
	{
		return base.Channel.UpdateUserCredentials(request);
	}

	// Token: 0x06003BC0 RID: 15296 RVA: 0x001FA850 File Offset: 0x001F8A50
	public IAsyncResult BeginUpdateUserCredentials(UpdateUserCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateUserCredentials(request, callback, asyncState);
	}

	// Token: 0x06003BC1 RID: 15297 RVA: 0x001FA860 File Offset: 0x001F8A60
	public UpdateUserCredentialsResponse EndUpdateUserCredentials(IAsyncResult result)
	{
		return base.Channel.EndUpdateUserCredentials(result);
	}

	// Token: 0x06003BC2 RID: 15298 RVA: 0x001FA86E File Offset: 0x001F8A6E
	public Response SetO365ShellUserCustomization(SetO365ShellUserCustomizationRequest request)
	{
		return base.Channel.SetO365ShellUserCustomization(request);
	}

	// Token: 0x06003BC3 RID: 15299 RVA: 0x001FA87C File Offset: 0x001F8A7C
	public IAsyncResult BeginSetO365ShellUserCustomization(SetO365ShellUserCustomizationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetO365ShellUserCustomization(request, callback, asyncState);
	}

	// Token: 0x06003BC4 RID: 15300 RVA: 0x001FA88C File Offset: 0x001F8A8C
	public Response EndSetO365ShellUserCustomization(IAsyncResult result)
	{
		return base.Channel.EndSetO365ShellUserCustomization(result);
	}

	// Token: 0x06003BC5 RID: 15301 RVA: 0x001FA89A File Offset: 0x001F8A9A
	public Response SetUserStrongAuthenticationProofTime(SetUserStrongAuthenticationProofTimeRequest request)
	{
		return base.Channel.SetUserStrongAuthenticationProofTime(request);
	}

	// Token: 0x06003BC6 RID: 15302 RVA: 0x001FA8A8 File Offset: 0x001F8AA8
	public IAsyncResult BeginSetUserStrongAuthenticationProofTime(SetUserStrongAuthenticationProofTimeRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserStrongAuthenticationProofTime(request, callback, asyncState);
	}

	// Token: 0x06003BC7 RID: 15303 RVA: 0x001FA8B8 File Offset: 0x001F8AB8
	public Response EndSetUserStrongAuthenticationProofTime(IAsyncResult result)
	{
		return base.Channel.EndSetUserStrongAuthenticationProofTime(result);
	}

	// Token: 0x06003BC8 RID: 15304 RVA: 0x001FA8C6 File Offset: 0x001F8AC6
	public Response SetUserStrongAuthenticationRememberDevicesNotIssuedBefore(SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest request)
	{
		return base.Channel.SetUserStrongAuthenticationRememberDevicesNotIssuedBefore(request);
	}

	// Token: 0x06003BC9 RID: 15305 RVA: 0x001FA8D4 File Offset: 0x001F8AD4
	public IAsyncResult BeginSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(request, callback, asyncState);
	}

	// Token: 0x06003BCA RID: 15306 RVA: 0x001FA8E4 File Offset: 0x001F8AE4
	public Response EndSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(IAsyncResult result)
	{
		return base.Channel.EndSetUserStrongAuthenticationRememberDevicesNotIssuedBefore(result);
	}

	// Token: 0x06003BCB RID: 15307 RVA: 0x001FA8F2 File Offset: 0x001F8AF2
	public Response AddUserView(AddUserViewRequest request)
	{
		return base.Channel.AddUserView(request);
	}

	// Token: 0x06003BCC RID: 15308 RVA: 0x001FA900 File Offset: 0x001F8B00
	public IAsyncResult BeginAddUserView(AddUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUserView(request, callback, asyncState);
	}

	// Token: 0x06003BCD RID: 15309 RVA: 0x001FA910 File Offset: 0x001F8B10
	public Response EndAddUserView(IAsyncResult result)
	{
		return base.Channel.EndAddUserView(result);
	}

	// Token: 0x06003BCE RID: 15310 RVA: 0x001FA91E File Offset: 0x001F8B1E
	public GetUserViewResponse GetUserView(GetUserViewRequest request)
	{
		return base.Channel.GetUserView(request);
	}

	// Token: 0x06003BCF RID: 15311 RVA: 0x001FA92C File Offset: 0x001F8B2C
	public IAsyncResult BeginGetUserView(GetUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserView(request, callback, asyncState);
	}

	// Token: 0x06003BD0 RID: 15312 RVA: 0x001FA93C File Offset: 0x001F8B3C
	public GetUserViewResponse EndGetUserView(IAsyncResult result)
	{
		return base.Channel.EndGetUserView(result);
	}

	// Token: 0x06003BD1 RID: 15313 RVA: 0x001FA94A File Offset: 0x001F8B4A
	public GetUserViewByNameResponse GetUserViewByName(GetUserViewByNameRequest request)
	{
		return base.Channel.GetUserViewByName(request);
	}

	// Token: 0x06003BD2 RID: 15314 RVA: 0x001FA958 File Offset: 0x001F8B58
	public IAsyncResult BeginGetUserViewByName(GetUserViewByNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserViewByName(request, callback, asyncState);
	}

	// Token: 0x06003BD3 RID: 15315 RVA: 0x001FA968 File Offset: 0x001F8B68
	public GetUserViewByNameResponse EndGetUserViewByName(IAsyncResult result)
	{
		return base.Channel.EndGetUserViewByName(result);
	}

	// Token: 0x06003BD4 RID: 15316 RVA: 0x001FA976 File Offset: 0x001F8B76
	public ListUserViewsResponse ListUserViews(Request request)
	{
		return base.Channel.ListUserViews(request);
	}

	// Token: 0x06003BD5 RID: 15317 RVA: 0x001FA984 File Offset: 0x001F8B84
	public IAsyncResult BeginListUserViews(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUserViews(request, callback, asyncState);
	}

	// Token: 0x06003BD6 RID: 15318 RVA: 0x001FA994 File Offset: 0x001F8B94
	public ListUserViewsResponse EndListUserViews(IAsyncResult result)
	{
		return base.Channel.EndListUserViews(result);
	}

	// Token: 0x06003BD7 RID: 15319 RVA: 0x001FA9A2 File Offset: 0x001F8BA2
	public Response RemoveUserView(RemoveUserViewRequest request)
	{
		return base.Channel.RemoveUserView(request);
	}

	// Token: 0x06003BD8 RID: 15320 RVA: 0x001FA9B0 File Offset: 0x001F8BB0
	public IAsyncResult BeginRemoveUserView(RemoveUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUserView(request, callback, asyncState);
	}

	// Token: 0x06003BD9 RID: 15321 RVA: 0x001FA9C0 File Offset: 0x001F8BC0
	public Response EndRemoveUserView(IAsyncResult result)
	{
		return base.Channel.EndRemoveUserView(result);
	}

	// Token: 0x06003BDA RID: 15322 RVA: 0x001FA9CE File Offset: 0x001F8BCE
	public Response RemoveUserViewByName(RemoveUserViewByNameRequest request)
	{
		return base.Channel.RemoveUserViewByName(request);
	}

	// Token: 0x06003BDB RID: 15323 RVA: 0x001FA9DC File Offset: 0x001F8BDC
	public IAsyncResult BeginRemoveUserViewByName(RemoveUserViewByNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUserViewByName(request, callback, asyncState);
	}

	// Token: 0x06003BDC RID: 15324 RVA: 0x001FA9EC File Offset: 0x001F8BEC
	public Response EndRemoveUserViewByName(IAsyncResult result)
	{
		return base.Channel.EndRemoveUserViewByName(result);
	}

	// Token: 0x06003BDD RID: 15325 RVA: 0x001FA9FA File Offset: 0x001F8BFA
	public Response SetUserView(SetUserViewRequest request)
	{
		return base.Channel.SetUserView(request);
	}

	// Token: 0x06003BDE RID: 15326 RVA: 0x001FAA08 File Offset: 0x001F8C08
	public IAsyncResult BeginSetUserView(SetUserViewRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserView(request, callback, asyncState);
	}

	// Token: 0x06003BDF RID: 15327 RVA: 0x001FAA18 File Offset: 0x001F8C18
	public Response EndSetUserView(IAsyncResult result)
	{
		return base.Channel.EndSetUserView(result);
	}

	// Token: 0x06003BE0 RID: 15328 RVA: 0x001FAA26 File Offset: 0x001F8C26
	public AddServicePrincipalResponse AddServicePrincipal(AddServicePrincipalRequest request)
	{
		return base.Channel.AddServicePrincipal(request);
	}

	// Token: 0x06003BE1 RID: 15329 RVA: 0x001FAA34 File Offset: 0x001F8C34
	public IAsyncResult BeginAddServicePrincipal(AddServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipal(request, callback, asyncState);
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x001FAA44 File Offset: 0x001F8C44
	public AddServicePrincipalResponse EndAddServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipal(result);
	}

	// Token: 0x06003BE3 RID: 15331 RVA: 0x001FAA52 File Offset: 0x001F8C52
	public AddServicePrincipalFromTemplateResponse AddServicePrincipalFromTemplate(AddServicePrincipalFromTemplateRequest request)
	{
		return base.Channel.AddServicePrincipalFromTemplate(request);
	}

	// Token: 0x06003BE4 RID: 15332 RVA: 0x001FAA60 File Offset: 0x001F8C60
	public IAsyncResult BeginAddServicePrincipalFromTemplate(AddServicePrincipalFromTemplateRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalFromTemplate(request, callback, asyncState);
	}

	// Token: 0x06003BE5 RID: 15333 RVA: 0x001FAA70 File Offset: 0x001F8C70
	public AddServicePrincipalFromTemplateResponse EndAddServicePrincipalFromTemplate(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalFromTemplate(result);
	}

	// Token: 0x06003BE6 RID: 15334 RVA: 0x001FAA7E File Offset: 0x001F8C7E
	public Response AddServicePrincipalCredentials(AddServicePrincipalCredentialsRequest request)
	{
		return base.Channel.AddServicePrincipalCredentials(request);
	}

	// Token: 0x06003BE7 RID: 15335 RVA: 0x001FAA8C File Offset: 0x001F8C8C
	public IAsyncResult BeginAddServicePrincipalCredentials(AddServicePrincipalCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalCredentials(request, callback, asyncState);
	}

	// Token: 0x06003BE8 RID: 15336 RVA: 0x001FAA9C File Offset: 0x001F8C9C
	public Response EndAddServicePrincipalCredentials(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalCredentials(result);
	}

	// Token: 0x06003BE9 RID: 15337 RVA: 0x001FAAAA File Offset: 0x001F8CAA
	public Response AddServicePrincipalCredentialsBySpn(AddServicePrincipalCredentialsBySpnRequest request)
	{
		return base.Channel.AddServicePrincipalCredentialsBySpn(request);
	}

	// Token: 0x06003BEA RID: 15338 RVA: 0x001FAAB8 File Offset: 0x001F8CB8
	public IAsyncResult BeginAddServicePrincipalCredentialsBySpn(AddServicePrincipalCredentialsBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalCredentialsBySpn(request, callback, asyncState);
	}

	// Token: 0x06003BEB RID: 15339 RVA: 0x001FAAC8 File Offset: 0x001F8CC8
	public Response EndAddServicePrincipalCredentialsBySpn(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalCredentialsBySpn(result);
	}

	// Token: 0x06003BEC RID: 15340 RVA: 0x001FAAD6 File Offset: 0x001F8CD6
	public Response AddServicePrincipalCredentialsByAppPrincipalId(AddServicePrincipalCredentialsByAppPrincipalIdRequest request)
	{
		return base.Channel.AddServicePrincipalCredentialsByAppPrincipalId(request);
	}

	// Token: 0x06003BED RID: 15341 RVA: 0x001FAAE4 File Offset: 0x001F8CE4
	public IAsyncResult BeginAddServicePrincipalCredentialsByAppPrincipalId(AddServicePrincipalCredentialsByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddServicePrincipalCredentialsByAppPrincipalId(request, callback, asyncState);
	}

	// Token: 0x06003BEE RID: 15342 RVA: 0x001FAAF4 File Offset: 0x001F8CF4
	public Response EndAddServicePrincipalCredentialsByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndAddServicePrincipalCredentialsByAppPrincipalId(result);
	}

	// Token: 0x06003BEF RID: 15343 RVA: 0x001FAB02 File Offset: 0x001F8D02
	public Response RemoveFirstPartyServicePrincipal(RemoveFirstPartyServicePrincipalRequest request)
	{
		return base.Channel.RemoveFirstPartyServicePrincipal(request);
	}

	// Token: 0x06003BF0 RID: 15344 RVA: 0x001FAB10 File Offset: 0x001F8D10
	public IAsyncResult BeginRemoveFirstPartyServicePrincipal(RemoveFirstPartyServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveFirstPartyServicePrincipal(request, callback, asyncState);
	}

	// Token: 0x06003BF1 RID: 15345 RVA: 0x001FAB20 File Offset: 0x001F8D20
	public Response EndRemoveFirstPartyServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndRemoveFirstPartyServicePrincipal(result);
	}

	// Token: 0x06003BF2 RID: 15346 RVA: 0x001FAB2E File Offset: 0x001F8D2E
	public Response RemoveServicePrincipal(RemoveServicePrincipalRequest request)
	{
		return base.Channel.RemoveServicePrincipal(request);
	}

	// Token: 0x06003BF3 RID: 15347 RVA: 0x001FAB3C File Offset: 0x001F8D3C
	public IAsyncResult BeginRemoveServicePrincipal(RemoveServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipal(request, callback, asyncState);
	}

	// Token: 0x06003BF4 RID: 15348 RVA: 0x001FAB4C File Offset: 0x001F8D4C
	public Response EndRemoveServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipal(result);
	}

	// Token: 0x06003BF5 RID: 15349 RVA: 0x001FAB5A File Offset: 0x001F8D5A
	public Response RemoveServicePrincipalByAppPrincipalId(RemoveServicePrincipalByAppPrincipalIdRequest request)
	{
		return base.Channel.RemoveServicePrincipalByAppPrincipalId(request);
	}

	// Token: 0x06003BF6 RID: 15350 RVA: 0x001FAB68 File Offset: 0x001F8D68
	public IAsyncResult BeginRemoveServicePrincipalByAppPrincipalId(RemoveServicePrincipalByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalByAppPrincipalId(request, callback, asyncState);
	}

	// Token: 0x06003BF7 RID: 15351 RVA: 0x001FAB78 File Offset: 0x001F8D78
	public Response EndRemoveServicePrincipalByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalByAppPrincipalId(result);
	}

	// Token: 0x06003BF8 RID: 15352 RVA: 0x001FAB86 File Offset: 0x001F8D86
	public Response RemoveServicePrincipalBySpn(RemoveServicePrincipalBySpnRequest request)
	{
		return base.Channel.RemoveServicePrincipalBySpn(request);
	}

	// Token: 0x06003BF9 RID: 15353 RVA: 0x001FAB94 File Offset: 0x001F8D94
	public IAsyncResult BeginRemoveServicePrincipalBySpn(RemoveServicePrincipalBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalBySpn(request, callback, asyncState);
	}

	// Token: 0x06003BFA RID: 15354 RVA: 0x001FABA4 File Offset: 0x001F8DA4
	public Response EndRemoveServicePrincipalBySpn(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalBySpn(result);
	}

	// Token: 0x06003BFB RID: 15355 RVA: 0x001FABB2 File Offset: 0x001F8DB2
	public GetServicePrincipalResponse GetServicePrincipal(GetServicePrincipalRequest request)
	{
		return base.Channel.GetServicePrincipal(request);
	}

	// Token: 0x06003BFC RID: 15356 RVA: 0x001FABC0 File Offset: 0x001F8DC0
	public IAsyncResult BeginGetServicePrincipal(GetServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetServicePrincipal(request, callback, asyncState);
	}

	// Token: 0x06003BFD RID: 15357 RVA: 0x001FABD0 File Offset: 0x001F8DD0
	public GetServicePrincipalResponse EndGetServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndGetServicePrincipal(result);
	}

	// Token: 0x06003BFE RID: 15358 RVA: 0x001FABDE File Offset: 0x001F8DDE
	public GetServicePrincipalByAppPrincipalIdResponse GetServicePrincipalByAppPrincipalId(GetServicePrincipalByAppPrincipalIdRequest request)
	{
		return base.Channel.GetServicePrincipalByAppPrincipalId(request);
	}

	// Token: 0x06003BFF RID: 15359 RVA: 0x001FABEC File Offset: 0x001F8DEC
	public IAsyncResult BeginGetServicePrincipalByAppPrincipalId(GetServicePrincipalByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetServicePrincipalByAppPrincipalId(request, callback, asyncState);
	}

	// Token: 0x06003C00 RID: 15360 RVA: 0x001FABFC File Offset: 0x001F8DFC
	public GetServicePrincipalByAppPrincipalIdResponse EndGetServicePrincipalByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndGetServicePrincipalByAppPrincipalId(result);
	}

	// Token: 0x06003C01 RID: 15361 RVA: 0x001FAC0A File Offset: 0x001F8E0A
	public GetServicePrincipalBySpnResponse GetServicePrincipalBySpn(GetServicePrincipalBySpnRequest request)
	{
		return base.Channel.GetServicePrincipalBySpn(request);
	}

	// Token: 0x06003C02 RID: 15362 RVA: 0x001FAC18 File Offset: 0x001F8E18
	public IAsyncResult BeginGetServicePrincipalBySpn(GetServicePrincipalBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetServicePrincipalBySpn(request, callback, asyncState);
	}

	// Token: 0x06003C03 RID: 15363 RVA: 0x001FAC28 File Offset: 0x001F8E28
	public GetServicePrincipalBySpnResponse EndGetServicePrincipalBySpn(IAsyncResult result)
	{
		return base.Channel.EndGetServicePrincipalBySpn(result);
	}

	// Token: 0x06003C04 RID: 15364 RVA: 0x001FAC36 File Offset: 0x001F8E36
	public Response RemoveServicePrincipalCredentials(RemoveServicePrincipalCredentialsRequest request)
	{
		return base.Channel.RemoveServicePrincipalCredentials(request);
	}

	// Token: 0x06003C05 RID: 15365 RVA: 0x001FAC44 File Offset: 0x001F8E44
	public IAsyncResult BeginRemoveServicePrincipalCredentials(RemoveServicePrincipalCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalCredentials(request, callback, asyncState);
	}

	// Token: 0x06003C06 RID: 15366 RVA: 0x001FAC54 File Offset: 0x001F8E54
	public Response EndRemoveServicePrincipalCredentials(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalCredentials(result);
	}

	// Token: 0x06003C07 RID: 15367 RVA: 0x001FAC62 File Offset: 0x001F8E62
	public Response RemoveServicePrincipalCredentialsBySpn(RemoveServicePrincipalCredentialsBySpnRequest request)
	{
		return base.Channel.RemoveServicePrincipalCredentialsBySpn(request);
	}

	// Token: 0x06003C08 RID: 15368 RVA: 0x001FAC70 File Offset: 0x001F8E70
	public IAsyncResult BeginRemoveServicePrincipalCredentialsBySpn(RemoveServicePrincipalCredentialsBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalCredentialsBySpn(request, callback, asyncState);
	}

	// Token: 0x06003C09 RID: 15369 RVA: 0x001FAC80 File Offset: 0x001F8E80
	public Response EndRemoveServicePrincipalCredentialsBySpn(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalCredentialsBySpn(result);
	}

	// Token: 0x06003C0A RID: 15370 RVA: 0x001FAC8E File Offset: 0x001F8E8E
	public Response RemoveServicePrincipalCredentialsByAppPrincipalId(RemoveServicePrincipalCredentialsByAppPrincipalIdRequest request)
	{
		return base.Channel.RemoveServicePrincipalCredentialsByAppPrincipalId(request);
	}

	// Token: 0x06003C0B RID: 15371 RVA: 0x001FAC9C File Offset: 0x001F8E9C
	public IAsyncResult BeginRemoveServicePrincipalCredentialsByAppPrincipalId(RemoveServicePrincipalCredentialsByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveServicePrincipalCredentialsByAppPrincipalId(request, callback, asyncState);
	}

	// Token: 0x06003C0C RID: 15372 RVA: 0x001FACAC File Offset: 0x001F8EAC
	public Response EndRemoveServicePrincipalCredentialsByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndRemoveServicePrincipalCredentialsByAppPrincipalId(result);
	}

	// Token: 0x06003C0D RID: 15373 RVA: 0x001FACBA File Offset: 0x001F8EBA
	public Response SetServicePrincipal(SetServicePrincipalRequest request)
	{
		return base.Channel.SetServicePrincipal(request);
	}

	// Token: 0x06003C0E RID: 15374 RVA: 0x001FACC8 File Offset: 0x001F8EC8
	public IAsyncResult BeginSetServicePrincipal(SetServicePrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetServicePrincipal(request, callback, asyncState);
	}

	// Token: 0x06003C0F RID: 15375 RVA: 0x001FACD8 File Offset: 0x001F8ED8
	public Response EndSetServicePrincipal(IAsyncResult result)
	{
		return base.Channel.EndSetServicePrincipal(result);
	}

	// Token: 0x06003C10 RID: 15376 RVA: 0x001FACE6 File Offset: 0x001F8EE6
	public ListServicePrincipalsResponse ListServicePrincipals(ListServicePrincipalsRequest request)
	{
		return base.Channel.ListServicePrincipals(request);
	}

	// Token: 0x06003C11 RID: 15377 RVA: 0x001FACF4 File Offset: 0x001F8EF4
	public IAsyncResult BeginListServicePrincipals(ListServicePrincipalsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipals(request, callback, asyncState);
	}

	// Token: 0x06003C12 RID: 15378 RVA: 0x001FAD04 File Offset: 0x001F8F04
	public ListServicePrincipalsResponse EndListServicePrincipals(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipals(result);
	}

	// Token: 0x06003C13 RID: 15379 RVA: 0x001FAD12 File Offset: 0x001F8F12
	public NavigateServicePrincipalResultsResponse NavigateServicePrincipalResults(NavigateServicePrincipalResultsRequest request)
	{
		return base.Channel.NavigateServicePrincipalResults(request);
	}

	// Token: 0x06003C14 RID: 15380 RVA: 0x001FAD20 File Offset: 0x001F8F20
	public IAsyncResult BeginNavigateServicePrincipalResults(NavigateServicePrincipalResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateServicePrincipalResults(request, callback, asyncState);
	}

	// Token: 0x06003C15 RID: 15381 RVA: 0x001FAD30 File Offset: 0x001F8F30
	public NavigateServicePrincipalResultsResponse EndNavigateServicePrincipalResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateServicePrincipalResults(result);
	}

	// Token: 0x06003C16 RID: 15382 RVA: 0x001FAD3E File Offset: 0x001F8F3E
	public ListServicePrincipalCredentialsResponse ListServicePrincipalCredentials(ListServicePrincipalCredentialsRequest request)
	{
		return base.Channel.ListServicePrincipalCredentials(request);
	}

	// Token: 0x06003C17 RID: 15383 RVA: 0x001FAD4C File Offset: 0x001F8F4C
	public IAsyncResult BeginListServicePrincipalCredentials(ListServicePrincipalCredentialsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipalCredentials(request, callback, asyncState);
	}

	// Token: 0x06003C18 RID: 15384 RVA: 0x001FAD5C File Offset: 0x001F8F5C
	public ListServicePrincipalCredentialsResponse EndListServicePrincipalCredentials(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipalCredentials(result);
	}

	// Token: 0x06003C19 RID: 15385 RVA: 0x001FAD6A File Offset: 0x001F8F6A
	public ListServicePrincipalCredentialsByAppPrincipalIdResponse ListServicePrincipalCredentialsByAppPrincipalId(ListServicePrincipalCredentialsByAppPrincipalIdRequest request)
	{
		return base.Channel.ListServicePrincipalCredentialsByAppPrincipalId(request);
	}

	// Token: 0x06003C1A RID: 15386 RVA: 0x001FAD78 File Offset: 0x001F8F78
	public IAsyncResult BeginListServicePrincipalCredentialsByAppPrincipalId(ListServicePrincipalCredentialsByAppPrincipalIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipalCredentialsByAppPrincipalId(request, callback, asyncState);
	}

	// Token: 0x06003C1B RID: 15387 RVA: 0x001FAD88 File Offset: 0x001F8F88
	public ListServicePrincipalCredentialsByAppPrincipalIdResponse EndListServicePrincipalCredentialsByAppPrincipalId(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipalCredentialsByAppPrincipalId(result);
	}

	// Token: 0x06003C1C RID: 15388 RVA: 0x001FAD96 File Offset: 0x001F8F96
	public ListServicePrincipalCredentialsBySpnResponse ListServicePrincipalCredentialsBySpn(ListServicePrincipalCredentialsBySpnRequest request)
	{
		return base.Channel.ListServicePrincipalCredentialsBySpn(request);
	}

	// Token: 0x06003C1D RID: 15389 RVA: 0x001FADA4 File Offset: 0x001F8FA4
	public IAsyncResult BeginListServicePrincipalCredentialsBySpn(ListServicePrincipalCredentialsBySpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListServicePrincipalCredentialsBySpn(request, callback, asyncState);
	}

	// Token: 0x06003C1E RID: 15390 RVA: 0x001FADB4 File Offset: 0x001F8FB4
	public ListServicePrincipalCredentialsBySpnResponse EndListServicePrincipalCredentialsBySpn(IAsyncResult result)
	{
		return base.Channel.EndListServicePrincipalCredentialsBySpn(result);
	}

	// Token: 0x06003C1F RID: 15391 RVA: 0x001FADC2 File Offset: 0x001F8FC2
	public CreateDelegationEntryResponse CreateDelegationEntry(CreateDelegationEntryRequest request)
	{
		return base.Channel.CreateDelegationEntry(request);
	}

	// Token: 0x06003C20 RID: 15392 RVA: 0x001FADD0 File Offset: 0x001F8FD0
	public IAsyncResult BeginCreateDelegationEntry(CreateDelegationEntryRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCreateDelegationEntry(request, callback, asyncState);
	}

	// Token: 0x06003C21 RID: 15393 RVA: 0x001FADE0 File Offset: 0x001F8FE0
	public CreateDelegationEntryResponse EndCreateDelegationEntry(IAsyncResult result)
	{
		return base.Channel.EndCreateDelegationEntry(result);
	}

	// Token: 0x06003C22 RID: 15394 RVA: 0x001FADEE File Offset: 0x001F8FEE
	public Response DeleteDelegationEntry(DeleteDelegationEntryRequest request)
	{
		return base.Channel.DeleteDelegationEntry(request);
	}

	// Token: 0x06003C23 RID: 15395 RVA: 0x001FADFC File Offset: 0x001F8FFC
	public IAsyncResult BeginDeleteDelegationEntry(DeleteDelegationEntryRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginDeleteDelegationEntry(request, callback, asyncState);
	}

	// Token: 0x06003C24 RID: 15396 RVA: 0x001FAE0C File Offset: 0x001F900C
	public Response EndDeleteDelegationEntry(IAsyncResult result)
	{
		return base.Channel.EndDeleteDelegationEntry(result);
	}

	// Token: 0x06003C25 RID: 15397 RVA: 0x001FAE1A File Offset: 0x001F901A
	public Response UpdateDelegationEntry(UpdateDelegationEntryRequest request)
	{
		return base.Channel.UpdateDelegationEntry(request);
	}

	// Token: 0x06003C26 RID: 15398 RVA: 0x001FAE28 File Offset: 0x001F9028
	public IAsyncResult BeginUpdateDelegationEntry(UpdateDelegationEntryRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateDelegationEntry(request, callback, asyncState);
	}

	// Token: 0x06003C27 RID: 15399 RVA: 0x001FAE38 File Offset: 0x001F9038
	public Response EndUpdateDelegationEntry(IAsyncResult result)
	{
		return base.Channel.EndUpdateDelegationEntry(result);
	}

	// Token: 0x06003C28 RID: 15400 RVA: 0x001FAE46 File Offset: 0x001F9046
	public AddOrUpdateKeyGroupResponse AddOrUpdateKeyGroup(AddOrUpdateKeyGroupRequest request)
	{
		return base.Channel.AddOrUpdateKeyGroup(request);
	}

	// Token: 0x06003C29 RID: 15401 RVA: 0x001FAE54 File Offset: 0x001F9054
	public IAsyncResult BeginAddOrUpdateKeyGroup(AddOrUpdateKeyGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddOrUpdateKeyGroup(request, callback, asyncState);
	}

	// Token: 0x06003C2A RID: 15402 RVA: 0x001FAE64 File Offset: 0x001F9064
	public AddOrUpdateKeyGroupResponse EndAddOrUpdateKeyGroup(IAsyncResult result)
	{
		return base.Channel.EndAddOrUpdateKeyGroup(result);
	}

	// Token: 0x06003C2B RID: 15403 RVA: 0x001FAE72 File Offset: 0x001F9072
	public Response RemoveKeyGroup(RemoveKeyGroupRequest request)
	{
		return base.Channel.RemoveKeyGroup(request);
	}

	// Token: 0x06003C2C RID: 15404 RVA: 0x001FAE80 File Offset: 0x001F9080
	public IAsyncResult BeginRemoveKeyGroup(RemoveKeyGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveKeyGroup(request, callback, asyncState);
	}

	// Token: 0x06003C2D RID: 15405 RVA: 0x001FAE90 File Offset: 0x001F9090
	public Response EndRemoveKeyGroup(IAsyncResult result)
	{
		return base.Channel.EndRemoveKeyGroup(result);
	}

	// Token: 0x06003C2E RID: 15406 RVA: 0x001FAE9E File Offset: 0x001F909E
	public GetKeyGroupResponse GetKeyGroup(GetKeyGroupRequest request)
	{
		return base.Channel.GetKeyGroup(request);
	}

	// Token: 0x06003C2F RID: 15407 RVA: 0x001FAEAC File Offset: 0x001F90AC
	public IAsyncResult BeginGetKeyGroup(GetKeyGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetKeyGroup(request, callback, asyncState);
	}

	// Token: 0x06003C30 RID: 15408 RVA: 0x001FAEBC File Offset: 0x001F90BC
	public GetKeyGroupResponse EndGetKeyGroup(IAsyncResult result)
	{
		return base.Channel.EndGetKeyGroup(result);
	}

	// Token: 0x06003C31 RID: 15409 RVA: 0x001FAECA File Offset: 0x001F90CA
	public Response RemoveKeys(RemoveKeysRequest request)
	{
		return base.Channel.RemoveKeys(request);
	}

	// Token: 0x06003C32 RID: 15410 RVA: 0x001FAED8 File Offset: 0x001F90D8
	public IAsyncResult BeginRemoveKeys(RemoveKeysRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveKeys(request, callback, asyncState);
	}

	// Token: 0x06003C33 RID: 15411 RVA: 0x001FAEE8 File Offset: 0x001F90E8
	public Response EndRemoveKeys(IAsyncResult result)
	{
		return base.Channel.EndRemoveKeys(result);
	}

	// Token: 0x06003C34 RID: 15412 RVA: 0x001FAEF6 File Offset: 0x001F90F6
	public AddGroupResponse AddGroup(AddGroupRequest request)
	{
		return base.Channel.AddGroup(request);
	}

	// Token: 0x06003C35 RID: 15413 RVA: 0x001FAF04 File Offset: 0x001F9104
	public IAsyncResult BeginAddGroup(AddGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddGroup(request, callback, asyncState);
	}

	// Token: 0x06003C36 RID: 15414 RVA: 0x001FAF14 File Offset: 0x001F9114
	public AddGroupResponse EndAddGroup(IAsyncResult result)
	{
		return base.Channel.EndAddGroup(result);
	}

	// Token: 0x06003C37 RID: 15415 RVA: 0x001FAF22 File Offset: 0x001F9122
	public AddWellKnownGroupResponse AddWellKnownGroup(AddWellKnownGroupRequest request)
	{
		return base.Channel.AddWellKnownGroup(request);
	}

	// Token: 0x06003C38 RID: 15416 RVA: 0x001FAF30 File Offset: 0x001F9130
	public IAsyncResult BeginAddWellKnownGroup(AddWellKnownGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddWellKnownGroup(request, callback, asyncState);
	}

	// Token: 0x06003C39 RID: 15417 RVA: 0x001FAF40 File Offset: 0x001F9140
	public AddWellKnownGroupResponse EndAddWellKnownGroup(IAsyncResult result)
	{
		return base.Channel.EndAddWellKnownGroup(result);
	}

	// Token: 0x06003C3A RID: 15418 RVA: 0x001FAF4E File Offset: 0x001F914E
	public Response RemoveGroup(RemoveGroupRequest request)
	{
		return base.Channel.RemoveGroup(request);
	}

	// Token: 0x06003C3B RID: 15419 RVA: 0x001FAF5C File Offset: 0x001F915C
	public IAsyncResult BeginRemoveGroup(RemoveGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveGroup(request, callback, asyncState);
	}

	// Token: 0x06003C3C RID: 15420 RVA: 0x001FAF6C File Offset: 0x001F916C
	public Response EndRemoveGroup(IAsyncResult result)
	{
		return base.Channel.EndRemoveGroup(result);
	}

	// Token: 0x06003C3D RID: 15421 RVA: 0x001FAF7A File Offset: 0x001F917A
	public Response SetGroup(SetGroupRequest request)
	{
		return base.Channel.SetGroup(request);
	}

	// Token: 0x06003C3E RID: 15422 RVA: 0x001FAF88 File Offset: 0x001F9188
	public IAsyncResult BeginSetGroup(SetGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetGroup(request, callback, asyncState);
	}

	// Token: 0x06003C3F RID: 15423 RVA: 0x001FAF98 File Offset: 0x001F9198
	public Response EndSetGroup(IAsyncResult result)
	{
		return base.Channel.EndSetGroup(result);
	}

	// Token: 0x06003C40 RID: 15424 RVA: 0x001FAFA6 File Offset: 0x001F91A6
	public GetGroupResponse GetGroup(GetGroupRequest request)
	{
		return base.Channel.GetGroup(request);
	}

	// Token: 0x06003C41 RID: 15425 RVA: 0x001FAFB4 File Offset: 0x001F91B4
	public IAsyncResult BeginGetGroup(GetGroupRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroup(request, callback, asyncState);
	}

	// Token: 0x06003C42 RID: 15426 RVA: 0x001FAFC4 File Offset: 0x001F91C4
	public GetGroupResponse EndGetGroup(IAsyncResult result)
	{
		return base.Channel.EndGetGroup(result);
	}

	// Token: 0x06003C43 RID: 15427 RVA: 0x001FAFD2 File Offset: 0x001F91D2
	public ListGroupsResponse ListGroups(ListGroupsRequest request)
	{
		return base.Channel.ListGroups(request);
	}

	// Token: 0x06003C44 RID: 15428 RVA: 0x001FAFE0 File Offset: 0x001F91E0
	public IAsyncResult BeginListGroups(ListGroupsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListGroups(request, callback, asyncState);
	}

	// Token: 0x06003C45 RID: 15429 RVA: 0x001FAFF0 File Offset: 0x001F91F0
	public ListGroupsResponse EndListGroups(IAsyncResult result)
	{
		return base.Channel.EndListGroups(result);
	}

	// Token: 0x06003C46 RID: 15430 RVA: 0x001FAFFE File Offset: 0x001F91FE
	public NavigateGroupResultsResponse NavigateGroupResults(NavigateGroupResultsRequest request)
	{
		return base.Channel.NavigateGroupResults(request);
	}

	// Token: 0x06003C47 RID: 15431 RVA: 0x001FB00C File Offset: 0x001F920C
	public IAsyncResult BeginNavigateGroupResults(NavigateGroupResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateGroupResults(request, callback, asyncState);
	}

	// Token: 0x06003C48 RID: 15432 RVA: 0x001FB01C File Offset: 0x001F921C
	public NavigateGroupResultsResponse EndNavigateGroupResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateGroupResults(result);
	}

	// Token: 0x06003C49 RID: 15433 RVA: 0x001FB02A File Offset: 0x001F922A
	public Response AddGroupMembers(AddGroupMembersRequest request)
	{
		return base.Channel.AddGroupMembers(request);
	}

	// Token: 0x06003C4A RID: 15434 RVA: 0x001FB038 File Offset: 0x001F9238
	public IAsyncResult BeginAddGroupMembers(AddGroupMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddGroupMembers(request, callback, asyncState);
	}

	// Token: 0x06003C4B RID: 15435 RVA: 0x001FB048 File Offset: 0x001F9248
	public Response EndAddGroupMembers(IAsyncResult result)
	{
		return base.Channel.EndAddGroupMembers(result);
	}

	// Token: 0x06003C4C RID: 15436 RVA: 0x001FB056 File Offset: 0x001F9256
	public Response RemoveGroupMembers(RemoveGroupMembersRequest request)
	{
		return base.Channel.RemoveGroupMembers(request);
	}

	// Token: 0x06003C4D RID: 15437 RVA: 0x001FB064 File Offset: 0x001F9264
	public IAsyncResult BeginRemoveGroupMembers(RemoveGroupMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveGroupMembers(request, callback, asyncState);
	}

	// Token: 0x06003C4E RID: 15438 RVA: 0x001FB074 File Offset: 0x001F9274
	public Response EndRemoveGroupMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveGroupMembers(result);
	}

	// Token: 0x06003C4F RID: 15439 RVA: 0x001FB082 File Offset: 0x001F9282
	public ListGroupMembersResponse ListGroupMembers(ListGroupMembersRequest request)
	{
		return base.Channel.ListGroupMembers(request);
	}

	// Token: 0x06003C50 RID: 15440 RVA: 0x001FB090 File Offset: 0x001F9290
	public IAsyncResult BeginListGroupMembers(ListGroupMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListGroupMembers(request, callback, asyncState);
	}

	// Token: 0x06003C51 RID: 15441 RVA: 0x001FB0A0 File Offset: 0x001F92A0
	public ListGroupMembersResponse EndListGroupMembers(IAsyncResult result)
	{
		return base.Channel.EndListGroupMembers(result);
	}

	// Token: 0x06003C52 RID: 15442 RVA: 0x001FB0AE File Offset: 0x001F92AE
	public NavigateGroupMemberResultsResponse NavigateGroupMemberResults(NavigateGroupMemberResultsRequest request)
	{
		return base.Channel.NavigateGroupMemberResults(request);
	}

	// Token: 0x06003C53 RID: 15443 RVA: 0x001FB0BC File Offset: 0x001F92BC
	public IAsyncResult BeginNavigateGroupMemberResults(NavigateGroupMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateGroupMemberResults(request, callback, asyncState);
	}

	// Token: 0x06003C54 RID: 15444 RVA: 0x001FB0CC File Offset: 0x001F92CC
	public NavigateGroupMemberResultsResponse EndNavigateGroupMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateGroupMemberResults(result);
	}

	// Token: 0x06003C55 RID: 15445 RVA: 0x001FB0DA File Offset: 0x001F92DA
	public ListGroupReferencesResponse ListGroupReferences(ListGroupReferencesRequest request)
	{
		return base.Channel.ListGroupReferences(request);
	}

	// Token: 0x06003C56 RID: 15446 RVA: 0x001FB0E8 File Offset: 0x001F92E8
	public IAsyncResult BeginListGroupReferences(ListGroupReferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListGroupReferences(request, callback, asyncState);
	}

	// Token: 0x06003C57 RID: 15447 RVA: 0x001FB0F8 File Offset: 0x001F92F8
	public ListGroupReferencesResponse EndListGroupReferences(IAsyncResult result)
	{
		return base.Channel.EndListGroupReferences(result);
	}

	// Token: 0x06003C58 RID: 15448 RVA: 0x001FB106 File Offset: 0x001F9306
	public NavigateGroupReferenceResultsResponse NavigateGroupReferenceResults(NavigateGroupReferenceResultsRequest request)
	{
		return base.Channel.NavigateGroupReferenceResults(request);
	}

	// Token: 0x06003C59 RID: 15449 RVA: 0x001FB114 File Offset: 0x001F9314
	public IAsyncResult BeginNavigateGroupReferenceResults(NavigateGroupReferenceResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateGroupReferenceResults(request, callback, asyncState);
	}

	// Token: 0x06003C5A RID: 15450 RVA: 0x001FB124 File Offset: 0x001F9324
	public NavigateGroupReferenceResultsResponse EndNavigateGroupReferenceResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateGroupReferenceResults(result);
	}

	// Token: 0x06003C5B RID: 15451 RVA: 0x001FB132 File Offset: 0x001F9332
	public GetGroupErrorsResponse GetGroupErrors(GetGroupErrorsRequest request)
	{
		return base.Channel.GetGroupErrors(request);
	}

	// Token: 0x06003C5C RID: 15452 RVA: 0x001FB140 File Offset: 0x001F9340
	public IAsyncResult BeginGetGroupErrors(GetGroupErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroupErrors(request, callback, asyncState);
	}

	// Token: 0x06003C5D RID: 15453 RVA: 0x001FB150 File Offset: 0x001F9350
	public GetGroupErrorsResponse EndGetGroupErrors(IAsyncResult result)
	{
		return base.Channel.EndGetGroupErrors(result);
	}

	// Token: 0x06003C5E RID: 15454 RVA: 0x001FB15E File Offset: 0x001F935E
	public Response RetryGroupProvisioning(RetryGroupProvisioningRequest request)
	{
		return base.Channel.RetryGroupProvisioning(request);
	}

	// Token: 0x06003C5F RID: 15455 RVA: 0x001FB16C File Offset: 0x001F936C
	public IAsyncResult BeginRetryGroupProvisioning(RetryGroupProvisioningRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRetryGroupProvisioning(request, callback, asyncState);
	}

	// Token: 0x06003C60 RID: 15456 RVA: 0x001FB17C File Offset: 0x001F937C
	public Response EndRetryGroupProvisioning(IAsyncResult result)
	{
		return base.Channel.EndRetryGroupProvisioning(result);
	}

	// Token: 0x06003C61 RID: 15457 RVA: 0x001FB18A File Offset: 0x001F938A
	public GetGroupMembershipForPrincipalResponse GetGroupMembershipForPrincipal(GetGroupMembershipForPrincipalRequest request)
	{
		return base.Channel.GetGroupMembershipForPrincipal(request);
	}

	// Token: 0x06003C62 RID: 15458 RVA: 0x001FB198 File Offset: 0x001F9398
	public IAsyncResult BeginGetGroupMembershipForPrincipal(GetGroupMembershipForPrincipalRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroupMembershipForPrincipal(request, callback, asyncState);
	}

	// Token: 0x06003C63 RID: 15459 RVA: 0x001FB1A8 File Offset: 0x001F93A8
	public GetGroupMembershipForPrincipalResponse EndGetGroupMembershipForPrincipal(IAsyncResult result)
	{
		return base.Channel.EndGetGroupMembershipForPrincipal(result);
	}

	// Token: 0x06003C64 RID: 15460 RVA: 0x001FB1B6 File Offset: 0x001F93B6
	public GetConfigurationSettingsResponse GetConfigurationSettings(GetConfigurationSettingsRequest request)
	{
		return base.Channel.GetConfigurationSettings(request);
	}

	// Token: 0x06003C65 RID: 15461 RVA: 0x001FB1C4 File Offset: 0x001F93C4
	public IAsyncResult BeginGetConfigurationSettings(GetConfigurationSettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetConfigurationSettings(request, callback, asyncState);
	}

	// Token: 0x06003C66 RID: 15462 RVA: 0x001FB1D4 File Offset: 0x001F93D4
	public GetConfigurationSettingsResponse EndGetConfigurationSettings(IAsyncResult result)
	{
		return base.Channel.EndGetConfigurationSettings(result);
	}

	// Token: 0x06003C67 RID: 15463 RVA: 0x001FB1E2 File Offset: 0x001F93E2
	public GetUsageLocationsResponse GetUsageLocations(GetUsageLocationsRequest request)
	{
		return base.Channel.GetUsageLocations(request);
	}

	// Token: 0x06003C68 RID: 15464 RVA: 0x001FB1F0 File Offset: 0x001F93F0
	public IAsyncResult BeginGetUsageLocations(GetUsageLocationsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUsageLocations(request, callback, asyncState);
	}

	// Token: 0x06003C69 RID: 15465 RVA: 0x001FB200 File Offset: 0x001F9400
	public GetUsageLocationsResponse EndGetUsageLocations(IAsyncResult result)
	{
		return base.Channel.EndGetUsageLocations(result);
	}

	// Token: 0x06003C6A RID: 15466 RVA: 0x001FB20E File Offset: 0x001F940E
	public ListPartitionIdsResponse ListPartitionIds(ListPartitionIdsRequest request)
	{
		return base.Channel.ListPartitionIds(request);
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x001FB21C File Offset: 0x001F941C
	public IAsyncResult BeginListPartitionIds(ListPartitionIdsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListPartitionIds(request, callback, asyncState);
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x001FB22C File Offset: 0x001F942C
	public ListPartitionIdsResponse EndListPartitionIds(IAsyncResult result)
	{
		return base.Channel.EndListPartitionIds(result);
	}

	// Token: 0x06003C6D RID: 15469 RVA: 0x001FB23A File Offset: 0x001F943A
	public GetRoleResponse GetRole(GetRoleRequest request)
	{
		return base.Channel.GetRole(request);
	}

	// Token: 0x06003C6E RID: 15470 RVA: 0x001FB248 File Offset: 0x001F9448
	public IAsyncResult BeginGetRole(GetRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRole(request, callback, asyncState);
	}

	// Token: 0x06003C6F RID: 15471 RVA: 0x001FB258 File Offset: 0x001F9458
	public GetRoleResponse EndGetRole(IAsyncResult result)
	{
		return base.Channel.EndGetRole(result);
	}

	// Token: 0x06003C70 RID: 15472 RVA: 0x001FB266 File Offset: 0x001F9466
	public GetRoleByNameResponse GetRoleByName(GetRoleByNameRequest request)
	{
		return base.Channel.GetRoleByName(request);
	}

	// Token: 0x06003C71 RID: 15473 RVA: 0x001FB274 File Offset: 0x001F9474
	public IAsyncResult BeginGetRoleByName(GetRoleByNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRoleByName(request, callback, asyncState);
	}

	// Token: 0x06003C72 RID: 15474 RVA: 0x001FB284 File Offset: 0x001F9484
	public GetRoleByNameResponse EndGetRoleByName(IAsyncResult result)
	{
		return base.Channel.EndGetRoleByName(result);
	}

	// Token: 0x06003C73 RID: 15475 RVA: 0x001FB292 File Offset: 0x001F9492
	public ListRolesResponse ListRoles(Request request)
	{
		return base.Channel.ListRoles(request);
	}

	// Token: 0x06003C74 RID: 15476 RVA: 0x001FB2A0 File Offset: 0x001F94A0
	public IAsyncResult BeginListRoles(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRoles(request, callback, asyncState);
	}

	// Token: 0x06003C75 RID: 15477 RVA: 0x001FB2B0 File Offset: 0x001F94B0
	public ListRolesResponse EndListRoles(IAsyncResult result)
	{
		return base.Channel.EndListRoles(result);
	}

	// Token: 0x06003C76 RID: 15478 RVA: 0x001FB2BE File Offset: 0x001F94BE
	public ListRolesForUserResponse ListRolesForUser(ListRolesForUserRequest request)
	{
		return base.Channel.ListRolesForUser(request);
	}

	// Token: 0x06003C77 RID: 15479 RVA: 0x001FB2CC File Offset: 0x001F94CC
	public IAsyncResult BeginListRolesForUser(ListRolesForUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRolesForUser(request, callback, asyncState);
	}

	// Token: 0x06003C78 RID: 15480 RVA: 0x001FB2DC File Offset: 0x001F94DC
	public ListRolesForUserResponse EndListRolesForUser(IAsyncResult result)
	{
		return base.Channel.EndListRolesForUser(result);
	}

	// Token: 0x06003C79 RID: 15481 RVA: 0x001FB2EA File Offset: 0x001F94EA
	public ListRolesForUserByUpnResponse ListRolesForUserByUpn(ListRolesForUserByUpnRequest request)
	{
		return base.Channel.ListRolesForUserByUpn(request);
	}

	// Token: 0x06003C7A RID: 15482 RVA: 0x001FB2F8 File Offset: 0x001F94F8
	public IAsyncResult BeginListRolesForUserByUpn(ListRolesForUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRolesForUserByUpn(request, callback, asyncState);
	}

	// Token: 0x06003C7B RID: 15483 RVA: 0x001FB308 File Offset: 0x001F9508
	public ListRolesForUserByUpnResponse EndListRolesForUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndListRolesForUserByUpn(result);
	}

	// Token: 0x06003C7C RID: 15484 RVA: 0x001FB316 File Offset: 0x001F9516
	public ListRolesForCurrentUserResponse ListRolesForCurrentUser(Request request)
	{
		return base.Channel.ListRolesForCurrentUser(request);
	}

	// Token: 0x06003C7D RID: 15485 RVA: 0x001FB324 File Offset: 0x001F9524
	public IAsyncResult BeginListRolesForCurrentUser(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRolesForCurrentUser(request, callback, asyncState);
	}

	// Token: 0x06003C7E RID: 15486 RVA: 0x001FB334 File Offset: 0x001F9534
	public ListRolesForCurrentUserResponse EndListRolesForCurrentUser(IAsyncResult result)
	{
		return base.Channel.EndListRolesForCurrentUser(result);
	}

	// Token: 0x06003C7F RID: 15487 RVA: 0x001FB342 File Offset: 0x001F9542
	public ListTasksForCurrentUserResponse ListTasksForCurrentUser(Request request)
	{
		return base.Channel.ListTasksForCurrentUser(request);
	}

	// Token: 0x06003C80 RID: 15488 RVA: 0x001FB350 File Offset: 0x001F9550
	public IAsyncResult BeginListTasksForCurrentUser(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListTasksForCurrentUser(request, callback, asyncState);
	}

	// Token: 0x06003C81 RID: 15489 RVA: 0x001FB360 File Offset: 0x001F9560
	public ListTasksForCurrentUserResponse EndListTasksForCurrentUser(IAsyncResult result)
	{
		return base.Channel.EndListTasksForCurrentUser(result);
	}

	// Token: 0x06003C82 RID: 15490 RVA: 0x001FB36E File Offset: 0x001F956E
	public ListTasksForCurrentUser2Response ListTasksForCurrentUser2(Request request)
	{
		return base.Channel.ListTasksForCurrentUser2(request);
	}

	// Token: 0x06003C83 RID: 15491 RVA: 0x001FB37C File Offset: 0x001F957C
	public IAsyncResult BeginListTasksForCurrentUser2(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListTasksForCurrentUser2(request, callback, asyncState);
	}

	// Token: 0x06003C84 RID: 15492 RVA: 0x001FB38C File Offset: 0x001F958C
	public ListTasksForCurrentUser2Response EndListTasksForCurrentUser2(IAsyncResult result)
	{
		return base.Channel.EndListTasksForCurrentUser2(result);
	}

	// Token: 0x06003C85 RID: 15493 RVA: 0x001FB39A File Offset: 0x001F959A
	public CheckAccessResponse CheckAccess(CheckAccessRequest request)
	{
		return base.Channel.CheckAccess(request);
	}

	// Token: 0x06003C86 RID: 15494 RVA: 0x001FB3A8 File Offset: 0x001F95A8
	public IAsyncResult BeginCheckAccess(CheckAccessRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCheckAccess(request, callback, asyncState);
	}

	// Token: 0x06003C87 RID: 15495 RVA: 0x001FB3B8 File Offset: 0x001F95B8
	public CheckAccessResponse EndCheckAccess(IAsyncResult result)
	{
		return base.Channel.EndCheckAccess(result);
	}

	// Token: 0x06003C88 RID: 15496 RVA: 0x001FB3C6 File Offset: 0x001F95C6
	public Response AddRoleMembers(AddRoleMembersRequest request)
	{
		return base.Channel.AddRoleMembers(request);
	}

	// Token: 0x06003C89 RID: 15497 RVA: 0x001FB3D4 File Offset: 0x001F95D4
	public IAsyncResult BeginAddRoleMembers(AddRoleMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddRoleMembers(request, callback, asyncState);
	}

	// Token: 0x06003C8A RID: 15498 RVA: 0x001FB3E4 File Offset: 0x001F95E4
	public Response EndAddRoleMembers(IAsyncResult result)
	{
		return base.Channel.EndAddRoleMembers(result);
	}

	// Token: 0x06003C8B RID: 15499 RVA: 0x001FB3F2 File Offset: 0x001F95F2
	public Response AddRoleMembersByRoleName(AddRoleMembersByRoleNameRequest request)
	{
		return base.Channel.AddRoleMembersByRoleName(request);
	}

	// Token: 0x06003C8C RID: 15500 RVA: 0x001FB400 File Offset: 0x001F9600
	public IAsyncResult BeginAddRoleMembersByRoleName(AddRoleMembersByRoleNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddRoleMembersByRoleName(request, callback, asyncState);
	}

	// Token: 0x06003C8D RID: 15501 RVA: 0x001FB410 File Offset: 0x001F9610
	public Response EndAddRoleMembersByRoleName(IAsyncResult result)
	{
		return base.Channel.EndAddRoleMembersByRoleName(result);
	}

	// Token: 0x06003C8E RID: 15502 RVA: 0x001FB41E File Offset: 0x001F961E
	public Response RemoveRoleMembers(RemoveRoleMembersRequest request)
	{
		return base.Channel.RemoveRoleMembers(request);
	}

	// Token: 0x06003C8F RID: 15503 RVA: 0x001FB42C File Offset: 0x001F962C
	public IAsyncResult BeginRemoveRoleMembers(RemoveRoleMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveRoleMembers(request, callback, asyncState);
	}

	// Token: 0x06003C90 RID: 15504 RVA: 0x001FB43C File Offset: 0x001F963C
	public Response EndRemoveRoleMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveRoleMembers(result);
	}

	// Token: 0x06003C91 RID: 15505 RVA: 0x001FB44A File Offset: 0x001F964A
	public Response RemoveRoleMembersByRoleName(RemoveRoleMembersByRoleNameRequest request)
	{
		return base.Channel.RemoveRoleMembersByRoleName(request);
	}

	// Token: 0x06003C92 RID: 15506 RVA: 0x001FB458 File Offset: 0x001F9658
	public IAsyncResult BeginRemoveRoleMembersByRoleName(RemoveRoleMembersByRoleNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveRoleMembersByRoleName(request, callback, asyncState);
	}

	// Token: 0x06003C93 RID: 15507 RVA: 0x001FB468 File Offset: 0x001F9668
	public Response EndRemoveRoleMembersByRoleName(IAsyncResult result)
	{
		return base.Channel.EndRemoveRoleMembersByRoleName(result);
	}

	// Token: 0x06003C94 RID: 15508 RVA: 0x001FB476 File Offset: 0x001F9676
	public ListRoleMembersResponse ListRoleMembers(ListRoleMembersRequest request)
	{
		return base.Channel.ListRoleMembers(request);
	}

	// Token: 0x06003C95 RID: 15509 RVA: 0x001FB484 File Offset: 0x001F9684
	public IAsyncResult BeginListRoleMembers(ListRoleMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRoleMembers(request, callback, asyncState);
	}

	// Token: 0x06003C96 RID: 15510 RVA: 0x001FB494 File Offset: 0x001F9694
	public ListRoleMembersResponse EndListRoleMembers(IAsyncResult result)
	{
		return base.Channel.EndListRoleMembers(result);
	}

	// Token: 0x06003C97 RID: 15511 RVA: 0x001FB4A2 File Offset: 0x001F96A2
	public NavigateRoleMemberResultsResponse NavigateRoleMemberResults(NavigateRoleMemberResultsRequest request)
	{
		return base.Channel.NavigateRoleMemberResults(request);
	}

	// Token: 0x06003C98 RID: 15512 RVA: 0x001FB4B0 File Offset: 0x001F96B0
	public IAsyncResult BeginNavigateRoleMemberResults(NavigateRoleMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateRoleMemberResults(request, callback, asyncState);
	}

	// Token: 0x06003C99 RID: 15513 RVA: 0x001FB4C0 File Offset: 0x001F96C0
	public NavigateRoleMemberResultsResponse EndNavigateRoleMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateRoleMemberResults(result);
	}

	// Token: 0x06003C9A RID: 15514 RVA: 0x001FB4CE File Offset: 0x001F96CE
	public Response AddForeignGroupToRole(AddForeignGroupToRoleRequest request)
	{
		return base.Channel.AddForeignGroupToRole(request);
	}

	// Token: 0x06003C9B RID: 15515 RVA: 0x001FB4DC File Offset: 0x001F96DC
	public IAsyncResult BeginAddForeignGroupToRole(AddForeignGroupToRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddForeignGroupToRole(request, callback, asyncState);
	}

	// Token: 0x06003C9C RID: 15516 RVA: 0x001FB4EC File Offset: 0x001F96EC
	public Response EndAddForeignGroupToRole(IAsyncResult result)
	{
		return base.Channel.EndAddForeignGroupToRole(result);
	}

	// Token: 0x06003C9D RID: 15517 RVA: 0x001FB4FA File Offset: 0x001F96FA
	public Response RemoveForeignGroupFromRole(RemoveForeignGroupFromRoleRequest request)
	{
		return base.Channel.RemoveForeignGroupFromRole(request);
	}

	// Token: 0x06003C9E RID: 15518 RVA: 0x001FB508 File Offset: 0x001F9708
	public IAsyncResult BeginRemoveForeignGroupFromRole(RemoveForeignGroupFromRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveForeignGroupFromRole(request, callback, asyncState);
	}

	// Token: 0x06003C9F RID: 15519 RVA: 0x001FB518 File Offset: 0x001F9718
	public Response EndRemoveForeignGroupFromRole(IAsyncResult result)
	{
		return base.Channel.EndRemoveForeignGroupFromRole(result);
	}

	// Token: 0x06003CA0 RID: 15520 RVA: 0x001FB526 File Offset: 0x001F9726
	public Response AddRoleScopedMembers(AddRoleScopedMembersRequest request)
	{
		return base.Channel.AddRoleScopedMembers(request);
	}

	// Token: 0x06003CA1 RID: 15521 RVA: 0x001FB534 File Offset: 0x001F9734
	public IAsyncResult BeginAddRoleScopedMembers(AddRoleScopedMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddRoleScopedMembers(request, callback, asyncState);
	}

	// Token: 0x06003CA2 RID: 15522 RVA: 0x001FB544 File Offset: 0x001F9744
	public Response EndAddRoleScopedMembers(IAsyncResult result)
	{
		return base.Channel.EndAddRoleScopedMembers(result);
	}

	// Token: 0x06003CA3 RID: 15523 RVA: 0x001FB552 File Offset: 0x001F9752
	public Response RemoveRoleScopedMembers(RemoveRoleScopedMembersRequest request)
	{
		return base.Channel.RemoveRoleScopedMembers(request);
	}

	// Token: 0x06003CA4 RID: 15524 RVA: 0x001FB560 File Offset: 0x001F9760
	public IAsyncResult BeginRemoveRoleScopedMembers(RemoveRoleScopedMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveRoleScopedMembers(request, callback, asyncState);
	}

	// Token: 0x06003CA5 RID: 15525 RVA: 0x001FB570 File Offset: 0x001F9770
	public Response EndRemoveRoleScopedMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveRoleScopedMembers(result);
	}

	// Token: 0x06003CA6 RID: 15526 RVA: 0x001FB57E File Offset: 0x001F977E
	public ListRoleScopedMembersResponse ListRoleScopedMembers(ListRoleScopedMembersRequest request)
	{
		return base.Channel.ListRoleScopedMembers(request);
	}

	// Token: 0x06003CA7 RID: 15527 RVA: 0x001FB58C File Offset: 0x001F978C
	public IAsyncResult BeginListRoleScopedMembers(ListRoleScopedMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListRoleScopedMembers(request, callback, asyncState);
	}

	// Token: 0x06003CA8 RID: 15528 RVA: 0x001FB59C File Offset: 0x001F979C
	public ListRoleScopedMembersResponse EndListRoleScopedMembers(IAsyncResult result)
	{
		return base.Channel.EndListRoleScopedMembers(result);
	}

	// Token: 0x06003CA9 RID: 15529 RVA: 0x001FB5AA File Offset: 0x001F97AA
	public NavigateRoleScopedMemberResultsResponse NavigateRoleScopedMemberResults(NavigateRoleScopedMemberResultsRequest request)
	{
		return base.Channel.NavigateRoleScopedMemberResults(request);
	}

	// Token: 0x06003CAA RID: 15530 RVA: 0x001FB5B8 File Offset: 0x001F97B8
	public IAsyncResult BeginNavigateRoleScopedMemberResults(NavigateRoleScopedMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateRoleScopedMemberResults(request, callback, asyncState);
	}

	// Token: 0x06003CAB RID: 15531 RVA: 0x001FB5C8 File Offset: 0x001F97C8
	public NavigateRoleScopedMemberResultsResponse EndNavigateRoleScopedMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateRoleScopedMemberResults(result);
	}

	// Token: 0x06003CAC RID: 15532 RVA: 0x001FB5D6 File Offset: 0x001F97D6
	public AddUserResponse AddUser(AddUserRequest request)
	{
		return base.Channel.AddUser(request);
	}

	// Token: 0x06003CAD RID: 15533 RVA: 0x001FB5E4 File Offset: 0x001F97E4
	public IAsyncResult BeginAddUser(AddUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUser(request, callback, asyncState);
	}

	// Token: 0x06003CAE RID: 15534 RVA: 0x001FB5F4 File Offset: 0x001F97F4
	public AddUserResponse EndAddUser(IAsyncResult result)
	{
		return base.Channel.EndAddUser(result);
	}

	// Token: 0x06003CAF RID: 15535 RVA: 0x001FB602 File Offset: 0x001F9802
	public AddUser2Response AddUser2(AddUser2Request request)
	{
		return base.Channel.AddUser2(request);
	}

	// Token: 0x06003CB0 RID: 15536 RVA: 0x001FB610 File Offset: 0x001F9810
	public IAsyncResult BeginAddUser2(AddUser2Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUser2(request, callback, asyncState);
	}

	// Token: 0x06003CB1 RID: 15537 RVA: 0x001FB620 File Offset: 0x001F9820
	public AddUser2Response EndAddUser2(IAsyncResult result)
	{
		return base.Channel.EndAddUser2(result);
	}

	// Token: 0x06003CB2 RID: 15538 RVA: 0x001FB62E File Offset: 0x001F982E
	public Response RemoveUser(RemoveUserRequest request)
	{
		return base.Channel.RemoveUser(request);
	}

	// Token: 0x06003CB3 RID: 15539 RVA: 0x001FB63C File Offset: 0x001F983C
	public IAsyncResult BeginRemoveUser(RemoveUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUser(request, callback, asyncState);
	}

	// Token: 0x06003CB4 RID: 15540 RVA: 0x001FB64C File Offset: 0x001F984C
	public Response EndRemoveUser(IAsyncResult result)
	{
		return base.Channel.EndRemoveUser(result);
	}

	// Token: 0x06003CB5 RID: 15541 RVA: 0x001FB65A File Offset: 0x001F985A
	public Response RemoveUserByUpn(RemoveUserByUpnRequest request)
	{
		return base.Channel.RemoveUserByUpn(request);
	}

	// Token: 0x06003CB6 RID: 15542 RVA: 0x001FB668 File Offset: 0x001F9868
	public IAsyncResult BeginRemoveUserByUpn(RemoveUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveUserByUpn(request, callback, asyncState);
	}

	// Token: 0x06003CB7 RID: 15543 RVA: 0x001FB678 File Offset: 0x001F9878
	public Response EndRemoveUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndRemoveUserByUpn(result);
	}

	// Token: 0x06003CB8 RID: 15544 RVA: 0x001FB686 File Offset: 0x001F9886
	public Response SetUser(SetUserRequest request)
	{
		return base.Channel.SetUser(request);
	}

	// Token: 0x06003CB9 RID: 15545 RVA: 0x001FB694 File Offset: 0x001F9894
	public IAsyncResult BeginSetUser(SetUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUser(request, callback, asyncState);
	}

	// Token: 0x06003CBA RID: 15546 RVA: 0x001FB6A4 File Offset: 0x001F98A4
	public Response EndSetUser(IAsyncResult result)
	{
		return base.Channel.EndSetUser(result);
	}

	// Token: 0x06003CBB RID: 15547 RVA: 0x001FB6B2 File Offset: 0x001F98B2
	public ChangeUserPrincipalNameResponse ChangeUserPrincipalName(ChangeUserPrincipalNameRequest request)
	{
		return base.Channel.ChangeUserPrincipalName(request);
	}

	// Token: 0x06003CBC RID: 15548 RVA: 0x001FB6C0 File Offset: 0x001F98C0
	public IAsyncResult BeginChangeUserPrincipalName(ChangeUserPrincipalNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginChangeUserPrincipalName(request, callback, asyncState);
	}

	// Token: 0x06003CBD RID: 15549 RVA: 0x001FB6D0 File Offset: 0x001F98D0
	public ChangeUserPrincipalNameResponse EndChangeUserPrincipalName(IAsyncResult result)
	{
		return base.Channel.EndChangeUserPrincipalName(result);
	}

	// Token: 0x06003CBE RID: 15550 RVA: 0x001FB6DE File Offset: 0x001F98DE
	public ChangeUserPrincipalNameByUpnResponse ChangeUserPrincipalNameByUpn(ChangeUserPrincipalNameByUpnRequest request)
	{
		return base.Channel.ChangeUserPrincipalNameByUpn(request);
	}

	// Token: 0x06003CBF RID: 15551 RVA: 0x001FB6EC File Offset: 0x001F98EC
	public IAsyncResult BeginChangeUserPrincipalNameByUpn(ChangeUserPrincipalNameByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginChangeUserPrincipalNameByUpn(request, callback, asyncState);
	}

	// Token: 0x06003CC0 RID: 15552 RVA: 0x001FB6FC File Offset: 0x001F98FC
	public ChangeUserPrincipalNameByUpnResponse EndChangeUserPrincipalNameByUpn(IAsyncResult result)
	{
		return base.Channel.EndChangeUserPrincipalNameByUpn(result);
	}

	// Token: 0x06003CC1 RID: 15553 RVA: 0x001FB70A File Offset: 0x001F990A
	public Response ChangeUserPassword(ChangeUserPasswordRequest request)
	{
		return base.Channel.ChangeUserPassword(request);
	}

	// Token: 0x06003CC2 RID: 15554 RVA: 0x001FB718 File Offset: 0x001F9918
	public IAsyncResult BeginChangeUserPassword(ChangeUserPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginChangeUserPassword(request, callback, asyncState);
	}

	// Token: 0x06003CC3 RID: 15555 RVA: 0x001FB728 File Offset: 0x001F9928
	public Response EndChangeUserPassword(IAsyncResult result)
	{
		return base.Channel.EndChangeUserPassword(result);
	}

	// Token: 0x06003CC4 RID: 15556 RVA: 0x001FB736 File Offset: 0x001F9936
	public ResetUserPasswordResponse ResetUserPassword(ResetUserPasswordRequest request)
	{
		return base.Channel.ResetUserPassword(request);
	}

	// Token: 0x06003CC5 RID: 15557 RVA: 0x001FB744 File Offset: 0x001F9944
	public IAsyncResult BeginResetUserPassword(ResetUserPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginResetUserPassword(request, callback, asyncState);
	}

	// Token: 0x06003CC6 RID: 15558 RVA: 0x001FB754 File Offset: 0x001F9954
	public ResetUserPasswordResponse EndResetUserPassword(IAsyncResult result)
	{
		return base.Channel.EndResetUserPassword(result);
	}

	// Token: 0x06003CC7 RID: 15559 RVA: 0x001FB762 File Offset: 0x001F9962
	public ResetUserPasswordByUpnResponse ResetUserPasswordByUpn(ResetUserPasswordByUpnRequest request)
	{
		return base.Channel.ResetUserPasswordByUpn(request);
	}

	// Token: 0x06003CC8 RID: 15560 RVA: 0x001FB770 File Offset: 0x001F9970
	public IAsyncResult BeginResetUserPasswordByUpn(ResetUserPasswordByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginResetUserPasswordByUpn(request, callback, asyncState);
	}

	// Token: 0x06003CC9 RID: 15561 RVA: 0x001FB780 File Offset: 0x001F9980
	public ResetUserPasswordByUpnResponse EndResetUserPasswordByUpn(IAsyncResult result)
	{
		return base.Channel.EndResetUserPasswordByUpn(result);
	}

	// Token: 0x06003CCA RID: 15562 RVA: 0x001FB78E File Offset: 0x001F998E
	public GetUserResponse GetUser(GetUserRequest request)
	{
		return base.Channel.GetUser(request);
	}

	// Token: 0x06003CCB RID: 15563 RVA: 0x001FB79C File Offset: 0x001F999C
	public IAsyncResult BeginGetUser(GetUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUser(request, callback, asyncState);
	}

	// Token: 0x06003CCC RID: 15564 RVA: 0x001FB7AC File Offset: 0x001F99AC
	public GetUserResponse EndGetUser(IAsyncResult result)
	{
		return base.Channel.EndGetUser(result);
	}

	// Token: 0x06003CCD RID: 15565 RVA: 0x001FB7BA File Offset: 0x001F99BA
	public GetUserByUpnResponse GetUserByUpn(GetUserByUpnRequest request)
	{
		return base.Channel.GetUserByUpn(request);
	}

	// Token: 0x06003CCE RID: 15566 RVA: 0x001FB7C8 File Offset: 0x001F99C8
	public IAsyncResult BeginGetUserByUpn(GetUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserByUpn(request, callback, asyncState);
	}

	// Token: 0x06003CCF RID: 15567 RVA: 0x001FB7D8 File Offset: 0x001F99D8
	public GetUserByUpnResponse EndGetUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndGetUserByUpn(result);
	}

	// Token: 0x06003CD0 RID: 15568 RVA: 0x001FB7E6 File Offset: 0x001F99E6
	public GetUserByUpnForStrongAuthenticationResponse GetUserByUpnForStrongAuthentication(GetUserByUpnForStrongAuthenticationRequest request)
	{
		return base.Channel.GetUserByUpnForStrongAuthentication(request);
	}

	// Token: 0x06003CD1 RID: 15569 RVA: 0x001FB7F4 File Offset: 0x001F99F4
	public IAsyncResult BeginGetUserByUpnForStrongAuthentication(GetUserByUpnForStrongAuthenticationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserByUpnForStrongAuthentication(request, callback, asyncState);
	}

	// Token: 0x06003CD2 RID: 15570 RVA: 0x001FB804 File Offset: 0x001F9A04
	public GetUserByUpnForStrongAuthenticationResponse EndGetUserByUpnForStrongAuthentication(IAsyncResult result)
	{
		return base.Channel.EndGetUserByUpnForStrongAuthentication(result);
	}

	// Token: 0x06003CD3 RID: 15571 RVA: 0x001FB812 File Offset: 0x001F9A12
	public ActivateUserResponse ActivateUser(ActivateUserRequest request)
	{
		return base.Channel.ActivateUser(request);
	}

	// Token: 0x06003CD4 RID: 15572 RVA: 0x001FB820 File Offset: 0x001F9A20
	public IAsyncResult BeginActivateUser(ActivateUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginActivateUser(request, callback, asyncState);
	}

	// Token: 0x06003CD5 RID: 15573 RVA: 0x001FB830 File Offset: 0x001F9A30
	public ActivateUserResponse EndActivateUser(IAsyncResult result)
	{
		return base.Channel.EndActivateUser(result);
	}

	// Token: 0x06003CD6 RID: 15574 RVA: 0x001FB83E File Offset: 0x001F9A3E
	public GetUserByLiveIdResponse GetUserByLiveId(GetUserByLiveIdRequest request)
	{
		return base.Channel.GetUserByLiveId(request);
	}

	// Token: 0x06003CD7 RID: 15575 RVA: 0x001FB84C File Offset: 0x001F9A4C
	public IAsyncResult BeginGetUserByLiveId(GetUserByLiveIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserByLiveId(request, callback, asyncState);
	}

	// Token: 0x06003CD8 RID: 15576 RVA: 0x001FB85C File Offset: 0x001F9A5C
	public GetUserByLiveIdResponse EndGetUserByLiveId(IAsyncResult result)
	{
		return base.Channel.EndGetUserByLiveId(result);
	}

	// Token: 0x06003CD9 RID: 15577 RVA: 0x001FB86A File Offset: 0x001F9A6A
	public ListUsersResponse ListUsers(ListUsersRequest request)
	{
		return base.Channel.ListUsers(request);
	}

	// Token: 0x06003CDA RID: 15578 RVA: 0x001FB878 File Offset: 0x001F9A78
	public IAsyncResult BeginListUsers(ListUsersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUsers(request, callback, asyncState);
	}

	// Token: 0x06003CDB RID: 15579 RVA: 0x001FB888 File Offset: 0x001F9A88
	public ListUsersResponse EndListUsers(IAsyncResult result)
	{
		return base.Channel.EndListUsers(result);
	}

	// Token: 0x06003CDC RID: 15580 RVA: 0x001FB896 File Offset: 0x001F9A96
	public ListUsersByStrongAuthenticationResponse ListUsersByStrongAuthentication(ListUsersByStrongAuthenticationRequest request)
	{
		return base.Channel.ListUsersByStrongAuthentication(request);
	}

	// Token: 0x06003CDD RID: 15581 RVA: 0x001FB8A4 File Offset: 0x001F9AA4
	public IAsyncResult BeginListUsersByStrongAuthentication(ListUsersByStrongAuthenticationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUsersByStrongAuthentication(request, callback, asyncState);
	}

	// Token: 0x06003CDE RID: 15582 RVA: 0x001FB8B4 File Offset: 0x001F9AB4
	public ListUsersByStrongAuthenticationResponse EndListUsersByStrongAuthentication(IAsyncResult result)
	{
		return base.Channel.EndListUsersByStrongAuthentication(result);
	}

	// Token: 0x06003CDF RID: 15583 RVA: 0x001FB8C2 File Offset: 0x001F9AC2
	public ListUserReferencesResponse ListUserReferences(ListUserReferencesRequest request)
	{
		return base.Channel.ListUserReferences(request);
	}

	// Token: 0x06003CE0 RID: 15584 RVA: 0x001FB8D0 File Offset: 0x001F9AD0
	public IAsyncResult BeginListUserReferences(ListUserReferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListUserReferences(request, callback, asyncState);
	}

	// Token: 0x06003CE1 RID: 15585 RVA: 0x001FB8E0 File Offset: 0x001F9AE0
	public ListUserReferencesResponse EndListUserReferences(IAsyncResult result)
	{
		return base.Channel.EndListUserReferences(result);
	}

	// Token: 0x06003CE2 RID: 15586 RVA: 0x001FB8EE File Offset: 0x001F9AEE
	public NavigateUserReferenceResultsResponse NavigateUserReferenceResults(NavigateUserReferenceResultsRequest request)
	{
		return base.Channel.NavigateUserReferenceResults(request);
	}

	// Token: 0x06003CE3 RID: 15587 RVA: 0x001FB8FC File Offset: 0x001F9AFC
	public IAsyncResult BeginNavigateUserReferenceResults(NavigateUserReferenceResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateUserReferenceResults(request, callback, asyncState);
	}

	// Token: 0x06003CE4 RID: 15588 RVA: 0x001FB90C File Offset: 0x001F9B0C
	public NavigateUserReferenceResultsResponse EndNavigateUserReferenceResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateUserReferenceResults(result);
	}

	// Token: 0x06003CE5 RID: 15589 RVA: 0x001FB91A File Offset: 0x001F9B1A
	public NavigateUserResultsResponse NavigateUserResults(NavigateUserResultsRequest request)
	{
		return base.Channel.NavigateUserResults(request);
	}

	// Token: 0x06003CE6 RID: 15590 RVA: 0x001FB928 File Offset: 0x001F9B28
	public IAsyncResult BeginNavigateUserResults(NavigateUserResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateUserResults(request, callback, asyncState);
	}

	// Token: 0x06003CE7 RID: 15591 RVA: 0x001FB938 File Offset: 0x001F9B38
	public NavigateUserResultsResponse EndNavigateUserResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateUserResults(result);
	}

	// Token: 0x06003CE8 RID: 15592 RVA: 0x001FB946 File Offset: 0x001F9B46
	public CheckLicensesResponse CheckLicenses(CheckLicensesRequest request)
	{
		return base.Channel.CheckLicenses(request);
	}

	// Token: 0x06003CE9 RID: 15593 RVA: 0x001FB954 File Offset: 0x001F9B54
	public IAsyncResult BeginCheckLicenses(CheckLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCheckLicenses(request, callback, asyncState);
	}

	// Token: 0x06003CEA RID: 15594 RVA: 0x001FB964 File Offset: 0x001F9B64
	public CheckLicensesResponse EndCheckLicenses(IAsyncResult result)
	{
		return base.Channel.EndCheckLicenses(result);
	}

	// Token: 0x06003CEB RID: 15595 RVA: 0x001FB972 File Offset: 0x001F9B72
	public Response SetUserLicenses(SetUserLicensesRequest request)
	{
		return base.Channel.SetUserLicenses(request);
	}

	// Token: 0x06003CEC RID: 15596 RVA: 0x001FB980 File Offset: 0x001F9B80
	public IAsyncResult BeginSetUserLicenses(SetUserLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserLicenses(request, callback, asyncState);
	}

	// Token: 0x06003CED RID: 15597 RVA: 0x001FB990 File Offset: 0x001F9B90
	public Response EndSetUserLicenses(IAsyncResult result)
	{
		return base.Channel.EndSetUserLicenses(result);
	}

	// Token: 0x06003CEE RID: 15598 RVA: 0x001FB99E File Offset: 0x001F9B9E
	public Response SetUserLicensesByUpn(SetUserLicensesByUpnRequest request)
	{
		return base.Channel.SetUserLicensesByUpn(request);
	}

	// Token: 0x06003CEF RID: 15599 RVA: 0x001FB9AC File Offset: 0x001F9BAC
	public IAsyncResult BeginSetUserLicensesByUpn(SetUserLicensesByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserLicensesByUpn(request, callback, asyncState);
	}

	// Token: 0x06003CF0 RID: 15600 RVA: 0x001FB9BC File Offset: 0x001F9BBC
	public Response EndSetUserLicensesByUpn(IAsyncResult result)
	{
		return base.Channel.EndSetUserLicensesByUpn(result);
	}

	// Token: 0x06003CF1 RID: 15601 RVA: 0x001FB9CA File Offset: 0x001F9BCA
	public GetUserLicensesResponse GetUserLicenses(GetUserLicensesRequest request)
	{
		return base.Channel.GetUserLicenses(request);
	}

	// Token: 0x06003CF2 RID: 15602 RVA: 0x001FB9D8 File Offset: 0x001F9BD8
	public IAsyncResult BeginGetUserLicenses(GetUserLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserLicenses(request, callback, asyncState);
	}

	// Token: 0x06003CF3 RID: 15603 RVA: 0x001FB9E8 File Offset: 0x001F9BE8
	public GetUserLicensesResponse EndGetUserLicenses(IAsyncResult result)
	{
		return base.Channel.EndGetUserLicenses(result);
	}

	// Token: 0x06003CF4 RID: 15604 RVA: 0x001FB9F6 File Offset: 0x001F9BF6
	public GetUserLicensesByUpnResponse GetUserLicensesByUpn(GetUserLicensesByUpnRequest request)
	{
		return base.Channel.GetUserLicensesByUpn(request);
	}

	// Token: 0x06003CF5 RID: 15605 RVA: 0x001FBA04 File Offset: 0x001F9C04
	public IAsyncResult BeginGetUserLicensesByUpn(GetUserLicensesByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserLicensesByUpn(request, callback, asyncState);
	}

	// Token: 0x06003CF6 RID: 15606 RVA: 0x001FBA14 File Offset: 0x001F9C14
	public GetUserLicensesByUpnResponse EndGetUserLicensesByUpn(IAsyncResult result)
	{
		return base.Channel.EndGetUserLicensesByUpn(result);
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x001FBA22 File Offset: 0x001F9C22
	public GetUserErrorsResponse GetUserErrors(GetUserErrorsRequest request)
	{
		return base.Channel.GetUserErrors(request);
	}

	// Token: 0x06003CF8 RID: 15608 RVA: 0x001FBA30 File Offset: 0x001F9C30
	public IAsyncResult BeginGetUserErrors(GetUserErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserErrors(request, callback, asyncState);
	}

	// Token: 0x06003CF9 RID: 15609 RVA: 0x001FBA40 File Offset: 0x001F9C40
	public GetUserErrorsResponse EndGetUserErrors(IAsyncResult result)
	{
		return base.Channel.EndGetUserErrors(result);
	}

	// Token: 0x06003CFA RID: 15610 RVA: 0x001FBA4E File Offset: 0x001F9C4E
	public Response RetryUserProvisioning(RetryUserProvisioningRequest request)
	{
		return base.Channel.RetryUserProvisioning(request);
	}

	// Token: 0x06003CFB RID: 15611 RVA: 0x001FBA5C File Offset: 0x001F9C5C
	public IAsyncResult BeginRetryUserProvisioning(RetryUserProvisioningRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRetryUserProvisioning(request, callback, asyncState);
	}

	// Token: 0x06003CFC RID: 15612 RVA: 0x001FBA6C File Offset: 0x001F9C6C
	public Response EndRetryUserProvisioning(IAsyncResult result)
	{
		return base.Channel.EndRetryUserProvisioning(result);
	}

	// Token: 0x06003CFD RID: 15613 RVA: 0x001FBA7A File Offset: 0x001F9C7A
	public ConvertFederatedUserToManagedResponse ConvertFederatedUserToManaged(ConvertFederatedUserToManagedRequest request)
	{
		return base.Channel.ConvertFederatedUserToManaged(request);
	}

	// Token: 0x06003CFE RID: 15614 RVA: 0x001FBA88 File Offset: 0x001F9C88
	public IAsyncResult BeginConvertFederatedUserToManaged(ConvertFederatedUserToManagedRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginConvertFederatedUserToManaged(request, callback, asyncState);
	}

	// Token: 0x06003CFF RID: 15615 RVA: 0x001FBA98 File Offset: 0x001F9C98
	public ConvertFederatedUserToManagedResponse EndConvertFederatedUserToManaged(IAsyncResult result)
	{
		return base.Channel.EndConvertFederatedUserToManaged(result);
	}

	// Token: 0x06003D00 RID: 15616 RVA: 0x001FBAA6 File Offset: 0x001F9CA6
	public Response SetUserPreferences(SetUserPreferencesRequest request)
	{
		return base.Channel.SetUserPreferences(request);
	}

	// Token: 0x06003D01 RID: 15617 RVA: 0x001FBAB4 File Offset: 0x001F9CB4
	public IAsyncResult BeginSetUserPreferences(SetUserPreferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserPreferences(request, callback, asyncState);
	}

	// Token: 0x06003D02 RID: 15618 RVA: 0x001FBAC4 File Offset: 0x001F9CC4
	public Response EndSetUserPreferences(IAsyncResult result)
	{
		return base.Channel.EndSetUserPreferences(result);
	}

	// Token: 0x06003D03 RID: 15619 RVA: 0x001FBAD2 File Offset: 0x001F9CD2
	public Response SetUserPhoto(SetUserPhotoRequest request)
	{
		return base.Channel.SetUserPhoto(request);
	}

	// Token: 0x06003D04 RID: 15620 RVA: 0x001FBAE0 File Offset: 0x001F9CE0
	public IAsyncResult BeginSetUserPhoto(SetUserPhotoRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserPhoto(request, callback, asyncState);
	}

	// Token: 0x06003D05 RID: 15621 RVA: 0x001FBAF0 File Offset: 0x001F9CF0
	public Response EndSetUserPhoto(IAsyncResult result)
	{
		return base.Channel.EndSetUserPhoto(result);
	}

	// Token: 0x06003D06 RID: 15622 RVA: 0x001FBAFE File Offset: 0x001F9CFE
	public GetUserPhotoResponse GetUserPhoto(GetUserPhotoRequest request)
	{
		return base.Channel.GetUserPhoto(request);
	}

	// Token: 0x06003D07 RID: 15623 RVA: 0x001FBB0C File Offset: 0x001F9D0C
	public IAsyncResult BeginGetUserPhoto(GetUserPhotoRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetUserPhoto(request, callback, asyncState);
	}

	// Token: 0x06003D08 RID: 15624 RVA: 0x001FBB1C File Offset: 0x001F9D1C
	public GetUserPhotoResponse EndGetUserPhoto(IAsyncResult result)
	{
		return base.Channel.EndGetUserPhoto(result);
	}

	// Token: 0x06003D09 RID: 15625 RVA: 0x001FBB2A File Offset: 0x001F9D2A
	public Response SetUserLicenseProperties(SetUserLicensePropertiesRequest request)
	{
		return base.Channel.SetUserLicenseProperties(request);
	}

	// Token: 0x06003D0A RID: 15626 RVA: 0x001FBB38 File Offset: 0x001F9D38
	public IAsyncResult BeginSetUserLicenseProperties(SetUserLicensePropertiesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetUserLicenseProperties(request, callback, asyncState);
	}

	// Token: 0x06003D0B RID: 15627 RVA: 0x001FBB48 File Offset: 0x001F9D48
	public Response EndSetUserLicenseProperties(IAsyncResult result)
	{
		return base.Channel.EndSetUserLicenseProperties(result);
	}

	// Token: 0x06003D0C RID: 15628 RVA: 0x001FBB56 File Offset: 0x001F9D56
	public GetClientConfigurationParametersResponse GetClientConfigurationParameters(Request request)
	{
		return base.Channel.GetClientConfigurationParameters(request);
	}

	// Token: 0x06003D0D RID: 15629 RVA: 0x001FBB64 File Offset: 0x001F9D64
	public IAsyncResult BeginGetClientConfigurationParameters(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetClientConfigurationParameters(request, callback, asyncState);
	}

	// Token: 0x06003D0E RID: 15630 RVA: 0x001FBB74 File Offset: 0x001F9D74
	public GetClientConfigurationParametersResponse EndGetClientConfigurationParameters(IAsyncResult result)
	{
		return base.Channel.EndGetClientConfigurationParameters(result);
	}

	// Token: 0x06003D0F RID: 15631 RVA: 0x001FBB82 File Offset: 0x001F9D82
	public RestoreUserResponse RestoreUser(RestoreUserRequest request)
	{
		return base.Channel.RestoreUser(request);
	}

	// Token: 0x06003D10 RID: 15632 RVA: 0x001FBB90 File Offset: 0x001F9D90
	public IAsyncResult BeginRestoreUser(RestoreUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRestoreUser(request, callback, asyncState);
	}

	// Token: 0x06003D11 RID: 15633 RVA: 0x001FBBA0 File Offset: 0x001F9DA0
	public RestoreUserResponse EndRestoreUser(IAsyncResult result)
	{
		return base.Channel.EndRestoreUser(result);
	}

	// Token: 0x06003D12 RID: 15634 RVA: 0x001FBBAE File Offset: 0x001F9DAE
	public RestoreUserByUpnResponse RestoreUserByUpn(RestoreUserByUpnRequest request)
	{
		return base.Channel.RestoreUserByUpn(request);
	}

	// Token: 0x06003D13 RID: 15635 RVA: 0x001FBBBC File Offset: 0x001F9DBC
	public IAsyncResult BeginRestoreUserByUpn(RestoreUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRestoreUserByUpn(request, callback, asyncState);
	}

	// Token: 0x06003D14 RID: 15636 RVA: 0x001FBBCC File Offset: 0x001F9DCC
	public RestoreUserByUpnResponse EndRestoreUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndRestoreUserByUpn(result);
	}

	// Token: 0x06003D15 RID: 15637 RVA: 0x001FBBDA File Offset: 0x001F9DDA
	public LookupObjectIdByPrincipalNameResponse LookupObjectIdByPrincipalName(LookupObjectIdByPrincipalNameRequest request)
	{
		return base.Channel.LookupObjectIdByPrincipalName(request);
	}

	// Token: 0x06003D16 RID: 15638 RVA: 0x001FBBE8 File Offset: 0x001F9DE8
	public IAsyncResult BeginLookupObjectIdByPrincipalName(LookupObjectIdByPrincipalNameRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLookupObjectIdByPrincipalName(request, callback, asyncState);
	}

	// Token: 0x06003D17 RID: 15639 RVA: 0x001FBBF8 File Offset: 0x001F9DF8
	public LookupObjectIdByPrincipalNameResponse EndLookupObjectIdByPrincipalName(IAsyncResult result)
	{
		return base.Channel.EndLookupObjectIdByPrincipalName(result);
	}

	// Token: 0x06003D18 RID: 15640 RVA: 0x001FBC06 File Offset: 0x001F9E06
	public LookupObjectIdByEmailAddressResponse LookupObjectIdByEmailAddress(LookupObjectIdByEmailAddressRequest request)
	{
		return base.Channel.LookupObjectIdByEmailAddress(request);
	}

	// Token: 0x06003D19 RID: 15641 RVA: 0x001FBC14 File Offset: 0x001F9E14
	public IAsyncResult BeginLookupObjectIdByEmailAddress(LookupObjectIdByEmailAddressRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLookupObjectIdByEmailAddress(request, callback, asyncState);
	}

	// Token: 0x06003D1A RID: 15642 RVA: 0x001FBC24 File Offset: 0x001F9E24
	public LookupObjectIdByEmailAddressResponse EndLookupObjectIdByEmailAddress(IAsyncResult result)
	{
		return base.Channel.EndLookupObjectIdByEmailAddress(result);
	}

	// Token: 0x06003D1B RID: 15643 RVA: 0x001FBC32 File Offset: 0x001F9E32
	public LookupObjectNameByIdResponse LookupObjectNameById(LookupObjectNameByIdRequest request)
	{
		return base.Channel.LookupObjectNameById(request);
	}

	// Token: 0x06003D1C RID: 15644 RVA: 0x001FBC40 File Offset: 0x001F9E40
	public IAsyncResult BeginLookupObjectNameById(LookupObjectNameByIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLookupObjectNameById(request, callback, asyncState);
	}

	// Token: 0x06003D1D RID: 15645 RVA: 0x001FBC50 File Offset: 0x001F9E50
	public LookupObjectNameByIdResponse EndLookupObjectNameById(IAsyncResult result)
	{
		return base.Channel.EndLookupObjectNameById(result);
	}

	// Token: 0x06003D1E RID: 15646 RVA: 0x001FBC5E File Offset: 0x001F9E5E
	public Response SetRightsManagementUserKey(SetRightsManagementUserKeyRequest request)
	{
		return base.Channel.SetRightsManagementUserKey(request);
	}

	// Token: 0x06003D1F RID: 15647 RVA: 0x001FBC6C File Offset: 0x001F9E6C
	public IAsyncResult BeginSetRightsManagementUserKey(SetRightsManagementUserKeyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetRightsManagementUserKey(request, callback, asyncState);
	}

	// Token: 0x06003D20 RID: 15648 RVA: 0x001FBC7C File Offset: 0x001F9E7C
	public Response EndSetRightsManagementUserKey(IAsyncResult result)
	{
		return base.Channel.EndSetRightsManagementUserKey(result);
	}

	// Token: 0x06003D21 RID: 15649 RVA: 0x001FBC8A File Offset: 0x001F9E8A
	public GetRightsManagementUserKeyResponse GetRightsManagementUserKey(GetRightsManagementUserKeyRequest request)
	{
		return base.Channel.GetRightsManagementUserKey(request);
	}

	// Token: 0x06003D22 RID: 15650 RVA: 0x001FBC98 File Offset: 0x001F9E98
	public IAsyncResult BeginGetRightsManagementUserKey(GetRightsManagementUserKeyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRightsManagementUserKey(request, callback, asyncState);
	}

	// Token: 0x06003D23 RID: 15651 RVA: 0x001FBCA8 File Offset: 0x001F9EA8
	public GetRightsManagementUserKeyResponse EndGetRightsManagementUserKey(IAsyncResult result)
	{
		return base.Channel.EndGetRightsManagementUserKey(result);
	}

	// Token: 0x06003D24 RID: 15652 RVA: 0x001FBCB6 File Offset: 0x001F9EB6
	public GetGroupMembershipForUserByNetIdResponse GetGroupMembershipForUserByNetId(GetGroupMembershipForUserByNetIdRequest request)
	{
		return base.Channel.GetGroupMembershipForUserByNetId(request);
	}

	// Token: 0x06003D25 RID: 15653 RVA: 0x001FBCC4 File Offset: 0x001F9EC4
	public IAsyncResult BeginGetGroupMembershipForUserByNetId(GetGroupMembershipForUserByNetIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetGroupMembershipForUserByNetId(request, callback, asyncState);
	}

	// Token: 0x06003D26 RID: 15654 RVA: 0x001FBCD4 File Offset: 0x001F9ED4
	public GetGroupMembershipForUserByNetIdResponse EndGetGroupMembershipForUserByNetId(IAsyncResult result)
	{
		return base.Channel.EndGetGroupMembershipForUserByNetId(result);
	}

	// Token: 0x06003D27 RID: 15655 RVA: 0x001FBCE2 File Offset: 0x001F9EE2
	public GetWellKnownGroupMembershipForUserByUpnResponse GetWellKnownGroupMembershipForUserByUpn(GetWellKnownGroupMembershipForUserByUpnRequest request)
	{
		return base.Channel.GetWellKnownGroupMembershipForUserByUpn(request);
	}

	// Token: 0x06003D28 RID: 15656 RVA: 0x001FBCF0 File Offset: 0x001F9EF0
	public IAsyncResult BeginGetWellKnownGroupMembershipForUserByUpn(GetWellKnownGroupMembershipForUserByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetWellKnownGroupMembershipForUserByUpn(request, callback, asyncState);
	}

	// Token: 0x06003D29 RID: 15657 RVA: 0x001FBD00 File Offset: 0x001F9F00
	public GetWellKnownGroupMembershipForUserByUpnResponse EndGetWellKnownGroupMembershipForUserByUpn(IAsyncResult result)
	{
		return base.Channel.EndGetWellKnownGroupMembershipForUserByUpn(result);
	}

	// Token: 0x06003D2A RID: 15658 RVA: 0x001FBD0E File Offset: 0x001F9F0E
	public GetMembershipForUserByNetIdResponse GetMembershipForUserByNetId(GetMembershipForUserByNetIdRequest request)
	{
		return base.Channel.GetMembershipForUserByNetId(request);
	}

	// Token: 0x06003D2B RID: 15659 RVA: 0x001FBD1C File Offset: 0x001F9F1C
	public IAsyncResult BeginGetMembershipForUserByNetId(GetMembershipForUserByNetIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetMembershipForUserByNetId(request, callback, asyncState);
	}

	// Token: 0x06003D2C RID: 15660 RVA: 0x001FBD2C File Offset: 0x001F9F2C
	public GetMembershipForUserByNetIdResponse EndGetMembershipForUserByNetId(IAsyncResult result)
	{
		return base.Channel.EndGetMembershipForUserByNetId(result);
	}

	// Token: 0x06003D2D RID: 15661 RVA: 0x001FBD3A File Offset: 0x001F9F3A
	public Response ResetStrongAuthenticationMethodByUpn(ResetStrongAuthenticationMethodByUpnRequest request)
	{
		return base.Channel.ResetStrongAuthenticationMethodByUpn(request);
	}

	// Token: 0x06003D2E RID: 15662 RVA: 0x001FBD48 File Offset: 0x001F9F48
	public IAsyncResult BeginResetStrongAuthenticationMethodByUpn(ResetStrongAuthenticationMethodByUpnRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginResetStrongAuthenticationMethodByUpn(request, callback, asyncState);
	}

	// Token: 0x06003D2F RID: 15663 RVA: 0x001FBD58 File Offset: 0x001F9F58
	public Response EndResetStrongAuthenticationMethodByUpn(IAsyncResult result)
	{
		return base.Channel.EndResetStrongAuthenticationMethodByUpn(result);
	}

	// Token: 0x06003D30 RID: 15664 RVA: 0x001FBD66 File Offset: 0x001F9F66
	public CreateApplicationPasswordResponse CreateApplicationPassword(CreateApplicationPasswordRequest request)
	{
		return base.Channel.CreateApplicationPassword(request);
	}

	// Token: 0x06003D31 RID: 15665 RVA: 0x001FBD74 File Offset: 0x001F9F74
	public IAsyncResult BeginCreateApplicationPassword(CreateApplicationPasswordRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCreateApplicationPassword(request, callback, asyncState);
	}

	// Token: 0x06003D32 RID: 15666 RVA: 0x001FBD84 File Offset: 0x001F9F84
	public CreateApplicationPasswordResponse EndCreateApplicationPassword(IAsyncResult result)
	{
		return base.Channel.EndCreateApplicationPassword(result);
	}

	// Token: 0x06003D33 RID: 15667 RVA: 0x001FBD92 File Offset: 0x001F9F92
	public TestConnectionResponse TestConnection(Request request)
	{
		return base.Channel.TestConnection(request);
	}

	// Token: 0x06003D34 RID: 15668 RVA: 0x001FBDA0 File Offset: 0x001F9FA0
	public IAsyncResult BeginTestConnection(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginTestConnection(request, callback, asyncState);
	}

	// Token: 0x06003D35 RID: 15669 RVA: 0x001FBDB0 File Offset: 0x001F9FB0
	public TestConnectionResponse EndTestConnection(IAsyncResult result)
	{
		return base.Channel.EndTestConnection(result);
	}

	// Token: 0x06003D36 RID: 15670 RVA: 0x001FBDBE File Offset: 0x001F9FBE
	public GetHeaderInfoResponse GetHeaderInfo(Request request)
	{
		return base.Channel.GetHeaderInfo(request);
	}

	// Token: 0x06003D37 RID: 15671 RVA: 0x001FBDCC File Offset: 0x001F9FCC
	public IAsyncResult BeginGetHeaderInfo(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetHeaderInfo(request, callback, asyncState);
	}

	// Token: 0x06003D38 RID: 15672 RVA: 0x001FBDDC File Offset: 0x001F9FDC
	public GetHeaderInfoResponse EndGetHeaderInfo(IAsyncResult result)
	{
		return base.Channel.EndGetHeaderInfo(result);
	}

	// Token: 0x06003D39 RID: 15673 RVA: 0x001FBDEA File Offset: 0x001F9FEA
	public LoginUserResponse LoginUser(LoginUserRequest request)
	{
		return base.Channel.LoginUser(request);
	}

	// Token: 0x06003D3A RID: 15674 RVA: 0x001FBDF8 File Offset: 0x001F9FF8
	public IAsyncResult BeginLoginUser(LoginUserRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginLoginUser(request, callback, asyncState);
	}

	// Token: 0x06003D3B RID: 15675 RVA: 0x001FBE08 File Offset: 0x001FA008
	public LoginUserResponse EndLoginUser(IAsyncResult result)
	{
		return base.Channel.EndLoginUser(result);
	}

	// Token: 0x06003D3C RID: 15676 RVA: 0x001FBE16 File Offset: 0x001FA016
	public Response FirstLoginCreateContext(Request request)
	{
		return base.Channel.FirstLoginCreateContext(request);
	}

	// Token: 0x06003D3D RID: 15677 RVA: 0x001FBE24 File Offset: 0x001FA024
	public IAsyncResult BeginFirstLoginCreateContext(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginFirstLoginCreateContext(request, callback, asyncState);
	}

	// Token: 0x06003D3E RID: 15678 RVA: 0x001FBE34 File Offset: 0x001FA034
	public Response EndFirstLoginCreateContext(IAsyncResult result)
	{
		return base.Channel.EndFirstLoginCreateContext(result);
	}

	// Token: 0x06003D3F RID: 15679 RVA: 0x001FBE42 File Offset: 0x001FA042
	public CheckAccessForTenantResponse CheckAccessForTenant(CheckAccessForTenantRequest request)
	{
		return base.Channel.CheckAccessForTenant(request);
	}

	// Token: 0x06003D40 RID: 15680 RVA: 0x001FBE50 File Offset: 0x001FA050
	public IAsyncResult BeginCheckAccessForTenant(CheckAccessForTenantRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginCheckAccessForTenant(request, callback, asyncState);
	}

	// Token: 0x06003D41 RID: 15681 RVA: 0x001FBE60 File Offset: 0x001FA060
	public CheckAccessForTenantResponse EndCheckAccessForTenant(IAsyncResult result)
	{
		return base.Channel.EndCheckAccessForTenant(result);
	}

	// Token: 0x06003D42 RID: 15682 RVA: 0x001FBE6E File Offset: 0x001FA06E
	public AddUserResponse AddUserWithRole(AddUserWithRoleRequest request)
	{
		return base.Channel.AddUserWithRole(request);
	}

	// Token: 0x06003D43 RID: 15683 RVA: 0x001FBE7C File Offset: 0x001FA07C
	public IAsyncResult BeginAddUserWithRole(AddUserWithRoleRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddUserWithRole(request, callback, asyncState);
	}

	// Token: 0x06003D44 RID: 15684 RVA: 0x001FBE8C File Offset: 0x001FA08C
	public AddUserResponse EndAddUserWithRole(IAsyncResult result)
	{
		return base.Channel.EndAddUserWithRole(result);
	}

	// Token: 0x06003D45 RID: 15685 RVA: 0x001FBE9A File Offset: 0x001FA09A
	public GetPartnerInformationResponse GetPartnerInformation(Request request)
	{
		return base.Channel.GetPartnerInformation(request);
	}

	// Token: 0x06003D46 RID: 15686 RVA: 0x001FBEA8 File Offset: 0x001FA0A8
	public IAsyncResult BeginGetPartnerInformation(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetPartnerInformation(request, callback, asyncState);
	}

	// Token: 0x06003D47 RID: 15687 RVA: 0x001FBEB8 File Offset: 0x001FA0B8
	public GetPartnerInformationResponse EndGetPartnerInformation(IAsyncResult result)
	{
		return base.Channel.EndGetPartnerInformation(result);
	}

	// Token: 0x06003D48 RID: 15688 RVA: 0x001FBEC6 File Offset: 0x001FA0C6
	public AddAdministrativeUnitResponse AddAdministrativeUnit(AddAdministrativeUnitRequest request)
	{
		return base.Channel.AddAdministrativeUnit(request);
	}

	// Token: 0x06003D49 RID: 15689 RVA: 0x001FBED4 File Offset: 0x001FA0D4
	public IAsyncResult BeginAddAdministrativeUnit(AddAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddAdministrativeUnit(request, callback, asyncState);
	}

	// Token: 0x06003D4A RID: 15690 RVA: 0x001FBEE4 File Offset: 0x001FA0E4
	public AddAdministrativeUnitResponse EndAddAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndAddAdministrativeUnit(result);
	}

	// Token: 0x06003D4B RID: 15691 RVA: 0x001FBEF2 File Offset: 0x001FA0F2
	public GetAdministrativeUnitResponse GetAdministrativeUnit(GetAdministrativeUnitRequest request)
	{
		return base.Channel.GetAdministrativeUnit(request);
	}

	// Token: 0x06003D4C RID: 15692 RVA: 0x001FBF00 File Offset: 0x001FA100
	public IAsyncResult BeginGetAdministrativeUnit(GetAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetAdministrativeUnit(request, callback, asyncState);
	}

	// Token: 0x06003D4D RID: 15693 RVA: 0x001FBF10 File Offset: 0x001FA110
	public GetAdministrativeUnitResponse EndGetAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndGetAdministrativeUnit(result);
	}

	// Token: 0x06003D4E RID: 15694 RVA: 0x001FBF1E File Offset: 0x001FA11E
	public Response SetAdministrativeUnit(SetAdministrativeUnitRequest request)
	{
		return base.Channel.SetAdministrativeUnit(request);
	}

	// Token: 0x06003D4F RID: 15695 RVA: 0x001FBF2C File Offset: 0x001FA12C
	public IAsyncResult BeginSetAdministrativeUnit(SetAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetAdministrativeUnit(request, callback, asyncState);
	}

	// Token: 0x06003D50 RID: 15696 RVA: 0x001FBF3C File Offset: 0x001FA13C
	public Response EndSetAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndSetAdministrativeUnit(result);
	}

	// Token: 0x06003D51 RID: 15697 RVA: 0x001FBF4A File Offset: 0x001FA14A
	public Response RemoveAdministrativeUnit(RemoveAdministrativeUnitRequest request)
	{
		return base.Channel.RemoveAdministrativeUnit(request);
	}

	// Token: 0x06003D52 RID: 15698 RVA: 0x001FBF58 File Offset: 0x001FA158
	public IAsyncResult BeginRemoveAdministrativeUnit(RemoveAdministrativeUnitRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveAdministrativeUnit(request, callback, asyncState);
	}

	// Token: 0x06003D53 RID: 15699 RVA: 0x001FBF68 File Offset: 0x001FA168
	public Response EndRemoveAdministrativeUnit(IAsyncResult result)
	{
		return base.Channel.EndRemoveAdministrativeUnit(result);
	}

	// Token: 0x06003D54 RID: 15700 RVA: 0x001FBF76 File Offset: 0x001FA176
	public ListAdministrativeUnitsResponse ListAdministrativeUnits(ListAdministrativeUnitsRequest request)
	{
		return base.Channel.ListAdministrativeUnits(request);
	}

	// Token: 0x06003D55 RID: 15701 RVA: 0x001FBF84 File Offset: 0x001FA184
	public IAsyncResult BeginListAdministrativeUnits(ListAdministrativeUnitsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListAdministrativeUnits(request, callback, asyncState);
	}

	// Token: 0x06003D56 RID: 15702 RVA: 0x001FBF94 File Offset: 0x001FA194
	public ListAdministrativeUnitsResponse EndListAdministrativeUnits(IAsyncResult result)
	{
		return base.Channel.EndListAdministrativeUnits(result);
	}

	// Token: 0x06003D57 RID: 15703 RVA: 0x001FBFA2 File Offset: 0x001FA1A2
	public NavigateAdministrativeUnitResultsResponse NavigateAdministrativeUnitResults(NavigateAdministrativeUnitResultsRequest request)
	{
		return base.Channel.NavigateAdministrativeUnitResults(request);
	}

	// Token: 0x06003D58 RID: 15704 RVA: 0x001FBFB0 File Offset: 0x001FA1B0
	public IAsyncResult BeginNavigateAdministrativeUnitResults(NavigateAdministrativeUnitResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateAdministrativeUnitResults(request, callback, asyncState);
	}

	// Token: 0x06003D59 RID: 15705 RVA: 0x001FBFC0 File Offset: 0x001FA1C0
	public NavigateAdministrativeUnitResultsResponse EndNavigateAdministrativeUnitResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateAdministrativeUnitResults(result);
	}

	// Token: 0x06003D5A RID: 15706 RVA: 0x001FBFCE File Offset: 0x001FA1CE
	public Response AddAdministrativeUnitMembers(AddAdministrativeUnitMembersRequest request)
	{
		return base.Channel.AddAdministrativeUnitMembers(request);
	}

	// Token: 0x06003D5B RID: 15707 RVA: 0x001FBFDC File Offset: 0x001FA1DC
	public IAsyncResult BeginAddAdministrativeUnitMembers(AddAdministrativeUnitMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddAdministrativeUnitMembers(request, callback, asyncState);
	}

	// Token: 0x06003D5C RID: 15708 RVA: 0x001FBFEC File Offset: 0x001FA1EC
	public Response EndAddAdministrativeUnitMembers(IAsyncResult result)
	{
		return base.Channel.EndAddAdministrativeUnitMembers(result);
	}

	// Token: 0x06003D5D RID: 15709 RVA: 0x001FBFFA File Offset: 0x001FA1FA
	public Response RemoveAdministrativeUnitMembers(RemoveAdministrativeUnitMembersRequest request)
	{
		return base.Channel.RemoveAdministrativeUnitMembers(request);
	}

	// Token: 0x06003D5E RID: 15710 RVA: 0x001FC008 File Offset: 0x001FA208
	public IAsyncResult BeginRemoveAdministrativeUnitMembers(RemoveAdministrativeUnitMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveAdministrativeUnitMembers(request, callback, asyncState);
	}

	// Token: 0x06003D5F RID: 15711 RVA: 0x001FC018 File Offset: 0x001FA218
	public Response EndRemoveAdministrativeUnitMembers(IAsyncResult result)
	{
		return base.Channel.EndRemoveAdministrativeUnitMembers(result);
	}

	// Token: 0x06003D60 RID: 15712 RVA: 0x001FC026 File Offset: 0x001FA226
	public ListAdministrativeUnitMembersResponse ListAdministrativeUnitMembers(ListAdministrativeUnitMembersRequest request)
	{
		return base.Channel.ListAdministrativeUnitMembers(request);
	}

	// Token: 0x06003D61 RID: 15713 RVA: 0x001FC034 File Offset: 0x001FA234
	public IAsyncResult BeginListAdministrativeUnitMembers(ListAdministrativeUnitMembersRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListAdministrativeUnitMembers(request, callback, asyncState);
	}

	// Token: 0x06003D62 RID: 15714 RVA: 0x001FC044 File Offset: 0x001FA244
	public ListAdministrativeUnitMembersResponse EndListAdministrativeUnitMembers(IAsyncResult result)
	{
		return base.Channel.EndListAdministrativeUnitMembers(result);
	}

	// Token: 0x06003D63 RID: 15715 RVA: 0x001FC052 File Offset: 0x001FA252
	public NavigateAdministrativeUnitMemberResultsResponse NavigateAdministrativeUnitMemberResults(NavigateAdministrativeUnitMemberResultsRequest request)
	{
		return base.Channel.NavigateAdministrativeUnitMemberResults(request);
	}

	// Token: 0x06003D64 RID: 15716 RVA: 0x001FC060 File Offset: 0x001FA260
	public IAsyncResult BeginNavigateAdministrativeUnitMemberResults(NavigateAdministrativeUnitMemberResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateAdministrativeUnitMemberResults(request, callback, asyncState);
	}

	// Token: 0x06003D65 RID: 15717 RVA: 0x001FC070 File Offset: 0x001FA270
	public NavigateAdministrativeUnitMemberResultsResponse EndNavigateAdministrativeUnitMemberResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateAdministrativeUnitMemberResults(result);
	}

	// Token: 0x06003D66 RID: 15718 RVA: 0x001FC07E File Offset: 0x001FA27E
	public GetApplicationInfoByAppIdResponse GetApplicationInfoByAppId(GetApplicationInfoByAppIdRequest request)
	{
		return base.Channel.GetApplicationInfoByAppId(request);
	}

	// Token: 0x06003D67 RID: 15719 RVA: 0x001FC08C File Offset: 0x001FA28C
	public IAsyncResult BeginGetApplicationInfoByAppId(GetApplicationInfoByAppIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetApplicationInfoByAppId(request, callback, asyncState);
	}

	// Token: 0x06003D68 RID: 15720 RVA: 0x001FC09C File Offset: 0x001FA29C
	public GetApplicationInfoByAppIdResponse EndGetApplicationInfoByAppId(IAsyncResult result)
	{
		return base.Channel.EndGetApplicationInfoByAppId(result);
	}

	// Token: 0x06003D69 RID: 15721 RVA: 0x001FC0AA File Offset: 0x001FA2AA
	public GetApplicationByAppIdResponse GetApplicationByAppId(GetApplicationByAppIdRequest request)
	{
		return base.Channel.GetApplicationByAppId(request);
	}

	// Token: 0x06003D6A RID: 15722 RVA: 0x001FC0B8 File Offset: 0x001FA2B8
	public IAsyncResult BeginGetApplicationByAppId(GetApplicationByAppIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetApplicationByAppId(request, callback, asyncState);
	}

	// Token: 0x06003D6B RID: 15723 RVA: 0x001FC0C8 File Offset: 0x001FA2C8
	public GetApplicationByAppIdResponse EndGetApplicationByAppId(IAsyncResult result)
	{
		return base.Channel.EndGetApplicationByAppId(result);
	}

	// Token: 0x06003D6C RID: 15724 RVA: 0x001FC0D6 File Offset: 0x001FA2D6
	public AddApplicationResponse AddApplication(AddApplicationRequest request)
	{
		return base.Channel.AddApplication(request);
	}

	// Token: 0x06003D6D RID: 15725 RVA: 0x001FC0E4 File Offset: 0x001FA2E4
	public IAsyncResult BeginAddApplication(AddApplicationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddApplication(request, callback, asyncState);
	}

	// Token: 0x06003D6E RID: 15726 RVA: 0x001FC0F4 File Offset: 0x001FA2F4
	public AddApplicationResponse EndAddApplication(IAsyncResult result)
	{
		return base.Channel.EndAddApplication(result);
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x001FC102 File Offset: 0x001FA302
	public Response UpdateApplication(UpdateApplicationRequest request)
	{
		return base.Channel.UpdateApplication(request);
	}

	// Token: 0x06003D70 RID: 15728 RVA: 0x001FC110 File Offset: 0x001FA310
	public IAsyncResult BeginUpdateApplication(UpdateApplicationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateApplication(request, callback, asyncState);
	}

	// Token: 0x06003D71 RID: 15729 RVA: 0x001FC120 File Offset: 0x001FA320
	public Response EndUpdateApplication(IAsyncResult result)
	{
		return base.Channel.EndUpdateApplication(result);
	}

	// Token: 0x06003D72 RID: 15730 RVA: 0x001FC12E File Offset: 0x001FA32E
	public GetCompanyInformationResponse GetCompanyInformation(Request request)
	{
		return base.Channel.GetCompanyInformation(request);
	}

	// Token: 0x06003D73 RID: 15731 RVA: 0x001FC13C File Offset: 0x001FA33C
	public IAsyncResult BeginGetCompanyInformation(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetCompanyInformation(request, callback, asyncState);
	}

	// Token: 0x06003D74 RID: 15732 RVA: 0x001FC14C File Offset: 0x001FA34C
	public GetCompanyInformationResponse EndGetCompanyInformation(IAsyncResult result)
	{
		return base.Channel.EndGetCompanyInformation(result);
	}

	// Token: 0x06003D75 RID: 15733 RVA: 0x001FC15A File Offset: 0x001FA35A
	public GetSubscriptionResponse GetSubscription(GetSubscriptionRequest request)
	{
		return base.Channel.GetSubscription(request);
	}

	// Token: 0x06003D76 RID: 15734 RVA: 0x001FC168 File Offset: 0x001FA368
	public IAsyncResult BeginGetSubscription(GetSubscriptionRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetSubscription(request, callback, asyncState);
	}

	// Token: 0x06003D77 RID: 15735 RVA: 0x001FC178 File Offset: 0x001FA378
	public GetSubscriptionResponse EndGetSubscription(IAsyncResult result)
	{
		return base.Channel.EndGetSubscription(result);
	}

	// Token: 0x06003D78 RID: 15736 RVA: 0x001FC186 File Offset: 0x001FA386
	public ListSubscriptionsResponse ListSubscriptions(Request request)
	{
		return base.Channel.ListSubscriptions(request);
	}

	// Token: 0x06003D79 RID: 15737 RVA: 0x001FC194 File Offset: 0x001FA394
	public IAsyncResult BeginListSubscriptions(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListSubscriptions(request, callback, asyncState);
	}

	// Token: 0x06003D7A RID: 15738 RVA: 0x001FC1A4 File Offset: 0x001FA3A4
	public ListSubscriptionsResponse EndListSubscriptions(IAsyncResult result)
	{
		return base.Channel.EndListSubscriptions(result);
	}

	// Token: 0x06003D7B RID: 15739 RVA: 0x001FC1B2 File Offset: 0x001FA3B2
	public ListAccountSkusResponse ListAccountSkus(ListAccountSkusRequest request)
	{
		return base.Channel.ListAccountSkus(request);
	}

	// Token: 0x06003D7C RID: 15740 RVA: 0x001FC1C0 File Offset: 0x001FA3C0
	public IAsyncResult BeginListAccountSkus(ListAccountSkusRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListAccountSkus(request, callback, asyncState);
	}

	// Token: 0x06003D7D RID: 15741 RVA: 0x001FC1D0 File Offset: 0x001FA3D0
	public ListAccountSkusResponse EndListAccountSkus(IAsyncResult result)
	{
		return base.Channel.EndListAccountSkus(result);
	}

	// Token: 0x06003D7E RID: 15742 RVA: 0x001FC1DE File Offset: 0x001FA3DE
	public Response SetPartnerContract(SetPartnerContractRequest request)
	{
		return base.Channel.SetPartnerContract(request);
	}

	// Token: 0x06003D7F RID: 15743 RVA: 0x001FC1EC File Offset: 0x001FA3EC
	public IAsyncResult BeginSetPartnerContract(SetPartnerContractRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPartnerContract(request, callback, asyncState);
	}

	// Token: 0x06003D80 RID: 15744 RVA: 0x001FC1FC File Offset: 0x001FA3FC
	public Response EndSetPartnerContract(IAsyncResult result)
	{
		return base.Channel.EndSetPartnerContract(result);
	}

	// Token: 0x06003D81 RID: 15745 RVA: 0x001FC20A File Offset: 0x001FA40A
	public Response SetPartnerInformation(SetPartnerInformationRequest request)
	{
		return base.Channel.SetPartnerInformation(request);
	}

	// Token: 0x06003D82 RID: 15746 RVA: 0x001FC218 File Offset: 0x001FA418
	public IAsyncResult BeginSetPartnerInformation(SetPartnerInformationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPartnerInformation(request, callback, asyncState);
	}

	// Token: 0x06003D83 RID: 15747 RVA: 0x001FC228 File Offset: 0x001FA428
	public Response EndSetPartnerInformation(IAsyncResult result)
	{
		return base.Channel.EndSetPartnerInformation(result);
	}

	// Token: 0x06003D84 RID: 15748 RVA: 0x001FC236 File Offset: 0x001FA436
	public GetCompanyStrongAuthenticationDetailsResponse GetCompanyStrongAuthenticationDetails(Request request)
	{
		return base.Channel.GetCompanyStrongAuthenticationDetails(request);
	}

	// Token: 0x06003D85 RID: 15749 RVA: 0x001FC244 File Offset: 0x001FA444
	public IAsyncResult BeginGetCompanyStrongAuthenticationDetails(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetCompanyStrongAuthenticationDetails(request, callback, asyncState);
	}

	// Token: 0x06003D86 RID: 15750 RVA: 0x001FC254 File Offset: 0x001FA454
	public GetCompanyStrongAuthenticationDetailsResponse EndGetCompanyStrongAuthenticationDetails(IAsyncResult result)
	{
		return base.Channel.EndGetCompanyStrongAuthenticationDetails(result);
	}

	// Token: 0x06003D87 RID: 15751 RVA: 0x001FC262 File Offset: 0x001FA462
	public Response SetCompanyStrongAuthenticationDetails(SetCompanyStrongAuthenticationDetailsRequest request)
	{
		return base.Channel.SetCompanyStrongAuthenticationDetails(request);
	}

	// Token: 0x06003D88 RID: 15752 RVA: 0x001FC270 File Offset: 0x001FA470
	public IAsyncResult BeginSetCompanyStrongAuthenticationDetails(SetCompanyStrongAuthenticationDetailsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyStrongAuthenticationDetails(request, callback, asyncState);
	}

	// Token: 0x06003D89 RID: 15753 RVA: 0x001FC280 File Offset: 0x001FA480
	public Response EndSetCompanyStrongAuthenticationDetails(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyStrongAuthenticationDetails(result);
	}

	// Token: 0x06003D8A RID: 15754 RVA: 0x001FC28E File Offset: 0x001FA48E
	public GetCompanyStrongAuthenticationPolicyResponse GetCompanyStrongAuthenticationPolicy(Request request)
	{
		return base.Channel.GetCompanyStrongAuthenticationPolicy(request);
	}

	// Token: 0x06003D8B RID: 15755 RVA: 0x001FC29C File Offset: 0x001FA49C
	public IAsyncResult BeginGetCompanyStrongAuthenticationPolicy(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetCompanyStrongAuthenticationPolicy(request, callback, asyncState);
	}

	// Token: 0x06003D8C RID: 15756 RVA: 0x001FC2AC File Offset: 0x001FA4AC
	public GetCompanyStrongAuthenticationPolicyResponse EndGetCompanyStrongAuthenticationPolicy(IAsyncResult result)
	{
		return base.Channel.EndGetCompanyStrongAuthenticationPolicy(result);
	}

	// Token: 0x06003D8D RID: 15757 RVA: 0x001FC2BA File Offset: 0x001FA4BA
	public Response SetCompanyStrongAuthenticationPolicy(SetCompanyStrongAuthenticationPolicyRequest request)
	{
		return base.Channel.SetCompanyStrongAuthenticationPolicy(request);
	}

	// Token: 0x06003D8E RID: 15758 RVA: 0x001FC2C8 File Offset: 0x001FA4C8
	public IAsyncResult BeginSetCompanyStrongAuthenticationPolicy(SetCompanyStrongAuthenticationPolicyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyStrongAuthenticationPolicy(request, callback, asyncState);
	}

	// Token: 0x06003D8F RID: 15759 RVA: 0x001FC2D8 File Offset: 0x001FA4D8
	public Response EndSetCompanyStrongAuthenticationPolicy(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyStrongAuthenticationPolicy(result);
	}

	// Token: 0x06003D90 RID: 15760 RVA: 0x001FC2E6 File Offset: 0x001FA4E6
	public Response SetCompanyContactInformation(SetCompanyContactInformationRequest request)
	{
		return base.Channel.SetCompanyContactInformation(request);
	}

	// Token: 0x06003D91 RID: 15761 RVA: 0x001FC2F4 File Offset: 0x001FA4F4
	public IAsyncResult BeginSetCompanyContactInformation(SetCompanyContactInformationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyContactInformation(request, callback, asyncState);
	}

	// Token: 0x06003D92 RID: 15762 RVA: 0x001FC304 File Offset: 0x001FA504
	public Response EndSetCompanyContactInformation(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyContactInformation(result);
	}

	// Token: 0x06003D93 RID: 15763 RVA: 0x001FC312 File Offset: 0x001FA512
	public Response SetCompanySecurityComplianceContactInformation(SetCompanySecurityComplianceContactInformationRequest request)
	{
		return base.Channel.SetCompanySecurityComplianceContactInformation(request);
	}

	// Token: 0x06003D94 RID: 15764 RVA: 0x001FC320 File Offset: 0x001FA520
	public IAsyncResult BeginSetCompanySecurityComplianceContactInformation(SetCompanySecurityComplianceContactInformationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanySecurityComplianceContactInformation(request, callback, asyncState);
	}

	// Token: 0x06003D95 RID: 15765 RVA: 0x001FC330 File Offset: 0x001FA530
	public Response EndSetCompanySecurityComplianceContactInformation(IAsyncResult result)
	{
		return base.Channel.EndSetCompanySecurityComplianceContactInformation(result);
	}

	// Token: 0x06003D96 RID: 15766 RVA: 0x001FC33E File Offset: 0x001FA53E
	public Response SetCompanyDirSyncEnabled(SetCompanyDirSyncEnabledRequest request)
	{
		return base.Channel.SetCompanyDirSyncEnabled(request);
	}

	// Token: 0x06003D97 RID: 15767 RVA: 0x001FC34C File Offset: 0x001FA54C
	public IAsyncResult BeginSetCompanyDirSyncEnabled(SetCompanyDirSyncEnabledRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyDirSyncEnabled(request, callback, asyncState);
	}

	// Token: 0x06003D98 RID: 15768 RVA: 0x001FC35C File Offset: 0x001FA55C
	public Response EndSetCompanyDirSyncEnabled(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyDirSyncEnabled(result);
	}

	// Token: 0x06003D99 RID: 15769 RVA: 0x001FC36A File Offset: 0x001FA56A
	public Response SetAccidentalDeletionThreshold(SetAccidentalDeletionThresholdRequest request)
	{
		return base.Channel.SetAccidentalDeletionThreshold(request);
	}

	// Token: 0x06003D9A RID: 15770 RVA: 0x001FC378 File Offset: 0x001FA578
	public IAsyncResult BeginSetAccidentalDeletionThreshold(SetAccidentalDeletionThresholdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetAccidentalDeletionThreshold(request, callback, asyncState);
	}

	// Token: 0x06003D9B RID: 15771 RVA: 0x001FC388 File Offset: 0x001FA588
	public Response EndSetAccidentalDeletionThreshold(IAsyncResult result)
	{
		return base.Channel.EndSetAccidentalDeletionThreshold(result);
	}

	// Token: 0x06003D9C RID: 15772 RVA: 0x001FC396 File Offset: 0x001FA596
	public GetAccidentalDeletionInformationResponse GetAccidentalDeletionInformation(Request request)
	{
		return base.Channel.GetAccidentalDeletionInformation(request);
	}

	// Token: 0x06003D9D RID: 15773 RVA: 0x001FC3A4 File Offset: 0x001FA5A4
	public IAsyncResult BeginGetAccidentalDeletionInformation(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetAccidentalDeletionInformation(request, callback, asyncState);
	}

	// Token: 0x06003D9E RID: 15774 RVA: 0x001FC3B4 File Offset: 0x001FA5B4
	public GetAccidentalDeletionInformationResponse EndGetAccidentalDeletionInformation(IAsyncResult result)
	{
		return base.Channel.EndGetAccidentalDeletionInformation(result);
	}

	// Token: 0x06003D9F RID: 15775 RVA: 0x001FC3C2 File Offset: 0x001FA5C2
	public Response SetCompanyPasswordSyncEnabled(SetCompanyPasswordSyncEnabledRequest request)
	{
		return base.Channel.SetCompanyPasswordSyncEnabled(request);
	}

	// Token: 0x06003DA0 RID: 15776 RVA: 0x001FC3D0 File Offset: 0x001FA5D0
	public IAsyncResult BeginSetCompanyPasswordSyncEnabled(SetCompanyPasswordSyncEnabledRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanyPasswordSyncEnabled(request, callback, asyncState);
	}

	// Token: 0x06003DA1 RID: 15777 RVA: 0x001FC3E0 File Offset: 0x001FA5E0
	public Response EndSetCompanyPasswordSyncEnabled(IAsyncResult result)
	{
		return base.Channel.EndSetCompanyPasswordSyncEnabled(result);
	}

	// Token: 0x06003DA2 RID: 15778 RVA: 0x001FC3EE File Offset: 0x001FA5EE
	public Response PromoteTenant(PromoteTenantRequest request)
	{
		return base.Channel.PromoteTenant(request);
	}

	// Token: 0x06003DA3 RID: 15779 RVA: 0x001FC3FC File Offset: 0x001FA5FC
	public IAsyncResult BeginPromoteTenant(PromoteTenantRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginPromoteTenant(request, callback, asyncState);
	}

	// Token: 0x06003DA4 RID: 15780 RVA: 0x001FC40C File Offset: 0x001FA60C
	public Response EndPromoteTenant(IAsyncResult result)
	{
		return base.Channel.EndPromoteTenant(result);
	}

	// Token: 0x06003DA5 RID: 15781 RVA: 0x001FC41A File Offset: 0x001FA61A
	public Response DemotePartner(Request request)
	{
		return base.Channel.DemotePartner(request);
	}

	// Token: 0x06003DA6 RID: 15782 RVA: 0x001FC428 File Offset: 0x001FA628
	public IAsyncResult BeginDemotePartner(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginDemotePartner(request, callback, asyncState);
	}

	// Token: 0x06003DA7 RID: 15783 RVA: 0x001FC438 File Offset: 0x001FA638
	public Response EndDemotePartner(IAsyncResult result)
	{
		return base.Channel.EndDemotePartner(result);
	}

	// Token: 0x06003DA8 RID: 15784 RVA: 0x001FC446 File Offset: 0x001FA646
	public Response SetPartnerDapEnabled(SetPartnerDapEnabledRequest request)
	{
		return base.Channel.SetPartnerDapEnabled(request);
	}

	// Token: 0x06003DA9 RID: 15785 RVA: 0x001FC454 File Offset: 0x001FA654
	public IAsyncResult BeginSetPartnerDapEnabled(SetPartnerDapEnabledRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPartnerDapEnabled(request, callback, asyncState);
	}

	// Token: 0x06003DAA RID: 15786 RVA: 0x001FC464 File Offset: 0x001FA664
	public Response EndSetPartnerDapEnabled(IAsyncResult result)
	{
		return base.Channel.EndSetPartnerDapEnabled(result);
	}

	// Token: 0x06003DAB RID: 15787 RVA: 0x001FC472 File Offset: 0x001FA672
	public Response SetCompanySettings(SetCompanySettingsRequest request)
	{
		return base.Channel.SetCompanySettings(request);
	}

	// Token: 0x06003DAC RID: 15788 RVA: 0x001FC480 File Offset: 0x001FA680
	public IAsyncResult BeginSetCompanySettings(SetCompanySettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetCompanySettings(request, callback, asyncState);
	}

	// Token: 0x06003DAD RID: 15789 RVA: 0x001FC490 File Offset: 0x001FA690
	public Response EndSetCompanySettings(IAsyncResult result)
	{
		return base.Channel.EndSetCompanySettings(result);
	}

	// Token: 0x06003DAE RID: 15790 RVA: 0x001FC49E File Offset: 0x001FA69E
	public ListPartnerContractsResponse ListPartnerContracts(ListPartnerContractsRequest request)
	{
		return base.Channel.ListPartnerContracts(request);
	}

	// Token: 0x06003DAF RID: 15791 RVA: 0x001FC4AC File Offset: 0x001FA6AC
	public IAsyncResult BeginListPartnerContracts(ListPartnerContractsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListPartnerContracts(request, callback, asyncState);
	}

	// Token: 0x06003DB0 RID: 15792 RVA: 0x001FC4BC File Offset: 0x001FA6BC
	public ListPartnerContractsResponse EndListPartnerContracts(IAsyncResult result)
	{
		return base.Channel.EndListPartnerContracts(result);
	}

	// Token: 0x06003DB1 RID: 15793 RVA: 0x001FC4CA File Offset: 0x001FA6CA
	public NavigatePartnerContractsResponse NavigatePartnerContracts(NavigatePartnerContractsRequest request)
	{
		return base.Channel.NavigatePartnerContracts(request);
	}

	// Token: 0x06003DB2 RID: 15794 RVA: 0x001FC4D8 File Offset: 0x001FA6D8
	public IAsyncResult BeginNavigatePartnerContracts(NavigatePartnerContractsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigatePartnerContracts(request, callback, asyncState);
	}

	// Token: 0x06003DB3 RID: 15795 RVA: 0x001FC4E8 File Offset: 0x001FA6E8
	public NavigatePartnerContractsResponse EndNavigatePartnerContracts(IAsyncResult result)
	{
		return base.Channel.EndNavigatePartnerContracts(result);
	}

	// Token: 0x06003DB4 RID: 15796 RVA: 0x001FC4F6 File Offset: 0x001FA6F6
	public ListPartnersResponse ListPartners(Request request)
	{
		return base.Channel.ListPartners(request);
	}

	// Token: 0x06003DB5 RID: 15797 RVA: 0x001FC504 File Offset: 0x001FA704
	public IAsyncResult BeginListPartners(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListPartners(request, callback, asyncState);
	}

	// Token: 0x06003DB6 RID: 15798 RVA: 0x001FC514 File Offset: 0x001FA714
	public ListPartnersResponse EndListPartners(IAsyncResult result)
	{
		return base.Channel.EndListPartners(result);
	}

	// Token: 0x06003DB7 RID: 15799 RVA: 0x001FC522 File Offset: 0x001FA722
	public Response AddPartner(AddPartnerRequest request)
	{
		return base.Channel.AddPartner(request);
	}

	// Token: 0x06003DB8 RID: 15800 RVA: 0x001FC530 File Offset: 0x001FA730
	public IAsyncResult BeginAddPartner(AddPartnerRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddPartner(request, callback, asyncState);
	}

	// Token: 0x06003DB9 RID: 15801 RVA: 0x001FC540 File Offset: 0x001FA740
	public Response EndAddPartner(IAsyncResult result)
	{
		return base.Channel.EndAddPartner(result);
	}

	// Token: 0x06003DBA RID: 15802 RVA: 0x001FC54E File Offset: 0x001FA74E
	public Response RemovePartner(RemovePartnerRequest request)
	{
		return base.Channel.RemovePartner(request);
	}

	// Token: 0x06003DBB RID: 15803 RVA: 0x001FC55C File Offset: 0x001FA75C
	public IAsyncResult BeginRemovePartner(RemovePartnerRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemovePartner(request, callback, asyncState);
	}

	// Token: 0x06003DBC RID: 15804 RVA: 0x001FC56C File Offset: 0x001FA76C
	public Response EndRemovePartner(IAsyncResult result)
	{
		return base.Channel.EndRemovePartner(result);
	}

	// Token: 0x06003DBD RID: 15805 RVA: 0x001FC57A File Offset: 0x001FA77A
	public Response SetApplicationData(SetApplicationDataRequest request)
	{
		return base.Channel.SetApplicationData(request);
	}

	// Token: 0x06003DBE RID: 15806 RVA: 0x001FC588 File Offset: 0x001FA788
	public IAsyncResult BeginSetApplicationData(SetApplicationDataRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetApplicationData(request, callback, asyncState);
	}

	// Token: 0x06003DBF RID: 15807 RVA: 0x001FC598 File Offset: 0x001FA798
	public Response EndSetApplicationData(IAsyncResult result)
	{
		return base.Channel.EndSetApplicationData(result);
	}

	// Token: 0x06003DC0 RID: 15808 RVA: 0x001FC5A6 File Offset: 0x001FA7A6
	public GetApplicationDataResponse GetApplicationData(GetApplicationDataRequest request)
	{
		return base.Channel.GetApplicationData(request);
	}

	// Token: 0x06003DC1 RID: 15809 RVA: 0x001FC5B4 File Offset: 0x001FA7B4
	public IAsyncResult BeginGetApplicationData(GetApplicationDataRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetApplicationData(request, callback, asyncState);
	}

	// Token: 0x06003DC2 RID: 15810 RVA: 0x001FC5C4 File Offset: 0x001FA7C4
	public GetApplicationDataResponse EndGetApplicationData(IAsyncResult result)
	{
		return base.Channel.EndGetApplicationData(result);
	}

	// Token: 0x06003DC3 RID: 15811 RVA: 0x001FC5D2 File Offset: 0x001FA7D2
	public GetPasswordPolicyResponse GetPasswordPolicy(GetPasswordPolicyRequest request)
	{
		return base.Channel.GetPasswordPolicy(request);
	}

	// Token: 0x06003DC4 RID: 15812 RVA: 0x001FC5E0 File Offset: 0x001FA7E0
	public IAsyncResult BeginGetPasswordPolicy(GetPasswordPolicyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetPasswordPolicy(request, callback, asyncState);
	}

	// Token: 0x06003DC5 RID: 15813 RVA: 0x001FC5F0 File Offset: 0x001FA7F0
	public GetPasswordPolicyResponse EndGetPasswordPolicy(IAsyncResult result)
	{
		return base.Channel.EndGetPasswordPolicy(result);
	}

	// Token: 0x06003DC6 RID: 15814 RVA: 0x001FC5FE File Offset: 0x001FA7FE
	public Response SetPasswordPolicy(SetPasswordPolicyRequest request)
	{
		return base.Channel.SetPasswordPolicy(request);
	}

	// Token: 0x06003DC7 RID: 15815 RVA: 0x001FC60C File Offset: 0x001FA80C
	public IAsyncResult BeginSetPasswordPolicy(SetPasswordPolicyRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetPasswordPolicy(request, callback, asyncState);
	}

	// Token: 0x06003DC8 RID: 15816 RVA: 0x001FC61C File Offset: 0x001FA81C
	public Response EndSetPasswordPolicy(IAsyncResult result)
	{
		return base.Channel.EndSetPasswordPolicy(result);
	}

	// Token: 0x06003DC9 RID: 15817 RVA: 0x001FC62A File Offset: 0x001FA82A
	public Response SetRightsManagementCompanyProperties(SetRightsManagementCompanyPropertiesRequest request)
	{
		return base.Channel.SetRightsManagementCompanyProperties(request);
	}

	// Token: 0x06003DCA RID: 15818 RVA: 0x001FC638 File Offset: 0x001FA838
	public IAsyncResult BeginSetRightsManagementCompanyProperties(SetRightsManagementCompanyPropertiesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetRightsManagementCompanyProperties(request, callback, asyncState);
	}

	// Token: 0x06003DCB RID: 15819 RVA: 0x001FC648 File Offset: 0x001FA848
	public Response EndSetRightsManagementCompanyProperties(IAsyncResult result)
	{
		return base.Channel.EndSetRightsManagementCompanyProperties(result);
	}

	// Token: 0x06003DCC RID: 15820 RVA: 0x001FC656 File Offset: 0x001FA856
	public Response PurgeRightsManagementCompanyProperties(Request request)
	{
		return base.Channel.PurgeRightsManagementCompanyProperties(request);
	}

	// Token: 0x06003DCD RID: 15821 RVA: 0x001FC664 File Offset: 0x001FA864
	public IAsyncResult BeginPurgeRightsManagementCompanyProperties(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginPurgeRightsManagementCompanyProperties(request, callback, asyncState);
	}

	// Token: 0x06003DCE RID: 15822 RVA: 0x001FC674 File Offset: 0x001FA874
	public Response EndPurgeRightsManagementCompanyProperties(IAsyncResult result)
	{
		return base.Channel.EndPurgeRightsManagementCompanyProperties(result);
	}

	// Token: 0x06003DCF RID: 15823 RVA: 0x001FC682 File Offset: 0x001FA882
	public GetRightsManagementCompanyPropertiesResponse GetRightsManagementCompanyProperties(Request request)
	{
		return base.Channel.GetRightsManagementCompanyProperties(request);
	}

	// Token: 0x06003DD0 RID: 15824 RVA: 0x001FC690 File Offset: 0x001FA890
	public IAsyncResult BeginGetRightsManagementCompanyProperties(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetRightsManagementCompanyProperties(request, callback, asyncState);
	}

	// Token: 0x06003DD1 RID: 15825 RVA: 0x001FC6A0 File Offset: 0x001FA8A0
	public GetRightsManagementCompanyPropertiesResponse EndGetRightsManagementCompanyProperties(IAsyncResult result)
	{
		return base.Channel.EndGetRightsManagementCompanyProperties(result);
	}

	// Token: 0x06003DD2 RID: 15826 RVA: 0x001FC6AE File Offset: 0x001FA8AE
	public GetTenantsByAlternativeSecurityIdResponse GetTenantsByAlternativeSecurityId(GetTenantsByAlternativeSecurityIdRequest request)
	{
		return base.Channel.GetTenantsByAlternativeSecurityId(request);
	}

	// Token: 0x06003DD3 RID: 15827 RVA: 0x001FC6BC File Offset: 0x001FA8BC
	public IAsyncResult BeginGetTenantsByAlternativeSecurityId(GetTenantsByAlternativeSecurityIdRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetTenantsByAlternativeSecurityId(request, callback, asyncState);
	}

	// Token: 0x06003DD4 RID: 15828 RVA: 0x001FC6CC File Offset: 0x001FA8CC
	public GetTenantsByAlternativeSecurityIdResponse EndGetTenantsByAlternativeSecurityId(IAsyncResult result)
	{
		return base.Channel.EndGetTenantsByAlternativeSecurityId(result);
	}

	// Token: 0x06003DD5 RID: 15829 RVA: 0x001FC6DA File Offset: 0x001FA8DA
	public Response SetTenantCustomizationData(SetTenantCustomizationDataRequest request)
	{
		return base.Channel.SetTenantCustomizationData(request);
	}

	// Token: 0x06003DD6 RID: 15830 RVA: 0x001FC6E8 File Offset: 0x001FA8E8
	public IAsyncResult BeginSetTenantCustomizationData(SetTenantCustomizationDataRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetTenantCustomizationData(request, callback, asyncState);
	}

	// Token: 0x06003DD7 RID: 15831 RVA: 0x001FC6F8 File Offset: 0x001FA8F8
	public Response EndSetTenantCustomizationData(IAsyncResult result)
	{
		return base.Channel.EndSetTenantCustomizationData(result);
	}

	// Token: 0x06003DD8 RID: 15832 RVA: 0x001FC706 File Offset: 0x001FA906
	public GetTenantCustomizationDataResponse GetTenantCustomizationData(Request request)
	{
		return base.Channel.GetTenantCustomizationData(request);
	}

	// Token: 0x06003DD9 RID: 15833 RVA: 0x001FC714 File Offset: 0x001FA914
	public IAsyncResult BeginGetTenantCustomizationData(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetTenantCustomizationData(request, callback, asyncState);
	}

	// Token: 0x06003DDA RID: 15834 RVA: 0x001FC724 File Offset: 0x001FA924
	public GetTenantCustomizationDataResponse EndGetTenantCustomizationData(IAsyncResult result)
	{
		return base.Channel.EndGetTenantCustomizationData(result);
	}

	// Token: 0x06003DDB RID: 15835 RVA: 0x001FC732 File Offset: 0x001FA932
	public GetTenantTakeoverDataResponse GetTenantTakeoverData(Request request)
	{
		return base.Channel.GetTenantTakeoverData(request);
	}

	// Token: 0x06003DDC RID: 15836 RVA: 0x001FC740 File Offset: 0x001FA940
	public IAsyncResult BeginGetTenantTakeoverData(Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetTenantTakeoverData(request, callback, asyncState);
	}

	// Token: 0x06003DDD RID: 15837 RVA: 0x001FC750 File Offset: 0x001FA950
	public GetTenantTakeoverDataResponse EndGetTenantTakeoverData(IAsyncResult result)
	{
		return base.Channel.EndGetTenantTakeoverData(result);
	}

	// Token: 0x06003DDE RID: 15838 RVA: 0x001FC75E File Offset: 0x001FA95E
	public ListDirSyncProvisioningErrorsResponse ListDirSyncProvisioningErrors(ListDirSyncProvisioningErrorsRequest request)
	{
		return base.Channel.ListDirSyncProvisioningErrors(request);
	}

	// Token: 0x06003DDF RID: 15839 RVA: 0x001FC76C File Offset: 0x001FA96C
	public IAsyncResult BeginListDirSyncProvisioningErrors(ListDirSyncProvisioningErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListDirSyncProvisioningErrors(request, callback, asyncState);
	}

	// Token: 0x06003DE0 RID: 15840 RVA: 0x001FC77C File Offset: 0x001FA97C
	public ListDirSyncProvisioningErrorsResponse EndListDirSyncProvisioningErrors(IAsyncResult result)
	{
		return base.Channel.EndListDirSyncProvisioningErrors(result);
	}

	// Token: 0x06003DE1 RID: 15841 RVA: 0x001FC78A File Offset: 0x001FA98A
	public NavigateDirSyncProvisioningErrorsResponse NavigateDirSyncProvisioningErrors(NavigateDirSyncProvisioningErrorsRequest request)
	{
		return base.Channel.NavigateDirSyncProvisioningErrors(request);
	}

	// Token: 0x06003DE2 RID: 15842 RVA: 0x001FC798 File Offset: 0x001FA998
	public IAsyncResult BeginNavigateDirSyncProvisioningErrors(NavigateDirSyncProvisioningErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateDirSyncProvisioningErrors(request, callback, asyncState);
	}

	// Token: 0x06003DE3 RID: 15843 RVA: 0x001FC7A8 File Offset: 0x001FA9A8
	public NavigateDirSyncProvisioningErrorsResponse EndNavigateDirSyncProvisioningErrors(IAsyncResult result)
	{
		return base.Channel.EndNavigateDirSyncProvisioningErrors(result);
	}

	// Token: 0x06003DE4 RID: 15844 RVA: 0x001FC7B6 File Offset: 0x001FA9B6
	public Response RemoveContact(RemoveContactRequest request)
	{
		return base.Channel.RemoveContact(request);
	}

	// Token: 0x06003DE5 RID: 15845 RVA: 0x001FC7C4 File Offset: 0x001FA9C4
	public IAsyncResult BeginRemoveContact(RemoveContactRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveContact(request, callback, asyncState);
	}

	// Token: 0x06003DE6 RID: 15846 RVA: 0x001FC7D4 File Offset: 0x001FA9D4
	public Response EndRemoveContact(IAsyncResult result)
	{
		return base.Channel.EndRemoveContact(result);
	}

	// Token: 0x06003DE7 RID: 15847 RVA: 0x001FC7E2 File Offset: 0x001FA9E2
	public GetContactResponse GetContact(GetContactRequest request)
	{
		return base.Channel.GetContact(request);
	}

	// Token: 0x06003DE8 RID: 15848 RVA: 0x001FC7F0 File Offset: 0x001FA9F0
	public IAsyncResult BeginGetContact(GetContactRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetContact(request, callback, asyncState);
	}

	// Token: 0x06003DE9 RID: 15849 RVA: 0x001FC800 File Offset: 0x001FAA00
	public GetContactResponse EndGetContact(IAsyncResult result)
	{
		return base.Channel.EndGetContact(result);
	}

	// Token: 0x06003DEA RID: 15850 RVA: 0x001FC80E File Offset: 0x001FAA0E
	public ListContactsResponse ListContacts(ListContactsRequest request)
	{
		return base.Channel.ListContacts(request);
	}

	// Token: 0x06003DEB RID: 15851 RVA: 0x001FC81C File Offset: 0x001FAA1C
	public IAsyncResult BeginListContacts(ListContactsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListContacts(request, callback, asyncState);
	}

	// Token: 0x06003DEC RID: 15852 RVA: 0x001FC82C File Offset: 0x001FAA2C
	public ListContactsResponse EndListContacts(IAsyncResult result)
	{
		return base.Channel.EndListContacts(result);
	}

	// Token: 0x06003DED RID: 15853 RVA: 0x001FC83A File Offset: 0x001FAA3A
	public ListContactReferencesResponse ListContactReferences(ListContactReferencesRequest request)
	{
		return base.Channel.ListContactReferences(request);
	}

	// Token: 0x06003DEE RID: 15854 RVA: 0x001FC848 File Offset: 0x001FAA48
	public IAsyncResult BeginListContactReferences(ListContactReferencesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListContactReferences(request, callback, asyncState);
	}

	// Token: 0x06003DEF RID: 15855 RVA: 0x001FC858 File Offset: 0x001FAA58
	public ListContactReferencesResponse EndListContactReferences(IAsyncResult result)
	{
		return base.Channel.EndListContactReferences(result);
	}

	// Token: 0x06003DF0 RID: 15856 RVA: 0x001FC866 File Offset: 0x001FAA66
	public NavigateContactReferenceResultsResponse NavigateContactReferenceResults(NavigateContactReferenceResultsRequest request)
	{
		return base.Channel.NavigateContactReferenceResults(request);
	}

	// Token: 0x06003DF1 RID: 15857 RVA: 0x001FC874 File Offset: 0x001FAA74
	public IAsyncResult BeginNavigateContactReferenceResults(NavigateContactReferenceResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateContactReferenceResults(request, callback, asyncState);
	}

	// Token: 0x06003DF2 RID: 15858 RVA: 0x001FC884 File Offset: 0x001FAA84
	public NavigateContactReferenceResultsResponse EndNavigateContactReferenceResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateContactReferenceResults(result);
	}

	// Token: 0x06003DF3 RID: 15859 RVA: 0x001FC892 File Offset: 0x001FAA92
	public NavigateContactResultsResponse NavigateContactResults(NavigateContactResultsRequest request)
	{
		return base.Channel.NavigateContactResults(request);
	}

	// Token: 0x06003DF4 RID: 15860 RVA: 0x001FC8A0 File Offset: 0x001FAAA0
	public IAsyncResult BeginNavigateContactResults(NavigateContactResultsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginNavigateContactResults(request, callback, asyncState);
	}

	// Token: 0x06003DF5 RID: 15861 RVA: 0x001FC8B0 File Offset: 0x001FAAB0
	public NavigateContactResultsResponse EndNavigateContactResults(IAsyncResult result)
	{
		return base.Channel.EndNavigateContactResults(result);
	}

	// Token: 0x06003DF6 RID: 15862 RVA: 0x001FC8BE File Offset: 0x001FAABE
	public GetContactErrorsResponse GetContactErrors(GetContactErrorsRequest request)
	{
		return base.Channel.GetContactErrors(request);
	}

	// Token: 0x06003DF7 RID: 15863 RVA: 0x001FC8CC File Offset: 0x001FAACC
	public IAsyncResult BeginGetContactErrors(GetContactErrorsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetContactErrors(request, callback, asyncState);
	}

	// Token: 0x06003DF8 RID: 15864 RVA: 0x001FC8DC File Offset: 0x001FAADC
	public GetContactErrorsResponse EndGetContactErrors(IAsyncResult result)
	{
		return base.Channel.EndGetContactErrors(result);
	}

	// Token: 0x06003DF9 RID: 15865 RVA: 0x001FC8EA File Offset: 0x001FAAEA
	public Response RetryContactProvisioning(RetryContactProvisioningRequest request)
	{
		return base.Channel.RetryContactProvisioning(request);
	}

	// Token: 0x06003DFA RID: 15866 RVA: 0x001FC8F8 File Offset: 0x001FAAF8
	public IAsyncResult BeginRetryContactProvisioning(RetryContactProvisioningRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRetryContactProvisioning(request, callback, asyncState);
	}

	// Token: 0x06003DFB RID: 15867 RVA: 0x001FC908 File Offset: 0x001FAB08
	public Response EndRetryContactProvisioning(IAsyncResult result)
	{
		return base.Channel.EndRetryContactProvisioning(result);
	}

	// Token: 0x06003DFC RID: 15868 RVA: 0x001FC916 File Offset: 0x001FAB16
	public AddDomainResponse AddDomain(AddDomainRequest request)
	{
		return base.Channel.AddDomain(request);
	}

	// Token: 0x06003DFD RID: 15869 RVA: 0x001FC924 File Offset: 0x001FAB24
	public IAsyncResult BeginAddDomain(AddDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddDomain(request, callback, asyncState);
	}

	// Token: 0x06003DFE RID: 15870 RVA: 0x001FC934 File Offset: 0x001FAB34
	public AddDomainResponse EndAddDomain(IAsyncResult result)
	{
		return base.Channel.EndAddDomain(result);
	}

	// Token: 0x06003DFF RID: 15871 RVA: 0x001FC942 File Offset: 0x001FAB42
	public Response VerifyDomain(VerifyDomainRequest request)
	{
		return base.Channel.VerifyDomain(request);
	}

	// Token: 0x06003E00 RID: 15872 RVA: 0x001FC950 File Offset: 0x001FAB50
	public IAsyncResult BeginVerifyDomain(VerifyDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyDomain(request, callback, asyncState);
	}

	// Token: 0x06003E01 RID: 15873 RVA: 0x001FC960 File Offset: 0x001FAB60
	public Response EndVerifyDomain(IAsyncResult result)
	{
		return base.Channel.EndVerifyDomain(result);
	}

	// Token: 0x06003E02 RID: 15874 RVA: 0x001FC96E File Offset: 0x001FAB6E
	public VerifyDomain2Response VerifyDomain2(VerifyDomain2Request request)
	{
		return base.Channel.VerifyDomain2(request);
	}

	// Token: 0x06003E03 RID: 15875 RVA: 0x001FC97C File Offset: 0x001FAB7C
	public IAsyncResult BeginVerifyDomain2(VerifyDomain2Request request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyDomain2(request, callback, asyncState);
	}

	// Token: 0x06003E04 RID: 15876 RVA: 0x001FC98C File Offset: 0x001FAB8C
	public VerifyDomain2Response EndVerifyDomain2(IAsyncResult result)
	{
		return base.Channel.EndVerifyDomain2(result);
	}

	// Token: 0x06003E05 RID: 15877 RVA: 0x001FC99A File Offset: 0x001FAB9A
	public VerifyEmailVerifiedDomainResponse VerifyEmailVerifiedDomain(VerifyEmailVerifiedDomainRequest request)
	{
		return base.Channel.VerifyEmailVerifiedDomain(request);
	}

	// Token: 0x06003E06 RID: 15878 RVA: 0x001FC9A8 File Offset: 0x001FABA8
	public IAsyncResult BeginVerifyEmailVerifiedDomain(VerifyEmailVerifiedDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyEmailVerifiedDomain(request, callback, asyncState);
	}

	// Token: 0x06003E07 RID: 15879 RVA: 0x001FC9B8 File Offset: 0x001FABB8
	public VerifyEmailVerifiedDomainResponse EndVerifyEmailVerifiedDomain(IAsyncResult result)
	{
		return base.Channel.EndVerifyEmailVerifiedDomain(result);
	}

	// Token: 0x06003E08 RID: 15880 RVA: 0x001FC9C6 File Offset: 0x001FABC6
	public Response RemoveDomain(RemoveDomainRequest request)
	{
		return base.Channel.RemoveDomain(request);
	}

	// Token: 0x06003E09 RID: 15881 RVA: 0x001FC9D4 File Offset: 0x001FABD4
	public IAsyncResult BeginRemoveDomain(RemoveDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveDomain(request, callback, asyncState);
	}

	// Token: 0x06003E0A RID: 15882 RVA: 0x001FC9E4 File Offset: 0x001FABE4
	public Response EndRemoveDomain(IAsyncResult result)
	{
		return base.Channel.EndRemoveDomain(result);
	}

	// Token: 0x06003E0B RID: 15883 RVA: 0x001FC9F2 File Offset: 0x001FABF2
	public Response SetDomain(SetDomainRequest request)
	{
		return base.Channel.SetDomain(request);
	}

	// Token: 0x06003E0C RID: 15884 RVA: 0x001FCA00 File Offset: 0x001FAC00
	public IAsyncResult BeginSetDomain(SetDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetDomain(request, callback, asyncState);
	}

	// Token: 0x06003E0D RID: 15885 RVA: 0x001FCA10 File Offset: 0x001FAC10
	public Response EndSetDomain(IAsyncResult result)
	{
		return base.Channel.EndSetDomain(result);
	}

	// Token: 0x06003E0E RID: 15886 RVA: 0x001FCA1E File Offset: 0x001FAC1E
	public Response SetDomainAuthentication(SetDomainAuthenticationRequest request)
	{
		return base.Channel.SetDomainAuthentication(request);
	}

	// Token: 0x06003E0F RID: 15887 RVA: 0x001FCA2C File Offset: 0x001FAC2C
	public IAsyncResult BeginSetDomainAuthentication(SetDomainAuthenticationRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetDomainAuthentication(request, callback, asyncState);
	}

	// Token: 0x06003E10 RID: 15888 RVA: 0x001FCA3C File Offset: 0x001FAC3C
	public Response EndSetDomainAuthentication(IAsyncResult result)
	{
		return base.Channel.EndSetDomainAuthentication(result);
	}

	// Token: 0x06003E11 RID: 15889 RVA: 0x001FCA4A File Offset: 0x001FAC4A
	public GetDomainFederationSettingsResponse GetDomainFederationSettings(GetDomainFederationSettingsRequest request)
	{
		return base.Channel.GetDomainFederationSettings(request);
	}

	// Token: 0x06003E12 RID: 15890 RVA: 0x001FCA58 File Offset: 0x001FAC58
	public IAsyncResult BeginGetDomainFederationSettings(GetDomainFederationSettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomainFederationSettings(request, callback, asyncState);
	}

	// Token: 0x06003E13 RID: 15891 RVA: 0x001FCA68 File Offset: 0x001FAC68
	public GetDomainFederationSettingsResponse EndGetDomainFederationSettings(IAsyncResult result)
	{
		return base.Channel.EndGetDomainFederationSettings(result);
	}

	// Token: 0x06003E14 RID: 15892 RVA: 0x001FCA76 File Offset: 0x001FAC76
	public Response SetDomainFederationSettings(SetDomainFederationSettingsRequest request)
	{
		return base.Channel.SetDomainFederationSettings(request);
	}

	// Token: 0x06003E15 RID: 15893 RVA: 0x001FCA84 File Offset: 0x001FAC84
	public IAsyncResult BeginSetDomainFederationSettings(SetDomainFederationSettingsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetDomainFederationSettings(request, callback, asyncState);
	}

	// Token: 0x06003E16 RID: 15894 RVA: 0x001FCA94 File Offset: 0x001FAC94
	public Response EndSetDomainFederationSettings(IAsyncResult result)
	{
		return base.Channel.EndSetDomainFederationSettings(result);
	}

	// Token: 0x06003E17 RID: 15895 RVA: 0x001FCAA2 File Offset: 0x001FACA2
	public GetDomainResponse GetDomain(GetDomainRequest request)
	{
		return base.Channel.GetDomain(request);
	}

	// Token: 0x06003E18 RID: 15896 RVA: 0x001FCAB0 File Offset: 0x001FACB0
	public IAsyncResult BeginGetDomain(GetDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomain(request, callback, asyncState);
	}

	// Token: 0x06003E19 RID: 15897 RVA: 0x001FCAC0 File Offset: 0x001FACC0
	public GetDomainResponse EndGetDomain(IAsyncResult result)
	{
		return base.Channel.EndGetDomain(result);
	}

	// Token: 0x06003E1A RID: 15898 RVA: 0x001FCACE File Offset: 0x001FACCE
	public ListDomainsResponse ListDomains(ListDomainsRequest request)
	{
		return base.Channel.ListDomains(request);
	}

	// Token: 0x06003E1B RID: 15899 RVA: 0x001FCADC File Offset: 0x001FACDC
	public IAsyncResult BeginListDomains(ListDomainsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginListDomains(request, callback, asyncState);
	}

	// Token: 0x06003E1C RID: 15900 RVA: 0x001FCAEC File Offset: 0x001FACEC
	public ListDomainsResponse EndListDomains(IAsyncResult result)
	{
		return base.Channel.EndListDomains(result);
	}

	// Token: 0x06003E1D RID: 15901 RVA: 0x001FCAFA File Offset: 0x001FACFA
	public GetDomainCapabilityDnsResponse GetDomainCapabilityDns(GetDomainCapabilityDnsRequest request)
	{
		return base.Channel.GetDomainCapabilityDns(request);
	}

	// Token: 0x06003E1E RID: 15902 RVA: 0x001FCB08 File Offset: 0x001FAD08
	public IAsyncResult BeginGetDomainCapabilityDns(GetDomainCapabilityDnsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomainCapabilityDns(request, callback, asyncState);
	}

	// Token: 0x06003E1F RID: 15903 RVA: 0x001FCB18 File Offset: 0x001FAD18
	public GetDomainCapabilityDnsResponse EndGetDomainCapabilityDns(IAsyncResult result)
	{
		return base.Channel.EndGetDomainCapabilityDns(result);
	}

	// Token: 0x06003E20 RID: 15904 RVA: 0x001FCB26 File Offset: 0x001FAD26
	public GetDomainVerificationDnsResponse GetDomainVerificationDns(GetDomainVerificationDnsRequest request)
	{
		return base.Channel.GetDomainVerificationDns(request);
	}

	// Token: 0x06003E21 RID: 15905 RVA: 0x001FCB34 File Offset: 0x001FAD34
	public IAsyncResult BeginGetDomainVerificationDns(GetDomainVerificationDnsRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginGetDomainVerificationDns(request, callback, asyncState);
	}

	// Token: 0x06003E22 RID: 15906 RVA: 0x001FCB44 File Offset: 0x001FAD44
	public GetDomainVerificationDnsResponse EndGetDomainVerificationDns(IAsyncResult result)
	{
		return base.Channel.EndGetDomainVerificationDns(result);
	}

	// Token: 0x06003E23 RID: 15907 RVA: 0x001FCB52 File Offset: 0x001FAD52
	public VerifyDomainCapabilityResponse VerifyDomainCapability(VerifyDomainCapabilityRequest request)
	{
		return base.Channel.VerifyDomainCapability(request);
	}

	// Token: 0x06003E24 RID: 15908 RVA: 0x001FCB60 File Offset: 0x001FAD60
	public IAsyncResult BeginVerifyDomainCapability(VerifyDomainCapabilityRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginVerifyDomainCapability(request, callback, asyncState);
	}

	// Token: 0x06003E25 RID: 15909 RVA: 0x001FCB70 File Offset: 0x001FAD70
	public VerifyDomainCapabilityResponse EndVerifyDomainCapability(IAsyncResult result)
	{
		return base.Channel.EndVerifyDomainCapability(result);
	}

	// Token: 0x06003E26 RID: 15910 RVA: 0x001FCB7E File Offset: 0x001FAD7E
	public AddVerifiedDomainResponse AddVerifiedDomain(AddVerifiedDomainRequest request)
	{
		return base.Channel.AddVerifiedDomain(request);
	}

	// Token: 0x06003E27 RID: 15911 RVA: 0x001FCB8C File Offset: 0x001FAD8C
	public IAsyncResult BeginAddVerifiedDomain(AddVerifiedDomainRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginAddVerifiedDomain(request, callback, asyncState);
	}

	// Token: 0x06003E28 RID: 15912 RVA: 0x001FCB9C File Offset: 0x001FAD9C
	public AddVerifiedDomainResponse EndAddVerifiedDomain(IAsyncResult result)
	{
		return base.Channel.EndAddVerifiedDomain(result);
	}

	// Token: 0x06003E29 RID: 15913 RVA: 0x001FCBAA File Offset: 0x001FADAA
	public Response UpdateDomainProperties(UpdateDomainPropertiesRequest request)
	{
		return base.Channel.UpdateDomainProperties(request);
	}

	// Token: 0x06003E2A RID: 15914 RVA: 0x001FCBB8 File Offset: 0x001FADB8
	public IAsyncResult BeginUpdateDomainProperties(UpdateDomainPropertiesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginUpdateDomainProperties(request, callback, asyncState);
	}

	// Token: 0x06003E2B RID: 15915 RVA: 0x001FCBC8 File Offset: 0x001FADC8
	public Response EndUpdateDomainProperties(IAsyncResult result)
	{
		return base.Channel.EndUpdateDomainProperties(result);
	}

	// Token: 0x06003E2C RID: 15916 RVA: 0x001FCBD6 File Offset: 0x001FADD6
	public Response RemoveGroupLicenses(RemoveGroupLicensesRequest request)
	{
		return base.Channel.RemoveGroupLicenses(request);
	}

	// Token: 0x06003E2D RID: 15917 RVA: 0x001FCBE4 File Offset: 0x001FADE4
	public IAsyncResult BeginRemoveGroupLicenses(RemoveGroupLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginRemoveGroupLicenses(request, callback, asyncState);
	}

	// Token: 0x06003E2E RID: 15918 RVA: 0x001FCBF4 File Offset: 0x001FADF4
	public Response EndRemoveGroupLicenses(IAsyncResult result)
	{
		return base.Channel.EndRemoveGroupLicenses(result);
	}

	// Token: 0x06003E2F RID: 15919 RVA: 0x001FCC02 File Offset: 0x001FAE02
	public Response SetGroupLicenses(SetGroupLicensesRequest request)
	{
		return base.Channel.SetGroupLicenses(request);
	}

	// Token: 0x06003E30 RID: 15920 RVA: 0x001FCC10 File Offset: 0x001FAE10
	public IAsyncResult BeginSetGroupLicenses(SetGroupLicensesRequest request, AsyncCallback callback, object asyncState)
	{
		return base.Channel.BeginSetGroupLicenses(request, callback, asyncState);
	}

	// Token: 0x06003E31 RID: 15921 RVA: 0x001FCC20 File Offset: 0x001FAE20
	public Response EndSetGroupLicenses(IAsyncResult result)
	{
		return base.Channel.EndSetGroupLicenses(result);
	}
}
