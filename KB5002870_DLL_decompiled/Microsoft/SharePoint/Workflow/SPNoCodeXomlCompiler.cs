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

namespace Microsoft.SharePoint.Workflow;

internal class SPNoCodeXomlCompiler
{
	private sealed class SubCompiler : MarshalByRefObject
	{
		public override object InitializeLifetimeService()
		{
			return null;
		}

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
				AddReferenceableAssemblies(parameters);
				num = 1;
				WorkflowCompilerResults results = null;
				SecurityContext.RunAsProcess(delegate
				{
					string[] array = new string[1];
					string text = parameters.TempFiles.AddExtension("xoml", keepFile: false);
					Stream stream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read);
					try
					{
						using (StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8))
						{
							streamWriter.Write(xomlSource);
							streamWriter.Flush();
						}
						array[0] = text;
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
						catch (FileLoadException e)
						{
							if (Marshal.GetHRForException(e) == -2146233343)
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
				string output = "Workflow Compile Failed: {0}";
				if (num == 0)
				{
					output = "Workflow Compile Failed while loading AuthorizedTypes from config: {0}";
				}
				ULS.SendTraceTag(2020435560u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, output, ex.Message);
				throw new SPException(ex.Message);
			}
			finally
			{
				tempDir = tempDirAnon;
			}
		}

		private static void AddReferenceableAssemblies(WorkflowCompilerParameters theParameters)
		{
			foreach (DictionaryEntry referencedAssembly in ReferencedAssemblies)
			{
				if (referencedAssembly.Key != null && referencedAssembly.Value != null)
				{
					theParameters.ReferencedAssemblies.Add(((Assembly)referencedAssembly.Value).Location);
				}
			}
		}
	}

	private sealed class ActivityBindCheck
	{
		private const int MaxBindLength = 50;

		private string fromId;

		private string FromProp;

		private string ToId;

		private string ToProp;

		private int bindLength;

		private bool resolved;

		private readonly char[] delimiters = new char[5] { '{', ' ', ',', '=', '}' };

		public string FromId
		{
			get
			{
				return fromId;
			}
			set
			{
				fromId = value.Trim();
			}
		}

		public string BindTo => ToId + "/" + ToProp;

		public string BindFrom => FromId + "/" + FromProp;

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

		public ActivityBindCheck(string fromProp, string bindValue)
		{
			FromProp = fromProp.Trim();
			try
			{
				string[] array = bindValue.Trim().Split(delimiters);
				int num = FindPart(0, "activitybind", array, stopOnFirstMismatch: true);
				num = FindPart(num + 1, "", array);
				if (string.Compare("path", array[num], StringComparison.InvariantCultureIgnoreCase) != 0)
				{
					if (string.Compare("name", array[num], StringComparison.InvariantCultureIgnoreCase) == 0)
					{
						num = FindPart(num + 1, "", array);
					}
					ToId = array[num];
					num = FindPart(num + 1, "path", array, stopOnFirstMismatch: true);
					num = FindPart(num + 1, "", array);
					ToProp = array[num];
				}
				else
				{
					num = FindPart(num + 1, "", array);
					ToProp = array[num];
					num = FindPart(num + 1, "name", array, stopOnFirstMismatch: true);
					num = FindPart(num + 1, "", array);
					ToId = array[num];
				}
			}
			catch
			{
				ToId = string.Empty;
				ToProp = string.Empty;
			}
		}

		private int GetBindLength(Dictionary<string, ActivityBindCheck> allBinds, int depth)
		{
			if (resolved)
			{
				if (bindLength >= 50)
				{
					ULS.SendTraceTag(4576475u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Found Recursive XOML node at {0},{1}", BindFrom, BindTo);
				}
				return bindLength;
			}
			bindLength = 50;
			resolved = true;
			if (depth >= 50)
			{
				ULS.SendTraceTag(4576476u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Found MaxBindLength XOML node at {0},{1}", BindFrom, BindTo);
				return bindLength;
			}
			if (!allBinds.TryGetValue(BindTo, out var value))
			{
				bindLength = 1;
			}
			else
			{
				bindLength = 1 + value.GetBindLength(allBinds, depth + 1);
			}
			return bindLength;
		}

		public bool Validate(Dictionary<string, ActivityBindCheck> allBinds)
		{
			bool flag = GetBindLength(allBinds, 0) < 50;
			if (!flag)
			{
				ULS.SendTraceTag(4576477u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Found poorly formed XOML node at {0},{1}", BindFrom, BindTo);
			}
			return flag;
		}
	}

	private sealed class ActivityBindCheckCollection : List<ActivityBindCheck>
	{
	}

	private sealed class ActivityBindCheckGroup : Dictionary<string, ActivityBindCheck>
	{
		public void AddRange(string fromId, ActivityBindCheckCollection range)
		{
			if (string.IsNullOrEmpty(fromId))
			{
				return;
			}
			foreach (ActivityBindCheck item in range)
			{
				item.FromId = fromId;
				Add(item.BindFrom, item);
			}
		}

		public bool Validate()
		{
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, ActivityBindCheck> current = enumerator.Current;
					if (!current.Value.Validate(this))
					{
						ULS.SendTraceTag(4576478u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "This XOML has errors in node: {0}.  It will not be run.", current.Key);
						return false;
					}
				}
			}
			return true;
		}
	}

	private static readonly Guid SPNoCodeXomlCompilerNoNewAppDomainKillSwitch = new Guid("F4424303-B056-4A65-9707-A1289683A8EC");

	private static readonly Guid SPNoCodeXomlCompilerDomainUnloadKillSwitch = new Guid("2CEA8AF4-903F-4E04-B0E0-1982BEA3B8C3");

	private static readonly HashSet<string> commonAuthorizedAttributes = new HashSet<string> { "ns0", "ns1", "ns2", "ns3", "name", "description", "p4", "p5" };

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

	private static bool _recursing;

	private static Hashtable _referencedAssemblies;

	public static Hashtable ReferencedAssemblies
	{
		get
		{
			if (_referencedAssemblies == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (_referencedAssemblies == null)
					{
						_referencedAssemblies = new Hashtable();
						List<AuthorizedType> authorizedTypesNoSite = SPWorkflowManager.GetAuthorizedTypesNoSite("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
						if (authorizedTypesNoSite != null)
						{
							foreach (AuthorizedType item in authorizedTypesNoSite)
							{
								if (string.Compare(item.Authorized, "true", StringComparison.OrdinalIgnoreCase) != 0 || _referencedAssemblies.Contains(item.Assembly))
								{
									continue;
								}
								Assembly assembly = null;
								if (!string.IsNullOrEmpty(item.Assembly))
								{
									try
									{
										assembly = Assembly.Load(item.Assembly);
									}
									catch
									{
									}
								}
								if (null != assembly)
								{
									_referencedAssemblies.Add(item.Assembly, assembly);
								}
							}
						}
					}
				}
			}
			return _referencedAssemblies;
		}
	}

	public static bool AssemblyNameCouldBeNoCodeXoml(string assemblyName)
	{
		if (assemblyName != null && assemblyName.StartsWith("<Xoml"))
		{
			return assemblyName.EndsWith(".dll>");
		}
		return false;
	}

	public static Assembly LoadXomlAssembly(SPWorkflowAssociation association, SPWeb web)
	{
		string codeBesideAssm = association.TemplateIdSet.CodeBesideAssm;
		if (SPWorkflowNoCodeSupport.ConvertAssmNameToXomlAndRulesInfo(codeBesideAssm, out var docLibID, out var xomlID, out var xomlVer, out var rulesID, out var rulesVer))
		{
			byte[] array = null;
			byte[] rulesBytes = null;
			bool flag = true;
			if (association.BaseTemplate.IsDeclarative && !association.BaseTemplate.IsPrivateTemplate && (string)association.BaseTemplate["Visibility"] == "RootPublic")
			{
				web = web.Site.RootWeb;
			}
			if (!SPKillSwitch.IsActivated(SPNoCodeXomlCompilerNoNewAppDomainKillSwitch, "7/24/2017", "SPNoCodeXomlCompilerNoNewAppDomainKillSwitch"))
			{
				if (association.BaseTemplate["CompileVersion"] != null)
				{
					Version version = new Version((string)association.BaseTemplate["CompileVersion"]);
					Version version2 = typeof(SPWinOeHostServices).Assembly.GetName().Version;
					flag = version.Major != version2.Major;
					try
					{
						ULS.SendTraceTag(23643018u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Generated Workflow Major Version: {0}. Force new app domain {1}", version.Major, flag);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(23951252u, ULSCat.msoulscat_WSS_Workflow, ex);
					}
				}
			}
			else if (association.BaseTemplate["CompileVersion"] != null)
			{
				Version version3 = new Version((string)association.BaseTemplate["CompileVersion"]);
				Version version4 = typeof(SPWinOeHostServices).Assembly.GetName().Version;
				flag = version3.Major != version4.Major;
			}
			array = SPWorkflowNoCodeSupport.LoadWorkflowBytes(web, docLibID, xomlID, xomlVer, out var userid);
			association.BaseTemplate.OwnerID = userid;
			if (rulesID >= 0)
			{
				ULS.SendTraceTag(3213391u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Loading rules on association '{0}', List={1}, ID={2}, Ver={3}", association.Name, docLibID.ToString(), rulesID.ToString(CultureInfo.InvariantCulture), rulesVer.ToString(CultureInfo.InvariantCulture));
				rulesBytes = SPWorkflowNoCodeSupport.LoadWorkflowBytes(web, docLibID, rulesID, rulesVer);
			}
			ULS.SendTraceTag(1701148209u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow on association '{0}' is about to be compiled", association.Name);
			CompilationPacket compilationPacket = CompileBytes(array, rulesBytes, doTestCompilation: false, codeBesideAssm.Substring(1, codeBesideAssm.Length - 2), web, flag);
			ULS.SendTraceTag(1702312049u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow on association '{0}' has been compiled", association.Name);
			CompilerErrorCollection errors = compilationPacket.Errors;
			if (errors.HasErrors && errors.Count > 0)
			{
				string text = BuildErrorString(errors);
				ULS.SendTraceTag(3213392u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow on association '{0}' compile had errors: {1}", association.Name, text);
				throw new SPException(text);
			}
			return compilationPacket.CompiledAssembly;
		}
		return null;
	}

	public static Assembly LoadXomlFallbackAssembly(string name, SPWeb web)
	{
		if (SPWorkflowNoCodeSupport.ConvertAssmNameToXomlAndRulesInfo(name, out var docLibID, out var xomlID, out var xomlVer, out var rulesID, out var rulesVer))
		{
			byte[] array = null;
			byte[] array2 = null;
			web = web.Site.RootWeb;
			if (xomlVer > SPFile.MAX_MINORVERSION || (rulesID >= 0 && rulesVer > SPFile.MAX_MINORVERSION))
			{
				return null;
			}
			array = SPWorkflowNoCodeSupport.LoadWorkflowFallbackBytes(web, docLibID, xomlID);
			if (array == null)
			{
				return null;
			}
			if (rulesID >= 0)
			{
				array2 = SPWorkflowNoCodeSupport.LoadWorkflowFallbackBytes(web, docLibID, rulesID);
				if (array2 == null)
				{
					return null;
				}
			}
			string assemblyName = name.Substring(1, name.Length - 5) + "fallback.dll";
			CompilationPacket compilationPacket = CompileBytes(array, array2, doTestCompilation: false, assemblyName, web, forceNewAppDomain: true);
			CompilerErrorCollection errors = compilationPacket.Errors;
			if (errors.HasErrors && errors.Count > 0)
			{
				throw new SPException(BuildErrorString(errors));
			}
			return compilationPacket.CompiledAssembly;
		}
		return null;
	}

	private static Dictionary<string, string> SanitizedNamespace(string namespaceName)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("namespace", string.Empty);
		dictionary.Add("assembly", string.Empty);
		dictionary.Add("version", string.Empty);
		dictionary.Add("culture", string.Empty);
		dictionary.Add("publickeytoken", string.Empty);
		Dictionary<string, string> dictionary2 = dictionary;
		string[] array = namespaceName.Split(':');
		string text = ((array.Length < 2) ? namespaceName : array[1]);
		string[] array2 = text.Trim().Split(',', ';');
		string[] array3 = array2;
		foreach (string text2 in array3)
		{
			string[] array4 = text2.Split('=');
			if (array4.Length == 2)
			{
				string key = array4[0].Trim().ToLower();
				if (dictionary2.ContainsKey(key) && string.IsNullOrEmpty(dictionary2[key]))
				{
					dictionary2[key] = array4[1].Trim().ToLower();
				}
			}
			else
			{
				dictionary2["namespace"] = text2.Trim();
			}
		}
		return dictionary2;
	}

	private static bool HasAssembly(string namespaceToCheck, AuthorizedType authorizedType)
	{
		try
		{
			if (!string.IsNullOrEmpty(authorizedType.Assembly))
			{
				Dictionary<string, string> dictionary = SanitizedNamespace(namespaceToCheck);
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2.Add("assembly", string.Empty);
				dictionary2.Add("version", string.Empty);
				dictionary2.Add("culture", string.Empty);
				dictionary2.Add("publickeytoken", string.Empty);
				Dictionary<string, string> dictionary3 = dictionary2;
				string[] array = authorizedType.Assembly.ToLower().Split(',');
				foreach (string text in array)
				{
					if (string.IsNullOrEmpty(text.Trim()))
					{
						continue;
					}
					string[] array2 = text.Split('=');
					if (array2.Length == 1)
					{
						dictionary3["assembly"] = text.Trim();
					}
					else if (array2.Length == 2)
					{
						string key = array2[0].Trim().ToLower();
						if (dictionary3.ContainsKey(key))
						{
							dictionary3[key] = array2[1].Trim().ToLower();
						}
					}
				}
				return (string.IsNullOrEmpty(dictionary["assembly"]) || dictionary["assembly"].Equals(dictionary3["assembly"])) && (string.IsNullOrEmpty(dictionary["version"]) || dictionary["version"].Equals(dictionary3["version"])) && (string.IsNullOrEmpty(dictionary["culture"]) || dictionary["culture"].Equals(dictionary3["culture"])) && (string.IsNullOrEmpty(dictionary["publickeytoken"]) || dictionary["publickeytoken"].Equals("null", StringComparison.InvariantCultureIgnoreCase) || dictionary["publickeytoken"].Equals(dictionary3["publickeytoken"]));
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(41534487u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Check assembly failed!", ex.ToString());
		}
		return false;
	}

	private static bool HasTypeNamespace(string namespaceToCheck, AuthorizedType authorizedType)
	{
		try
		{
			if (!string.IsNullOrEmpty(authorizedType.Namespace))
			{
				int num = authorizedType.Namespace.IndexOf("*");
				Dictionary<string, string> dictionary = SanitizedNamespace(namespaceToCheck);
				if (num > 0)
				{
					string text = authorizedType.Namespace.Substring(0, num - 1);
					return !string.IsNullOrEmpty(dictionary["namespace"]) && dictionary["namespace"].ToLower().StartsWith(text.ToLower());
				}
				return !string.IsNullOrEmpty(dictionary["namespace"]) && dictionary["namespace"].Equals(authorizedType.Namespace, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(41534488u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Check namespace failed!", ex.ToString());
		}
		return false;
	}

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
		string[] array = attributeValue.Split('{');
		if (array == null || array.Length < 2)
		{
			return true;
		}
		string[] array2 = array[1].Split(':');
		if (array2 == null || array2.Length < 2)
		{
			return true;
		}
		if (allNamespaces != null && allNamespaces.ContainsKey(array2[0]))
		{
			text = allNamespaces[array2[0]].NamespaceName;
			if (!text.ToLower().Contains("clr-namespace"))
			{
				return true;
			}
			bool flag = false;
			foreach (AuthorizedType authorizedType in authorizedTypes)
			{
				bool flag2 = HasAssembly(text, authorizedType);
				bool flag3 = HasTypeNamespace(text, authorizedType);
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
				ULS.SendTraceTag(506217685u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Block the namespace: {0}, type: {1}", text, array2[1]);
			}
			return flag;
		}
		return true;
	}

	private static bool IsAuthorizedType(XElement element, IList<AuthorizedType> authorizedTypes)
	{
		if (!element.Name.NamespaceName.ToLower().Contains("clr-namespace"))
		{
			return true;
		}
		bool flag = false;
		foreach (AuthorizedType authorizedType in authorizedTypes)
		{
			bool flag2 = HasAssembly(element.Name.NamespaceName, authorizedType);
			bool flag3 = HasTypeNamespace(element.Name.NamespaceName, authorizedType);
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
			ULS.SendTraceTag(506217684u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Block the namespace: {0}, type: {1}", element.Name.NamespaceName, element.Name.LocalName);
		}
		return flag;
	}

	private static bool IsGoodSetVariableActivityValueTypeValue(string value, IList<AuthorizedType> authorizedTypes)
	{
		value = value.Trim();
		Type type = Type.GetType(value, throwOnError: false);
		if (type == null)
		{
			return true;
		}
		bool result = false;
		foreach (AuthorizedType authorizedType in authorizedTypes)
		{
			bool flag = HasAssembly(type.Assembly.FullName, authorizedType);
			bool flag2 = HasTypeNamespace(type.Namespace, authorizedType);
			bool flag3 = authorizedType.TypeName == "*" || type.FullName.ToLowerInvariant().Contains(authorizedType.TypeName.ToLowerInvariant());
			if (flag && flag2 && flag3)
			{
				if (authorizedType.Authorized == "True")
				{
					result = true;
				}
				else if (authorizedType.Authorized == "False")
				{
					return false;
				}
			}
		}
		return result;
	}

	private static bool IsGoodSetVariableActivityValueType(XElement element, IList<AuthorizedType> authorizedTypes)
	{
		foreach (XAttribute item in element.Attributes())
		{
			if (XmlConvert.DecodeName(item.Name.LocalName).ToLower().Contains("valuetype") && !IsGoodSetVariableActivityValueTypeValue(item.Value, authorizedTypes))
			{
				return false;
			}
		}
		return true;
	}

	private static bool IsGoodWorkflowCodeTypeReferenceExpression(XElement element, IList<AuthorizedType> authorizedTypes)
	{
		foreach (XAttribute item in element.Attributes())
		{
			if (XmlConvert.DecodeName(item.Name.LocalName).ToLower().Contains("qualifiedname"))
			{
				string text = item.Value;
				if (text.StartsWith("{}", StringComparison.Ordinal))
				{
					text = text.Substring(2);
				}
				if (!IsGoodSetVariableActivityValueTypeValue(text, authorizedTypes))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool IsGoodValue(string value, IList<AuthorizedType> authorizedTypes)
	{
		try
		{
			value = value.Trim();
			if (value.StartsWith("{}", StringComparison.Ordinal))
			{
				value = value.Substring(2);
			}
			Type type = Type.GetType(value, throwOnError: false);
			if (type != null)
			{
				bool result = false;
				foreach (AuthorizedType authorizedType in authorizedTypes)
				{
					bool flag = HasAssembly(type.Assembly.FullName, authorizedType);
					bool flag2 = HasTypeNamespace(type.Namespace, authorizedType);
					bool flag3 = authorizedType.TypeName == "*" || type.FullName.ToLowerInvariant().Contains(authorizedType.TypeName.ToLowerInvariant());
					if (flag && flag2 && flag3)
					{
						if (authorizedType.Authorized == "True")
						{
							result = true;
						}
						else if (authorizedType.Authorized == "False")
						{
							return false;
						}
					}
				}
				return result;
			}
		}
		catch
		{
		}
		return true;
	}

	internal static bool IsGoodWorkflow(XmlReader xmlReader, SPWeb web = null)
	{
		try
		{
			long ticks = DateTime.Now.Ticks;
			Dictionary<string, IList<AuthorizedType>> dictionary = (Dictionary<string, IList<AuthorizedType>>)ConfigurationManager.GetSection("System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes");
			IList<AuthorizedType> authorizedTypes = ((dictionary != null || web == null) ? dictionary["v4.0"] : SPWorkflowManager.GetAuthorizedTypes(web.Site, "System.Workflow.ComponentModel.WorkflowCompiler/authorizedTypes"));
			long ticks2 = DateTime.Now.Ticks;
			ULS.SendTraceTag(41534489u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytesPERF: It took {0} ticks to load the authorized types.", (ticks2 - ticks).ToString());
			return IsGoodWorkflowCore(xmlReader, authorizedTypes);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(545275927u, ULSCat.msoulscat_WSS_Workflow, ex, "IsGoodWorkflow: Error retrieving authorized types");
			return false;
		}
	}

	public static bool IsGoodWorkflowCore(XmlReader xmlReader, IList<AuthorizedType> authorizedTypes)
	{
		try
		{
			XDocument xDocument = XDocument.Load(xmlReader);
			if (xDocument != null && xDocument.Declaration != null && xDocument.Declaration.Encoding != null && xDocument.Declaration.Encoding.ToLower() != "utf-8")
			{
				ULS.SendTraceTag(539566154u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml encoding: {0}", xDocument.Declaration.Encoding);
				return false;
			}
			Dictionary<string, XNamespace> allNamespaces = (from a in xDocument.Root.DescendantsAndSelf().Attributes()
				where a.IsNamespaceDeclaration
				group XNamespace.Get(a.Value) by (!(a.Name.Namespace == XNamespace.None)) ? a.Name.LocalName : string.Empty).ToDictionary((IGrouping<string, XNamespace> g) => g.Key, (IGrouping<string, XNamespace> g) => g.First());
			foreach (XElement item in xDocument.Descendants())
			{
				try
				{
					string text = XmlConvert.DecodeName(item.Name.LocalName).ToLower();
					if (!IsAuthorizedType(item, authorizedTypes))
					{
						ULS.SendTraceTag(41534490u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", item.ToString());
						return false;
					}
					if (text.Contains("setvariableactivity.valuetype") || text.Contains("workflowcodetypereferenceexpression.qualifiedname"))
					{
						string text2 = item.Value;
						if (text2.StartsWith("{}", StringComparison.Ordinal))
						{
							text2 = text2.Substring(2);
						}
						if (!IsGoodSetVariableActivityValueTypeValue(text2, authorizedTypes))
						{
							ULS.SendTraceTag(545275926u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", item.ToString());
							return false;
						}
					}
					if (item.ToString().ToLower().Contains("spusercodeworkflowactivity"))
					{
						ULS.SendTraceTag(527820999u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", item.ToString());
						return false;
					}
					string value = item.Value;
					if (!IsGoodValue(value, authorizedTypes))
					{
						ULS.SendTraceTag(544744586u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", item.ToString());
						return false;
					}
					try
					{
						IEnumerable<XNode> enumerable = item.Nodes();
						foreach (XNode item2 in enumerable)
						{
							try
							{
								if (item2.NodeType == XmlNodeType.Text)
								{
									string value2 = item2.ToString();
									if (!IsGoodValue(value2, authorizedTypes))
									{
										ULS.SendTraceTag(539566408u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", item.ToString());
										return false;
									}
								}
							}
							catch (Exception ex)
							{
								ULS.SendExceptionTag(539563988u, ULSCat.msoulscat_WSS_Workflow, ex, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking xoml node {0}", item2.ToString());
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(539566409u, ULSCat.msoulscat_WSS_Workflow, ex2, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking all possible text nodes, moving on anyway.");
					}
					foreach (XAttribute item3 in item.Attributes())
					{
						try
						{
							if (item3.Value.Length != 0 && item3.Value.Trim().StartsWith("{") && item3.Value.Trim().EndsWith("}") && !IsAuthorizedType(item3.Value, authorizedTypes, allNamespaces))
							{
								ULS.SendTraceTag(41534491u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml attribute: {0}", item3.Value);
								return false;
							}
							string value3 = item3.Value;
							if (!IsGoodValue(value3, authorizedTypes))
							{
								ULS.SendTraceTag(544744585u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Potentially malicious xoml node: {0}", item.ToString());
								return false;
							}
							string text3 = XmlConvert.DecodeName(item3.Name.LocalName).ToLower();
							string value4 = item3.Value;
							if (text.Contains("setvariableactivity") && text3.Contains("valuetype") && !IsGoodSetVariableActivityValueType(item, authorizedTypes))
							{
								ULS.SendTraceTag(562698256u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompiler.IsGoodWorkflow: Potentially malicious SetVariableActivity: {0}", item.ToString());
								return false;
							}
							if (text.Contains("workflowcodetypereferenceexpression") && text3.Contains("qualifiedname") && !IsGoodWorkflowCodeTypeReferenceExpression(item, authorizedTypes))
							{
								ULS.SendTraceTag(545275925u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompiler.IsGoodWorkflow: Potentially malicious WorkflowCodeTypeReferenceExpression: {0}", item.ToString());
								return false;
							}
							if (text3.Contains("interfacetype") || text3.Contains("targetworkflow"))
							{
								string pattern = "^[A-Za-z0-9_.]+$";
								Match match = Regex.Match(value4, pattern);
								if (!match.Success)
								{
									ULS.SendTraceTag(51516495u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompilter.IsGoodWorkflow: Potentially malicious xoml attribute: Name: {0}, Value: {1}", text3, value4);
									return false;
								}
								ULS.SendTraceTag(51643777u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompilter.IsGoodWorkflow: Logging potentially interesting attribute, Name: {0}, Value: {1}", text3, value4);
								if (text3.Contains("interfacetype"))
								{
									ULS.SendTraceTag(51643778u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "spNoCodeXomlCompilter.IsGoodWorkflow: Blocking usage of the interfacetype property: Name: {0}, Value: {1}", text3, value4);
									return false;
								}
							}
						}
						catch (Exception ex3)
						{
							ULS.SendExceptionTag(562698255u, ULSCat.msoulscat_WSS_Workflow, ex3, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking this attribute, moving on anyway.");
						}
					}
				}
				catch (Exception ex4)
				{
					ULS.SendExceptionTag(51692496u, ULSCat.msoulscat_WSS_Workflow, ex4, "spNoCodeXomlCompilter.IsGoodWorkflow: Failed checking this element, moving on anyway.");
				}
			}
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(41534492u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Error parsing xoml: {0}", ex5.ToString());
			return false;
		}
		return true;
	}

	public static CompilationPacket CompileBytes(byte[] xomlBytes, byte[] rulesBytes, bool doTestCompilation, string assemblyName, SPWeb web, bool forceNewAppDomain)
	{
		DirectoryInfo tempDir = null;
		WorkflowCompilerParameters parameters = new WorkflowCompilerParameters();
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
				Assembly[] array = assemblies;
				foreach (Assembly assembly in array)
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
				Encoding uTF = Encoding.UTF8;
				string text3 = uTF.GetString(xomlBytes);
				uint? userDefinedWorkflowMaximumComplexity = web.Site.WebApplication.UserDefinedWorkflowMaximumComplexity;
				int num = 0;
				bool flag = rulesBytes != null && rulesBytes.Length > 0;
				string text4 = null;
				try
				{
					if (text3 != null && SPFarm.Local.EnablePreParseSecurityCheckForWorkflow)
					{
						using XmlReader xmlReader = XmlReader.Create(new StringReader(text3));
						long ticks = DateTime.Now.Ticks;
						if (!IsGoodWorkflow(xmlReader, web))
						{
							ULS.SendTraceTag(41534498u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Web {0}, Site {1}, Tenant {2}, Error parsing xoml: {3}", web.Url, web.Site.Url, web.Site.SiteSubscription, text3);
							throw new InvalidOperationException("This feature has been temporarily disabled.");
						}
						ULS.SendTraceTag(41534499u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Xoml is safe.");
						if (flag)
						{
							string text5 = uTF.GetString(rulesBytes);
							if (text5 != null)
							{
								using XmlReader xmlReader2 = XmlReader.Create(new StringReader(text5));
								if (!IsGoodWorkflow(xmlReader2, web))
								{
									ULS.SendTraceTag(41534528u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Web {0}, Site {1}, Tenant {2}, Error parsing rules file: {3}", web.Url, web.Site.Url, web.Site.SiteSubscription, text5);
									throw new InvalidOperationException("This feature has been temporarily disabled.");
								}
								ULS.SendTraceTag(41534529u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes: Rules Xoml is safe.");
							}
						}
						long ticks2 = DateTime.Now.Ticks;
						ULS.SendTraceTag(41534530u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "CompileBytes PERF: Pre-Parse took {0} ticks", (ticks2 - ticks).ToString());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(41534535u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Workflow Compilation XPath killswitch resulted in an exception: {0}", ex.ToString());
					throw;
				}
				StringReader input = new StringReader(text3);
				using (XmlTextReader xmlTextReader = new XmlTextReader(input))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					if (xmlTextReader.MoveToContent() == XmlNodeType.Element && xmlTextReader.MoveToAttribute("x:Name"))
					{
						text4 = xmlTextReader.Value;
						xmlTextReader.MoveToElement();
					}
					if (userDefinedWorkflowMaximumComplexity.HasValue)
					{
						ActivityBindCheckGroup activityBindCheckGroup = new ActivityBindCheckGroup();
						using (XmlReader xmlReader3 = xmlTextReader.ReadSubtree())
						{
							while (xmlReader3.Read() && num <= userDefinedWorkflowMaximumComplexity)
							{
								if (xmlReader3.NodeType != XmlNodeType.Element || !xmlReader3.IsStartElement())
								{
									continue;
								}
								num++;
								string fromId = null;
								ActivityBindCheckCollection activityBindCheckCollection = new ActivityBindCheckCollection();
								for (int j = 0; j < xmlReader3.AttributeCount; j++)
								{
									xmlReader3.MoveToAttribute(j);
									if (xmlReader3.NodeType == XmlNodeType.Attribute && xmlReader3.Value.ToUpperInvariant().Contains("ACTIVITYBIND"))
									{
										num++;
										activityBindCheckCollection.Add(new ActivityBindCheck(xmlReader3.Name, xmlReader3.Value));
									}
									if (xmlReader3.NodeType == XmlNodeType.Attribute && xmlReader3.Name.ToUpperInvariant().EndsWith(":NAME"))
									{
										fromId = xmlReader3.Value;
									}
								}
								activityBindCheckGroup.AddRange(fromId, activityBindCheckCollection);
							}
						}
						if (!activityBindCheckGroup.Validate() && web.Site.WebApplication.BlockMalformedXOMLWorkflows)
						{
							ULS.SendTraceTag(4576474u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Workflow dll {0} failed to compile because it contains poorly formed XOML.", assemblyName);
							throw new SPException();
						}
					}
				}
				if (userDefinedWorkflowMaximumComplexity.HasValue && num > userDefinedWorkflowMaximumComplexity)
				{
					ULS.SendTraceTag(2418524u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} failed to compile because it exceeded UserDefinedWorkflowMaximumComplexity of {1}, nodecount of {2}", assemblyName, userDefinedWorkflowMaximumComplexity, num);
					throw new SPException();
				}
				ULS.SendTraceTag(3213393u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} starting compile with max complexity of {1}, nodecount of {2}", assemblyName, userDefinedWorkflowMaximumComplexity, num);
				if (!CompatibilityParser.IsValidLanguageIndependentIdentifier(text4))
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
						ULS.SendTraceTag(6893654u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} failed to create TempFileCollection at {1}, {2}.", assemblyName, parameters.TempFiles.TempDir, ex2.Message);
					}
				});
				if (flag)
				{
					WriteRules(parameters, rulesBytes, text4);
				}
				parameters.CompilerOptions += " /checktypes /nocode ";
				parameters.IncludeDebugInformation = false;
				bool flag2 = !forceNewAppDomain && AppDomain.CurrentDomain.SetupInformation.ConfigurationFile.EndsWith("\\web.config", StringComparison.InvariantCultureIgnoreCase);
				if (!flag2)
				{
					DoCompileNewAppDomain(parameters, text3, assemblyName, web, ref packet, ref tempDir);
				}
				if (flag2)
				{
					DoCompileSameAppDomain(parameters, text3, assemblyName, ref packet, ref tempDir);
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
			return packet;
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
					foreach (string tempFile in parameters.TempFiles)
					{
						try
						{
							File.Delete(tempFile);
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
							ULS.SendTraceTag(6893655u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow dll {0} failed to remove TempFiles in {1} , {2}", assemblyName, parameters.TempFiles.TempDir, ex3.Message);
						}
					}
				});
			}
			catch
			{
			}
		}
	}

	internal static void WriteRules(WorkflowCompilerParameters parameters, byte[] rulesBytes, string workflowClassName)
	{
		Encoding encoding = Encoding.UTF8;
		string rulesSource = encoding.GetString(rulesBytes);
		FileStream tempRulesFile = null;
		try
		{
			SecurityContext.RunAsProcess(delegate
			{
				string path = parameters.TempFiles.AddExtension("rules");
				tempRulesFile = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read);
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
		parameters.CompilerOptions = " /resource:\"" + tempRulesFile.Name + "\"," + workflowClassName + ".rules ";
	}

	public static void DoCompileSameAppDomain(WorkflowCompilerParameters parameters, string xomlSource, string assemblyName, ref CompilationPacket packet, ref DirectoryInfo tempDir)
	{
		SubCompiler subCompiler = new SubCompiler();
		subCompiler.DoCompile(parameters, xomlSource, assemblyName, ref packet, ref tempDir);
	}

	public static void DoCompileNewAppDomain(WorkflowCompilerParameters parameters, string xomlSource, string assemblyName, SPWeb web, ref CompilationPacket packet, ref DirectoryInfo tempDir)
	{
		Type compilerType = typeof(SubCompiler);
		AppDomain theDomain = null;
		DirectoryInfo tempDirAnon = null;
		CompilationPacket packetOut = new CompilationPacket();
		try
		{
			SecurityContext.RunAsProcess(delegate
			{
				AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
				AppDomainSetup appDomainSetup = new AppDomainSetup
				{
					ApplicationBase = setupInformation.ApplicationBase,
					ActivationArguments = setupInformation.ActivationArguments,
					AppDomainInitializer = setupInformation.AppDomainInitializer,
					AppDomainInitializerArguments = setupInformation.AppDomainInitializerArguments,
					ApplicationName = setupInformation.ApplicationName
				};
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
				appDomainSetup.ConfigurationFile = SPWorkflowManager.GetWorkflowConfigurationFile(web.Site, allowCreate: true);
				appDomainSetup.AppDomainInitializer = OnCreateAppDomain;
				theDomain = AppDomain.CreateDomain("WSSCompilerDomain", null, appDomainSetup);
				if (theDomain != null && theDomain.CreateInstanceAndUnwrap(compilerType.Assembly.FullName, compilerType.FullName) is SubCompiler subCompiler)
				{
					subCompiler.DoCompile(parameters, xomlSource, assemblyName, ref packetOut, ref tempDirAnon);
					SubCompiler subCompiler2 = null;
				}
			});
			tempDir = tempDirAnon;
			packet.PathToAssembly = packetOut.PathToAssembly;
			packet.Errors = packetOut.Errors;
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SPNoCodeXomlCompilerDomainUnloadKillSwitch, "7/28/2017", "SPNoCodeXomlCompilerDomainUnloadKillSwitch"))
			{
				ULS.SendExceptionTag(24156052u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
			throw;
		}
		finally
		{
			if (!SPKillSwitch.IsActivated(SPNoCodeXomlCompilerDomainUnloadKillSwitch, "7/28/2017", "SPNoCodeXomlCompilerDomainUnloadKillSwitch"))
			{
				for (int num = 0; num < 5; num++)
				{
					try
					{
						if (theDomain != null)
						{
							AppDomain.Unload(theDomain);
						}
						switch (num)
						{
						case 0:
							ULS.SendTraceTag(24156053u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on first attempt.");
							break;
						case 1:
							ULS.SendTraceTag(24156054u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on second attempt.");
							break;
						case 2:
							ULS.SendTraceTag(24156055u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on third attempt.");
							break;
						case 3:
							ULS.SendTraceTag(24156056u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on fourth attempt.");
							break;
						case 4:
							ULS.SendTraceTag(24156057u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "System.AppDomain.Unload succeeded on fifth attempt.");
							break;
						}
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(24156058u, ULSCat.msoulscat_WSS_Workflow, ex2);
						Thread.Sleep(5);
						continue;
					}
					break;
				}
			}
			else if (theDomain != null)
			{
				AppDomain.Unload(theDomain);
			}
		}
	}

	public static void OnCreateAppDomain(string[] args)
	{
		if (AppDomain.CurrentDomain.FriendlyName == "CompilerDomain")
		{
			AppDomain.CurrentDomain.AssemblyResolve += ResolveWorkflowAssembly;
		}
	}

	public static Assembly ResolveWorkflowAssembly(object sender, ResolveEventArgs args)
	{
		if (_recursing)
		{
			return null;
		}
		try
		{
			_recursing = true;
			string name = args.Name;
			AssemblyName assemblyName = SPAssemblyLoader.AssemblyNameFromString(name);
			if (assemblyName.GetPublicKeyToken() != null && assemblyName.GetPublicKeyToken().Length == 0)
			{
				assemblyName.SetPublicKeyToken(null);
			}
			Assembly assembly = Assembly.Load(assemblyName.FullName);
			if (ReferencedAssemblies[assembly.FullName] == null)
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
			_recursing = false;
		}
		return null;
	}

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
}
