using System;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class DwsImpl : SPBaseImpl, IDws
{
	internal enum DwsError
	{
		ServerFailure = 1,
		Failed,
		NoAccess,
		Conflict,
		ItemNotFound,
		MemberNotFound,
		ListNotFound,
		TooManyItems,
		DocumentNotFound,
		FolderNotFound,
		WebContainsSubwebs,
		ADMode,
		AlreadyExists,
		QuotaExceeded
	}

	internal const int iTaskRowLimit = 99;

	internal const string strLinkQuery = "";

	internal const int iLinkRowLimit = 99;

	internal const int iDocRowLimit = 99;

	internal const int iMemberLimit = 99;

	internal static string[] strTaskFields = new string[11]
	{
		"Title", "AssignedTo", "Status", "Priority", "DueDate", "Body", "Created", "Author", "Modified", "Editor",
		"owshiddenversion"
	};

	internal static string[] strLinkFields = new string[8] { "Title", "URL", "Comments", "Created", "Author", "Modified", "Editor", "owshiddenversion" };

	public DwsImpl(WebService webService)
		: base(webService)
	{
	}

	~DwsImpl()
	{
	}

	internal void WriteDwsError(DwsError code, XmlTextWriter xw)
	{
		WriteDwsErrorRequestAccess(code, xw, fRequestAccess: false);
	}

	internal void WriteDwsErrorRequestAccess(DwsError code, XmlTextWriter xw, bool fRequestAccess)
	{
		string text = "";
		if (fRequestAccess)
		{
			string serverRelativeUrl = base.Web.ServerRelativeUrl;
			serverRelativeUrl = SPUtility.GetFullUrl(base.Web.Site, serverRelativeUrl);
			text = SPHttpUtility.UrlPathEncode(serverRelativeUrl, true) + "/" + SPUtility.GetLayoutsFolder(base.Web) + "/reqacc.aspx";
		}
		xw.WriteStartElement("Error");
		int num = (int)code;
		xw.WriteAttributeString("ID", num.ToString());
		if (text != "")
		{
			xw.WriteAttributeString("AccessUrl", text);
		}
		xw.WriteString(code.ToString());
		xw.WriteEndElement();
		ULS.SendTraceTag(926247021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Error: " + code });
	}

	internal string GenerateDwsError(DwsError code)
	{
		return GenerateDwsErrorRequestAccess(code, fRequestAccess: false);
	}

	internal string GenerateDwsErrorRequestAccess(DwsError code, bool fRequestAccess)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter w = new StringWriter(stringBuilder);
		XmlTextWriter xw = new XmlTextWriter(w);
		WriteDwsErrorRequestAccess(code, xw, fRequestAccess);
		return stringBuilder.ToString();
	}

	internal void WriteDwsExceptionError(Exception e, XmlTextWriter xw)
	{
		if (e is UnauthorizedAccessException)
		{
			WriteDwsError(DwsError.NoAccess, xw);
		}
		else
		{
			WriteDwsError(DwsError.ServerFailure, xw);
		}
	}

	internal string GenerateDwsExceptionError(Exception e)
	{
		return GenerateDwsExceptionErrorRequestAccess(e, fRequestAccess: false);
	}

	internal string GenerateDwsExceptionErrorRequestAccess(Exception e, bool fRequestAccess)
	{
		if (e is UnauthorizedAccessException)
		{
			return GenerateDwsErrorRequestAccess(DwsError.NoAccess, fRequestAccess);
		}
		return GenerateDwsError(DwsError.ServerFailure);
	}

	public string CreateDws(string name, string users, string title, string documents)
	{
		//IL_00a2: Expected O, but got Unknown
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Expected O, but got Unknown
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter w = new StringWriter(stringBuilder);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
			string text = "";
			ULS.SendTraceTag(926247022u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "CreateDws" });
			if (name == "")
			{
				string strSubWebIn = title;
				name = MakeSubwebUnique(base.Web, ref strSubWebIn);
			}
			SPWeb val = null;
			try
			{
				val = base.Web.Webs.Add(name, title, "", base.Web.Language, "STS#2", true, false);
				val.Lists.IncludeRootFolder = true;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				return ex2.ErrorCode switch
				{
					-2130575282 => GenerateDwsError(DwsError.QuotaExceeded), 
					-2130575240 => GenerateDwsError(DwsError.AlreadyExists), 
					_ => GenerateDwsError(DwsError.ServerFailure), 
				};
			}
			catch (Exception e)
			{
				return GenerateDwsExceptionError(e);
			}
			if (val == null)
			{
				return GenerateDwsError(DwsError.Failed);
			}
			ULS.SendTraceTag(926247023u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Dws created" });
			if (((SPBaseCollection)val.Users).Count != 1)
			{
				val.Delete();
				return GenerateDwsError(DwsError.Failed);
			}
			try
			{
				SPList dwsList = GetDwsList(val, (SPListTemplateType)104, null);
				if (dwsList != null && dwsList.ItemCount == 1)
				{
					SPListItem val2 = dwsList.Items[0];
					string text2 = SPResource.GetString("DwsDefaultAnnouncementTitle", new object[1] { val.Title });
					string text3 = SPResource.GetString("DwsDefaultAnnouncementBody", new object[0]);
					((SPItem)val2)["Title"] = text2;
					((SPItem)val2)["Body"] = text3;
					((SPItem)val2).Update();
				}
			}
			catch
			{
			}
			if (users != "")
			{
				XmlNodeList xmlNodeList = XmlUtil.SelectNodeList(users, "//item");
				SPUser author = val.Author;
				SPRoleDefinition val3;
				try
				{
					val3 = val.RoleDefinitions.GetByType((SPRoleType)3);
				}
				catch
				{
					val3 = val.RoleDefinitions[0];
				}
				text = ((object)val3).ToString();
				ULS.SendTraceTag(926247024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Adding users" });
				foreach (XmlNode item in xmlNodeList)
				{
					string text4 = string.Empty;
					string value = item.Attributes["Name"].Value;
					string value2 = item.Attributes["Email"].Value;
					if (value2 == null || value2 == "")
					{
						continue;
					}
					try
					{
						if (string.Compare(value2, author.Email, ignoreCase: true) != 0)
						{
							if (val.IsADAccountCreationMode)
							{
								goto IL_0326;
							}
							SPPrincipalInfo val4 = SPUtility.ResolvePrincipal(base.Web, value2, (SPPrincipalType)1, (SPPrincipalSource)6, (SPUserCollection)null, true);
							if (val4 != null)
							{
								text4 = val4.LoginName;
								goto IL_0326;
							}
							xmlTextWriter.WriteStartElement("User");
							xmlTextWriter.WriteAttributeString("Email", value2);
							xmlTextWriter.WriteEndElement();
						}
						goto end_IL_02c5;
						IL_0326:
						SPRoleAssignment val5 = new SPRoleAssignment(text4, value2, value, "");
						val5.RoleDefinitionBindings.Add(val3);
						((SPSecurableObject)val).RoleAssignments.Add(val5);
						end_IL_02c5:;
					}
					catch
					{
						xmlTextWriter.WriteStartElement("User");
						xmlTextWriter.WriteAttributeString("Email", value2);
						xmlTextWriter.WriteEndElement();
					}
				}
				ULS.SendTraceTag(926247025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Users added" });
			}
			SPList dwsList2 = GetDwsList(val, (SPListTemplateType)101, null);
			string url = dwsList2.RootFolder.Url;
			if (documents != "")
			{
				XmlNodeList xmlNodeList2 = XmlUtil.SelectNodeList(documents, "//item");
				SPPropertyBag properties = val.Properties;
				ULS.SendTraceTag(926247026u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Adding document pointers" });
				foreach (XmlNode item2 in xmlNodeList2)
				{
					string value3 = item2.Attributes["ID"].Value;
					string value4 = url + "/" + item2.Attributes["Name"].Value;
					((StringDictionary)(object)properties).Add(value3, value4);
				}
				properties.Update();
				ULS.SendTraceTag(926247027u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Document pointers updated" });
			}
			return "<Results><Url>" + val.Url + "</Url><DoclibUrl>" + url + "</DoclibUrl><ParentWeb>" + (val.IsRootWeb ? val.Title : val.ParentWeb.Title) + "</ParentWeb><FailedUsers>" + stringBuilder.ToString() + "</FailedUsers><AddUsersUrl>" + SPHttpUtility.UrlPathEncode(val.Url, true) + "/" + SPUtility.GetLayoutsFolder(val) + "/aclinv.aspx</AddUsersUrl><AddUsersRole>" + text + "</AddUsersRole></Results>";
		}
		catch (Exception e2)
		{
			return GenerateDwsExceptionError(e2);
		}
	}

	public string DeleteDws()
	{
		try
		{
			ULS.SendTraceTag(926247028u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "DeleteDws" });
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			try
			{
				if (((SPBaseCollection)base.Web.Webs).Count > 0)
				{
					return GenerateDwsError(DwsError.WebContainsSubwebs);
				}
				base.Web.Delete();
			}
			catch (FileNotFoundException)
			{
			}
			return "<Result/>";
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionError(e);
		}
	}

	internal SPList GetDwsList(SPWeb spDwsWeb, SPListTemplateType template, string strDoc)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		SPListCollection lists = spDwsWeb.Lists;
		string text = "";
		if (strDoc != null)
		{
			text = SPHttpUtility.HtmlEncode(strDoc).Replace(" ", "%20").ToLower();
		}
		try
		{
			foreach (SPList item in (SPBaseCollection)lists)
			{
				SPList val2 = item;
				try
				{
					if (val2.BaseTemplate != template)
					{
						continue;
					}
					if (text != "" && val2.RootFolder.Url != null && val2.RootFolder.Url != "")
					{
						string value = SPHttpUtility.HtmlEncode(spDwsWeb.Url + "/" + val2.RootFolder.Url + "/").Replace(" ", "%20").ToLower();
						if (text.StartsWith(value))
						{
							return val2;
						}
					}
					if (val == null || val2.Created < val.Created)
					{
						val = val2;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return val;
	}

	internal string GetDwsViewFields(SPList spDwsList, string[] strFields)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter w = new StringWriter(stringBuilder);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
		SPFieldCollection fields = spDwsList.Fields;
		foreach (string text in strFields)
		{
			try
			{
				fields.GetFieldByInternalName(text);
				xmlTextWriter.WriteStartElement("FieldRef");
				xmlTextWriter.WriteAttributeString("Name", text);
				xmlTextWriter.WriteEndElement();
			}
			catch
			{
			}
		}
		return stringBuilder.ToString();
	}

	internal void WriteDwsListData(SPWeb spDwsWeb, SPList spDwsList, string strQuery, string[] strFields, int iRowLimit, bool fIncludeName, string strInstanceId, string lastUpdate, XmlTextWriter xw)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		try
		{
			if (spDwsList == null)
			{
				WriteDwsError(DwsError.ListNotFound, xw);
				return;
			}
			string text = null;
			try
			{
				if (lastUpdate != "")
				{
					DateTime dateTime = new DateTime(Convert.ToInt64(lastUpdate));
					if (dateTime > spDwsList.LastItemModifiedDate && dateTime > spDwsList.LastItemDeletedDate)
					{
						xw.WriteElementString("NoChanges", "");
						return;
					}
				}
				string dwsViewFields = GetDwsViewFields(spDwsList, strFields);
				SPQuery val = new SPQuery();
				val.ViewFields = dwsViewFields;
				val.Query = strQuery;
				val.RowLimit = Convert.ToUInt32(iRowLimit) + 1;
				val.DatesInUtc = true;
				int num = -3;
				if (strInstanceId != "")
				{
					try
					{
						num = SPMeeting.GetMeetingInformation(spDwsWeb).InstanceId;
					}
					catch
					{
					}
				}
				val.MeetingInstanceId = ((num != -3) ? num : (-1));
				text = spDwsList.GetItems(val).Xml;
			}
			catch (UnauthorizedAccessException)
			{
				if (fIncludeName)
				{
					xw.WriteElementString("ID", spDwsList.ID.ToString("B").ToUpper());
				}
				WriteDwsErrorRequestAccess(DwsError.NoAccess, xw, fRequestAccess: true);
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("rs", "urn:schemas-microsoft-com:rowset");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("//rs:data", xmlNamespaceManager);
			bool flag = xmlNode.ChildNodes.Count > iRowLimit;
			if (fIncludeName)
			{
				xw.WriteStartElement("ID");
				if (flag)
				{
					string defaultViewUrl = spDwsList.DefaultViewUrl;
					defaultViewUrl = defaultViewUrl.Substring(spDwsWeb.ServerRelativeUrl.Length);
					if (defaultViewUrl.StartsWith("/"))
					{
						defaultViewUrl = defaultViewUrl.Substring(1);
					}
					xw.WriteAttributeString("DefaultUrl", spDwsWeb.Url + "/" + defaultViewUrl);
				}
				xw.WriteString(spDwsList.ID.ToString("B").ToUpper());
				xw.WriteEndElement();
			}
			if (flag)
			{
				WriteDwsError(DwsError.TooManyItems, xw);
			}
			else
			{
				xw.WriteRaw(xmlNode.InnerXml);
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
	}

	internal void WriteDwsFolderData(SPFolder spFolder, string strSkip, ref int iRowLimit, XmlTextWriter xw)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		if (iRowLimit < 0)
		{
			return;
		}
		SPFileCollection files = spFolder.Files;
		SPFolderCollection subFolders = spFolder.SubFolders;
		iRowLimit -= ((SPBaseCollection)files).Count;
		if (iRowLimit < 0)
		{
			return;
		}
		foreach (SPFolder item2 in (SPBaseCollection)subFolders)
		{
			SPFolder val = item2;
			if (!strSkip.StartsWith(val.Url))
			{
				iRowLimit--;
				if (iRowLimit < 0)
				{
					return;
				}
				WriteDwsFolderData(val, "", ref iRowLimit, xw);
				xw.WriteStartElement("z:row");
				xw.WriteAttributeString("ows_FileRef", val.Url);
				xw.WriteAttributeString("ows_FSObjType", "1");
				xw.WriteAttributeString("xmlns:z", "#RowsetSchema");
				xw.WriteEndElement();
			}
		}
		if (iRowLimit < 0)
		{
			return;
		}
		foreach (SPFile item3 in (SPBaseCollection)files)
		{
			SPFile val2 = item3;
			SPListItem item = val2.Item;
			if (item != null)
			{
				xw.WriteStartElement("z:row");
				xw.WriteAttributeString("ows_FileRef", val2.Url);
				if (val2.Title != null && val2.Title != "")
				{
					xw.WriteAttributeString("ows_Title", val2.Title);
				}
				xw.WriteAttributeString("ows_FSObjType", "0");
				xw.WriteAttributeString("ows_Created", SPUtility.CreateISO8601DateTimeFromSystemDateTime(SPContext.GetContext(base.Context).RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)((SPItem)item)["Created"])));
				xw.WriteAttributeString("ows_Author", ((SPItem)item)["Author"].ToString());
				xw.WriteAttributeString("ows_Modified", SPUtility.CreateISO8601DateTimeFromSystemDateTime(SPContext.GetContext(base.Context).RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)((SPItem)item)["Modified"])));
				xw.WriteAttributeString("ows_Editor", ((SPItem)item)["Editor"].ToString());
				xw.WriteAttributeString("ows_ID", ((SPItem)item).ID.ToString());
				xw.WriteAttributeString("ows_ProgID", val2.ProgID);
				xw.WriteAttributeString("xmlns:z", "#RowsetSchema");
				xw.WriteEndElement();
			}
		}
	}

	internal void WriteDwsDocData(SPWeb spDwsWeb, SPList spDwsList, int iRowLimit, bool fIncludeName, string strInstanceId, string lastUpdate, XmlTextWriter xw)
	{
		try
		{
			if (spDwsList == null)
			{
				WriteDwsError(DwsError.ListNotFound, xw);
				return;
			}
			if (lastUpdate != "")
			{
				DateTime dateTime = new DateTime(Convert.ToInt64(lastUpdate));
				if (dateTime > spDwsList.LastItemModifiedDate && dateTime > spDwsList.LastItemDeletedDate)
				{
					xw.WriteElementString("NoChanges", "");
					return;
				}
			}
			SPFolder val = spDwsList.RootFolder;
			if (strInstanceId != "")
			{
				val = FindFolder(val, strInstanceId);
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter w = new StringWriter(stringBuilder);
			XmlTextWriter xw2 = new XmlTextWriter(w);
			string text = spDwsList.DefaultViewUrl;
			if (text != null && text != "")
			{
				if (string.Compare(spDwsWeb.ServerRelativeUrl, text.Substring(0, spDwsWeb.ServerRelativeUrl.Length), ignoreCase: true) == 0)
				{
					text = text.Substring(spDwsWeb.ServerRelativeUrl.Length);
				}
				if (text.StartsWith("/"))
				{
					text = text.Substring(1);
				}
			}
			else
			{
				text = val.Url + "/Forms";
			}
			WriteDwsFolderData(val, text, ref iRowLimit, xw2);
			if (fIncludeName)
			{
				xw.WriteStartElement("ID");
				if (iRowLimit < 0)
				{
					xw.WriteAttributeString("DefaultUrl", spDwsWeb.Url + "/" + val.Url);
				}
				xw.WriteString(spDwsList.ID.ToString("B").ToUpper());
				xw.WriteEndElement();
			}
			if (iRowLimit < 0)
			{
				WriteDwsError(DwsError.TooManyItems, xw);
			}
			else
			{
				xw.WriteRaw(stringBuilder.ToString());
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
	}

	internal void WriteDwsUserData(SPUser spUser, bool fFull, XmlTextWriter xw)
	{
		try
		{
			xw.WriteElementString("ID", ((SPMember)spUser).ID.ToString());
			xw.WriteElementString("Name", ((SPPrincipal)spUser).Name);
			xw.WriteElementString("LoginName", ((SPPrincipal)spUser).LoginName);
			if (fFull)
			{
				xw.WriteElementString("Email", spUser.Email);
				xw.WriteElementString("IsDomainGroup", spUser.IsDomainGroup.ToString());
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
	}

	internal void WriteDwsGroupData(SPGroup spGroup, XmlTextWriter xw)
	{
		try
		{
			xw.WriteElementString("ID", ((SPMember)spGroup).ID.ToString());
			xw.WriteElementString("Name", ((SPPrincipal)spGroup).Name);
			xw.WriteElementString("Email", "");
			xw.WriteElementString("LoginName", "");
			xw.WriteElementString("IsDomainGroup", true.ToString());
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
	}

	internal void WriteDwsGroups(SPGroupCollection spGroups, XmlTextWriter xw)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (SPGroup item in (SPBaseCollection)spGroups)
		{
			SPGroup spGroup = item;
			xw.WriteStartElement("Member");
			WriteDwsGroupData(spGroup, xw);
			xw.WriteEndElement();
		}
	}

	internal void WriteDwsUsers(SPUserCollection spUsers, bool fFull, XmlTextWriter xw)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (SPUser item in (SPBaseCollection)spUsers)
		{
			SPUser spUser = item;
			xw.WriteStartElement("Member");
			WriteDwsUserData(spUser, fFull, xw);
			xw.WriteEndElement();
		}
	}

	internal void WriteDwsMemberData(SPWeb spWeb, XmlTextWriter xw, int iRowLimit)
	{
		try
		{
			SPGroupCollection val = null;
			try
			{
				val = spWeb.Groups;
				iRowLimit -= ((SPBaseCollection)val).Count;
			}
			catch
			{
				val = null;
			}
			SPUserCollection users = spWeb.Users;
			iRowLimit -= ((SPBaseCollection)users).Count;
			if (iRowLimit < 0)
			{
				xw.WriteElementString("DefaultUrl", SPUtility.GetWebLayoutsFolder(base.Web) + "People.aspx");
				xw.WriteElementString("AlternateUrl", SPUtility.GetWebLayoutsFolder(base.Web) + "User.aspx");
				WriteDwsError(DwsError.TooManyItems, xw);
				return;
			}
			if (users != null)
			{
				WriteDwsUsers(users, fFull: true, xw);
			}
			if (val != null)
			{
				WriteDwsGroups(val, xw);
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
	}

	internal void WriteDwsListPermissions(SPList spList, string strListName, XmlTextWriter xw)
	{
		xw.WriteStartElement("ListPermissions");
		try
		{
			if (((SPSecurableObject)spList).DoesUserHavePermissions((SPBasePermissions)2))
			{
				xw.WriteElementString("InsertListItems", "");
			}
			if (((SPSecurableObject)spList).DoesUserHavePermissions((SPBasePermissions)4))
			{
				xw.WriteElementString("EditListItems", "");
			}
			if (((SPSecurableObject)spList).DoesUserHavePermissions((SPBasePermissions)8))
			{
				xw.WriteElementString("DeleteListItems", "");
			}
			if (((SPSecurableObject)spList).DoesUserHavePermissions((SPBasePermissions)2048))
			{
				xw.WriteElementString("ManageLists", "");
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
		xw.WriteFullEndElement();
	}

	internal void WriteDwsListInfo(SPList spList, string strListName, XmlTextWriter xw)
	{
		xw.WriteStartElement("ListInfo");
		xw.WriteAttributeString("Name", strListName);
		try
		{
			xw.WriteElementString("Moderated", spList.EnableModeration.ToString());
			WriteDwsListPermissions(spList, strListName, xw);
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
		xw.WriteFullEndElement();
	}

	internal void WriteDwsListSchema(SPWeb spDwsWeb, SPList spDwsList, string strListName, string strInstanceId, XmlTextWriter xw)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Invalid comparison between Unknown and I4
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		if (spDwsList == null)
		{
			return;
		}
		xw.WriteStartElement("Schema");
		xw.WriteAttributeString("Name", strListName);
		try
		{
			if ((int)spDwsList.BaseTemplate == 101)
			{
				string text = spDwsList.RootFolder.Url;
				if (strInstanceId != "")
				{
					text = text + "/" + strInstanceId;
				}
				xw.WriteAttributeString("Url", text);
			}
			foreach (SPField item in (SPBaseCollection)spDwsList.ContentTypes[0].Fields)
			{
				SPField val = item;
				if (val.ReadOnlyField)
				{
					continue;
				}
				SPFieldType type = val.Type;
				xw.WriteStartElement("Field");
				xw.WriteAttributeString("Name", val.InternalName);
				xw.WriteAttributeString("Type", ((object)val.Type).ToString());
				xw.WriteAttributeString("Required", val.Required.ToString());
				xw.WriteStartElement("Choices");
				if ((int)type == 6)
				{
					SPFieldChoice val2 = (SPFieldChoice)val;
					StringCollection choices = ((SPFieldMultiChoice)val2).Choices;
					int count = choices.Count;
					for (int i = 0; i < count; i++)
					{
						xw.WriteElementString("Choice", choices[i]);
					}
				}
				xw.WriteEndElement();
				xw.WriteEndElement();
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
		xw.WriteEndElement();
	}

	internal void WriteDwsRoleSchema(SPWeb spWeb, XmlTextWriter xw)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (SPRoleDefinition item in (SPBaseCollection)spWeb.RoleDefinitions)
			{
				SPRoleDefinition val = item;
				if ((int)val.Type != 1)
				{
					xw.WriteStartElement("Role");
					xw.WriteAttributeString("Name", val.Name);
					xw.WriteAttributeString("Type", ((object)val.Type).ToString());
					xw.WriteAttributeString("Description", val.Description);
					xw.WriteEndElement();
				}
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
	}

	internal void WriteDwsPermissions(SPWeb spWeb, XmlTextWriter xw)
	{
		try
		{
			if (((SPSecurableObject)spWeb).DoesUserHavePermissions((SPBasePermissions)8388608))
			{
				xw.WriteElementString("ManageSubwebs", "");
			}
			if (((SPSecurableObject)spWeb).DoesUserHavePermissions((SPBasePermissions)1073741824))
			{
				xw.WriteElementString("ManageWeb", "");
			}
			if (((SPSecurableObject)spWeb).DoesUserHavePermissions((SPBasePermissions)33554432))
			{
				xw.WriteElementString("ManageRoles", "");
			}
			if (((SPSecurableObject)spWeb).DoesUserHavePermissions((SPBasePermissions)2048))
			{
				xw.WriteElementString("ManageLists", "");
			}
			if (((SPSecurableObject)spWeb).DoesUserHavePermissions((SPBasePermissions)2))
			{
				xw.WriteElementString("InsertListItems", "");
			}
			if (((SPSecurableObject)spWeb).DoesUserHavePermissions((SPBasePermissions)4))
			{
				xw.WriteElementString("EditListItems", "");
			}
			if (((SPSecurableObject)spWeb).DoesUserHavePermissions((SPBasePermissions)8))
			{
				xw.WriteElementString("DeleteListItems", "");
			}
		}
		catch (Exception e)
		{
			WriteDwsExceptionError(e, xw);
		}
	}

	internal bool IsDws(SPWeb spWeb)
	{
		try
		{
			return spWeb.WebTemplate == "STS" && spWeb.Configuration == 2;
		}
		catch
		{
			return false;
		}
	}

	internal bool FFindDocument(SPWeb spWeb, string document, out SPList spList, out string strInstanceId)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		SPFile val = null;
		strInstanceId = "";
		spList = null;
		try
		{
			val = spWeb.GetFile(document);
			if (val == null || !val.Exists)
			{
				_ = val.Title;
				return false;
			}
		}
		catch (Exception ex)
		{
			if (ex is UnauthorizedAccessException)
			{
				throw new UnauthorizedAccessException();
			}
			return false;
		}
		try
		{
			try
			{
				Guid containingDocumentLibrary = val.ParentFolder.ContainingDocumentLibrary;
				if (containingDocumentLibrary != Guid.Empty)
				{
					spList = spWeb.Lists[containingDocumentLibrary];
				}
				if (spList != null && (int)spList.BaseTemplate != 101)
				{
					spList = null;
				}
			}
			catch
			{
				spList = null;
			}
			if (spList != null && SPMeeting.IsMeetingWorkspaceWeb(spWeb) && spList.MultipleDataList)
			{
				try
				{
					string serverRelativeUrl = spList.RootFolder.ServerRelativeUrl;
					string text = ((!spWeb.ServerRelativeUrl.EndsWith("/")) ? (spWeb.ServerRelativeUrl + "/" + val.Url) : (spWeb.ServerRelativeUrl + val.Url));
					if (text.StartsWith(serverRelativeUrl))
					{
						text = text.Substring(serverRelativeUrl.Length);
						if (text.StartsWith("/"))
						{
							text = text.Substring(1);
						}
						int num = text.IndexOf("/");
						if (num > 0 && num <= text.Length)
						{
							strInstanceId = text.Substring(0, num);
							SPMeeting.GetMeetingInformation(spWeb).InstanceId = Convert.ToInt32(strInstanceId);
						}
					}
				}
				catch
				{
				}
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	public string GetDwsMetaData(string document, string id, bool minimal)
	{
		ULS.SendTraceTag(926247029u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "GetDwsMetaData" });
		try
		{
			SPList val = null;
			SPList val2 = null;
			SPList val3 = null;
			string strInstanceId = "";
			try
			{
				base.Web.Lists.IncludeRootFolder = true;
				base.Web.Lists.ListsForCurrentUser = true;
			}
			catch (FileNotFoundException)
			{
				return GenerateDwsError(DwsError.DocumentNotFound);
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter w = new StringWriter(stringBuilder);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
			xmlTextWriter.WriteStartElement("Results");
			ULS.SendTraceTag(926247030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Miscellaneous" });
			if (id != null && id != "")
			{
				document = DocUrlFromID(id);
			}
			val2 = null;
			if (document != null && document != "")
			{
				if (!FFindDocument(base.Web, document, out val2, out strInstanceId))
				{
					return GenerateDwsError(DwsError.DocumentNotFound);
				}
			}
			else if (!minimal)
			{
				val2 = GetDwsList(base.Web, (SPListTemplateType)101, document);
			}
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			if (!minimal)
			{
				val = GetDwsList(base.Web, (SPListTemplateType)107, document);
				val3 = GetDwsList(base.Web, (SPListTemplateType)103, document);
				xmlTextWriter.WriteElementString("SubscribeUrl", SPUtility.GetWebLayoutsFolder(base.Web) + "SubNew.aspx");
			}
			xmlTextWriter.WriteElementString("MtgInstance", strInstanceId);
			xmlTextWriter.WriteElementString("SettingUrl", SPUtility.GetWebLayoutsFolder(base.Web) + "settings.aspx");
			xmlTextWriter.WriteElementString("PermsUrl", SPUtility.GetWebLayoutsFolder(base.Web) + "EditPrms.aspx");
			xmlTextWriter.WriteElementString("UserInfoUrl", SPUtility.GetWebLayoutsFolder(base.Web) + "UserEdit.aspx");
			ULS.SendTraceTag(926247031u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Roles" });
			xmlTextWriter.WriteStartElement("Roles");
			WriteDwsRoleSchema(base.Web, xmlTextWriter);
			xmlTextWriter.WriteEndElement();
			if (!minimal)
			{
				ULS.SendTraceTag(926247032u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Tasks" });
				WriteDwsListSchema(base.Web, val, "Tasks", strInstanceId, xmlTextWriter);
				ULS.SendTraceTag(926247033u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Documents" });
				WriteDwsListSchema(base.Web, val2, "Documents", strInstanceId, xmlTextWriter);
				ULS.SendTraceTag(926247034u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Links" });
				WriteDwsListSchema(base.Web, val3, "Links", strInstanceId, xmlTextWriter);
				WriteDwsListInfo(val, "Tasks", xmlTextWriter);
				WriteDwsListInfo(val2, "Documents", xmlTextWriter);
				WriteDwsListInfo(val3, "Links", xmlTextWriter);
			}
			ULS.SendTraceTag(926247216u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Permissions" });
			xmlTextWriter.WriteStartElement("Permissions");
			WriteDwsPermissions(base.Web, xmlTextWriter);
			xmlTextWriter.WriteFullEndElement();
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			try
			{
				flag = ((SPSecurableObject)base.Web).HasUniqueRoleAssignments;
				flag2 = IsDws(base.Web);
				flag3 = base.Web.IsADAccountCreationMode;
			}
			catch
			{
			}
			ULS.SendTraceTag(926247217u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "HasUniqueRoleAssignments" });
			xmlTextWriter.WriteElementString("HasUniquePerm", flag.ToString());
			ULS.SendTraceTag(926247218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "WorkspaceType" });
			xmlTextWriter.WriteElementString("WorkspaceType", flag2 ? "DWS" : ((strInstanceId != "") ? "MWS" : ""));
			ULS.SendTraceTag(926247219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "IsADMode" });
			xmlTextWriter.WriteElementString("IsADMode", flag3.ToString());
			ULS.SendTraceTag(926247220u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "DocUrl" });
			xmlTextWriter.WriteElementString("DocUrl", document);
			xmlTextWriter.WriteElementString("Minimal", minimal.ToString());
			xmlTextWriter.WriteRaw(GetDwsDataCore(document, "", fHaveLists: true, val, val2, val3, strInstanceId, minimal));
			xmlTextWriter.WriteEndElement();
			return stringBuilder.ToString();
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionErrorRequestAccess(e, fRequestAccess: true);
		}
	}

	public string GetDwsData(string document, string lastUpdate)
	{
		return GetDwsDataCore(document, lastUpdate, fHaveLists: false, null, null, null, null, fMinimal: false);
	}

	internal string GetDwsDataCore(string document, string lastUpdate, bool fHaveLists, SPList spListTasks, SPList spListDocs, SPList spListLinks, string strInstanceId, bool fMinimal)
	{
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(926247221u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "GetDwsData" });
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			try
			{
				base.Web.Lists.IncludeRootFolder = true;
				base.Web.Lists.ListsForCurrentUser = true;
			}
			catch (FileNotFoundException)
			{
				return GenerateDwsError(DwsError.DocumentNotFound);
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter w = new StringWriter(stringBuilder);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
			xmlTextWriter.WriteStartElement("Results");
			xmlTextWriter.WriteElementString("Title", base.Web.Title);
			xmlTextWriter.WriteElementString("LastUpdate", DateTime.UtcNow.Ticks.ToString());
			xmlTextWriter.WriteStartElement("User");
			try
			{
				WriteDwsUserData(base.Web.CurrentUser, fFull: true, xmlTextWriter);
				xmlTextWriter.WriteElementString("IsSiteAdmin", base.Web.UserIsSiteAdmin.ToString());
			}
			catch
			{
			}
			xmlTextWriter.WriteEndElement();
			ULS.SendTraceTag(926247222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Members" });
			xmlTextWriter.WriteStartElement("Members");
			WriteDwsMemberData(base.Web, xmlTextWriter, 99);
			xmlTextWriter.WriteEndElement();
			if (!fMinimal)
			{
				xmlTextWriter.WriteStartElement("Assignees");
				try
				{
					WriteDwsUsers(base.Web.AllUsers, fFull: false, xmlTextWriter);
				}
				catch
				{
				}
				xmlTextWriter.WriteEndElement();
				if (!fHaveLists)
				{
					spListDocs = null;
					if (document != null && document != "")
					{
						if (!FFindDocument(base.Web, document, out spListDocs, out strInstanceId))
						{
							GenerateDwsError(DwsError.DocumentNotFound);
						}
					}
					else
					{
						spListDocs = GetDwsList(base.Web, (SPListTemplateType)101, document);
					}
					spListTasks = GetDwsList(base.Web, (SPListTemplateType)107, document);
					spListLinks = GetDwsList(base.Web, (SPListTemplateType)103, document);
				}
				ULS.SendTraceTag(926247223u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Tasks" });
				SPContentTypeCollection val = ((spListTasks != null) ? spListTasks.ContentTypes : null);
				StringBuilder stringBuilder2 = new StringBuilder();
				string strQuery = "";
				if (val != null)
				{
					foreach (SPContentType item in (SPBaseCollection)val)
					{
						SPContentType val2 = item;
						SPContentTypeId id = val2.Id;
						if (((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
						{
							bool flag = stringBuilder2.Length > 0;
							stringBuilder2.Append("<Neq><FieldRef Name=\"ContentType\" /><Value Type=\"Text\">");
							stringBuilder2.Append(val2.Name);
							stringBuilder2.Append("</Value></Neq>");
							if (flag)
							{
								stringBuilder2.Insert(0, "<And>");
								stringBuilder2.Append("</And>");
							}
						}
					}
				}
				xmlTextWriter.WriteStartElement("List");
				xmlTextWriter.WriteAttributeString("Name", "Tasks");
				if (stringBuilder2.Length > 0)
				{
					strQuery = "<Where>" + stringBuilder2.ToString() + "</Where>";
				}
				WriteDwsListData(base.Web, spListTasks, strQuery, strTaskFields, 99, fIncludeName: true, strInstanceId, lastUpdate, xmlTextWriter);
				xmlTextWriter.WriteEndElement();
				ULS.SendTraceTag(926247224u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Documents" });
				xmlTextWriter.WriteStartElement("List");
				xmlTextWriter.WriteAttributeString("Name", "Documents");
				WriteDwsDocData(base.Web, spListDocs, 99, fIncludeName: true, strInstanceId, lastUpdate, xmlTextWriter);
				xmlTextWriter.WriteEndElement();
				ULS.SendTraceTag(926247225u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Links" });
				xmlTextWriter.WriteStartElement("List");
				xmlTextWriter.WriteAttributeString("Name", "Links");
				WriteDwsListData(base.Web, spListLinks, "", strLinkFields, 99, fIncludeName: true, strInstanceId, lastUpdate, xmlTextWriter);
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
			return stringBuilder.ToString();
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionErrorRequestAccess(e, fRequestAccess: true);
		}
	}

	internal string GetListItemXml(SPWeb spWeb, string strID, string strList)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter w = new StringWriter(stringBuilder);
			XmlTextWriter xw = new XmlTextWriter(w);
			SPList val = spWeb.Lists[new Guid(strList)];
			string strQuery = "<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Text\">" + strID + "</Value></Eq></Where>";
			SPListTemplateType baseTemplate = val.BaseTemplate;
			if ((int)baseTemplate != 103)
			{
				if ((int)baseTemplate == 107)
				{
					WriteDwsListData(spWeb, val, strQuery, strTaskFields, 1, fIncludeName: false, "", "", xw);
					return stringBuilder.ToString();
				}
				return "";
			}
			WriteDwsListData(spWeb, val, strQuery, strLinkFields, 1, fIncludeName: false, "", "", xw);
			return stringBuilder.ToString();
		}
		catch
		{
			return "";
		}
	}

	internal string GenerateDwsResult(SPWeb spWeb, string strResult, string strXmlData)
	{
		string text = strXmlData.Replace("ows:Batch", "Batch");
		XmlNodeList xmlNodeList = XmlUtil.SelectNodeList(strResult, "//Result");
		XmlNodeList xmlNodeList2 = XmlUtil.SelectNodeList(text, "//Method");
		for (int i = 0; i < xmlNodeList2.Count; i++)
		{
			try
			{
				string attribute = ((XmlElement)xmlNodeList.Item(i)).GetAttribute("ID");
				string attribute2 = ((XmlElement)xmlNodeList.Item(i)).GetAttribute("Code");
				bool flag = attribute2 == "-2147483643";
				bool flag2 = Convert.ToInt32(attribute2) < 0;
				if (flag)
				{
					xmlNodeList.Item(i).InnerXml = GenerateDwsError(DwsError.NoAccess);
				}
				if (attribute.EndsWith("Delete") || attribute.EndsWith("Update"))
				{
					if (flag2)
					{
						string innerXml;
						switch (attribute2)
						{
						case "-2130575339":
						{
							string innerText = xmlNodeList2.Item(i).SelectSingleNode("SetVar[@Name=\"ID\"]").InnerText;
							string innerText2 = xmlNodeList2.Item(i).SelectSingleNode("SetList").InnerText;
							string listItemXml = GetListItemXml(spWeb, innerText, innerText2);
							innerXml = GenerateDwsError(DwsError.Conflict) + listItemXml;
							break;
						}
						case "-2130575338":
							innerXml = GenerateDwsError(DwsError.ItemNotFound);
							break;
						case "-2130575322":
							innerXml = GenerateDwsError(DwsError.ListNotFound);
							break;
						case "-2130575282":
							innerXml = GenerateDwsError(DwsError.QuotaExceeded);
							break;
						default:
							innerXml = GenerateDwsError(DwsError.ServerFailure);
							break;
						}
						xmlNodeList.Item(i).InnerXml = innerXml;
					}
				}
				else if (attribute.EndsWith("New"))
				{
					if (flag2)
					{
						string text2;
						string innerXml2 = (((text2 = attribute2) == null || !(text2 == "-2130575282")) ? GenerateDwsError(DwsError.ServerFailure) : GenerateDwsError(DwsError.QuotaExceeded));
						xmlNodeList.Item(i).InnerXml = innerXml2;
						continue;
					}
					string innerText3 = xmlNodeList.Item(i).SelectSingleNode("ID").InnerText;
					string innerText4 = xmlNodeList2.Item(i).SelectSingleNode("SetList").InnerText;
					string listItemXml2 = GetListItemXml(spWeb, innerText3, innerText4);
					xmlNodeList.Item(i).InnerXml = listItemXml2;
				}
			}
			catch
			{
			}
		}
		return xmlNodeList.Item(0).ParentNode.OuterXml;
	}

	public string UpdateDwsData(string updates, string meetingInstance)
	{
		try
		{
			ULS.SendTraceTag(926247265u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "UpdateDwsData" });
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			try
			{
				if (meetingInstance != "")
				{
					SPMeeting.GetMeetingInformation(base.Web).InstanceId = Convert.ToInt32(meetingInstance);
				}
			}
			catch
			{
			}
			string strResult = base.Web.ProcessBatchData(updates);
			ULS.SendTraceTag(926247266u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "Generate result" });
			return GenerateDwsResult(base.Web, strResult, updates);
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionError(e);
		}
	}

	public string RemoveDwsUser(string id)
	{
		try
		{
			ULS.SendTraceTag(926247267u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "RemoveDwsUser" });
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			base.Web.Users.RemoveByID(Convert.ToInt32(id));
			return "<Results/>";
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionError(e);
		}
	}

	public string RenameDws(string title)
	{
		try
		{
			ULS.SendTraceTag(926247268u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "RenameDws" });
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			base.Web.Title = title;
			base.Web.Update();
			if (base.Web.Title != title)
			{
				return GenerateDwsError(DwsError.Failed);
			}
			return "<Result/>";
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionError(e);
		}
	}

	internal string DocUrlFromID(string strID)
	{
		string text = ((StringDictionary)(object)base.Web.Properties)[strID];
		if (text != null)
		{
			return base.Web.Url + "/" + text;
		}
		return null;
	}

	public string FindDwsDoc(string id)
	{
		try
		{
			ULS.SendTraceTag(926247269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "FindDwsDoc" });
			string text = DocUrlFromID(id);
			if (text != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringWriter w = new StringWriter(stringBuilder);
				XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
				xmlTextWriter.WriteElementString("Result", text);
				return stringBuilder.ToString();
			}
			return GenerateDwsError(DwsError.ItemNotFound);
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionErrorRequestAccess(e, fRequestAccess: true);
		}
	}

	internal bool FIsHexChar(char ch)
	{
		if ((ch < '0' || ch > '9') && (ch < 'A' || ch > 'F'))
		{
			if (ch >= 'a')
			{
				return ch <= 'f';
			}
			return false;
		}
		return true;
	}

	public string CanCreateDwsUrl(string url)
	{
		try
		{
			ULS.SendTraceTag(926247270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "CanCreateDwsUrl" });
			SPUtility.EnsureAuthentication(base.Web);
			base.Context.Request.Url.ToString();
			if (((SPSecurableObject)base.Web).DoesUserHavePermissions((SPBasePermissions)8388608))
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringWriter w = new StringWriter(stringBuilder);
				XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
				int num = 450 - base.Web.Url.Length;
				if (num < 9)
				{
					GenerateDwsError(DwsError.Failed);
				}
				if (url.Length > num / 9)
				{
					url = url.Substring(0, num / 9);
				}
				xmlTextWriter.WriteElementString("Result", MakeSubwebUnique(base.Web, ref url));
				return stringBuilder.ToString();
			}
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
			return "";
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionError(e);
		}
	}

	internal SPFolder FindFolder(SPFolder spFolder, string strUrl)
	{
		try
		{
			if (spFolder == null || strUrl == null)
			{
				return null;
			}
			if (strUrl.StartsWith("/"))
			{
				strUrl = strUrl.Substring(1);
			}
			int num = strUrl.IndexOf("/");
			if (num < 0)
			{
				return spFolder.SubFolders[strUrl];
			}
			return FindFolder(spFolder.SubFolders[strUrl.Substring(0, num)], strUrl.Substring(num + 1));
		}
		catch
		{
			return null;
		}
	}

	internal SPFolder FindParentFolder(SPFolder spFolder, string strUrl)
	{
		try
		{
			int num = strUrl.LastIndexOf("/");
			if (num <= 0 || num > strUrl.Length)
			{
				return spFolder;
			}
			return FindFolder(spFolder, strUrl.Substring(0, num));
		}
		catch
		{
			return null;
		}
	}

	public string CreateFolder(string url)
	{
		try
		{
			ULS.SendTraceTag(926247271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "CreateFolder" });
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			base.Web.Lists.IncludeRootFolder = true;
			base.Web.Lists.ListsForCurrentUser = true;
			SPList dwsList = GetDwsList(base.Web, (SPListTemplateType)101, base.Web.Url + "/" + url);
			url = url.Replace("%20", " ");
			int num = url.IndexOf("/");
			if (num < 0 || num >= url.Length)
			{
				return GenerateDwsError(DwsError.FolderNotFound);
			}
			url = url.Substring(num);
			if (FindFolder(dwsList.RootFolder, url) != null)
			{
				return GenerateDwsError(DwsError.AlreadyExists);
			}
			SPFolder val = FindParentFolder(dwsList.RootFolder, url);
			if (val == null)
			{
				return GenerateDwsError(DwsError.FolderNotFound);
			}
			val.SubFolders.Add(url.Substring(url.LastIndexOf('/') + 1));
			if (FindFolder(dwsList.RootFolder, url) == null)
			{
				return GenerateDwsError(DwsError.Failed);
			}
			return "<Result/>";
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionError(e);
		}
	}

	public string DeleteFolder(string url)
	{
		try
		{
			ULS.SendTraceTag(926247272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "{0}", new object[1] { "DeleteFolder" });
			if (base.Context.User.Identity.IsAuthenticated)
			{
				SPSecurity.CatchAccessDeniedException = false;
			}
			base.Web.Lists.IncludeRootFolder = true;
			base.Web.Lists.ListsForCurrentUser = true;
			SPList dwsList = GetDwsList(base.Web, (SPListTemplateType)101, base.Web.Url + "/" + url);
			url = url.Replace("%20", " ");
			int num = url.IndexOf("/");
			if (num < 0 || num >= url.Length)
			{
				return GenerateDwsError(DwsError.FolderNotFound);
			}
			url = url.Substring(num);
			SPFolder val = FindParentFolder(dwsList.RootFolder, url);
			if (val == null)
			{
				return GenerateDwsError(DwsError.FolderNotFound);
			}
			string text = url.Substring(url.LastIndexOf('/') + 1);
			SPFolder val2;
			try
			{
				val2 = val.SubFolders[text];
				if (val2 == null)
				{
					return "<Result/>";
				}
			}
			catch (ArgumentException)
			{
				return "<Result/>";
			}
			if (base.Site.WebApplication.RecycleBinEnabled)
			{
				val2.Recycle();
			}
			else
			{
				val2.Delete();
			}
			if (FindFolder(dwsList.RootFolder, url) != null)
			{
				return GenerateDwsError(DwsError.Failed);
			}
			return "<Result/>";
		}
		catch (Exception e)
		{
			return GenerateDwsExceptionError(e);
		}
	}
}
