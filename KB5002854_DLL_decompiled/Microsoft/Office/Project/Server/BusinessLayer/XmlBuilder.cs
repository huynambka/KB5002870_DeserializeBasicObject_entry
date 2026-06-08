using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Reporting.ProjectReportingUtils;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class XmlBuilder
{
	private class EmailCultureProvider : ITextConvCultureProvider
	{
		public CultureInfo LanguageCulture { get; private set; }

		public CultureInfo LocaleCulture { get; private set; }

		public EmailCultureProvider(IPlatformContext context, int lcid)
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Expected O, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected O, but got Unknown
			LanguageCulture = (LocaleCulture = CultureInfo.GetCultureInfo(lcid));
			if (context == null)
			{
				return;
			}
			CultureInfo value = CultureInfo.InvariantCulture;
			if (PJCache.TryGetObject(context.ResId.ToString(string.Empty, CultureInfo.InvariantCulture), ref value))
			{
				LocaleCulture = value;
				return;
			}
			try
			{
				SPSite val = new SPSite(context.Site.ID, context.UrlZone, SPUserToken.SystemAccount);
				try
				{
					SPWeb val2 = val.PJOpenWeb(context.PWAWebId);
					try
					{
						if (val2 == null)
						{
							return;
						}
						SPSite val3 = new SPSite(context.Site.ID, context.UrlZone, val2.GetUserToken(context.UserName));
						try
						{
							SPWeb val4 = val3.PJOpenWeb(context.PWAWebId);
							try
							{
								if (val4 != null)
								{
									SPUser currentUser = val4.CurrentUser;
									LocaleCulture = CultureInfo.GetCultureInfo((int)((currentUser != null && currentUser.RegionalSettings != null) ? currentUser.RegionalSettings.LocaleId : val4.RegionalSettings.LocaleId));
									PJCache.AddObject(context.ResId.ToString(string.Empty, CultureInfo.InvariantCulture), LocaleCulture, throwIfAlreadyPresent: false, new PJCachePolicy(DateTime.UtcNow.AddMinutes(30.0)));
								}
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (SPException)
			{
				context.Error.SendTraceTag(2430354u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Verbose, "Cannot determine the regional settings for user {0}, using default lcid:{1}.", context.ResId, lcid);
			}
			catch (FileNotFoundException ex2)
			{
				context.Error.SendTraceTag(2479392u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Verbose, "Cannot determine the regional settings for user {0}, exception {1}, using default lcid:{2}.", context.ResId, ex2, lcid);
			}
		}
	}

	private XmlDocument m_xmlData;

	private XmlNode m_rootNode;

	private TextConverter m_textConverter;

	private int m_emailLanguageId;

	internal string InnerXml => m_xmlData.InnerXml;

	internal XmlBuilder(IPlatformContext context, int emailLanguageId)
	{
		m_xmlData = new XmlDocument();
		m_rootNode = m_xmlData.CreateNode(XmlNodeType.Element, "NotificationData", "");
		m_xmlData.AppendChild(m_rootNode);
		m_emailLanguageId = emailLanguageId;
		m_textConverter = new TextConverter(new EmailCultureProvider(context, emailLanguageId));
	}

	internal XmlBuilder(IPlatformContext context, string strData, int emailLanguageId)
	{
		m_emailLanguageId = emailLanguageId;
		m_xmlData = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(strData)))
		{
			m_xmlData.Load(reader);
		}
		m_rootNode = m_xmlData.DocumentElement;
		m_textConverter = new TextConverter(new EmailCultureProvider(context, emailLanguageId));
	}

	internal XmlDocument GetXmlDocument()
	{
		return m_xmlData;
	}

	internal XmlNode GetRootNode()
	{
		return m_rootNode;
	}

	internal void AddStringItemValue(string itemName, string itemValue)
	{
		XmlNode node = XMLUtils.addNode(m_rootNode, itemName);
		AddStringAttribute(node, "value", itemValue);
	}

	internal void AddDateItemValue(string itemName, DateTime attributeValue, DateFormatType dateFormatType)
	{
		XmlNode node = XMLUtils.addNode(m_rootNode, itemName);
		AddDateAttribute(node, "value", attributeValue, dateFormatType);
	}

	internal void AddDoubleItemValue(string itemName, double attributeValue, DecimalDigits decimalDigits)
	{
		XmlNode node = XMLUtils.addNode(m_rootNode, itemName);
		AddDoubleAttribute(node, "value", attributeValue, decimalDigits);
	}

	internal void AddDecimalItemValue(string itemName, decimal attributeValue, DecimalDigits decimalDigits)
	{
		XmlNode node = XMLUtils.addNode(m_rootNode, itemName);
		AddDecimalAttribute(node, "value", attributeValue, decimalDigits);
	}

	internal void AddIntItemValue(string itemName, int attributeValue)
	{
		XmlNode node = XMLUtils.addNode(m_rootNode, itemName);
		AddIntAttribute(node, "value", attributeValue);
	}

	internal string GetItemValue(string itemName)
	{
		XmlNode singleNode = XMLUtils.GetSingleNode(m_rootNode, itemName);
		return XMLUtils.getAttribute(singleNode, "value");
	}

	internal XmlNode AddNode(string newNodeName)
	{
		return XMLUtils.addNode(m_rootNode, newNodeName);
	}

	public XmlNode AddNode(XmlNode parentNode, string newNodeName)
	{
		return XMLUtils.addNode(parentNode, newNodeName);
	}

	public void AddStringAttribute(string attributeName, string attributeValue)
	{
		XMLUtils.addAttribute(m_rootNode, attributeName, attributeValue);
	}

	public void AddStringAttribute(XmlNode node, string attributeName, string attributeValue)
	{
		XMLUtils.addAttribute(node, attributeName, attributeValue);
	}

	public void AddDateAttribute(XmlNode node, string attributeName, DateTime attributeValue, DateFormatType dateFormatType)
	{
		if (attributeValue == DateTime.MinValue)
		{
			XMLUtils.addAttribute(node, attributeName, "N/A");
			return;
		}
		string text = m_textConverter.Date.ToString(attributeValue, DateFormatType.LongDate);
		XMLUtils.addAttribute(node, attributeName, text);
	}

	public void AddDoubleAttribute(XmlNode node, string attributeName, double attributeValue, DecimalDigits decimalDigits)
	{
		if (attributeValue == double.MinValue)
		{
			XMLUtils.addAttribute(node, attributeName, "N/A");
			return;
		}
		m_textConverter.Number.DecimalDigits = (int)decimalDigits;
		string text = m_textConverter.Number.ToString(attributeValue);
		XMLUtils.addAttribute(node, attributeName, text);
	}

	public void AddDecimalAttribute(XmlNode node, string attributeName, decimal attributeValue, DecimalDigits decimalDigits)
	{
		if (attributeValue == decimal.MinValue)
		{
			XMLUtils.addAttribute(node, attributeName, "N/A");
			return;
		}
		m_textConverter.Number.DecimalDigits = (int)decimalDigits;
		string text = m_textConverter.Number.ToString(attributeValue);
		XMLUtils.addAttribute(node, attributeName, text);
	}

	public void AddIntAttribute(XmlNode node, string attributeName, int attributeValue)
	{
		if (attributeValue == int.MinValue)
		{
			XMLUtils.addAttribute(node, attributeName, "N/A");
			return;
		}
		m_textConverter.Number.DecimalDigits = 0;
		string text = m_textConverter.Number.ToString(attributeValue);
		XMLUtils.addAttribute(node, attributeName, text);
	}

	public string GetAttribute(string strPath, string strAttributeName)
	{
		return XMLUtils.getAttribute(m_rootNode, strPath, strAttributeName);
	}
}
