using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E5B RID: 7771
	internal class SharingInput : IDisposable
	{
		// Token: 0x0601332B RID: 78635 RVA: 0x0075F048 File Offset: 0x0075D248
		internal SharingInput(SPSecurableObject securableObject, int groupId, bool useSimplifiedRoles)
		{
			this.Context = SPContext.Current.HttpRequestContext;
			this.url = null;
			this.GroupId = groupId;
			this.UseSimplifiedRoles = useSimplifiedRoles;
			this.securable = securableObject;
			this.SetSecurableObjectInfo();
		}

		// Token: 0x0601332C RID: 78636 RVA: 0x0075F09C File Offset: 0x0075D29C
		[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "53d16e44-e122-4297-9efc-12ba0a9d2e09")]
		private SharingInput(HttpContext context, string url, int groupId, bool useSimplifiedRoles, bool checkForLegacySharingUrl)
		{
			this.url = url;
			this.documentInfo = new DocumentInformation(url, false, null);
			if (this.documentInfo.Web.Site.CompatibilityLevel < 15)
			{
				SPReliabilityMonitorBase.WriteUsageTag(7094468U, "ShareObject API called in 14 mode.", null, default(Guid), null, null);
				throw new NotImplementedException();
			}
			this.Web = this.documentInfo.Web;
			this.Context = context;
			this.GroupId = groupId;
			this.UseSimplifiedRoles = useSimplifiedRoles;
			if (!checkForLegacySharingUrl)
			{
				this.PathInfo = this.documentInfo;
				return;
			}
			Uri uri = new Uri(url);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			if (SharingInput.ShouldUseLegacySharingUrlParsing(nameValueCollection))
			{
				ULS.SendTraceTag(9204057U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharingInput: - using legacy parsing");
				string text = nameValueCollection.Get("forSharing");
				if (!useSimplifiedRoles && !string.IsNullOrWhiteSpace(text) && "1".Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					this.UseSimplifiedRoles = true;
				}
				ShareObjectType shareObjectType;
				string text2;
				SharingInput.GetShareObjectInfo(nameValueCollection, this.Web, out shareObjectType, out text2);
				this.ShareObjectType = shareObjectType;
				this.ShareObjectString = text2;
				return;
			}
			ULS.SendTraceTag(9204058U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharingInput: - using DocumentInformation parsing");
			this.PathInfo = this.documentInfo;
		}

		// Token: 0x0601332D RID: 78637 RVA: 0x0075F1E8 File Offset: 0x0075D3E8
		[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "2f0c195c-f4b0-4c19-8294-b0ef0c4242c0")]
		internal static SharingInput CreateSharingInputFromPath(HttpContext context, string url, int groupId, bool useSimplifiedRoles)
		{
			ULS.SendTraceTag(9204056U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharingInput::CreateSharingInputFromPath - processing path: {0}", new object[] { url });
			return new SharingInput(context, url, groupId, useSimplifiedRoles, true);
		}

		// Token: 0x0601332E RID: 78638 RVA: 0x0075F221 File Offset: 0x0075D421
		[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "1f84903a-3e0d-4ed0-bc1b-1d9b05faa92b")]
		internal static SharingInput CreateSharingInput(HttpContext context, string url, int groupId, bool useSimplifiedRoles)
		{
			return new SharingInput(context, url, groupId, useSimplifiedRoles, false);
		}

		// Token: 0x0601332F RID: 78639 RVA: 0x0075F230 File Offset: 0x0075D430
		[PoundPercentUnsafe(Message = "Use SharingInput(SPSecurableObject, int, bool) instead", ID = "eee7aa8e-99bf-489b-8e95-50ff0377dd70")]
		internal static SharingInput UnsafeGetObjectSharingInput(string objectUrl, bool bypassNoScriptCheck)
		{
			objectUrl = SPHttpUtility.UrlPathDecode(objectUrl, true);
			SharingInput sharingInput = SharingInput.CreateSharingInput(SPContext.Current.HttpRequestContext, objectUrl, 0, false);
			if (SPSharingUtility.IsCrossSiteRequest(sharingInput.Web, SPContext.Current.Web))
			{
				SPUtility.CheckSPMountPointSecurity(true, bypassNoScriptCheck);
			}
			return sharingInput;
		}

		// Token: 0x17005D0F RID: 23823
		// (get) Token: 0x06013330 RID: 78640 RVA: 0x0075F279 File Offset: 0x0075D479
		// (set) Token: 0x06013331 RID: 78641 RVA: 0x0075F281 File Offset: 0x0075D481
		internal bool UseSimplifiedRoles { get; set; }

		// Token: 0x17005D10 RID: 23824
		// (get) Token: 0x06013332 RID: 78642 RVA: 0x0075F28A File Offset: 0x0075D48A
		// (set) Token: 0x06013333 RID: 78643 RVA: 0x0075F292 File Offset: 0x0075D492
		internal SPWeb Web { get; private set; }

		// Token: 0x17005D11 RID: 23825
		// (get) Token: 0x06013334 RID: 78644 RVA: 0x0075F29C File Offset: 0x0075D49C
		internal SPList List
		{
			get
			{
				if (this.list != null)
				{
					return this.list;
				}
				if (this.PathInfo == null)
				{
					return null;
				}
				SPList splist;
				try
				{
					this.list = this.PathInfo.List;
					splist = this.list;
				}
				catch (Exception)
				{
					splist = null;
				}
				return splist;
			}
		}

		// Token: 0x17005D12 RID: 23826
		// (get) Token: 0x06013335 RID: 78645 RVA: 0x0075F2F4 File Offset: 0x0075D4F4
		internal SPListItem ListItem
		{
			get
			{
				if (this.listItem != null)
				{
					return this.listItem;
				}
				if (this.PathInfo == null)
				{
					return null;
				}
				SPListItem splistItem;
				try
				{
					this.listItem = this.PathInfo.ListItem;
					splistItem = this.listItem;
				}
				catch (Exception)
				{
					splistItem = null;
				}
				return splistItem;
			}
		}

		// Token: 0x17005D13 RID: 23827
		// (get) Token: 0x06013336 RID: 78646 RVA: 0x0075F34C File Offset: 0x0075D54C
		// (set) Token: 0x06013337 RID: 78647 RVA: 0x0075F354 File Offset: 0x0075D554
		internal HttpContext Context { get; set; }

		// Token: 0x17005D14 RID: 23828
		// (get) Token: 0x06013338 RID: 78648 RVA: 0x0075F35D File Offset: 0x0075D55D
		// (set) Token: 0x06013339 RID: 78649 RVA: 0x0075F365 File Offset: 0x0075D565
		internal int GroupId { get; set; }

		// Token: 0x17005D15 RID: 23829
		// (get) Token: 0x0601333A RID: 78650 RVA: 0x0075F36E File Offset: 0x0075D56E
		internal bool AddToGroupMode
		{
			get
			{
				return this.GroupId > 0;
			}
		}

		// Token: 0x17005D16 RID: 23830
		// (get) Token: 0x0601333B RID: 78651 RVA: 0x0075F379 File Offset: 0x0075D579
		// (set) Token: 0x0601333C RID: 78652 RVA: 0x0075F381 File Offset: 0x0075D581
		internal DocumentInformation PathInfo { get; private set; }

		// Token: 0x17005D17 RID: 23831
		// (get) Token: 0x0601333D RID: 78653 RVA: 0x0075F38A File Offset: 0x0075D58A
		internal AclUIMode AclMode
		{
			get
			{
				if (this.aclMode == null)
				{
					this.aclMode = new AclUIMode?(SharingInput.GetModeFromObjects(this.List, this.ListItem));
				}
				return this.aclMode.Value;
			}
		}

		// Token: 0x17005D18 RID: 23832
		// (get) Token: 0x0601333E RID: 78654 RVA: 0x0075F3C0 File Offset: 0x0075D5C0
		internal string Url
		{
			get
			{
				if (this.PathInfo != null)
				{
					return this.PathInfo.DocId;
				}
				return this.url;
			}
		}

		// Token: 0x17005D19 RID: 23833
		// (get) Token: 0x0601333F RID: 78655 RVA: 0x0075F3DC File Offset: 0x0075D5DC
		internal SPSecurableObject Securable
		{
			get
			{
				if (this.securable == null)
				{
					this.securable = SharingInput.GetSecurableObject(this.Web, this.List, this.ListItem);
				}
				return this.securable;
			}
		}

		// Token: 0x06013340 RID: 78656 RVA: 0x0075F40C File Offset: 0x0075D60C
		private static AclUIMode GetModeFromObjects(SPList list, SPListItem item)
		{
			AclUIMode aclUIMode;
			if (item != null)
			{
				aclUIMode = SharingInput.GetAclModeForItem(item);
			}
			else if (list != null)
			{
				aclUIMode = SharingInput.GetAclModeForList(list);
			}
			else
			{
				aclUIMode = AclUIMode.WEB;
			}
			return aclUIMode;
		}

		// Token: 0x06013341 RID: 78657 RVA: 0x0075F438 File Offset: 0x0075D638
		private static AclUIMode GetAclModeForList(SPList list)
		{
			AclUIMode aclUIMode;
			if (list.BaseType == SPBaseType.DocumentLibrary)
			{
				aclUIMode = AclUIMode.DOCLIB;
			}
			else
			{
				aclUIMode = AclUIMode.LIST;
			}
			return aclUIMode;
		}

		// Token: 0x06013342 RID: 78658 RVA: 0x0075F458 File Offset: 0x0075D658
		private static AclUIMode GetAclModeForItem(SPListItem item)
		{
			AclUIMode aclUIMode;
			if (item.ParentList.BaseType == SPBaseType.DocumentLibrary)
			{
				if ((string)item["FSObjType"] == "1")
				{
					string text = "";
					if (item["HTML_x0020_File_x0020_Type"] != null)
					{
						text = item["HTML_x0020_File_x0020_Type"].ToString();
					}
					string text2 = SPUtility.MapToControl(item.Web, item.Url, text);
					if (!string.IsNullOrEmpty(text2))
					{
						aclUIMode = AclUIMode.DOCUMENT;
					}
					else
					{
						aclUIMode = AclUIMode.DOCLIBFOLDER;
					}
				}
				else
				{
					aclUIMode = AclUIMode.DOCUMENT;
				}
			}
			else if ((string)item["FSObjType"] == "1")
			{
				aclUIMode = AclUIMode.FOLDER;
			}
			else
			{
				aclUIMode = AclUIMode.LISTITEM;
			}
			return aclUIMode;
		}

		// Token: 0x06013343 RID: 78659 RVA: 0x0075F4FD File Offset: 0x0075D6FD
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

		// Token: 0x06013344 RID: 78660 RVA: 0x0075F50C File Offset: 0x0075D70C
		private static bool ShouldUseLegacySharingUrlParsing(NameValueCollection queryStringParameters)
		{
			return queryStringParameters.Get("forSharing") != null || queryStringParameters.Get("acl_obj") != null || queryStringParameters.Get("obj") != null || queryStringParameters.Get("objURL") != null || queryStringParameters.Get("List") != null;
		}

		// Token: 0x06013345 RID: 78661 RVA: 0x0075F560 File Offset: 0x0075D760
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
				SPList splist = null;
				if (web != null)
				{
					splist = web.Lists.GetById(new Guid(text));
				}
				string text2;
				if (splist != null && splist.BaseType == SPBaseType.DocumentLibrary)
				{
					text2 = ",doclib";
				}
				else
				{
					text2 = ",list";
				}
				objectString = text + text2;
				return;
			}
			objectString = web.Url + ",web";
		}

		// Token: 0x06013346 RID: 78662 RVA: 0x0075F634 File Offset: 0x0075D834
		private void SetSecurableObjectInfo()
		{
			if (this.Securable is SPListItem)
			{
				this.listItem = this.Securable as SPListItem;
				this.list = this.listItem.ParentList;
				this.Web = this.listItem.Web;
				this.aclMode = new AclUIMode?(SharingInput.GetAclModeForItem(this.listItem));
				return;
			}
			if (this.Securable is SPList)
			{
				this.list = this.Securable as SPList;
				this.Web = this.list.ParentWeb;
				this.aclMode = new AclUIMode?(SharingInput.GetAclModeForList(this.list));
				return;
			}
			if (this.Securable is SPWeb)
			{
				this.Web = this.Securable as SPWeb;
				this.aclMode = new AclUIMode?(AclUIMode.WEB);
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06013347 RID: 78663 RVA: 0x0075F70E File Offset: 0x0075D90E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06013348 RID: 78664 RVA: 0x0075F71D File Offset: 0x0075D91D
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.documentInfo != null)
			{
				this.documentInfo.Dispose();
				this.documentInfo = null;
			}
		}

		// Token: 0x0400C8B7 RID: 51383
		private const string OBJECT_FIELD_NAME = "obj";

		// Token: 0x0400C8B8 RID: 51384
		private const string ACL_OBJECT_FIELD_NAME = "acl_obj";

		// Token: 0x0400C8B9 RID: 51385
		internal ShareObjectType ShareObjectType;

		// Token: 0x0400C8BA RID: 51386
		internal string ShareObjectString;

		// Token: 0x0400C8BB RID: 51387
		private string url;

		// Token: 0x0400C8BC RID: 51388
		private DocumentInformation documentInfo;

		// Token: 0x0400C8BD RID: 51389
		private SPList list;

		// Token: 0x0400C8BE RID: 51390
		private SPListItem listItem;

		// Token: 0x0400C8BF RID: 51391
		private AclUIMode? aclMode = null;

		// Token: 0x0400C8C0 RID: 51392
		private SPSecurableObject securable;
	}
}
