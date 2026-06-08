using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AlertCollection : IEnumerable
{
	private Dictionary<Guid, SearchAlert> m_Alerts;

	private SPSite m_Site;

	private static string _strName = "Name";

	public SearchAlert this[Guid alertID] => m_Alerts[alertID];

	public SPSite Site => m_Site;

	public int Count => m_Alerts.Count;

	public AlertCollection(SPSite site)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_Site = site;
		SPWeb val = site.OpenWeb();
		try
		{
			SPAlertCollection alerts = val.CurrentUser.Alerts;
			m_Alerts = new Dictionary<Guid, SearchAlert>(((SPBaseCollection)alerts).Count);
			foreach (SPAlert item in (SPBaseCollection)alerts)
			{
				SPAlert val2 = item;
				XmlDocument xmlDocument = new XmlDocument();
				XmlReaderSettings settings = new XmlReaderSettings
				{
					CloseInput = true,
					XmlResolver = null
				};
				using (XmlReader reader = XmlReader.Create(new StringReader(val2.AlertTemplate.Xml), settings))
				{
					xmlDocument.Load(reader);
				}
				XmlElement documentElement = xmlDocument.DocumentElement;
				string value = documentElement.Attributes.GetNamedItem(_strName).Value;
				if (string.Compare(value, SearchAlertHandler._searchTemplateName, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					m_Alerts.Add(val2.ID, new SearchAlert(alerts, val2));
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_Alerts.Values.GetEnumerator();
	}

	public bool Exists(Guid alertID)
	{
		return m_Alerts.ContainsKey(alertID);
	}
}
