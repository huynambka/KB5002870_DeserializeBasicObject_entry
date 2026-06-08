using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Guid("80E10941-C4FE-4f93-9709-0153AE69A91E")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDefaultSolutionValidator : SPSolutionValidator
{
	private const string VALIDATOR_NAME = "SharePoint Default Solution Validator";

	private Dictionary<string, bool> m_excludedTypes;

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

	private static ICollection<string> s_alwaysIncludedTypes = new List<string>
	{
		"system.reflection.fieldinfo.getvalue", "system.reflection.memberinfo.get_name", "system.reflection.memberinfo.getcustomattributes", "system.reflection.propertyinfo.get_propertytype", "system.reflection.propertyinfo.getvalue", "system.reflection.propertyinfo.setvalue", "system.runtime.interopservices.layoutkind", "system.threading.monitor.enter", "system.threading.monitor.exit", "system.threading.thread.get_currentthread",
		"system.threading.thread.get_managedthreadid", "system.threading.interlocked.compareexchange", "system.reflection.fieldinfo.getfieldfromhandle", "system.reflection.methodbase.getmethodfromhandle", "system.reflection.methodinfo.", "system.reflection.constructorinfo."
	};

	private Dictionary<string, bool> m_includedTypes;

	private Dictionary<string, bool> m_hiddenIncludedTypes;

	[Persisted]
	private List<string> m_configExcludedTypes;

	[Persisted]
	private List<string> m_configIncludedTypes;

	[Persisted]
	private bool m_configProhibitFinalizers;

	[Persisted]
	private bool m_configAllowAttributes;

	[Persisted]
	private bool m_configAllowExceptions;

	public ICollection<string> ExcludedTypes
	{
		get
		{
			EnsureTypes();
			return m_configExcludedTypes;
		}
	}

	public ICollection<string> IncludedTypes
	{
		get
		{
			EnsureTypes();
			return m_configIncludedTypes;
		}
	}

	public bool ProhibitFinalizers
	{
		get
		{
			return m_configProhibitFinalizers;
		}
		set
		{
			m_configProhibitFinalizers = value;
			Update();
		}
	}

	public bool AllowAttributes
	{
		get
		{
			return m_configAllowAttributes;
		}
		set
		{
			m_configAllowAttributes = value;
			Update();
		}
	}

	public bool AllowExceptions
	{
		get
		{
			return m_configAllowExceptions;
		}
		set
		{
			m_configAllowExceptions = value;
			Update();
		}
	}

	public static SPDefaultSolutionValidator Local
	{
		get
		{
			SPUserCodeService local = SPUserCodeService.Local;
			foreach (SPSolutionValidator solutionValidator in local.SolutionValidators)
			{
				SPDefaultSolutionValidator sPDefaultSolutionValidator = solutionValidator as SPDefaultSolutionValidator;
				if (sPDefaultSolutionValidator != null)
				{
					return sPDefaultSolutionValidator;
				}
			}
			return null;
		}
	}

	public SPDefaultSolutionValidator()
	{
	}

	public SPDefaultSolutionValidator(SPUserCodeService userCodeService)
		: this("SharePoint Default Solution Validator", userCodeService)
	{
	}

	private SPDefaultSolutionValidator(string name, SPUserCodeService userCodeService)
		: base(name, userCodeService)
	{
		base.Signature = 1;
	}

	public void RestoreFactoryExcludedTypes()
	{
		EnsureTypes();
		foreach (string s_alwaysExcludedType in s_alwaysExcludedTypes)
		{
			if (!m_configExcludedTypes.Contains(s_alwaysExcludedType))
			{
				m_configExcludedTypes.Add(s_alwaysExcludedType);
				continue;
			}
			ULS.SendTraceTag(3224979u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' excluded more than once.", s_alwaysExcludedType);
		}
		m_configExcludedTypes.Sort();
	}

	public void RestoreFactoryIncludedTypes()
	{
		EnsureTypes();
		foreach (string s_alwaysIncludedType in s_alwaysIncludedTypes)
		{
			if (!m_configIncludedTypes.Contains(s_alwaysIncludedType))
			{
				m_configIncludedTypes.Add(s_alwaysIncludedType);
				continue;
			}
			ULS.SendTraceTag(3224980u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' included more than once.", s_alwaysIncludedType);
		}
		m_configIncludedTypes.Sort();
	}

	public override void ValidateSolution(SPSolutionValidationProperties properties)
	{
		properties.Valid = true;
	}

	public override void ValidateAssembly(SPSolutionValidationProperties properties, SPSolutionFile assembly)
	{
		try
		{
			ReadOnlyCollection<byte> readOnlyCollection = assembly.OpenBinary();
			byte[] fileBytes = new byte[readOnlyCollection.Count];
			readOnlyCollection.CopyTo(fileBytes, 0);
			readOnlyCollection = null;
			string text = ValidateBytes(ref fileBytes);
			if (text != null)
			{
				properties.Valid = false;
				properties.ValidationErrorMessage = SPResource.GetString("ErrorValidatingAssembly", GetFileNameFromFilePath(assembly.Location)) + "\n\n" + text;
				return;
			}
		}
		catch (Exception ex)
		{
			properties.Valid = false;
			properties.ValidationErrorMessage = SPResource.GetString("ErrorValidatingAssembly", GetFileNameFromFilePath(assembly.Location)) + "\n\n" + ex.Message;
			return;
		}
		properties.Valid = true;
	}

	private string ValidateBytes(ref byte[] fileBytes)
	{
		if (m_excludedTypes == null || m_includedTypes == null)
		{
			InitializeData();
		}
		SPAssemblyParser sPAssemblyParser = new SPAssemblyParser();
		sPAssemblyParser.SetAssemblyBytes(fileBytes);
		sPAssemblyParser.Parse();
		SPAssemblyMetaDataTable table = sPAssemblyParser.GetTable("TypeRef");
		if (table != null)
		{
			foreach (SPAssemblyMetaDataRow row in table.Rows)
			{
				string stringData = row.GetStringData("TypeName");
				string text = CanonicalizeType(stringData);
				string stringData2 = row.GetStringData("TypeNamespace");
				string key = CanonicalizeType(stringData2 + "." + text);
				if (m_includedTypes.ContainsKey(key))
				{
					continue;
				}
				if (m_excludedTypes.ContainsKey(CanonicalizeType(stringData2)))
				{
					if (!string.IsNullOrEmpty(text) && (!text.StartsWith("assembly", StringComparison.Ordinal) || (8 != text.Length && !text.EndsWith("attribute", StringComparison.Ordinal))) && (!m_configAllowAttributes || !text.EndsWith("attribute", StringComparison.Ordinal)) && (!m_configAllowExceptions || !text.EndsWith("exception", StringComparison.Ordinal)) && (m_excludedTypes.ContainsKey(key) || !m_hiddenIncludedTypes.ContainsKey(key)))
					{
						return SPResource.GetString("ProhibitedType", stringData2 + "." + stringData);
					}
				}
				else if (m_excludedTypes.ContainsKey(key) && !m_hiddenIncludedTypes.ContainsKey(key))
				{
					return SPResource.GetString("ProhibitedType", stringData2 + "." + stringData);
				}
			}
		}
		SPAssemblyMetaDataTable table2 = sPAssemblyParser.GetTable("MemberRef");
		foreach (SPAssemblyMetaDataRow row2 in table2.Rows)
		{
			SPAssemblyMetaDataRow lookupRow = row2.GetLookupRow("Class");
			if (lookupRow.Table.Id != SPAssemblyMetaDataTableId.TypeRef)
			{
				continue;
			}
			string stringData3 = row2.GetStringData("Name");
			stringData3 = stringData3.TrimStart('.');
			string text2 = CanonicalizeType(stringData3);
			string stringData4 = lookupRow.GetStringData("TypeName");
			string text3 = CanonicalizeType(stringData4);
			string stringData5 = lookupRow.GetStringData("TypeNamespace");
			string text4 = stringData5 + "." + stringData4 + "." + stringData3;
			string key2 = CanonicalizeType(text4);
			string key3 = CanonicalizeType(stringData5 + "." + stringData4);
			if (m_includedTypes.ContainsKey(key2) || (m_includedTypes.ContainsKey(key3) && !m_excludedTypes.ContainsKey(key2)) || (text2 == "ctor" && !m_excludedTypes.ContainsKey(key2) && !m_excludedTypes.ContainsKey(key3) && m_hiddenIncludedTypes.ContainsKey(key3)))
			{
				continue;
			}
			if (m_excludedTypes.ContainsKey(CanonicalizeType(stringData5)))
			{
				if (!string.IsNullOrEmpty(text3) && (!text3.StartsWith("assembly", StringComparison.Ordinal) || (8 != text3.Length && !text3.EndsWith("attribute", StringComparison.Ordinal)) || !(text2 == "ctor")) && (!m_configAllowAttributes || !text3.EndsWith("attribute", StringComparison.Ordinal) || !(text2 == "ctor")) && (!m_configAllowExceptions || !text3.EndsWith("exception", StringComparison.Ordinal) || !(text2 == "ctor")))
				{
					return SPResource.GetString("ProhibitedMember", text4);
				}
			}
			else if (m_excludedTypes.ContainsKey(key3) || m_excludedTypes.ContainsKey(key2))
			{
				return SPResource.GetString("ProhibitedMember", text4);
			}
		}
		if (m_configProhibitFinalizers)
		{
			SPAssemblyMetaDataTable table3 = sPAssemblyParser.GetTable("MethodDef");
			foreach (SPAssemblyMetaDataRow row3 in table3.Rows)
			{
				string text5 = CanonicalizeType(row3.GetStringData("Name"));
				if ("finalize" == text5)
				{
					return "ProhibitedFinalizer";
				}
			}
		}
		return null;
	}

	private static string GetFileNameFromFilePath(string path)
	{
		int num = path.LastIndexOf('\\');
		if (num > 0)
		{
			return path.Substring(num + 1, path.Length - (num + 1));
		}
		return path;
	}

	private static string CanonicalizeType(string type)
	{
		return type.ToLowerInvariant();
	}

	private void InitializeData()
	{
		EnsureTypes();
		m_excludedTypes = new Dictionary<string, bool>();
		m_includedTypes = new Dictionary<string, bool>();
		m_hiddenIncludedTypes = new Dictionary<string, bool>();
		foreach (string configExcludedType in m_configExcludedTypes)
		{
			if (!m_excludedTypes.ContainsKey(configExcludedType))
			{
				m_excludedTypes.Add(configExcludedType, value: true);
				continue;
			}
			ULS.SendTraceTag(3224981u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' excluded more than once.", configExcludedType);
		}
		foreach (string configIncludedType in m_configIncludedTypes)
		{
			if (!m_includedTypes.ContainsKey(configIncludedType))
			{
				m_includedTypes.Add(configIncludedType, value: true);
			}
			else
			{
				ULS.SendTraceTag(3224982u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' included more than once.", configIncludedType);
			}
			int num = configIncludedType.LastIndexOf('.');
			if (num >= 1)
			{
				string key = configIncludedType.Substring(0, num);
				if (!m_hiddenIncludedTypes.ContainsKey(key))
				{
					m_hiddenIncludedTypes.Add(key, value: true);
					continue;
				}
				ULS.SendTraceTag(3224983u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' hidden included more than once.", configIncludedType);
			}
		}
	}

	private void EnsureTypes()
	{
		if (m_configExcludedTypes != null && m_configIncludedTypes != null)
		{
			return;
		}
		m_configExcludedTypes = new List<string>();
		m_configIncludedTypes = new List<string>();
		m_configProhibitFinalizers = true;
		m_configAllowAttributes = true;
		m_configAllowExceptions = true;
		foreach (string s_alwaysExcludedType in s_alwaysExcludedTypes)
		{
			if (!m_configExcludedTypes.Contains(s_alwaysExcludedType))
			{
				m_configExcludedTypes.Add(s_alwaysExcludedType);
				continue;
			}
			ULS.SendTraceTag(3224984u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' excluded more than once.", s_alwaysExcludedType);
		}
		foreach (string s_alwaysIncludedType in s_alwaysIncludedTypes)
		{
			if (!m_configIncludedTypes.Contains(s_alwaysIncludedType))
			{
				m_configIncludedTypes.Add(s_alwaysIncludedType);
				continue;
			}
			ULS.SendTraceTag(3224985u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Type '{0}' included more than once.", s_alwaysIncludedType);
		}
		m_configExcludedTypes.Sort();
		m_configIncludedTypes.Sort();
	}
}
