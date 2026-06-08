using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{C02D5475-F108-499B-888D-8B5334EC83DA}", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class GroupService
{
	private const long MaxImageSize = 4194304L;

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public GroupService()
	{
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public Stream GetGroupImage(string id, string hash, string color)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupService:GetGroupImage", TaggingUtilities.ReserveTag(19202700u), TaggingUtilities.ReserveTag(19202701u), TaggingUtilities.ReserveTag(19202702u), (SPLogType)0);
		if (SPContext.Current == null || SPContext.Current.Web == null || HttpContext.Current == null || HttpContext.Current.Request == null || RESTfulOperationContext.Current == null)
		{
			string message = "GroupService.GetGroupImage: At least one of the following is null unexpectedly: SPContext.Current.Web, HttpContext.Current.Request, RESTfulOperationContext.Current";
			sPReliabilityMonitor.UnexpectedFailure(message);
			throw new InvalidOperationException(message);
		}
		if (!SPContext.Current.Web.IsRootWeb)
		{
			string message2 = "GroupService.SyncGroupProperties: Current web is not root web.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20833488u), message2);
			throw new InvalidOperationException(message2);
		}
		if (SPContext.Current.Site.GroupId == Guid.Empty)
		{
			string message3 = "GroupService.GetGroupImage: Current site is not associated with a modern group.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202705u), message3);
			throw new InvalidOperationException(message3);
		}
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		Stream stream = null;
		string imageMimeType;
		try
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupImageEnhancement2))
			{
				Guid result = Guid.Empty;
				if (!string.IsNullOrEmpty(id) && !Guid.TryParse(id, out result))
				{
					result = Guid.Empty;
				}
				stream = GroupImageManager.GetGroupImage(rootWeb, result, color, out imageMimeType);
			}
			else
			{
				stream = GroupImageManager.GetGroupImage(rootWeb, out imageMimeType);
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19202706u), ex);
			throw;
		}
		if (stream != null)
		{
			RESTfulOperationContext.Current.ResponseStreamContentType = imageMimeType;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupImageEnhancement2))
			{
				HttpContext.Current.Response.ClearHeaders();
				HttpContext.Current.Response.Cache.SetExpires(DateTime.UtcNow.AddDays(1.0));
			}
			sPReliabilityMonitor.Success();
			return stream;
		}
		string message4 = "GroupService.GetGroupImage: The group image is not found.";
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202707u), message4);
		throw new ResourceNotFoundException();
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public void SetGroupImage(Stream imageStream)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupService:SetGroupImage", TaggingUtilities.ReserveTag(22147721u), TaggingUtilities.ReserveTag(22147722u), TaggingUtilities.ReserveTag(22147723u), (SPLogType)0);
		if (imageStream == null)
		{
			string text = "GroupService.SetGroupImage: imageStream is null";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22147724u), text);
			throw new ArgumentNullException(text);
		}
		if (SPContext.Current == null || SPContext.Current.Web == null || HttpContext.Current == null || HttpContext.Current.Request == null || RESTfulOperationContext.Current == null)
		{
			string message = "GroupService.SetGroupImage: At least one of the following is null unexpectedly: SPContext.Current.Web, HttpContext.Current.Request, RESTfulOperationContext.Current";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22147725u), message);
			throw new InvalidOperationException(message);
		}
		if (SPContext.Current.Web.CurrentUser == null || SPContext.Current.Web.CurrentUser.UserToken == null)
		{
			string message2 = "GroupService.SetGroupImage: Current user or user token is null";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22147726u), message2);
			throw new InvalidOperationException(message2);
		}
		if (!SPContext.Current.Web.IsRootWeb)
		{
			string message3 = "GroupService.SetGroupImage: Current web is not root web.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22147727u), message3);
			throw new InvalidOperationException(message3);
		}
		if (SPContext.Current.Site.GroupId == Guid.Empty)
		{
			string message4 = "GroupService.SetGroupImage: Current site is not associated with a modern group.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22147728u), message4);
			throw new InvalidOperationException(message4);
		}
		if (SPContext.Current.Site.SiteSubscription == null)
		{
			string message5 = "GroupService.SetGroupImage: Current site is not associated with a site subscription.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22298975u), message5);
			throw new InvalidOperationException(message5);
		}
		string contentType = HttpContext.Current.Request.ContentType;
		if (!GroupImageManager.IsSupportedMimeType(contentType))
		{
			string message6 = string.Format(CultureInfo.InvariantCulture, "GroupService.SetGroupImage: Image MIME type '{0}' is unsupported", new object[1] { contentType });
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22147729u), message6);
			throw new InvalidOperationException(message6);
		}
		if (imageStream.Length > 4194304)
		{
			string message7 = string.Format(CultureInfo.InvariantCulture, "GroupService.SetGroupImage: Image size of {0} bytes is larger than max size of {1} bytes", new object[2] { imageStream.Length, 4194304L });
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22147730u), message7);
			throw new InvalidOperationException(message7);
		}
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		try
		{
			GroupImageManager.SetGroupImage(rootWeb, contentType, imageStream);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22147731u), ex);
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public void SyncGroupProperties()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupService:SyncGroupProperties", TaggingUtilities.ReserveTag(19251738u), TaggingUtilities.ReserveTag(19251739u), TaggingUtilities.ReserveTag(19251740u), (SPLogType)0);
		if (SPContext.Current == null || SPContext.Current.Web == null || HttpContext.Current == null || HttpContext.Current.Request == null)
		{
			string message = "GroupService.SyncGroupProperties: At least one of the following is null unexpectedly: SPContext.Current.Web, HttpContext.Current.Request";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19251741u), message);
			throw new InvalidOperationException(message);
		}
		if (!SPContext.Current.Web.IsRootWeb)
		{
			string message2 = "GroupService.SyncGroupProperties: Current web is not a root web.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19251743u), message2);
			throw new InvalidOperationException(message2);
		}
		if (SPContext.Current.Site.GroupId == Guid.Empty)
		{
			string message3 = "GroupService.GetGroupImage: Current site is not associated with a modern group.";
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20833489u), message3);
			throw new InvalidOperationException(message3);
		}
		try
		{
			GroupPropertiesManager.SyncGroupProperties(SPContext.Current.Web);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19251744u), ex);
			throw;
		}
	}
}
