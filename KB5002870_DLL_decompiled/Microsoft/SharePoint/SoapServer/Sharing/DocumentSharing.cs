using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client.Services;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
[BasicHttpBindingServiceMetadataExchangeEndpoint]
[WCFDynamicAuthSchemeBehavior]
public class DocumentSharing : IDocumentSharing
{
	private const string DS_ComponentName = "DocumentSharing Web Service";

	public GetHostSharingCapabilitiesResponse GetHostSharingCapabilities(GetHostSharingCapabilitiesRequest getHostSharingCapabilitiesRequest)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSharing.GetHostSharingCapabilities", TaggingUtilities.ReserveTag(5584002u), TaggingUtilities.ReserveTag(5584003u), TaggingUtilities.ReserveTag(5584004u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPMonitoredScope val2 = new SPMonitoredScope(GetType().Name + ".GetHostSharingCapabilities()");
			try
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (getHostSharingCapabilitiesRequest.BaseRequest == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584005u), "BaseRequestNotFound", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(1), SPResource.GetString(CultureInfo.CurrentCulture, "BaseRequestNotFound", new object[0]));
					}
					if (getHostSharingCapabilitiesRequest.Document == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584006u), "EmptyDocumentObject", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentObject", new object[0]));
					}
					if (getHostSharingCapabilitiesRequest.Document != null && getHostSharingCapabilitiesRequest.Document.IdentifierType != DocumentIdentifierType.WebUrl)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584007u), "InvalidDocumentIdType", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(10), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDocumentIdType", new object[0]));
					}
					string identifier = getHostSharingCapabilitiesRequest.Document.Identifier;
					Exception ex = BuildDocumentNotFoundException(identifier);
					try
					{
						DocumentInformation documentInfo = new DocumentInformation(identifier, ex);
						GetHostSharingCapabilitiesResponse result = BuildGetHostSharingCapabilitiesResponse(documentInfo);
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						return result;
					}
					catch (FileNotFoundException ex2)
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(18227472u), (Exception)ex2, (Dictionary<string, object>)null);
						throw ex;
					}
					catch (FaultException<SharingServerError> ex3)
					{
						if (ex3.Detail != null && ex3.Detail.ErrorCode == 3)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(18458120u), "Document not found failure.", (Dictionary<string, object>)null);
						}
						else if (ex3.Detail != null && ex3.Detail.ErrorCode == 0)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19931908u), "Access Denied", (Dictionary<string, object>)null);
						}
						throw;
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public GetUserSharingAttributesResponse GetUserSharingAttributes(GetUserSharingAttributesRequest getUserSharingAttributesRequest)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSharing.GetUserSharingAttributes", TaggingUtilities.ReserveTag(5584008u), TaggingUtilities.ReserveTag(5584009u), TaggingUtilities.ReserveTag(5584010u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPMonitoredScope val2 = new SPMonitoredScope(GetType().Name + ".GetUserSharingAttributes()");
			try
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (getUserSharingAttributesRequest == null || getUserSharingAttributesRequest.BaseRequest == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584011u), "BaseRequestNotFound", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(1), SPResource.GetString(CultureInfo.CurrentCulture, "BaseRequestNotFound", new object[0]));
					}
					if (getUserSharingAttributesRequest.Document == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584012u), "EmptyDocumentObject", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentObject", new object[0]));
					}
					if (getUserSharingAttributesRequest.Document.IdentifierType != DocumentIdentifierType.WebUrl)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584013u), "InvalidDocumentIdType", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(10), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDocumentIdType", new object[0]));
					}
					string identifier = getUserSharingAttributesRequest.Document.Identifier;
					Exception ex = BuildDocumentNotFoundException(identifier);
					try
					{
						DocumentInformation documentInfo = new DocumentInformation(identifier, ex);
						GetUserSharingAttributesResponse result = BuildGetUserSharingAttributesResponse(documentInfo);
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						return result;
					}
					catch (FileNotFoundException ex2)
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(18227473u), (Exception)ex2, (Dictionary<string, object>)null);
						throw ex;
					}
					catch (FaultException<SharingServerError> ex3)
					{
						if (ex3.Detail != null && ex3.Detail.ErrorCode == 3)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(18458121u), "Document not found failure.", (Dictionary<string, object>)null);
						}
						if (ex3.Detail != null && ex3.Detail.ErrorCode == 0)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19931909u), "Access Denied or Item does not exist.", (Dictionary<string, object>)null);
						}
						throw;
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public GetPermissionsResponse GetPermissions(GetPermissionsRequest getPermissionsRequest)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("DocumentSharing.GetPermissions", TaggingUtilities.ReserveTag(5584014u), TaggingUtilities.ReserveTag(5584015u), TaggingUtilities.ReserveTag(5584016u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPMonitoredScope val = new SPMonitoredScope(GetType().Name + ".GetPermissions()");
			try
			{
				SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (getPermissionsRequest == null || getPermissionsRequest.BaseRequest == null)
					{
						((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5584017u), "BaseRequestNotFound", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(1), SPResource.GetString(CultureInfo.CurrentCulture, "BaseRequestNotFound", new object[0]));
					}
					if (getPermissionsRequest.Document == null)
					{
						((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5584018u), "EmptyDocumentObject", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentObject", new object[0]));
					}
					if (getPermissionsRequest.Document.IdentifierType != DocumentIdentifierType.WebUrl)
					{
						((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5584019u), "InvalidDocumentIdType", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(10), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDocumentIdType", new object[0]));
					}
					if (getPermissionsRequest.Document.Identifier == null)
					{
						((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5584020u), "EmptyDocumentId", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentId", new object[0]));
					}
					try
					{
						string identifier = getPermissionsRequest.Document.Identifier;
						DocumentInformation documentInfo = new DocumentInformation(identifier, BuildDocumentNotFoundException(identifier));
						Role currentUserRole = GetCurrentUserRole(documentInfo);
						if (currentUserRole != Role.Owner && !documentInfo.MembersCanShare)
						{
							if (documentInfo.IsDocumentSharingSupported)
							{
								((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(5584021u), "DeniedAccess", (Dictionary<string, object>)null);
								throw new FaultException<SharingServerError>(new SharingServerError(0), SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { getPermissionsRequest.Document.Identifier }));
							}
							((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5584022u), "UnsupportedMethod", (Dictionary<string, object>)null);
							throw new FaultException<SharingServerError>(new SharingServerError(17), SPResource.GetString(CultureInfo.CurrentCulture, "UnsupportedMethod", new object[2]
							{
								"GetPermissions()",
								getPermissionsRequest.Document.Identifier
							}));
						}
						if (documentInfo.IsDocumentSharingSupported)
						{
							return SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<GetPermissionsResponse>(documentInfo.MembersCanShare, (Func<GetPermissionsResponse>)delegate
							{
								GetPermissionsResponse userPermissions = GetUserPermissions(documentInfo, getPermissionsRequest.PrincipalDetailsView);
								((SPReliabilityMonitorBase)monitor).Success((Dictionary<string, object>)null);
								return userPermissions;
							});
						}
						((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5584023u), "UnsupportedMethod", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(17), SPResource.GetString(CultureInfo.CurrentCulture, "UnsupportedMethod", new object[2]
						{
							"GetPermissions()",
							getPermissionsRequest.Document.Identifier
						}));
					}
					catch (FileNotFoundException ex)
					{
						((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(20013513u), (Exception)ex, (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentId", new object[0]));
					}
					catch (FaultException<SharingServerError> ex2)
					{
						if (ex2.Detail != null && ex2.Detail.ErrorCode == 3)
						{
							((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(20013514u), "Document not found", (Dictionary<string, object>)null);
						}
						throw;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	public SetPermissionsResponse SetPermissions(SetPermissionsRequest setPermissionsRequest)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSharing.SetPermissions", TaggingUtilities.ReserveTag(5584024u), TaggingUtilities.ReserveTag(5584025u), TaggingUtilities.ReserveTag(5584026u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPMonitoredScope val2 = new SPMonitoredScope(GetType().Name + ".SetPermissions()");
			try
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (setPermissionsRequest == null || setPermissionsRequest.BaseRequest == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584027u), "BaseRequestNotFound", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(1), SPResource.GetString(CultureInfo.CurrentCulture, "BaseRequestNotFound", new object[0]));
					}
					if (setPermissionsRequest.Document == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584028u), "EmptyDocumentObject", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(7), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentObject", new object[0]));
					}
					if (setPermissionsRequest.Document.IdentifierType != DocumentIdentifierType.WebUrl)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584029u), "InvalidDocumentIdType", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(10), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDocumentIdType", new object[0]));
					}
					if (setPermissionsRequest.Document.Identifier == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584030u), "EmptyDocumentId", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentId", new object[0]));
					}
					string identifier = setPermissionsRequest.Document.Identifier;
					DocumentInformation val4 = new DocumentInformation(identifier, BuildDocumentNotFoundException(identifier));
					Role currentUserRole = GetCurrentUserRole(val4);
					if (currentUserRole != Role.Owner && !val4.MembersCanShare)
					{
						if (val4.IsDocumentSharingSupported)
						{
							((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584031u), "DeniedAccess", (Dictionary<string, object>)null);
							throw new FaultException<SharingServerError>(new SharingServerError(0), SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { val4.DocId }));
						}
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584032u), "UnsupportedMethod", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(17), SPResource.GetString(CultureInfo.CurrentCulture, "UnsupportedMethod", new object[2] { "SetPermissions()", val4.DocId }));
					}
					if (val4.IsDocumentSharingSupported)
					{
						bool flag = val4.Web != null && val4.Web.WebTemplate == "SPSPERS";
						uint num = TaggingUtilities.ReserveTag(5584033u);
						string text = "This is an unexpected state and we should figure out what's going on.";
						if (currentUserRole != Role.Owner && val4.MembersCanShare)
						{
							if (flag)
							{
								num = TaggingUtilities.ReserveTag(5584034u);
								text = "A Member is sharing on OneDrive through the Rich Client.";
							}
							else
							{
								num = TaggingUtilities.ReserveTag(5584035u);
								text = "A Member is sharing NOT on OneDrive through the Rich Client.";
							}
						}
						else if (currentUserRole == Role.Owner)
						{
							if (flag)
							{
								num = TaggingUtilities.ReserveTag(5584064u);
								text = "A user with Manage Permissions is sharing on OneDrive through the Rich Client.";
							}
							else
							{
								num = TaggingUtilities.ReserveTag(5584065u);
								text = "A user with Manage Permissions is sharing on OneDrive through the Rich Client.";
							}
						}
						SPReliabilityMonitorBase.WriteUsageTag(num, text, (string)null, default(Guid), (Dictionary<string, object>)null, (string)null);
						SetPermissionsResponse result = SetPermissionsImpl(val4, setPermissionsRequest, val);
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						return result;
					}
					((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584066u), "UnsupportedMethod", (Dictionary<string, object>)null);
					throw new FaultException<SharingServerError>(new SharingServerError(17), SPResource.GetString(CultureInfo.CurrentCulture, "UnsupportedMethod", new object[2] { "SetPermissions()", val4.DocId }));
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public GetLinksResponse GetLinks(GetLinksRequest getLinksRequest)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Invalid comparison between Unknown and I4
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSharing.GetLinks", TaggingUtilities.ReserveTag(5584067u), TaggingUtilities.ReserveTag(5584068u), TaggingUtilities.ReserveTag(5584069u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPMonitoredScope val2 = new SPMonitoredScope(GetType().Name + ".GetLinks()");
			try
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (getLinksRequest == null || getLinksRequest.BaseRequest == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584070u), "BaseRequestNotFound", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(1), SPResource.GetString(CultureInfo.CurrentCulture, "BaseRequestNotFound", new object[0]));
					}
					if (getLinksRequest.Document == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584071u), "EmptyDocumentObject", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentObject", new object[0]));
					}
					if (getLinksRequest.Document.IdentifierType != DocumentIdentifierType.WebUrl)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584072u), "InvalidDocumentIdType", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(10), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDocumentIdType", new object[0]));
					}
					GetLinksResponse getLinksResponse = new GetLinksResponse();
					string identifier = getLinksRequest.Document.Identifier;
					try
					{
						DocumentInformation documentInfo = new DocumentInformation(identifier, BuildDocumentNotFoundException(identifier));
						if (!documentInfo.IsShareByLinkSupported)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5584073u), "AnonymousAccessNotAvailableMessage", (Dictionary<string, object>)null);
							throw new FaultException<SharingServerError>(new SharingServerError(17), SPResource.GetString(CultureInfo.CurrentCulture, "AnonymousAccessNotAvailableMessage", new object[0]));
						}
						if (!documentInfo.IsDocumentSharingSupported)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(5584074u, "UnsupportedMethod", (Dictionary<string, object>)null);
							throw new FaultException<SharingServerError>(new SharingServerError(17), SPResource.GetString(CultureInfo.CurrentCulture, "UnsupportedMethod", new object[2] { "GetLinks()", documentInfo.DocId }));
						}
						Role currentUserRole = GetCurrentUserRole(documentInfo);
						if (currentUserRole == Role.None)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5584075u), "AccessDenied", (Dictionary<string, object>)null);
							throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { documentInfo.DocId }) + " - GetLinks()");
						}
						string readLink = string.Empty;
						string editLink = string.Empty;
						SharingLinkKind linkKind = SPSharingSettingsManager.GetDefaultLinkKind(documentInfo.Web, documentInfo.Securable);
						if ((int)linkKind == 1)
						{
							readLink = SPObjectSharingInformation.GetDirectUrl(documentInfo.ListItem, false);
							editLink = readLink;
						}
						else
						{
							SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(documentInfo.MembersCanShare, (Action)delegate
							{
								//IL_0001: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Invalid comparison between Unknown and I4
								//IL_000a: Unknown result type (might be due to invalid IL or missing references)
								//IL_0010: Invalid comparison between Unknown and I4
								//IL_0020: Unknown result type (might be due to invalid IL or missing references)
								//IL_002c: Unknown result type (might be due to invalid IL or missing references)
								//IL_0018: Unknown result type (might be due to invalid IL or missing references)
								SharingType val4 = (SharingType)(((int)linkKind == 3 || (int)linkKind == 2) ? 2 : ((int)documentInfo.ShareByLinkType));
								SPDocumentSharingManager.GetDocumentLinks(documentInfo.ListItem, val4, ref readLink, ref editLink, false);
							});
						}
						getLinksResponse.TokenizedViewLink = readLink;
						if (currentUserRole == Role.Owner || currentUserRole == Role.Edit)
						{
							getLinksResponse.TokenizedEditLink = editLink;
						}
					}
					catch (FileNotFoundException ex)
					{
						ULS.SendTraceTag(1341023u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex.Message,
							ex.ToString()
						});
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5584076u), ex.Message, (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(3), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "DocumentNotFound", new object[1] { identifier }));
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(1341024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex2.Message,
							ex2.ToString()
						});
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584077u), ex2.Message, (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { identifier }) + " - " + ex2.Message);
					}
					catch (UnauthorizedAccessException ex3)
					{
						ULS.SendTraceTag(1341025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex3.Message,
							ex3.ToString()
						});
						((SPReliabilityMonitorBase)val).ExpectedFailure(5584078u, ex3.Message, (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { identifier }) + " - " + ex3.Message);
					}
					catch (InvalidOperationException ex4)
					{
						ULS.SendTraceTag(1341026u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex4.Message,
							ex4.ToString()
						});
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584079u), ex4.Message, (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { identifier }) + " - " + ex4.Message);
					}
					catch (FaultException<SharingServerError> ex5)
					{
						if (ex5.Detail != null && ex5.Detail.ErrorCode == 3)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(18458122u), "Document not found failure.", (Dictionary<string, object>)null);
						}
						else if (ex5.Detail != null && ex5.Detail.ErrorCode == 0)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19273178u), "Access denied", (Dictionary<string, object>)null);
						}
						else if (ex5.Detail != null && ex5.Detail.ErrorCode == 25 && ex5.Message.Contains("Item does not exist"))
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710018u), "GetCurrentUserRole could not find Item", (Dictionary<string, object>)null);
						}
						else
						{
							((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584080u), ex5.Message, (Dictionary<string, object>)null);
						}
						throw;
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(1341027u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "{0}.GetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex6.Message,
							ex6.ToString()
						});
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584081u), ex6.Message, (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { identifier }) + " - " + ex6.Message + " - " + ex6.ToString());
					}
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return getLinksResponse;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public SetLinksResponse SetLinks(SetLinksRequest setLinksRequest)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_06e5: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected I4, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected I4, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("DocumentSharing.SetLinks", TaggingUtilities.ReserveTag(5584082u), TaggingUtilities.ReserveTag(5584083u), TaggingUtilities.ReserveTag(5584084u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPMonitoredScope val2 = new SPMonitoredScope(GetType().Name + ".SetLinks()");
			try
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (setLinksRequest == null || setLinksRequest.BaseRequest == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584085u), "BaseRequestNotFound", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(1), SPResource.GetString(CultureInfo.CurrentCulture, "BaseRequestNotFound", new object[0]));
					}
					if (setLinksRequest.Document == null)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584086u), "EmptyDocumentObject", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(9), SPResource.GetString(CultureInfo.CurrentCulture, "EmptyDocumentObject", new object[0]));
					}
					if (setLinksRequest.Document.IdentifierType != DocumentIdentifierType.WebUrl)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584087u), "InvalidDocumentIdType", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(10), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidDocumentIdType", new object[0]));
					}
					if (setLinksRequest.TokenizedViewLinkAction != SetLinkAction.None && setLinksRequest.TokenizedViewLinkAction != SetLinkAction.Generate && setLinksRequest.TokenizedViewLinkAction != SetLinkAction.Clear)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584088u), "InvalidLinkAction", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(16), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidLinkAction", new object[0]));
					}
					if (setLinksRequest.TokenizedEditLinkAction != SetLinkAction.None && setLinksRequest.TokenizedEditLinkAction != SetLinkAction.Generate && setLinksRequest.TokenizedEditLinkAction != SetLinkAction.Clear)
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584089u), "InvalidLinkAction", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(11), SPResource.GetString(CultureInfo.CurrentCulture, "InvalidLinkAction", new object[0]));
					}
					SetLinksResponse setLinksResponse = new SetLinksResponse();
					string identifier = setLinksRequest.Document.Identifier;
					try
					{
						SetLinksCore(setLinksRequest, setLinksResponse, identifier);
					}
					catch (FileNotFoundException ex)
					{
						ULS.SendTraceTag(1341056u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex.Message,
							ex.ToString()
						});
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5584090u), "DocumentNotFound", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(3), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "DocumentNotFound", new object[1] { identifier }));
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(1341057u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex2.Message,
							ex2.ToString()
						});
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584091u), "OperationInvalid", (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { identifier }) + " - " + ex2.Message);
					}
					catch (UnauthorizedAccessException ex3)
					{
						ULS.SendTraceTag(1341058u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex3.Message,
							ex3.ToString()
						});
						ShareByLinkFailureReason val4 = default(ShareByLinkFailureReason);
						if (SPShareByLinkHelper.GetShareByLinkFailureReason((Exception)ex3, ref val4))
						{
							ShareByLinkFailureReason val5 = val4;
							switch (val5 - 12)
							{
							case 0:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19931910u), "Access Denied : User is Anonymous Guest", (Dictionary<string, object>)null);
								break;
							case 1:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19931911u), "Access Denied : User does not have enough permissions", (Dictionary<string, object>)null);
								break;
							default:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19931912u), (Exception)ex3, (Dictionary<string, object>)null);
								break;
							}
						}
						else
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5584092u), "DeniedAccess", (Dictionary<string, object>)null);
						}
						throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { identifier }) + " - " + ex3.Message);
					}
					catch (InvalidOperationException ex4)
					{
						ULS.SendTraceTag(1341059u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex4.Message,
							ex4.ToString()
						});
						ShareByLinkFailureReason val6 = default(ShareByLinkFailureReason);
						if (SPShareByLinkHelper.GetShareByLinkFailureReason((Exception)ex4, ref val6))
						{
							ShareByLinkFailureReason val7 = val6;
							switch (val7 - 1)
							{
							case 0:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710019u), "ForceCheckoutEditLink", (Dictionary<string, object>)null);
								break;
							case 1:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710020u), "ShareByLink Disabled", (Dictionary<string, object>)null);
								break;
							case 2:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710021u), "NotSupportedByWOPI", (Dictionary<string, object>)null);
								break;
							case 3:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710022u), (Exception)ex4, (Dictionary<string, object>)null);
								break;
							case 10:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19931913u), (Exception)ex4, (Dictionary<string, object>)null);
								break;
							case 4:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710023u), "ParentListIsPrivate", (Dictionary<string, object>)null);
								break;
							case 5:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710024u), "DocLibIsCatalog", (Dictionary<string, object>)null);
								break;
							case 6:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710025u), "IRMIsEnabled", (Dictionary<string, object>)null);
								break;
							case 7:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710026u), "NonClaimsWebapp", (Dictionary<string, object>)null);
								break;
							case 8:
								((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(19710027u), (Exception)ex4, (Dictionary<string, object>)null);
								break;
							case 9:
								((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(19710028u), (Exception)ex4, (Dictionary<string, object>)null);
								break;
							case 13:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19972830u), "DocumentIsProtectedByDLP", (Dictionary<string, object>)null);
								break;
							case 14:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19961409u), "AnonymousEditLinkNotAllowedByTenant", (Dictionary<string, object>)null);
								break;
							case 15:
								((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19961410u), "UserBlockedByWhoCanShareSettings", (Dictionary<string, object>)null);
								break;
							default:
								((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(19710029u), (Exception)ex4, (Dictionary<string, object>)null);
								break;
							}
						}
						else
						{
							((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584093u), "OperationInvalid", (Dictionary<string, object>)null);
						}
						throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { identifier }) + " - " + ex4.Message);
					}
					catch (FaultException<SharingServerError> ex5)
					{
						if (ex5.Detail != null && ex5.Detail.ErrorCode == 3)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(18458123u), "Document not found failure.", (Dictionary<string, object>)null);
						}
						else if (ex5.Detail != null && ex5.Detail.ErrorCode == 0)
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(20013515u), "Access denied", (Dictionary<string, object>)null);
						}
						else
						{
							((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584094u), ex5.Message, (Dictionary<string, object>)null);
						}
						throw;
					}
					catch (SPException ex6)
					{
						SPException ex7 = ex6;
						switch (ex7.ErrorCode)
						{
						case -2130575132:
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710030u), (Exception)(object)ex7, (Dictionary<string, object>)null);
							break;
						case -2147023080:
						case -2130575282:
						case -2130245277:
						case -2130239147:
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710031u), (Exception)(object)ex7, (Dictionary<string, object>)null);
							break;
						case -2130575306:
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19710032u), (Exception)(object)ex7, (Dictionary<string, object>)null);
							break;
						default:
							((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(19710033u), (Exception)(object)ex7, (Dictionary<string, object>)null);
							break;
						}
						throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { identifier }) + " - " + ((Exception)(object)ex7).Message);
					}
					catch (Exception ex8)
					{
						ULS.SendTraceTag(1341060u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "{0}.SetLinks:{1}:{2}", new object[3]
						{
							"DocumentSharing Web Service",
							ex8.Message,
							ex8.ToString()
						});
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5584095u), ex8.Message, (Dictionary<string, object>)null);
						throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { identifier }) + " - " + ex8.Message + " - " + ex8.ToString());
					}
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return setLinksResponse;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public string[] GetVersions()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(GetType().Name + ".GetVersions()");
		try
		{
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				return DocumentSharingWebServiceConstants.SupportedVersions;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static Role MapToRole(SPBasePermissions effectivePermissions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Role result = Role.None;
		Role val = DocumentInformation.MapToRole(effectivePermissions);
		Role val2 = val;
		switch ((int)val2)
		{
		case 0:
			result = Role.None;
			break;
		case 1:
			result = Role.View;
			break;
		case 6:
			result = Role.View;
			break;
		case 2:
			result = Role.Edit;
			break;
		case 3:
			result = Role.Owner;
			break;
		default:
			ULS.SendTraceTag(5019282u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.MapToRole:{1}", new object[2]
			{
				"DocumentSharing Web Service",
				"Unknown role: " + val
			});
			break;
		}
		return result;
	}

	private static Exception BuildDocumentNotFoundException(string docId)
	{
		return new FaultException<SharingServerError>(new SharingServerError(3), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "DocumentNotFound", new object[1] { docId }));
	}

	private void SetLinksCore(SetLinksRequest setLinksRequest, SetLinksResponse resp, string docId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		DocumentInformation documentInfo = new DocumentInformation(docId, BuildDocumentNotFoundException(docId));
		if (!documentInfo.IsShareByLinkSupported)
		{
			throw new FaultException<SharingServerError>(new SharingServerError(17), SPResource.GetString(CultureInfo.CurrentCulture, "AnonymousAccessNotAvailableMessage", new object[0]));
		}
		Role currentUserRole = GetCurrentUserRole(documentInfo);
		if (currentUserRole != Role.Owner && !documentInfo.MembersCanShare)
		{
			throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { docId }) + " - SetLinks()");
		}
		SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(documentInfo.MembersCanShare, (Action)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Invalid comparison between Unknown and I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Invalid comparison between Unknown and I4
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			SharingType val = documentInfo.ShareByLinkType;
			SharingLinkKind defaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(documentInfo.Web, documentInfo.Securable);
			if ((int)defaultLinkKind == 1)
			{
				resp.TokenizedViewLinkAction = SetLinkAction.None;
				resp.TokenizedEditLinkAction = SetLinkAction.None;
			}
			else
			{
				if ((int)defaultLinkKind == 3 || (int)defaultLinkKind == 2)
				{
					val = (SharingType)2;
				}
				if (setLinksRequest.TokenizedViewLinkAction == SetLinkAction.Generate)
				{
					resp.TokenizedViewLink = SPDocumentSharingManager.SetDocumentLink(documentInfo.ListItem, val, false, false, true);
				}
				else if (setLinksRequest.TokenizedViewLinkAction == SetLinkAction.Clear)
				{
					resp.TokenizedViewLink = SPDocumentSharingManager.SetDocumentLink(documentInfo.ListItem, val, false, true, false);
				}
				resp.TokenizedViewLinkAction = setLinksRequest.TokenizedViewLinkAction;
				if (setLinksRequest.TokenizedEditLinkAction == SetLinkAction.Generate)
				{
					resp.TokenizedEditLink = SPDocumentSharingManager.SetDocumentLink(documentInfo.ListItem, val, true, false, true);
				}
				else if (setLinksRequest.TokenizedEditLinkAction == SetLinkAction.Clear)
				{
					resp.TokenizedEditLink = SPDocumentSharingManager.SetDocumentLink(documentInfo.ListItem, val, true, true, false);
				}
				resp.TokenizedEditLinkAction = setLinksRequest.TokenizedEditLinkAction;
			}
		});
	}

	private UserRoleAssignment CreateRoleAssignment(string recipientId, Role recipientRole)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		UserRoleAssignment val = new UserRoleAssignment();
		if (recipientRole == Role.Owner)
		{
			val.Role = (Role)3;
		}
		if (recipientRole == Role.Edit)
		{
			val.Role = (Role)2;
		}
		if (recipientRole == Role.View)
		{
			val.Role = (Role)1;
		}
		if (recipientRole == Role.None)
		{
			val.Role = (Role)0;
		}
		val.UserId = recipientId;
		return val;
	}

	private PrincipalInfo GetSiteOwnerPrincipalInfo(SPSite site)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		PrincipalInfo principal = new PrincipalInfo();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(site.ID);
			try
			{
				SPUser owner = val.Owner;
				principal.DisplayName = ((SPPrincipal)owner).Name;
				principal.IdentityInfo.Identifier = ((SPPrincipal)owner).LoginName;
				principal.IdentityInfo.IdentityType = IdentityType.Individual;
				principal.IdentityInfo.EmailAddress = owner.Email;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return principal;
	}

	private PrincipalInfo SetPrincipalInfo(SPRoleAssignment aRole, PrincipalDetailsView view)
	{
		PrincipalInfo principalInfo = new PrincipalInfo();
		SPPrincipal member = aRole.Member;
		SPUser val = (SPUser)(object)((member is SPUser) ? member : null);
		if (val != null)
		{
			principalInfo.DisplayName = ((SPPrincipal)val).Name;
			principalInfo.IdentityInfo.Identifier = ((SPPrincipal)val).LoginName;
			if (val.IsDomainGroup)
			{
				principalInfo.IdentityInfo.IdentityType = IdentityType.Group;
			}
			else
			{
				principalInfo.IdentityInfo.IdentityType = IdentityType.Individual;
			}
			principalInfo.IdentityInfo.EmailAddress = val.Email;
			if (view != PrincipalDetailsView.Full)
			{
			}
		}
		else
		{
			SPPrincipal member2 = aRole.Member;
			SPGroup val2 = (SPGroup)(object)((member2 is SPGroup) ? member2 : null);
			if (val2 != null)
			{
				principalInfo.DisplayName = ((SPPrincipal)val2).Name;
				principalInfo.IdentityInfo.Identifier = ((SPPrincipal)val2).LoginName;
				principalInfo.IdentityInfo.IdentityType = IdentityType.Group;
				principalInfo.IdentityInfo.EmailAddress = val2.DistributionGroupEmail;
				_ = 1;
			}
		}
		return principalInfo;
	}

	private Role GetCurrentUserRole(DocumentInformation documentInfo)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Role role = Role.None;
		if (!SPDocumentSharingManager.VerifyResourceUrl(documentInfo.DocId))
		{
			ULS.SendTraceTag(803144u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetCurrentUserRole:{1}", new object[2]
			{
				"DocumentSharing Web Service",
				"Incorrect format: " + documentInfo.DocId
			});
			throw new FaultException<SharingServerError>(new SharingServerError(9), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "InvalidInputURL", new object[1] { documentInfo.DocId }));
		}
		try
		{
			return MapToRole(documentInfo.Securable.EffectiveBasePermissions);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(803147u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetCurrentUserRole:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex.Message,
				ex.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(3), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "DocumentNotFound", new object[1] { documentInfo.DocId }));
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(803148u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetCurrentUserRole:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex2.Message,
				ex2.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { documentInfo.DocId }) + " - " + ex2.Message);
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(803149u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetCurrentUserRole:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex3.Message,
				ex3.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { documentInfo.DocId }));
		}
		catch (FaultException<SharingServerError>)
		{
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(803150u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "{0}.GetCurrentUserRole:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex5.Message,
				ex5.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { documentInfo.DocId }) + " - " + ex5.Message + " - " + ex5.ToString());
		}
	}

	private string GetPermissionUrl(SPWeb web, SPSecurableObject secObject)
	{
		string text = null;
		if (secObject != null)
		{
			SPListItem val = (SPListItem)(object)((secObject is SPListItem) ? secObject : null);
			if (val != null)
			{
				text = "?obj=" + val.ParentList.InternalName + "," + ((SPItem)val).ID.ToString(CultureInfo.InvariantCulture) + ",LISTITEM";
			}
			else
			{
				SPList val2 = (SPList)(object)((secObject is SPList) ? secObject : null);
				text = "?obj=" + val2.InternalName;
				if (val2 != null)
				{
					text = ((!(val2 is SPDocumentLibrary)) ? (text + ",list") : (text + ",doclib"));
				}
			}
		}
		return SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(web), "/user.aspx" + text);
	}

	private GetHostSharingCapabilitiesResponse BuildGetHostSharingCapabilitiesResponse(DocumentInformation documentInfo)
	{
		GetHostSharingCapabilitiesResponse getHostSharingCapabilitiesResponse = new GetHostSharingCapabilitiesResponse();
		if (!SPDocumentSharingManager.VerifyResourceUrl(documentInfo.DocId))
		{
			ULS.SendTraceTag(1877149u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetHostSharingCapabilitiesResponse:{1}", new object[2]
			{
				"DocumentSharing Web Service",
				"Incorrect format: " + documentInfo.DocId
			});
			throw new FaultException<SharingServerError>(new SharingServerError(9), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "InvalidInputURL", new object[1] { documentInfo.DocId }));
		}
		try
		{
			getHostSharingCapabilitiesResponse.HostSharingCapabilities = new HostSharingCapabilities(documentInfo.IsShareByLinkSupported, documentInfo.IsShareByEmailSupported);
			return getHostSharingCapabilitiesResponse;
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1877150u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetHostSharingCapabilitiesResponse:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex.Message,
				ex.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { documentInfo.DocId }) + " - " + ex.Message);
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(1877151u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetHostSharingCapabilitiesResponse:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex2.Message,
				ex2.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { documentInfo.DocId }));
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1877152u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "{0}.BuildGetHostSharingCapabilitiesResponse:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex3.Message,
				ex3.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { documentInfo.DocId }) + " - " + ex3.Message + " - " + ex3.ToString());
		}
	}

	private GetUserSharingAttributesResponse BuildGetUserSharingAttributesResponse(DocumentInformation documentInfo)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		GetUserSharingAttributesResponse resp = new GetUserSharingAttributesResponse();
		if (!SPDocumentSharingManager.VerifyResourceUrl(documentInfo.DocId))
		{
			ULS.SendTraceTag(1115016u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetUserSharingAttributesResponse:{1}", new object[2]
			{
				"DocumentSharing Web Service",
				"Incorrect format: " + documentInfo.DocId
			});
			throw new FaultException<SharingServerError>(new SharingServerError(9), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "InvalidInputURL", new object[1] { documentInfo.DocId }));
		}
		try
		{
			if (documentInfo.IsDocumentSharingSupported)
			{
				Role role = MapToRole(documentInfo.Securable.EffectiveBasePermissions);
				resp.CanShare = role == Role.Owner || documentInfo.MembersCanShare;
				if (documentInfo.MembersCanShare)
				{
					ULS.SendTraceTag(3237121u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)15, "DocumentSharing::BuildGetUserSharingAttributesResponse() setting response value for CanShare as TRUE since MembersCanShare is turned ON");
				}
				if (resp.CanShare)
				{
					SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(documentInfo.MembersCanShare, (Action)delegate
					{
						//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a9: Invalid comparison between Unknown and I4
						//IL_0105: Unknown result type (might be due to invalid IL or missing references)
						//IL_0107: Invalid comparison between Unknown and I4
						//IL_0109: Unknown result type (might be due to invalid IL or missing references)
						//IL_010b: Invalid comparison between Unknown and I4
						//IL_011b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0124: Unknown result type (might be due to invalid IL or missing references)
						//IL_0137: Unknown result type (might be due to invalid IL or missing references)
						//IL_014a: Unknown result type (might be due to invalid IL or missing references)
						//IL_015d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0113: Unknown result type (might be due to invalid IL or missing references)
						if (documentInfo.IsShareByLinkSupported && documentInfo.Securable != null)
						{
							ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(documentInfo.ListItem);
							if (iSPShareableByLinkObject == null)
							{
								resp.CanAccessTokenizedViewLink = false;
								resp.CanResetTokenizedViewLink = false;
								resp.CanAccessTokenizedEditLink = false;
								resp.CanResetTokenizedEditLink = false;
								ULS.SendTraceTag(1578592u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetUserSharingAttributesResponse: Shareable Link object not found", new object[1] { "DocumentSharing Web Service" });
							}
							else
							{
								SharingLinkKind defaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(documentInfo.Web, documentInfo.Securable);
								if ((int)defaultLinkKind == 1)
								{
									resp.CanAccessTokenizedViewLink = false;
									resp.CanResetTokenizedViewLink = false;
									resp.CanAccessTokenizedEditLink = false;
									resp.CanResetTokenizedEditLink = false;
									ULS.SendTraceTag(24127709u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetUserSharingAttributesResponse: default link type is Direct so hide sharing links", new object[1] { "DocumentSharing Web Service" });
								}
								else
								{
									SharingType val = (SharingType)(((int)defaultLinkKind == 3 || (int)defaultLinkKind == 2) ? 2 : ((int)documentInfo.ShareByLinkType));
									resp.CanAccessTokenizedViewLink = iSPShareableByLinkObject.CanGetSharingLink(false, val);
									resp.CanResetTokenizedViewLink = iSPShareableByLinkObject.CanManageSharingLink(false, val);
									resp.CanAccessTokenizedEditLink = iSPShareableByLinkObject.CanGetSharingLink(true, val);
									resp.CanResetTokenizedEditLink = iSPShareableByLinkObject.CanManageSharingLink(true, val);
								}
							}
						}
					});
				}
				else
				{
					resp.CanShare = false;
					resp.ShareDisallowedReasonInfo = new ShareDisallowedReasonInfo
					{
						DisallowedReason = ShareDisallowedReason.UserNoAccessToShare,
						ServerType = ShareServerType.SharePointMySite
					};
				}
			}
			else
			{
				resp.CanShare = false;
				resp.ShareDisallowedReasonInfo = new ShareDisallowedReasonInfo
				{
					DisallowedReason = ShareDisallowedReason.UnsupportedLocation,
					ServerType = ShareServerType.SharePointTeamSite
				};
			}
			if (!resp.CanShare && resp.ShareDisallowedReasonInfo != null)
			{
				string permissionUrl = GetPermissionUrl(documentInfo.Web, documentInfo.Securable);
				resp.ShareDisallowedReasonInfo.ServerData = permissionUrl;
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1115017u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetUserSharingAttributesResponse:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex.Message,
				ex.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(3), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "DocumentNotFound", new object[1] { documentInfo.DocId }));
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(1115018u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetUserSharingAttributesResponse:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex2.Message,
				ex2.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { documentInfo.DocId }) + " - " + ex2.Message);
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(1115019u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.BuildGetUserSharingAttributesResponse:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex3.Message,
				ex3.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { documentInfo.DocId }));
		}
		catch (FaultException<SharingServerError>)
		{
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1115020u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "{0}.BuildGetUserSharingAttributesResponse:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex5.Message,
				ex5.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { documentInfo.DocId }) + " - " + ex5.Message + " - " + ex5.ToString());
		}
		return resp;
	}

	private List<RecipientErrorInfo> CreateRecipientErrorInfoList(DocumentInformation documentInfo, SetPermissionsRequest setPermissionsRequest, List<UserSharingResult> updateResults)
	{
		List<RecipientErrorInfo> list = new List<RecipientErrorInfo>();
		foreach (UserSharingResult userResult in updateResults)
		{
			if (userResult.Status)
			{
				continue;
			}
			RecipientErrorInfo recipientErrorInfo = new RecipientErrorInfo();
			RecipientRoleInfo recipientRoleInfo = setPermissionsRequest.Recipients.Find((RecipientRoleInfo o) => o.Recipient.Identifier == userResult.User);
			recipientErrorInfo.Recipient = new IdentityInfo(recipientRoleInfo.Recipient);
			if (!userResult.IsUserKnown)
			{
				if (documentInfo.IsShareByEmailSupported)
				{
					if (SPUtility.IsValidEmailAddress(userResult.User))
					{
						recipientErrorInfo.ErrorReason = RecipientErrorReason.InvalidRecipientId;
						recipientErrorInfo.ErrorDetail = SPResource.GetString(CultureInfo.CurrentCulture, "ClientPeoplePickerCannotResolveEmailForAdmin", new object[1] { userResult.User }) + ":" + userResult.Message;
					}
					else
					{
						recipientErrorInfo.ErrorReason = RecipientErrorReason.RecipientUnknown;
						recipientErrorInfo.ErrorDetail = SPResource.GetString(CultureInfo.CurrentCulture, "InvalidEmailForGuestUser", new object[1] { userResult.User }) + ":" + userResult.Message;
					}
				}
				else
				{
					recipientErrorInfo.ErrorReason = RecipientErrorReason.RecipientUnknown;
					recipientErrorInfo.ErrorDetail = SPResource.GetString(CultureInfo.CurrentCulture, "UnknownRecipient", new object[1] { userResult.User }) + ":" + userResult.Message;
				}
			}
			else
			{
				recipientErrorInfo.ErrorReason = RecipientErrorReason.InternalServerError;
				recipientErrorInfo.ErrorDetail = SPResource.GetString(CultureInfo.CurrentCulture, "PermissionGrantingFailure", new object[1] { userResult.User }) + ":" + userResult.Message;
			}
			list.Add(recipientErrorInfo);
		}
		return list;
	}

	private SetPermissionsResponse SetPermissionsImpl(DocumentInformation documentInfo, SetPermissionsRequest setPermissionsRequest, SPReliabilityMonitor monitor)
	{
		if (!SPDocumentSharingManager.VerifyResourceUrl(documentInfo.DocId))
		{
			ULS.SendTraceTag(1115021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetPermissionsImpl:{1}", new object[2]
			{
				"DocumentSharing Web Service",
				"Incorrect format: " + documentInfo.DocId
			});
			((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5624269u), "Incorrect document format", (Dictionary<string, object>)null);
			throw new FaultException<SharingServerError>(new SharingServerError(9), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "InvalidInputURL", new object[1] { documentInfo.DocId }));
		}
		if (documentInfo.MembersCanShare)
		{
			foreach (RecipientRoleInfo recipient in setPermissionsRequest.Recipients)
			{
				if (recipient.Role != Role.Edit && recipient.Role != Role.View)
				{
					ULS.SendTraceTag(4031494u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)20, "{0}.SetPermissionsImpl:{1}", new object[2]
					{
						"DocumentSharing Web Service",
						"Attempt to share as a Role that is not Edit or View, while in MembersCanShareMode. Rejecting sharing request for : " + documentInfo.DocId
					});
					((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(5624270u), "Bad role in MembersCanShare mode. Only Modify or Create Permission Allowed", (Dictionary<string, object>)null);
					throw new FaultException<SharingServerError>(new SharingServerError(26), SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { documentInfo.DocId }));
				}
			}
		}
		SetPermissionsResponse setPermissionsResponse = new SetPermissionsResponse();
		try
		{
			List<UserRoleAssignment> userRoleAssignments = new List<UserRoleAssignment>();
			List<RecipientErrorInfo> recipientErrors = new List<RecipientErrorInfo>();
			foreach (RecipientRoleInfo recipient2 in setPermissionsRequest.Recipients)
			{
				if (recipient2.Recipient == null)
				{
					continue;
				}
				if (recipient2.Recipient.IdentityType == IdentityType.Individual || recipient2.Recipient.IdentityType == IdentityType.IndividualEmail || recipient2.Recipient.IdentityType == IdentityType.Group || recipient2.Recipient.IdentityType == IdentityType.GroupEmail)
				{
					if (ShouldBlockRecipientEmailAddress(recipient2, recipientErrors))
					{
						ULS.SendTraceTag(20287753u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "Block sharing for this email by tenant allow/deny list.");
						continue;
					}
					UserRoleAssignment item = CreateRoleAssignment(recipient2.Recipient.Identifier, recipient2.Role);
					userRoleAssignments.Add(item);
				}
				else
				{
					RecipientErrorInfo recipientErrorInfo = new RecipientErrorInfo();
					recipientErrorInfo.Recipient = new IdentityInfo(recipient2.Recipient);
					recipientErrorInfo.ErrorReason = RecipientErrorReason.UnsupportedRecipientType;
					recipientErrorInfo.ErrorDetail = SPResource.GetString(CultureInfo.CurrentCulture, "RecipientTypeNotSupported", new object[1] { recipient2.Recipient.IdentityType.ToString() });
					recipientErrors.Add(recipientErrorInfo);
				}
			}
			if (userRoleAssignments != null && userRoleAssignments.Count > 0)
			{
				List<UserSharingResult> updateResults = new List<UserSharingResult>();
				bool additiveMode = setPermissionsRequest.PermissionMode == PermissionMode.Additive;
				bool localMembersCanShare = documentInfo.MembersCanShare;
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(documentInfo.MembersCanShare, (Func<bool>)delegate
				{
					//IL_009e: Unknown result type (might be due to invalid IL or missing references)
					if (localMembersCanShare)
					{
						foreach (UserRoleAssignment item3 in userRoleAssignments)
						{
							SPAudit.WriteAuditEvent(documentInfo.Web, documentInfo.Web.Url, (SPAuditItemType)1, (SPAuditEventType)32, "SHAREPOINT_SVC", "DocumentSharing.SetPermissionsImpl", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[3]
							{
								((SPMember)documentInfo.Web.CurrentUser).ID,
								item3.UserId,
								item3.Role
							}));
						}
					}
					bool flag2 = SPDocumentSharingManager.ChangePermissions(documentInfo.Web, documentInfo.Securable, userRoleAssignments, true, (SPUserCollection)null, additiveMode, !setPermissionsRequest.SendTokenizedLinkInNotifications, updateResults, setPermissionsRequest.SendServerManagedNotification, setPermissionsRequest.CustomMessageText, setPermissionsRequest.SendTokenizedLinkInNotifications);
					if (!flag2)
					{
						RecipientErrorInfo item2 = new RecipientErrorInfo
						{
							ErrorReason = RecipientErrorReason.InvalidRecipientId,
							ErrorDetail = SPResource.GetString(CultureInfo.CurrentCulture, "NoPermissionMessage", new object[0])
						};
						recipientErrors.Add(item2);
					}
					return flag2;
				});
				List<RecipientErrorInfo> list = CreateRecipientErrorInfoList(documentInfo, setPermissionsRequest, updateResults);
				if (list != null && list.Count > 0)
				{
					bool flag = false;
					foreach (RecipientErrorInfo item4 in list)
					{
						recipientErrors.Add(item4);
						if (item4.ErrorReason == RecipientErrorReason.BadNetworkState || item4.ErrorReason == RecipientErrorReason.InternalServerError)
						{
							flag = true;
						}
					}
					if (flag)
					{
						((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5624271u), "One or more recipients had an server error", (Dictionary<string, object>)null);
					}
					else
					{
						((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(20013516u), "One or more recipients had an error. Hip challenge/Send mail quota/Unknown id,type recipient", (Dictionary<string, object>)null);
					}
				}
			}
			if (recipientErrors != null && recipientErrors.Count > 0)
			{
				setPermissionsResponse.FailedRecipients = recipientErrors;
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1115022u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetPermissionsImpl:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex.Message,
				ex.ToString()
			});
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(5624272u), "File not found", (Dictionary<string, object>)null);
			throw new FaultException<SharingServerError>(new SharingServerError(3), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "DocumentNotFound", new object[1] { documentInfo.DocId }));
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(1115023u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetPermissionsImpl:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex2.Message,
				ex2.ToString()
			});
			((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5624273u), "Argument Exception", (Dictionary<string, object>)null);
			throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { documentInfo.DocId }) + " - " + ex2.Message);
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(1115024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.SetPermissionsImpl:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex3.Message,
				ex3.ToString()
			});
			((SPReliabilityMonitorBase)monitor).UnexpectedFailure(TaggingUtilities.ReserveTag(5624274u), "Auth Exception", (Dictionary<string, object>)null);
			throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { documentInfo.DocId }));
		}
		catch (FaultException<SharingServerError>)
		{
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1115025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "{0}.SetPermissionsImpl:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex5.Message,
				ex5.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { documentInfo.DocId }) + " - " + ex5.Message + " - " + ex5.ToString());
		}
		return setPermissionsResponse;
	}

	private bool TryGetUserEffectivePermissions(DocumentInformation documentInfo, SPUserCollection tokenEnhancedUsers, SPUser user, out SPBasePermissions permissions)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected I8, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I8, but got Unknown
		bool result;
		try
		{
			SPUser val = ((tokenEnhancedUsers == null) ? null : tokenEnhancedUsers.GetByIDNoThrow(((SPMember)user).ID));
			if (val != null)
			{
				permissions = (SPBasePermissions)(long)documentInfo.Securable.GetUserEffectivePermissionsOptimized(val);
			}
			else
			{
				permissions = (SPBasePermissions)(long)documentInfo.Securable.GetUserEffectivePermissions(((SPPrincipal)user).LoginName);
			}
			result = true;
		}
		catch (IdentityNotMappedException ex)
		{
			permissions = (SPBasePermissions)0;
			result = false;
			ULS.SendTraceTag(2389718u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.TryGetUserPermissions:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex.Message,
				ex.ToString()
			});
		}
		return result;
	}

	private GetPermissionsResponse GetUserPermissions(DocumentInformation documentInfo, PrincipalDetailsView view)
	{
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Invalid comparison between Unknown and I4
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Invalid comparison between Unknown and I4
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		GetPermissionsResponse getPermissionsResponse = new GetPermissionsResponse();
		if (!SPDocumentSharingManager.VerifyResourceUrl(documentInfo.DocId))
		{
			ULS.SendTraceTag(1115026u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetUserPermissions:{1}", new object[2]
			{
				"DocumentSharing Web Service",
				"Incorrect format: " + documentInfo.DocId
			});
			throw new FaultException<SharingServerError>(new SharingServerError(9), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "InvalidInputURL", new object[1] { documentInfo.DocId }));
		}
		try
		{
			bool flag = !documentInfo.IsDocumentSharingSupported;
			if (!flag)
			{
				List<PermissionInfo> list = new List<PermissionInfo>();
				PrincipalInfo siteOwnerPrincipalInfo = GetSiteOwnerPrincipalInfo(documentInfo.Site);
				if (documentInfo.Securable.RoleAssignments != null)
				{
					string identifier = siteOwnerPrincipalInfo.IdentityInfo.Identifier;
					List<string> list2 = new List<string>();
					SPUserCollection tokenEnhancedUsers = null;
					foreach (SPUser item in (SPBaseCollection)documentInfo.Securable.RoleAssignments.Users)
					{
						SPUser val = item;
						list2.Add(((SPPrincipal)val).LoginName);
					}
					if (list2.Count > 0)
					{
						tokenEnhancedUsers = documentInfo.Web.AllUsers.GetCollectionCore(list2.ToArray(), (SPUserCollectionFlags)3);
					}
					foreach (SPUser item2 in (SPBaseCollection)documentInfo.Securable.RoleAssignments.Users)
					{
						SPUser val2 = item2;
						if (((SPPrincipal)val2).IsHiddenInUI)
						{
							continue;
						}
						SPRoleAssignment assignmentByPrincipal = documentInfo.Securable.RoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)val2);
						PrincipalInfo principalInfo = SetPrincipalInfo(assignmentByPrincipal, view);
						if (!(assignmentByPrincipal.Member is SPUser) || !(identifier == principalInfo.IdentityInfo.Identifier))
						{
							PermissionInfo permissionInfo = new PermissionInfo();
							if (TryGetUserEffectivePermissions(documentInfo, tokenEnhancedUsers, val2, out var permissions))
							{
								permissionInfo.CurrentRole = MapToRole(permissions);
								permissionInfo.Principal = principalInfo;
								permissionInfo.MaxAllowedRole = Role.Edit;
								list.Add(permissionInfo);
							}
						}
					}
				}
				getPermissionsResponse.FileLevelPermissions = list;
				getPermissionsResponse.Owner = siteOwnerPrincipalInfo;
				_ = 1;
			}
			getPermissionsResponse.PermissionsUrl = GetPermissionUrl(documentInfo.Web, flag ? null : documentInfo.Securable);
			string text = null;
			string tokenizedEditLink = null;
			if (documentInfo.IsShareByLinkSupported)
			{
				SharingLinkKind defaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(documentInfo.Web, documentInfo.Securable);
				if ((int)defaultLinkKind == 1)
				{
					text = SPObjectSharingInformation.GetDirectUrl(documentInfo.ListItem, false);
					tokenizedEditLink = text;
				}
				else
				{
					SharingType val3 = (SharingType)(((int)defaultLinkKind == 3 || (int)defaultLinkKind == 2) ? 2 : ((int)documentInfo.ShareByLinkType));
					SPDocumentSharingManager.GetDocumentLinks(documentInfo.ListItem, val3, ref text, ref tokenizedEditLink, false);
				}
			}
			getPermissionsResponse.TokenizedViewLink = text;
			getPermissionsResponse.TokenizedEditLink = tokenizedEditLink;
			return getPermissionsResponse;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1115027u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetUserPermissions:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex.Message,
				ex.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(3), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "DocumentNotFound", new object[1] { documentInfo.DocId }));
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(1115028u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetUserPermissions:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex2.Message,
				ex2.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(25), "DocumentSharing Web Service:" + SPResource.GetString(CultureInfo.CurrentCulture, "OperationInvalid", new object[1] { documentInfo.DocId }) + " - " + ex2.Message);
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(1115029u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "{0}.GetUserPermissions:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex3.Message,
				ex3.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(0), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "DeniedAccess", new object[1] { documentInfo.DocId }));
		}
		catch (FaultException<SharingServerError>)
		{
			throw;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1115030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "{0}.GetUserPermissions:{1}:{2}", new object[3]
			{
				"DocumentSharing Web Service",
				ex5.Message,
				ex5.ToString()
			});
			throw new FaultException<SharingServerError>(new SharingServerError(8), "DocumentSharing Web Service: " + SPResource.GetString(CultureInfo.CurrentCulture, "UnknownServerError", new object[1] { documentInfo.DocId }) + " - " + ex5.Message + " - " + ex5.ToString());
		}
	}

	private bool IsGuestEmailAllowed(string emailAddress)
	{
		bool result = true;
		try
		{
			if (SPContext.Current == null || SPContext.Current.SiteSubscription == null)
			{
				ULS.SendTraceTag(20287754u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "Cannot get spsiteSubscription. Skip the check.");
			}
			else if (string.IsNullOrWhiteSpace(emailAddress))
			{
				ULS.SendTraceTag(20287755u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "emailAddress is empty. Skip the check.");
			}
			else
			{
				SPAllowDenyListManager manager = SPAllowDenyListManager.GetManager(SPContext.Current.SiteSubscription);
				if (manager == null)
				{
					ULS.SendTraceTag(20287756u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "Cannot get SPAllowDenyListManager");
				}
				else if (manager.IsUpnAccessible(emailAddress))
				{
					ULS.SendTraceTag(20287757u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)100, "Email host name is allowed.");
				}
				else
				{
					ULS.SendTraceTag(17610818u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "Email host name is not allowed.");
					result = false;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20287758u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)20, "Skip the check and allow users to share. Exception: '{0}'.", new object[1] { ex });
			result = true;
		}
		return result;
	}

	private bool ShouldReturnRecipientError(RecipientRoleInfo recipientRole, List<RecipientErrorInfo> recipientErrors)
	{
		if (IsGuestEmailAllowed(recipientRole.Recipient.EmailAddress))
		{
			return false;
		}
		RecipientErrorInfo recipientErrorInfo = new RecipientErrorInfo();
		recipientErrorInfo.Recipient = new IdentityInfo(recipientRole.Recipient);
		recipientErrorInfo.ErrorReason = RecipientErrorReason.InvalidRecipientId;
		recipientErrorInfo.ErrorDetail = SPResource.GetString(CultureInfo.CurrentCulture, "ClientPeoplePickerEmailBlockedByAllowDenyList", new object[1] { recipientRole.Recipient.EmailAddress });
		recipientErrors.Add(recipientErrorInfo);
		return true;
	}

	private bool ShouldBlockRecipientEmailAddress(RecipientRoleInfo recipientRole, List<RecipientErrorInfo> recipientErrors)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		bool result = false;
		if (recipientErrors == null)
		{
			ULS.SendTraceTag(20287759u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "recipientErrors was not initialized. Skip the check.");
		}
		else if (!SPContext.IsCurrentContextInitialized)
		{
			ULS.SendTraceTag(20287760u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)100, "SP current context was not initialized. Skip the check.");
		}
		else if (SPContext.Current == null)
		{
			ULS.SendTraceTag(20287761u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)100, "SPContext.Current is null. Skip the check.");
		}
		else if (!SPGlobal.GetIsSPO(false))
		{
			ULS.SendTraceTag(20287762u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)100, "Not SPO. Skip the check.");
		}
		else if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAExternalSharing))
		{
			ULS.SendTraceTag(20287763u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)100, "Flight 'TAExternalSharing' is not enabled. Skip the check.");
		}
		else
		{
			ClientPeoplePickerQueryParameters val = new ClientPeoplePickerQueryParameters();
			val.AllowEmailAddresses = false;
			val.QueryString = recipientRole.Recipient.EmailAddress;
			val.AllowMultipleEntities = false;
			val.MaximumEntitySuggestions = 1;
			val.Web = SPContext.Current.Web;
			val.PrincipalSource = (SPPrincipalSource)15;
			val.PrincipalType = (SPPrincipalType)15;
			ClientPeoplePickerQueryParameters val2 = val;
			List<PickerEntity> list = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(val2);
			SPPrincipalInfo val3 = null;
			if (list == null || list.Count == 0)
			{
				ULS.SendTraceTag(20287764u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "Unable to find a principal for this email = [{0}]. Assuming it is a guest user.", new object[1] { recipientRole.Recipient.EmailAddress });
				if (ShouldReturnRecipientError(recipientRole, recipientErrors))
				{
					result = true;
				}
			}
			else if (list.Count > 1)
			{
				ULS.SendTraceTag(20287765u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)20, "Found more than 1 picker entities for this email : '{0}'.", new object[1] { recipientRole.Recipient.EmailAddress });
			}
			else if (list[0] == null)
			{
				ULS.SendTraceTag(20287766u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)50, "The first entity returned for : '{0}' is null.", new object[1] { recipientRole.Recipient.EmailAddress });
			}
			else if (list[0].IsResolved)
			{
				val3 = SPUtility.GetPrincipalInfoFromPickerEntity((SPPrincipalInfo)null, false, list[0]);
				if (val3 == null)
				{
					ULS.SendTraceTag(20287767u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_DocumentSharing, (ULSTraceLevel)10, "Unable to get principle info from this email. : '{0}'.", new object[1] { recipientRole.Recipient.EmailAddress });
				}
				else if (val3.IsShareByEmailGuestUser && ShouldReturnRecipientError(recipientRole, recipientErrors))
				{
					result = true;
				}
			}
		}
		return result;
	}
}
