using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F8F RID: 8079
	[Guid("80E10941-C4FE-4f93-9709-0153AE69A91E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDefaultSolutionValidator : SPSolutionValidator
	{
		// Token: 0x06013ED0 RID: 81616 RVA: 0x007B60AC File Offset: 0x007B42AC
		public SPDefaultSolutionValidator()
		{
		}

		// Token: 0x06013ED1 RID: 81617 RVA: 0x007B60B4 File Offset: 0x007B42B4
		public SPDefaultSolutionValidator(SPUserCodeService userCodeService)
			: this("SharePoint Default Solution Validator", userCodeService)
		{
		}

		// Token: 0x06013ED2 RID: 81618 RVA: 0x007B60C2 File Offset: 0x007B42C2
		private SPDefaultSolutionValidator(string name, SPUserCodeService userCodeService)
			: base(name, userCodeService)
		{
			base.Signature = 1;
		}

		// Token: 0x1700602F RID: 24623
		// (get) Token: 0x06013ED3 RID: 81619 RVA: 0x007B60D3 File Offset: 0x007B42D3
		public ICollection<string> ExcludedTypes
		{
			get
			{
				this.EnsureTypes();
				return this.m_configExcludedTypes;
			}
		}

		// Token: 0x17006030 RID: 24624
		// (get) Token: 0x06013ED4 RID: 81620 RVA: 0x007B60E1 File Offset: 0x007B42E1
		public ICollection<string> IncludedTypes
		{
			get
			{
				this.EnsureTypes();
				return this.m_configIncludedTypes;
			}
		}

		// Token: 0x17006031 RID: 24625
		// (get) Token: 0x06013ED5 RID: 81621 RVA: 0x007B60EF File Offset: 0x007B42EF
		// (set) Token: 0x06013ED6 RID: 81622 RVA: 0x007B60F7 File Offset: 0x007B42F7
		public bool ProhibitFinalizers
		{
			get
			{
				return this.m_configProhibitFinalizers;
			}
			set
			{
				this.m_configProhibitFinalizers = value;
				this.Update();
			}
		}

		// Token: 0x17006032 RID: 24626
		// (get) Token: 0x06013ED7 RID: 81623 RVA: 0x007B6106 File Offset: 0x007B4306
		// (set) Token: 0x06013ED8 RID: 81624 RVA: 0x007B610E File Offset: 0x007B430E
		public bool AllowAttributes
		{
			get
			{
				return this.m_configAllowAttributes;
			}
			set
			{
				this.m_configAllowAttributes = value;
				this.Update();
			}
		}

		// Token: 0x17006033 RID: 24627
		// (get) Token: 0x06013ED9 RID: 81625 RVA: 0x007B611D File Offset: 0x007B431D
		// (set) Token: 0x06013EDA RID: 81626 RVA: 0x007B6125 File Offset: 0x007B4325
		public bool AllowExceptions
		{
			get
			{
				return this.m_configAllowExceptions;
			}
			set
			{
				this.m_configAllowExceptions = value;
				this.Update();
			}
		}

		// Token: 0x17006034 RID: 24628
		// (get) Token: 0x06013EDB RID: 81627 RVA: 0x007B6134 File Offset: 0x007B4334
		public static SPDefaultSolutionValidator Local
		{
			get
			{
				SPUserCodeService local = SPUserCodeService.Local;
				foreach (SPSolutionValidator spsolutionValidator in local.SolutionValidators)
				{
					SPDefaultSolutionValidator spdefaultSolutionValidator = spsolutionValidator as SPDefaultSolutionValidator;
					if (spdefaultSolutionValidator != null)
					{
						return spdefaultSolutionValidator;
					}
				}
				return null;
			}
		}

		// Token: 0x06013EDC RID: 81628 RVA: 0x007B619C File Offset: 0x007B439C
		public void RestoreFactoryExcludedTypes()
		{
			this.EnsureTypes();
			foreach (string text in SPDefaultSolutionValidator.s_alwaysExcludedTypes)
			{
				if (!this.m_configExcludedTypes.Contains(text))
				{
					this.m_configExcludedTypes.Add(text);
				}
				else
				{
					ULS.SendTraceTag(3224979U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' excluded more than once.", new object[] { text });
				}
			}
			this.m_configExcludedTypes.Sort();
		}

		// Token: 0x06013EDD RID: 81629 RVA: 0x007B6230 File Offset: 0x007B4430
		public void RestoreFactoryIncludedTypes()
		{
			this.EnsureTypes();
			foreach (string text in SPDefaultSolutionValidator.s_alwaysIncludedTypes)
			{
				if (!this.m_configIncludedTypes.Contains(text))
				{
					this.m_configIncludedTypes.Add(text);
				}
				else
				{
					ULS.SendTraceTag(3224980U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' included more than once.", new object[] { text });
				}
			}
			this.m_configIncludedTypes.Sort();
		}

		// Token: 0x06013EDE RID: 81630 RVA: 0x007B62C4 File Offset: 0x007B44C4
		public override void ValidateSolution(SPSolutionValidationProperties properties)
		{
			properties.Valid = true;
		}

		// Token: 0x06013EDF RID: 81631 RVA: 0x007B62D0 File Offset: 0x007B44D0
		public override void ValidateAssembly(SPSolutionValidationProperties properties, SPSolutionFile assembly)
		{
			try
			{
				ReadOnlyCollection<byte> readOnlyCollection = assembly.OpenBinary();
				byte[] array = new byte[readOnlyCollection.Count];
				readOnlyCollection.CopyTo(array, 0);
				string text = this.ValidateBytes(ref array);
				if (text != null)
				{
					properties.Valid = false;
					properties.ValidationErrorMessage = SPResource.GetString("ErrorValidatingAssembly", new object[] { SPDefaultSolutionValidator.GetFileNameFromFilePath(assembly.Location) }) + "\n\n" + text;
					return;
				}
			}
			catch (Exception ex)
			{
				properties.Valid = false;
				properties.ValidationErrorMessage = SPResource.GetString("ErrorValidatingAssembly", new object[] { SPDefaultSolutionValidator.GetFileNameFromFilePath(assembly.Location) }) + "\n\n" + ex.Message;
				return;
			}
			properties.Valid = true;
		}

		// Token: 0x06013EE0 RID: 81632 RVA: 0x007B63A0 File Offset: 0x007B45A0
		private string ValidateBytes(ref byte[] fileBytes)
		{
			if (this.m_excludedTypes == null || this.m_includedTypes == null)
			{
				this.InitializeData();
			}
			SPAssemblyParser spassemblyParser = new SPAssemblyParser();
			spassemblyParser.SetAssemblyBytes(fileBytes);
			spassemblyParser.Parse();
			SPAssemblyMetaDataTable table = spassemblyParser.GetTable("TypeRef");
			if (table != null)
			{
				foreach (SPAssemblyMetaDataRow spassemblyMetaDataRow in table.Rows)
				{
					string stringData = spassemblyMetaDataRow.GetStringData("TypeName");
					string text = SPDefaultSolutionValidator.CanonicalizeType(stringData);
					string stringData2 = spassemblyMetaDataRow.GetStringData("TypeNamespace");
					string text2 = SPDefaultSolutionValidator.CanonicalizeType(stringData2 + "." + text);
					if (!this.m_includedTypes.ContainsKey(text2))
					{
						if (this.m_excludedTypes.ContainsKey(SPDefaultSolutionValidator.CanonicalizeType(stringData2)))
						{
							if (!string.IsNullOrEmpty(text) && (!text.StartsWith("assembly", StringComparison.Ordinal) || (8 != text.Length && !text.EndsWith("attribute", StringComparison.Ordinal))) && (!this.m_configAllowAttributes || !text.EndsWith("attribute", StringComparison.Ordinal)) && (!this.m_configAllowExceptions || !text.EndsWith("exception", StringComparison.Ordinal)) && (this.m_excludedTypes.ContainsKey(text2) || !this.m_hiddenIncludedTypes.ContainsKey(text2)))
							{
								return SPResource.GetString("ProhibitedType", new object[] { stringData2 + "." + stringData });
							}
						}
						else if (this.m_excludedTypes.ContainsKey(text2) && !this.m_hiddenIncludedTypes.ContainsKey(text2))
						{
							return SPResource.GetString("ProhibitedType", new object[] { stringData2 + "." + stringData });
						}
					}
				}
			}
			SPAssemblyMetaDataTable table2 = spassemblyParser.GetTable("MemberRef");
			foreach (SPAssemblyMetaDataRow spassemblyMetaDataRow2 in table2.Rows)
			{
				SPAssemblyMetaDataRow lookupRow = spassemblyMetaDataRow2.GetLookupRow("Class");
				if (lookupRow.Table.Id == SPAssemblyMetaDataTableId.TypeRef)
				{
					string text3 = spassemblyMetaDataRow2.GetStringData("Name");
					text3 = text3.TrimStart(new char[] { '.' });
					string text4 = SPDefaultSolutionValidator.CanonicalizeType(text3);
					string stringData3 = lookupRow.GetStringData("TypeName");
					string text5 = SPDefaultSolutionValidator.CanonicalizeType(stringData3);
					string stringData4 = lookupRow.GetStringData("TypeNamespace");
					string text6 = string.Concat(new string[] { stringData4, ".", stringData3, ".", text3 });
					string text7 = SPDefaultSolutionValidator.CanonicalizeType(text6);
					string text8 = SPDefaultSolutionValidator.CanonicalizeType(stringData4 + "." + stringData3);
					if (!this.m_includedTypes.ContainsKey(text7) && (!this.m_includedTypes.ContainsKey(text8) || this.m_excludedTypes.ContainsKey(text7)) && (!(text4 == "ctor") || this.m_excludedTypes.ContainsKey(text7) || this.m_excludedTypes.ContainsKey(text8) || !this.m_hiddenIncludedTypes.ContainsKey(text8)))
					{
						if (this.m_excludedTypes.ContainsKey(SPDefaultSolutionValidator.CanonicalizeType(stringData4)))
						{
							if (!string.IsNullOrEmpty(text5) && (!text5.StartsWith("assembly", StringComparison.Ordinal) || (8 != text5.Length && !text5.EndsWith("attribute", StringComparison.Ordinal)) || !(text4 == "ctor")) && (!this.m_configAllowAttributes || !text5.EndsWith("attribute", StringComparison.Ordinal) || !(text4 == "ctor")) && (!this.m_configAllowExceptions || !text5.EndsWith("exception", StringComparison.Ordinal) || !(text4 == "ctor")))
							{
								return SPResource.GetString("ProhibitedMember", new object[] { text6 });
							}
						}
						else if (this.m_excludedTypes.ContainsKey(text8) || this.m_excludedTypes.ContainsKey(text7))
						{
							return SPResource.GetString("ProhibitedMember", new object[] { text6 });
						}
					}
				}
			}
			if (this.m_configProhibitFinalizers)
			{
				SPAssemblyMetaDataTable table3 = spassemblyParser.GetTable("MethodDef");
				foreach (SPAssemblyMetaDataRow spassemblyMetaDataRow3 in table3.Rows)
				{
					string text9 = SPDefaultSolutionValidator.CanonicalizeType(spassemblyMetaDataRow3.GetStringData("Name"));
					if ("finalize" == text9)
					{
						return "ProhibitedFinalizer";
					}
				}
			}
			return null;
		}

		// Token: 0x06013EE1 RID: 81633 RVA: 0x007B68C4 File Offset: 0x007B4AC4
		private static string GetFileNameFromFilePath(string path)
		{
			int num = path.LastIndexOf('\\');
			if (num > 0)
			{
				return path.Substring(num + 1, path.Length - (num + 1));
			}
			return path;
		}

		// Token: 0x06013EE2 RID: 81634 RVA: 0x007B68F3 File Offset: 0x007B4AF3
		private static string CanonicalizeType(string type)
		{
			return type.ToLowerInvariant();
		}

		// Token: 0x06013EE3 RID: 81635 RVA: 0x007B68FC File Offset: 0x007B4AFC
		private void InitializeData()
		{
			this.EnsureTypes();
			this.m_excludedTypes = new Dictionary<string, bool>();
			this.m_includedTypes = new Dictionary<string, bool>();
			this.m_hiddenIncludedTypes = new Dictionary<string, bool>();
			foreach (string text in this.m_configExcludedTypes)
			{
				if (!this.m_excludedTypes.ContainsKey(text))
				{
					this.m_excludedTypes.Add(text, true);
				}
				else
				{
					ULS.SendTraceTag(3224981U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' excluded more than once.", new object[] { text });
				}
			}
			foreach (string text2 in this.m_configIncludedTypes)
			{
				if (!this.m_includedTypes.ContainsKey(text2))
				{
					this.m_includedTypes.Add(text2, true);
				}
				else
				{
					ULS.SendTraceTag(3224982U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' included more than once.", new object[] { text2 });
				}
				int num = text2.LastIndexOf('.');
				if (num >= 1)
				{
					string text3 = text2.Substring(0, num);
					if (!this.m_hiddenIncludedTypes.ContainsKey(text3))
					{
						this.m_hiddenIncludedTypes.Add(text3, true);
					}
					else
					{
						ULS.SendTraceTag(3224983U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' hidden included more than once.", new object[] { text2 });
					}
				}
			}
		}

		// Token: 0x06013EE4 RID: 81636 RVA: 0x007B6A90 File Offset: 0x007B4C90
		private void EnsureTypes()
		{
			if (this.m_configExcludedTypes == null || this.m_configIncludedTypes == null)
			{
				this.m_configExcludedTypes = new List<string>();
				this.m_configIncludedTypes = new List<string>();
				this.m_configProhibitFinalizers = true;
				this.m_configAllowAttributes = true;
				this.m_configAllowExceptions = true;
				foreach (string text in SPDefaultSolutionValidator.s_alwaysExcludedTypes)
				{
					if (!this.m_configExcludedTypes.Contains(text))
					{
						this.m_configExcludedTypes.Add(text);
					}
					else
					{
						ULS.SendTraceTag(3224984U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' excluded more than once.", new object[] { text });
					}
				}
				foreach (string text2 in SPDefaultSolutionValidator.s_alwaysIncludedTypes)
				{
					if (!this.m_configIncludedTypes.Contains(text2))
					{
						this.m_configIncludedTypes.Add(text2);
					}
					else
					{
						ULS.SendTraceTag(3224985U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' included more than once.", new object[] { text2 });
					}
				}
				this.m_configExcludedTypes.Sort();
				this.m_configIncludedTypes.Sort();
			}
		}

		// Token: 0x0400D114 RID: 53524
		private const string VALIDATOR_NAME = "SharePoint Default Solution Validator";

		// Token: 0x0400D115 RID: 53525
		private Dictionary<string, bool> m_excludedTypes;

		// Token: 0x0400D116 RID: 53526
		private static ICollection<string> s_alwaysExcludedTypes = new List<string>
		{
			"microsoft.sqlserver", "microsoft.win32", "system.array.createinstance", "system.data.sql", "system.data.sqlclient", "system.data.sqltypes", "system.delegates", "system.io.pipes", "system.io.ports", "system.reflection",
			"system.runtime.interopservices", "system.runtime.remoting", "system.threading", "system.type.gettype", "system.type.invokemember", "microsoft.businessdata.infrastructure", "microsoft.businessdata.infrastructure.collections", "microsoft.businessdata.infrastructure.securestore", "microsoft.businessdata.infrastructure.throttle", "microsoft.businessdata.metadatamodel.collections",
			"microsoft.businessdata.metadatamodel", "microsoft.businessdata.offlining", "microsoft.businessdata.runtime", "microsoft.businessdata.systemspecific.wcf", "microsoft.businessdata.systemspecific", "microsoft.office.excel.server.udf", "microsoft.office.securestoreservice.powershellcmdlet", "microsoft.office.securestoreservice.server", "microsoft.office.securestoreservice.server.keymanagement", "microsoft.office.server.data",
			"microsoft.office.server.data.sql", "microsoft.office.securestoreservice.server.upgrade", "microsoft.office.securestoreservice.server.security", "microsoft.office.server.internal.resources", "microsoft.office.server.diagnostics", "microsoft.office.server.diagnostics.ulseventtemplates", "microsoft.office.server.administration", "microsoft.office.server.metabase", "microsoft.office.server.security", "microsoft.office.server.utilities",
			"microsoft.office.server.utilities.win32", "microsoft.office.server", "microsoft.office.server.auditing", "microsoft.office.server.cabinet", "microsoft.office.server.objectcache", "microsoft.office.server.commandline", "microsoft.office.server.evaluatormodeprovisioning", "microsoft.office.server.infrastructure", "microsoft.office.server.monitoring", "microsoft.office.server.internal",
			"microsoft.office.server.utilities.security", "microsoft.office.server.upgrade", "microsoft.office.server.webcontrols", "microsoft.office.server.search.portalcrawl", "microsoft.office.server.userprofiles", "microsoft.office.server.activitycache", "microsoft.office.server.microblog", "microsoft.office.server.activityfeed", "microsoft.office.server.userprofiles.cache", "microsoft.office.server.audience",
			"microsoft.office.server.socialdata", "microsoft.office.server.userprofiles.client", "microsoft.office.server.webcontrols.userprofilehelper", "microsoft.office.server.webcontrols.fieldtypes", "microsoft.office.server.userprofiles.powershell", "microsoft.office.server.userprofiles.synchronizationstatus", "bihconsumerinterop", "fastserialization", "microsoft.office.server.search", "microsoft.office.server.search.administration",
			"microsoft.office.server.search.administration.commandline", "microsoft.office.server.search.administration.health", "microsoft.office.server.search.administration.mssitlb", "microsoft.office.server.search.administration.noteswebservicewrapper", "microsoft.office.server.search.administration.security", "microsoft.office.server.search.administration.topologyexport", "microsoft.office.server.search.cmdlet", "microsoft.office.server.search.extended.administration.common", "microsoft.office.server.search.extended.administration.facade", "microsoft.office.server.search.extended.administration.internal.ui",
			"microsoft.office.server.search.internal", "microsoft.office.server.search.internal.protocols", "microsoft.office.server.search.internal.protocols.peoplesoapproxy", "microsoft.office.server.search.internal.protocols.sharepoint2001", "microsoft.office.server.search.internal.protocols.sharepoint2003", "microsoft.office.server.search.internal.protocols.sharepoint2006", "microsoft.office.server.search.internal.protocols.sharepointportal2003", "microsoft.office.server.search.internal.protocols.sitedata", "microsoft.office.server.search.internal.protocols.spscrawl", "microsoft.office.server.search.internal.ui",
			"microsoft.office.server.search.mobilecontrols", "microsoft.office.server.search.monitoring", "microsoft.office.server.search.query", "microsoft.office.server.search.query.common", "microsoft.office.server.search.query.gateway", "microsoft.office.server.search.query.languageresources", "microsoft.office.server.search.upgrade", "microsoft.office.server.search.webcontrols", "microsoft.search", "microsoft.search.administration.commandline",
			"microsoft.search.administration.security", "microsoft.search.server", "microsoft.search.server.comadmin", "microsoft.search.upgrade", "microsoft.search.context", "microsoft.sharepoint.portal.search.admin.webcontrols", "microsoft.office.server.applicationregistry.administration", "microsoft.office.server.applicationregistry.infrastructure", "microsoft.office.server.applicationregistry.metadatamodel", "microsoft.office.server.applicationregistry.runtime",
			"microsoft.office.server.applicationregistry.search", "microsoft.office.server.applicationregistry.sharedservice", "microsoft.office.server.applicationregistry.systemspecific.db", "microsoft.office.server.applicationregistry.systemspecific.webservice", "microsoft.office.server.applicationregistry.upgrade", "microsoft.sharepoint.portal", "microsoft.sharepoint.portal.administration", "microsoft.sharepoint.portal.analytics", "microsoft.sharepoint.portal.analytics.ui", "microsoft.sharepoint.portal.audience.adminui",
			"microsoft.sharepoint.portal.claimproviders", "microsoft.sharepoint.portal.collections", "microsoft.sharepoint.portal.diagnostics", "microsoft.sharepoint.portal.infrastructure", "microsoft.sharepoint.portal.integration", "microsoft.sharepoint.portal.internal", "microsoft.sharepoint.portal.mobilecontrols", "microsoft.sharepoint.portal.search", "microsoft.sharepoint.portal.search.portalcrawl", "microsoft.sharepoint.portal.search.portalcrawl.soapserver",
			"microsoft.sharepoint.portal.security", "microsoft.sharepoint.portal.serveradmin", "microsoft.sharepoint.portal.siteadmin", "microsoft.sharepoint.portal.siteadmin.general", "microsoft.sharepoint.portal.sitedata", "microsoft.sharepoint.portal.sitedirectory", "microsoft.sharepoint.portal.topology", "microsoft.sharepoint.portal.userprofiles", "microsoft.sharepoint.portal.userprofiles.adminui", "microsoft.sharepoint.portal.webcontrols",
			"microsoft.sharepoint.portal.webcontrols.alerts", "microsoft.sharepoint.portal.webcontrols.userprofilehelper", "microsoft.sharepoint.portal.webcontrols.wsrpwebservice", "microsoft.sharepoint.soapserver", "microsoft.sharepoint.publishing", "microsoft.sharepoint.publishing.internal", "microsoft.sharepoint.publishing.administration", "microsoft.sharepoint.publishing.internal.administration", "microsoft.sharepoint.publishing.internal.translation", "microsoft.office.workflow.templates",
			"microsoft.sharepoint.publishing.internal.converters", "microsoft.sharepoint.publishing.fields", "microsoft.sharepoint.publishing.mobile", "microsoft.sharepoint.publishing.design", "microsoft.sharepoint.publishing.internal.codebehind", "microsoft.sharepoint.publishing.internal.webcontrols", "microsoft.office.server.serialization", "microsoft.sharepoint.publishing.webcontrols", "microsoft.sharepoint.publishing.webcontrols.editingmenuactions", "microsoft.sharepoint.publishing.design.webcontrols",
			"microsoft.sharepoint.publishing.internal.states", "microsoft.sharepoint.publishing.navigation", "microsoft.sharepoint.publishing.webservices", "microsoft.sharepoint.publishing.administration.webservices", "microsoft.sharepoint.publishing.internal.xml", "microsoft.sharepoint.publishing.internal.upgrade", "microsoft.sharepoint.publishing.cmdlet", "microsoft.sharepoint.search", "microsoft.sharepoint.search.administration", "microsoft.sharepoint.search.cmdlet",
			"microsoft.sharepoint.search.internal.protocols", "microsoft.sharepoint.search.internal.protocols.peoplesoapproxy", "microsoft.sharepoint.search.internal.protocols.sharepoint2001", "microsoft.sharepoint.search.internal.protocols.sharepoint2003", "microsoft.sharepoint.search.internal.protocols.sharepoint2006", "microsoft.sharepoint.search.internal.protocols.sharepointportal2003", "microsoft.sharepoint.search.internal.protocols.sitedata", "microsoft.sharepoint.search.internal.protocols.spscrawl", "microsoft.sharepoint.search.internal.ui", "microsoft.sharepoint.search.internal.webcontrols",
			"microsoft.sharepoint.search.plugin", "microsoft.sharepoint.search.query", "microsoft.sharepoint.search.query.languageresources", "microsoft.sharepoint.search.upgrade", "microsoft.sharepoint.search.webcontrols", "microsoft.sharepoint.search.extended.administration.common", "microsoft.sharepoint.search.extended.administration", "microsoft.sharepoint.search.extended.administration.exceptions", "microsoft.sharepoint.search.extended.administration.service", "microsoft.sharepoint.search.extended.administration.service.dto",
			"microsoft.sharepoint.search.extended.administration.keywords", "microsoft.sharepoint.search.extended.administration.linguistics", "microsoft.sharepoint.search.extended.administration.deployment", "microsoft.sharepoint.search.extended.administration.content", "microsoft.sharepoint.search.extended.administration.schema", "microsoft.sharepoint.search.extended.administration.store", "microsoft.sharepoint.search.extended.administration.logging", "microsoft.sharepoint.search.extended.administration.wcfclient", "microsoft.sharepoint.search.extended.administration.wcf", "microsoft.sharepoint.search.extended.administration.wcfclient.deployment",
			"microsoft.sharepoint.search.extended.administration.wcfclient.linguistics", "microsoft.sharepoint.search.extended.administration.wcfclient.store", "microsoft.sharepoint.search.extended.administration.commandlets.properties", "microsoft.sharepoint.search.extended.administration.commandlets", "microsoft.sharepoint.search.extended.administration.commandlets.schema", "microsoft.sharepoint.search.extended.administration.resourcestorage", "microsoft.sharepoint.search.extended.administration.resourcestorage.webserverspecifics", "microsoft.sharepoint.subset.proxy"
		};

		// Token: 0x0400D117 RID: 53527
		private static ICollection<string> s_alwaysIncludedTypes = new List<string>
		{
			"system.reflection.fieldinfo.getvalue", "system.reflection.memberinfo.get_name", "system.reflection.memberinfo.getcustomattributes", "system.reflection.propertyinfo.get_propertytype", "system.reflection.propertyinfo.getvalue", "system.reflection.propertyinfo.setvalue", "system.runtime.interopservices.layoutkind", "system.threading.monitor.enter", "system.threading.monitor.exit", "system.threading.thread.get_currentthread",
			"system.threading.thread.get_managedthreadid", "system.threading.interlocked.compareexchange", "system.reflection.fieldinfo.getfieldfromhandle", "system.reflection.methodbase.getmethodfromhandle", "system.reflection.methodinfo.", "system.reflection.constructorinfo."
		};

		// Token: 0x0400D118 RID: 53528
		private Dictionary<string, bool> m_includedTypes;

		// Token: 0x0400D119 RID: 53529
		private Dictionary<string, bool> m_hiddenIncludedTypes;

		// Token: 0x0400D11A RID: 53530
		[Persisted]
		private List<string> m_configExcludedTypes;

		// Token: 0x0400D11B RID: 53531
		[Persisted]
		private List<string> m_configIncludedTypes;

		// Token: 0x0400D11C RID: 53532
		[Persisted]
		private bool m_configProhibitFinalizers;

		// Token: 0x0400D11D RID: 53533
		[Persisted]
		private bool m_configAllowAttributes;

		// Token: 0x0400D11E RID: 53534
		[Persisted]
		private bool m_configAllowExceptions;
	}
}
