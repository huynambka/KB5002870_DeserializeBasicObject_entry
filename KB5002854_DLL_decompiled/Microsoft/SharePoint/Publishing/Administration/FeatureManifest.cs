using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Administration;

internal class FeatureManifest
{
	private HashSet<Guid> webScopedFeatures;

	private HashSet<Guid> siteScopedFeatures;

	private static FeatureManifest featureManifestInstance = null;

	private static object lockObj = new object();

	private FeatureManifest()
	{
	}

	public static FeatureManifest GetInstance()
	{
		if (featureManifestInstance == null)
		{
			lock (lockObj)
			{
				if (featureManifestInstance == null)
				{
					featureManifestInstance = new FeatureManifest();
					string fileName = SPUtility.GetVersionedGenericSetupPath("Template\\Layouts\\", SPUtility.ContextCompatibilityLevel) + ContentDeploymentSourceConstants.FeatureListFileName;
					featureManifestInstance.LoadFeatureManifest(fileName);
				}
			}
		}
		return featureManifestInstance;
	}

	private void LoadFeatureManifest(string fileName)
	{
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		XmlTextReader xmlTextReader = null;
		try
		{
			webScopedFeatures = new HashSet<Guid>();
			siteScopedFeatures = new HashSet<Guid>();
			xmlTextReader = new XmlTextReader(fileName);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				XmlNodeType nodeType = xmlTextReader.NodeType;
				if (nodeType != XmlNodeType.Element || !(xmlTextReader.Name == ContentDeploymentSourceConstants.Feature) || !xmlTextReader.HasAttributes)
				{
					continue;
				}
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				xmlTextReader.MoveToFirstAttribute();
				for (int i = 0; i < xmlTextReader.AttributeCount; i = checked(i + 1))
				{
					if (string.Compare(xmlTextReader.Name, ContentDeploymentSourceConstants.Id, StringComparison.OrdinalIgnoreCase) == 0)
					{
						text = xmlTextReader.Value;
					}
					else if (string.Compare(xmlTextReader.Name, ContentDeploymentSourceConstants.EnableContentDeployment, StringComparison.OrdinalIgnoreCase) == 0)
					{
						text2 = xmlTextReader.Value;
					}
					else if (string.Compare(xmlTextReader.Name, ContentDeploymentSourceConstants.Scope, StringComparison.OrdinalIgnoreCase) == 0)
					{
						text3 = xmlTextReader.Value;
					}
					xmlTextReader.MoveToNextAttribute();
				}
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					bool flag = false;
					if (!Guid.TryParse(text, out var result))
					{
						result = Guid.Empty;
					}
					if (!bool.TryParse(text2, out var result2))
					{
						result2 = false;
					}
					if (result == Guid.Empty)
					{
						ULS.SendTraceTag(1900896u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.High, "FeatureManifest.LoadFeatureManifest: Ignoring entry with Invalid Feaure Guid : {0}", text);
						continue;
					}
					if (string.Compare(text3, ContentDeploymentSourceConstants.WebScope, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
					}
					else
					{
						if (string.Compare(text3, ContentDeploymentSourceConstants.SiteScope, StringComparison.OrdinalIgnoreCase) != 0)
						{
							ULS.SendTraceTag(1900897u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.High, "FeatureManifest.LoadFeatureManifest: Ignoring entry with Invalid Scope : {0}", text3);
							continue;
						}
						flag = false;
					}
					if (flag)
					{
						webScopedFeatures.Add(result);
					}
					else
					{
						siteScopedFeatures.Add(result);
					}
				}
				else
				{
					ULS.SendTraceTag(1900898u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.High, "FeatureManifest.LoadFeatureManifest: Ignoring entry with invalid data. FeatureId:{0} Scope:{1} EnableContentDeployment:{2}", text, text3, text2);
				}
				xmlTextReader.MoveToElement();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1900899u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "FeatureManifest.LoadFeatureManifest: Exception when loading Feature Manifest : {0}", ex.ToString());
			throw new SPException(Resources.GetString("CDErrorLoadingFeatureManifest"));
		}
		finally
		{
			xmlTextReader?.Close();
		}
	}

	public bool ContainsFeature(Guid featureId, bool webScope)
	{
		if (webScope)
		{
			return webScopedFeatures.Contains(featureId);
		}
		return siteScopedFeatures.Contains(featureId);
	}
}
