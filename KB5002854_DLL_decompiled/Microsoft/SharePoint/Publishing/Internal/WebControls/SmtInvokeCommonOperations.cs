using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SmtInvokeCommonOperations
{
	private static string RetryNavigateUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("LongRunningOperationProgress.aspx");

	private static string LongRunningOperationStatusUrl => CommonUtilities.PrependContextLayoutsFolderWithoutStartSlash("LongRunningOperationProgress.aspx?");

	private static string RedirectUrlNoFeatureFormat
	{
		get
		{
			string brandString = Resources.GetBrandString("PublishingUberSiteFeatureTitle");
			return RetryNavigateUrl + "?Error=LroFailureMessage&Errorarg=" + HttpUtility.UrlEncode(brandString) + "&Source={0}";
		}
	}

	private SmtInvokeCommonOperations()
	{
	}

	internal static void MoveWebs(string[] sourceSmtObjectIds, string destSmtObjectId, string navigateWhenDoneUrl)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (string.IsNullOrEmpty(navigateWhenDoneUrl))
		{
			navigateWhenDoneUrl = SPHttpUtility.UrlKeyValueDecode(new SmtContextManager().BuildRelativeUrl(destSmtObjectId, smtContextExpanded: true));
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(destSmtObjectId);
		string empty = string.Empty;
		if (!SMPickerValidator.CheckTargetPermissions(objectSerializer))
		{
			empty = RetryNavigateUrl + "?Error=SmtInadequatePermissionsError&Errorarg=" + objectSerializer.Title + "Source=" + navigateWhenDoneUrl;
			SPUtility.Redirect(empty, (SPRedirectFlags)0, HttpContext.Current);
		}
		MoveWebs moveWebs = new MoveWebs(sourceSmtObjectIds, destSmtObjectId);
		moveWebs.TypeOfOperation = LongRunningOperationJob.OperationType.Move;
		moveWebs.NavigateWhenDoneUrl = navigateWhenDoneUrl;
		moveWebs.RedirectWhenFinished = false;
		moveWebs.Title = Resources.GetString("LroSMMove");
		moveWebs.WaitMessage = Resources.GetFormattedString("LroAutoRedirect", Resources.GetString("SmtMoveLro"));
		empty = string.Empty;
		try
		{
			empty = moveWebs.Start(SPContext.GetContext(HttpContext.Current).Web);
			AddRetryButtonTextToUrl(ref empty);
		}
		catch (InvalidOperationException)
		{
			empty = string.Format(CultureInfo.InvariantCulture, RedirectUrlNoFeatureFormat, new object[1] { navigateWhenDoneUrl });
		}
		if (!string.IsNullOrEmpty(empty))
		{
			SPUtility.Redirect(empty, (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	internal static void Copy(string[] sourceSmtObjectIds, string destSmtObjectId, string navigateWhenDoneUrl)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (string.IsNullOrEmpty(navigateWhenDoneUrl))
		{
			navigateWhenDoneUrl = SPHttpUtility.UrlKeyValueDecode(new SmtContextManager().BuildRelativeUrl(destSmtObjectId, smtContextExpanded: true));
		}
		CopyObjects copyObjects = new CopyObjects(sourceSmtObjectIds, destSmtObjectId);
		copyObjects.TypeOfOperation = LongRunningOperationJob.OperationType.Copy;
		copyObjects.NavigateWhenDoneUrl = navigateWhenDoneUrl;
		copyObjects.RedirectWhenFinished = false;
		copyObjects.Title = Resources.GetString("LroSMCopy");
		copyObjects.WaitMessage = Resources.GetFormattedString("LroAutoRedirect", Resources.GetString("SmtCopyLro"));
		string empty = string.Empty;
		try
		{
			empty = copyObjects.Start(SPContext.GetContext(HttpContext.Current).Web);
			AddRetryButtonTextToUrl(ref empty);
		}
		catch (InvalidOperationException)
		{
			empty = string.Format(CultureInfo.InvariantCulture, RedirectUrlNoFeatureFormat, new object[1] { navigateWhenDoneUrl });
		}
		if (!string.IsNullOrEmpty(empty))
		{
			SPUtility.Redirect(empty, (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	internal static void AddRetryButtonTextToUrl(ref string url)
	{
		if (url.Contains(LongRunningOperationStatusUrl))
		{
			url = url + "&retbtn=" + Resources.GetString("SmtRetryButtonText");
		}
	}

	internal static void MoveItems(string[] sourceSmtObjectIds, string destSmtObjectId, string navigateWhenDoneUrl)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (string.IsNullOrEmpty(navigateWhenDoneUrl))
		{
			navigateWhenDoneUrl = SPHttpUtility.UrlKeyValueDecode(new SmtContextManager().BuildRelativeUrl(destSmtObjectId, smtContextExpanded: true));
		}
		MoveItems moveItems = new MoveItems(sourceSmtObjectIds, destSmtObjectId);
		moveItems.Title = Resources.GetString("LroSMMove");
		moveItems.TypeOfOperation = LongRunningOperationJob.OperationType.Move;
		moveItems.NavigateWhenDoneUrl = navigateWhenDoneUrl;
		moveItems.RedirectWhenFinished = false;
		moveItems.WaitMessage = Resources.GetFormattedString("LroAutoRedirect", Resources.GetString("SmtMoveLro"));
		string empty = string.Empty;
		try
		{
			empty = moveItems.Start(SPContext.Current.Web);
			AddRetryButtonTextToUrl(ref empty);
		}
		catch (InvalidOperationException)
		{
			empty = string.Format(CultureInfo.InvariantCulture, RedirectUrlNoFeatureFormat, new object[1] { navigateWhenDoneUrl });
		}
		if (!string.IsNullOrEmpty(empty))
		{
			SPUtility.Redirect(empty, (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	internal static int DeleteList(ArrayList objectIds, SPSite siteContext)
	{
		ULS.SendTraceTag(947155818u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMT.Delete - begin", null);
		if (objectIds == null)
		{
			return 0;
		}
		ArrayList arrayList = new ArrayList();
		int num = 0;
		foreach (string objectId in objectIds)
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(siteContext, objectId);
			if (!objectSerializer.DoesObjectExist)
			{
				continue;
			}
			object[] data = new object[2] { objectSerializer.Type, objectSerializer.Url };
			if (objectSerializer.Type == "Area" || objectSerializer.Type == "SPWeb")
			{
				arrayList.Add(objectSerializer.Id);
				continue;
			}
			try
			{
				if (objectSerializer.Delete())
				{
					num = checked(num + 1);
					ULS.SendTraceTag(947155819u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMT.Delete - deleted '{0} - {1}'", data);
				}
				else
				{
					ULS.SendTraceTag(947155820u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMT.Delete - Failed to delete '{0} - {1}'", data);
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(947155821u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMT.Delete - Could not delete '{0} - {1}' because '{2}'", objectSerializer.Type, objectSerializer.Url, ex.Message);
			}
		}
		if (arrayList.Count > 0)
		{
			string[] siteObjectIds = (string[])arrayList.ToArray(typeof(string));
			DeleteSites(siteObjectIds);
		}
		ULS.SendTraceTag(947155822u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMT.Delete - end", null);
		return num;
	}

	internal static void DeleteSite(string siteObjectId)
	{
		string[] siteObjectIds = new string[1] { siteObjectId };
		DeleteSites(siteObjectIds);
	}

	internal static void DeleteSites(string[] siteObjectIds)
	{
		ObjectSerializer objectSerializer = null;
		StringCollection stringCollection = new StringCollection();
		for (int i = 0; i < siteObjectIds.Length; i = checked(i + 1))
		{
			objectSerializer = ObjectSerializer.GetObjectSerializer(SPContext.Current.Site, siteObjectIds[i]);
			if (objectSerializer.DoesObjectExist)
			{
				stringCollection.Add(siteObjectIds[i]);
			}
		}
		if (stringCollection.Count >= 1)
		{
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			objectSerializer = ObjectSerializer.GetObjectSerializer(SPContext.Current.Site, stringCollection[0]);
			ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(objectSerializer.Parent);
			string text = SPHttpUtility.UrlKeyValueDecode(new SmtContextManager().BuildRelativeUrl(objectSerializer2.Id, smtContextExpanded: true));
			DeleteRecursive deleteRecursive = new DeleteRecursive(array);
			deleteRecursive.TypeOfOperation = LongRunningOperationJob.OperationType.Delete;
			deleteRecursive.RedirectWhenFinished = false;
			deleteRecursive.WaitMessage = Resources.GetFormattedString("LroAutoRedirect", Resources.GetString("SmtDeleteOperation"));
			deleteRecursive.NavigateWhenDoneUrl = text;
			deleteRecursive.Title = Resources.GetString("LroSMDelete");
			string empty = string.Empty;
			try
			{
				empty = deleteRecursive.Start(SPContext.Current.Web);
				AddRetryButtonTextToUrl(ref empty);
			}
			catch (InvalidOperationException)
			{
				empty = string.Format(CultureInfo.InvariantCulture, RedirectUrlNoFeatureFormat, new object[1] { text });
			}
			if (!string.IsNullOrEmpty(empty))
			{
				SPUtility.Redirect(empty, (SPRedirectFlags)0, HttpContext.Current);
			}
		}
	}
}
