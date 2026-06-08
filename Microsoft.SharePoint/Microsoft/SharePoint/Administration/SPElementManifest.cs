using System;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200087A RID: 2170
	internal class SPElementManifest
	{
		// Token: 0x06005949 RID: 22857 RVA: 0x002AF330 File Offset: 0x002AD530
		internal SPElementManifest(string elementXml)
		{
			if (string.IsNullOrEmpty(elementXml))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892564846U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "elementXml", typeof(ArgumentException));
			}
			this.elementXml = elementXml;
		}

		// Token: 0x0600594A RID: 22858 RVA: 0x002AF365 File Offset: 0x002AD565
		internal SPElementManifest(SPFeatureDefinition featdefParent, string pathElementXml, SPElementManifestOperation operation)
		{
			this.m_pathElementXml = pathElementXml;
			this.m_featdefParent = featdefParent;
			this.m_operation = operation;
		}

		// Token: 0x170018FD RID: 6397
		// (get) Token: 0x0600594B RID: 22859 RVA: 0x002AF382 File Offset: 0x002AD582
		internal string FeatureRelativePath
		{
			get
			{
				return this.m_pathElementXml;
			}
		}

		// Token: 0x170018FE RID: 6398
		// (get) Token: 0x0600594C RID: 22860 RVA: 0x002AF38A File Offset: 0x002AD58A
		internal SPElementManifestOperation Operation
		{
			get
			{
				return this.m_operation;
			}
		}

		// Token: 0x0600594D RID: 22861 RVA: 0x002AF394 File Offset: 0x002AD594
		internal XmlNodeList GetElementNodes(CultureInfo ciFeature)
		{
			XmlDocument xmlDocument = null;
			XmlNode xmlNode;
			if (string.IsNullOrEmpty(this.elementXml))
			{
				if (ciFeature == CultureInfo.InvariantCulture)
				{
					xmlDocument = this.m_featdefParent.SPFeatureDefinitionContext.LoadFileAsXmlDocument(this.m_featdefParent, this.m_pathElementXml);
				}
				else
				{
					xmlDocument = this.m_featdefParent.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(this.m_featdefParent, this.m_pathElementXml, ciFeature);
				}
				if (xmlDocument == null)
				{
					return null;
				}
				xmlNode = xmlDocument.DocumentElement;
				if (xmlNode.Name != "Elements")
				{
					throw new ArgumentException(SPResource.GetString("RequiredFeatureElementTag", new object[]
					{
						"Elements",
						this.m_pathElementXml,
						this.m_featdefParent.Id.ToString()
					}));
				}
			}
			else
			{
				xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.elementXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				xmlNode = xmlDocument.DocumentElement;
				if (xmlNode.Name != "Elements")
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892564847U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, null, typeof(ArgumentException), "RequiredCustomActionElementTag", new object[] { "Elements" });
				}
			}
			return xmlNode.ChildNodes;
		}

		// Token: 0x0600594E RID: 22862 RVA: 0x002AF4F4 File Offset: 0x002AD6F4
		internal void GetElementNodes(CultureInfo ciFeature, out XmlNodeList nodesList, out XmlNodeList nodesListUnlocalized)
		{
			XmlDocument xmlDocument = this.m_featdefParent.SPFeatureDefinitionContext.LoadFileAsXmlDocument(this.m_featdefParent, this.m_pathElementXml);
			XmlDocument xmlDocument2 = this.m_featdefParent.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(this.m_featdefParent, this.m_pathElementXml, ciFeature);
			if (xmlDocument2 == null || xmlDocument == null)
			{
				nodesList = null;
				nodesListUnlocalized = null;
				return;
			}
			XmlNode documentElement = xmlDocument2.DocumentElement;
			XmlNode documentElement2 = xmlDocument.DocumentElement;
			if (documentElement2.Name != "Elements")
			{
				throw new ArgumentException(SPResource.GetString("RequiredFeatureElementTag", new object[]
				{
					"Elements",
					this.m_pathElementXml,
					this.m_featdefParent.Id.ToString()
				}));
			}
			nodesList = documentElement.ChildNodes;
			nodesListUnlocalized = documentElement2.ChildNodes;
		}

		// Token: 0x0600594F RID: 22863 RVA: 0x002AF5CC File Offset: 0x002AD7CC
		internal void ValidateDefinition(string pathToFeatureAndElementManifestXsdFile)
		{
			try
			{
				XmlTextReader xmlTextReader = this.m_featdefParent.SPFeatureDefinitionContext.LoadFileAsXmlTextReader(this.m_featdefParent, this.m_pathElementXml);
				SPUtility.XsdValidateXml(xmlTextReader, this.m_pathElementXml, pathToFeatureAndElementManifestXsdFile, "Elements", new ValidationEventHandler(this.ElementXmlValidationCallBack));
			}
			catch (XmlException ex)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "XmlExceptionForFeatureElementManifest", new object[]
				{
					this.m_pathElementXml,
					this.m_featdefParent.DisplayName,
					this.m_featdefParent.Id,
					ex.Message
				});
				throw new SPException(@string, ex);
			}
			catch (XmlSchemaException ex2)
			{
				ULS.SendTraceTag(943218994U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Schema validation failed for feature '{0}', element manifest '{1}': {2}", new object[]
				{
					this.m_featdefParent.Id,
					this.m_pathElementXml,
					ex2.ToString()
				}) });
				throw;
			}
		}

		// Token: 0x06005950 RID: 22864 RVA: 0x002AF6F8 File Offset: 0x002AD8F8
		private void ElementXmlValidationCallBack(object sender, ValidationEventArgs evtargs)
		{
			XmlSchemaException exception = evtargs.Exception;
			string text;
			if (exception != null)
			{
				text = SPResource.GetString("FeatureFailedValidationWithDetails", new object[]
				{
					this.m_featdefParent.Id,
					this.m_pathElementXml,
					exception.LineNumber,
					exception.LinePosition
				}) + ":\n" + evtargs.Message;
			}
			else
			{
				text = SPResource.GetString("FeatureFailedValidation", new object[]
				{
					this.m_featdefParent.Id,
					this.m_pathElementXml
				}) + ":\n" + evtargs.Message;
			}
			ULSEvent.eventULS6595.Send(text);
			throw new XmlSchemaException(text, exception);
		}

		// Token: 0x04003630 RID: 13872
		internal const string c_tagElements = "Elements";

		// Token: 0x04003631 RID: 13873
		private string elementXml;

		// Token: 0x04003632 RID: 13874
		private string m_pathElementXml;

		// Token: 0x04003633 RID: 13875
		private SPFeatureDefinition m_featdefParent;

		// Token: 0x04003634 RID: 13876
		private SPElementManifestOperation m_operation;
	}
}
