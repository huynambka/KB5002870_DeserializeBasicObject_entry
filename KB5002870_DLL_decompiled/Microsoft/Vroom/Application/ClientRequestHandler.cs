using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Application.Provisioning;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application;

[PerRequestLifetime]
[ServiceImplementation(typeof(IClientRequestHandler))]
internal class ClientRequestHandler : IClientRequestHandler
{
	private readonly ISelma selma;

	private readonly ISPEnvironment environment;

	private readonly ITracer tracer;

	private readonly IFeatureHelper featureHelper;

	private static readonly Guid VerifyItemIdKillswitch = new Guid("0DCFDF93-7FE6-46B6-9CCE-E0209B6317C2");

	public ClientRequestHandler(ISelma selma, ISPEnvironment environment, ITracer tracer, IFeatureHelper featureHelper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)environment, "environment");
		ObjectExtensions.ThrowIfArgumentNull((object)tracer, "tracer");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.selma = selma;
		this.environment = environment;
		this.tracer = tracer;
		this.featureHelper = featureHelper;
	}

	public Task PreRequest(HttpActionContext context, CancellationToken cancellationToken)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		if (featureHelper.IsKilled(VroomSPConstants.KillSwitches.AllowProvision, "2/23/2018", "AllowProvision"))
		{
			return Task.FromResult(0);
		}
		ResourceHandle resourceHandle = context.ActionArguments.Select((KeyValuePair<string, object> kvp) => kvp.Value).OfType<ResourceHandle>().FirstOrDefault();
		if (resourceHandle == null)
		{
			tracer.Report("ClientRequestHandler:: No resource handle").ID(TaggingUtilities.ReserveTag(36444111u));
			return Task.FromResult(0);
		}
		ResolveOrProvisionDefaultDocumentLibraryIfRequired(resourceHandle);
		if (!featureHelper.IsKilled(VerifyItemIdKillswitch, "04/04/2018", "VerifyItemIdKillswitch") && resourceHandle.DriveKey != null && resourceHandle.DriveKey.SiteKey != null && resourceHandle.ItemKey != null && resourceHandle.ItemKey.ItemId != Guid.Empty && resourceHandle.ItemKey.DriveHash != null)
		{
			byte[] first = ItemKeySerializer.ComputeDriveHash(resourceHandle.DriveKey);
			if (!first.SequenceEqual(resourceHandle.ItemKey.DriveHash))
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The provided item ID is not valid for the requested drive")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36794577u));
			}
		}
		if (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.AuthZChecksKillSwitch, "05/29/2018", "AuthZChecksKillSwitch"))
		{
			AssertCrossSiteAccess(resourceHandle);
		}
		return Task.FromResult(0);
	}

	public Task PostRequest(HttpActionContext context, HttpResponseMessage response, CancellationToken cancellationToken)
	{
		return Task.FromResult(0);
	}

	private void AssertCrossSiteAccess(ResourceHandle resourceHandle)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		ISPSite site = resourceHandle.GetSite();
		ISPWeb iSPWeb = site.OpenWeb();
		SPContext current = SPContext.Current;
		if (current != null)
		{
			SPSite site2 = current.Site;
			SPWeb web = current.Web;
			if (site2 != null && web != null && web.WebTemplateId == 21 && iSPWeb.WebTemplateId == 21 && (site2.ID != site.Id || web.ID != iSPWeb.Id))
			{
				throw FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, "Cannot reference a user's drive from another user's personal site")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(37524886u));
			}
		}
	}

	private void ResolveOrProvisionDefaultDocumentLibraryIfRequired(ResourceHandle resourceHandle)
	{
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected O, but got Unknown
		if (resourceHandle.DriveKey == null || resourceHandle.DriveKey.SiteKey == null || resourceHandle.DriveKey.SiteKey.SiteId != VroomSPConstants.RootSiteId || resourceHandle.DriveKey.SiteKey.WebId != VroomSPConstants.RootWebId || resourceHandle.DriveKey.ListKey == null || (resourceHandle.DriveKey.ListKey.ListId != VroomSPConstants.DefaultDocumentLibraryListId && resourceHandle.DriveKey.ListKey.ListId != VroomSPConstants.MySiteDefaultListId))
		{
			return;
		}
		ITrace val = tracer.CreateTrace("ResolveOrProvisionDefaultDocumentLibrary").ID(TaggingUtilities.ReserveTag(36444112u));
		try
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				try
				{
					ISPSite targetSite = resourceHandle.GetSite(null);
					ISPWeb iSPWeb = targetSite.OpenWeb();
					if (iSPWeb.WebTemplateId == 54 || (iSPWeb.WebTemplateId == 1 && resourceHandle.DriveKey.ListKey.ListId == VroomSPConstants.MySiteDefaultListId))
					{
						IProfileProxy profileProxy = selma.Get<IProfileProxy>(environment.IsSpo ? "Spo" : "OnPrem");
						string mysiteUrl = profileProxy.GetMySiteUrl(iSPWeb);
						if (targetSite is IDisposable disposable)
						{
							disposable.Dispose();
						}
						targetSite = selma.Get<ISPSite>((object)new
						{
							underlying = MultiGeoHelper.Open(() => new SPSite(mysiteUrl), mysiteUrl, redirectIfHostMismatch: true)
						});
						if (iSPWeb is IDisposable disposable2)
						{
							disposable2.Dispose();
						}
						iSPWeb = selma.Get<ISPWeb>((object)new
						{
							underlying = Selma.F<SPWeb>((Func<SPWeb>)delegate
							{
								SPWeb val2 = SPWrapperBase<SPWeb>.Unwrap(targetSite.OpenWeb());
								if (SPSecurity.ApplicationPrincipal == null)
								{
									val2.Site.InitUserToken(val2.Request);
								}
								return val2;
							})
						});
					}
					selma.Silent.Set<ISPSite>(targetSite, "ResourceHandle");
					selma.Silent.Set<ISPWeb>(iSPWeb, "ResourceHandle");
					ISPList defaultDocumentLibrary = iSPWeb.GetDefaultDocumentLibrary();
					resourceHandle.DriveKey = new DriveKey(targetSite.Id, iSPWeb.Id, defaultDocumentLibrary.Id);
				}
				catch (Exception ex)
				{
					tracer.Report($"ResolveOrProvisionDefaultDocumentLibrary:: Exception occured: {ex}").ID(TaggingUtilities.ReserveTag(36444113u));
					if (ex is VroomServiceException)
					{
						throw;
					}
					throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, ex, "The default drive was not found for the current context")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444114u));
				}
				val.Success((SuccessType)1);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
