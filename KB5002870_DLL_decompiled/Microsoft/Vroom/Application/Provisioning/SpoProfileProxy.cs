using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.Office.Server.Directory;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application.Provisioning;

[ServiceImplementation(typeof(IProfileProxy), Name = "Spo")]
internal class SpoProfileProxy : ProfileProxyBase, IProfileProxy
{
	private const string PrincipalName = "PrincipalName";

	private readonly IOwinRequest request;

	public SpoProfileProxy(IOwinRequest request, ITracer tracer)
		: base(tracer)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)request, "request");
		this.request = request;
	}

	public string GetMySiteUrl(ISPWeb web, bool forceProvision)
	{
		if (!Guid.TryParse(SPIdentityContext.Current.ObjectId, out var result))
		{
			return GetMySiteUrlFromUpn(web, GetCallersUpn(), forceProvision);
		}
		return GetMySiteUrlFromOid(web, result, forceProvision);
	}

	public string GetMySiteUrlFromOid(ISPWeb web, Guid oid, bool forceProvision)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		DirectorySession fbiSession = new DirectorySession("OneDriveAPI");
		return GetMySiteUrlFromUserId(web, fbiSession, oid, forceProvision);
	}

	public string GetMySiteUrlFromUpn(ISPWeb web, string upn, bool forceProvision)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		DirectorySession fbiSession = new DirectorySession("OneDriveAPI");
		Guid userIdFromUpn = GetUserIdFromUpn(fbiSession, upn);
		return GetMySiteUrlFromUserId(web, fbiSession, userIdFromUpn, forceProvision);
	}

	public Guid GetUserIdFromUpn(DirectorySession fbiSession, string upn)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Guid oid = Guid.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			oid = fbiSession.GetUserId("PrincipalName", (object)upn);
		});
		if (oid == Guid.Empty)
		{
			Tracer.Report($"Couldn't find user with UPN='{upn}'", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444120u));
			throw new NoUserFoundVroomException((ErrorType)0).ID<NoUserFoundVroomException>(TaggingUtilities.ReserveTag(36444121u));
		}
		Tracer.Report($"Resolved UPN='{upn}' to OID='{oid}'").ID(TaggingUtilities.ReserveTag(36444122u));
		return oid;
	}

	private string GetCallersUpn()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		IEnumerable<Claim> upnClaims = SPIdentityContext.Current.GetUpnClaims();
		Claim val;
		if (upnClaims == null || (val = upnClaims.FirstOrDefault()) == null)
		{
			Tracer.Report("This call is treated as authenticated, but the upn claim is either missing or empty.", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444123u));
			throw ExceptionExtensions.ID<UnauthenticatedVroomException>(new UnauthenticatedVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36444124u));
		}
		string value = val.Value;
		Tracer.Report($"Resolved caller to UPN='{value}'").ID(TaggingUtilities.ReserveTag(36444125u));
		return value;
	}

	private string GetMySiteUrlFromUserId(ISPWeb web, DirectorySession fbiSession, Guid oid, bool forceProvision)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		UserRequestSchema fbiRequestSchema = new UserRequestSchema();
		((RequestSchema)fbiRequestSchema).Resources.Add("MySite");
		User fbiUser = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			fbiUser = fbiSession.GetUser(oid, fbiRequestSchema);
		});
		if (fbiUser == null)
		{
			Tracer.Report($"Couldn't find user with OID='{oid}'", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444126u));
			throw new NoUserFoundVroomException((ErrorType)0).ID<NoUserFoundVroomException>(TaggingUtilities.ReserveTag(36444127u));
		}
		string text = null;
		IResource resource = ((DirectoryObject)fbiUser).GetResource("MySite");
		if (((IDirectoryObjectAttribute)resource).IsInitialized)
		{
			text = ((IDirectoryObjectAttribute)resource).Value as string;
		}
		if (string.IsNullOrEmpty(text))
		{
			if (!forceProvision)
			{
				Tracer.Report("Personal site not created. Sending 404 since forceProvision is false").ID(TaggingUtilities.ReserveTag(36444128u));
				throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The requested drive does not exist.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444129u));
			}
			if (request != null && request.Method.Equals("HEAD"))
			{
				Tracer.Report("Personal site not created. Sending a 404 since it is a HEAD request.").ID(TaggingUtilities.ReserveTag(36444130u));
				throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The requested drive does not exist.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444131u));
			}
			bool flag = oid.ToString().Equals(SPIdentityContext.Current.ObjectId, StringComparison.OrdinalIgnoreCase);
			Tracer.Report(string.Format("The user with OID='{0}' has no MySite. Provision {1} be attempted {2}.", oid, flag ? "will" : "will not", flag ? "for the caller" : "for the target"), (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444160u));
			if (!flag)
			{
				throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The requested drive does not exist.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444161u));
			}
			text = ProvisionPersonalDocumentLibrary(web);
		}
		Tracer.Report($"MySite for user with OID='{oid}' is '{text}'").ID(TaggingUtilities.ReserveTag(36444162u));
		return text;
	}
}
