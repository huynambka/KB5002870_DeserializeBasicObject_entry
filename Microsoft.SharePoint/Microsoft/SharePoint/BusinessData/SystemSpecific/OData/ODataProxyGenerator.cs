using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.CSharp;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200378D RID: 14221
	internal class ODataProxyGenerator : MarshalByRefObject
	{
		// Token: 0x1700A78A RID: 42890
		// (get) Token: 0x06020F48 RID: 134984 RVA: 0x00B69B7C File Offset: 0x00B67D7C
		public static ODataProxyGenerator Instance
		{
			get
			{
				return ODataProxyGenerator.instance;
			}
		}

		// Token: 0x06020F49 RID: 134985 RVA: 0x00B69BBC File Offset: 0x00B67DBC
		public virtual object[] GenerateProxyAssemblyInfo(string metadataXml)
		{
			object[] array2;
			using (new SPMonitoredScope(true, "ODataProxyGenerator.GenerateProxyAssemblyInfo - Generating OData Proxy Assembly.", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				if (string.IsNullOrEmpty(metadataXml))
				{
					throw new ArgumentNullException("metadataXml");
				}
				ULS.SendTraceTag(1115536U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GenerateProxyAssemblyInfo - Starting generation of OData Proxy.");
				string text = null;
				Assembly proxyAssembly = this.GenerateODataProxy(metadataXml, out text);
				ULS.SendTraceTag(841692U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Trying to read generated assembly's binary data from filesystem");
				FileStream fs = null;
				byte[] array = null;
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						fs = new FileStream(proxyAssembly.Location, FileMode.Open, FileAccess.Read);
					});
					array = new byte[fs.Length];
					if (fs.Length >= 2147483647L)
					{
						throw new OverflowException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs1"), new object[] { int.MaxValue }));
					}
					fs.Read(array, 0, (int)fs.Length);
				}
				finally
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						if (fs != null)
						{
							fs.Close();
						}
					});
				}
				ULS.SendTraceTag(1115537U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GenerateProxyAssemblyInfo - Completed generation of OData Proxy.");
				array2 = new object[] { array, proxyAssembly.Location, text };
			}
			return array2;
		}

		// Token: 0x06020F4A RID: 134986 RVA: 0x00B69DE0 File Offset: 0x00B67FE0
		private Assembly GenerateODataProxy(string metadataXml, out string sourceCode)
		{
			ULS.SendTraceTag(1115538U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Starting - Generation of OData Proxy Assembly.");
			sourceCode = null;
			Assembly assembly = null;
			CodeDomProvider codeDomProvider = this.CreateCSDomProvider();
			string metadataFilePath = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				metadataFilePath = this.GetODataMetadataResourceFile(metadataXml);
			});
			try
			{
				string text = metadataFilePath.Substring(metadataFilePath.LastIndexOf("\\", StringComparison.OrdinalIgnoreCase) + 1);
				sourceCode = this.GenerateODataHandlerCode(codeDomProvider, text);
				CompilerParameters compilerParameters = this.CreateCompilerParam();
				this.AddAssemblyReferences(compilerParameters);
				compilerParameters.EmbeddedResources.Add(metadataFilePath);
				CompilerResults compilerResults = codeDomProvider.CompileAssemblyFromSource(compilerParameters, new string[] { sourceCode });
				if (compilerResults.Errors.Count > 0)
				{
					string @string = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataProxyGenerator");
					ULS.SendTraceTag(1337096U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, @string);
					throw new InvalidOperationException(@string);
				}
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					assembly = compilerResults.CompiledAssembly;
				});
			}
			finally
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					if (!string.IsNullOrEmpty(metadataFilePath))
					{
						File.Delete(metadataFilePath);
					}
				});
			}
			ULS.SendTraceTag(1115539U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Finished - Generation of OData Proxy Assembly.");
			return assembly;
		}

		// Token: 0x06020F4B RID: 134987 RVA: 0x00B69F5C File Offset: 0x00B6815C
		private CodeDomProvider CreateCSDomProvider()
		{
			return new CSharpCodeProvider(new Dictionary<string, string> { { "CompilerVersion", "v4.0" } });
		}

		// Token: 0x06020F4C RID: 134988 RVA: 0x00B69F88 File Offset: 0x00B68188
		private CompilerParameters CreateCompilerParam()
		{
			return new CompilerParameters
			{
				GenerateInMemory = false,
				CompilerOptions = "/optimize",
				GenerateExecutable = false,
				OutputAssembly = null
			};
		}

		// Token: 0x06020F4D RID: 134989 RVA: 0x00B69FBC File Offset: 0x00B681BC
		private void AddAssemblyReferences(CompilerParameters compilerParameters)
		{
			string[] array = new string[] { "System.dll", "System.Core.dll", "System.Xml.dll" };
			compilerParameters.ReferencedAssemblies.AddRange(array);
		}

		// Token: 0x06020F4E RID: 134990 RVA: 0x00B69FF8 File Offset: 0x00B681F8
		private string GenerateODataHandlerCode(CodeDomProvider codeDomProvider, string metadataFileName)
		{
			CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
			CodeNamespace codeNamespace = new CodeNamespace("ODataProxyAssembly");
			codeCompileUnit.Namespaces.Add(codeNamespace);
			string[] array = new string[] { "System", "System.Collections", "System.IO", "System.Collections.Generic", "System.Reflection", "System.Xml" };
			foreach (string text in array)
			{
				codeNamespace.Imports.Add(new CodeNamespaceImport(text));
			}
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("ODataMetadataFactory");
			codeTypeDeclaration.IsClass = true;
			codeTypeDeclaration.Attributes = MemberAttributes.Public;
			codeNamespace.Types.Add(codeTypeDeclaration);
			this.AddPrivateFields(codeTypeDeclaration);
			this.AddConstructor(codeTypeDeclaration, metadataFileName);
			this.AddMetadataReaderMethod(codeTypeDeclaration);
			string text2 = string.Empty;
			using (TextWriter textWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				codeDomProvider.GenerateCodeFromCompileUnit(codeCompileUnit, textWriter, new CodeGeneratorOptions());
				text2 = textWriter.ToString();
			}
			return text2;
		}

		// Token: 0x06020F4F RID: 134991 RVA: 0x00B6A124 File Offset: 0x00B68324
		private void AddPrivateFields(CodeTypeDeclaration mainClass)
		{
			CodeMemberField codeMemberField = new CodeMemberField();
			codeMemberField.Attributes = MemberAttributes.Private;
			codeMemberField.Name = "odataMetadataResourceFileName";
			codeMemberField.Type = new CodeTypeReference("System.String");
			codeMemberField.Comments.Add(new CodeCommentStatement("Reference to the Embedded Resource File Name"));
			mainClass.Members.Add(codeMemberField);
		}

		// Token: 0x06020F50 RID: 134992 RVA: 0x00B6A180 File Offset: 0x00B68380
		private void AddConstructor(CodeTypeDeclaration mainClass, string metadataFileName)
		{
			CodeConstructor codeConstructor = new CodeConstructor();
			codeConstructor.Attributes = (MemberAttributes)24578;
			string text = string.Format(CultureInfo.InvariantCulture, "{0} = \"{1}\";", new object[] { "odataMetadataResourceFileName", metadataFileName });
			CodeSnippetStatement codeSnippetStatement = new CodeSnippetStatement(text);
			codeConstructor.Statements.Add(codeSnippetStatement);
			mainClass.Members.Add(codeConstructor);
		}

		// Token: 0x06020F51 RID: 134993 RVA: 0x00B6A1E4 File Offset: 0x00B683E4
		private void AddMetadataReaderMethod(CodeTypeDeclaration mainClass)
		{
			string text = typeof(string).ToString();
			CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
			codeMemberMethod.Name = "ReadODataMetadataXML";
			codeMemberMethod.ReturnType = new CodeTypeReference(text);
			codeMemberMethod.Attributes = (MemberAttributes)24578;
			CodeVariableDeclarationStatement codeVariableDeclarationStatement = new CodeVariableDeclarationStatement(new CodeTypeReference(text), "metadataXml", new CodePrimitiveExpression(null));
			codeMemberMethod.Statements.Add(codeVariableDeclarationStatement);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "using (Stream sr = Assembly.GetExecutingAssembly().GetManifestResourceStream({0}))", new object[] { "odataMetadataResourceFileName" }));
			stringBuilder.AppendLine("{");
			stringBuilder.AppendLine("using (StreamReader readerNew = new StreamReader(sr))");
			stringBuilder.AppendLine("{");
			stringBuilder.AppendLine("metadataXml = readerNew.ReadToEnd();");
			stringBuilder.AppendLine("}");
			stringBuilder.AppendLine("}");
			string text2 = stringBuilder.ToString();
			CodeSnippetStatement codeSnippetStatement = new CodeSnippetStatement(text2);
			codeMemberMethod.Statements.Add(codeSnippetStatement);
			CodeMethodReturnStatement codeMethodReturnStatement = new CodeMethodReturnStatement(new CodeVariableReferenceExpression("metadataXml"));
			codeMemberMethod.Statements.Add(codeMethodReturnStatement);
			mainClass.Members.Add(codeMemberMethod);
		}

		// Token: 0x06020F52 RID: 134994 RVA: 0x00B6A310 File Offset: 0x00B68510
		private string GetODataMetadataResourceFile(string metadataXml)
		{
			ULS.SendTraceTag(1115540U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetODataMetadataResourceFile : Generating the OData Metadata resource file.");
			string text = Path.GetTempFileName();
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(text))
				{
					streamWriter.Write(metadataXml);
				}
			}
			catch (Exception ex)
			{
				File.Delete(text);
				text = null;
				ULS.SendTraceTag(841694U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "ODataProxyGenerator::GetODataMetadataResourceFile : Failed in getting OData Metadata" + ex.ToString());
				throw;
			}
			ULS.SendTraceTag(1115541U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetODataMetadataResourceFile : Generated the OData Metadata resource file at {0}.", new object[] { text });
			return text;
		}

		// Token: 0x0401AB97 RID: 109463
		private const string ODataMetadataResourceFileField = "odataMetadataResourceFileName";

		// Token: 0x0401AB98 RID: 109464
		private const int MaxMetadataSizeInBytes = 50000;

		// Token: 0x0401AB99 RID: 109465
		internal const string ODataProxyNamespace = "ODataProxyAssembly";

		// Token: 0x0401AB9A RID: 109466
		internal const string ODataMetadataClassName = "ODataMetadataFactory";

		// Token: 0x0401AB9B RID: 109467
		internal const string ODataReadODataMetadataXML = "ReadODataMetadataXML";

		// Token: 0x0401AB9C RID: 109468
		internal const string ODataMetadataTypeName = "ODataProxyAssembly.ODataMetadataFactory";

		// Token: 0x0401AB9D RID: 109469
		private static ODataProxyGenerator instance = new ODataProxyGenerator();
	}
}
