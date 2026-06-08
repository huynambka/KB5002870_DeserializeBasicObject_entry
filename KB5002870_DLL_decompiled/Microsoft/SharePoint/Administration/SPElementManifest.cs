using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPElementManifest
{
	internal const string c_tagElements = "Elements";

	private string elementXml;

	private string m_pathElementXml;

	private SPFeatureDefinition m_featdefParent;

	private SPElementManifestOperation m_operation;

	internal string FeatureRelativePath => m_pathElementXml;

	internal SPElementManifestOperation Operation => m_operation;

	internal SPElementManifest(string elementXml)
	{
		if (string.IsNullOrEmpty(elementXml))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892564846u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "elementXml", typeof(ArgumentException));
		}
		this.elementXml = elementXml;
	}

	internal SPElementManifest(SPFeatureDefinition featdefParent, string pathElementXml, SPElementManifestOperation operation)
	{
		m_pathElementXml = pathElementXml;
		m_featdefParent = featdefParent;
		m_operation = operation;
	}

	internal XmlNodeList GetElementNodes(CultureInfo ciFeature)
	{
		XmlDocument xmlDocument = null;
		XmlNode xmlNode = null;
		if (string.IsNullOrEmpty(elementXml))
		{
			xmlDocument = ((ciFeature != CultureInfo.InvariantCulture) ? m_featdefParent.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(m_featdefParent, m_pathElementXml, ciFeature) : m_featdefParent.SPFeatureDefinitionContext.LoadFileAsXmlDocument(m_featdefParent, m_pathElementXml));
			if (xmlDocument == null)
			{
				return null;
			}
			xmlNode = xmlDocument.DocumentElement;
			if (xmlNode.Name != "Elements")
			{
				throw new ArgumentException(SPResource.GetString("RequiredFeatureElementTag", "Elements", m_pathElementXml, m_featdefParent.Id.ToString()));
			}
		}
		else
		{
			xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(elementXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			xmlNode = xmlDocument.DocumentElement;
			if (xmlNode.Name != "Elements")
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892564847u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, null, typeof(ArgumentException), "RequiredCustomActionElementTag", "Elements");
			}
		}
		return xmlNode.ChildNodes;
	}

	internal void GetElementNodes(CultureInfo ciFeature, out XmlNodeList nodesList, out XmlNodeList nodesListUnlocalized)
	{
		XmlDocument xmlDocument = null;
		XmlDocument xmlDocument2 = null;
		XmlNode xmlNode = null;
		XmlNode xmlNode2 = null;
		xmlDocument2 = m_featdefParent.SPFeatureDefinitionContext.LoadFileAsXmlDocument(m_featdefParent, m_pathElementXml);
		xmlDocument = m_featdefParent.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(m_featdefParent, m_pathElementXml, ciFeature);
		if (xmlDocument == null || xmlDocument2 == null)
		{
			nodesList = null;
			nodesListUnlocalized = null;
			return;
		}
		xmlNode = xmlDocument.DocumentElement;
		xmlNode2 = xmlDocument2.DocumentElement;
		if (xmlNode2.Name != "Elements")
		{
			throw new ArgumentException(SPResource.GetString("RequiredFeatureElementTag", "Elements", m_pathElementXml, m_featdefParent.Id.ToString()));
		}
		nodesList = xmlNode.ChildNodes;
		nodesListUnlocalized = xmlNode2.ChildNodes;
	}

	internal void ValidateDefinition(string pathToFeatureAndElementManifestXsdFile)
	{
		try
		{
			XmlTextReader xmlStreamReader = m_featdefParent.SPFeatureDefinitionContext.LoadFileAsXmlTextReader(m_featdefParent, m_pathElementXml);
			SPUtility.XsdValidateXml(xmlStreamReader, m_pathElementXml, pathToFeatureAndElementManifestXsdFile, "Elements", ElementXmlValidationCallBack);
		}
		catch (XmlException ex)
		{
			string strMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "XmlExceptionForFeatureElementManifest", m_pathElementXml, m_featdefParent.DisplayName, m_featdefParent.Id, ex.Message);
			throw new SPException(strMessage, ex);
		}
		catch (XmlSchemaException ex2)
		{
			ULS.SendTraceTag(943218994u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "Schema validation failed for feature '{0}', element manifest '{1}': {2}", new object[3]
			{
				m_featdefParent.Id,
				m_pathElementXml,
				ex2.ToString()
			}));
			throw;
		}
	}

	private void ElementXmlValidationCallBack(object sender, ValidationEventArgs evtargs)
	{
		XmlSchemaException exception = evtargs.Exception;
		string text = ((exception == null) ? (SPResource.GetString("FeatureFailedValidation", m_featdefParent.Id, m_pathElementXml) + ":\n" + evtargs.Message) : (SPResource.GetString("FeatureFailedValidationWithDetails", m_featdefParent.Id, m_pathElementXml, exception.LineNumber, exception.LinePosition) + ":\n" + evtargs.Message));
		ULSEvent.eventULS6595.Send(text);
		throw new XmlSchemaException(text, exception);
	}
}
