using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint
{
	// Token: 0x0200154D RID: 5453
	[ClientCallableObjectFactory(ServerTypeId = "740c6a0b-85e2-48a0-a494-e0f1759d4aa7")]
	internal class SPObjectFactory : ClientCallableObjectFactory
	{
		// Token: 0x0600DF66 RID: 57190 RVA: 0x00582A87 File Offset: 0x00580C87
		public override void Init(string[] objectIdHints)
		{
		}

		// Token: 0x0600DF67 RID: 57191 RVA: 0x00582A8C File Offset: 0x00580C8C
		private static bool IsValidSite(SPSite site)
		{
			if (site == null)
			{
				ULS.SendTraceTag(6129873U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "site object is null");
				return false;
			}
			bool flag = site.ID == SPContext.Current.Site.ID || (site.SiteSubscription != null && SPContext.Current.Site.SiteSubscription != null && SPContext.Current.Site.SiteSubscription.Id.Equals(site.SiteSubscription.Id));
			if (!flag)
			{
				ULS.SendTraceTag(20027016U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "IsValidSite: ret = {0}, Site.Id = {1}, SPContext.Current.Site.Id = {2}, Site.SiteSubscription = {3}, SPContext.Current.Site.SiteSubscription = {4}", new object[]
				{
					flag,
					site.ID,
					SPContext.Current.Site.ID,
					(site.SiteSubscription == null) ? "null" : site.SiteSubscription.Id.ToString(),
					(SPContext.Current.Site.SiteSubscription == null) ? "null" : SPContext.Current.Site.SiteSubscription.Id.ToString()
				});
				flag = SPAppContextSite.IsAccessAllowed(SPContext.Current.Site, site, site.ID.ToString());
			}
			else
			{
				ULS.SendTraceTag(6129874U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site.Id = {0}, SPContext.Current.Site.Id = {1}, Site.SiteSubscription = {2}, SPContext.Current.Site.SiteSubscription = {3}", new object[]
				{
					site.ID,
					SPContext.Current.Site.ID,
					site.SiteSubscription,
					SPContext.Current.Site.SiteSubscription
				});
			}
			return flag;
		}

		// Token: 0x0600DF68 RID: 57192 RVA: 0x00582C44 File Offset: 0x00580E44
		public override object GetObjectById(string id)
		{
			string[] array = id.Split(SPObjectFactory.s_separator, StringSplitOptions.RemoveEmptyEntries);
			object obj = null;
			object obj2 = null;
			int i = 0;
			while (i < array.Length)
			{
				if (i + 1 >= array.Length)
				{
					throw new ArgumentException(SPResource.GetString("InvalidObjectId", new object[] { id }));
				}
				ULS.SendTraceTag(6129875U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Constructing object of type '{0}'", new object[] { array[i] });
				string text;
				if ((text = array[i]) != null)
				{
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600dbfd-1 == null)
					{
						<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600dbfd-1 = new Dictionary<string, int>(38)
						{
							{ "site", 0 },
							{ "web", 1 },
							{ "list", 2 },
							{ "appinstance", 3 },
							{ "tenantappinstance", 4 },
							{ "appsourceinfo", 5 },
							{ "field", 6 },
							{ "item", 7 },
							{ "view", 8 },
							{ "form", 9 },
							{ "feature", 10 },
							{ "eventreceiver", 11 },
							{ "folder", 12 },
							{ "file", 13 },
							{ "contenttype", 14 },
							{ "u", 15 },
							{ "g", 16 },
							{ "ra", 17 },
							{ "rd", 18 },
							{ "wpd", 19 },
							{ "wfa", 20 },
							{ "wft", 21 },
							{ "recyclebinitem", 22 },
							{ "navnode", 23 },
							{ "usercustomaction", 24 },
							{ "fl", 25 },
							{ "fi", 26 },
							{ "pns", 27 },
							{ "at", 28 },
							{ "extappp", 29 },
							{ "intapp", 30 },
							{ "audit", 31 },
							{ "timezone", 32 },
							{ "listtemp", 33 },
							{ "clisttemp", 34 },
							{ "liv", 35 },
							{ "alert", 36 },
							{ "cof", 37 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600dbfd-1.TryGetValue(text, out num))
					{
						switch (num)
						{
						case 0:
						{
							Guid guid = new Guid(array[i + 1]);
							if (guid == SPContext.Current.Site.ID)
							{
								obj2 = SPContext.Current.Site;
							}
							else
							{
								SPSite spsite;
								try
								{
									spsite = new SPSite(guid);
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(6129876U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Error occured when creating the site object [Id = {0}, Error Message = {1}, Details = {2}]", new object[]
									{
										guid,
										ex.Message,
										ex.ToString()
									});
									throw SPObjectFactory.CreateInvalidObjectIdException(id, ex);
								}
								if (!SPObjectFactory.IsValidSite(spsite))
								{
									if (SPKillSwitch.IsActivated(SPObjectFactory.GetObjectByIdSPSiteInvalidate, "9/6/2016", "GetObjectByIdSPSiteInvalidate"))
									{
										ULS.SendTraceTag(6129877U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site with [Id = {0}] is not valid", new object[] { guid });
										throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
									}
									if (spsite == null)
									{
										ULS.SendTraceTag(20027020U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site with [Id = {0}] is not valid; AND site was null so nothing to invalidate in the sitecache", new object[] { guid });
										throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
									}
									ULS.SendTraceTag(20027017U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site with [Id = {0}] is not valid; invalidating the sitecache and retrying to obtain the site, using Site.Url: {1}, Site.ID: {2}", new object[] { guid, spsite.Url, spsite.ID });
									try
									{
										SPSite.InvalidateCacheEntry(new Uri(spsite.Url), guid);
										spsite = new SPSite(guid);
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(20027018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error occured when invalidating and re-creating the site object [Id = {0}, Error Message = {1}, Details = {2}]", new object[]
										{
											guid,
											ex2.Message,
											ex2.ToString()
										});
										throw SPObjectFactory.CreateInvalidObjectIdException(id, ex2);
									}
									if (!SPObjectFactory.IsValidSite(spsite))
									{
										ULS.SendTraceTag(20027019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Site with [Id = {0}] is not valid", new object[] { guid });
										throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
									}
								}
								obj2 = spsite;
							}
							break;
						}
						case 1:
						{
							Guid guid2 = new Guid(array[i + 1]);
							if (SPContext.Current.Web.ID == guid2)
							{
								obj2 = SPContext.Current.Web;
							}
							else
							{
								SPWeb spweb = null;
								if (this.m_webCache.TryGetValue(guid2, out spweb) && !spweb.IsClosed)
								{
									obj2 = spweb;
								}
								else
								{
									SPSite spsite2 = null;
									if (obj != null)
									{
										spsite2 = obj as SPSite;
									}
									if (spsite2 == null)
									{
										spsite2 = SPContext.Current.Site;
									}
									spweb = spsite2.OpenWeb(guid2);
									this.m_webCache[guid2] = spweb;
									obj2 = spweb;
								}
							}
							break;
						}
						case 2:
						{
							Guid guid3 = new Guid(array[i + 1]);
							if (guid3 == SPContext.Current.Web.UserInfoListId)
							{
								obj2 = SPContext.Current.Web.SiteUserInfoList;
							}
							else
							{
								StringBuilder stringBuilder = new StringBuilder();
								for (int j = 0; j <= i + 1; j++)
								{
									if (stringBuilder.Length > 0)
									{
										stringBuilder.Append(SPObjectFactory.s_separator[0]);
									}
									stringBuilder.Append(array[j]);
								}
								SPList splist;
								if (!this.m_listCache.TryGetValue(stringBuilder.ToString(), out splist))
								{
									SPWeb spweb2 = obj as SPWeb;
									if (spweb2 == null)
									{
										throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
									}
									if (guid3 == spweb2.UserInfoListId)
									{
										splist = spweb2.SiteUserInfoList;
									}
									else
									{
										splist = spweb2.Lists.GetById(guid3);
									}
									this.m_listCache[stringBuilder.ToString()] = splist;
								}
								obj2 = splist;
							}
							break;
						}
						case 3:
						{
							Guid guid4 = new Guid(array[i + 1]);
							SPWeb spweb3 = obj as SPWeb;
							SPAppInstance appInstance = SPAppCatalog.GetAppInstance(spweb3, guid4);
							obj2 = appInstance;
							break;
						}
						case 4:
						{
							Guid guid5 = new Guid(array[i + 1]);
							SPWeb spweb4 = obj as SPWeb;
							SPTenantAppInstance tenantAppInstance = TenantAppUtility.GetTenantAppInstance(spweb4, guid5);
							obj2 = tenantAppInstance;
							break;
						}
						case 5:
						{
							Guid guid6 = new Guid(array[i + 1]);
							SPWeb spweb5 = obj as SPWeb;
							SPApp appBySourceInfoId = SPAppCatalog.GetAppBySourceInfoId(spweb5, guid6);
							obj2 = appBySourceInfoId;
							break;
						}
						case 6:
						{
							Guid guid7 = new Guid(array[i + 1]);
							if (obj is SPList)
							{
								SPList splist2 = (SPList)obj;
								obj2 = splist2.Fields[guid7];
							}
							else
							{
								SPWeb spweb6 = (SPWeb)obj;
								SPField spfield = spweb6.Fields.GetFieldById(guid7, false);
								if (spfield == null)
								{
									spfield = spweb6.AvailableFields[guid7];
								}
								obj2 = spfield;
							}
							break;
						}
						case 7:
						{
							SPList splist3 = (SPList)obj;
							string[] array2 = array[i + 1].Split(SPObjectFactory.s_listItemSubSeparator, StringSplitOptions.RemoveEmptyEntries);
							if ((splist3.HasExternalDataSource && array2.Length == 0) || (!splist3.HasExternalDataSource && array2.Length < 2))
							{
								ULS.SendTraceTag(6129878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "List with [Id = {0}] has an external data source and invalid data exists for the list '{1}'", new object[]
								{
									splist3.ID,
									array[i + 1]
								});
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							int num2 = -1;
							try
							{
								if (splist3.HasExternalDataSource)
								{
									obj2 = splist3.GetItemByStringId_Client(array2[0]);
								}
								else
								{
									num2 = int.Parse(array2[0], CultureInfo.InvariantCulture);
									bool flag = array2[1] == "1";
									obj2 = splist3.GetItemById_Client(num2, flag);
								}
								break;
							}
							catch (ArgumentException ex3)
							{
								ULS.SendTraceTag(6129879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cannot get the listitem with [Id = {0}]", new object[] { num2 });
								throw new SPException(ex3.Message, -2130575338);
							}
							goto IL_08A0;
						}
						case 8:
							goto IL_08A0;
						case 9:
						{
							SPList splist4 = (SPList)obj;
							Guid guid8 = new Guid(array[i + 1]);
							obj2 = null;
							using (IEnumerator enumerator = splist4.Forms.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj3 = enumerator.Current;
									SPForm spform = (SPForm)obj3;
									if (spform.ID == guid8)
									{
										obj2 = spform;
										break;
									}
								}
								break;
							}
							goto IL_092F;
						}
						case 10:
							goto IL_092F;
						case 11:
						{
							Guid guid9 = new Guid(array[i + 1]);
							if (obj is SPSite)
							{
								SPSite spsite3 = (SPSite)obj;
								obj2 = spsite3.EventReceivers[guid9];
							}
							else if (obj is SPWeb)
							{
								SPWeb spweb7 = (SPWeb)obj;
								obj2 = spweb7.EventReceivers[guid9];
							}
							else
							{
								if (!(obj is SPList))
								{
									ULS.SendTraceTag(6129881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for event [Id = {0}] is not a site, web or list", new object[] { guid9 });
									throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
								}
								SPList splist5 = (SPList)obj;
								obj2 = splist5.EventReceivers[guid9];
							}
							break;
						}
						case 12:
						{
							Guid guid10 = new Guid(array[i + 1]);
							SPWeb spweb8 = obj as SPWeb;
							if (spweb8 == null)
							{
								ULS.SendTraceTag(6129882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for folder [Id = {0}] is not a web", new object[] { guid10 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							obj2 = spweb8.GetFolder(guid10);
							break;
						}
						case 13:
						{
							string text2 = array[i + 1];
							SPWeb spweb9 = obj as SPWeb;
							if (spweb9 == null)
							{
								ULS.SendTraceTag(6129883U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for file [Url = {0}] is not a web", new object[] { text2 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							if (!SPKillSwitch.IsActivated(SPObjectFactory.GetObjectByIdUseResourcePathForFileKillSwitchId, "09/29/2017", "Use SPResourcePath to resolve SPFile reference in GetObjectById"))
							{
								SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text2);
								obj2 = spweb9.GetFile(spresourcePath);
							}
							else
							{
								obj2 = spweb9.GetFile(text2);
							}
							break;
						}
						case 14:
						{
							string text3 = array[i + 1];
							if (obj is SPWeb)
							{
								SPWeb spweb10 = (SPWeb)obj;
								obj2 = spweb10.ContentTypes.GetById(text3);
							}
							else
							{
								if (!(obj is SPList))
								{
									ULS.SendTraceTag(6129884U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for contentType [Id = {0}] is not a web or list", new object[] { text3 });
									throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
								}
								SPList splist6 = (SPList)obj;
								obj2 = splist6.ContentTypes.GetById(text3);
							}
							break;
						}
						case 15:
						{
							string text4 = array[i + 1];
							int num3 = int.Parse(text4, CultureInfo.InvariantCulture);
							SPSite spsite4 = obj as SPSite;
							if (spsite4 == null)
							{
								ULS.SendTraceTag(6129885U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent site object is null");
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							if (!SPObjectFactory.IsValidSite(spsite4))
							{
								ULS.SendTraceTag(6129886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site [Id = {0}] is not valid", new object[] { spsite4.ID });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							if (spsite4.ID == SPContext.Current.Site.ID)
							{
								if (num3 == SPContext.Current.Web.CurrentUser.ID)
								{
									obj2 = SPContext.Current.Web.CurrentUser;
								}
								else
								{
									obj2 = SPContext.Current.Web.SiteUsers.GetByID(num3);
								}
							}
							else
							{
								obj2 = spsite4.RootWeb.SiteUsers.GetByID(num3);
							}
							break;
						}
						case 16:
						{
							string text5 = array[i + 1];
							int num4 = int.Parse(text5, CultureInfo.InvariantCulture);
							SPSite spsite5 = obj as SPSite;
							if (spsite5 == null)
							{
								ULS.SendTraceTag(6129887U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent site object is null");
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							if (!SPObjectFactory.IsValidSite(spsite5))
							{
								ULS.SendTraceTag(6129888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Site [Id = {0}] is not valid", new object[] { spsite5.ID });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							if (spsite5.ID == SPContext.Current.Site.ID)
							{
								obj2 = SPContext.Current.Web.SiteGroups.GetByID(num4);
							}
							else
							{
								obj2 = spsite5.RootWeb.SiteGroups.GetByID(num4);
							}
							break;
						}
						case 17:
						{
							SPSecurableObject spsecurableObject = obj as SPSecurableObject;
							if (spsecurableObject == null)
							{
								ULS.SendTraceTag(6129889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object is not SPSecurableObject object");
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							string text6 = array[i + 1];
							int num5 = int.Parse(text6, CultureInfo.InvariantCulture);
							obj2 = spsecurableObject.RoleAssignments.GetByPrincipalId(num5);
							break;
						}
						case 18:
						{
							string text7 = array[i + 1];
							int num6 = int.Parse(text7, CultureInfo.InvariantCulture);
							SPWeb spweb11 = obj as SPWeb;
							if (spweb11 == null)
							{
								ULS.SendTraceTag(6129890U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for RoleDefinition [Id = {0}] is not a web", new object[] { text7 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							obj2 = spweb11.RoleDefinitions.GetById(num6);
							break;
						}
						case 19:
						{
							string text8 = array[i + 1];
							PersonalizationScope personalizationScope;
							Guid guid11;
							SPObjectFactory.ParseWebPartDefId(text8, out personalizationScope, out guid11);
							SPFile spfile = obj as SPFile;
							if (spfile == null)
							{
								ULS.SendTraceTag(6129891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for WebPartDefinition [Id = {0}] is not a SPFile object", new object[] { text8 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPLimitedWebPartManager limitedWebPartManager = spfile.GetLimitedWebPartManager(personalizationScope);
							global::System.Web.UI.WebControls.WebParts.WebPart webPart = limitedWebPartManager.WebParts[guid11];
							obj2 = new SPWebPartDefinition(guid11, webPart, limitedWebPartManager);
							break;
						}
						case 20:
						{
							string text9 = array[i + 1];
							Guid guid12 = new Guid(text9);
							if (obj is SPWeb)
							{
								SPWeb spweb12 = (SPWeb)obj;
								obj2 = spweb12.WorkflowAssociations[guid12];
							}
							else if (obj is SPList)
							{
								SPList splist7 = (SPList)obj;
								obj2 = splist7.WorkflowAssociations[guid12];
							}
							else
							{
								if (!(obj is SPContentType))
								{
									ULS.SendTraceTag(6131712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for WorkflowAssociation [Id = {0}] is not a web, list or contentType", new object[] { text9 });
									throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
								}
								SPContentType spcontentType = (SPContentType)obj;
								obj2 = spcontentType.WorkflowAssociations[guid12];
							}
							break;
						}
						case 21:
						{
							string text10 = array[i + 1];
							Guid guid13 = new Guid(text10);
							SPWeb spweb13 = obj as SPWeb;
							if (spweb13 == null)
							{
								ULS.SendTraceTag(6131713U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for WorkflowTemplate [Id = {0}] is not a web", new object[] { text10 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							obj2 = spweb13.WorkflowTemplates[guid13];
							break;
						}
						case 22:
						{
							string text11 = array[i + 1];
							Guid guid14 = new Guid(text11);
							if (obj is SPSite)
							{
								SPSite spsite6 = (SPSite)obj;
								obj2 = spsite6.RecycleBin.GetItemById(guid14);
							}
							else
							{
								if (!(obj is SPWeb))
								{
									ULS.SendTraceTag(6131714U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for RecycleBinItem [Id = {0}] is not a site or web", new object[] { text11 });
									throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
								}
								SPWeb spweb14 = (SPWeb)obj;
								obj2 = spweb14.RecycleBin.GetItemById(guid14);
							}
							break;
						}
						case 23:
						{
							string text12 = array[i + 1];
							SPWeb spweb15 = obj as SPWeb;
							if (spweb15 == null)
							{
								ULS.SendTraceTag(6131715U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for NavigationNode [Id = {0}] is not a web", new object[] { text12 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							int num7 = int.Parse(text12, CultureInfo.InvariantCulture);
							obj2 = spweb15.Navigation.GetNodeById(num7);
							break;
						}
						case 24:
						{
							Guid guid15 = new Guid(array[i + 1]);
							if (obj is SPSite)
							{
								SPSite spsite7 = (SPSite)obj;
								obj2 = spsite7.UserCustomActions[guid15];
							}
							else if (obj is SPWeb)
							{
								SPWeb spweb16 = (SPWeb)obj;
								obj2 = spweb16.UserCustomActions[guid15];
							}
							else
							{
								if (!(obj is SPList))
								{
									ULS.SendTraceTag(6131716U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for UserCustomAction [Id = {0}] is not a site, web or list", new object[] { guid15 });
									throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
								}
								SPList splist8 = (SPList)obj;
								obj2 = splist8.UserCustomActions[guid15];
							}
							break;
						}
						case 25:
						{
							Guid guid16 = new Guid(array[i + 1]);
							if (!(obj is SPContentType))
							{
								ULS.SendTraceTag(6131717U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for FieldLink [Id = {0}] is not a contentType", new object[] { guid16 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPContentType spcontentType2 = (SPContentType)obj;
							obj2 = spcontentType2.FieldLinks[guid16];
							break;
						}
						case 26:
						{
							int num8 = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
							if (!(obj is SPFile))
							{
								ULS.SendTraceTag(6131718U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for FileVersion [Id = {0}] is not a SPFile", new object[] { num8 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPFile spfile2 = (SPFile)obj;
							obj2 = spfile2.Versions.GetVersionFromID(num8);
							break;
						}
						case 27:
						{
							if (!(obj is SPWeb))
							{
								ULS.SendTraceTag(6131719U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for PushNotificationSubscriber is not a web");
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPWeb spweb17 = (SPWeb)obj;
							SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(spweb17);
							int num9;
							if (int.TryParse(array[i + 1], out num9))
							{
								obj2 = sppushNotificationSubscriberProvider.ReadSubscriber(num9);
							}
							break;
						}
						case 28:
						{
							SPListItem splistItem = obj as SPListItem;
							if (splistItem == null)
							{
								ULS.SendTraceTag(6131720U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for Attachment is not a SPListItem");
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							obj2 = splistItem.Attachments_Client.GetByFileName(array[i + 1]);
							break;
						}
						case 29:
						{
							SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
							obj2 = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromNameIdentifier(array[i + 1]));
							break;
						}
						case 30:
						{
							SPAppPrincipalManager manager2 = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
							obj2 = manager2.LookupAppPrincipal(SPAppPrincipalIdentityProvider.Internal, SPAppPrincipalName.CreateFromNameIdentifier(array[i + 1]));
							break;
						}
						case 31:
						{
							if (!(obj is SPSite))
							{
								ULS.SendTraceTag(6640995U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid audit identity '{0}'", new object[] { id });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPSite spsite8 = obj as SPSite;
							obj2 = spsite8.Audit;
							break;
						}
						case 32:
						{
							int num10 = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
							foreach (object obj4 in SPRegionalSettings.GlobalTimeZones)
							{
								SPTimeZone sptimeZone = (SPTimeZone)obj4;
								if (sptimeZone.Id == num10)
								{
									obj2 = sptimeZone;
								}
							}
							if (obj2 == null)
							{
								ULS.SendTraceTag(7608090U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Unable to find this timezone id in SPRegionalSettings.GlobalTimeZones. '{0}'", new object[] { id });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							break;
						}
						case 33:
						{
							string text13 = array[i + 1];
							text13 = SPHttpUtility.UrlKeyValueDecode(text13);
							if (!(obj is SPWeb))
							{
								ULS.SendTraceTag(18088670U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid list template identity '{0}'", new object[] { id });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPWeb spweb18 = obj as SPWeb;
							obj2 = spweb18.ListTemplates[text13];
							break;
						}
						case 34:
						{
							string text14 = array[i + 1];
							text14 = SPHttpUtility.UrlKeyValueDecode(text14);
							if (!(obj is SPWeb))
							{
								ULS.SendTraceTag(18088671U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid list template identity '{0}'", new object[] { id });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPWeb spweb19 = obj as SPWeb;
							SPListTemplateCollection customListTemplates = spweb19.Site.GetCustomListTemplates(spweb19);
							obj2 = customListTemplates[text14];
							break;
						}
						case 35:
						{
							int num11 = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
							if (!(obj is SPListItem))
							{
								ULS.SendTraceTag(23962845U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for ListItemVersion [Id = {0}] is not a SPListItem", new object[] { num11 });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPListItem splistItem2 = (SPListItem)obj;
							obj2 = splistItem2.Versions.GetVersionFromID(num11);
							break;
						}
						case 36:
						{
							Guid guid17 = Guid.Parse(array[i + 1]);
							if (obj is SPUser)
							{
								SPUser spuser = (SPUser)obj;
								obj2 = spuser.Alerts[guid17];
							}
							else
							{
								if (!(obj is SPWeb))
								{
									ULS.SendTraceTag(25298335U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for alert [Id = {0}] is not a user or web", new object[] { guid17 });
									throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
								}
								SPWeb spweb20 = (SPWeb)obj;
								obj2 = spweb20.Alerts[guid17];
							}
							break;
						}
						case 37:
						{
							int num12 = int.Parse(array[i + 1], CultureInfo.InvariantCulture);
							if (!(obj is SPList))
							{
								ULS.SendTraceTag(36315542U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid checked out file identity '{0}'", new object[] { id });
								throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
							}
							SPDocumentLibrary spdocumentLibrary = obj as SPDocumentLibrary;
							SPCheckedOutFileCollection spcheckedOutFileCollection = new SPCheckedOutFileCollection(spdocumentLibrary, spdocumentLibrary.CheckedOutFiles);
							obj2 = spcheckedOutFileCollection.GetById(num12);
							break;
						}
						default:
							goto IL_1602;
						}
						IL_1631:
						obj = obj2;
						i += 2;
						continue;
						IL_08A0:
						SPList splist9 = (SPList)obj;
						Guid guid18 = new Guid(array[i + 1]);
						obj2 = splist9.GetView(guid18);
						goto IL_1631;
						IL_092F:
						Guid guid19 = new Guid(array[i + 1]);
						if (obj is SPSite)
						{
							SPSite spsite9 = (SPSite)obj;
							obj2 = spsite9.Features[guid19];
							goto IL_1631;
						}
						if (obj is SPWeb)
						{
							SPWeb spweb21 = (SPWeb)obj;
							obj2 = spweb21.Features[guid19];
							goto IL_1631;
						}
						ULS.SendTraceTag(6129880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Parent object for feature [Id = {0}] is not a site or web", new object[] { guid19 });
						throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
					}
				}
				IL_1602:
				ULS.SendTraceTag(6131721U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Invalid object type '{0}'", new object[] { array[i] });
				throw SPObjectFactory.CreateInvalidObjectIdException(id, null);
			}
			return obj2;
		}

		// Token: 0x0600DF69 RID: 57193 RVA: 0x005842D4 File Offset: 0x005824D4
		private static ArgumentException CreateInvalidObjectIdException(string id, Exception innerException = null)
		{
			ULS.SendTraceTag(846083190U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "CreateInvalidObjectIdException: The object identity '{0}' is not valid. InnerException: {1}", new object[]
			{
				id,
				(innerException == null) ? "(null)" : innerException.ToString()
			});
			return new ArgumentException(SPResource.GetString("InvalidObjectId", new object[] { id }));
		}

		// Token: 0x0600DF6A RID: 57194 RVA: 0x00584331 File Offset: 0x00582531
		private static string CombineId(params string[] parts)
		{
			return SPObjectFactory.AppendId(string.Empty, parts);
		}

		// Token: 0x0600DF6B RID: 57195 RVA: 0x00584340 File Offset: 0x00582540
		private static string AppendId(string id, params string[] parts)
		{
			StringBuilder stringBuilder = new StringBuilder(id);
			for (int i = 0; i < parts.Length; i++)
			{
				if (string.IsNullOrEmpty(parts[i]))
				{
					throw new ArgumentException();
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(SPObjectFactory.s_separator[0]);
				}
				stringBuilder.Append(parts[i]);
			}
			if (stringBuilder.Length == 0)
			{
				throw new ArgumentException();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600DF6C RID: 57196 RVA: 0x005843A8 File Offset: 0x005825A8
		internal static string GetSiteCanonicalId(SPSite site)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				site.ID.ToString("D")
			});
		}

		// Token: 0x0600DF6D RID: 57197 RVA: 0x005843E0 File Offset: 0x005825E0
		internal static string GetAuditForSiteCanonicalId(SPSite site)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				site.ID.ToString("D"),
				"audit",
				"0"
			});
		}

		// Token: 0x0600DF6E RID: 57198 RVA: 0x00584428 File Offset: 0x00582628
		internal static string GetTimeZoneCanonicalId(SPTimeZone timeZone)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"timezone",
				timeZone.Id.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF6F RID: 57199 RVA: 0x00584460 File Offset: 0x00582660
		internal static string GetWebCanonicalId(SPWeb web)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				web.Site.ID.ToString("D"),
				"web",
				web.ID.ToString("D")
			});
		}

		// Token: 0x0600DF70 RID: 57200 RVA: 0x005844BC File Offset: 0x005826BC
		internal static string GetListCanonicalId(SPList list)
		{
			if (list.IsUserInformationList)
			{
				return SPObjectFactory.GetListCanonicalId(list.ID, list.Lists.Web.ID, list.Lists.Web.Site.ID);
			}
			return SPObjectFactory.GetListCanonicalId(list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
		}

		// Token: 0x0600DF71 RID: 57201 RVA: 0x00584528 File Offset: 0x00582728
		private static string GetListCanonicalId(Guid listId, Guid webId, Guid siteId)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				siteId.ToString("D"),
				"web",
				webId.ToString("D"),
				"list",
				listId.ToString("D")
			});
		}

		// Token: 0x0600DF72 RID: 57202 RVA: 0x00584588 File Offset: 0x00582788
		internal static string GetAppInstanceCanonicalId(Guid appInstanceId, Guid inWebId, Guid inSiteId)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				inSiteId.ToString("D"),
				"web",
				inWebId.ToString("D"),
				"appinstance",
				appInstanceId.ToString("D")
			});
		}

		// Token: 0x0600DF73 RID: 57203 RVA: 0x005845E8 File Offset: 0x005827E8
		internal static string GetTenantAppInstanceCanonicalId(Guid appInstanceId, Guid webId, Guid siteId)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				siteId.ToString("D"),
				"web",
				webId.ToString("D"),
				"tenantappinstance",
				appInstanceId.ToString("D")
			});
		}

		// Token: 0x0600DF74 RID: 57204 RVA: 0x00584648 File Offset: 0x00582848
		internal static string GetAppCanonicalId(Guid appSourceInfoId, Guid inSiteId)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				inSiteId.ToString("D"),
				"appsourceinfo",
				appSourceInfoId.ToString("D")
			});
		}

		// Token: 0x0600DF75 RID: 57205 RVA: 0x00584690 File Offset: 0x00582890
		internal static string GetViewCanonicalId(SPView view)
		{
			string listCanonicalId = SPObjectFactory.GetListCanonicalId(view.ParentList);
			return SPObjectFactory.AppendId(listCanonicalId, new string[]
			{
				"view",
				view.ID.ToString("D")
			});
		}

		// Token: 0x0600DF76 RID: 57206 RVA: 0x005846D8 File Offset: 0x005828D8
		internal static string GetListItemCanonicalId(SPListItem item)
		{
			string listCanonicalId = SPObjectFactory.GetListCanonicalId(item.ParentList);
			if (item.ParentList.HasExternalDataSource)
			{
				return SPObjectFactory.AppendId(listCanonicalId, new string[]
				{
					"item",
					(string)item["BdcIdentity"]
				});
			}
			return SPObjectFactory.AppendId(listCanonicalId, new string[]
			{
				"item",
				item.ID.ToString(CultureInfo.InvariantCulture) + "," + (item.ListItems.QueryInternal.DatesInUtc ? "1" : "0")
			});
		}

		// Token: 0x0600DF77 RID: 57207 RVA: 0x0058477C File Offset: 0x0058297C
		internal static string GetFeatureCanonicalId(SPFeature feature, SPFeatureScope scope, object parent)
		{
			switch (scope)
			{
			case SPFeatureScope.Site:
			{
				SPSite spsite = (SPSite)parent;
				if (!SPObjectFactory.IsValidSite(spsite))
				{
					throw new ArgumentException();
				}
				return SPObjectFactory.CombineId(new string[]
				{
					"site",
					spsite.ID.ToString("D"),
					"feature",
					feature.DefinitionId.ToString("D")
				});
			}
			case SPFeatureScope.Web:
			{
				SPWeb spweb = (SPWeb)parent;
				return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(spweb), new string[]
				{
					"feature",
					feature.DefinitionId.ToString("D")
				});
			}
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x0600DF78 RID: 57208 RVA: 0x00584848 File Offset: 0x00582A48
		internal static string GetEventReceiverCanonicalId(SPEventReceiverDefinition eventReceiver, SPEventHostType hostType, object host)
		{
			string text;
			switch (hostType)
			{
			case SPEventHostType.Site:
				text = SPObjectFactory.AppendId(SPObjectFactory.GetSiteCanonicalId((SPSite)host), new string[]
				{
					"eventreceiver",
					eventReceiver.Id.ToString()
				});
				break;
			case SPEventHostType.Web:
				text = SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId((SPWeb)host), new string[]
				{
					"eventreceiver",
					eventReceiver.Id.ToString()
				});
				break;
			case SPEventHostType.List:
				text = SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId((SPList)host), new string[]
				{
					"eventreceiver",
					eventReceiver.Id.ToString()
				});
				break;
			default:
				throw SPUtility.GetStandardArgumentException("hostType");
			}
			return text;
		}

		// Token: 0x0600DF79 RID: 57209 RVA: 0x00584938 File Offset: 0x00582B38
		internal static string GetFormCanonicalId(SPForm form)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(form.ParentList), new string[]
			{
				"form",
				form.ID.ToString("D")
			});
		}

		// Token: 0x0600DF7A RID: 57210 RVA: 0x0058497C File Offset: 0x00582B7C
		internal static string GetFolderCanonicalId(SPFolder folder)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(folder.ParentWeb), new string[]
			{
				"folder",
				folder.UniqueId.ToString("D")
			});
		}

		// Token: 0x0600DF7B RID: 57211 RVA: 0x005849C0 File Offset: 0x00582BC0
		internal static string GetFieldCanonicalId(SPField field)
		{
			SPFieldCollection fields = field.Fields;
			if (fields.List != null)
			{
				return SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(fields.List), new string[]
				{
					"field",
					field.Id.ToString("D")
				});
			}
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(fields.Web), new string[]
			{
				"field",
				field.Id.ToString("D")
			});
		}

		// Token: 0x0600DF7C RID: 57212 RVA: 0x00584A4C File Offset: 0x00582C4C
		internal static string GetRelatedFieldCanonicalId(SPRelatedField relatedField)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(relatedField.ListId, relatedField.WebId, relatedField.LookupList.ParentWeb.Site.ID), new string[]
			{
				"field",
				relatedField.FieldId.ToString("D")
			});
		}

		// Token: 0x0600DF7D RID: 57213 RVA: 0x00584AAC File Offset: 0x00582CAC
		internal static string GetRelatedFieldDataCanonicalId(SPRelatedFieldExtendedData relatedFieldExtendedData)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(relatedFieldExtendedData.ListId, relatedFieldExtendedData.WebId, relatedFieldExtendedData.SiteId), new string[]
			{
				"field",
				relatedFieldExtendedData.FieldId.ToString("D")
			});
		}

		// Token: 0x0600DF7E RID: 57214 RVA: 0x00584AFC File Offset: 0x00582CFC
		internal static string GetContentTypeCanonicalId(SPContentType contentType)
		{
			if (contentType.List == null)
			{
				return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(contentType.Web), new string[]
				{
					"contenttype",
					contentType.Id.ToString()
				});
			}
			return SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(contentType.List), new string[]
			{
				"contenttype",
				contentType.Id.ToString()
			});
		}

		// Token: 0x0600DF7F RID: 57215 RVA: 0x00584B80 File Offset: 0x00582D80
		internal static string GetFileCanonicalId(SPFile file)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(file.Web), new string[]
			{
				"file",
				SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath)
			});
		}

		// Token: 0x0600DF80 RID: 57216 RVA: 0x00584BBC File Offset: 0x00582DBC
		internal static string GetUserCanonicalId(SPUser user)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				user.SiteId.ToString("D"),
				"u",
				user.ID.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF81 RID: 57217 RVA: 0x00584C14 File Offset: 0x00582E14
		internal static string GetGroupCanonicalId(SPGroup group)
		{
			return SPObjectFactory.CombineId(new string[]
			{
				"site",
				group.ParentWeb.Site.ID.ToString("D"),
				"g",
				group.ID.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF82 RID: 57218 RVA: 0x00584C74 File Offset: 0x00582E74
		internal static string GetRoleDefinitionCanonicalId(SPRoleDefinition role)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(role.ParentWeb), new string[]
			{
				"rd",
				role.Id.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF83 RID: 57219 RVA: 0x00584CB8 File Offset: 0x00582EB8
		internal static string GetRoleAssignmentCanonicalId(SPRoleAssignment role)
		{
			SPSecurableObject parentSecurableObject = role.ParentSecurableObject;
			string text = null;
			if (parentSecurableObject is SPWeb)
			{
				text = SPObjectFactory.GetWebCanonicalId((SPWeb)parentSecurableObject);
			}
			else if (parentSecurableObject is SPList)
			{
				text = SPObjectFactory.GetListCanonicalId((SPList)parentSecurableObject);
			}
			else if (parentSecurableObject is SPListItem)
			{
				text = SPObjectFactory.GetListItemCanonicalId((SPListItem)parentSecurableObject);
			}
			return SPObjectFactory.AppendId(text, new string[]
			{
				"ra",
				role.Member.ID.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF84 RID: 57220 RVA: 0x00584D40 File Offset: 0x00582F40
		internal static string GetUserCustomActionCanonicalId(SPUserCustomAction userCustomAction, SPUserCustomActionScope scope, object parent)
		{
			switch (scope)
			{
			case SPUserCustomActionScope.Site:
			{
				SPSite spsite = (SPSite)parent;
				return SPObjectFactory.CombineId(new string[]
				{
					"site",
					spsite.ID.ToString("D"),
					"usercustomaction",
					userCustomAction.Id.ToString("D")
				});
			}
			case SPUserCustomActionScope.Web:
			{
				SPWeb spweb = (SPWeb)parent;
				return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(spweb), new string[]
				{
					"usercustomaction",
					userCustomAction.Id.ToString("D")
				});
			}
			case SPUserCustomActionScope.List:
			{
				SPList splist = (SPList)parent;
				return SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(splist), new string[]
				{
					"usercustomaction",
					userCustomAction.Id.ToString("D")
				});
			}
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x0600DF85 RID: 57221 RVA: 0x00584E44 File Offset: 0x00583044
		internal static string GetPushNotificationSubscriberCanonicalId(SPPushNotificationSubscriber subscriber)
		{
			string webCanonicalId = SPObjectFactory.GetWebCanonicalId(subscriber.ParentWeb);
			return SPObjectFactory.AppendId(webCanonicalId, new string[]
			{
				"pns",
				subscriber.StoreItemId.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF86 RID: 57222 RVA: 0x00584E8C File Offset: 0x0058308C
		internal static string GetWebPartDefinitionCanonicalId(SPWebPartDefinition webPart)
		{
			SPLimitedWebPartManager limitedWebPartManager = webPart.LimitedWebPartManager;
			string text = ((int)limitedWebPartManager.Scope).ToString(CultureInfo.InvariantCulture) + ',' + webPart.Id.ToString("D");
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(limitedWebPartManager.Web), new string[] { "file", limitedWebPartManager.ServerRelativeUrl, "wpd", text });
		}

		// Token: 0x0600DF87 RID: 57223 RVA: 0x00584F10 File Offset: 0x00583110
		private static void ParseWebPartDefId(string strId, out PersonalizationScope scope, out Guid webPartId)
		{
			int num = strId.IndexOf(',');
			if (num <= 0 || num >= strId.Length - 1)
			{
				throw SPObjectFactory.CreateInvalidObjectIdException(strId, null);
			}
			string text = strId.Substring(0, num);
			string text2 = strId.Substring(num + 1);
			int num2 = int.Parse(text, CultureInfo.InvariantCulture);
			scope = (PersonalizationScope)num2;
			webPartId = new Guid(text2);
		}

		// Token: 0x0600DF88 RID: 57224 RVA: 0x00584F6C File Offset: 0x0058316C
		internal static string GetWorkflowTemplateCanonicalId(SPWorkflowTemplate template)
		{
			SPWeb parentWeb = template.ParentCollection.ParentWeb;
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(parentWeb), new string[]
			{
				"wft",
				template.Id.ToString("D")
			});
		}

		// Token: 0x0600DF89 RID: 57225 RVA: 0x00584FB8 File Offset: 0x005831B8
		internal static string GetWorkflowAssociationCanonicalId(SPWorkflowAssociation workflowAssociation)
		{
			string text = null;
			switch (workflowAssociation.ParentCollection.CollectionType)
			{
			case SPWorkflowAssociationCollectionType.List:
			{
				SPList parentList = workflowAssociation.ParentCollection.ParentList;
				text = SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(parentList), new string[]
				{
					"wfa",
					workflowAssociation.Id.ToString("D")
				});
				break;
			}
			case SPWorkflowAssociationCollectionType.ContentType:
			{
				SPContentType parentContentType = ((SPContentTypeWorkflowAssociationCollection)workflowAssociation.ParentCollection).ParentContentType;
				text = SPObjectFactory.AppendId(SPObjectFactory.GetContentTypeCanonicalId(parentContentType), new string[]
				{
					"wfa",
					workflowAssociation.Id.ToString("D")
				});
				break;
			}
			case SPWorkflowAssociationCollectionType.Web:
			{
				SPWeb parentWeb = workflowAssociation.ParentCollection.ParentWeb;
				text = SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(parentWeb), new string[]
				{
					"wfa",
					workflowAssociation.Id.ToString("D")
				});
				break;
			}
			}
			return text;
		}

		// Token: 0x0600DF8A RID: 57226 RVA: 0x005850C4 File Offset: 0x005832C4
		internal static string GetRecycleBinItemCanonicalId(SPRecycleBinItemCollection collection, SPRecycleBinItem item)
		{
			string text;
			if (collection.Web == null)
			{
				text = SPObjectFactory.CombineId(new string[]
				{
					"site",
					collection.Site.ID.ToString("D"),
					"recyclebinitem",
					item.ID.ToString("D")
				});
			}
			else
			{
				text = SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(collection.Web), new string[]
				{
					"recyclebinitem",
					item.ID.ToString("D")
				});
			}
			return text;
		}

		// Token: 0x0600DF8B RID: 57227 RVA: 0x0058516C File Offset: 0x0058336C
		internal static string GetNavigationNodeCanonicalId(SPNavigationNode node)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(node.Navigation.Web), new string[]
			{
				"navnode",
				node.Id.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF8C RID: 57228 RVA: 0x005851B4 File Offset: 0x005833B4
		internal static string GetFieldLinkCanonicalId(SPFieldLink fieldLink)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetContentTypeCanonicalId(fieldLink.Parent.Parent), new string[]
			{
				"fl",
				fieldLink.Id.ToString("D")
			});
		}

		// Token: 0x0600DF8D RID: 57229 RVA: 0x005851FC File Offset: 0x005833FC
		internal static string GetFileVersionCanonicalId(SPFileVersion fileVersion)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetFileCanonicalId(fileVersion.File), new string[]
			{
				"fi",
				fileVersion.ID.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF8E RID: 57230 RVA: 0x00585240 File Offset: 0x00583440
		internal static string GetListItemVersionCanonicalId(SPListItemVersion listItemVersion)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetListItemCanonicalId(listItemVersion.ListItem), new string[]
			{
				"liv",
				listItemVersion.VersionId.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DF8F RID: 57231 RVA: 0x00585284 File Offset: 0x00583484
		internal static string GetAlertCanonicalId(SPAlert alert)
		{
			string text;
			if (alert.User != null)
			{
				text = SPObjectFactory.GetUserCanonicalId(alert.User);
			}
			else
			{
				text = SPObjectFactory.GetWebCanonicalId(alert.Alerts.Web);
			}
			return SPObjectFactory.AppendId(text, new string[]
			{
				"alert",
				alert.ID.ToString("D")
			});
		}

		// Token: 0x0600DF90 RID: 57232 RVA: 0x005852EC File Offset: 0x005834EC
		internal static string GetCanonicalId(SPAttachment_Client attachment)
		{
			return SPObjectFactory.AppendId(SPObjectFactory.GetListItemCanonicalId(attachment.Item), new string[] { "at", attachment.FileName });
		}

		// Token: 0x0600DF91 RID: 57233 RVA: 0x00585324 File Offset: 0x00583524
		internal static string GetCanonicalId(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal.IdentityProvider.IdentityProviderType == SPAppPrincipalIdentityProviderType.External)
			{
				return SPObjectFactory.CombineId(new string[] { "extappp", appPrincipal.NameIdentifier });
			}
			return SPObjectFactory.CombineId(new string[] { "intapp", appPrincipal.NameIdentifier });
		}

		// Token: 0x0600DF92 RID: 57234 RVA: 0x0058537C File Offset: 0x0058357C
		internal static string GetCanonicalId(SPListTemplate listTemplate)
		{
			if (string.IsNullOrEmpty(listTemplate.Name))
			{
				return null;
			}
			string text = SPHttpUtility.UrlKeyValueEncode(listTemplate.Name);
			if (listTemplate.IsCustomTemplate)
			{
				return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(listTemplate.Web), new string[] { "clisttemp", text });
			}
			return SPObjectFactory.AppendId(SPObjectFactory.GetWebCanonicalId(listTemplate.Web), new string[] { "listtemp", text });
		}

		// Token: 0x0600DF93 RID: 57235 RVA: 0x005853F8 File Offset: 0x005835F8
		internal static string GetCheckedOutFileCanonicalId(SPCheckedOutFile checkedOutFile)
		{
			int listItemId = checkedOutFile.ListItemId;
			return SPObjectFactory.AppendId(SPObjectFactory.GetListCanonicalId(checkedOutFile.DocumentLibrary), new string[]
			{
				"cof",
				listItemId.ToString("D")
			});
		}

		// Token: 0x04008C6C RID: 35948
		internal const string GetCanonicalIdMethodName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId";

		// Token: 0x04008C6D RID: 35949
		internal const string Farm = "farm";

		// Token: 0x04008C6E RID: 35950
		internal const string Site = "site";

		// Token: 0x04008C6F RID: 35951
		internal const string Web = "web";

		// Token: 0x04008C70 RID: 35952
		internal const string List = "list";

		// Token: 0x04008C71 RID: 35953
		internal const string ListItem = "item";

		// Token: 0x04008C72 RID: 35954
		internal const string View = "view";

		// Token: 0x04008C73 RID: 35955
		internal const string File = "file";

		// Token: 0x04008C74 RID: 35956
		internal const string Form = "form";

		// Token: 0x04008C75 RID: 35957
		internal const string Folder = "folder";

		// Token: 0x04008C76 RID: 35958
		internal const string Field = "field";

		// Token: 0x04008C77 RID: 35959
		internal const string Feature = "feature";

		// Token: 0x04008C78 RID: 35960
		internal const string UserCustomAction = "usercustomaction";

		// Token: 0x04008C79 RID: 35961
		internal const string ContentType = "contenttype";

		// Token: 0x04008C7A RID: 35962
		internal const string EventReceiver = "eventreceiver";

		// Token: 0x04008C7B RID: 35963
		internal const string User = "u";

		// Token: 0x04008C7C RID: 35964
		internal const string Group = "g";

		// Token: 0x04008C7D RID: 35965
		internal const string RoleDefinition = "rd";

		// Token: 0x04008C7E RID: 35966
		internal const string RoleAssignment = "ra";

		// Token: 0x04008C7F RID: 35967
		internal const string WebPartDefinition = "wpd";

		// Token: 0x04008C80 RID: 35968
		internal const string WorkflowTemplate = "wft";

		// Token: 0x04008C81 RID: 35969
		internal const string WorkflowAssociation = "wfa";

		// Token: 0x04008C82 RID: 35970
		internal const string RecycleBinItem = "recyclebinitem";

		// Token: 0x04008C83 RID: 35971
		internal const string NavigationNode = "navnode";

		// Token: 0x04008C84 RID: 35972
		internal const string FieldLink = "fl";

		// Token: 0x04008C85 RID: 35973
		internal const string FileVersion = "fi";

		// Token: 0x04008C86 RID: 35974
		internal const string PushNotificationSubscriber = "pns";

		// Token: 0x04008C87 RID: 35975
		internal const string AppInstance = "appinstance";

		// Token: 0x04008C88 RID: 35976
		internal const string TenantAppInstance = "tenantappinstance";

		// Token: 0x04008C89 RID: 35977
		internal const string AppSourceInfo = "appsourceinfo";

		// Token: 0x04008C8A RID: 35978
		internal const string Attachment = "at";

		// Token: 0x04008C8B RID: 35979
		internal const string ExternalAppPrincipal = "extappp";

		// Token: 0x04008C8C RID: 35980
		internal const string InternalAppPrincipal = "intapp";

		// Token: 0x04008C8D RID: 35981
		internal const string Audit = "audit";

		// Token: 0x04008C8E RID: 35982
		internal const string TimeZone = "timezone";

		// Token: 0x04008C8F RID: 35983
		internal const string ListTemplate = "listtemp";

		// Token: 0x04008C90 RID: 35984
		internal const string CustomListTemplate = "clisttemp";

		// Token: 0x04008C91 RID: 35985
		internal const string ListItemVersion = "liv";

		// Token: 0x04008C92 RID: 35986
		internal const string Alert = "alert";

		// Token: 0x04008C93 RID: 35987
		internal const string CheckedOutFile = "cof";

		// Token: 0x04008C94 RID: 35988
		internal const string GuidFormat = "D";

		// Token: 0x04008C95 RID: 35989
		private const char WebPartDefinitionIdSeparator = ',';

		// Token: 0x04008C96 RID: 35990
		private static readonly Guid GetObjectByIdUseResourcePathForFileKillSwitchId = new Guid("D2B2E53E-B65C-41D3-8FAC-CDC22C32F60F");

		// Token: 0x04008C97 RID: 35991
		private Dictionary<Guid, SPWeb> m_webCache = new Dictionary<Guid, SPWeb>();

		// Token: 0x04008C98 RID: 35992
		private Dictionary<string, SPList> m_listCache = new Dictionary<string, SPList>();

		// Token: 0x04008C99 RID: 35993
		private static char[] s_separator = new char[] { ':' };

		// Token: 0x04008C9A RID: 35994
		private static char[] s_listItemSubSeparator = new char[] { ',' };

		// Token: 0x04008C9B RID: 35995
		private static Guid GetObjectByIdSPSiteInvalidate = new Guid("505b7fdc-eb68-4e39-8226-35e4e7c05d9b");
	}
}
