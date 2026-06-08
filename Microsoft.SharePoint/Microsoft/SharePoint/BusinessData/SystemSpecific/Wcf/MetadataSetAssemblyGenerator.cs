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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B4 RID: 14260
	internal class MetadataSetAssemblyGenerator
	{
		// Token: 0x06021038 RID: 135224 RVA: 0x00B72F6C File Offset: 0x00B7116C
		public MetadataSetAssemblyGenerator(Configuration machineConfiguration, MetadataSet metadataSet, WcfSerializerMode serializerMode, string namespaceName, string assemblyName, bool referenceKnownTypes, int maxMetadataSize = 0)
		{
			this.configuration = machineConfiguration;
			this.proxyMetadataSet = metadataSet;
			this.wcfSerializerMode = serializerMode;
			this.proxyNamespaceName = namespaceName;
			this.proxyAssemblyName = assemblyName;
			this.referKnownTypes = referenceKnownTypes;
			this.maxMetadataSizeLimit = maxMetadataSize;
		}

		// Token: 0x06021039 RID: 135225 RVA: 0x00B72FC0 File Offset: 0x00B711C0
		public Assembly Generate(bool generateFieldAccessor, out string sourceCode)
		{
			if (this.assembly == null)
			{
				lock (this.syncRoot)
				{
					if (this.assembly == null)
					{
						this.GenerateInternal(generateFieldAccessor);
					}
				}
			}
			sourceCode = this.source;
			return this.assembly;
		}

		// Token: 0x0602103A RID: 135226 RVA: 0x00B7304C File Offset: 0x00B7124C
		private Assembly GenerateInternal(bool generateFieldAccessor)
		{
			ULS.SendTraceTag(1664692273U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Generating Base64 Encoded WSDL.");
			this.GenerateBase64EncodedWsdl();
			ULS.SendTraceTag(1630892915U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Trying to generate Assembly for MetadataSet, proxyNamespaceName : {0}, assemblyName : {1}", new object[] { this.proxyNamespaceName, this.proxyAssemblyName });
			this.PrepareCodeCompileUnit(generateFieldAccessor);
			ULS.SendTraceTag(1664692274U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Base64 encoded WSDL generated, Compiling code.");
			CompilerResults compilerResults = this.CodeCompile(new CompilerParameters
			{
				GenerateInMemory = false,
				CompilerOptions = "/optimize",
				OutputAssembly = this.proxyAssemblyName
			});
			ULS.SendTraceTag(1664692275U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Compiling proxy was success, will retrieve the assembly.");
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				this.assembly = compilerResults.CompiledAssembly;
			});
			return this.assembly;
		}

		// Token: 0x0602103B RID: 135227 RVA: 0x00B73130 File Offset: 0x00B71330
		private void PrepareCodeCompileUnit(bool generateFieldAccessor)
		{
			this.proxyCodeCompileUnit = new CodeCompileUnit();
			StringCollection referencedAssemblies = this.proxyCodeCompileUnit.ReferencedAssemblies;
			referencedAssemblies.AddRange(new string[] { "System.dll", "System.Data.dll", "System.Xml.dll", "System.Web.Services.dll", "System.EnterpriseServices.dll" });
			this.codeDomProvider = CodeDomProvider.CreateProvider("CSharp");
			WsdlImporter wsdlImporter = this.CreateWsdlImporter();
			ServiceContractGenerator serviceContractGenerator = new ServiceContractGenerator(this.proxyCodeCompileUnit, this.configuration);
			serviceContractGenerator.NamespaceMappings.Add("*", this.proxyNamespaceName);
			XsdDataContractImporter xsdDataContractImporter = this.CreateDataContractImporter();
			wsdlImporter.State.Add(typeof(XsdDataContractImporter), xsdDataContractImporter);
			XmlSerializerImportOptions xmlSerializerImportOptions = this.CreateXmlSerializerImportOptions();
			wsdlImporter.State.Add(typeof(XmlSerializerImportOptions), xmlSerializerImportOptions);
			ServiceEndpointCollection serviceEndpointCollection = wsdlImporter.ImportAllEndpoints();
			foreach (ServiceEndpoint serviceEndpoint in serviceEndpointCollection)
			{
				ContractDescription contract = serviceEndpoint.Contract;
				serviceContractGenerator.GenerateServiceContractType(contract);
				ChannelEndpointElement channelEndpointElement;
				serviceContractGenerator.GenerateServiceEndpoint(serviceEndpoint, out channelEndpointElement);
			}
			for (int i = 0; i < referencedAssemblies.Count; i++)
			{
				string text = referencedAssemblies[i];
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "System.Runtime.Serialization.dll"))
					{
						if (text2 == "System.ServiceModel.dll")
						{
							referencedAssemblies[i] = typeof(ClientBase<object>).Assembly.Location;
						}
					}
					else
					{
						referencedAssemblies[i] = typeof(IExtensibleDataObject).Assembly.Location;
					}
				}
			}
			referencedAssemblies.Add(MetadataSetAssemblyGenerator.BdcClientBaseType.Assembly.Location);
			foreach (object obj in this.proxyCodeCompileUnit.Namespaces)
			{
				CodeNamespace codeNamespace = (CodeNamespace)obj;
				foreach (object obj2 in codeNamespace.Types)
				{
					CodeTypeDeclaration codeTypeDeclaration = (CodeTypeDeclaration)obj2;
					if (codeTypeDeclaration.IsClass)
					{
						List<CodeAttributeDeclaration> list = new List<CodeAttributeDeclaration>();
						foreach (object obj3 in codeTypeDeclaration.CustomAttributes)
						{
							CodeAttributeDeclaration codeAttributeDeclaration = (CodeAttributeDeclaration)obj3;
							string baseType = codeAttributeDeclaration.AttributeType.BaseType;
							if (baseType == "System.Diagnostics.DebuggerStepThroughAttribute" || baseType == "System.CodeDom.Compiler.GeneratedCodeAttribute")
							{
								list.Add(codeAttributeDeclaration);
							}
						}
						foreach (CodeAttributeDeclaration codeAttributeDeclaration2 in list)
						{
							codeTypeDeclaration.CustomAttributes.Remove(codeAttributeDeclaration2);
						}
						if (codeTypeDeclaration.BaseTypes != null)
						{
							for (int j = 0; j < codeTypeDeclaration.BaseTypes.Count; j++)
							{
								if (codeTypeDeclaration.BaseTypes[j].BaseType != null && (string.CompareOrdinal(codeTypeDeclaration.BaseTypes[j].BaseType, MetadataSetAssemblyGenerator.ClientBaseType.FullName) == 0 || string.CompareOrdinal(codeTypeDeclaration.BaseTypes[j].BaseType, MetadataSetAssemblyGenerator.ClientBaseType.Name) == 0))
								{
									CodeTypeReferenceCollection typeArguments = codeTypeDeclaration.BaseTypes[j].TypeArguments;
									if (typeArguments != null)
									{
										CodeTypeReference[] array = new CodeTypeReference[typeArguments.Count];
										for (int k = 0; k < typeArguments.Count; k++)
										{
											array[k] = typeArguments[k];
										}
										codeTypeDeclaration.BaseTypes[j] = new CodeTypeReference(MetadataSetAssemblyGenerator.BdcClientBaseType.FullName, array);
									}
								}
							}
						}
					}
				}
			}
			if (generateFieldAccessor)
			{
				foreach (object obj4 in this.proxyCodeCompileUnit.Namespaces)
				{
					CodeNamespace codeNamespace2 = (CodeNamespace)obj4;
					FieldAccessorModifier fieldAccessorModifier = new FieldAccessorModifier(codeNamespace2);
					fieldAccessorModifier.Modify();
				}
			}
		}

		// Token: 0x0602103C RID: 135228 RVA: 0x00B7361C File Offset: 0x00B7181C
		private CompilerResults CodeCompile(CompilerParameters compilerParameters)
		{
			CodeNamespace embeddedWsdlCode = this.GetEmbeddedWsdlCode(true);
			this.proxyCodeCompileUnit.Namespaces.Add(embeddedWsdlCode);
			string text = null;
			using (TextWriter textWriter = new StringWriter(new StringBuilder(this.base64EncodedWsdl.Length * 2), CultureInfo.InvariantCulture))
			{
				CodeGeneratorOptions codeGeneratorOptions = new CodeGeneratorOptions();
				this.codeDomProvider.GenerateCodeFromCompileUnit(this.proxyCodeCompileUnit, textWriter, codeGeneratorOptions);
				text = textWriter.ToString();
				text = text.Replace("???__BusinessData.SystemSpecific.Wcf_TemporaryToken__???", this.base64EncodedWsdl);
			}
			string[] array = new string[this.proxyCodeCompileUnit.ReferencedAssemblies.Count];
			this.proxyCodeCompileUnit.ReferencedAssemblies.CopyTo(array, 0);
			compilerParameters.ReferencedAssemblies.AddRange(array);
			compilerParameters.ReferencedAssemblies.Add(MetadataSetAssemblyGenerator.IFieldAccessorType.Assembly.Location);
			CompilerResults compilerResults = this.codeDomProvider.CompileAssemblyFromSource(compilerParameters, new string[] { text });
			this.source = text;
			if (compilerResults.Errors.Count > 0)
			{
				foreach (object obj in compilerResults.Errors)
				{
					CompilerError compilerError = (CompilerError)obj;
					ULS.SendTraceTag(1664692276U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error during Windows Communication Foundation Proxy compile: {0} ", new object[] { compilerError.ToString() });
				}
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs2"));
			}
			return compilerResults;
		}

		// Token: 0x0602103D RID: 135229 RVA: 0x00B737C4 File Offset: 0x00B719C4
		private void GenerateBase64EncodedWsdl()
		{
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (XmlWriter xmlWriter = new XmlTextWriter(stringWriter))
				{
					this.proxyMetadataSet.WriteTo(xmlWriter);
					string text = stringWriter.ToString();
					if (this.maxMetadataSizeLimit > 0 && text.Length * 2 > this.maxMetadataSizeLimit)
					{
						throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxMetadataSizeExceededError"), new object[] { this.maxMetadataSizeLimit }));
					}
					this.base64EncodedWsdl = Convert.ToBase64String(Encoding.Unicode.GetBytes(text));
				}
			}
		}

		// Token: 0x0602103E RID: 135230 RVA: 0x00B73890 File Offset: 0x00B71A90
		private CodeNamespace GetEmbeddedWsdlCode(bool insertToken)
		{
			CodeNamespace codeNamespace = new CodeNamespace(WcfProxyGenerator.GetAssemblyEmbeddedNamespace(this.proxyNamespaceName));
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
				codeMemberField.InitExpression = new CodePrimitiveExpression(this.base64EncodedWsdl);
			}
			members.Add(codeMemberField);
			codeNamespace.Types.Add(codeTypeDeclaration);
			return codeNamespace;
		}

		// Token: 0x0602103F RID: 135231 RVA: 0x00B7391C File Offset: 0x00B71B1C
		private XsdDataContractImporter CreateDataContractImporter()
		{
			XsdDataContractImporter xsdDataContractImporter = new XsdDataContractImporter(this.proxyCodeCompileUnit);
			ImportOptions importOptions = new ImportOptions();
			importOptions.GenerateSerializable = true;
			importOptions.GenerateInternal = false;
			importOptions.EnableDataBinding = false;
			importOptions.ImportXmlType = false;
			importOptions.Namespaces.Add("*", this.proxyNamespaceName);
			if (this.referKnownTypes)
			{
				foreach (Assembly assembly in MetadataSetAssemblyGenerator.WellKnownAssemblies)
				{
					Type[] types = assembly.GetTypes();
					foreach (Type type in types)
					{
						if ((type.IsPublic || type.IsNestedPublic) && SPUtility.IsAllowedWCFWellKnownAssemblyType(type, 0))
						{
							importOptions.ReferencedTypes.Add(type);
						}
					}
				}
			}
			xsdDataContractImporter.Options = importOptions;
			return xsdDataContractImporter;
		}

		// Token: 0x06021040 RID: 135232 RVA: 0x00B739EC File Offset: 0x00B71BEC
		private XmlSerializerImportOptions CreateXmlSerializerImportOptions()
		{
			return new XmlSerializerImportOptions(this.proxyCodeCompileUnit)
			{
				WebReferenceOptions = new WebReferenceOptions(),
				WebReferenceOptions = 
				{
					CodeGenerationOptions = (CodeGenerationOptions.GenerateProperties | CodeGenerationOptions.GenerateOrder),
					SchemaImporterExtensions = 
					{
						typeof(TypedDataSetSchemaImporterExtension).AssemblyQualifiedName,
						typeof(DataSetSchemaImporterExtension).AssemblyQualifiedName
					}
				},
				ClrNamespace = this.proxyNamespaceName
			};
		}

		// Token: 0x06021041 RID: 135233 RVA: 0x00B73A6C File Offset: 0x00B71C6C
		private WsdlImporter CreateWsdlImporter()
		{
			ULS.SendTraceTag(1664562033U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using WcfSerialzerMode {0} to generate wcf proxy.", new object[] { this.wcfSerializerMode.ToString() });
			WsdlImporter wsdlImporter;
			if (this.wcfSerializerMode == WcfSerializerMode.Default)
			{
				wsdlImporter = new WsdlImporter(this.proxyMetadataSet);
			}
			else
			{
				ServiceModelSectionGroup sectionGroup = ServiceModelSectionGroup.GetSectionGroup(this.configuration);
				Collection<IWsdlImportExtension> collection = sectionGroup.Client.Metadata.LoadWsdlImportExtensions();
				Collection<IPolicyImportExtension> collection2 = sectionGroup.Client.Metadata.LoadPolicyImportExtensions();
				if (this.wcfSerializerMode == WcfSerializerMode.XmlSerializer)
				{
					MetadataSetAssemblyGenerator.RemoveExentsion(typeof(DataContractSerializerMessageContractImporter), collection);
				}
				else
				{
					MetadataSetAssemblyGenerator.RemoveExentsion(typeof(XmlSerializerMessageContractImporter), collection);
				}
				wsdlImporter = new WsdlImporter(this.proxyMetadataSet, collection2, collection);
			}
			return wsdlImporter;
		}

		// Token: 0x06021042 RID: 135234 RVA: 0x00B73B30 File Offset: 0x00B71D30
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

		// Token: 0x0401AC3D RID: 109629
		private const string TokenReplacedAtCompileTime = "???__BusinessData.SystemSpecific.Wcf_TemporaryToken__???";

		// Token: 0x0401AC3E RID: 109630
		private Configuration configuration;

		// Token: 0x0401AC3F RID: 109631
		private MetadataSet proxyMetadataSet;

		// Token: 0x0401AC40 RID: 109632
		private string proxyNamespaceName;

		// Token: 0x0401AC41 RID: 109633
		private string proxyAssemblyName;

		// Token: 0x0401AC42 RID: 109634
		private WcfSerializerMode wcfSerializerMode;

		// Token: 0x0401AC43 RID: 109635
		private object syncRoot = new object();

		// Token: 0x0401AC44 RID: 109636
		private string base64EncodedWsdl;

		// Token: 0x0401AC45 RID: 109637
		private Assembly assembly;

		// Token: 0x0401AC46 RID: 109638
		private string source;

		// Token: 0x0401AC47 RID: 109639
		private CodeCompileUnit proxyCodeCompileUnit;

		// Token: 0x0401AC48 RID: 109640
		private CodeDomProvider codeDomProvider;

		// Token: 0x0401AC49 RID: 109641
		private bool referKnownTypes;

		// Token: 0x0401AC4A RID: 109642
		private int maxMetadataSizeLimit;

		// Token: 0x0401AC4B RID: 109643
		private static Type BdcClientBaseType = typeof(BdcClientBase<>);

		// Token: 0x0401AC4C RID: 109644
		private static Type ClientBaseType = typeof(ClientBase<>);

		// Token: 0x0401AC4D RID: 109645
		private static Type IFieldAccessorType = typeof(IFieldAccessor);

		// Token: 0x0401AC4E RID: 109646
		private static Assembly[] WellKnownAssemblies = new Assembly[]
		{
			typeof(TimeSpan).Assembly,
			typeof(DataSet).Assembly
		};
	}
}
