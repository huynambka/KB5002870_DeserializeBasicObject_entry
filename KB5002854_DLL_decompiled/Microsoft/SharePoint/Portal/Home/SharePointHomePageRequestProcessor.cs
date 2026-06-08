using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Directory.SharePoint.Utils;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Home;

internal sealed class SharePointHomePageRequestProcessor
{
	private string currentUserMySiteUrl;

	private bool currentUserMySiteUrlInitialized;

	private bool federatedDirectoryUserInitialized;

	private User federatedDirectoryUser;

	private bool isSettingsFeatureActivated;

	private static readonly Guid DoNotUsePersonalCacheKillSwitch = new Guid("{2063BAE5-0CC9-4ACB-8C60-1C0330410E1F}");

	public Page Page { get; private set; }

	internal User FederatedDirectoryUser
	{
		get
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Expected O, but got Unknown
			if (federatedDirectoryUserInitialized)
			{
				return federatedDirectoryUser;
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-GetFederatedDirectoryUser", TaggingUtilities.ReserveTag(19739489u), TaggingUtilities.ReserveTag(19739490u), TaggingUtilities.ReserveTag(19739491u), (SPLogType)0);
			try
			{
				IEnumerable<User> source = new List<User>();
				DirectorySession val = new DirectorySession((DirectorySessionOptions)0);
				val.ClientType = ClientType.SharePointHome;
				UserRequestSchema val2 = new UserRequestSchema();
				((RequestSchema)val2).Properties.Add(User.BuiltInSchema.Properties.OfficeGraphEnabled);
				((RequestSchema)val2).Properties.Add(User.BuiltInSchema.Properties.SharePointHomeExperienceState);
				((RequestSchema)val2).Resources.Add(User.BuiltInSchema.Resources.MySite);
				using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-FederatedDirectoryUserByPassAAD", TaggingUtilities.ReserveTag(19739520u), TaggingUtilities.ReserveTag(19739521u), TaggingUtilities.ReserveTag(19739522u), (SPLogType)0))
				{
					IList<string> list = new List<string>();
					string loginName = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
					list.Add(loginName);
					try
					{
						UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
						IDictionary<string, Guid?> userDirectoryIds = userProfileManager.GetUserDirectoryIds(list);
						if (userDirectoryIds != null && userDirectoryIds.ContainsKey(loginName))
						{
							Guid? guid = userDirectoryIds[loginName];
							if (guid.HasValue && guid != Guid.Empty)
							{
								source = val.GetUsers((IEnumerable<Guid>)new Guid[1] { guid.Value }, val2);
								sPReliabilityMonitor2.Success();
							}
							else
							{
								ULS.SendTraceTag(19739523u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePageRequestProcessor-GetFederatedDirectoryUser: couldn't get user object Id for user.");
								sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(19739524u), "SharePointHomePageRequestProcessor-GetFederatedDirectoryUser: couldn't get user object Id for user.");
							}
						}
						else
						{
							ULS.SendTraceTag(19739525u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePageRequestProcessor-GetFederatedDirectoryUser: couldn't get user object Id for user.");
							sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(19739526u), "SharePointHomePageRequestProcessor-GetFederatedDirectoryUser: couldn't get user object Id for user.");
						}
					}
					catch (FailedToLookupDirectoryIdsException ex)
					{
						sPReliabilityMonitor2.UnexpectedFailure("SharePointHomePageRequestProcessor-GetFederatedDirectoryUser Exception: {0}" + ex.Message);
						source = GetUserByUPN(val, val2);
					}
				}
				User val3 = source.FirstOrDefault();
				federatedDirectoryUser = val3;
				federatedDirectoryUserInitialized = true;
				sPReliabilityMonitor.Success();
				return federatedDirectoryUser;
			}
			catch (Exception ex2)
			{
				federatedDirectoryUserInitialized = false;
				sPReliabilityMonitor.UnexpectedFailure("SharePointHomePageRequestProcessor-GetFederatedDirectoryUser Exception: {0}" + ex2.Message);
				return null;
			}
		}
	}

	public SharePointHomePageRequestProcessor(Page page)
	{
		Page = page;
	}

	internal SharePointHomePageRequestProcessor()
	{
	}

	public void ProcessPageRequest(HtmlTextWriter writer)
	{
		ProcessPageRequestInternal(writer);
	}

	public void ProcessServiceRequest(HtmlTextWriter writer)
	{
		if (SharePointHomePageUtilities.IsDeferServiceContextFlightEnabled)
		{
			ProcessServiceRequestInternal(writer);
		}
	}

	private static void AsyncGroupsSearchWarmup()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		try
		{
			Guid originalCorrelationId = ULS.CorrelationGet();
			DirectorySession session = new DirectorySession(ClientType.SearchQueryAugmentationWarmup);
			string principalName = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
			SPThreadPool.QueueUserWorkItemWithCurrentContext((WaitCallback)delegate
			{
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Expected O, but got Unknown
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharepointHomeGroupWarmup", TaggingUtilities.ReserveTag(19739418u), TaggingUtilities.ReserveTag(19739419u), TaggingUtilities.ReserveTag(19739420u), (SPLogType)0);
				try
				{
					UserRequestSchema val = new UserRequestSchema();
					ICollection<LinkRequestSchema> links = ((RequestSchema)val).Links;
					LinkRequestSchema val2 = new LinkRequestSchema();
					val2.Name = "Membership";
					val2.DirectoryObjectSubType = 1;
					links.Add(val2);
					KeyValuePair<string, object>[] array = new KeyValuePair<string, object>[1]
					{
						new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, principalName)
					};
					session.GetUsers((IEnumerable<KeyValuePair<string, object>>)array, (MatchOption)0, val);
					sPReliabilityMonitor.Success();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(19739421u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Unexpected, "SharepointHome group warmup exception {0}", ex2.ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739422u), ex2);
				}
			}, (object)null, SPContext.Current.Site.UserToken);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19739423u, ULSCat.msoulscat_SPS_ProjectDiscovery, ULSTraceLevel.Unexpected, "SPHome group warm up exception {0}", ex.ToString());
		}
	}

	internal static bool ActivateSharePointHomeSettingsFeature()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool isSharePointHomeSettingsFeatureActive = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-ActivatedSharePointHomeSettings", TaggingUtilities.ReserveTag(19739424u), TaggingUtilities.ReserveTag(19739425u), TaggingUtilities.ReserveTag(19739426u), (SPLogType)0))
		{
			try
			{
				SPSiteSubscription siteSubscription = SPContext.Current.Site.SiteSubscription;
				string text = ((!ServerApplication.IsSPO) ? SharePointHomePageContextBuilder.MySiteHostUrl.TrimEnd('/').ToLower(CultureInfo.InvariantCulture) : CommonPointPublishingUtils.GetTenantPortalUrlFromSiteSubscription(siteSubscription).TrimEnd('/').ToLower(CultureInfo.InvariantCulture));
				SPSite site = SPContext.Current.Site;
				string text2 = site.Url.TrimEnd('/').ToLower(CultureInfo.InvariantCulture);
				ULS.SendTraceTag(19739427u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeSettings: tenantPortal Url is {0}.", text);
				ULS.SendTraceTag(19739456u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeSettings: current site url is {0}.", text2);
				if (!(text2 == text))
				{
					ULS.SendTraceTag(19739460u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeSettings: not run on root site.");
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19739461u), "SharePointHomePageRequestProcessor-ActivatedSharePointHomeSettings: Not run on root site");
					throw new FileNotFoundException("SharePointHome can only be accessed through the portal URL");
				}
				ULS.SendTraceTag(19739457u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeSettings: enter root site.");
				isSharePointHomeSettingsFeatureActive = site.Features[SharePointHomePageConstants.SharePointHomeSettingsFeatureId] != null;
				if (!isSharePointHomeSettingsFeatureActive)
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_000f: Unknown result type (might be due to invalid IL or missing references)
							//IL_0015: Expected O, but got Unknown
							SPSite val2 = new SPSite(SPContext.Current.Site.ID);
							try
							{
								ULS.SendTraceTag(19739458u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeSettings: start to enable the feature.");
								val2.RootWeb.AllowUnsafeUpdates = true;
								val2.AllowUnsafeUpdates = true;
								val2.Features.Add(SharePointHomePageConstants.SharePointHomeSettingsFeatureId);
								isSharePointHomeSettingsFeatureActive = true;
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				else
				{
					ULS.SendTraceTag(19739459u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeSettings: feature is already enable.");
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				if (ex is FileNotFoundException)
				{
					throw;
				}
				ULS.SendExceptionTag(19739462u, ULSCat.msoulscat_SPS_BusinessData, ex, "An exception occurred in ActivatedSharePointHomeSettings");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739463u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageRequestProcessor-ActivatedSharePointHomeSettings Exception: {0}", new object[1] { ex.Message }));
			}
		}
		return isSharePointHomeSettingsFeatureActive;
	}

	internal static bool ActivateSharePointHomeCacheFeature(SPSite mySite)
	{
		bool flag = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-ActivatedSharePointHomeCache", TaggingUtilities.ReserveTag(19739464u), TaggingUtilities.ReserveTag(19739465u), TaggingUtilities.ReserveTag(19739466u), (SPLogType)0))
		{
			try
			{
				ULS.SendTraceTag(19739467u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeCache: start.");
				flag = mySite.Features[SharePointHomePageConstants.SharePointHomeCacheFeatureId] != null;
				if (!flag)
				{
					ULS.SendTraceTag(19739468u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeCache: start to enable the feature.");
					mySite.RootWeb.AllowUnsafeUpdates = true;
					mySite.AllowUnsafeUpdates = true;
					mySite.Features.Add(SharePointHomePageConstants.SharePointHomeCacheFeatureId);
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(19739469u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ActivatedSharePointHomeCache: feature is already enable.");
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19739470u, ULSCat.msoulscat_SPS_BusinessData, ex, "An exception occurred in ActivatedSharePointHomeCache");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739471u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageRequestProcessor-ActivatedSharePointHomeCache Exception: {0}", new object[1] { ex.Message }));
			}
		}
		return flag;
	}

	private static string BuildScriptBlock(string jsCode)
	{
		return string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">\n{0}\n</script>\n", new object[1] { jsCode });
	}

	private static string BuildSerializedServiceContext(SharePointHomePageContextBuilder pageContextBuilder)
	{
		if (!SharePointHomePageUtilities.IsMicroserviceContextFlightEnabled)
		{
			return null;
		}
		ULS.SendTraceTag(34091584u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomePageRequestProcessor.BuildServiceContext: Populate microservice context");
		string slotOverride = null;
		if (SharePointHomePageUtilities.IsFlightEnabled(ExpFeatureId.SharePointHomeAllowExternalAPI))
		{
			slotOverride = SPRequestParameterUtility.TryGetValue<string>(HttpContext.Current.Request, "slot");
		}
		return SharePointHomeServiceContextBuilder.GetSerializedServiceContext(pageContextBuilder, slotOverride);
	}

	private static void EmitContextInformation(SharePointHomePageContext pageContext, Dictionary<string, SharePointHomeDataCacheEntry> cacheContext, string serviceContext, HtmlTextWriter writer, SPReliabilityMonitor monitor)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			if (pageContext != null)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "var _spHomePageContext = {0};", new object[1] { javaScriptSerializer.Serialize(pageContext) }));
			}
			if (cacheContext != null)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "var _spHomePageDataCache = {0};", new object[1] { javaScriptSerializer.Serialize(cacheContext) }));
			}
			if (!string.IsNullOrEmpty(serviceContext))
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "var _spHomeServiceContext = {0};", new object[1] { serviceContext }));
			}
			string value = BuildScriptBlock(stringBuilder.ToString());
			writer.Write(value);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(37042307u), ULSCat.msoulscat_SPS_BusinessData, ex, "An exception occurred in SharePointHomePageRequestProcessor.EmitContextInformation");
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845794u), "An exception occurred in SharePointHomePageRequestProcessor.EmitContextInformation");
		}
	}

	private void ProcessPageRequestInternal(HtmlTextWriter writer)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-ProcessPageRequestInternal", TaggingUtilities.ReserveTag(19739472u), TaggingUtilities.ReserveTag(19739473u), TaggingUtilities.ReserveTag(19739474u), (SPLogType)0);
		SharePointHomePageContext sharePointHomePageContext = null;
		Dictionary<string, SharePointHomeDataCacheEntry> cacheContext = null;
		string serviceContext = null;
		try
		{
			ULS.SendTraceTag(19739475u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomePageRequestProcessor.ProcessPageRequestInternal: Warmup groups search");
			AsyncGroupsSearchWarmup();
			isSettingsFeatureActivated = ActivateSharePointHomeSettingsFeature();
			SharePointHomePageContextBuilder sharePointHomePageContextBuilder = new SharePointHomePageContextBuilder(FederatedDirectoryUser, isSettingsFeatureActivated);
			sharePointHomePageContext = sharePointHomePageContextBuilder.Build();
			if (SharePointHomePageUtilities.IsPersonalCacheFlightEnabled && !SPKillSwitch.IsActivated(DoNotUsePersonalCacheKillSwitch, "3/6/2017", "Do not use PersonalCache"))
			{
				cacheContext = SharePointHomePageDataCacheBuilder.BuildFromPersonalCache();
			}
			else
			{
				string mySiteUrlForCurrentUser = GetMySiteUrlForCurrentUser();
				if (string.IsNullOrWhiteSpace(mySiteUrlForCurrentUser))
				{
					ULS.SendTraceTag(19739477u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failed to retrieve my site Url.");
				}
				else
				{
					SPSite val = new SPSite(mySiteUrlForCurrentUser);
					try
					{
						bool flag = false;
						ULS.SendTraceTag(19739478u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SharePointHomePageRequestProcessor.ProcessPageRequestInternal: SharePointHomeCacheFeature flight is turned on.");
						if (ActivateSharePointHomeCacheFeature(val))
						{
							cacheContext = SharePointHomePageDataCacheBuilder.Build(val, mySiteUrlForCurrentUser);
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
			if (!SharePointHomePageUtilities.IsDeferServiceContextFlightEnabled)
			{
				serviceContext = BuildSerializedServiceContext(sharePointHomePageContextBuilder);
			}
			sPReliabilityMonitor.Success();
		}
		catch (UriFormatException ex)
		{
			ULS.SendExceptionTag(20485198u, ULSCat.msoulscat_SPS_BusinessData, ex, "An exception occurred in ProcessPageRequestInternal");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20485199u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageRequestProcessor-ProcessPageRequestInternal Exception: {0}", new object[1] { ex.Message }));
			sharePointHomePageContext.mySiteUrl = null;
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendExceptionTag(19739479u, ULSCat.msoulscat_SPS_BusinessData, ex2, "An exception occurred in ProcessPageRequestInternal");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19739480u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageRequestProcessor-ProcessPageRequestInternal Exception: {0}", new object[1] { ex2.Message }));
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(19739481u, ULSCat.msoulscat_SPS_BusinessData, ex3, "An exception occurred in ProcessPageRequestInternal");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739482u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageRequestProcessor-ProcessPageRequestInternal Exception: {0}", new object[1] { ex3.Message }));
		}
		EmitContextInformation(sharePointHomePageContext, cacheContext, serviceContext, writer, sPReliabilityMonitor);
	}

	private void ProcessServiceRequestInternal(HtmlTextWriter writer)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-ProcessServiceRequestInternal", TaggingUtilities.ReserveTag(34091586u), TaggingUtilities.ReserveTag(34091587u), TaggingUtilities.ReserveTag(34091588u), (SPLogType)0);
		string serviceContext = null;
		try
		{
			SharePointHomePageContextBuilder pageContextBuilder = new SharePointHomePageContextBuilder(FederatedDirectoryUser, isSettingsFeatureActivated);
			serviceContext = BuildSerializedServiceContext(pageContextBuilder);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(34091589u, ULSCat.msoulscat_SPS_BusinessData, ex, "An exception occurred in ProcessServiceRequestInternal");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(34091590u), string.Format(CultureInfo.InvariantCulture, "Exception: {0}", new object[1] { ex.Message }));
		}
		EmitContextInformation(null, null, serviceContext, writer, sPReliabilityMonitor);
	}

	private IEnumerable<User> GetUserByUPN(DirectorySession session, UserRequestSchema userRequestSchema)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-GetUserByUPN", TaggingUtilities.ReserveTag(19739527u), TaggingUtilities.ReserveTag(19739528u), TaggingUtilities.ReserveTag(19739529u), (SPLogType)0);
		try
		{
			ULS.SendTraceTag(19739530u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePageRequestProcessor-GetUserByUPN: Get User By UPN.");
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName));
			IEnumerable<User> users = session.GetUsers((IEnumerable<KeyValuePair<string, object>>)list, (MatchOption)0, userRequestSchema);
			sPReliabilityMonitor.Success();
			return users;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739531u), ex.Message);
			throw;
		}
	}

	internal string GetMySiteUrlForCurrentUser()
	{
		//IL_013e: Expected O, but got Unknown
		if (ServerApplication.IsSPO)
		{
			if (currentUserMySiteUrlInitialized && currentUserMySiteUrl != null)
			{
				return currentUserMySiteUrl;
			}
			string text = null;
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharePointHomePageRequestProcessor-GetMySiteUrlForCurrentUser", TaggingUtilities.ReserveTag(19739532u), TaggingUtilities.ReserveTag(19739533u), TaggingUtilities.ReserveTag(19739534u), (SPLogType)0))
			{
				try
				{
					ULS.SendTraceTag(19739535u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePage: enter GetMySiteUrlForCurrentUser.");
					if (FederatedDirectoryUser != null)
					{
						ULS.SendTraceTag(19739536u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePage: get fdir user.");
						IResource resource = ((DirectoryObject)FederatedDirectoryUser).GetResource(User.BuiltInSchema.Resources.MySite);
						if (resource != null)
						{
							if (((IDirectoryObjectAttribute)resource).IsInitialized)
							{
								ULS.SendTraceTag(19739537u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePage: mysite is initialized.");
								text = ((IDirectoryObjectAttribute)resource).Value as string;
								ULS.SendTraceTag(19739538u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePage: mySite Url is {0}.", text);
							}
							else
							{
								ULS.SendTraceTag(19739539u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "SharePointHomePage: mysite isn't initialized.");
								UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
								MySitePersonalSiteUpgradeOnNavigationWebPart.EnqueueAndUseODBThreadPoolPreprocessingIfEnabled(userProfile);
							}
						}
						sPReliabilityMonitor.Success();
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739540u), "SharePointHomePageRequestProcessor-GetMySiteUrlForCurrentUser: FBIUser is not provisioned");
					}
				}
				catch (FederatedDirectoryNotConfiguredException ex)
				{
					FederatedDirectoryNotConfiguredException ex2 = ex;
					ULS.SendExceptionTag(19739541u, ULSCat.msoulscat_SPS_BusinessData, (Exception)(object)ex2, "Federated Directory Not Configured");
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19739542u), string.Format(CultureInfo.InvariantCulture, "SharePointHomePageRequestProcessor-GetMySiteUrlForCurrentUser Exception: {0}", new object[1] { ((Exception)(object)ex2).Message }));
				}
			}
			currentUserMySiteUrl = text;
			currentUserMySiteUrlInitialized = true;
		}
		else
		{
			try
			{
				UserProfile userProfile2 = ProfileLoader.GetProfileLoader().GetUserProfile();
				PersonalSiteInstantiationState personalSiteInstantiationState = userProfile2.PersonalSiteInstantiationState;
				if (personalSiteInstantiationState != PersonalSiteInstantiationState.Uninitialized || personalSiteInstantiationState != PersonalSiteInstantiationState.Created)
				{
					MySitePersonalSiteUpgradeOnNavigationWebPart.EnqueueAndUseODBThreadPoolPreprocessingIfEnabled(userProfile2);
				}
				currentUserMySiteUrl = userProfile2.UrlToCreatePersonalSite;
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(33859396u, ULSCat.msoulscat_SPS_BusinessData, ex3, "Unable to retrieve User Mysite Url.");
			}
		}
		return currentUserMySiteUrl;
	}
}
