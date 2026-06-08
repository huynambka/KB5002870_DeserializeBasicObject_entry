using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Design;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.ServiceModel.Description;
using System.Text;
using System.Web.Services.Description;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class MetadataSetAssemblyGenerator
{
	private const string TokenReplacedAtCompileTime = "???__BusinessData.SystemSpecific.Wcf_TemporaryToken__???";

	private Configuration configuration;

	private MetadataSet proxyMetadataSet;

	private string proxyNamespaceName;

	private string proxyAssemblyName;

	private WcfSerializerMode wcfSerializerMode;

	private object syncRoot = new object();

	private string base64EncodedWsdl;

	private Assembly assembly;

	private string source;

	private CodeCompileUnit proxyCodeCompileUnit;

	private CodeDomProvider codeDomProvider;

	private bool referKnownTypes;

	private int maxMetadataSizeLimit;

	private static Type BdcClientBaseType = typeof(BdcClientBase<>);

	private static Type ClientBaseType = typeof(ClientBase<>);

	private static Type IFieldAccessorType = typeof(IFieldAccessor);

	private static Assembly[] WellKnownAssemblies = new Assembly[2]
	{
		typeof(TimeSpan).Assembly,
		typeof(DataSet).Assembly
	};

	public MetadataSetAssemblyGenerator(Configuration machineConfiguration, MetadataSet metadataSet, WcfSerializerMode serializerMode, string namespaceName, string assemblyName, bool referenceKnownTypes, int maxMetadataSize = 0)
	{
		configuration = machineConfiguration;
		proxyMetadataSet = metadataSet;
		wcfSerializerMode = serializerMode;
		proxyNamespaceName = namespaceName;
		proxyAssemblyName = assemblyName;
		referKnownTypes = referenceKnownTypes;
		maxMetadataSizeLimit = maxMetadataSize;
	}

	public Assembly Generate(bool generateFieldAccessor, out string sourceCode)
	{
		if (assembly == null)
		{
			lock (syncRoot)
			{
				if (assembly == null)
				{
					GenerateInternal(generateFieldAccessor);
				}
			}
		}
		sourceCode = source;
		return assembly;
	}

	private Assembly GenerateInternal(bool generateFieldAccessor)
	{
		ULS.SendTraceTag(1664692273u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Generating Base64 Encoded WSDL.");
		GenerateBase64EncodedWsdl();
		ULS.SendTraceTag(1630892915u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Trying to generate Assembly for MetadataSet, proxyNamespaceName : {0}, assemblyName : {1}", proxyNamespaceName, proxyAssemblyName);
		PrepareCodeCompileUnit(generateFieldAccessor);
		ULS.SendTraceTag(1664692274u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Base64 encoded WSDL generated, Compiling code.");
		CompilerParameters compilerParameters = new CompilerParameters();
		compilerParameters.GenerateInMemory = false;
		compilerParameters.CompilerOptions = "/optimize";
		compilerParameters.OutputAssembly = proxyAssemblyName;
		CompilerResults compilerResults = CodeCompile(compilerParameters);
		ULS.SendTraceTag(1664692275u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Compiling proxy was success, will retrieve the assembly.");
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			assembly = compilerResults.CompiledAssembly;
		});
		return assembly;
	}

	private void PrepareCodeCompileUnit(bool generateFieldAccessor)
	{
		proxyCodeCompileUnit = new CodeCompileUnit();
		StringCollection referencedAssemblies = proxyCodeCompileUnit.ReferencedAssemblies;
		referencedAssemblies.AddRange(new string[5] { "System.dll", "System.Data.dll", "System.Xml.dll", "System.Web.Services.dll", "System.EnterpriseServices.dll" });
		codeDomProvider = CodeDomProvider.CreateProvider("CSharp");
		WsdlImporter wsdlImporter = CreateWsdlImporter();
		ServiceContractGenerator serviceContractGenerator = new ServiceContractGenerator(proxyCodeCompileUnit, configuration);
		serviceContractGenerator.NamespaceMappings.Add("*", proxyNamespaceName);
		XsdDataContractImporter value = CreateDataContractImporter();
		wsdlImporter.State.Add(typeof(XsdDataContractImporter), value);
		XmlSerializerImportOptions value2 = CreateXmlSerializerImportOptions();
		wsdlImporter.State.Add(typeof(XmlSerializerImportOptions), value2);
		ServiceEndpointCollection serviceEndpointCollection = wsdlImporter.ImportAllEndpoints();
		foreach (ServiceEndpoint item in serviceEndpointCollection)
		{
			ContractDescription contract = item.Contract;
			serviceContractGenerator.GenerateServiceContractType(contract);
			serviceContractGenerator.GenerateServiceEndpoint(item, out var _);
		}
		for (int i = 0; i < referencedAssemblies.Count; i++)
		{
			switch (referencedAssemblies[i])
			{
			case "System.Runtime.Serialization.dll":
				referencedAssemblies[i] = typeof(IExtensibleDataObject).Assembly.Location;
				break;
			case "System.ServiceModel.dll":
				referencedAssemblies[i] = typeof(ClientBase<object>).Assembly.Location;
				break;
			}
		}
		referencedAssemblies.Add(BdcClientBaseType.Assembly.Location);
		foreach (CodeNamespace @namespace in proxyCodeCompileUnit.Namespaces)
		{
			foreach (CodeTypeDeclaration type in @namespace.Types)
			{
				if (!type.IsClass)
				{
					continue;
				}
				List<CodeAttributeDeclaration> list = new List<CodeAttributeDeclaration>();
				foreach (CodeAttributeDeclaration customAttribute in type.CustomAttributes)
				{
					string baseType = customAttribute.AttributeType.BaseType;
					if (baseType == "System.Diagnostics.DebuggerStepThroughAttribute" || baseType == "System.CodeDom.Compiler.GeneratedCodeAttribute")
					{
						list.Add(customAttribute);
					}
				}
				foreach (CodeAttributeDeclaration item2 in list)
				{
					type.CustomAttributes.Remove(item2);
				}
				if (type.BaseTypes == null)
				{
					continue;
				}
				for (int j = 0; j < type.BaseTypes.Count; j++)
				{
					if (type.BaseTypes[j].BaseType == null || (string.CompareOrdinal(type.BaseTypes[j].BaseType, ClientBaseType.FullName) != 0 && string.CompareOrdinal(type.BaseTypes[j].BaseType, ClientBaseType.Name) != 0))
					{
						continue;
					}
					CodeTypeReferenceCollection typeArguments = type.BaseTypes[j].TypeArguments;
					if (typeArguments != null)
					{
						CodeTypeReference[] array = new CodeTypeReference[typeArguments.Count];
						for (int k = 0; k < typeArguments.Count; k++)
						{
							array[k] = typeArguments[k];
						}
						type.BaseTypes[j] = new CodeTypeReference(BdcClientBaseType.FullName, array);
					}
				}
			}
		}
		if (!generateFieldAccessor)
		{
			return;
		}
		foreach (CodeNamespace namespace2 in proxyCodeCompileUnit.Namespaces)
		{
			FieldAccessorModifier fieldAccessorModifier = new FieldAccessorModifier(namespace2);
			fieldAccessorModifier.Modify();
		}
	}

	private CompilerResults CodeCompile(CompilerParameters compilerParameters)
	{
		CompilerResults compilerResults = null;
		CodeNamespace embeddedWsdlCode = GetEmbeddedWsdlCode(insertToken: true);
		proxyCodeCompileUnit.Namespaces.Add(embeddedWsdlCode);
		string text = null;
		using (TextWriter textWriter = new StringWriter(new StringBuilder(base64EncodedWsdl.Length * 2), CultureInfo.InvariantCulture))
		{
			CodeGeneratorOptions options = new CodeGeneratorOptions();
			codeDomProvider.GenerateCodeFromCompileUnit(proxyCodeCompileUnit, textWriter, options);
			text = textWriter.ToString();
			text = text.Replace("???__BusinessData.SystemSpecific.Wcf_TemporaryToken__???", base64EncodedWsdl);
		}
		string[] array = new string[proxyCodeCompileUnit.ReferencedAssemblies.Count];
		proxyCodeCompileUnit.ReferencedAssemblies.CopyTo(array, 0);
		compilerParameters.ReferencedAssemblies.AddRange(array);
		compilerParameters.ReferencedAssemblies.Add(IFieldAccessorType.Assembly.Location);
		compilerResults = codeDomProvider.CompileAssemblyFromSource(compilerParameters, text);
		source = text;
		if (compilerResults.Errors.Count > 0)
		{
			foreach (CompilerError error in compilerResults.Errors)
			{
				ULS.SendTraceTag(1664692276u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error during Windows Communication Foundation Proxy compile: {0} ", error.ToString());
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs2"));
		}
		return compilerResults;
	}

	private void GenerateBase64EncodedWsdl()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using XmlWriter writer = new XmlTextWriter(stringWriter);
		proxyMetadataSet.WriteTo(writer);
		string text = stringWriter.ToString();
		if (maxMetadataSizeLimit > 0 && text.Length * 2 > maxMetadataSizeLimit)
		{
			throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxMetadataSizeExceededError"), new object[1] { maxMetadataSizeLimit }));
		}
		base64EncodedWsdl = Convert.ToBase64String(Encoding.Unicode.GetBytes(text));
	}

	private CodeNamespace GetEmbeddedWsdlCode(bool insertToken)
	{
		CodeNamespace codeNamespace = new CodeNamespace(WcfProxyGenerator.GetAssemblyEmbeddedNamespace(proxyNamespaceName));
		CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("WsdlMetadataImport");
		CodeTypeMemberCollection members = codeTypeDeclaration.Members;
		CodeMemberField codeMemberField = new CodeMemberField(typeof(string), "wsdlString");
		codeMemberField.Attributes = (MemberAttributes)24581;
		if (insertToken)
		{
			codeMemberField.InitExpression = new CodePrimitiveExpression("???__BusinessData.SystemSpecific.Wcf_TemporaryToken__???");
		}
		else
		{
			codeMemberField.InitExpression = new CodePrimitiveExpression(base64EncodedWsdl);
		}
		members.Add(codeMemberField);
		codeNamespace.Types.Add(codeTypeDeclaration);
		return codeNamespace;
	}

	private XsdDataContractImporter CreateDataContractImporter()
	{
		XsdDataContractImporter xsdDataContractImporter = new XsdDataContractImporter(proxyCodeCompileUnit);
		ImportOptions importOptions = new ImportOptions();
		importOptions.GenerateSerializable = true;
		importOptions.GenerateInternal = false;
		importOptions.EnableDataBinding = false;
		importOptions.ImportXmlType = false;
		importOptions.Namespaces.Add("*", proxyNamespaceName);
		if (referKnownTypes)
		{
			Assembly[] wellKnownAssemblies = WellKnownAssemblies;
			foreach (Assembly assembly in wellKnownAssemblies)
			{
				Type[] types = assembly.GetTypes();
				Type[] array = types;
				foreach (Type type in array)
				{
					if ((type.IsPublic || type.IsNestedPublic) && SPUtility.IsAllowedWCFWellKnownAssemblyType(type))
					{
						importOptions.ReferencedTypes.Add(type);
					}
				}
			}
		}
		xsdDataContractImporter.Options = importOptions;
		return xsdDataContractImporter;
	}

	private XmlSerializerImportOptions CreateXmlSerializerImportOptions()
	{
		XmlSerializerImportOptions xmlSerializerImportOptions = new XmlSerializerImportOptions(proxyCodeCompileUnit);
		xmlSerializerImportOptions.WebReferenceOptions = new WebReferenceOptions();
		xmlSerializerImportOptions.WebReferenceOptions.CodeGenerationOptions = CodeGenerationOptions.GenerateProperties | CodeGenerationOptions.GenerateOrder;
		xmlSerializerImportOptions.WebReferenceOptions.SchemaImporterExtensions.Add(typeof(TypedDataSetSchemaImporterExtension).AssemblyQualifiedName);
		xmlSerializerImportOptions.WebReferenceOptions.SchemaImporterExtensions.Add(typeof(DataSetSchemaImporterExtension).AssemblyQualifiedName);
		xmlSerializerImportOptions.ClrNamespace = proxyNamespaceName;
		return xmlSerializerImportOptions;
	}

	private WsdlImporter CreateWsdlImporter()
	{
		ULS.SendTraceTag(1664562033u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using WcfSerialzerMode {0} to generate wcf proxy.", wcfSerializerMode.ToString());
		WsdlImporter wsdlImporter = null;
		if (wcfSerializerMode == WcfSerializerMode.Default)
		{
			return new WsdlImporter(proxyMetadataSet);
		}
		ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(configuration);
		Collection<IWsdlImportExtension> wsdlImportExtensions = sectionGroup.Client.Metadata.LoadWsdlImportExtensions();
		Collection<IPolicyImportExtension> policyImportExtensions = sectionGroup.Client.Metadata.LoadPolicyImportExtensions();
		if (wcfSerializerMode == WcfSerializerMode.XmlSerializer)
		{
			RemoveExentsion(typeof(DataContractSerializerMessageContractImporter), wsdlImportExtensions);
		}
		else
		{
			RemoveExentsion(typeof(XmlSerializerMessageContractImporter), wsdlImportExtensions);
		}
		return new WsdlImporter(proxyMetadataSet, policyImportExtensions, wsdlImportExtensions);
	}

	private static void RemoveExentsion(Type extensionType, Collection<IWsdlImportExtension> wsdlImportExtensions)
	{
		for (int i = 0; i < wsdlImportExtensions.Count; i++)
		{
			if (wsdlImportExtensions[i].GetType() == extensionType)
			{
				wsdlImportExtensions.RemoveAt(i);
			}
		}
	}
}
