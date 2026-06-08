using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchAlert
{
	private SPAlert m_InnerAlert;

	private SPAlertCollection m_SPAlertCollection;

	private AlertChangeType m_AlertChangeType;

	public static string PropBagKey_ChangeType => "AlertChangeType";

	public static string PropBagKey_AlertBaselineTime => "AlertBaselineTime";

	public AlertChangeType ChangeType
	{
		get
		{
			return m_AlertChangeType;
		}
		set
		{
			m_AlertChangeType = value;
			m_InnerAlert.EventTypeBitmask = (int)m_AlertChangeType;
		}
	}

	public SPAlert InnerAlert => m_InnerAlert;

	internal SearchAlert(SPSite site, Query alertQuery)
		: this(site)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		m_InnerAlert.AlertType = (SPAlertType)2;
		m_InnerAlert.MatchId = Guid.Empty;
		if (alertQuery == null || alertQuery.AlertInfo == null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchAlert_InvalidQueryForAlert_Error), new object[1] { StringResourceManager.GetString(LocStringId.SearchAlert_QueryIsNull_Error) });
			ULS.SendTraceTag(1684812654u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}", text);
			throw new ArgumentException(text);
		}
		ChangeType = alertQuery.AlertInfo.ChangeType;
		m_InnerAlert.AlwaysNotify = true;
		m_InnerAlert.Title = alertQuery.QueryText;
		if ((SPPersistedObject)(object)site.WebApplication == (SPPersistedObject)null)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchAlert_InvalidQueryForAlert_Error), new object[1] { StringResourceManager.GetString(LocStringId.SearchAlert_WebAppIsNull_Error) });
			ULS.SendTraceTag(1684812655u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}", text2);
			throw new ArgumentException(text2);
		}
		SPWeb val = site.OpenWeb();
		try
		{
			if (val == null)
			{
				throw new ArgumentNullException("web");
			}
			SPWebService val2 = (SPWebService)((SPPersistedObject)site.WebApplication).Parent;
			SPAlertTemplateCollection val3 = new SPAlertTemplateCollection(val2);
			SPAlertTemplate value = ((SPPersistedObjectCollection<SPAlertTemplate>)(object)val3).GetValue<SPAlertTemplate>(SearchAlertHandler._searchTemplateName);
			ULS.SendTraceTag(1719153785u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "New Search alert: Template '{0}' {1}. Site name: '{2}'; Site url: '{3}'.", SearchAlertHandler._searchTemplateName, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? " doesn't exist" : "exists", "<PII web.Name>", "<PII web.Url>");
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(SearchAlertHandler._searchTemplateName);
			}
			m_InnerAlert.AlertTemplate = value;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter);
		try
		{
			alertQuery.Execute();
		}
		catch (Exception ex)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchAlert_InvalidQueryForAlert_Error), new object[1] { ex.Message });
			ULS.SendTraceTag(1684812657u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}", text3);
			throw new ArgumentException(text3, ex);
		}
		alertQuery.SerializeQuery(xmlWriter);
		((StringDictionary)(object)m_InnerAlert.Properties)["p_query"] = stringWriter.ToString();
	}

	public void Update()
	{
		m_InnerAlert.Update();
	}

	public void Delete()
	{
		m_SPAlertCollection.Delete(m_InnerAlert.ID);
	}

	public Query CreateSearchQuery()
	{
		SPSite site = m_InnerAlert.User.Alerts.Site;
		try
		{
			return CreateSearchQuery(site);
		}
		finally
		{
			((IDisposable)site)?.Dispose();
		}
	}

	internal SearchAlert(SPSite site)
	{
		SPWeb val = site.OpenWeb();
		try
		{
			m_SPAlertCollection = val.CurrentUser.Alerts;
			m_InnerAlert = m_SPAlertCollection.Add();
			m_InnerAlert.AlertFrequency = (SPAlertFrequency)1;
			m_InnerAlert.AlertTime = DateTime.Now.AddDays(1.0);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal SearchAlert(SPAlertCollection alertCollection, SPAlert alert)
	{
		m_InnerAlert = alert;
		m_SPAlertCollection = alertCollection;
		m_AlertChangeType = (AlertChangeType)0;
		if ((m_InnerAlert.EventTypeBitmask & 1) != 0)
		{
			m_AlertChangeType |= AlertChangeType.Discovered;
		}
		if ((m_InnerAlert.EventTypeBitmask & 2) != 0)
		{
			m_AlertChangeType |= AlertChangeType.Modified;
		}
	}

	internal Query CreateSearchQuery(SPSite site)
	{
		Query query = null;
		string text = ((StringDictionary)(object)m_InnerAlert.Properties)["p_query"];
		if (text == null || text.Trim().Length == 0)
		{
			ULS.SendTraceTag(1684812658u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}", StringResourceManager.GetString(LocStringId.SearchAlert_EmptySerializedQuery_Error));
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.SearchAlert_EmptySerializedQuery_Error));
		}
		XmlTextReader xmlTextReader = null;
		try
		{
			xmlTextReader = new XmlTextReader(new StringReader(text));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			string attribute = xmlTextReader.GetAttribute("KeywordType");
			if (attribute == null || attribute.Trim().Length == 0)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), new object[1] { "KeywordType" });
				ULS.SendTraceTag(1684812659u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}", text2);
				throw new ArgumentException(text2);
			}
			if (Convert.ToBoolean(attribute, CultureInfo.InvariantCulture))
			{
				query = new KeywordQuery(site);
				StringEnumerator enumerator = Configuration.Properties.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						((KeywordQuery)query).SelectProperties.Add(current);
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				((KeywordQuery)query).SelectProperties.Add("DiscoveredTime");
				((KeywordQuery)query).SelectProperties.Add("ModifiedBy");
				((KeywordQuery)query).SelectProperties.Add("DisplayAuthor");
				query.EnableInterleaving = false;
				query.Properties["EnableStacking"] = true;
			}
			else
			{
				query = new FullTextSqlQuery(site);
			}
			query.DeserializeQuery(xmlTextReader);
		}
		catch (Exception ex)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchAlert_ReCreateQueryFailed_Error), new object[1] { ex.GetType() });
			ULS.SendTraceTag(1684812660u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}", text3);
			throw new ArgumentException(text3, ex);
		}
		finally
		{
			xmlTextReader?.Close();
		}
		query.ResultTypes |= ResultType.RelevantResults;
		return query;
	}
}
