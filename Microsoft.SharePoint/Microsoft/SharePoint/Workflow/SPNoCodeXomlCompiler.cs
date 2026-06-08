using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Workflow.ComponentModel.Compiler;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B9 RID: 9401
	internal class SPNoCodeXomlCompiler
	{
		// Token: 0x06016F76 RID: 94070 RVA: 0x008C0BF3 File Offset: 0x008BEDF3
		public static bool AssemblyNameCouldBeNoCodeXoml(string assemblyName)
		{
			return assemblyName != null && assemblyName.StartsWith("<Xoml") && assemblyName.EndsWith(".dll>");
		}

		// Token: 0x06016F77 RID: 94071 RVA: 0x008C0C14 File Offset: 0x008BEE14
		public static Assembly LoadXomlAssembly(SPWorkflowAssociation association, SPWeb web)
		{
			string codeBesideAssm = association.TemplateIdSet.CodeBesideAssm;
			Guid guid;
			int num;
			int num2;
			int num3;
			int num4;
			if (!SPWorkflowNoCodeSupport.ConvertAssmNameToXomlAndRulesInfo(codeBesideAssm, out guid, out num, out num2, out num3, out num4))
			{
				return null;
			}
			byte[] array = null;
			bool flag = true;
			if (association.BaseTemplate.IsDeclarative && !association.BaseTemplate.IsPrivateTemplate && (string)association.BaseTemplate["Visibility"] == "RootPublic")
			{
				web = web.Site.RootWeb;
			}
			if (!SPKillSwitch.IsActivated(SPNoCodeXomlCompiler.SPNoCodeXomlCompilerNoNewAppDomainKillSwitch, "7/24/2017", "SPNoCodeXomlCompilerNoNewAppDomainKillSwitch"))
			{
				if (association.BaseTemplate["CompileVersion"] == null)
				{
					goto IL_019E;
				}
				Version version = new Version((string)association.BaseTemplate["CompileVersion"]);
				Version version2 = typeof(SPWinOeHostServices).Assembly.GetName().Version;
				flag = version.Major != version2.Major;
				try
				{
					ULS.SendTraceTag(23643018U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Generated Workflow Major Version: {0}. Force new app domain {1}", new object[] { version.Major, flag });
					goto IL_019E;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(23951252U, ULSCat.msoulscat_WSS_Workflow, ex);
					goto IL_019E;
				}
			}
			if (association.BaseTemplate["CompileVersion"] != null)
			{
				Version version3 = new Version((string)association.BaseTemplate["CompileVersion"]);
				Version version4 = typeof(SPWinOeHostServices).Assembly.GetName().Version;
				flag = version3.Major != version4.Major;
			}
			IL_019E:
			int num5;
			byte[] array2 = SPWorkflowNoCodeSupport.LoadWorkflowBytes(web, guid, num, num2, out num5);
			association.BaseTemplate.OwnerID = num5;
			if (num3 >= 0)
			{
				ULS.SendTraceTag(3213391U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Loading rules on association '{0}', List={1}, ID={2}, Ver={3}", new object[]
				{
					association.Name,
					guid.ToString(),
					num3.ToString(CultureInfo.InvariantCulture),
					num4.ToString(CultureInfo.InvariantCulture)
				});
				array = SPWorkflowNoCodeSupport.LoadWorkflowBytes(web, guid, num3, num4);
			}
			ULS.SendTraceTag(1701148209U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow on association '{0}' is about to be compiled", new object[] { association.Name });
			CompilationPacket compilationPacket = SPNoCodeXomlCompiler.CompileBytes(array2, array, false, codeBesideAssm.Substring(1, codeBesideAssm.Length - 2), web, flag);
			ULS.SendTraceTag(1702312049U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow on association '{0}' has been compiled", new object[] { association.Name });
			CompilerErrorCollection errors = compilationPacket.Errors;
			if (errors.HasErrors && errors.Count > 0)
			{
				string text = SPNoCodeXomlCompiler.BuildErrorString(errors);
				ULS.SendTraceTag(3213392U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow on association '{0}' compile had errors: {1}", new object[] { association.Name, text });
				throw new SPException(text);
			}
			return compilationPacket.CompiledAssembly;
		}

		// Token: 0x06016F78 RID: 94072 RVA: 0x008C0F30 File Offset: 0x008BF130
		public static Assembly LoadXomlFallbackAssembly(string name, SPWeb web)
		{
			Guid guid;
			int num;
			int num2;
			int num3;
			int num4;
			if (!SPWorkflowNoCodeSupport.ConvertAssmNameToXomlAndRulesInfo(name, out guid, out num, out num2, out num3, out num4))
			{
				return null;
			}
			byte[] array = null;
			web = web.Site.RootWeb;
			if (num2 > SPFile.MAX_MINORVERSION || (num3 >= 0 && num4 > SPFile.MAX_MINORVERSION))
			{
				return null;
			}
			byte[] array2 = SPWorkflowNoCodeSupport.LoadWorkflowFallbackBytes(web, guid, num);
			if (array2 == null)
			{
				return null;
			}
			if (num3 >= 0)
			{
				array = SPWorkflowNoCodeSupport.LoadWorkflowFallbackBytes(web, guid, num3);
				if (array == null)
				{
					return null;
				}
			}
			string text = name.Substring(1, name.Length - 5) + "fallback.dll";
			CompilationPacket compilationPacket = SPNoCodeXomlCompiler.CompileBytes(array2, array, false, text, web, true);
			CompilerErrorCollection errors = compilationPacket.Errors;
			if (errors.HasErrors && errors.Count > 0)
			{
				throw new SPException(SPNoCodeXomlCompiler.BuildErrorString(errors));
			}
			return compilationPacket.CompiledAssembly;
		}

		// Token: 0x06016F79 RID: 94073 RVA: 0x008C1000 File Offset: 0x008BF200
		private static Dictionary<string, string> SanitizedNamespace(string namespaceName)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"namespace",
					string.Empty
				},
				{
					"assembly",
					string.Empty
				},
				{
					"version",
					string.Empty
				},
				{
					"culture",
					string.Empty
				},
				{
					"publickeytoken",
					string.Empty
				}
			};
			string[] array = namespaceName.Split(new char[] { ':' });
			string text = ((array.Length < 2) ? namespaceName : array[1]);
			string[] array2 = text.Trim().Split(new char[] { ',', ';' });
			foreach (string text2 in array2)
			{
				string[] array4 = text2.Split(new char[] { '=' });
				if (array4.Length == 2)
				{
					string text3 = array4[0].Trim().ToLower();
					if (dictionary.ContainsKey(text3) && string.IsNullOrEmpty(dictionary[text3]))
					{
						dictionary[text3] = array4[1].Trim().ToLower();
					}
				}
				else
				{
					dictionary["namespace"] = text2.Trim();
				}
			}
			return dictionary;
		}

		// Token: 0x06016F7A RID: 94074 RVA: 0x008C114C File Offset: 0x008BF34C
		private static bool HasAssembly(string namespaceToCheck, AuthorizedType authorizedType)
		{
			try
			{
				if (!string.IsNullOrEmpty(authorizedType.Assembly))
				{
					Dictionary<string, string> dictionary = SPNoCodeXomlCompiler.SanitizedNamespace(namespaceToCheck);
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>
					{
						{
							"assembly",
							string.Empty
						},
						{
							"version",
							string.Empty
						},
						{
							"culture",
							string.Empty
						},
						{
							"publickeytoken",
							string.Empty
						}
					};
					foreach (string text in authorizedType.Assembly.ToLower().Split(new char[] { ',' }))
					{
						if (!string.IsNullOrEmpty(text.Trim()))
						{
							string[] array2 = text.Split(new char[] { '=' });
							if (array2.Length == 1)
							{
								dictionary2["assembly"] = text.Trim();
							}
							else if (array2.Length == 2)
							{
								string text2 = array2[0].Trim().ToLower();
								if (dictionary2.ContainsKey(text2))
								{
									dictionary2[text2] = array2[1].Trim().ToLower();
								}
							}
						}
					}
					return (string.IsNullOrEmpty(dictionary["assembly"]) || dictionary["assembly"].Equals(dictionary2["assembly"])) && (string.IsNullOrEmpty(dictionary["version"]) || dictionary["version"].Equals(dictionary2["version"])) && (string.IsNullOrEmpty(dictionary["culture"]) || dictionary["culture"].Equals(dictionary2["culture"])) && (string.IsNullOrEmpty(dictionary["publickeytoken"]) || dictionary["publickeytoken"].Equals("null", StringComparison.InvariantCultureIgnoreCase) || dictionary["publickeytoken"].Equals(dictionary2["publickeytoken"]));
				}
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(41534487U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Check assembly failed!", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06016F7B RID: 94075 RVA: 0x008C13A0 File Offset: 0x008BF5A0
		private static bool HasTypeNamespace(string namespaceToCheck, AuthorizedType authorizedType)
		{
			try
			{
				if (string.IsNullOrEmpty(authorizedType.Namespace))
				{
					return true;
				}
				int num = authorizedType.Namespace.IndexOf("*");
				Dictionary<string, string> dictionary = SPNoCodeXomlCompiler.SanitizedNamespace(namespaceToCheck);
				if (num > 0)
				{
					string text = authorizedType.Namespace.Substring(0, num - 1);
					return !string.IsNullOrEmpty(dictionary["namespace"]) && dictionary["namespace"].ToLower().StartsWith(text.ToLower());
				}
				return !string.IsNullOrEmpty(dictionary["namespace"]) && dictionary["namespace"].Equals(authorizedType.Namespace, StringComparison.OrdinalIgnoreCase);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(41534488U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Check namespace failed!", new object[] { ex.ToString() });
			}
			return false;
		}

		// Token: 0x06016F7C RID: 94076 RVA: 0x008C1494 File Offset: 0x008BF694
		private static bool IsAuthorizedType(string attributeValue, IList<AuthorizedType> authorizedTypes, Dictionary<string, XNamespace> allNamespaces)
		{
			if (string.IsNullOrWhiteSpace(attributeValue))
			{
				return true;
			}
			attributeValue = attributeValue.Trim();
			if (attributeValue.StartsWith("{}", StringComparison.Ordinal))
			{
				attributeValue = attributeValue.Substring(2);
			}
			string text = "";
			string[] array = attributeValue.Split(new char[] { '{' });
			if (array == null || array.Length < 2)
			{
				return true;
			}
			string[] array2 = array[1].Split(new char[] { ':' });
			if (array2 == null || array2.Length < 2)
			{
				return true;
			}
			if (allNamespaces == null || !allNamespaces.ContainsKey(array2[0]))
			{
				return true;
			}
			text = allNamespaces[array2[0]].NamespaceName;
			if (!text.ToLower().Contains("clr-namespace"))
			{
				return true;
			}
			bool flag = false;
			foreach (AuthorizedType authorizedType in authorizedTypes)
			{
				bool flag2 = SPNoCodeXomlCompiler.HasAssembly(text, authorizedType);
				bool flag3 = SPNoCodeXomlCompiler.HasTypeNamespace(text, authorizedType);
				bool flag4 = authorizedType.TypeName == "*" || array2[1].ToLower().Contains(authorizedType.TypeName.ToLower());
				if (flag2 && flag3 && flag4)
				{
					if (authorizedType.Authorized == "True")
					{
						flag = true;
					}
					else if (authorizedType.Authorized == "False")
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(506217685U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Block the namespace: {0}, type: {1}", new object[]
				{
					text,
					array2[1]
				});
			}
			return flag;
		}

		// Token: 0x06016F7D RID: 94077 RVA: 0x008C1640 File Offset: 0x008BF840
		private static bool IsAuthorizedType(XElement element, IList<AuthorizedType> authorizedTypes)
		{
			if (!element.Name.NamespaceName.ToLower().Contains("clr-namespace"))
			{
				return true;
			}
			bool flag = false;
			foreach (AuthorizedType authorizedType in authorizedTypes)
			{
				bool flag2 = SPNoCodeXomlCompiler.HasAssembly(element.Name.NamespaceName, authorizedType);
				bool flag3 = SPNoCodeXomlCompiler.HasTypeNamespace(element.Name.NamespaceName, authorizedType);
				bool flag4 = authorizedType.TypeName == "*" || XmlConvert.DecodeName(element.Name.LocalName).ToLower().Contains(authorizedType.TypeName.ToLower());
				if (flag2 && flag3 && flag4)
				{
					if (authorizedType.Authorized == "True")
					{
						flag = true;
					}
					else if (authorizedType.Authorized == "False")
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(506217684U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Block the namespace: {0}, type: {1}", new object[]
				{
					element.Name.NamespaceName,
					element.Name.LocalName
				});
			}
			return flag;
		}

		// Token: 0x06016F7E RID: 94078 RVA: 0x008C1784 File Offset: 0x008BF984
		private static bool IsGoodSetVariableActivityValueTypeValue(string value, IList<AuthorizedType> authorizedTypes)
		{
			value = value.Trim();
			Type type = Type.GetType(value, false);
			if (type == null)
			{
				return true;
			}
			bool flag = false;
			foreach (AuthorizedType authorizedType in authorizedTypes)
			{
				bool flag2 = SPNoCodeXomlCompiler.HasAssembly(type.Assembly.FullName, authorizedType);
				bool flag3 = SPNoCodeXomlCompiler.HasTypeNamespace(type.Namespace, authorizedType);
				bool flag4 = authorizedType.TypeName == "*" || type.FullName.ToLowerInvariant().Contains(authorizedType.TypeName.ToLowerInvariant());
				if (flag2 && flag3 && flag4)
				{
					if (authorizedType.Authorized == "True")
					{
						flag = true;
					}
					else if (authorizedType.Authorized == "False")
					{
						return false;
					}
				}
			}
			return flag;
		}

		// Token: 0x06016F7F RID: 94079 RVA: 0x008C187C File Offset: 0x008BFA7C
		private static bool IsGoodSetVariableActivityValueType(XElement element, IList<AuthorizedType> authorizedTypes)
		{
			foreach (XAttribute xattribute in element.Attributes())
			{
				if (XmlConvert.DecodeName(xattribute.Name.LocalName).ToLower().Contains("valuetype") && !SPNoCodeXomlCompiler.IsGoodSetVariableActivityValueTypeValue(xattribute.Value, authorizedTypes))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06016F80 RID: 94080 RVA: 0x008C18F8 File Offset: 0x008BFAF8
		private static bool IsGoodWorkflowCodeTypeReferenceExpression(XElement element, IList<AuthorizedType> authorizedTypes)
		{
			foreach (XAttribute xattribute in element.Attributes())
			{
				if (XmlConvert.DecodeName(xattribute.Name.LocalName).ToLower().Contains("qualifiedname"))
				{
					string text = xattribute.Value;
					if (text.StartsWith("{}", StringComparison.Ordinal))
					{
						text = text.Substring(2);
					}
					if (!SPNoCodeXomlCompiler.IsGoodSetVariableActivityValueTypeValue(text, authorizedTypes))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06016F81 RID: 94081 RVA: 0x008C198C File Offset: 0x008BFB8C
		private static bool IsGoodValue(string value, IList<AuthorizedType> authorizedTypes)
		{
			try
			{
				value = value.Trim();
				if (value.StartsWith("{}", StringComparison.Ordinal))
				{
					value = value.Substring(2);
				}
				Type type = Type.GetType(value, false);
				if (type != null)
				{
					bool flag = false;
					foreach (AuthorizedType authorizedType in authorizedTypes)
					{
						bool flag2 = SPNoCodeXomlCompiler.HasAssembly(type.Assembly.FullName, authorizedType);
						bool flag3 = SPNoCodeXomlCompiler.HasTypeNamespace(type.Namespace, authorizedType);
						bool flag4 = authorizedType.TypeName == "*" || type.FullName.ToLowerInvariant().Contains(authorizedType.TypeName.ToLowerInvariant());
						if (flag2 && flag3 && flag4)
						{
							if (authorizedType.Authorized == "True")
							{
								flag = true;
							}
							else if (authorizedType.Authorized == "False")
							{
								return false;
							}
						}
					}
					return flag;
				}
			}
			catch
			{
			}
			return true;
		}

		// Token: 0x06016F82 RID: 94082 RVA: 0x008C1AB4 File Offset: 0x008BFCB4
		internal static bool IsGoodWorkflow(XmlReader xmlReader, SPWeb web = null)
		{
			bool flag;
			try
			{
				long ticks = DateTime.Now.Ticks;
				Dictionary<string, IList<AuthorizedType>> dictionary = (Dictionary<string, IList<AuthorizedType>>)ConfigurationManager.GetSection("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
				IList<AuthorizedType> list;
				if (dictionary == null && web != null)
				{
					list = SPWorkflowManager.GetAuthorizedTypes(web.Site, "System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
				}
				else
				{
					list = dictionary["v4.0"];
				}
				long ticks2 = DateTime.Now.Ticks;
				ULS.SendTraceTag(41534489U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytesPERF: It took {0} ticks to load the authorized types.", new object[] { (ticks2 - ticks).ToString() });
				flag = SPNoCodeXomlCompiler.IsGoodWorkflowCore(xmlReader, list);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(545275927U, ULSCat.msoulscat_WSS_Workflow, ex, "IsGoodWorkflow: Error retrieving authorized types", new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06016F83 RID: 94083 RVA: 0x008C1BD4 File Offset: 0x008BFDD4
		public static bool IsGoodWorkflowCore(XmlReader xmlReader, IList<AuthorizedType> authorizedTypes)
		{
			try
			{
				XDocument xdocument = XDocument.Load(xmlReader);
				if (xdocument != null && xdocument.Declaration != null && xdocument.Declaration.Encoding != null && xdocument.Declaration.Encoding.ToLower() != "utf-8")
				{
					ULS.SendTraceTag(539566154U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml encoding: {0}", new object[] { xdocument.Declaration.Encoding });
					return false;
				}
				Dictionary<string, XNamespace> dictionary = (from a in xdocument.Root.DescendantsAndSelf().Attributes()
					where a.IsNamespaceDeclaration
					select a).GroupBy<XAttribute, string, XNamespace>(delegate(XAttribute a)
				{
					if (!(a.Name.Namespace == XNamespace.None))
					{
						return a.Name.LocalName;
					}
					return string.Empty;
				}, (XAttribute a) => XNamespace.Get(a.Value)).ToDictionary<IGrouping<string, XNamespace>, string, XNamespace>((IGrouping<string, XNamespace> g) => g.Key, (IGrouping<string, XNamespace> g) => g.First<XNamespace>());
				foreach (XElement xelement in xdocument.Descendants())
				{
					try
					{
						string text = XmlConvert.DecodeName(xelement.Name.LocalName).ToLower();
						if (!SPNoCodeXomlCompiler.IsAuthorizedType(xelement, authorizedTypes))
						{
							ULS.SendTraceTag(41534490U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", new object[] { xelement.ToString() });
							return false;
						}
						if (text.Contains("setvariableactivity.valuetype") || text.Contains("workflowcodetypereferenceexpression.qualifiedname"))
						{
							string text2 = xelement.Value;
							if (text2.StartsWith("{}", StringComparison.Ordinal))
							{
								text2 = text2.Substring(2);
							}
							if (!SPNoCodeXomlCompiler.IsGoodSetVariableActivityValueTypeValue(text2, authorizedTypes))
							{
								ULS.SendTraceTag(545275926U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", new object[] { xelement.ToString() });
								return false;
							}
						}
						if (xelement.ToString().ToLower().Contains("spusercodeworkflowactivity"))
						{
							ULS.SendTraceTag(527820999U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", new object[] { xelement.ToString() });
							return false;
						}
						string value = xelement.Value;
						if (!SPNoCodeXomlCompiler.IsGoodValue(value, authorizedTypes))
						{
							ULS.SendTraceTag(544744586U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", new object[] { xelement.ToString() });
							return false;
						}
						try
						{
							IEnumerable<XNode> enumerable = xelement.Nodes();
							foreach (XNode xnode in enumerable)
							{
								try
								{
									if (xnode.NodeType == XmlNodeType.Text)
									{
										string text3 = xnode.ToString();
										if (!SPNoCodeXomlCompiler.IsGoodValue(text3, authorizedTypes))
										{
											ULS.SendTraceTag(539566408U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", new object[] { xelement.ToString() });
											return false;
										}
									}
								}
								catch (Exception ex)
								{
									ULS.SendExceptionTag(539563988U, ULSCat.msoulscat_WSS_Workflow, ex, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking xoml node {0}", new object[] { xnode.ToString() });
								}
							}
						}
						catch (Exception ex2)
						{
							ULS.SendExceptionTag(539566409U, ULSCat.msoulscat_WSS_Workflow, ex2, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking all possible text nodes, moving on anyway.", new object[0]);
						}
						foreach (XAttribute xattribute in xelement.Attributes())
						{
							try
							{
								if (xattribute.Value.Length != 0 && xattribute.Value.Trim().StartsWith("{") && xattribute.Value.Trim().EndsWith("}") && !SPNoCodeXomlCompiler.IsAuthorizedType(xattribute.Value, authorizedTypes, dictionary))
								{
									ULS.SendTraceTag(41534491U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml attribute: {0}", new object[] { xattribute.Value });
									return false;
								}
								string value2 = xattribute.Value;
								if (!SPNoCodeXomlCompiler.IsGoodValue(value2, authorizedTypes))
								{
									ULS.SendTraceTag(544744585U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", new object[] { xelement.ToString() });
									return false;
								}
								string text4 = XmlConvert.DecodeName(xattribute.Name.LocalName).ToLower();
								string value3 = xattribute.Value;
								if (text.Contains("setvariableactivity") && text4.Contains("valuetype") && !SPNoCodeXomlCompiler.IsGoodSetVariableActivityValueType(xelement, authorizedTypes))
								{
									ULS.SendTraceTag(562698256U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompiler.IsGoodWorkflow: Potentially malicious SetVariableActivity: {0}", new object[] { xelement.ToString() });
									return false;
								}
								if (text.Contains("workflowcodetypereferenceexpression") && text4.Contains("qualifiedname") && !SPNoCodeXomlCompiler.IsGoodWorkflowCodeTypeReferenceExpression(xelement, authorizedTypes))
								{
									ULS.SendTraceTag(545275925U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompiler.IsGoodWorkflow: Potentially malicious WorkflowCodeTypeReferenceExpression: {0}", new object[] { xelement.ToString() });
									return false;
								}
								if (text4.Contains("interfacetype") || text4.Contains("targetworkflow"))
								{
									string text5 = "^[A-Za-z0-9_.]+$";
									Match match = Regex.Match(value3, text5);
									if (!match.Success)
									{
										ULS.SendTraceTag(51516495U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompilter.IsGoodWorkflow: Potentially malicious xoml attribute: Name: {0}, Value: {1}", new object[] { text4, value3 });
										return false;
									}
									ULS.SendTraceTag(51643777U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompilter.IsGoodWorkflow: Logging potentially interesting attribute, Name: {0}, Value: {1}", new object[] { text4, value3 });
									if (text4.Contains("interfacetype"))
									{
										ULS.SendTraceTag(51643778U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompilter.IsGoodWorkflow: Blocking usage of the interfacetype property: Name: {0}, Value: {1}", new object[] { text4, value3 });
										return false;
									}
								}
							}
							catch (Exception ex3)
							{
								ULS.SendExceptionTag(562698255U, ULSCat.msoulscat_WSS_Workflow, ex3, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking this attribute, moving on anyway.", new object[0]);
							}
						}
					}
					catch (Exception ex4)
					{
						ULS.SendExceptionTag(51692496U, ULSCat.msoulscat_WSS_Workflow, ex4, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking this element, moving on anyway.", new object[0]);
					}
				}
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(41534492U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Error parsing xoml: {0}", new object[] { ex5.ToString() });
				return false;
			}
			return true;
		}

		// Token: 0x06016F84 RID: 94084 RVA: 0x008C2570 File Offset: 0x008C0770
		public static CompilationPacket CompileBytes(byte[] xomlBytes, byte[] rulesBytes, bool doTestCompilation, string assemblyName, SPWeb web, bool forceNewAppDomain)
		{
			DirectoryInfo tempDir = null;
			WorkflowCompilerParameters parameters = new WorkflowCompilerParameters();
			CompilationPacket packet2;
			try
			{
				CompilationPacket packet = new CompilationPacket();
				string text = ".dll";
				Assembly workflowAssembly = null;
				if (!string.IsNullOrEmpty(assemblyName))
				{
					string text2 = assemblyName;
					if (text2.EndsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						text2 = text2.Substring(0, text2.Length - text.Length);
					}
					Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
					foreach (Assembly assembly in assemblies)
					{
						if (new AssemblyName(assembly.FullName).Name == text2)
						{
							workflowAssembly = assembly;
							break;
						}
					}
				}
				if (workflowAssembly == null)
				{
					Encoding utf = Encoding.UTF8;
					string @string = utf.GetString(xomlBytes);
					uint? userDefinedWorkflowMaximumComplexity = web.Site.WebApplication.UserDefinedWorkflowMaximumComplexity;
					int num = 0;
					bool flag = rulesBytes != null && rulesBytes.Length > 0;
					string text3 = null;
					try
					{
						if (@string != null && SPFarm.Local.EnablePreParseSecurityCheckForWorkflow)
						{
							using (XmlReader xmlReader = XmlReader.Create(new StringReader(@string)))
							{
								long ticks = DateTime.Now.Ticks;
								if (!SPNoCodeXomlCompiler.IsGoodWorkflow(xmlReader, web))
								{
									ULS.SendTraceTag(41534498U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Web {0}, Site {1}, Tenant {2}, Error parsing xoml: {3}", new object[]
									{
										web.Url,
										web.Site.Url,
										web.Site.SiteSubscription,
										@string
									});
									throw new InvalidOperationException("This feature has been temporarily disabled.");
								}
								ULS.SendTraceTag(41534499U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Xoml is safe.");
								if (flag)
								{
									string string2 = utf.GetString(rulesBytes);
									if (string2 != null)
									{
										using (XmlReader xmlReader2 = XmlReader.Create(new StringReader(string2)))
										{
											if (!SPNoCodeXomlCompiler.IsGoodWorkflow(xmlReader2, web))
											{
												ULS.SendTraceTag(41534528U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Web {0}, Site {1}, Tenant {2}, Error parsing rules file: {3}", new object[]
												{
													web.Url,
													web.Site.Url,
													web.Site.SiteSubscription,
													string2
												});
												throw new InvalidOperationException("This feature has been temporarily disabled.");
											}
											ULS.SendTraceTag(41534529U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Rules Xoml is safe.");
										}
									}
								}
								long ticks2 = DateTime.Now.Ticks;
								ULS.SendTraceTag(41534530U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes PERF: Pre-Parse took {0} ticks", new object[] { (ticks2 - ticks).ToString() });
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(41534535U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Workflow Compilation XPath killswitch resulted in an exception: {0}", new object[] { ex.ToString() });
						throw;
					}
					StringReader stringReader = new StringReader(@string);
					using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						if (xmlTextReader.MoveToContent() == XmlNodeType.Element && xmlTextReader.MoveToAttribute("x:Name"))
						{
							text3 = xmlTextReader.Value;
							xmlTextReader.MoveToElement();
						}
						if (userDefinedWorkflowMaximumComplexity != null)
						{
							SPNoCodeXomlCompiler.ActivityBindCheckGroup activityBindCheckGroup = new SPNoCodeXomlCompiler.ActivityBindCheckGroup();
							using (XmlReader xmlReader3 = xmlTextReader.ReadSubtree())
							{
								while (xmlReader3.Read())
								{
									long num2 = (long)num;
									uint? num3 = userDefinedWorkflowMaximumComplexity;
									if (num2 > (long)((ulong)num3.GetValueOrDefault()) || num3 == null)
									{
										break;
									}
									if (xmlReader3.NodeType == XmlNodeType.Element && xmlReader3.IsStartElement())
									{
										num++;
										string text4 = null;
										SPNoCodeXomlCompiler.ActivityBindCheckCollection activityBindCheckCollection = new SPNoCodeXomlCompiler.ActivityBindCheckCollection();
										for (int j = 0; j < xmlReader3.AttributeCount; j++)
										{
											xmlReader3.MoveToAttribute(j);
											if (xmlReader3.NodeType == XmlNodeType.Attribute && xmlReader3.Value.ToUpperInvariant().Contains("ACTIVITYBIND"))
											{
												num++;
												activityBindCheckCollection.Add(new SPNoCodeXomlCompiler.ActivityBindCheck(xmlReader3.Name, xmlReader3.Value));
											}
											if (xmlReader3.NodeType == XmlNodeType.Attribute && xmlReader3.Name.ToUpperInvariant().EndsWith(":NAME"))
											{
												text4 = xmlReader3.Value;
											}
										}
										activityBindCheckGroup.AddRange(text4, activityBindCheckCollection);
									}
								}
							}
							if (!activityBindCheckGroup.Validate() && web.Site.WebApplication.BlockMalformedXOMLWorkflows)
							{
								ULS.SendTraceTag(4576474U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Workflow dll {0} failed to compile because it contains poorly formed XOML.", new object[] { assemblyName });
								throw new SPException();
							}
						}
					}
					if (userDefinedWorkflowMaximumComplexity != null)
					{
						long num4 = (long)num;
						uint? num5 = userDefinedWorkflowMaximumComplexity;
						if (num4 > (long)((ulong)num5.GetValueOrDefault()) && num5 != null)
						{
							ULS.SendTraceTag(2418524U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} failed to compile because it exceeded UserDefinedWorkflowMaximumComplexity of {1}, nodecount of {2}", new object[] { assemblyName, userDefinedWorkflowMaximumComplexity, num });
							throw new SPException();
						}
					}
					ULS.SendTraceTag(3213393U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} starting compile with max complexity of {1}, nodecount of {2}", new object[] { assemblyName, userDefinedWorkflowMaximumComplexity, num });
					if (!CompatibilityParser.IsValidLanguageIndependentIdentifier(text3))
					{
						throw new SPException();
					}
					SecurityContext.RunAsProcess(delegate
					{
						try
						{
							DirectoryInfo directoryInfo = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()));
							if (directoryInfo != null)
							{
								parameters.TempFiles = new TempFileCollection(directoryInfo.FullName);
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(6893654U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} failed to create TempFileCollection at {1}, {2}.", new object[]
							{
								assemblyName,
								parameters.TempFiles.TempDir,
								ex2.Message
							});
						}
					});
					if (flag)
					{
						SPNoCodeXomlCompiler.WriteRules(parameters, rulesBytes, text3);
					}
					WorkflowCompilerParameters parameters2 = parameters;
					parameters2.CompilerOptions += " /checktypes /nocode ";
					parameters.IncludeDebugInformation = false;
					bool flag2 = !forceNewAppDomain && AppDomain.CurrentDomain.SetupInformation.ConfigurationFile.EndsWith("\\web.config", StringComparison.InvariantCultureIgnoreCase);
					bool flag3 = !flag2;
					if (flag3)
					{
						SPNoCodeXomlCompiler.DoCompileNewAppDomain(parameters, @string, assemblyName, web, ref packet, ref tempDir);
					}
					if (flag2)
					{
						SPNoCodeXomlCompiler.DoCompileSameAppDomain(parameters, @string, assemblyName, ref packet, ref tempDir);
					}
					SecurityContext.RunAsProcess(delegate
					{
						if (packet.PathToAssembly != null)
						{
							workflowAssembly = Assembly.Load(File.ReadAllBytes(packet.PathToAssembly));
							try
							{
								if (packet.PathToAssembly != null)
								{
									File.Delete(packet.PathToAssembly);
								}
							}
							catch (IOException)
							{
							}
						}
					});
				}
				else
				{
					packet.Errors = new CompilerErrorCollection();
				}
				packet.CompiledAssembly = workflowAssembly;
				packet2 = packet;
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					SecurityContext.RunAsProcess(delegate
					{
						if (tempDir != null)
						{
							tempDir.Delete();
						}
						foreach (object obj in parameters.TempFiles)
						{
							string text5 = (string)obj;
							try
							{
								File.Delete(text5);
							}
							catch (IOException)
							{
							}
						}
						if (!string.IsNullOrEmpty(parameters.TempFiles.TempDir))
						{
							try
							{
								Directory.Delete(parameters.TempFiles.TempDir);
							}
							catch (IOException ex3)
							{
								ULS.SendTraceTag(6893655U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} failed to remove TempFiles in {1} , {2}", new object[]
								{
									assemblyName,
									parameters.TempFiles.TempDir,
									ex3.Message
								});
							}
						}
					});
				}
				catch
				{
				}
			}
			return packet2;
		}

		// Token: 0x06016F85 RID: 94085 RVA: 0x008C2D94 File Offset: 0x008C0F94
		internal static void WriteRules(WorkflowCompilerParameters parameters, byte[] rulesBytes, string workflowClassName)
		{
			Encoding encoding = Encoding.UTF8;
			string rulesSource = encoding.GetString(rulesBytes);
			FileStream tempRulesFile = null;
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					string text = parameters.TempFiles.AddExtension("rules");
					tempRulesFile = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read);
					using (StreamWriter streamWriter = new StreamWriter(tempRulesFile, encoding))
					{
						streamWriter.Write(rulesSource);
						streamWriter.Flush();
						streamWriter.Close();
					}
					tempRulesFile.Close();
				});
			}
			catch
			{
				throw;
			}
			parameters.CompilerOptions = string.Concat(new string[] { " /resource:\"", tempRulesFile.Name, "\",", workflowClassName, ".rules " });
		}

		// Token: 0x06016F86 RID: 94086 RVA: 0x008C2E44 File Offset: 0x008C1044
		public static void DoCompileSameAppDomain(WorkflowCompilerParameters parameters, string xomlSource, string assemblyName, ref CompilationPacket packet, ref DirectoryInfo tempDir)
		{
			SPNoCodeXomlCompiler.SubCompiler subCompiler = new SPNoCodeXomlCompiler.SubCompiler();
			subCompiler.DoCompile(parameters, xomlSource, assemblyName, ref packet, ref tempDir);
		}

		// Token: 0x06016F87 RID: 94087 RVA: 0x008C3004 File Offset: 0x008C1204
		public static void DoCompileNewAppDomain(WorkflowCompilerParameters parameters, string xomlSource, string assemblyName, SPWeb web, ref CompilationPacket packet, ref DirectoryInfo tempDir)
		{
			Type compilerType = typeof(SPNoCodeXomlCompiler.SubCompiler);
			AppDomain theDomain = null;
			DirectoryInfo tempDirAnon = null;
			CompilationPacket packetOut = new CompilationPacket();
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
					AppDomainSetup appDomainSetup = new AppDomainSetup();
					appDomainSetup.ApplicationBase = setupInformation.ApplicationBase;
					appDomainSetup.ActivationArguments = setupInformation.ActivationArguments;
					appDomainSetup.AppDomainInitializer = setupInformation.AppDomainInitializer;
					appDomainSetup.AppDomainInitializerArguments = setupInformation.AppDomainInitializerArguments;
					appDomainSetup.ApplicationName = setupInformation.ApplicationName;
					if (setupInformation.ApplicationTrust != null)
					{
						appDomainSetup.ApplicationTrust = setupInformation.ApplicationTrust;
					}
					appDomainSetup.CachePath = setupInformation.CachePath;
					appDomainSetup.DisallowApplicationBaseProbing = setupInformation.DisallowApplicationBaseProbing;
					appDomainSetup.DisallowBindingRedirects = setupInformation.DisallowBindingRedirects;
					appDomainSetup.DisallowCodeDownload = setupInformation.DisallowCodeDownload;
					appDomainSetup.DisallowPublisherPolicy = setupInformation.DisallowPublisherPolicy;
					appDomainSetup.DynamicBase = setupInformation.DynamicBase;
					appDomainSetup.LicenseFile = setupInformation.LicenseFile;
					appDomainSetup.LoaderOptimization = setupInformation.LoaderOptimization;
					appDomainSetup.PrivateBinPath = setupInformation.PrivateBinPath;
					appDomainSetup.PrivateBinPathProbe = setupInformation.PrivateBinPathProbe;
					appDomainSetup.ShadowCopyDirectories = setupInformation.ShadowCopyDirectories;
					appDomainSetup.ShadowCopyFiles = setupInformation.ShadowCopyFiles;
					appDomainSetup.ConfigurationFile = SPWorkflowManager.GetWorkflowConfigurationFile(web.Site, true);
					appDomainSetup.AppDomainInitializer = new AppDomainInitializer(SPNoCodeXomlCompiler.OnCreateAppDomain);
					theDomain = AppDomain.CreateDomain("WSSCompilerDomain", null, appDomainSetup);
					if (theDomain != null)
					{
						SPNoCodeXomlCompiler.SubCompiler subCompiler = theDomain.CreateInstanceAndUnwrap(compilerType.Assembly.FullName, compilerType.FullName) as SPNoCodeXomlCompiler.SubCompiler;
						if (subCompiler != null)
						{
							subCompiler.DoCompile(parameters, xomlSource, assemblyName, ref packetOut, ref tempDirAnon);
						}
					}
				});
				tempDir = tempDirAnon;
				packet.PathToAssembly = packetOut.PathToAssembly;
				packet.Errors = packetOut.Errors;
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPNoCodeXomlCompiler.SPNoCodeXomlCompilerDomainUnloadKillSwitch, "7/28/2017", "SPNoCodeXomlCompilerDomainUnloadKillSwitch"))
				{
					ULS.SendExceptionTag(24156052U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
				throw;
			}
			finally
			{
				if (!SPKillSwitch.IsActivated(SPNoCodeXomlCompiler.SPNoCodeXomlCompilerDomainUnloadKillSwitch, "7/28/2017", "SPNoCodeXomlCompilerDomainUnloadKillSwitch"))
				{
					for (int i = 0; i < 5; i++)
					{
						try
						{
							if (theDomain != null)
							{
								AppDomain.Unload(theDomain);
							}
							switch (i)
							{
							case 0:
								ULS.SendTraceTag(24156053U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on first attempt.");
								break;
							case 1:
								ULS.SendTraceTag(24156054U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on second attempt.");
								break;
							case 2:
								ULS.SendTraceTag(24156055U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on third attempt.");
								break;
							case 3:
								ULS.SendTraceTag(24156056U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on fourth attempt.");
								break;
							case 4:
								ULS.SendTraceTag(24156057U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on fifth attempt.");
								break;
							}
							break;
						}
						catch (Exception ex2)
						{
							ULS.SendExceptionTag(24156058U, ULSCat.msoulscat_WSS_Workflow, ex2);
							Thread.Sleep(5);
						}
					}
				}
				else if (theDomain != null)
				{
					AppDomain.Unload(theDomain);
				}
			}
		}

		// Token: 0x06016F88 RID: 94088 RVA: 0x008C3234 File Offset: 0x008C1434
		public static void OnCreateAppDomain(string[] args)
		{
			if (AppDomain.CurrentDomain.FriendlyName == "CompilerDomain")
			{
				AppDomain.CurrentDomain.AssemblyResolve += SPNoCodeXomlCompiler.ResolveWorkflowAssembly;
			}
		}

		// Token: 0x06016F89 RID: 94089 RVA: 0x008C3264 File Offset: 0x008C1464
		public static Assembly ResolveWorkflowAssembly(object sender, ResolveEventArgs args)
		{
			if (SPNoCodeXomlCompiler._recursing)
			{
				return null;
			}
			try
			{
				SPNoCodeXomlCompiler._recursing = true;
				string name = args.Name;
				AssemblyName assemblyName = SPAssemblyLoader.AssemblyNameFromString(name);
				if (assemblyName.GetPublicKeyToken() != null && assemblyName.GetPublicKeyToken().Length == 0)
				{
					assemblyName.SetPublicKeyToken(null);
				}
				Assembly assembly = Assembly.Load(assemblyName.FullName);
				if (SPNoCodeXomlCompiler.ReferencedAssemblies[assembly.FullName] == null)
				{
					return null;
				}
				return assembly;
			}
			catch
			{
			}
			finally
			{
				SPNoCodeXomlCompiler._recursing = false;
			}
			return null;
		}

		// Token: 0x17006DEB RID: 28139
		// (get) Token: 0x06016F8A RID: 94090 RVA: 0x008C32F8 File Offset: 0x008C14F8
		public static Hashtable ReferencedAssemblies
		{
			get
			{
				if (SPNoCodeXomlCompiler._referencedAssemblies == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (SPNoCodeXomlCompiler._referencedAssemblies == null)
						{
							SPNoCodeXomlCompiler._referencedAssemblies = new Hashtable();
							List<AuthorizedType> authorizedTypesNoSite = SPWorkflowManager.GetAuthorizedTypesNoSite("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
							if (authorizedTypesNoSite != null)
							{
								foreach (AuthorizedType authorizedType in authorizedTypesNoSite)
								{
									if (string.Compare(authorizedType.Authorized, "true", StringComparison.OrdinalIgnoreCase) == 0 && !SPNoCodeXomlCompiler._referencedAssemblies.Contains(authorizedType.Assembly))
									{
										Assembly assembly = null;
										if (!string.IsNullOrEmpty(authorizedType.Assembly))
										{
											try
											{
												assembly = Assembly.Load(authorizedType.Assembly);
											}
											catch
											{
											}
										}
										if (null != assembly)
										{
											SPNoCodeXomlCompiler._referencedAssemblies.Add(authorizedType.Assembly, assembly);
										}
									}
								}
							}
						}
					}
				}
				return SPNoCodeXomlCompiler._referencedAssemblies;
			}
		}

		// Token: 0x06016F8B RID: 94091 RVA: 0x008C3400 File Offset: 0x008C1600
		public static string BuildErrorString(CompilerErrorCollection errors)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("Error");
			int count = errors.Count;
			for (int i = 0; i < count; i++)
			{
				WorkflowCompilerError workflowCompilerError = errors[i] as WorkflowCompilerError;
				xmlTextWriter.WriteStartElement("CompilerError");
				xmlTextWriter.WriteAttributeString("Line", workflowCompilerError.Line.ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("Column", workflowCompilerError.Column.ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("Text", workflowCompilerError.ErrorText);
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0400EEF9 RID: 61177
		private static readonly Guid SPNoCodeXomlCompilerNoNewAppDomainKillSwitch = new Guid("F4424303-B056-4A65-9707-A1289683A8EC");

		// Token: 0x0400EEFA RID: 61178
		private static readonly Guid SPNoCodeXomlCompilerDomainUnloadKillSwitch = new Guid("2CEA8AF4-903F-4E04-B0E0-1982BEA3B8C3");

		// Token: 0x0400EEFB RID: 61179
		private static readonly HashSet<string> commonAuthorizedAttributes = new HashSet<string> { "ns0", "ns1", "ns2", "ns3", "name", "description", "p4", "p5" };

		// Token: 0x0400EEFC RID: 61180
		private static readonly IDictionary<string, HashSet<string>> authorizedAttributes = new Dictionary<string, HashSet<string>>
		{
			{
				"lookupactivity",
				new HashSet<string> { "__context", "listid", "fieldname", "listitem", "lookupfunction" }
			},
			{
				"emailactivity",
				new HashSet<string> { "__context", "bcc", "to", "body", "cc", "subject" }
			},
			{
				"checkoutitemactivity",
				new HashSet<string> { "__context", "listid", "listitem" }
			},
			{
				"ontaskdeleted",
				new HashSet<string>()
			},
			{
				"settaskprocessitemmoderationstatus",
				new HashSet<string> { "__context", "comments", "moderationstatus" }
			},
			{
				"onworkflowactivated.correlationtoken",
				new HashSet<string>()
			},
			{
				"endtaskprocess",
				new HashSet<string>()
			},
			{
				"string",
				new HashSet<string>()
			},
			{
				"buildassignmentsxmlactivity",
				new HashSet<string> { "__context", "value", "returnvalue" }
			},
			{
				"htlookupactivity",
				new HashSet<string> { "__context", "collection", "name", "fieldname", "lookupfunction" }
			},
			{
				"undeclarerecordactivity",
				new HashSet<string> { "__context", "__listitem", "__listid" }
			},
			{
				"collectfeedbacktaskprocess",
				new HashSet<string>
				{
					"description", "overduerepeat", "allowreassign", "deletetasksoncomplete", "contenttypeid", "duration", "taskprocessowner", "durationunit", "subject", "senddefaulttasknotifications",
					"taskdeletedoutcome", "taskprocessname", "cc", "expandgroups", "comments", "__context", "assignedto", "allowchangerequest", "listid", "__activationproperties",
					"permissionset", "duedate", "outcomes", "itemid", "overduerepeattimes"
				}
			},
			{
				"clearhashtableactivity",
				new HashSet<string> { "collection" }
			},
			{
				"logtohistorylistactivity",
				new HashSet<string> { "historyoutcome", "otherdata", "historydescription", "duration", "eventid", "userid" }
			},
			{
				"ontaskassigning",
				new HashSet<string>()
			},
			{
				"setfieldactivity",
				new HashSet<string> { "__context", "__listitem", "fieldname", "__listid" }
			},
			{
				"setcustomworkflowstatus",
				new HashSet<string> { "workflowstatus" }
			},
			{
				"ifelsebranchactivity",
				new HashSet<string>()
			},
			{
				"approvaltaskprocess",
				new HashSet<string>
				{
					"overduerepeat", "allowreassign", "deletetasksoncomplete", "contenttypeid", "duration", "taskprocessowner", "durationunit", "subject", "senddefaulttasknotifications", "taskdeletedoutcome",
					"taskprocessname", "cc", "expandgroups", "comments", "__context", "assignedto", "allowchangerequest", "listid", "__activationproperties", "permissionset",
					"duedate", "outcomes", "itemid", "overduerepeattimes"
				}
			},
			{
				"coercedatetimeactivity.value",
				new HashSet<string>()
			},
			{
				"coerceintactivity",
				new HashSet<string> { "__context", "coercionfunction" }
			},
			{
				"delayuntilactivity",
				new HashSet<string> { "__context", "until" }
			},
			{
				"createitemactivity",
				new HashSet<string> { "itemproperties", "__context", "newitemid", "overwrite", "listid" }
			},
			{
				"addtohashtableactivity.value",
				new HashSet<string>()
			},
			{
				"ontaskpending",
				new HashSet<string>()
			},
			{
				"extractsubstringfromstartactivity",
				new HashSet<string> { "__context", "length", "stringval", "substringvariable" }
			},
			{
				"groupassignedtask",
				new HashSet<string> { "__context", "contenttypeid", "title", "assignedto" }
			},
			{
				"waitforactivity",
				new HashSet<string> { "operator", "__context", "__listitem", "fieldname", "__listid" }
			},
			{
				"rootworkflowactivitywithdata",
				new HashSet<string> { "class", "xmlns", "ns1", "ns2", "ns3", "x", "ns0" }
			},
			{
				"undocheckoutitemactivity",
				new HashSet<string> { "__context", "listid", "listitem" }
			},
			{
				"copyitemactivity",
				new HashSet<string> { "__context", "listid", "overwrite", "listitem", "tolistid" }
			},
			{
				"waitforitemchanged",
				new HashSet<string> { "__context" }
			},
			{
				"terminateactivity",
				new HashSet<string> { "error" }
			},
			{
				"addtoarraylistactivity",
				new HashSet<string> { "value", "name", "returnvalue" }
			},
			{
				"todoitemtask",
				new HashSet<string> { "__context", "contenttypeid", "title", "assignedto" }
			},
			{
				"commentactivity",
				new HashSet<string> { "commenttext" }
			},
			{
				"extractsubstringfromindexlengthactivity",
				new HashSet<string> { "__context", "length", "index", "stringval", "substringvariable" }
			},
			{
				"setdocsetmoderationstatusactivity",
				new HashSet<string> { "__context", "__listitem", "comments", "moderationstatus", "__listid" }
			},
			{
				"submitfileactivity",
				new HashSet<string> { "__context", "returnresult", "explanation", "__listitem", "action", "destination", "__listid" }
			},
			{
				"officetask",
				new HashSet<string>
				{
					"deletedtaskcount", "overduerepeat", "allowreassign", "deletetasksoncomplete", "contenttypeid", "duration", "taskprocessowner", "durationunit", "subject", "senddefaulttasknotifications",
					"taskdeletedoutcome", "taskprocessname", "name", "cc", "expandgroups", "comments", "__context", "assignedto", "allowchangerequest", "listid",
					"__activationproperties", "permissionset", "duedate", "taskprocesswascanceled", "outcomes", "itemid", "overduerepeattimes"
				}
			},
			{
				"setvariableactivity.variable",
				new HashSet<string>()
			},
			{
				"declarerecordactivity",
				new HashSet<string> { "__context", "__listitem", "__listid" }
			},
			{
				"findvalueactivity",
				new HashSet<string> { "__context", "externallistid", "externalfieldname", "returnvalue", "valuetype" }
			},
			{
				"ifelseactivity",
				new HashSet<string>()
			},
			{
				"delayforactivity",
				new HashSet<string> { "hours", "minutes", "days" }
			},
			{
				"ontaskprocesspending",
				new HashSet<string>()
			},
			{
				"rootworkflowactivitywithdata.workflowfields",
				new HashSet<string>()
			},
			{
				"parallelactivity",
				new HashSet<string>()
			},
			{
				"findvalueactivity.findvalue",
				new HashSet<string>()
			},
			{
				"ontaskexpired",
				new HashSet<string>()
			},
			{
				"ifelsebranchactivity.condition",
				new HashSet<string>()
			},
			{
				"addtohashtableactivity",
				new HashSet<string> { "collection", "key", "valuetype" }
			},
			{
				"cleararraylistactivity",
				new HashSet<string> { "returnvalue" }
			},
			{
				"ontaskcompleted",
				new HashSet<string>()
			},
			{
				"setmoderationstatusactivity",
				new HashSet<string> { "__context", "__listitem", "comments", "moderationstatus", "__listid" }
			},
			{
				"coerceintactivity.value",
				new HashSet<string>()
			},
			{
				"extractsubstringfromendactivity",
				new HashSet<string> { "__context", "length", "stringval", "substringvariable" }
			},
			{
				"ruleconditionreference",
				new HashSet<string> { "conditionname" }
			},
			{
				"setvariableactivity",
				new HashSet<string> { "valuetype" }
			},
			{
				"coercedoubleactivity",
				new HashSet<string> { "__context", "coercionfunction" }
			},
			{
				"submitdocsetactivity",
				new HashSet<string> { "__context", "returnresult", "explanation", "__listitem", "action", "destination", "__listid" }
			},
			{
				"dateintervalactivity",
				new HashSet<string> { "__context", "date2value", "date1value", "units", "timevariable" }
			},
			{
				"correlationtoken",
				new HashSet<string> { "owneractivityname", "wf0" }
			},
			{
				"deletepreviousversionsactivity",
				new HashSet<string> { "__context", "__listitem", "__listid" }
			},
			{
				"applyactivation",
				new HashSet<string> { "__context", "__workflowproperties", "__workflowproperties" }
			},
			{
				"activitybind",
				new HashSet<string> { "path", "xmlns" }
			},
			{
				"sequenceactivity",
				new HashSet<string>()
			},
			{
				"mathactivity.operand1",
				new HashSet<string>()
			},
			{
				"coercedoubleactivity.value",
				new HashSet<string>()
			},
			{
				"waitforitemdeleted",
				new HashSet<string> { "__context" }
			},
			{
				"settimefieldactivity",
				new HashSet<string> { "__context", "hours", "datevalue", "minutes", "datevariable" }
			},
			{
				"boolean",
				new HashSet<string>()
			},
			{
				"deleteitemactivity",
				new HashSet<string> { "__context", "listid", "listitem" }
			},
			{
				"updateitemactivity",
				new HashSet<string> { "__context", "listid", "listitem", "itemproperties" }
			},
			{
				"checkexitconditions",
				new HashSet<string>()
			},
			{
				"waitforactivity.value",
				new HashSet<string>()
			},
			{
				"onworkflowactivated",
				new HashSet<string> { "workflowid", "workflowproperties" }
			},
			{
				"mathactivity.operand2",
				new HashSet<string>()
			},
			{
				"workflowdatafield",
				new HashSet<string> { "type" }
			},
			{
				"extractsubstringfromindexactivity",
				new HashSet<string> { "__context", "index", "stringval", "substringvariable" }
			},
			{
				"waitfordocumentstatusactivity",
				new HashSet<string> { "__context", "documentstatus", "__listitem", "comments", "__listid" }
			},
			{
				"coercestringactivity",
				new HashSet<string> { "__context", "coercionfunction" }
			},
			{
				"collectdatatask",
				new HashSet<string> { "__context", "contenttypeid", "title", "outproperties", "taskid", "inproperties", "assignedto" }
			},
			{
				"double",
				new HashSet<string>()
			},
			{
				"addtimetodateactivity",
				new HashSet<string> { "__context", "addvalue", "datevalue", "datevariable", "units" }
			},
			{
				"docsetsnapshotactivity",
				new HashSet<string> { "__context", "majorminor", "__listitem", "comments", "__listid" }
			},
			{
				"ontaskprocesscompleted",
				new HashSet<string> { "description" }
			},
			{
				"mathactivity.variable",
				new HashSet<string>()
			},
			{
				"sendtaskemail",
				new HashSet<string> { "__context", "bcc", "to", "body", "cc", "__activationproperties", "subject" }
			},
			{
				"ontaskprocesscanceled",
				new HashSet<string> { "description" }
			},
			{
				"coercedatetimeactivity",
				new HashSet<string> { "__context", "coercionfunction" }
			},
			{
				"deletedraftsactivity",
				new HashSet<string> { "__context", "__listitem", "__listid" }
			},
			{
				"mathactivity",
				new HashSet<string> { "operator", "valuetype" }
			},
			{
				"setfieldactivity.value",
				new HashSet<string>()
			},
			{
				"lookupmanagerofactivity",
				new HashSet<string> { "__context", "uservalue", "returnvalue" }
			},
			{
				"dynamicstringactivity",
				new HashSet<string> { "__context", "value" }
			},
			{
				"setvariableactivity.value",
				new HashSet<string>()
			},
			{
				"ontaskprocessstarted",
				new HashSet<string> { "description" }
			},
			{
				"coercestringactivity.value",
				new HashSet<string>()
			},
			{
				"checkinitemactivity",
				new HashSet<string> { "__context", "listid", "comment", "listitem" }
			},
			{
				"ruledefinitions",
				new HashSet<string> { "xmlns" }
			},
			{
				"ruleexpressioncondition",
				new HashSet<string>()
			},
			{
				"codebinaryoperatorexpression",
				new HashSet<string> { "operator" }
			},
			{
				"codemethodreferenceexpression",
				new HashSet<string> { "methodname" }
			},
			{
				"workflowcodetypereferenceexpression",
				new HashSet<string> { "qualifiedname", "type" }
			},
			{
				"codefieldreferenceexpression",
				new HashSet<string> { "fieldname" }
			},
			{
				"codepropertyreferenceexpression",
				new HashSet<string> { "propertyname" }
			},
			{
				"workflowancestorreferenceexpression",
				new HashSet<string> { "qualifiedtypename", "ancestorname" }
			},
			{
				"datetime",
				new HashSet<string>()
			},
			{
				"addlistitempermissionsactivity",
				new HashSet<string> { "__context", "users", "roles", "listid", "listitem" }
			},
			{
				"impersonationsequenceactivity",
				new HashSet<string> { "sequencefaulting", "activechildqualifiedname", "runas", "__context" }
			},
			{
				"persistoncloseactivity",
				new HashSet<string>()
			},
			{
				"addarrayintoarraylistactivity",
				new HashSet<string> { "returnvalue", "value" }
			},
			{
				"replacelistitempermissionsactivity",
				new HashSet<string> { "__context", "users", "roles", "listid", "listitem" }
			},
			{
				"buildstringactivity",
				new HashSet<string> { "variable", "stringvalue" }
			},
			{
				"removelistitempermissionsactivity",
				new HashSet<string> { "__context", "users", "roles", "listid", "listitem" }
			},
			{
				"coercebooleanactivity",
				new HashSet<string> { "__context", "coercionfunction" }
			},
			{
				"coercebooleanactivity.value",
				new HashSet<string>()
			},
			{
				"coercedurationunitactivity",
				new HashSet<string>()
			},
			{
				"coercespitemkeyactivity",
				new HashSet<string>()
			},
			{
				"currentdateactivity",
				new HashSet<string>()
			},
			{
				"findactivity",
				new HashSet<string>()
			},
			{
				"forwardtask",
				new HashSet<string>()
			},
			{
				"getuserprofileactivity",
				new HashSet<string>()
			},
			{
				"inheritlistitemparentpermissionsactivity",
				new HashSet<string>()
			},
			{
				"int32",
				new HashSet<string>()
			},
			{
				"rescindtask",
				new HashSet<string>()
			},
			{
				"settaskfield",
				new HashSet<string>()
			}
		};

		// Token: 0x0400EEFD RID: 61181
		private static bool _recursing;

		// Token: 0x0400EEFE RID: 61182
		private static Hashtable _referencedAssemblies;

		// Token: 0x020024BA RID: 9402
		private sealed class SubCompiler : MarshalByRefObject
		{
			// Token: 0x06016F92 RID: 94098 RVA: 0x008C4FA2 File Offset: 0x008C31A2
			public override object InitializeLifetimeService()
			{
				return null;
			}

			// Token: 0x06016F94 RID: 94100 RVA: 0x008C51B8 File Offset: 0x008C33B8
			public void DoCompile(WorkflowCompilerParameters parameters, string xomlSource, string assemblyName, ref CompilationPacket packet, ref DirectoryInfo tempDir)
			{
				tempDir = null;
				string pathToAssembly = null;
				DirectoryInfo tempDirAnon = null;
				CompilerErrorCollection errors = null;
				int num = -1;
				try
				{
					WorkflowCompiler compiler = new WorkflowCompiler();
					parameters.TempFiles.KeepFiles = false;
					num = 0;
					SPNoCodeXomlCompiler.SubCompiler.AddReferenceableAssemblies(parameters);
					num = 1;
					WorkflowCompilerResults results = null;
					SecurityContext.RunAsProcess(delegate
					{
						string[] array = new string[1];
						string text2 = parameters.TempFiles.AddExtension("xoml", false);
						Stream stream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.Read);
						try
						{
							using (StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8))
							{
								streamWriter.Write(xomlSource);
								streamWriter.Flush();
							}
							array[0] = text2;
							if (assemblyName != null && assemblyName.Length > 0)
							{
								while (tempDirAnon == null)
								{
									try
									{
										tempDirAnon = Directory.CreateDirectory(Path.GetTempPath() + "\\" + Guid.NewGuid());
									}
									catch
									{
									}
								}
								parameters.OutputAssembly = tempDirAnon.FullName + "\\" + assemblyName;
							}
							try
							{
								results = compiler.Compile(parameters, array);
							}
							catch (FileLoadException ex2)
							{
								if (Marshal.GetHRForException(ex2) == -2146233343)
								{
									ULSEvent.eventWSS_FailedToLoadAssemblyWithDifferentGrantSet.Send(assemblyName);
								}
								throw;
							}
							if (results != null)
							{
								errors = results.Errors;
								if (results.PathToAssembly != null)
								{
									pathToAssembly = results.PathToAssembly;
								}
							}
						}
						finally
						{
							stream.Close();
						}
					});
					packet.PathToAssembly = pathToAssembly;
					packet.Errors = errors;
				}
				catch (Exception ex)
				{
					string text = "Workflow Compile Failed: {0}";
					if (num == 0)
					{
						text = "Workflow Compile Failed while loading AuthorizedTypes from config: {0}";
					}
					ULS.SendTraceTag(2020435560U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, text, new object[] { ex.Message });
					throw new SPException(ex.Message);
				}
				finally
				{
					tempDir = tempDirAnon;
				}
			}

			// Token: 0x06016F95 RID: 94101 RVA: 0x008C52E0 File Offset: 0x008C34E0
			private static void AddReferenceableAssemblies(WorkflowCompilerParameters theParameters)
			{
				foreach (object obj in SPNoCodeXomlCompiler.ReferencedAssemblies)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionaryEntry.Key != null && dictionaryEntry.Value != null)
					{
						theParameters.ReferencedAssemblies.Add(((Assembly)dictionaryEntry.Value).Location);
					}
				}
			}
		}

		// Token: 0x020024BB RID: 9403
		private sealed class ActivityBindCheck
		{
			// Token: 0x06016F96 RID: 94102 RVA: 0x008C5360 File Offset: 0x008C3560
			private int FindPart(int start, string partToFind, string[] parts, bool stopOnFirstMismatch = false)
			{
				if (start < 0)
				{
					return -1;
				}
				for (int i = start; i < parts.Length; i++)
				{
					if (!string.IsNullOrWhiteSpace(parts[i]))
					{
						if (string.IsNullOrEmpty(partToFind) || string.Compare(partToFind, parts[i], StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							return i;
						}
						if (stopOnFirstMismatch)
						{
							return -1;
						}
					}
				}
				return -1;
			}

			// Token: 0x06016F97 RID: 94103 RVA: 0x008C53B4 File Offset: 0x008C35B4
			public ActivityBindCheck(string fromProp, string bindValue)
			{
				this.FromProp = fromProp.Trim();
				try
				{
					string[] array = bindValue.Trim().Split(this.delimiters);
					int num = this.FindPart(0, "activitybind", array, true);
					num = this.FindPart(num + 1, "", array, false);
					if (string.Compare("path", array[num], StringComparison.InvariantCultureIgnoreCase) != 0)
					{
						if (string.Compare("name", array[num], StringComparison.InvariantCultureIgnoreCase) == 0)
						{
							num = this.FindPart(num + 1, "", array, false);
						}
						this.ToId = array[num];
						num = this.FindPart(num + 1, "path", array, true);
						num = this.FindPart(num + 1, "", array, false);
						this.ToProp = array[num];
					}
					else
					{
						num = this.FindPart(num + 1, "", array, false);
						this.ToProp = array[num];
						num = this.FindPart(num + 1, "name", array, true);
						num = this.FindPart(num + 1, "", array, false);
						this.ToId = array[num];
					}
				}
				catch
				{
					this.ToId = string.Empty;
					this.ToProp = string.Empty;
				}
			}

			// Token: 0x17006DEC RID: 28140
			// (get) Token: 0x06016F98 RID: 94104 RVA: 0x008C54F4 File Offset: 0x008C36F4
			// (set) Token: 0x06016F99 RID: 94105 RVA: 0x008C54FC File Offset: 0x008C36FC
			public string FromId
			{
				get
				{
					return this.fromId;
				}
				set
				{
					this.fromId = value.Trim();
				}
			}

			// Token: 0x17006DED RID: 28141
			// (get) Token: 0x06016F9A RID: 94106 RVA: 0x008C550A File Offset: 0x008C370A
			public string BindTo
			{
				get
				{
					return this.ToId + "/" + this.ToProp;
				}
			}

			// Token: 0x17006DEE RID: 28142
			// (get) Token: 0x06016F9B RID: 94107 RVA: 0x008C5522 File Offset: 0x008C3722
			public string BindFrom
			{
				get
				{
					return this.FromId + "/" + this.FromProp;
				}
			}

			// Token: 0x06016F9C RID: 94108 RVA: 0x008C553C File Offset: 0x008C373C
			private int GetBindLength(Dictionary<string, SPNoCodeXomlCompiler.ActivityBindCheck> allBinds, int depth)
			{
				if (this.resolved)
				{
					if (this.bindLength >= 50)
					{
						ULS.SendTraceTag(4576475U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Found Recursive XOML node at {0},{1}", new object[] { this.BindFrom, this.BindTo });
					}
					return this.bindLength;
				}
				this.bindLength = 50;
				this.resolved = true;
				if (depth >= 50)
				{
					ULS.SendTraceTag(4576476U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Found MaxBindLength XOML node at {0},{1}", new object[] { this.BindFrom, this.BindTo });
					return this.bindLength;
				}
				SPNoCodeXomlCompiler.ActivityBindCheck activityBindCheck;
				if (!allBinds.TryGetValue(this.BindTo, out activityBindCheck))
				{
					this.bindLength = 1;
				}
				else
				{
					this.bindLength = 1 + activityBindCheck.GetBindLength(allBinds, depth + 1);
				}
				return this.bindLength;
			}

			// Token: 0x06016F9D RID: 94109 RVA: 0x008C5610 File Offset: 0x008C3810
			public bool Validate(Dictionary<string, SPNoCodeXomlCompiler.ActivityBindCheck> allBinds)
			{
				bool flag = this.GetBindLength(allBinds, 0) < 50;
				if (!flag)
				{
					ULS.SendTraceTag(4576477U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Found poorly formed XOML node at {0},{1}", new object[] { this.BindFrom, this.BindTo });
				}
				return flag;
			}

			// Token: 0x0400EF04 RID: 61188
			private const int MaxBindLength = 50;

			// Token: 0x0400EF05 RID: 61189
			private string fromId;

			// Token: 0x0400EF06 RID: 61190
			private string FromProp;

			// Token: 0x0400EF07 RID: 61191
			private string ToId;

			// Token: 0x0400EF08 RID: 61192
			private string ToProp;

			// Token: 0x0400EF09 RID: 61193
			private int bindLength;

			// Token: 0x0400EF0A RID: 61194
			private bool resolved;

			// Token: 0x0400EF0B RID: 61195
			private readonly char[] delimiters = new char[] { '{', ' ', ',', '=', '}' };
		}

		// Token: 0x020024BC RID: 9404
		private sealed class ActivityBindCheckCollection : List<SPNoCodeXomlCompiler.ActivityBindCheck>
		{
		}

		// Token: 0x020024BD RID: 9405
		private sealed class ActivityBindCheckGroup : Dictionary<string, SPNoCodeXomlCompiler.ActivityBindCheck>
		{
			// Token: 0x06016F9F RID: 94111 RVA: 0x008C5668 File Offset: 0x008C3868
			public void AddRange(string fromId, SPNoCodeXomlCompiler.ActivityBindCheckCollection range)
			{
				if (string.IsNullOrEmpty(fromId))
				{
					return;
				}
				foreach (SPNoCodeXomlCompiler.ActivityBindCheck activityBindCheck in range)
				{
					activityBindCheck.FromId = fromId;
					base.Add(activityBindCheck.BindFrom, activityBindCheck);
				}
			}

			// Token: 0x06016FA0 RID: 94112 RVA: 0x008C56CC File Offset: 0x008C38CC
			public bool Validate()
			{
				foreach (KeyValuePair<string, SPNoCodeXomlCompiler.ActivityBindCheck> keyValuePair in this)
				{
					if (!keyValuePair.Value.Validate(this))
					{
						ULS.SendTraceTag(4576478U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "This XOML has errors in node: {0}.  It will not be run.", new object[] { keyValuePair.Key });
						return false;
					}
				}
				return true;
			}
		}
	}
}
