using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email;

internal class SPMailMessage
{
	private SPWeb m_web;

	private Dictionary<string, string> m_context;

	private XmlDocument m_dom;

	public string Subject { get; set; }

	public string Body { get; set; }

	internal SPEmailTemplateElement Template { get; set; }

	public Dictionary<string, string> Context => m_context;

	public string TemplateName { get; set; }

	public SPMailMessage(SPWeb web)
	{
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1585483u, ULSCat.msoulscat_WSS_Email, "web", typeof(ArgumentNullException));
		}
		m_context = new Dictionary<string, string>();
		m_web = web;
	}

	protected virtual void LoadTemplate()
	{
		if (Template == null)
		{
			if (string.IsNullOrEmpty(TemplateName))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1451717u, ULSCat.msoulscat_WSS_Email, "TemplateName", typeof(ArgumentNullException));
			}
			List<SPEmailTemplateElement> list = SPElementProvider.QueryForEmailTemplates(m_web, TemplateName);
			if (list.Count == 1)
			{
				Template = list[0];
			}
			else if (list.Count > 1)
			{
				Template = SPEmailTemplateElement.FindMatchingEmailTemplate(m_web.Locale.ToString(), list);
			}
			else
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1451718u, ULSCat.msoulscat_WSS_Email, "CannotFindTemplateException", TemplateName, m_web);
			}
			m_dom = Template.GetLocalizedTemplateXml(m_web.LanguageCulture);
		}
	}

	protected virtual void RenderSubject()
	{
		LoadTemplate();
		Subject = RenderNode("/EmailContent/Subject");
	}

	protected virtual void RenderBody()
	{
		LoadTemplate();
		Body = RenderNode("/EmailContent/Body");
	}

	private string RenderNode(string nodeName)
	{
		if (m_dom != null)
		{
			XmlNode xmlNode = m_dom.SelectSingleNode(nodeName);
			if (xmlNode != null)
			{
				string innerXml = xmlNode.InnerXml;
				SPCamlRenderer sPCamlRenderer = new SPCamlRenderer(innerXml, Context);
				return sPCamlRenderer.Render();
			}
			ULS.SendTraceTag(1585484u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Medium, "Cannot find Xml node with name {0} for template {1}", nodeName, TemplateName);
			return string.Empty;
		}
		ULS.SendTraceTag(1585485u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Medium, "Xml dom for template {0} is null. Selecting node: {1}", TemplateName, nodeName);
		return string.Empty;
	}

	public virtual void Render()
	{
		RenderSubject();
		RenderBody();
	}
}
