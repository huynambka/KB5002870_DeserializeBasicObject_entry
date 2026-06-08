using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SharingInput : IDisposable
{
	private const string OBJECT_FIELD_NAME = "obj";

	private const string ACL_OBJECT_FIELD_NAME = "acl_obj";

	internal ShareObjectType ShareObjectType;

	internal string ShareObjectString;

	private string url;

	private DocumentInformation documentInfo;

	private SPList list;

	private SPListItem listItem;

	private AclUIMode? aclMode = null;

	private SPSecurableObject securable;

	internal bool UseSimplifiedRoles { get; set; }

	internal SPWeb Web { get; private set; }

	internal SPList List
	{
		get
		{
			if (list != null)
			{
				return list;
			}
			if (PathInfo == null)
			{
				return null;
			}
			try
			{
				list = PathInfo.List;
				return list;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	internal SPListItem ListItem
	{
		get
		{
			if (listItem != null)
			{
				return listItem;
			}
			if (PathInfo == null)
			{
				return null;
			}
			try
			{
				listItem = PathInfo.ListItem;
				return listItem;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	internal HttpContext Context { get; set; }

	internal int GroupId { get; set; }

	internal bool AddToGroupMode => GroupId > 0;

	internal DocumentInformation PathInfo { get; private set; }

	internal AclUIMode AclMode
	{
		get
		{
			if (!aclMode.HasValue)
			{
				aclMode = GetModeFromObjects(List, ListItem);
			}
			return aclMode.Value;
		}
	}

	internal string Url
	{
		get
		{
			if (PathInfo != null)
			{
				return PathInfo.DocId;
			}
			return url;
		}
	}

	internal SPSecurableObject Securable
	{
		get
		{
			if (securable == null)
			{
				securable = GetSecurableObject(Web, List, ListItem);
			}
			return securable;
		}
	}

	internal SharingInput(SPSecurableObject securableObject, int groupId, bool useSimplifiedRoles)
	{
		Context = SPContext.Current.HttpRequestContext;
		url = null;
		GroupId = groupId;
		UseSimplifiedRoles = useSimplifiedRoles;
		securable = securableObject;
		SetSecurableObjectInfo();
	}

	[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "53d16e44-e122-4297-9efc-12ba0a9d2e09")]
	private SharingInput(HttpContext context, string url, int groupId, bool useSimplifiedRoles, bool checkForLegacySharingUrl)
	{
		this.url = url;
		documentInfo = new DocumentInformation(url, useContext: false);
		if (documentInfo.Web.Site.CompatibilityLevel < 15)
		{
			SPReliabilityMonitorBase.WriteUsageTag(7094468u, "ShareObject API called in 14 mode.");
			throw new NotImplementedException();
		}
		Web = documentInfo.Web;
		Context = context;
		GroupId = groupId;
		UseSimplifiedRoles = useSimplifiedRoles;
		if (checkForLegacySharingUrl)
		{
			Uri uri = new Uri(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			if (ShouldUseLegacySharingUrlParsing(nameValueCollection))
			{
				ULS.SendTraceTag(9204057u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharingInput: - using legacy parsing");
				string value = nameValueCollection.Get("forSharing");
				if (!useSimplifiedRoles && !string.IsNullOrWhiteSpace(value) && "1".Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					UseSimplifiedRoles = true;
				}
				GetShareObjectInfo(nameValueCollection, Web, out var objectType, out var objectString);
				ShareObjectType = objectType;
				ShareObjectString = objectString;
			}
			else
			{
				ULS.SendTraceTag(9204058u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharingInput: - using DocumentInformation parsing");
				PathInfo = documentInfo;
			}
		}
		else
		{
			PathInfo = documentInfo;
		}
	}

	[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "2f0c195c-f4b0-4c19-8294-b0ef0c4242c0")]
	internal static SharingInput CreateSharingInputFromPath(HttpContext context, string url, int groupId, bool useSimplifiedRoles)
	{
		ULS.SendTraceTag(9204056u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharingInput::CreateSharingInputFromPath - processing path: {0}", url);
		return new SharingInput(context, url, groupId, useSimplifiedRoles, checkForLegacySharingUrl: true);
	}

	[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "1f84903a-3e0d-4ed0-bc1b-1d9b05faa92b")]
	internal static SharingInput CreateSharingInput(HttpContext context, string url, int groupId, bool useSimplifiedRoles)
	{
		return new SharingInput(context, url, groupId, useSimplifiedRoles, checkForLegacySharingUrl: false);
	}

	[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "eee7aa8e-99bf-489b-8e95-50ff0377dd70")]
	internal static SharingInput UnsafeGetObjectSharingInput(string objectUrl, bool bypassNoScriptCheck)
	{
		objectUrl = SPHttpUtility.UrlPathDecode(objectUrl, allowHashParameter: true);
		SharingInput sharingInput = CreateSharingInput(SPContext.Current.HttpRequestContext, objectUrl, 0, useSimplifiedRoles: false);
		if (SPSharingUtility.IsCrossSiteRequest(sharingInput.Web, SPContext.Current.Web))
		{
			SPUtility.CheckSPMountPointSecurity(bThrow: true, bypassNoScriptCheck);
		}
		return sharingInput;
	}

	private static AclUIMode GetModeFromObjects(SPList list, SPListItem item)
	{
		AclUIMode aclUIMode = AclUIMode.WEB;
		if (item != null)
		{
			return GetAclModeForItem(item);
		}
		if (list != null)
		{
			return GetAclModeForList(list);
		}
		return AclUIMode.WEB;
	}

	private static AclUIMode GetAclModeForList(SPList list)
	{
		if (list.BaseType == SPBaseType.DocumentLibrary)
		{
			return AclUIMode.DOCLIB;
		}
		return AclUIMode.LIST;
	}

	private static AclUIMode GetAclModeForItem(SPListItem item)
	{
		if (item.ParentList.BaseType == SPBaseType.DocumentLibrary)
		{
			if ((string)item["FSObjType"] == "1")
			{
				string strProgID = "";
				if (item["HTML_x0020_File_x0020_Type"] != null)
				{
					strProgID = item["HTML_x0020_File_x0020_Type"].ToString();
				}
				string value = SPUtility.MapToControl(item.Web, item.Url, strProgID);
				if (!string.IsNullOrEmpty(value))
				{
					return AclUIMode.DOCUMENT;
				}
				return AclUIMode.DOCLIBFOLDER;
			}
			return AclUIMode.DOCUMENT;
		}
		if ((string)item["FSObjType"] == "1")
		{
			return AclUIMode.FOLDER;
		}
		return AclUIMode.LISTITEM;
	}

	private static SPSecurableObject GetSecurableObject(SPWeb web, SPList list, SPListItem item)
	{
		if (item != null)
		{
			return item;
		}
		if (list != null)
		{
			return list;
		}
		return web;
	}

	private static bool ShouldUseLegacySharingUrlParsing(NameValueCollection queryStringParameters)
	{
		if (queryStringParameters.Get("forSharing") == null && queryStringParameters.Get("acl_obj") == null && queryStringParameters.Get("obj") == null && queryStringParameters.Get("objURL") == null)
		{
			return queryStringParameters.Get("List") != null;
		}
		return true;
	}

	private static void GetShareObjectInfo(NameValueCollection queryStringParameters, SPWeb web, out ShareObjectType objectType, out string objectString)
	{
		objectType = ShareObjectType.ObjectName;
		if (SPSharingUtility.FValidString(queryStringParameters.Get("acl_obj")))
		{
			objectString = queryStringParameters.Get("acl_obj");
			return;
		}
		if (SPSharingUtility.FValidString(queryStringParameters.Get("obj")))
		{
			objectString = queryStringParameters.Get("obj");
			return;
		}
		if (SPSharingUtility.FValidString(queryStringParameters.Get("objURL")))
		{
			objectString = queryStringParameters.Get("objURL");
			objectType = ShareObjectType.ObjectUrl;
			return;
		}
		string text = queryStringParameters.Get("List");
		if (SPSharingUtility.FValidString(text))
		{
			SPList sPList = null;
			if (web != null)
			{
				sPList = web.Lists.GetById(new Guid(text));
			}
			string text2 = ((sPList == null || sPList.BaseType != SPBaseType.DocumentLibrary) ? ",list" : ",doclib");
			objectString = text + text2;
		}
		else
		{
			objectString = web.Url + ",web";
		}
	}

	private void SetSecurableObjectInfo()
	{
		if (Securable is SPListItem)
		{
			listItem = Securable as SPListItem;
			list = listItem.ParentList;
			Web = listItem.Web;
			aclMode = GetAclModeForItem(listItem);
			return;
		}
		if (Securable is SPList)
		{
			list = Securable as SPList;
			Web = list.ParentWeb;
			aclMode = GetAclModeForList(list);
			return;
		}
		if (Securable is SPWeb)
		{
			Web = Securable as SPWeb;
			aclMode = AclUIMode.WEB;
			return;
		}
		throw new NotSupportedException();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && documentInfo != null)
		{
			documentInfo.Dispose();
			documentInfo = null;
		}
	}
}
