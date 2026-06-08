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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataProxyGenerator : MarshalByRefObject
{
	private const string ODataMetadataResourceFileField = "odataMetadataResourceFileName";

	private const int MaxMetadataSizeInBytes = 50000;

	internal const string ODataProxyNamespace = "ODataProxyAssembly";

	internal const string ODataMetadataClassName = "ODataMetadataFactory";

	internal const string ODataReadODataMetadataXML = "ReadODataMetadataXML";

	internal const string ODataMetadataTypeName = "ODataProxyAssembly.ODataMetadataFactory";

	private static ODataProxyGenerator instance = new ODataProxyGenerator();

	public static ODataProxyGenerator Instance => instance;

	public virtual object[] GenerateProxyAssemblyInfo(string metadataXml)
	{
		using (new SPMonitoredScope(true, "ODataProxyGenerator.GenerateProxyAssemblyInfo - Generating OData Proxy Assembly.", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			if (string.IsNullOrEmpty(metadataXml))
			{
				throw new ArgumentNullException("metadataXml");
			}
			ULS.SendTraceTag(1115536u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GenerateProxyAssemblyInfo - Starting generation of OData Proxy.");
			string sourceCode = null;
			Assembly proxyAssembly = GenerateODataProxy(metadataXml, out sourceCode);
			ULS.SendTraceTag(841692u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Trying to read generated assembly's binary data from filesystem");
			FileStream fs = null;
			byte[] array = null;
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					fs = new FileStream(proxyAssembly.Location, FileMode.Open, FileAccess.Read);
				});
				array = new byte[fs.Length];
				if (fs.Length >= int.MaxValue)
				{
					throw new OverflowException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs1"), new object[1] { int.MaxValue }));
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
			ULS.SendTraceTag(1115537u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GenerateProxyAssemblyInfo - Completed generation of OData Proxy.");
			return new object[3] { array, proxyAssembly.Location, sourceCode };
		}
	}

	private Assembly GenerateODataProxy(string metadataXml, out string sourceCode)
	{
		ULS.SendTraceTag(1115538u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Starting - Generation of OData Proxy Assembly.");
		sourceCode = null;
		Assembly assembly = null;
		CodeDomProvider codeDomProvider = CreateCSDomProvider();
		string metadataFilePath = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			metadataFilePath = GetODataMetadataResourceFile(metadataXml);
		});
		try
		{
			string metadataFileName = metadataFilePath.Substring(metadataFilePath.LastIndexOf("\\", StringComparison.OrdinalIgnoreCase) + 1);
			sourceCode = GenerateODataHandlerCode(codeDomProvider, metadataFileName);
			CompilerParameters compilerParameters = CreateCompilerParam();
			AddAssemblyReferences(compilerParameters);
			compilerParameters.EmbeddedResources.Add(metadataFilePath);
			CompilerResults compilerResults = codeDomProvider.CompileAssemblyFromSource(compilerParameters, sourceCode);
			if (compilerResults.Errors.Count > 0)
			{
				string text = Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataProxyGenerator");
				ULS.SendTraceTag(1337096u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
				throw new InvalidOperationException(text);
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
		ULS.SendTraceTag(1115539u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Finished - Generation of OData Proxy Assembly.");
		return assembly;
	}

	private CodeDomProvider CreateCSDomProvider()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("CompilerVersion", "v4.0");
		return new CSharpCodeProvider(dictionary);
	}

	private CompilerParameters CreateCompilerParam()
	{
		CompilerParameters compilerParameters = new CompilerParameters();
		compilerParameters.GenerateInMemory = false;
		compilerParameters.CompilerOptions = "/optimize";
		compilerParameters.GenerateExecutable = false;
		compilerParameters.OutputAssembly = null;
		return compilerParameters;
	}

	private void AddAssemblyReferences(CompilerParameters compilerParameters)
	{
		string[] value = new string[3] { "System.dll", "System.Core.dll", "System.Xml.dll" };
		compilerParameters.ReferencedAssemblies.AddRange(value);
	}

	private string GenerateODataHandlerCode(CodeDomProvider codeDomProvider, string metadataFileName)
	{
		CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
		CodeNamespace codeNamespace = new CodeNamespace("ODataProxyAssembly");
		codeCompileUnit.Namespaces.Add(codeNamespace);
		string[] array = new string[6] { "System", "System.Collections", "System.IO", "System.Collections.Generic", "System.Reflection", "System.Xml" };
		string[] array2 = array;
		foreach (string nameSpace in array2)
		{
			codeNamespace.Imports.Add(new CodeNamespaceImport(nameSpace));
		}
		CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("ODataMetadataFactory");
		codeTypeDeclaration.IsClass = true;
		codeTypeDeclaration.Attributes = MemberAttributes.Public;
		codeNamespace.Types.Add(codeTypeDeclaration);
		AddPrivateFields(codeTypeDeclaration);
		AddConstructor(codeTypeDeclaration, metadataFileName);
		AddMetadataReaderMethod(codeTypeDeclaration);
		string empty = string.Empty;
		using TextWriter textWriter = new StringWriter(CultureInfo.InvariantCulture);
		codeDomProvider.GenerateCodeFromCompileUnit(codeCompileUnit, textWriter, new CodeGeneratorOptions());
		return textWriter.ToString();
	}

	private void AddPrivateFields(CodeTypeDeclaration mainClass)
	{
		CodeMemberField codeMemberField = new CodeMemberField();
		codeMemberField.Attributes = MemberAttributes.Private;
		codeMemberField.Name = "odataMetadataResourceFileName";
		codeMemberField.Type = new CodeTypeReference("System.String");
		codeMemberField.Comments.Add(new CodeCommentStatement("Reference to the Embedded Resource File Name"));
		mainClass.Members.Add(codeMemberField);
	}

	private void AddConstructor(CodeTypeDeclaration mainClass, string metadataFileName)
	{
		CodeConstructor codeConstructor = new CodeConstructor();
		codeConstructor.Attributes = (MemberAttributes)24578;
		string value = string.Format(CultureInfo.InvariantCulture, "{0} = \"{1}\";", new object[2] { "odataMetadataResourceFileName", metadataFileName });
		CodeSnippetStatement value2 = new CodeSnippetStatement(value);
		codeConstructor.Statements.Add(value2);
		mainClass.Members.Add(codeConstructor);
	}

	private void AddMetadataReaderMethod(CodeTypeDeclaration mainClass)
	{
		string typeName = typeof(string).ToString();
		CodeMemberMethod codeMemberMethod = new CodeMemberMethod();
		codeMemberMethod.Name = "ReadODataMetadataXML";
		codeMemberMethod.ReturnType = new CodeTypeReference(typeName);
		codeMemberMethod.Attributes = (MemberAttributes)24578;
		CodeVariableDeclarationStatement value = new CodeVariableDeclarationStatement(new CodeTypeReference(typeName), "metadataXml", new CodePrimitiveExpression(null));
		codeMemberMethod.Statements.Add(value);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "using (Stream sr = Assembly.GetExecutingAssembly().GetManifestResourceStream({0}))", new object[1] { "odataMetadataResourceFileName" }));
		stringBuilder.AppendLine("{");
		stringBuilder.AppendLine("using (StreamReader readerNew = new StreamReader(sr))");
		stringBuilder.AppendLine("{");
		stringBuilder.AppendLine("metadataXml = readerNew.ReadToEnd();");
		stringBuilder.AppendLine("}");
		stringBuilder.AppendLine("}");
		string value2 = stringBuilder.ToString();
		CodeSnippetStatement value3 = new CodeSnippetStatement(value2);
		codeMemberMethod.Statements.Add(value3);
		CodeMethodReturnStatement value4 = new CodeMethodReturnStatement(new CodeVariableReferenceExpression("metadataXml"));
		codeMemberMethod.Statements.Add(value4);
		mainClass.Members.Add(codeMemberMethod);
	}

	private string GetODataMetadataResourceFile(string metadataXml)
	{
		ULS.SendTraceTag(1115540u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetODataMetadataResourceFile : Generating the OData Metadata resource file.");
		string tempFileName = Path.GetTempFileName();
		try
		{
			using StreamWriter streamWriter = new StreamWriter(tempFileName);
			streamWriter.Write(metadataXml);
		}
		catch (Exception ex)
		{
			File.Delete(tempFileName);
			tempFileName = null;
			ULS.SendTraceTag(841694u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "ODataProxyGenerator::GetODataMetadataResourceFile : Failed in getting OData Metadata" + ex.ToString());
			throw;
		}
		ULS.SendTraceTag(1115541u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "GetODataMetadataResourceFile : Generated the OData Metadata resource file at {0}.", tempFileName);
		return tempFileName;
	}
}
