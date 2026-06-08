using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement;

[ClientCallableType(Name = "DocumentId", ServerTypeId = "9fafe9c4-ea9e-4ce3-99cc-8f987e6e7fd2", IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocumentIdRestManager
{
	[ClientCallable(IsBeta = true)]
	public DocumentIdRestManager()
	{
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "ResourcePath must not be null.")]
	[ClientCallableMethod(Name = "ResetDocIdByServerRelativePath", OperationType = OperationType.Default, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public void ResetDocIdByServerRelativePath([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath serverRelativeFilePath)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (SPResourcePath.IsNullOrEmpty(serverRelativeFilePath))
		{
			throw new ArgumentNullException("serverRelativeFilePath");
		}
		SPWeb web = SPContext.Current.Web;
		try
		{
			SPFile file = web.GetFile(SPUrlUtility.CombineUrl(web.Url, serverRelativeFilePath.DecodedUrl));
			if (!file.Exists)
			{
				throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", new object[1] { serverRelativeFilePath }));
			}
			SPListItem item = file.Item;
			if (!DocumentId.ResetDocId(item))
			{
				throw new SPException(SPResource.GetString("ChangeStateCheckoutError", new object[0]));
			}
		}
		finally
		{
			((IDisposable)web)?.Dispose();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "0", ErrorType = typeof(InvalidOperationException), Condition = "Operation is not supported for this site.")]
	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(UnauthorizedAccessException), Condition = "Current user does not have required access.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(ArgumentNullException), Condition = "Server Relative Path cannot be null.")]
	[ClientCallableExceptionConstraint(FixedId = "3", ErrorType = typeof(ArgumentNullException), Condition = "ContentTypeId cannot be null or empty.")]
	[ClientCallableExceptionConstraint(FixedId = "4", ErrorType = typeof(SPException), Condition = "Content Type Id is not of supported type.")]
	[ClientCallableExceptionConstraint(FixedId = "5", ErrorType = typeof(FileNotFoundException), Condition = "Document Library not found.")]
	[ClientCallableExceptionConstraint(FixedId = "6", ErrorType = typeof(SPException), Condition = "Unexpected error when attempting to reset docIds in library.")]
	[ClientCallableMethod(Name = "ResetDocIdsInLibrary", OperationType = OperationType.Default, IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public void ResetDocIdsInLibrary([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath serverRelativePath, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "contentTypeId", RESTfulParameterSource = RESTfulParameterSource.Default)] string contentTypeId = null)
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ScopedDocIdWorkItem))
		{
			throw new InvalidOperationException(SPResource.GetString("MethodNotSupported", new object[1] { "ResetDocIdsInLibrary" }));
		}
		SPSite site = SPContext.Current.Site;
		if (!DocumentId.IsFeatureEnabled(site))
		{
			throw new InvalidOperationException(SPResource.GetString("MethodNotSupported", new object[1] { "ResetDocIdsInLibrary" }));
		}
		SPWeb web = SPContext.Current.Web;
		if (web == null || web.CurrentUser == null || !web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException(SPResource.GetString("UserCannotAddWorkItem", new object[0]));
		}
		if (SPResourcePath.IsNullOrEmpty(serverRelativePath))
		{
			throw new ArgumentNullException("serverRelativePath");
		}
		if (string.IsNullOrEmpty(contentTypeId))
		{
			throw new ArgumentNullException("contentTypeId");
		}
		bool flag = false;
		SPContentTypeId val = SPContentTypeId.Empty;
		try
		{
			val = new SPContentTypeId(contentTypeId);
			flag = ((SPContentTypeId)(ref val)).IsChildOf(SPBuiltInContentTypeId.Document) || ((SPContentTypeId)(ref val)).IsChildOf(DlcContentTypeIds.DocumentSet);
		}
		catch (Exception)
		{
		}
		if (!flag)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidContentTypeId", new object[1] { contentTypeId }));
		}
		SPList val2 = null;
		string text = SPUrlUtility.CombineUrl(web.Url, serverRelativePath.DecodedUrl);
		try
		{
			val2 = web.GetList(text);
		}
		catch (Exception)
		{
		}
		if (val2 == null || (int)val2.BaseType != 1)
		{
			throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]), text);
		}
		ScopedDocIdWorkItemPayload scopedDocIdWorkItemPayload = new ScopedDocIdWorkItemPayload();
		scopedDocIdWorkItemPayload.WebId = web.ID;
		scopedDocIdWorkItemPayload.ListId = val2.ID;
		scopedDocIdWorkItemPayload.ContentTypeId = contentTypeId;
		ScopedDocIdWorkItemPayload requestPayload = scopedDocIdWorkItemPayload;
		try
		{
			DocIdWorkitem.StartScopedWorkItem(site, requestPayload);
		}
		catch (Exception ex3)
		{
			throw new SPException(SPResource.GetString("GenericUnexpectedError", new object[0]), ex3);
		}
	}
}
