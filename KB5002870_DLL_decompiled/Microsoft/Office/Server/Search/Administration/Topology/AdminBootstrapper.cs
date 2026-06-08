using System.Collections.Generic;
using System.Xml;
using Microsoft.Ceres.Common.Utils.NodeProfile;
using Microsoft.Ceres.HostController.WcfTypes;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class AdminBootstrapper
{
	internal const string SystemManagerLocationFormat = "net.tcp://{0}/{1}/{2}/Services/InvokerService";

	private static readonly List<string> AdminNodeAssemblies = new List<string>
	{
		"Microsoft.Ceres.AnalysisEngine.Engine, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.ContentEngine.Component, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.ContentEngine.Parsing.Component, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.CoreServices.Services, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.HostController.Logging, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.HostController.Repository, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.HostController.WcfClient, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.HostController.WcfTypes, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.InteractionEngine.Component, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.SearchCore.IndexController, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL",
		"Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.SearchCore.GenerationController, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL", "Microsoft.Ceres.SearchCore.Schema.SchemaCatalogProxy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c, processorArchitecture=MSIL"
	};

	private static SharePointConfigurationPersistenceLayer ConfigPersistenceLayer { get; set; }

	public static string ConstellationConfigurationName => "Constellation";

	public static NodeProfile GenerateNodeProfile(string nodeName, string systemName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NodeProfile val = new NodeProfile();
		val.AutoStart = true;
		val.BasePort = 17002;
		val.ConstellationName = systemName;
		val.LocalSystemManager = true;
		val.MemoryLimit = 0;
		val.NodeName = nodeName;
		val.RuntimeVersion = "1.0";
		val.SystemName = systemName;
		val.Stopped = true;
		NodeProfile val2 = val;
		val2.NodeProperties.Remove("Managed.Node.SystemManagerLocations");
		val2.AddDynamicAssemblies((ICollection<string>)AdminNodeAssemblies);
		return val2;
	}

	public static void PersistBootstrapConfiguration(NodeProfile profile, ConstellationTypes constellationType)
	{
		string searchServiceApplicationName = profile.NodeProperties["Managed.Node.SearchServiceApplicationName"] as string;
		string constellationName = profile.ConstellationName;
		ConfigPersistenceLayer = new SharePointConfigurationPersistenceLayer(searchServiceApplicationName, constellationName);
		ConfigPersistenceLayer.BeginTransaction();
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("cc", "Configuration", "http://schemas.microsoft.com/ceres/runtime/2009/09/configuration");
		xmlElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlElement.SetAttribute("xmlns:n", "http://schemas.microsoft.com/ceres/runtime/2010/12/core/AdminService");
		xmlElement.SetAttribute("xsi:type", "n:BasicAdminServiceConfig");
		xmlElement.SetAttribute("xmlns:im", "http://schemas.microsoft.com/ceres/config/component/coreservices/adminservice");
		XmlElement xmlElement2 = xmlDocument.CreateElement("Applications");
		xmlElement2.InnerText = "ContentTransformation/ContentEngine";
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = xmlDocument.CreateElement("Applications");
		xmlElement2.InnerText = "InteractionEngine";
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = xmlDocument.CreateElement("Applications");
		xmlElement2.InnerText = "IndexController";
		xmlElement.AppendChild(xmlElement2);
		xmlElement2 = xmlDocument.CreateElement("Applications");
		xmlElement2.InnerText = "AnalysisEngine";
		xmlElement.AppendChild(xmlElement2);
		XmlElement xmlElement3 = xmlDocument.CreateElement("NodeLocationFormatString");
		xmlElement3.InnerText = "net.tcp://{0}/{2}/{3}";
		xmlElement.AppendChild(xmlElement3);
		xmlDocument.AppendChild(xmlElement);
		string configurationName = profile.NodeName.ToLower() + ".adminservice";
		string nodeType = NodeProfileHelper.GetNodeType(profile.NodeProperties, profile.NodeName);
		ConfigPersistenceLayer.PersistConfigurationToDatabase(nodeType, 0L, configurationName, xmlDocument);
		xmlDocument = new XmlDocument();
		xmlElement = xmlDocument.CreateElement("cc", "Configuration", "http://schemas.microsoft.com/ceres/runtime/2009/09/configuration");
		xmlElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlElement.SetAttribute("xmlns:n", "http://schemas.microsoft.com/ceres/analysisengine/2011/03/AnalysisEngineAdminService");
		xmlElement.SetAttribute("xsi:type", "n:AnalysisEngineAdminServiceConfiguration");
		xmlElement.SetAttribute("xmlns:aeas", "http://schemas.microsoft.com/ceres/config/component/analysisengine/analysisengineadminservice");
		xmlDocument.AppendChild(xmlElement);
		configurationName = profile.NodeName.ToLower() + ".analysisengineadminservice";
		ConfigPersistenceLayer.PersistConfigurationToDatabase(nodeType, 0L, configurationName, xmlDocument);
		xmlDocument = new XmlDocument();
		xmlElement = xmlDocument.CreateElement("cc", "Configuration", "http://schemas.microsoft.com/ceres/runtime/2009/09/configuration");
		xmlElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlElement.SetAttribute("xmlns:n", "http://schemas.microsoft.com/ceres/contenttransformation/2009/11/ContentEngineAdminService");
		xmlElement.SetAttribute("xsi:type", "n:ContentEngineAdminServiceConfiguration");
		xmlElement.SetAttribute("xmlns:ceas", "http://schemas.microsoft.com/ceres/config/component/contentengine/contentengineadminservice");
		xmlDocument.AppendChild(xmlElement);
		configurationName = profile.NodeName.ToLower() + ".contentengineadminservice";
		ConfigPersistenceLayer.PersistConfigurationToDatabase(nodeType, 0L, configurationName, xmlDocument);
		xmlDocument = new XmlDocument();
		xmlElement = xmlDocument.CreateElement("cc", "Configuration", "http://schemas.microsoft.com/ceres/runtime/2009/09/configuration");
		xmlElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlElement.SetAttribute("xmlns:n", "http://schemas.microsoft.com/ceres/interactionengine/2010/02/InteractionEngineAdminService");
		xmlElement.SetAttribute("xsi:type", "n:InteractionEngineAdminServiceConfiguration");
		xmlElement.SetAttribute("xmlns:ieas", "http://schemas.microsoft.com/ceres/config/component/interactionengine/interactionengineadminservice");
		XmlElement xmlElement4 = xmlDocument.CreateElement("Host");
		xmlElement4.InnerText = "${Managed.Host.Name}";
		xmlElement.AppendChild(xmlElement4);
		xmlElement4 = xmlDocument.CreateElement("Port");
		xmlElement4.InnerText = "${Node.BasePort}+2";
		xmlElement.AppendChild(xmlElement4);
		xmlElement4 = xmlDocument.CreateElement("UseTransportSecurity");
		xmlElement4.InnerText = "${InteractionEngine.UseTransportSecurity}";
		xmlElement.AppendChild(xmlElement4);
		xmlDocument.AppendChild(xmlElement);
		configurationName = profile.NodeName.ToLower() + ".interactionengineadminservice";
		ConfigPersistenceLayer.PersistConfigurationToDatabase(nodeType, 0L, configurationName, xmlDocument);
		xmlDocument = new XmlDocument();
		xmlElement = xmlDocument.CreateElement("cc", "Configuration", "http://schemas.microsoft.com/ceres/runtime/2009/09/configuration");
		xmlElement.SetAttribute("xmlns:xsd", "http://www.w3.org/2001/XMLSchema");
		xmlElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlElement.SetAttribute("xmlns:pg", "http://schemas.microsoft.com/ceres/runtime/2009/09/AnalysisEngine");
		xmlElement.SetAttribute("xsi:type", "pg:AnalysisEngineConfiguration");
		xmlDocument.AppendChild(xmlElement);
		configurationName = profile.NodeName.ToLower() + ".analysisengine";
		ConfigPersistenceLayer.PersistConfigurationToDatabase(nodeType, 0L, configurationName, xmlDocument);
		ConfigPersistenceLayer.CommitTransaction();
	}

	public static void PersistBootstrapConstellation(NodeProfile profile, ConstellationTypes constellationType)
	{
		ConfigPersistenceLayer.BeginTransaction();
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("c", "constellation", "http://schemas.microsoft.com/ceres/runtime/2011/10/constellation");
		xmlElement.SetAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
		xmlElement.SetAttribute("name", profile.SystemName);
		xmlElement.SetAttribute("description", "Constellation generated by sharepoint topology");
		xmlElement.SetAttribute("admin-node-name", profile.NodeName);
		XmlElement xmlElement2 = xmlDocument.CreateElement("nodes");
		XmlElement xmlElement3 = xmlDocument.CreateElement("node");
		xmlElement3.SetAttribute("name", profile.NodeName);
		xmlElement3.SetAttribute("description", "Admin node");
		foreach (XmlNode item in CreateComponents(xmlDocument, profile.NodeName, constellationType))
		{
			xmlElement3.AppendChild(item);
		}
		xmlElement2.AppendChild(xmlElement3);
		xmlElement.AppendChild(xmlElement2);
		xmlDocument.AppendChild(xmlElement);
		string nodeType = NodeProfileHelper.GetNodeType(profile.NodeProperties, profile.NodeName);
		ConfigPersistenceLayer.PersistConfigurationToDatabase(nodeType, 0L, ConstellationConfigurationName, xmlDocument);
		ConfigPersistenceLayer.CommitTransaction();
	}

	private static IEnumerable<XmlNode> CreateComponents(XmlDocument doc, string nodeName, ConstellationTypes constellationType)
	{
		XmlElement component = doc.CreateElement("component");
		component.SetAttribute("name", nodeName + ".AdminService");
		component.SetAttribute("type", "Microsoft.Ceres.CoreServices.AdminService.AdminServiceComponent");
		component.SetAttribute("description", "Admin service component");
		yield return component;
		component = doc.CreateElement("component");
		component.SetAttribute("name", nodeName + ".ContentEngineAdminService");
		component.SetAttribute("type", "Microsoft.Ceres.ContentEngine.Component.Admin.ContentEngineAdminService");
		component.SetAttribute("description", "Content Engine Admin Service Component");
		string serviceGroup = "ContentTransformation";
		string serviceGroupFilter = "(serviceGroup=" + serviceGroup + ")";
		component.AppendChild(CreateInjector(doc, "FlowService", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "PreviewService", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "EvaluationCatalog", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "Worker", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "PropertySetService", serviceGroupFilter));
		component.AppendChild(CreateExposer(doc, "FlowNodeSetMappingService", optional: false, external: true, serviceGroup));
		yield return component;
		component = doc.CreateElement("component");
		component.SetAttribute("name", nodeName + ".InteractionengineAdminService");
		component.SetAttribute("type", "Microsoft.Ceres.InteractionEngine.Component.Admin.InteractionEngineAdminService");
		component.SetAttribute("description", "Interaction Engine Admin Service Component");
		serviceGroup = "InteractionEngine";
		serviceGroupFilter = "(serviceGroup=" + serviceGroup + ")";
		component.AppendChild(CreateInjector(doc, "FlowService", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "PreviewService", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "EvaluationCatalog", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "Worker", serviceGroupFilter));
		component.AppendChild(CreateInjector(doc, "PropertySetService", serviceGroupFilter));
		component.AppendChild(CreateExposer(doc, "FlowNodeSetMappingService", optional: false, external: true, serviceGroup));
		yield return component;
		if (SearchServiceApplication.IsAnalyticsTopology(constellationType))
		{
			component = doc.CreateElement("component");
			component.SetAttribute("name", nodeName + ".AnalysisEngineAdminService");
			component.SetAttribute("type", "Microsoft.Ceres.AnalysisEngine.Engine.Admin.AnalysisEngineAdminService");
			component.SetAttribute("description", "Analysis Engine Admin Service Component");
			serviceGroup = "AnalysisEngine";
			serviceGroupFilter = "(serviceGroup=" + serviceGroup + ")";
			component.AppendChild(CreateInjector(doc, "FlowService", serviceGroupFilter));
			component.AppendChild(CreateInjector(doc, "PreviewService", serviceGroupFilter));
			component.AppendChild(CreateInjector(doc, "EvaluationCatalog", serviceGroupFilter));
			component.AppendChild(CreateInjector(doc, "Worker", serviceGroupFilter));
			component.AppendChild(CreateInjector(doc, "PropertySetService", serviceGroupFilter));
			component.AppendChild(CreateExposer(doc, "FlowNodeSetMappingService", optional: false, external: true, serviceGroup));
			yield return component;
		}
		component = doc.CreateElement("component");
		component.SetAttribute("name", "ParsingAdmin");
		component.SetAttribute("type", "Microsoft.Ceres.ContentEngine.Parsing.Component.ParsingAdminComponent");
		component.SetAttribute("description", "Parsing Admin Service Component");
		yield return component;
		component = doc.CreateElement("component");
		component.SetAttribute("name", "IndexController1");
		component.SetAttribute("type", "Microsoft.Ceres.SearchCore.IndexController.IndexControllerComponent");
		component.SetAttribute("description", "Index controller");
		yield return component;
		component = doc.CreateElement("component");
		component.SetAttribute("name", "IndexClusterManager1");
		component.SetAttribute("type", "Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.IndexClusterManagerComponent");
		component.SetAttribute("description", "Index cluster manager");
		yield return component;
		component = doc.CreateElement("component");
		component.SetAttribute("name", "GenerationController");
		component.SetAttribute("type", "Microsoft.Ceres.SearchCore.GenerationController.GenerationControllerComponent");
		component.SetAttribute("description", "Generation controller");
		yield return component;
		component = doc.CreateElement("component");
		component.SetAttribute("name", "SchemaCatalogProxy");
		component.SetAttribute("type", "Microsoft.Ceres.SearchCore.Schema.SchemaCatalogProxy.SchemaCatalogProxyComponent");
		component.SetAttribute("description", "Schema catalog proxy");
		yield return component;
		if (SearchServiceApplication.IsAnalyticsTopology(constellationType))
		{
			component = doc.CreateElement("component");
			component.SetAttribute("name", nodeName + ".AnalysisEngine");
			component.SetAttribute("type", "Microsoft.Ceres.AnalysisEngine.Engine.AnalysisEngineComponent");
			component.SetAttribute("description", "Analysis Engine");
			yield return component;
		}
	}

	private static XmlNode CreateExposer(XmlDocument doc, string name, bool optional, bool external, string serviceGroup)
	{
		XmlElement xmlElement = doc.CreateElement("exposed");
		xmlElement.SetAttribute("exposer-name", name);
		xmlElement.SetAttribute("optional", optional.ToString().ToLower());
		xmlElement.SetAttribute("external", external.ToString().ToLower());
		xmlElement.AppendChild(CreateProperty(doc, "serviceGroup", serviceGroup));
		return xmlElement;
	}

	private static XmlNode CreateProperty(XmlDocument doc, string name, string value)
	{
		XmlElement xmlElement = doc.CreateElement("property");
		xmlElement.SetAttribute("name", name);
		xmlElement.AppendChild(doc.CreateCDataSection(value));
		return xmlElement;
	}

	private static XmlNode CreateInjector(XmlDocument doc, string name, string filter)
	{
		XmlElement xmlElement = doc.CreateElement("injected");
		xmlElement.SetAttribute("injector-name", name);
		xmlElement.InnerText = filter;
		return xmlElement;
	}
}
