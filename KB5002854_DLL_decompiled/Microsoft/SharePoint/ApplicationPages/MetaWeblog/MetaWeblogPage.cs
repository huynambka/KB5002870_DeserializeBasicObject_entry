using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

public class MetaWeblogPage : LayoutsPageBase
{
	private delegate void MetaWeblogApi(SPWeb webAsUser, MethodCall methodCall);

	private SPWebApplication m_webApplication;

	protected override bool AllowAnonymousAccess => true;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)0;

	protected override bool AllowNullWeb => true;

	private SPWebApplication WebApplication
	{
		get
		{
			if ((SPPersistedObject)(object)m_webApplication != (SPPersistedObject)null)
			{
				return m_webApplication;
			}
			if (((UnsecuredLayoutsPageBase)this).Web != null)
			{
				return m_webApplication = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication;
			}
			return m_webApplication = SPWebApplication.Lookup(SPAlternateUrl.ContextUri);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (((Page)this).Request.HttpMethod != "POST")
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_get"));
		}
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
		((LayoutsPageBase)this).OnLoad(e);
		if (!WebApplication.MetaWeblogAuthenticationEnabled && !SPUtilityInternal.IsUserAuthenticated)
		{
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!WebApplication.MetaWeblogEnabled)
			{
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_disabled"));
			}
			if (!((Page)this).Request.ContentType.StartsWith("text/xml"))
			{
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_ctype"));
			}
			((Page)this).Response.ContentType = "text/xml";
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(MethodCall));
			XmlReader xmlReader = XmlReader.Create(((Page)this).Request.InputStream, new XmlReaderSettings
			{
				XmlResolver = null
			});
			MethodCall methodCall = (MethodCall)xmlSerializer.Deserialize(xmlReader);
			MetaWeblogApi metaWeblogApi = null;
			int usernameIndex = 1;
			switch (methodCall.methodName)
			{
			case "blogger.getUsersBlogs":
				metaWeblogApi = GetUsersBlogs;
				break;
			case "blogger.deletePost":
				metaWeblogApi = DeletePost;
				usernameIndex = 2;
				break;
			case "metaWeblog.getCategories":
				metaWeblogApi = GetCategories;
				break;
			case "metaWeblog.getRecentPosts":
				metaWeblogApi = GetRecentPosts;
				break;
			case "metaWeblog.getPost":
				metaWeblogApi = GetPost;
				break;
			case "metaWeblog.newPost":
				metaWeblogApi = NewPost;
				break;
			case "metaWeblog.editPost":
				metaWeblogApi = EditPost;
				break;
			case "blogger.getUserInfo":
				metaWeblogApi = GetUserInfo;
				break;
			default:
				throw new SPException(string.Format((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_nomethod"), methodCall.methodName));
			}
			AuthenticateAndCall(methodCall, usernameIndex, metaWeblogApi);
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			Fault(2041, ex2.Message);
		}
	}

	private XmlWriter MethodResponseWriter()
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = Encoding.UTF8;
		xmlWriterSettings.Indent = true;
		return XmlWriter.Create(((Page)this).Response.OutputStream);
	}

	private void WriteMethodResponse(MethodResponse methodResponse)
	{
		XmlWriter xmlWriter = MethodResponseWriter();
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(MethodResponse));
		xmlSerializer.Serialize(xmlWriter, methodResponse, Namespaces.Empty);
		xmlWriter.Flush();
	}

	private void Fault(int faultCode, string faultString)
	{
		XmlWriter xmlWriter = MethodResponseWriter();
		xmlWriter.WriteStartDocument();
		xmlWriter.WriteStartElement("methodResponse");
		xmlWriter.WriteStartElement("fault");
		Struct obj = new Struct();
		obj.AddMember("faultString", faultString);
		obj.AddMember("faultCode", faultCode);
		Value o = new Value(obj);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(Value));
		xmlSerializer.Serialize(xmlWriter, o, Namespaces.Empty);
		xmlWriter.WriteEndDocument();
		xmlWriter.Flush();
	}

	private void AuthenticateAndCall(MethodCall methodCall, int usernameIndex, MetaWeblogApi metaWeblogApi)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool flag = false;
		if (methodCall.@params.Count < usernameIndex + 2)
		{
			throw new ArgumentException(ArgumentMessage(usernameIndex + 1));
		}
		string username = (string)methodCall[usernameIndex];
		if (username == null)
		{
			throw new ArgumentException(ArgumentMessage(usernameIndex));
		}
		string text = (string)methodCall[usernameIndex + 1];
		if (text == null)
		{
			throw new ArgumentException(ArgumentMessage(usernameIndex + 1));
		}
		if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(text))
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
			}
		}
		else
		{
			if (!WebApplication.MetaWeblogAuthenticationEnabled)
			{
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_authdisabled"));
			}
			if (!ValidateUser(ref username, text))
			{
				throw new UnauthorizedAccessException();
			}
			flag = true;
		}
		string text2 = null;
		if (SPRequestParameterUtility.IsNotNull(((Page)this).Request))
		{
			text2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "blog", (SPRequestParameterSource)2);
		}
		if (text2 == null)
		{
			if (((UnsecuredLayoutsPageBase)this).Web == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			text2 = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
		}
		string siteUrl;
		if (((UnsecuredLayoutsPageBase)this).Web == null)
		{
			siteUrl = new Uri(new Uri(SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority)), text2).ToString();
		}
		else
		{
			siteUrl = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(text2);
		}
		SPSite siteAsUser = null;
		if (flag)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					//IL_0022: Expected O, but got Unknown
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0027: Expected O, but got Unknown
					siteAsUser = new SPSite(siteUrl, new SPUserToken(SPUtility.GetTokenFromLogin(siteUrl, username)));
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		else
		{
			siteAsUser = new SPSite(siteUrl);
		}
		SPWeb val2 = siteAsUser.OpenWeb();
		val2.AllowUnsafeUpdates = true;
		if (!((SPSecurableObject)val2).DoesUserHavePermissions((SPBasePermissions)(LayoutsPageBase.DefaultLayoutsRights | 0x2000000000L)))
		{
			throw new UnauthorizedAccessException();
		}
		SPSecurity.CatchAccessDeniedException = false;
		metaWeblogApi(val2, methodCall);
		val2.Close();
		siteAsUser.Close();
	}

	private bool ValidateUser(ref string username, string password)
	{
		bool flag = false;
		if (AuthenticationMode.Windows == SPSecurity.AuthenticationMode)
		{
			try
			{
				SPFarm.ValidateLogonAccount(ref username, SPSecureString.FromString(password));
				flag = true;
			}
			catch
			{
				flag = false;
			}
		}
		else
		{
			flag = Membership.ValidateUser(username, password);
			username = SPUtility.FormatAccountName(username);
		}
		return flag;
	}

	private void GetUsersBlogs(SPWeb webAsUser, MethodCall methodCall)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		SPList val = FindList(webAsUser, (SPListTemplateType)301);
		ValueArray valueArray = new ValueArray();
		if (val == null)
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_postsnotfound"));
		}
		Struct obj = new Struct();
		obj.AddMember("url", SPHttpUtility.UrlPathEncode(webAsUser.Url, false, true));
		obj.AddMember("blogid", webAsUser.ID.ToString() + "#" + val.ID.ToString());
		obj.AddMember("blogName", webAsUser.Title);
		valueArray.AddValue(obj);
		MethodResponse methodResponse = new MethodResponse(1);
		methodResponse.AddParam(valueArray);
		WriteMethodResponse(methodResponse);
	}

	private void GetCategories(SPWeb webAsUser, MethodCall methodCall)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		ValueArray valueArray = new ValueArray();
		SPList val = FindList(webAsUser, (SPListTemplateType)303);
		if (val != null)
		{
			SPQuery val2 = new SPQuery();
			val2.ViewFields = "<FieldRef Name=\"Title\" />";
			SPListItemCollection items = val.GetItems(val2);
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val3 = item;
				Struct obj = new Struct();
				obj.AddMember("description", val3[SPBuiltInFieldId.Title]);
				valueArray.AddValue(obj);
			}
		}
		MethodResponse methodResponse = new MethodResponse(1);
		methodResponse.AddParam(valueArray);
		WriteMethodResponse(methodResponse);
	}

	private void GetRecentPosts(SPWeb webAsUser, MethodCall methodCall)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		if (methodCall.@params.Count < 4)
		{
			throw new ArgumentException(ArgumentMessage(3));
		}
		int num = 0;
		try
		{
			num = (int)methodCall[3].Object;
		}
		catch
		{
		}
		if (num < 1)
		{
			throw new ArgumentException(ArgumentMessage(3));
		}
		MethodResponse methodResponse = new MethodResponse();
		ValueArray valueArray = new ValueArray();
		SPList val = FindList(webAsUser, (SPListTemplateType)301);
		if (val != null)
		{
			SPQuery val2 = new SPQuery();
			val2.Query = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\"/></OrderBy>";
			val2.ViewFields = "<FieldRef Name=\"PostCategory\" /><FieldRef Name=\"PublishedDate\" /><FieldRef Name=\"Created\" /><FieldRef Name=\"Body\" /><FieldRef Name=\"ID\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"Author\" />";
			val2.ViewAttributes = "Scope=\"RecursiveAll\"";
			val2.RowLimit = (uint)num;
			SPListItemCollection items = val.GetItems(val2);
			foreach (SPListItem item2 in (SPBaseCollection)items)
			{
				SPListItem item = item2;
				valueArray.AddValue(PostStructFromItem(webAsUser, item));
			}
		}
		methodResponse.AddParam(valueArray);
		WriteMethodResponse(methodResponse);
	}

	private void GetPost(SPWeb webAsUser, MethodCall methodCall)
	{
		SPListItem val = ItemFromPostId(webAsUser, 0, methodCall[0]);
		if (val != null)
		{
			MethodResponse methodResponse = new MethodResponse();
			methodResponse.AddParam(PostStructFromItem(webAsUser, val));
			WriteMethodResponse(methodResponse);
		}
	}

	private void DeletePost(SPWeb webAsUser, MethodCall methodCall)
	{
		SPListItem val = ItemFromPostId(webAsUser, 1, methodCall[1]);
		if (val != null)
		{
			val.Recycle();
			MethodResponse methodResponse = new MethodResponse();
			methodResponse.AddParam(true);
			WriteMethodResponse(methodResponse);
		}
	}

	private void EditPost(SPWeb webAsUser, MethodCall methodCall)
	{
		SPListItem val = ItemFromPostId(webAsUser, 0, methodCall[0]);
		if (val != null)
		{
			EditOrNewPost(webAsUser, methodCall, val);
			MethodResponse methodResponse = new MethodResponse();
			methodResponse.AddParam(true);
			WriteMethodResponse(methodResponse);
		}
	}

	private void NewPost(SPWeb webAsUser, MethodCall methodCall)
	{
		MethodResponse methodResponse = new MethodResponse();
		methodResponse.AddParam(EditOrNewPost(webAsUser, methodCall, null).ToString());
		WriteMethodResponse(methodResponse);
	}

	private int EditOrNewPost(SPWeb webAsUser, MethodCall methodCall, SPListItem item)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Expected O, but got Unknown
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected O, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Expected O, but got Unknown
		if (methodCall.@params.Count < 4)
		{
			throw new ArgumentException(ArgumentMessage(3));
		}
		Struct obj;
		try
		{
			obj = (Struct)methodCall[3].Object;
		}
		catch
		{
			throw new ArgumentException(ArgumentMessage(3));
		}
		bool flag = false;
		if (methodCall.@params.Count > 4)
		{
			try
			{
				flag = (bool)methodCall[4];
			}
			catch
			{
				throw new ArgumentException(ArgumentMessage(4));
			}
		}
		if (item == null)
		{
			SPList val = FindList(webAsUser, (SPListTemplateType)301);
			if (val == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			item = val.AddItem();
		}
		foreach (KeyValuePair<string, Value> member in obj.members)
		{
			switch (member.Key)
			{
			case "description":
				item[SPBuiltInFieldId.Body] = (string)member.Value;
				break;
			case "title":
				item[SPBuiltInFieldId.Title] = (string)member.Value;
				break;
			case "dateCreated":
			{
				DateTime dateTime = ((DateTimeISO8601)member.Value.Item).dateTime;
				if (dateTime.Kind == DateTimeKind.Utc)
				{
					SPRegionalSettings regionalSettings = webAsUser.CurrentUser.RegionalSettings;
					if (regionalSettings == null)
					{
						regionalSettings = webAsUser.RegionalSettings;
					}
					dateTime = regionalSettings.TimeZone.UTCToLocalTime(dateTime);
				}
				item[SPBuiltInFieldId.PublishedDate] = dateTime;
				break;
			}
			case "categories":
			{
				SPList val2 = FindList(webAsUser, (SPListTemplateType)303);
				if (val2 == null)
				{
					break;
				}
				item[SPBuiltInFieldId.PostCategory] = null;
				StringBuilder stringBuilder = new StringBuilder();
				string value = string.Empty;
				ValueArray valueArray = (ValueArray)member.Value.Item;
				if (valueArray.data.valueList.Count > 1 && !((SPFieldLookup)((SPItem)item).Fields[SPBuiltInFieldId.PostCategory]).AllowMultipleValues)
				{
					throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_singlevaluecategory"));
				}
				SPQuery val3 = new SPQuery();
				val3.ViewFields = "<FieldRef Name=\"Title\" />";
				SPListItemCollection items = val2.GetItems(val3);
				using (List<Value>.Enumerator enumerator2 = valueArray.data.valueList.GetEnumerator())
				{
					SPListItem val5;
					for (; enumerator2.MoveNext(); stringBuilder.Append(value), stringBuilder.Append(((SPItem)val5).ID.ToString()), value = ";#;#")
					{
						Value current2 = enumerator2.Current;
						string text = (string)current2;
						foreach (SPListItem item2 in (SPBaseCollection)items)
						{
							SPListItem val4 = item2;
							if (!((string)val4[SPBuiltInFieldId.Title] == text))
							{
								continue;
							}
							val5 = val4;
							goto IL_0353;
						}
						val5 = val2.AddItem();
						val5[SPBuiltInFieldId.Title] = text;
						((SPItem)val5).Update();
						IL_0353:;
					}
				}
				item[SPBuiltInFieldId.PostCategory] = stringBuilder.ToString();
				break;
			}
			case "enclosure":
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_enclosure"));
			}
		}
		if (item[SPBuiltInFieldId.PublishedDate] == null)
		{
			SPRegionalSettings regionalSettings2 = webAsUser.CurrentUser.RegionalSettings;
			if (regionalSettings2 == null)
			{
				regionalSettings2 = webAsUser.RegionalSettings;
			}
			item[SPBuiltInFieldId.PublishedDate] = regionalSettings2.TimeZone.UTCToLocalTime(DateTime.UtcNow);
		}
		if (item.ParentList.EnableModeration)
		{
			if (((SPSecurableObject)webAsUser).DoesUserHavePermissions((SPBasePermissions)16))
			{
				item.ModerationInformation.Status = (SPModerationStatusType)((!flag) ? 2 : 0);
			}
			else if (flag)
			{
				throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_pubnoapprove"));
			}
		}
		else if (!flag && methodCall.@params.Count > 4)
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_nodrafts"));
		}
		((SPItem)item).Update();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			try
			{
				SPSite val6 = new SPSite(webAsUser.Site.Url);
				SPWeb val7 = val6.OpenWeb(webAsUser.ServerRelativeUrl);
				SPList val8 = val7.Lists[item.ParentList.ID];
				SPListItem itemById = val8.GetItemById(((SPItem)item).ID);
				val7.AllowUnsafeUpdates = true;
				itemById.ReplaceLinkPrefix(webAsUser.GetServerRelativeUrlFromUrl("_Attach"), item.Attachments.UrlPrefix);
				val7.Close();
				val6.Close();
			}
			catch (Exception)
			{
			}
		});
		return ((SPItem)item).ID;
	}

	private void GetUserInfo(SPWeb webAsUser, MethodCall methodCall)
	{
		Struct obj = new Struct();
		obj.AddMember("nickname", ((SPPrincipal)webAsUser.CurrentUser).Name);
		obj.AddMember("userid", ((SPMember)webAsUser.CurrentUser).ID);
		obj.AddMember("url", webAsUser.Site.MakeFullUrl(webAsUser.ServerRelativeUrl));
		obj.AddMember("email", webAsUser.CurrentUser.Email);
		obj.AddMember("lastname", ((SPPrincipal)webAsUser.CurrentUser).Name);
		obj.AddMember("firstname", ((SPPrincipal)webAsUser.CurrentUser).Name);
		MethodResponse methodResponse = new MethodResponse();
		methodResponse.AddParam(obj);
		WriteMethodResponse(methodResponse);
	}

	private SPList FindList(SPWeb web, SPListTemplateType listType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPList item in (SPBaseCollection)web.Lists)
		{
			SPList val = item;
			if (val.BaseTemplate == listType)
			{
				return val;
			}
		}
		return null;
	}

	private SPListItem ItemFromPostId(SPWeb webAsUser, int postIdIndex, Value postIdParam)
	{
		string s = (string)postIdParam;
		SPList val = FindList(webAsUser, (SPListTemplateType)301);
		SPListItem itemById = val.GetItemById(int.Parse(s));
		if (itemById == null)
		{
			throw new ArgumentException(ArgumentMessage(postIdIndex));
		}
		return itemById;
	}

	private Struct PostStructFromItem(SPWeb web, SPListItem item)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		Struct obj = new Struct();
		ValueArray valueArray = new ValueArray();
		SPField val = ((SPItem)item).Fields[SPBuiltInFieldId.PostCategory];
		if ((int)val.Type == 7 && ((SPFieldLookup)val).AllowMultipleValues)
		{
			foreach (SPFieldLookupValue item2 in (List<SPFieldLookupValue>)(SPFieldLookupValueCollection)item[SPBuiltInFieldId.PostCategory])
			{
				valueArray.AddValue(item2.LookupValue);
			}
			obj.AddMember("categories", valueArray);
		}
		else
		{
			string text = (string)item[SPBuiltInFieldId.PostCategory];
			if (text != null)
			{
				int num = text.IndexOf(";#");
				valueArray.AddValue(text.Substring(num + 2));
				obj.AddMember("categories", valueArray);
			}
		}
		object obj2 = item[SPBuiltInFieldId.PublishedDate];
		if (obj2 == null)
		{
			obj2 = item[SPBuiltInFieldId.Created];
		}
		obj.AddMember("dateCreated", new DateTimeISO8601(web.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)obj2)));
		obj.AddMember("description", (string)item[SPBuiltInFieldId.Body]);
		string o = web.Site.MakeFullUrl(item.ParentList.Forms[(PAGETYPE)4].ServerRelativeUrl) + "?id=" + ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture);
		obj.AddMember("link", o);
		obj.AddMember("permaLink", o);
		obj.AddMember("postid", ((SPItem)item).ID.ToString());
		obj.AddMember("title", (string)item[SPBuiltInFieldId.Title]);
		obj.AddMember("userid", (string)item[SPBuiltInFieldId.Author]);
		return obj;
	}

	private string ArgumentMessage(int argumentIndex)
	{
		return string.Format((string)((TemplateControl)this).GetGlobalResourceObject("wss", "metaweblog_exception_argument"), argumentIndex + 1);
	}
}
