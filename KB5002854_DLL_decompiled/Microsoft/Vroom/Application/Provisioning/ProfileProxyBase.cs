using System;
using System.Net;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application.Provisioning;

internal class ProfileProxyBase
{
	public const string SpoProxy = "Spo";

	public const string OnPremProxy = "OnPrem";

	private const string NoCapabilitiesOrLicenseErrorCode = "NoCapabilitiesOrLicense";

	protected readonly Tracer Tracer;

	public ProfileProxyBase(ITracer tracer)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		Tracer = (Tracer)(object)tracer;
	}

	protected string ProvisionPersonalDocumentLibrary(ISPWeb web)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)web, "web");
		SPWeb spWeb = SPWrapperBase<SPWeb>.Unwrap(web);
		string documentLibraryUrl = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			PeopleManager pplManager = new PeopleManager();
			SPSecurity.RunWithAllowUnsafeUpdates(spWeb, (Action)delegate
			{
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a9: Expected O, but got Unknown
				try
				{
					documentLibraryUrl = pplManager.GetDefaultDocumentLibrary(null, createSiteIfNotExists: true, PersonalSiteCreationPriority.High);
				}
				catch (ClientServiceException ex)
				{
					HttpStatusCode? httpStatusCode = ex.ErrorInformation.HttpStatusCode;
					if (httpStatusCode != HttpStatusCode.Unauthorized || !httpStatusCode.HasValue || !ex.ErrorInformation.Message.Contains("NoCapabilitiesOrLicense"))
					{
						Tracer.Report($"ClientServiceException occured that was not license related. Ex: {ex}", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444116u));
						throw;
					}
					throw FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)ex, "You do not have access to create this personal site or you do not have a valid license")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(36444117u));
				}
			});
		});
		if (string.IsNullOrEmpty(documentLibraryUrl))
		{
			throw new ResourceBeingProvisionedVroomException((ErrorType)0).ID<ResourceBeingProvisionedVroomException>(TaggingUtilities.ReserveTag(36444118u));
		}
		Tracer.Report("MySite is present immediately after provisioning request. It was either already provisioned or did so synchronously").ID(TaggingUtilities.ReserveTag(36444119u));
		return documentLibraryUrl;
	}
}
