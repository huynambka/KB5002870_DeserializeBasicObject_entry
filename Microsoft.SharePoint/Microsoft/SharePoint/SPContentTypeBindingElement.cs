using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001314 RID: 4884
	internal class SPContentTypeBindingElement : SPElementDefinition
	{
		// Token: 0x17003A3C RID: 14908
		// (get) Token: 0x0600C2A0 RID: 49824 RVA: 0x004EB83A File Offset: 0x004E9A3A
		public static string RootTag
		{
			get
			{
				return "ContentTypeBinding";
			}
		}

		// Token: 0x17003A3D RID: 14909
		// (get) Token: 0x0600C2A1 RID: 49825 RVA: 0x004EB841 File Offset: 0x004E9A41
		public SPContentTypeId ContentTypeId
		{
			get
			{
				return new SPContentTypeId(base.GetRootAttrVal("ContentTypeId"));
			}
		}

		// Token: 0x17003A3E RID: 14910
		// (get) Token: 0x0600C2A2 RID: 49826 RVA: 0x004EB853 File Offset: 0x004E9A53
		public string ListUrl
		{
			get
			{
				return base.GetRootAttrVal("ListUrl");
			}
		}

		// Token: 0x17003A3F RID: 14911
		// (get) Token: 0x0600C2A3 RID: 49827 RVA: 0x004EB860 File Offset: 0x004E9A60
		public bool RootWebOnly
		{
			get
			{
				return base.GetRootAttrIsTrue("RootWebOnly");
			}
		}

		// Token: 0x0600C2A4 RID: 49828 RVA: 0x004EB870 File Offset: 0x004E9A70
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
		{
			SPWeb spweb;
			if (web != null)
			{
				spweb = web;
			}
			else
			{
				spweb = site.RootWeb;
			}
			string url = spweb.Url;
			if (this.RootWebOnly && !spweb.IsRootWeb)
			{
				ULS.SendTraceTag(1718513712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ContenTypeBinding for ContentTypeId '{0}' in Feature '{1}' was not activated because current web is not the root web.", new object[]
				{
					this.ContentTypeId.ToString(),
					base.FeatureDefinition.Id.ToString("B")
				});
				return;
			}
			ULS.SendTraceTag(926048870U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Applying ContentType '{0}' to list '{1}' on web '{2}'", new object[]
			{
				this.ContentTypeId.ToString(),
				this.ListUrl,
				url
			});
			try
			{
				this.EnsureContentTypeExists(spweb);
			}
			catch (SPException ex)
			{
				bool flag = (SPUtility.IsSaveConflictException(ex) || ex.ErrorCode == -2146232832) && web == null;
				if (flag)
				{
					ULS.SendTraceTag(2433180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Retry applying ContentType '{0}' to list '{1}' on web '{2}' after save conflict with error code {3}.", new object[]
					{
						this.ContentTypeId.ToString(),
						this.ListUrl,
						url,
						ex.ErrorCode
					});
					bool flag2 = false;
					try
					{
						if (web != null)
						{
							spweb = web.Site.OpenWeb(web.ID);
							flag2 = true;
						}
						else
						{
							site.ResetRootWeb();
							spweb = site.RootWeb;
						}
						this.EnsureContentTypeExists(spweb);
						goto IL_0198;
					}
					finally
					{
						if (flag2)
						{
							spweb.Dispose();
						}
						spweb = null;
					}
					goto IL_0196;
					IL_0198:
					goto IL_019A;
				}
				IL_0196:
				throw;
			}
			IL_019A:
			ULS.SendTraceTag(926048871U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Successfully applied ContentType '{0}' to list '{1}' on web '{2}'", new object[]
			{
				this.ContentTypeId.ToString(),
				this.ListUrl,
				url
			});
		}

		// Token: 0x0600C2A5 RID: 49829 RVA: 0x004EBA7C File Offset: 0x004E9C7C
		private SPContentType EnsureContentTypeExists(SPWeb web)
		{
			SPList splist = null;
			string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(this.ListUrl);
			Exception ex = null;
			try
			{
				splist = web.GetList(serverRelativeUrlFromUrl);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			if (splist == null || ex != null)
			{
				ULS.SendTraceTag(926048872U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeBindingElement.ElementActivated(). List '{0}' not found on web '{1}'.", new object[] { serverRelativeUrlFromUrl, web.Url });
				string @string = SPResource.GetString("ListDoesNotExist", new object[] { serverRelativeUrlFromUrl, web.Url });
				throw (ex == null) ? new ArgumentException(@string) : new ArgumentException(@string, ex);
			}
			SPContentType spcontentType = null;
			try
			{
				spcontentType = web.AvailableContentTypes[this.ContentTypeId];
			}
			catch (Exception ex3)
			{
				ex = ex3;
			}
			if (spcontentType == null || ex != null)
			{
				ULS.SendTraceTag(926048873U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeBindingElement.ElementActivated(). ContentType '{0}' not found on web '{1}'.", new object[]
				{
					this.ContentTypeId.ToString(),
					web.Url
				});
				string string2 = SPResource.GetString("ContentTypeIdNotFound", new object[] { this.ContentTypeId.ToString() });
				throw (ex == null) ? new ArgumentOutOfRangeException(string2) : new ArgumentOutOfRangeException(string2, ex);
			}
			SPContentType spcontentType2 = null;
			try
			{
				SPContentTypeId spcontentTypeId = splist.ContentTypes.BestMatch(this.ContentTypeId);
				if (spcontentTypeId.Parent.Equals(spcontentType.Id))
				{
					return splist.ContentTypes[spcontentTypeId];
				}
				if (!splist.ContentTypesEnabled)
				{
					ULS.SendTraceTag(926048874U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Setting ContentTypesEnabled = true on list '{0}' in web '{1}'.", new object[] { serverRelativeUrlFromUrl, web.Url });
					splist.ContentTypesEnabled = true;
					splist.Update();
				}
				splist.ContentTypes.Add(spcontentType);
				SPContentTypeId spcontentTypeId2 = splist.ContentTypes.BestMatch(this.ContentTypeId);
				spcontentType2 = splist.ContentTypes[spcontentTypeId2];
				if (spcontentType.IsAllowedInContentTypeOrder)
				{
					IList<SPContentType> uniqueContentTypeOrder = splist.RootFolder.UniqueContentTypeOrder;
					if (uniqueContentTypeOrder != null)
					{
						uniqueContentTypeOrder.Add(spcontentType2);
						splist.RootFolder.UniqueContentTypeOrder = uniqueContentTypeOrder;
						splist.RootFolder.Update();
					}
				}
				splist.Lists.SetListsStateAsDirty();
				ULS.ShipAssertTag(946433639U, ULSCat.msoulscat_WSS_General, spcontentTypeId2.Parent.Equals(spcontentType.Id), "SPContentTypeBindingElement.ElementActivated(): Content type applied to list '{0}' in web '{1}' does not have correct parent id. CTID applied = '{2}', Best Match Found = '{3}'", new object[]
				{
					serverRelativeUrlFromUrl,
					web.Url,
					this.ContentTypeId.ToString(),
					spcontentTypeId2.ToString()
				});
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(1731409005U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeBindingElement.ElementActivated(). An error occurred binding content type '{0}' to list '{1}' on web '{2}'.  Exception '{3}'.", new object[]
				{
					this.ContentTypeId.ToString(),
					serverRelativeUrlFromUrl,
					web.Url,
					ex4.Message
				});
				string string3 = SPResource.GetString("ErrorBindingContentType", new object[]
				{
					this.ContentTypeId.ToString(),
					serverRelativeUrlFromUrl,
					web.Url,
					ex4.Message
				});
				throw new SPException(string3, ex4);
			}
			return spcontentType2;
		}
	}
}
