using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(Name = "DocumentsSharedWithPerson", ServerTypeId = "{38829DE8-24F3-4034-8A05-F4BE3F29D91C}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SharedWithPersonViewWorker
{
	[ClientCallable]
	public static string GetListData(string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string person, string documentLibrary, bool onlyDocuments)
	{
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		return SharedWithViewWorker.GetSharedWithPersonData(sortFieldName, isAscendingSort, offset, rowLimit, ((SPPrincipal)currentUser).Name, person, documentLibrary, onlyDocuments);
	}

	[ClientCallable]
	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, string person, string documentLibrary, bool onlyDocuments)
	{
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		return SharedWithViewWorker.GetSharedWithPersonDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, ((SPPrincipal)currentUser).Name, person, documentLibrary, onlyDocuments);
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true, OperationType = OperationType.Read, IsBeta = true)]
	internal static IEnumerable<SharedWithMeDocument> GetSharedWithPersonDocs(SPRequestUserContext context, bool isAscendingSort = false, int offset = 0, int rowLimit = 10, string sortFieldName = "LastModifiedTime")
	{
		//IL_0195: Expected O, but got Unknown
		//IL_01d8: Expected O, but got Unknown
		if (SPContext.Current != null)
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetSharedWithPersonDocs", TaggingUtilities.ReserveTag(8722184u), TaggingUtilities.ReserveTag(8722185u), TaggingUtilities.ReserveTag(8722186u), (SPLogType)0))
			{
				try
				{
					if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Site == null)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8722187u), "GetSharedWithPersonDocs:No SPContext");
						throw new InvalidOperationException("currentSPContextNullOrInvalid");
					}
					if (SPContext.Current.Web.CurrentUser == null)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8722188u), "GetSharedWithPersonDocs:No current user");
						throw new InvalidOperationException("currentUserNull");
					}
					if (!SPContext.Current.Web.WebTemplate.Equals("SPSPERS", StringComparison.OrdinalIgnoreCase))
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8722189u), "GetSharedWithPersonDocs:Not personal site");
						throw new InvalidOperationException("currentWebTemplateNotPersonalSite");
					}
					if (SPContext.Current.Web.CurrentUser.IsSiteAdmin)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8722190u), "GetSharedWithPersonDocs:Not another user's site");
						throw new InvalidOperationException("currentUserIsSiteOwner");
					}
					if (string.IsNullOrEmpty(SPContext.Current.Site.OwnerLoginName))
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8722191u), "GetSharedWithPersonDocs:No site owner");
						throw new InvalidOperationException("currentSiteHasNoOwner");
					}
					IEnumerable<SharedWithMeDocument> sharedWithPersonResultsAsSharedWithMeDocs = SharedWithViewWorker.GetSharedWithPersonResultsAsSharedWithMeDocs(SharedWithViewWorker.GetSearchSortFieldName(sortFieldName), isAscendingSort, offset, rowLimit, ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName, SPContext.Current.Site.OwnerLoginName);
					sPReliabilityMonitor.Success();
					return sharedWithPersonResultsAsSharedWithMeDocs;
				}
				catch (InvalidPropertyException ex)
				{
					InvalidPropertyException ex2 = ex;
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8722192u), (Exception)(object)ex2);
					ClientServiceException ex3 = new ClientServiceException(((Exception)(object)ex2).Message, (Exception)(object)ex2);
					ex3.ErrorInformation = new ErrorInformation();
					ex3.ErrorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
					throw ex3;
				}
				catch (SearchServiceNotFoundException ex4)
				{
					SearchServiceNotFoundException ex5 = ex4;
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8722193u), (Exception)(object)ex5);
					throw;
				}
				catch (Exception ex6)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8722194u), ex6);
					throw;
				}
			}
		}
		throw new NotImplementedException();
	}
}
