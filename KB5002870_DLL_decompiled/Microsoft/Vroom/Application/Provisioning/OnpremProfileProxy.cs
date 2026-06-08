using System;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application.Provisioning;

[ServiceImplementation(typeof(IProfileProxy), Name = "OnPrem")]
internal class OnpremProfileProxy : ProfileProxyBase, IProfileProxy
{
	private readonly IOwinRequest request;

	public OnpremProfileProxy(IOwinRequest request, ITracer tracer)
		: base(tracer)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)request, "request");
		this.request = request;
	}

	public string GetMySiteUrl(ISPWeb web, bool forceProvision)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		Tracer.Report("OnpremProfileProxy:GetMySiteUrl").ID(TaggingUtilities.ReserveTag(36444163u));
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			if (profileLoader == null)
			{
				Tracer.Report("Cannot get the profile loader!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444164u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a ProfileLoader."), TaggingUtilities.ReserveTag(36444165u));
			}
			UserProfile userProfile = profileLoader.GetUserProfile();
			if (userProfile == null)
			{
				Tracer.Report("Cannot get the user profile!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444166u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a UserProfile."), TaggingUtilities.ReserveTag(36444167u));
			}
			string result = null;
			SPSite personalSite = userProfile.PersonalSite;
			if (personalSite != null)
			{
				result = personalSite.Url;
				personalSite.Dispose();
			}
			else if (request != null && forceProvision)
			{
				if (request.Method.Equals("HEAD"))
				{
					Tracer.Report("Personal site not created. Sending a 404 since it is a HEAD request.").ID(TaggingUtilities.ReserveTag(36444168u));
					throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The requested drive does not exist.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444169u));
				}
				Tracer.Report("Personal site not created. Triggering provisioning", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444170u));
				result = ProvisionPersonalDocumentLibrary(web);
			}
			return result;
		}
	}

	public string GetMySiteUrlFromOid(ISPWeb web, Guid oid, bool forceProvision)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		Tracer.Report("OnpremProfileProxy:GetMySiteUrlFromOid").ID(TaggingUtilities.ReserveTag(36444171u));
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			if (profileLoader == null)
			{
				Tracer.Report("Cannot get the profile loader!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444172u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a ProfileLoader."), TaggingUtilities.ReserveTag(36444173u));
			}
			UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
			if (userProfileManager == null)
			{
				Tracer.Report("Cannot get the profile manager!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444174u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a UserProfileManager."), TaggingUtilities.ReserveTag(36444175u));
			}
			UserProfile userProfile = userProfileManager.GetUserProfile(oid);
			if (userProfile == null)
			{
				Tracer.Report("Cannot get the profile!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444176u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a UserProfile."), TaggingUtilities.ReserveTag(36444177u));
			}
			SPSite personalSite = userProfile.PersonalSite;
			if (personalSite == null)
			{
				Tracer.Report("Personal site does not exist.").ID(TaggingUtilities.ReserveTag(36444178u));
				throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The requested drive does not exist.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444179u));
			}
			return personalSite.Url;
		}
	}

	public string GetMySiteUrlFromUpn(ISPWeb web, string upn, bool forceProvision)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		Tracer.Report("OnpremProfileProxy:GetMySiteUrlFromUpn");
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			if (profileLoader == null)
			{
				Tracer.Report("Cannot get the profile loader!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444180u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a ProfileLoader."), TaggingUtilities.ReserveTag(36444181u));
			}
			UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
			if (userProfileManager == null)
			{
				Tracer.Report("Cannot get the profile manager!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444182u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a UserProfileManager."), TaggingUtilities.ReserveTag(36444183u));
			}
			UserProfile userProfile = userProfileManager.GetUserProfile(GetEncodedUpn(upn));
			if (userProfile == null)
			{
				Tracer.Report("Cannot get the profile!", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444184u));
				throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "Could not obtain a UserProfile."), TaggingUtilities.ReserveTag(36444185u));
			}
			SPSite personalSite = userProfile.PersonalSite;
			if (personalSite == null)
			{
				Tracer.Report("Personal site does not exist.", (ULSTraceLevel)20).ID(TaggingUtilities.ReserveTag(36444186u));
				throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The requested drive does not exist.")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444187u));
			}
			return personalSite.Url;
		}
	}

	public Guid GetUserIdFromUpn(DirectorySession fbiSession, string upn)
	{
		throw new NotImplementedException();
	}

	private static string GetEncodedUpn(string upn)
	{
		if (SPContext.Current == null)
		{
			return upn;
		}
		SPPrincipalInfo val = SPUtility.ResolvePrincipal(SPContext.Current.Web, upn, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
		if (val != null)
		{
			return val.LoginName;
		}
		return upn;
	}
}
