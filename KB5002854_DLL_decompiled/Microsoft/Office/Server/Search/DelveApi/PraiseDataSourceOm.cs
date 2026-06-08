using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Email;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Praise;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi;

internal sealed class PraiseDataSourceOm : IPraiseDataSource, IDisposable
{
	[DataContract]
	private sealed class PraiseEmailContent : ContentBase
	{
		private Dictionary<string, string> commonStrings;

		[DataMember]
		internal PraiseItem Item { get; set; }

		[DataMember]
		internal string RecipientProfileUrl { get; set; }

		[DataMember]
		internal string SenderProfileUrl { get; set; }

		[DataMember]
		internal string RecipientDisplayName { get; set; }

		[DataMember]
		internal string SenderDisplayName { get; set; }

		[DataMember]
		internal override Dictionary<string, string> CommonStrings => commonStrings ?? (commonStrings = new Dictionary<string, string>(4));
	}

	private sealed class PraiseEmailNotificationXslt : EmailXsltBase
	{
		private const string XsltFilename = "PraiseEmailNotification.xslt";

		private const string UlsPrefix = "PraiseEmailNotificationXslt";

		internal static readonly PraiseEmailNotificationXslt Current = new PraiseEmailNotificationXslt();

		private PraiseEmailNotificationXslt()
			: base("PraiseEmailNotification.xslt", "PraiseEmailNotificationXslt")
		{
		}
	}

	private sealed class PraiseEmailNotification
	{
		private static readonly DataContractSerializer PraiseEmailContentXmlSerializer = new DataContractSerializer(typeof(PraiseEmailContent));

		private readonly SPContext spContext;

		internal readonly SPUser From;

		internal readonly SPUser To;

		internal readonly PraiseItem PraiseItem;

		internal string Subject
		{
			get
			{
				string strId = (PraiseItem.BadgeId.HasValue ? ("L_Praise_Badge_" + PraiseItem.BadgeId.Value.ToString(CultureInfo.InvariantCulture) + "_Title_Text") : "PraiseEmailDefaultSubject");
				return StringResourceManager.GetStringByStringId(strId);
			}
		}

		internal static string Footer => StringResourceManager.GetStringByStringId("PraiseEmailFooter");

		internal static string Header => StringResourceManager.GetStringByStringId("PraiseEmailHeader");

		private string BadgeFileName
		{
			get
			{
				if (!PraiseItem.BadgeId.HasValue)
				{
					return null;
				}
				string path = "PraiseBadge" + PraiseItem.BadgeId.Value.ToString(CultureInfo.InvariantCulture) + ".png";
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\images", spContext.Site.CompatibilityLevel);
				return Path.Combine(versionedGenericSetupPath, path);
			}
		}

		private string DelvePageUrl
		{
			get
			{
				string text = SPUrlUtility.CombineUrl(spContext.Web.Url, SPUtility.GetLayoutsFolder(spContext.Site));
				return SPUrlUtility.CombineUrl(text, "me.aspx");
			}
		}

		private static void AddBadgeAttachment(Stream content, MailMessage mailMessage)
		{
			if (content != null)
			{
				Attachment item = new Attachment(content, "badge", "image/png");
				mailMessage.Attachments.Add(item);
			}
		}

		private static Stream LoadBadgeIcon(string fileName)
		{
			Stream result = null;
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Request-Praise-LoadBadgeIcon", TaggingUtilities.ReserveTag(8209231u), TaggingUtilities.ReserveTag(8209232u), TaggingUtilities.ReserveTag(8209233u), (SPLogType)0))
			{
				try
				{
					result = File.OpenRead(fileName);
					sPReliabilityMonitor.Success();
				}
				catch (IOException ex)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8209234u), ex);
				}
			}
			return result;
		}

		private static void Send(MailMessage mailMessage, Guid siteId, SPUserToken userToken, SPUserInfo userInfo, SPReliabilityMonitor monitor)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(siteId);
			try
			{
				using SPSmtpClient smtpClient = new SPSmtpClient(val);
				if (!SPMailMessageHelper.TrySendMailMessage(smtpClient, mailMessage, userToken, userInfo, useEwsIfFromCurrentUser: true))
				{
					monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8209235u), "Failed to send Praise e-mail notification.");
					return;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			monitor.Success();
		}

		private static void Send(MailMessage mailMessage, Guid siteId, SPUserToken userToken, SPUserInfo userInfo, string badgeFile)
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Request-Praise-SendEmailNotification-Send", TaggingUtilities.ReserveTag(8209236u), TaggingUtilities.ReserveTag(8209237u), TaggingUtilities.ReserveTag(8209238u), (SPLogType)0);
			Stream stream = null;
			try
			{
				if (badgeFile != null)
				{
					stream = LoadBadgeIcon(badgeFile);
					AddBadgeAttachment(stream, mailMessage);
				}
				Send(mailMessage, siteId, userToken, userInfo, sPReliabilityMonitor);
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8209239u), ex);
			}
			finally
			{
				stream?.Dispose();
			}
		}

		internal PraiseEmailNotification(SPContext spContext, SPUser from, SPUser to, PraiseItem praiseItem)
		{
			this.spContext = spContext;
			From = from;
			To = to;
			PraiseItem = praiseItem;
		}

		private string CreateBody()
		{
			PraiseEmailContent praiseEmailContent = new PraiseEmailContent();
			praiseEmailContent.Item = PraiseItem;
			praiseEmailContent.RecipientProfileUrl = $"{DelvePageUrl}?p={To.Email}&v=profile";
			praiseEmailContent.SenderProfileUrl = $"{DelvePageUrl}?p={From.Email}&v=profile";
			praiseEmailContent.RecipientDisplayName = ((SPPrincipal)To).Name;
			praiseEmailContent.SenderDisplayName = ((SPPrincipal)From).Name;
			praiseEmailContent.CommonStrings.Add("Subject", Subject);
			praiseEmailContent.CommonStrings.Add("Footer", Footer);
			praiseEmailContent.CommonStrings.Add("Header", Header);
			PraiseEmailContent graph = praiseEmailContent;
			using MemoryStream memoryStream = new MemoryStream(1024);
			PraiseEmailContentXmlSerializer.WriteObject(memoryStream, graph);
			memoryStream.Position = 0L;
			return PraiseEmailNotificationXslt.Current.GetHtml(memoryStream);
		}

		private static bool TryGetManagerMailAddress(SPUser user, out MailAddress mailAddress)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("Praise:TryGetManagerMailAddress", 15000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
			});
			try
			{
				UserProfileManager userProfileManager = new UserProfileManager(ServerContext.Current);
				UserProfile userProfile = userProfileManager.GetUserProfile(((SPPrincipal)user).LoginName);
				UserProfile manager = userProfile.GetManager();
				if (manager == null)
				{
					mailAddress = null;
					return false;
				}
				string input = manager["WorkEmail"].Value as string;
				return SPMailMessageHelper.TryCreateMailAddress(input, out mailAddress);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private MailMessage CreateMailMessage(MailAddress from, MailAddress to)
		{
			string body = CreateBody();
			MailMessage mailMessage = new MailMessage(from, to);
			mailMessage.Subject = Subject;
			mailMessage.Body = body;
			mailMessage.IsBodyHtml = true;
			MailMessage mailMessage2 = mailMessage;
			mailMessage2.CC.Add(from);
			if (TryGetManagerMailAddress(To, out var mailAddress))
			{
				mailMessage2.CC.Add(mailAddress);
			}
			if (TryGetManagerMailAddress(From, out var mailAddress2) && (mailAddress == null || !mailAddress.Equals(mailAddress2)))
			{
				mailMessage2.CC.Add(mailAddress2);
			}
			return mailMessage2;
		}

		internal void SendAsync()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			if (!SPMailMessageHelper.TryCreateMailAddress(From.Email, out var result) || !SPMailMessageHelper.TryCreateMailAddress(To.Email, out var result2))
			{
				ULS.SendTraceTag(8209240u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Monitorable, "Skipping praise e-mail notification because the sender or recipient e-mail address is invalid.");
				return;
			}
			MailMessage mailMessage = CreateMailMessage(result, result2);
			Guid siteId = spContext.Site.ID;
			SPUserToken userToken = From.UserToken;
			SPUserInfo userInfo = new SPUserInfo
			{
				LoginName = ((SPPrincipal)From).LoginName,
				Name = ((SPPrincipal)From).Name,
				Email = From.Email
			};
			Task.Factory.StartNew(delegate
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				Send(mailMessage, siteId, userToken, userInfo, BadgeFileName);
			});
		}
	}

	private const string ListName = "Praise";

	private const string ListDesc = "All praise";

	private const string FromFieldName = "From";

	private const string ToFieldName = "To";

	private const string BadgeIdFieldName = "BadgeId";

	private const string VisibleFieldName = "Visible";

	private const string PostedDateFieldName = "PostedDate";

	private const string MessageFieldName = "Message";

	private const string LikesFieldName = "Likes";

	private const string PraiseForTenantName = "PraiseForTenant";

	private SPTenantStore tenantStore;

	private readonly SPContext spContext;

	private SPList list;

	private SPWeb funWeb;

	private readonly Dictionary<string, string> userNameLookup = new Dictionary<string, string>(8);

	private SPList List => list ?? (list = GetList());

	private SPWeb FunWeb => funWeb ?? (funWeb = tenantStore.FundamentalWeb);

	private SPUser CurrentUser => spContext.Web.CurrentUser;

	private static SPField AddListField(SPFieldCollection fields, string name, SPFieldType type, string defaultValue, bool required, bool indexed)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SPField val = fields.CreateNewField(((object)type).ToString(), name);
		if (defaultValue != null)
		{
			val.DefaultValue = defaultValue;
		}
		val.Required = required;
		val.Indexed = indexed;
		return val;
	}

	private static void AddListFields(SPList list)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		SPFieldCollection fields = list.Fields;
		fields.Add(AddListField(fields, "From", (SPFieldType)20, null, required: true, indexed: true));
		fields.Add(AddListField(fields, "To", (SPFieldType)20, null, required: true, indexed: true));
		fields.Add(AddListField(fields, "BadgeId", (SPFieldType)9, null, required: false, indexed: false));
		fields.Add(AddListField(fields, "Visible", (SPFieldType)8, "true", required: false, indexed: false));
		fields.Add(AddListField(fields, "PostedDate", (SPFieldType)4, "[Today]", required: true, indexed: true));
		SPFieldMultiLineText val = (SPFieldMultiLineText)AddListField(fields, "Message", (SPFieldType)3, string.Empty, required: true, indexed: false);
		val.RichText = false;
		fields.Add((SPField)(object)val);
		SPFieldLookup val2 = (SPFieldLookup)AddListField(fields, "Likes", (SPFieldType)20, null, required: false, indexed: false);
		val2.AllowMultipleValues = true;
		fields.Add((SPField)(object)val2);
	}

	private static SPListItemCollection GetPraiseListItemsByQuery(SPList list, SPQuery query)
	{
		SPListItemCollection result = null;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(list, query, delegate(SPListItemCollection items)
		{
			result = items;
		}, delegate(SPListItemCollection items, Exception e)
		{
			ULS.SendExceptionTag(7907268u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, e, "GetPraiseListItemsByQuery lookup query failed.");
			return true;
		});
		return result;
	}

	private IList<PraiseItem> GetPraiseByQuery(SPList list, SPQuery query)
	{
		List<PraiseItem> result = new List<PraiseItem>();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(list, query, delegate(SPListItem item)
		{
			if (item != null)
			{
				try
				{
					PraiseItem item2 = ParsePraiseItem(item);
					result.Add(item2);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(16848967u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ex, "GetPraiseByQuery parsing failed.");
				}
			}
		}, delegate(SPListItem item, Exception e)
		{
			ULS.SendExceptionTag(16848968u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, e, "GetPraiseByQuery lookup query failed.");
			return true;
		});
		return result;
	}

	private static void AppendQueryIndex(PraiseDirection direction, SPUser user, StringBuilder queryBuilder)
	{
		if (direction < (PraiseDirection.Given | PraiseDirection.Received))
		{
			queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Eq><FieldRef Name='{0}' LookupId='TRUE'/><Value Type='Integer'>{1}</Value></Eq>", new object[2]
			{
				(direction == PraiseDirection.Received) ? "To" : "From",
				((SPMember)user).ID
			});
			return;
		}
		queryBuilder.Append("<Or>");
		queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Eq><FieldRef Name='{0}' LookupId='TRUE'/><Value Type='Integer'>{1}</Value></Eq>", new object[2]
		{
			"From",
			((SPMember)user).ID
		});
		queryBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Eq><FieldRef Name='{0}' LookupId='TRUE'/><Value Type='Integer'>{1}</Value></Eq>", new object[2]
		{
			"To",
			((SPMember)user).ID
		});
		queryBuilder.Append("</Or>");
	}

	private static void AppendDateFilter(DateTime date, string op, StringBuilder queryBuilder)
	{
		queryBuilder.Append('<').Append(op).Append('>');
		queryBuilder.Append("<FieldRef Name='PostedDate'/><Value IncludeTimeValue='TRUE' Type='DateTime'>");
		queryBuilder.Append(SPUtility.CreateISO8601DateTimeFromSystemDateTime(date));
		queryBuilder.Append("</Value></").Append(op).Append('>');
	}

	private static void AppendQueryDateRange(DateTime? startDate, DateTime? endDate, StringBuilder queryBuilder)
	{
		bool flag = startDate.HasValue && endDate.HasValue;
		if (flag)
		{
			queryBuilder.Append("<And>");
		}
		if (startDate.HasValue)
		{
			AppendDateFilter(startDate.Value, "Geq", queryBuilder);
		}
		if (endDate.HasValue)
		{
			AppendDateFilter(endDate.Value, "Leq", queryBuilder);
		}
		if (flag)
		{
			queryBuilder.Append("</And>");
		}
	}

	private static SPQuery CreateQuery(SPUser user, PraiseDirection direction, DateTime? startDate, DateTime? endDate)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder("<Where>", 384);
		bool flag = startDate.HasValue || endDate.HasValue;
		if (flag)
		{
			stringBuilder.Append("<And>");
		}
		AppendQueryIndex(direction, user, stringBuilder);
		if (flag)
		{
			AppendQueryDateRange(startDate, endDate, stringBuilder);
			stringBuilder.Append("</And>");
		}
		stringBuilder.Append("</Where>").Append(ContentIterator.ItemEnumerationOrderByNVPField);
		SPQuery val = new SPQuery();
		val.Query = stringBuilder.ToString();
		return val;
	}

	private static string GetUserName(SPUser user)
	{
		return UserProfile.GetUserName(((SPPrincipal)user).LoginName);
	}

	private static bool IsUserOptedOutOfEmail(SPUser user)
	{
		return false;
	}

	public PraiseDataSourceOm(SPContext spContext)
	{
		if (spContext == null)
		{
			throw new ArgumentNullException("spContext");
		}
		if (spContext.Web == null)
		{
			throw new ArgumentException("spContext.Web cannot be null.", "spContext");
		}
		this.spContext = spContext;
		if (spContext.SiteSubscription != null)
		{
			tenantStore = SPTenantStore.LoadFromSiteSubscriptionId(spContext.SiteSubscription.Id.Id, false);
		}
		else
		{
			tenantStore = null;
		}
	}

	private SPList GetList()
	{
		return tenantStore.TryGetList("Praise");
	}

	private SPList TryEnsureList()
	{
		try
		{
			tenantStore.RefreshTenantStore();
			SPList val = GetList();
			if (val == null)
			{
				val = tenantStore.AddGenericList("Praise", "All praise");
				AddListFields(val);
				val.Update();
			}
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7907269u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ex, "Failed to find and create the Praise list.");
		}
		return null;
	}

	private SPList EnsureListWithRetries()
	{
		SPList val = null;
		for (int i = 0; i < 3; i++)
		{
			val = TryEnsureList();
			if (val != null)
			{
				return val;
			}
			int num = 200 * (i + 1);
			ULS.SendTraceTag(7907270u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "Failed to get Praise list on retry: {0}. Retrying in {1} ms...", i, num);
			Thread.Sleep(num);
		}
		return val;
	}

	private SPList EnsureList()
	{
		SPList val = GetList() ?? EnsureListWithRetries();
		if (val != null)
		{
			return val;
		}
		throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.PraiseFailed, "Unable to retrieve Praise data.");
	}

	private string GetLoginName(string userName)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Request-Praise-GetLoginName", TaggingUtilities.ReserveTag(7907271u), TaggingUtilities.ReserveTag(7907272u), TaggingUtilities.ReserveTag(7907273u), (SPLogType)0);
		try
		{
			SPPrincipalInfo principal = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				SecurityUtilities.RunWithAllowUnsafeUpdates(FunWeb, delegate
				{
					principal = SPUtility.ResolvePrincipal(FunWeb, userName, (SPPrincipalType)1, (SPPrincipalSource)4, (SPUserCollection)null, false);
				});
			});
			if (principal != null)
			{
				sPReliabilityMonitor.Success();
				return principal.LoginName;
			}
			MiddleTierNotFoundException ex = new MiddleTierNotFoundException(DelveApiErrorCode.PraiseUserNotFound, "Failed to resolve principal.");
			sPReliabilityMonitor.DelveApiFailure(ex, TaggingUtilities.ReserveTag(7907274u), TaggingUtilities.ReserveTag(7907275u));
			throw ex;
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(9192334u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "Exception loading user profile for Praise: {0}.", ex2);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192335u), ex2);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.PraiseFailed, ex2.Message);
		}
		catch (UserNotFoundException ex3)
		{
			ULS.SendTraceTag(9192336u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "Exception in loading user profile for Praise: {0}", ex3);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9192337u), ex3);
			throw new MiddleTierNotFoundException(DelveApiErrorCode.PraiseUserNotFound, ex3.Message);
		}
		catch (MiddleTierNotFoundException ex4)
		{
			ULS.SendTraceTag(16868571u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "Exception in loading user profile for Praise: {0}", ex4);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868572u), ex4);
			throw ex4;
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(9192338u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "Exception loading user profile for Praise: {0}.", ex5);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9192339u), ex5);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.PraiseFailed, ex5.Message);
		}
	}

	private SPUser EnsureUser(string loginName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPUser user = null;
		SPWeb web = FunWeb;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID, web.Site.Zone);
			try
			{
				SPWeb elevatedWeb = val.OpenWeb(web.ID);
				try
				{
					SecurityUtilities.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
					{
						//IL_0024: Expected O, but got Unknown
						try
						{
							user = elevatedWeb.EnsureUser(loginName);
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							throw new MiddleTierNotFoundException(DelveApiErrorCode.PraiseUserNotFound, ((Exception)(object)ex2).Message);
						}
					});
				}
				finally
				{
					if (elevatedWeb != null)
					{
						((IDisposable)elevatedWeb).Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return user;
	}

	private string ParseUserName(string fieldValue)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!userNameLookup.TryGetValue(fieldValue, out var value))
		{
			value = GetUserName(new SPFieldUserValue(FunWeb, fieldValue).User);
			userNameLookup[fieldValue] = value;
		}
		return value;
	}

	private IList<string> ParseLikes(SPFieldUserValueCollection users)
	{
		if (users == null)
		{
			return new string[0];
		}
		List<string> likes = new List<string>(((List<SPFieldUserValue>)(object)users).Count);
		((List<SPFieldUserValue>)(object)users).ForEach((Action<SPFieldUserValue>)delegate(SPFieldUserValue u)
		{
			likes.Add(GetUserName(u.User));
		});
		return likes;
	}

	private PraiseItem ParsePraiseItem(SPListItem item)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		string senderAccountName = ParseUserName(((SPItem)item)["From"].ToString());
		string[] recipientsAccountNames = new string[1] { ParseUserName(((SPItem)item)["To"].ToString()) };
		int num = Convert.ToInt32(((SPItem)item)["BadgeId"]);
		SPFieldMultiLineText val = (SPFieldMultiLineText)((SPItem)item).Fields.GetField("Message");
		string fieldValueAsText = ((SPField)val).GetFieldValueAsText(((SPItem)item)["Message"]);
		object obj = ((SPItem)item)["Likes"];
		IList<string> likes = ParseLikes((SPFieldUserValueCollection)((obj is SPFieldUserValueCollection) ? obj : null));
		PraiseItem praiseItem = new PraiseItem();
		praiseItem.Id = item.UniqueId;
		praiseItem.SenderAccountName = senderAccountName;
		praiseItem.RecipientsAccountNames = recipientsAccountNames;
		praiseItem.BadgeId = ((num == 0) ? ((int?)null) : new int?(num));
		praiseItem.Visible = (bool)((SPItem)item)["Visible"];
		praiseItem.PostDate = (DateTime)((SPItem)item)["PostedDate"];
		praiseItem.Message = fieldValueAsText;
		praiseItem.Likes = likes;
		return praiseItem;
	}

	private void ProcessEmailNotification(bool? skipEmailNotification, SPUser from, SPUser to, PraiseItem praiseItem)
	{
		if ((skipEmailNotification.HasValue && skipEmailNotification.Value) || IsUserOptedOutOfEmail(to))
		{
			ULS.SendTraceTag(8209241u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "This user has opted out of Praise e-mail notifications, or ?skipEmailNotification=true was specified");
			return;
		}
		PraiseEmailNotification praiseEmailNotification = new PraiseEmailNotification(spContext, from, to, praiseItem);
		praiseEmailNotification.SendAsync();
	}

	private SPListItem AddListItem(SPUser from, SPUser to, int? badgeId, string message, bool visible = true, DateTime? postedDate = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		SPList val = EnsureList();
		SPListItem val2 = val.Items.Add();
		((SPItem)val2)["From"] = (object)new SPFieldUserValue(FunWeb, ((SPMember)from).ID, ((SPPrincipal)from).LoginName);
		((SPItem)val2)["To"] = (object)new SPFieldUserValue(FunWeb, ((SPMember)to).ID, ((SPPrincipal)to).LoginName);
		if (badgeId.HasValue)
		{
			((SPItem)val2)["BadgeId"] = badgeId.Value;
		}
		((SPItem)val2)["Message"] = message;
		((SPItem)val2)["Visible"] = visible;
		((SPItem)val2)["PostedDate"] = (postedDate.HasValue ? postedDate.Value : DateTime.UtcNow);
		((SPItem)val2).Update();
		return val2;
	}

	private PraiseItem ProcessPostPraise(string userName, int? badgeId, string message, bool? skipEmailNotification)
	{
		SPUser from = EnsureUser(((SPPrincipal)CurrentUser).LoginName);
		SPUser to = EnsureUser(GetLoginName(userName));
		if (((SPPrincipal)from).LoginName.Equals(((SPPrincipal)to).LoginName, StringComparison.Ordinal))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "A user cannot praise themself.");
		}
		SPListItem item = null;
		SecurityUtilities.RunWithAllowUnsafeUpdates(FunWeb, delegate
		{
			item = AddListItem(from, to, badgeId, message);
		});
		PraiseItem praiseItem = ParsePraiseItem(item);
		ProcessEmailNotification(skipEmailNotification, from, to, praiseItem);
		return praiseItem;
	}

	private PraiseItem ProcessLikeUnlike(PraiseLikeChange like, SPListItem item)
	{
		SecurityUtilities.RunWithAllowUnsafeUpdates(FunWeb, delegate
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Expected O, but got Unknown
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Expected O, but got Unknown
			SPUser currentUser = EnsureUser(((SPPrincipal)CurrentUser).LoginName);
			SPWeb val = FunWeb;
			object obj = ((SPItem)item)["Likes"];
			SPFieldUserValueCollection val2 = (SPFieldUserValueCollection)((obj is SPFieldUserValueCollection) ? obj : null);
			if (val2 != null)
			{
				((List<SPFieldUserValue>)(object)val2).RemoveAll((Predicate<SPFieldUserValue>)((SPFieldUserValue u) => ((SPFieldLookupValue)u).LookupId == ((SPMember)currentUser).ID));
			}
			else
			{
				val2 = new SPFieldUserValueCollection();
			}
			if (like == PraiseLikeChange.Like)
			{
				SPFieldUserValue item2 = new SPFieldUserValue(val, ((SPMember)currentUser).ID, ((SPPrincipal)currentUser).LoginName);
				((List<SPFieldUserValue>)(object)val2).Add(item2);
			}
			((SPItem)item)["Likes"] = val2;
			((SPItem)item).Update();
		});
		return ParsePraiseItem(item);
	}

	public bool IsPraiseOptedOutByTenantAdmin()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-PraiseEnabled-TenantOptOutStatus", TaggingUtilities.ReserveTag(17876256u), TaggingUtilities.ReserveTag(17876257u), TaggingUtilities.ReserveTag(17876258u), (SPLogType)0);
		if (SPContext.Current == null)
		{
			MiddleTierInternalServerErrorException ex = new MiddleTierInternalServerErrorException(DelveApiErrorCode.SPOPraiseFailed, "Unable to obtain current SPContext.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17876259u), ex);
			throw ex;
		}
		sPReliabilityMonitor.Success();
		return false;
	}

	public Task<PraiseItem[]> GetPraise(string userName, PraiseDirection direction, DateTime? startDate, DateTime? endDate)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		if (tenantStore == null || IsPraiseOptedOutByTenantAdmin())
		{
			throw new NotSupportedException("Praise is not supported in this environment.");
		}
		PraiseItem[] array = null;
		SPMonitoredScope val = new SPMonitoredScope("Praise:GetPraise", 15000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
		});
		try
		{
			SPList val2 = List;
			if (val2 != null)
			{
				SPUser user = EnsureUser(GetLoginName(userName));
				SPQuery query = CreateQuery(user, direction, startDate, endDate);
				array = GetPraiseByQuery(val2, query).ToArray();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return Task.FromResult(array ?? new PraiseItem[0]);
	}

	public Task<PraiseItem> PostPraise(string userName, int? badgeId, string message, bool? skipEmailNotification)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		if (tenantStore == null || IsPraiseOptedOutByTenantAdmin())
		{
			throw new NotSupportedException("Praise is not supported in this environment.");
		}
		if (string.IsNullOrEmpty(userName))
		{
			throw new ArgumentException("userName");
		}
		if (string.IsNullOrEmpty(message))
		{
			throw new ArgumentException("message");
		}
		PraiseItem result = null;
		SPMonitoredScope val = new SPMonitoredScope("Praise:PostPraise", 15000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
		});
		try
		{
			result = ProcessPostPraise(userName, badgeId, message, skipEmailNotification);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(2);
		dictionary.Add("Badge", badgeId);
		dictionary.Add("MessageLength", message.Length);
		Dictionary<string, object> dictionary2 = dictionary;
		SPUserEngagement.WriteLog("PostPraise", dictionary2);
		return Task.FromResult(result);
	}

	public Task<PraiseItem> SetPraiseLikeUnlike(Guid praiseId, PraiseLikeChange like)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (tenantStore == null)
		{
			throw new NotSupportedException("Praise is not supported in this environment.");
		}
		PraiseItem result = null;
		SPMonitoredScope val = new SPMonitoredScope("Praise:LikeUnlike", 15000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
		});
		try
		{
			SPList val2 = List;
			if (val2 != null)
			{
				try
				{
					SPListItem itemByUniqueId = val2.GetItemByUniqueId(praiseId);
					if (itemByUniqueId != null)
					{
						result = ProcessLikeUnlike(like, itemByUniqueId);
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(16868573u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "Exception in liking or unliking a praise item. Item does not exist.", ex);
					return null;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPUserEngagement.WriteLog((like == PraiseLikeChange.Like) ? "LikePraise" : "UnlikePraise", (Dictionary<string, object>)null);
		return Task.FromResult(result);
	}

	public void Dispose()
	{
		if (funWeb != null)
		{
			funWeb.Dispose();
			funWeb = null;
		}
		if (tenantStore != null)
		{
			tenantStore.Dispose();
			tenantStore = null;
		}
		GC.SuppressFinalize(this);
	}
}
