using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class StsAdmCommandsHandler
{
	private enum CommandType
	{
		UploadFormTemplate,
		RemoveFormTemplate,
		UpgradeFormTemplate,
		ActivateFormTemplate,
		DeactivateFormTemplate,
		EnumFormTemplates,
		GetFormTemplateProperty,
		SetFormTemplateProperty,
		VerifyFormTemplate,
		QuiesceFormTemplate,
		UnquiesceFormTemplate,
		FormTemplateQuiesceStatus,
		SetFormsServiceProperty,
		GetFormsServiceProperty,
		AddDataConnectionFile,
		RemoveDataConnectionFile,
		EnumDataConnectionFiles,
		EnumDataConnectionFileDependents,
		GetDataConnectionFileProperty,
		SetDataConnectionFileProperty,
		AllowWebServiceProxy,
		AllowUserFormWebServiceProxy,
		AddExemptUserAgent,
		RemoveExemptUserAgent,
		EnumExemptUserAgents,
		ReconvertAllFormTemplates,
		ExportIpfsAdminObjects,
		Unknown
	}

	private enum StdAtdmException
	{
		InvalidCommand,
		InvalidNumberOfParams,
		InvalidParam,
		RequiredParamsNotSet,
		InvalidParamValue,
		FormServerNotEnabled,
		FarmNotFound
	}

	private sealed class StdAtdmExceptionErrorInfo
	{
		public StdAtdmException _exceptionID;

		public int _errorCode;

		public bool _displayHelp;

		public int _cParams;

		public InfoPathResourceManager.Ids _resID;

		public StdAtdmExceptionErrorInfo(StdAtdmException exceptionID, int errorCode, bool displayHelp, int cParams, InfoPathResourceManager.Ids resID)
		{
			_exceptionID = exceptionID;
			_errorCode = errorCode;
			_cParams = cParams;
			_resID = resID;
			_displayHelp = displayHelp;
		}
	}

	private class StsAdmCommandsHandlerException : InfoPathException
	{
		private int _errorCode;

		private string _errorStringParam;

		private StdAtdmException _exceptionID;

		private string _command;

		internal int ErrorCode => _errorCode;

		internal string DisplayErrorString
		{
			get
			{
				bool flag = false;
				StringBuilder stringBuilder = new StringBuilder(1024);
				for (int i = 0; i < _exceptionInfo.Length; i++)
				{
					if (_exceptionInfo[i]._exceptionID == _exceptionID)
					{
						if (_exceptionInfo[i]._cParams == 0)
						{
							stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(_exceptionInfo[i]._resID)));
						}
						else if (_exceptionInfo[i]._cParams == 1)
						{
							stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(_exceptionInfo[i]._resID), new object[1] { _errorStringParam }));
						}
						else if (_exceptionInfo[i]._cParams == -1)
						{
							stringBuilder.Append(_errorStringParam);
						}
						flag = _exceptionInfo[i]._displayHelp;
					}
				}
				if (flag)
				{
					stringBuilder.Append("\n");
					stringBuilder.Append("stsadm.exe -o ");
					stringBuilder.Append(_command);
					stringBuilder.Append("\n\t");
					stringBuilder.Append(GetHelpMessageInternal(_command));
				}
				return stringBuilder.ToString();
			}
		}

		internal StsAdmCommandsHandlerException(StdAtdmException exceptionID, string param, string command)
		{
			_errorStringParam = param;
			_exceptionID = exceptionID;
			_command = command;
			int i;
			for (i = 0; i < _exceptionInfo.Length; i++)
			{
				if (_exceptionInfo[i]._exceptionID == exceptionID)
				{
					_errorCode = _exceptionInfo[i]._errorCode;
					if (_exceptionInfo[i]._cParams <= 0 && _exceptionInfo[i]._cParams != 0 && _exceptionInfo[i]._cParams != 0)
					{
					}
					break;
				}
			}
			if (i == _exceptionInfo.Length)
			{
				throw new InvalidOperationException();
			}
		}
	}

	private sealed class ArgType
	{
		public string _paramName;

		public string _paramNameAlternate;

		public bool _isRequired;

		public ArgType(string paramName, bool isRequired)
		{
			_paramName = paramName;
			_isRequired = isRequired;
		}

		public ArgType(string paramName, string paramNameAlternate, bool isRequired)
		{
			_paramName = paramName;
			_paramNameAlternate = paramNameAlternate;
			_isRequired = isRequired;
		}
	}

	internal delegate void RunCommand(StringDictionary keyValues, out string output);

	private sealed class CommandSetting
	{
		public CommandType _cmd;

		public string _cmdString;

		public ArgType[] _argTypes;

		public RunCommand _runDelegate;

		public CommandSetting(CommandType cmd, string cmdString, ArgType[] argTypes, RunCommand runDelegate)
		{
			_cmd = cmd;
			_cmdString = cmdString;
			_argTypes = argTypes;
			_runDelegate = runDelegate;
		}
	}

	private sealed class CommandHelpInfo
	{
		public CommandType _cmdType;

		public string _helpString;

		public InfoPathResourceManager.Ids[] _resIDs;

		public CommandHelpInfo(CommandType cmdType, string helpString, InfoPathResourceManager.Ids[] resIDs)
		{
			_cmdType = cmdType;
			_helpString = helpString;
			_resIDs = resIDs;
		}
	}

	private const string UploadFormTemplate_SZ = "uploadformtemplate";

	private const string RemoveFormTemplate_SZ = "removeformtemplate";

	private const string UpgradeFormTemplate_SZ = "upgradeformtemplate";

	private const string ActivateFormTemplate_SZ = "activateformtemplate";

	private const string DeActivateFormTemplate_SZ = "deactivateformtemplate";

	private const string EnumFormTemplates_SZ = "enumformtemplates";

	private const string GetFormTemplateProperty_SZ = "getformtemplateproperty";

	private const string SetFormTemplateProperty_SZ = "setformtemplateproperty";

	private const string VerifyFormTemplate_SZ = "verifyformtemplate";

	private const string QuiesceFormTemplate_SZ = "quiesceformtemplate";

	private const string UnQuiesceFormTemplate_SZ = "unquiesceformtemplate";

	private const string QuiesceFormTemplateStatus_SZ = "formtemplatequiescestatus";

	private const string SetFormsServiceProperty_SZ = "setformsserviceproperty";

	private const string GetFormsServiceProperty_SZ = "getformsserviceproperty";

	private const string AddDataConnectionFile_SZ = "adddataconnectionfile";

	private const string RemoveDataConnectionFile_SZ = "removedataconnectionfile";

	private const string EnumDataConnectionFiles_SZ = "enumdataconnectionfiles";

	private const string EnumDataConnectionFileDependents_SZ = "enumdataconnectionfiledependants";

	private const string GetDataConnectionFileProperty_SZ = "getdataconnectionfileproperty";

	private const string SetDataConnectionFileProperty_SZ = "setdataconnectionfileproperty";

	private const string AllowWebServiceProxy_SZ = "allowwebserviceproxy";

	private const string AllowUserFormWebServiceProxy_SZ = "allowuserformwebserviceproxy";

	private const string AddExemptUserAgent_SZ = "addexemptuseragent";

	private const string RemoveExemptUserAgent_SZ = "removeexemptuseragent";

	private const string EnumExemptUserAgents_SZ = "enumexemptuseragents";

	private const string ReconvertAllFormTemplates_SZ = "reconvertallformtemplates";

	private const string ExportIpfsAdminObjects_SZ = "exportipfsadminobjects";

	private static StdAtdmExceptionErrorInfo[] _exceptionInfo = new StdAtdmExceptionErrorInfo[7]
	{
		new StdAtdmExceptionErrorInfo(StdAtdmException.InvalidCommand, -1, displayHelp: false, 1, InfoPathResourceManager.Ids.CmdLineInvalidCommand),
		new StdAtdmExceptionErrorInfo(StdAtdmException.InvalidNumberOfParams, -1, displayHelp: true, 0, InfoPathResourceManager.Ids.CmdLineInvalidNumberOfParameters),
		new StdAtdmExceptionErrorInfo(StdAtdmException.InvalidParam, -1, displayHelp: true, 1, InfoPathResourceManager.Ids.CmdLineInvalidParameter),
		new StdAtdmExceptionErrorInfo(StdAtdmException.RequiredParamsNotSet, -1, displayHelp: true, -1, InfoPathResourceManager.Ids.IDS_Null),
		new StdAtdmExceptionErrorInfo(StdAtdmException.InvalidParamValue, -1, displayHelp: true, 1, InfoPathResourceManager.Ids.CmdLineInvalidParameterValue),
		new StdAtdmExceptionErrorInfo(StdAtdmException.FormServerNotEnabled, -1, displayHelp: false, 0, InfoPathResourceManager.Ids.FormServerNotEnabled),
		new StdAtdmExceptionErrorInfo(StdAtdmException.FarmNotFound, -1, displayHelp: false, 0, InfoPathResourceManager.Ids.FormsServerCantFindFarm)
	};

	private static CommandSetting[] _commandSettings = new CommandSetting[27]
	{
		new CommandSetting(CommandType.UploadFormTemplate, "uploadformtemplate", new ArgType[1]
		{
			new ArgType("f", "filename", isRequired: true)
		}, UploadFormTemplate),
		new CommandSetting(CommandType.RemoveFormTemplate, "removeformtemplate", new ArgType[2]
		{
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false)
		}, RemoveFormTemplate),
		new CommandSetting(CommandType.UpgradeFormTemplate, "upgradeformtemplate", new ArgType[2]
		{
			new ArgType("f", "filename", isRequired: true),
			new ArgType("upgradetype", isRequired: false)
		}, UpgradeFormTemplate),
		new CommandSetting(CommandType.ActivateFormTemplate, "activateformtemplate", new ArgType[3]
		{
			new ArgType("u", "url", isRequired: true),
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false)
		}, ActivateFormTemplate),
		new CommandSetting(CommandType.DeactivateFormTemplate, "deactivateformtemplate", new ArgType[3]
		{
			new ArgType("u", "url", isRequired: true),
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false)
		}, DeActivateFormTemplate),
		new CommandSetting(CommandType.EnumFormTemplates, "enumformtemplates", new ArgType[0], EnumFormTemplates),
		new CommandSetting(CommandType.GetFormTemplateProperty, "getformtemplateproperty", new ArgType[3]
		{
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false),
			new ArgType("pn", isRequired: true)
		}, GetFormTemplateProperty),
		new CommandSetting(CommandType.SetFormTemplateProperty, "setformtemplateproperty", new ArgType[4]
		{
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false),
			new ArgType("pn", isRequired: true),
			new ArgType("pv", isRequired: true)
		}, SetFormTemplateProperty),
		new CommandSetting(CommandType.VerifyFormTemplate, "verifyformtemplate", new ArgType[1]
		{
			new ArgType("f", "filename", isRequired: true)
		}, VerifyFormTemplate),
		new CommandSetting(CommandType.QuiesceFormTemplate, "quiesceformtemplate", new ArgType[3]
		{
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false),
			new ArgType("maxduration", isRequired: true)
		}, QuiesceFormTemplate),
		new CommandSetting(CommandType.UnquiesceFormTemplate, "unquiesceformtemplate", new ArgType[2]
		{
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false)
		}, UnQuiesceFormTemplate),
		new CommandSetting(CommandType.FormTemplateQuiesceStatus, "formtemplatequiescestatus", new ArgType[2]
		{
			new ArgType("formid", isRequired: false),
			new ArgType("f", "filename", isRequired: false)
		}, QuiesceFormTemplateStatus),
		new CommandSetting(CommandType.SetFormsServiceProperty, "setformsserviceproperty", new ArgType[2]
		{
			new ArgType("pn", isRequired: true),
			new ArgType("pv", isRequired: true)
		}, SetFormsServiceProperty),
		new CommandSetting(CommandType.GetFormsServiceProperty, "getformsserviceproperty", new ArgType[1]
		{
			new ArgType("pn", isRequired: true)
		}, GetFormsServiceProperty),
		new CommandSetting(CommandType.AddDataConnectionFile, "adddataconnectionfile", new ArgType[4]
		{
			new ArgType("f", "filename", isRequired: true),
			new ArgType("w", "webaccessible", isRequired: false),
			new ArgType("overwrite", isRequired: false),
			new ArgType("c", "category", isRequired: false)
		}, AddDataConnectionFile),
		new CommandSetting(CommandType.RemoveDataConnectionFile, "removedataconnectionfile", new ArgType[1]
		{
			new ArgType("f", "filename", isRequired: true)
		}, RemoveDataConnectionFile),
		new CommandSetting(CommandType.EnumDataConnectionFiles, "enumdataconnectionfiles", new ArgType[1]
		{
			new ArgType("m", "mode", isRequired: false)
		}, EnumerateDataConnectionFiles),
		new CommandSetting(CommandType.EnumDataConnectionFileDependents, "enumdataconnectionfiledependants", new ArgType[1]
		{
			new ArgType("f", "filename", isRequired: true)
		}, EnumerateDataConnectionFileDependents),
		new CommandSetting(CommandType.GetDataConnectionFileProperty, "getdataconnectionfileproperty", new ArgType[2]
		{
			new ArgType("f", "filename", isRequired: true),
			new ArgType("pn", isRequired: true)
		}, GetDataConnectionFileProperty),
		new CommandSetting(CommandType.SetDataConnectionFileProperty, "setdataconnectionfileproperty", new ArgType[3]
		{
			new ArgType("f", "filename", isRequired: true),
			new ArgType("pn", isRequired: true),
			new ArgType("pv", isRequired: true)
		}, SetDataConnectionFileProperty),
		new CommandSetting(CommandType.AllowWebServiceProxy, "allowwebserviceproxy", new ArgType[2]
		{
			new ArgType("u", "url", isRequired: true),
			new ArgType("en", "enable", isRequired: true)
		}, AllowWebServiceProxy),
		new CommandSetting(CommandType.AllowUserFormWebServiceProxy, "allowuserformwebserviceproxy", new ArgType[2]
		{
			new ArgType("u", "url", isRequired: true),
			new ArgType("en", "enable", isRequired: true)
		}, AllowUserFormWebServiceProxy),
		new CommandSetting(CommandType.AddExemptUserAgent, "addexemptuseragent", new ArgType[1]
		{
			new ArgType("name", isRequired: true)
		}, AddExemptUserAgent),
		new CommandSetting(CommandType.RemoveExemptUserAgent, "removeexemptuseragent", new ArgType[1]
		{
			new ArgType("name", isRequired: true)
		}, RemoveExemptUserAgent),
		new CommandSetting(CommandType.EnumExemptUserAgents, "enumexemptuseragents", new ArgType[0], EnumExemptUserAgents),
		new CommandSetting(CommandType.ReconvertAllFormTemplates, "reconvertallformtemplates", new ArgType[0], ReconvertAllFormTemplates),
		new CommandSetting(CommandType.ExportIpfsAdminObjects, "exportipfsadminobjects", new ArgType[1]
		{
			new ArgType("f", "filename", isRequired: true)
		}, ExportIpfsAdminObjects)
	};

	private static CommandHelpInfo[] _commandHelpInfo = new CommandHelpInfo[27]
	{
		new CommandHelpInfo(CommandType.UploadFormTemplate, "-filename <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineHelpUploadFilename }),
		new CommandHelpInfo(CommandType.RemoveFormTemplate, "[-formid <{0}>]\r\n\t[-filename <{1}>]", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineHelpRemoveFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename
		}),
		new CommandHelpInfo(CommandType.UpgradeFormTemplate, "-filename <{0}>\r\n\t[-upgradetype <{1}>]", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineHelpUpgradeFilename,
			InfoPathResourceManager.Ids.CmdLineHelpUpgradeUpgradeType
		}),
		new CommandHelpInfo(CommandType.ActivateFormTemplate, "-url <{0}>\r\n\t[-formid <{1}>]\r\n\t[-filename <{2}>]", new InfoPathResourceManager.Ids[3]
		{
			InfoPathResourceManager.Ids.CmdLineHelpActivateUrl,
			InfoPathResourceManager.Ids.CmdLineHelpActivateFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename
		}),
		new CommandHelpInfo(CommandType.DeactivateFormTemplate, "-url <{0}>\r\n\t[-formid <{1}>]\r\n\t[-filename <{2}>]", new InfoPathResourceManager.Ids[3]
		{
			InfoPathResourceManager.Ids.CmdLineHelpActivateUrl,
			InfoPathResourceManager.Ids.CmdLineHelpActivateFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename
		}),
		new CommandHelpInfo(CommandType.EnumFormTemplates, string.Empty, new InfoPathResourceManager.Ids[0]),
		new CommandHelpInfo(CommandType.GetFormTemplateProperty, "[-formid <{0}>]\r\n\t[-filename <{1}>]\r\n\t-pn <{2}>", new InfoPathResourceManager.Ids[3]
		{
			InfoPathResourceManager.Ids.CmdLineHelpGetFormPropFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename,
			InfoPathResourceManager.Ids.CmdLineHelpGetFormPropPN
		}),
		new CommandHelpInfo(CommandType.SetFormTemplateProperty, "[-formid <{0}>]\r\n\t[-filename <{1}>]\r\n\t-pn <{2}>\r\n\t-pv <{3}>", new InfoPathResourceManager.Ids[4]
		{
			InfoPathResourceManager.Ids.CmdLineHelpSetFormPropFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename,
			InfoPathResourceManager.Ids.CmdLineHelpSetFormPropPN,
			InfoPathResourceManager.Ids.CmdLineHelpSetFormPropPV
		}),
		new CommandHelpInfo(CommandType.VerifyFormTemplate, "-filename <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineHelpVerifyFilename }),
		new CommandHelpInfo(CommandType.QuiesceFormTemplate, "[-formid <{0}>]\r\n\t[-filename <{1}>]\r\n\t-maxduration <{2}>", new InfoPathResourceManager.Ids[3]
		{
			InfoPathResourceManager.Ids.CmdLineHelpQuiesceFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename,
			InfoPathResourceManager.Ids.CmdLineHelpQuiesceMaxDuration
		}),
		new CommandHelpInfo(CommandType.UnquiesceFormTemplate, "[-formid <{0}>]\r\n\t[-filename <{1}>]", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineHelpUnquiesceFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename
		}),
		new CommandHelpInfo(CommandType.FormTemplateQuiesceStatus, "[-formid <{0}>]\r\n\t[-filename <{1}>]", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineHelpQuiesceStatusFormId,
			InfoPathResourceManager.Ids.CmdLineHelpUploadFilename
		}),
		new CommandHelpInfo(CommandType.SetFormsServiceProperty, "-pn <{0}>\r\n\t-pv <{1}>", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineHelpSetFormsServicePropertyOptionName,
			InfoPathResourceManager.Ids.CmdLineHelpSetFormsServicePropertyOptionValue
		}),
		new CommandHelpInfo(CommandType.GetFormsServiceProperty, "-pn <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineHelpSetFormsServicePropertyOptionName }),
		new CommandHelpInfo(CommandType.AddDataConnectionFile, "-filename <{0}>\r\n\t[-webaccessible <{1}>]\r\n\t[-overwrite <{2}>]\r\n\t[-category <{3}>]", new InfoPathResourceManager.Ids[4]
		{
			InfoPathResourceManager.Ids.CmdLineAddDataConnectionFileFileName,
			InfoPathResourceManager.Ids.CmdLineAddDataConnectionFileWebAccessible,
			InfoPathResourceManager.Ids.CmdLineAddDataConnectionFileOverwrite,
			InfoPathResourceManager.Ids.CmdLineAddDataConnectionFileCategory
		}),
		new CommandHelpInfo(CommandType.RemoveDataConnectionFile, "-filename <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineRemoveDataConnectionFileFileName }),
		new CommandHelpInfo(CommandType.EnumDataConnectionFiles, "[-mode <a | u | all | unreferenced>]", new InfoPathResourceManager.Ids[0]),
		new CommandHelpInfo(CommandType.EnumDataConnectionFileDependents, "-filename <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineEnumDataConnectionFileDependentsFileName }),
		new CommandHelpInfo(CommandType.GetDataConnectionFileProperty, "-filename <{0}>\r\n\t-pn <{1}>", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineGetDataConnectionFilePropertyFileName,
			InfoPathResourceManager.Ids.CmdLineGetDataConnectionFilePropertyPropertyName
		}),
		new CommandHelpInfo(CommandType.SetDataConnectionFileProperty, "-filename <{0}>\r\n\t-pn <{1}>\r\n\t-pv <{2}>", new InfoPathResourceManager.Ids[3]
		{
			InfoPathResourceManager.Ids.CmdLineSetDataConnectionFilePropertyFileName,
			InfoPathResourceManager.Ids.CmdLineSetDataConnectionFilePropertyPropertyName,
			InfoPathResourceManager.Ids.CmdLineSetDataConnectionFilePropertyPropertyValue
		}),
		new CommandHelpInfo(CommandType.AllowWebServiceProxy, "-url <{0}>\r\n\t-enable <{1}>", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineEnableFormsServiceProxyUrl,
			InfoPathResourceManager.Ids.CmdLineEnableFormsServiceProxyEnable
		}),
		new CommandHelpInfo(CommandType.AllowUserFormWebServiceProxy, "-url <{0}>\r\n\t-enable <{1}>", new InfoPathResourceManager.Ids[2]
		{
			InfoPathResourceManager.Ids.CmdLineEnableFormsServiceProxyUrl,
			InfoPathResourceManager.Ids.CmdLineEnableFormsServiceProxyEnable
		}),
		new CommandHelpInfo(CommandType.AddExemptUserAgent, "-name <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineHelpExemptUserAgentName }),
		new CommandHelpInfo(CommandType.RemoveExemptUserAgent, "-name <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineHelpExemptUserAgentName }),
		new CommandHelpInfo(CommandType.EnumExemptUserAgents, string.Empty, new InfoPathResourceManager.Ids[0]),
		new CommandHelpInfo(CommandType.ReconvertAllFormTemplates, string.Empty, new InfoPathResourceManager.Ids[0]),
		new CommandHelpInfo(CommandType.ExportIpfsAdminObjects, "-filename <{0}>", new InfoPathResourceManager.Ids[1] { InfoPathResourceManager.Ids.CmdLineHelpIpfsAdminObjectsFileName })
	};

	private static FormsService GetFormsServiceOrThrowException(string commandName)
	{
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.FarmNotFound, string.Empty, commandName);
		}
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService == (SPPersistedObject)null)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.FormServerNotEnabled, string.Empty, commandName);
		}
		return formsService;
	}

	public static int Run(string command, StringDictionary keyValues, out string commandOutput)
	{
		using (new GlobalStorageSingleContext())
		{
			InfoPathException nonWatsonException = null;
			string output = null;
			int retval = 0;
			ULS.SendWatsonOnExceptionTag(1831956580u, ULSCat.msoulscat_formservices_deployment, "StsAdm command failure", fRethrowException: true, delegate
			{
				try
				{
					CultureUtils.BypassCultureVerificationForRequest();
					output = string.Empty;
					CommandType cmdType = DecodeCommand(command);
					ValidateCommandParams(cmdType, command, keyValues);
					CommandSetting commandSetting = GetCommandSetting(command, cmdType);
					commandSetting._runDelegate(keyValues, out output);
					retval = 0;
				}
				catch (StsAdmCommandsHandlerException ex)
				{
					ULS.SendTraceTag(1831956581u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Sts command failed - {0}", ex.DisplayErrorString);
					output = ex.DisplayErrorString;
					retval = ex.ErrorCode;
				}
				catch (InfoPathException ex2)
				{
					ULS.SendTraceTag(1831956582u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Sts command failed with InfoPathException");
					nonWatsonException = ex2;
				}
			}, delegate
			{
			}, null);
			commandOutput = output;
			if (nonWatsonException != null)
			{
				throw nonWatsonException;
			}
			return retval;
		}
	}

	public static string GetHelpMessage(string command)
	{
		return GetHelpMessageInternal(command);
	}

	internal static string GetHelpMessageInternal(string command)
	{
		using (new GlobalStorageSingleContext())
		{
			CommandHelpInfo commandHelpInfo = null;
			string result = string.Empty;
			CultureUtils.BypassCultureVerificationForRequest();
			CommandType commandType = DecodeCommand(command);
			for (int i = 0; i < _commandHelpInfo.Length; i++)
			{
				if (_commandHelpInfo[i]._cmdType == commandType)
				{
					commandHelpInfo = _commandHelpInfo[i];
					break;
				}
			}
			if (commandHelpInfo._resIDs.Length == 0)
			{
				result = string.Format(CultureInfo.InvariantCulture, commandHelpInfo._helpString);
			}
			else if (commandHelpInfo._resIDs.Length == 1)
			{
				result = string.Format(CultureInfo.InvariantCulture, commandHelpInfo._helpString, new object[1] { InfoPathResourceManager.GetString(commandHelpInfo._resIDs[0]) });
			}
			else if (commandHelpInfo._resIDs.Length == 2)
			{
				result = string.Format(CultureInfo.InvariantCulture, commandHelpInfo._helpString, new object[2]
				{
					InfoPathResourceManager.GetString(commandHelpInfo._resIDs[0]),
					InfoPathResourceManager.GetString(commandHelpInfo._resIDs[1])
				});
			}
			else if (commandHelpInfo._resIDs.Length == 3)
			{
				result = string.Format(CultureInfo.InvariantCulture, commandHelpInfo._helpString, new object[3]
				{
					InfoPathResourceManager.GetString(commandHelpInfo._resIDs[0]),
					InfoPathResourceManager.GetString(commandHelpInfo._resIDs[1]),
					InfoPathResourceManager.GetString(commandHelpInfo._resIDs[2])
				});
			}
			else if (commandHelpInfo._resIDs.Length == 4)
			{
				result = string.Format(CultureInfo.InvariantCulture, commandHelpInfo._helpString, InfoPathResourceManager.GetString(commandHelpInfo._resIDs[0]), InfoPathResourceManager.GetString(commandHelpInfo._resIDs[1]), InfoPathResourceManager.GetString(commandHelpInfo._resIDs[2]), InfoPathResourceManager.GetString(commandHelpInfo._resIDs[3]));
			}
			else if (commandHelpInfo._resIDs.Length == 5)
			{
				result = string.Format(CultureInfo.InvariantCulture, commandHelpInfo._helpString, InfoPathResourceManager.GetString(commandHelpInfo._resIDs[0]), InfoPathResourceManager.GetString(commandHelpInfo._resIDs[1]), InfoPathResourceManager.GetString(commandHelpInfo._resIDs[2]), InfoPathResourceManager.GetString(commandHelpInfo._resIDs[3]), InfoPathResourceManager.GetString(commandHelpInfo._resIDs[4]));
			}
			return result;
		}
	}

	private static CommandType DecodeCommand(string command)
	{
		CommandType result = CommandType.Unknown;
		int i;
		for (i = 0; i < _commandSettings.Length; i++)
		{
			if (string.Equals(_commandSettings[i]._cmdString, command, StringComparison.OrdinalIgnoreCase))
			{
				result = _commandSettings[i]._cmd;
				break;
			}
		}
		if (i == _commandSettings.Length)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidCommand, command, command);
		}
		return result;
	}

	private static CommandSetting GetCommandSetting(string command, CommandType cmdType)
	{
		CommandSetting result = null;
		int i;
		for (i = 0; i < _commandSettings.Length; i++)
		{
			if (_commandSettings[i]._cmd == cmdType)
			{
				result = _commandSettings[i];
				break;
			}
		}
		if (i == _commandSettings.Length)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidCommand, command, command);
		}
		return result;
	}

	private static string GetParamValue(StringDictionary keyValues, CommandSetting cmdSetting, string paramName)
	{
		int paramIndex = GetParamIndex(cmdSetting, paramName);
		return GetParamValueForIndex(keyValues, cmdSetting, paramIndex);
	}

	private static int GetParamIndex(CommandSetting cmdSetting, string paramName)
	{
		int num = cmdSetting._argTypes.Length;
		for (int i = 0; i < cmdSetting._argTypes.Length; i++)
		{
			ArgType argType = cmdSetting._argTypes[i];
			if (paramName.Equals(argType._paramName, StringComparison.OrdinalIgnoreCase) || paramName.Equals(argType._paramNameAlternate, StringComparison.OrdinalIgnoreCase))
			{
				num = i;
				break;
			}
		}
		if (num >= cmdSetting._argTypes.Length)
		{
			throw new InvalidOperationException();
		}
		return num;
	}

	private static string GetParamValueForIndex(StringDictionary keyValues, CommandSetting cmdSetting, int index)
	{
		string text = string.Empty;
		if (index >= cmdSetting._argTypes.Length)
		{
			return text;
		}
		if (keyValues.ContainsKey(cmdSetting._argTypes[index]._paramName))
		{
			text = keyValues[cmdSetting._argTypes[index]._paramName];
		}
		else if (!string.IsNullOrEmpty(cmdSetting._argTypes[index]._paramNameAlternate) && keyValues.ContainsKey(cmdSetting._argTypes[index]._paramNameAlternate))
		{
			text = keyValues[cmdSetting._argTypes[index]._paramNameAlternate];
		}
		if (cmdSetting._argTypes[index]._isRequired && string.IsNullOrEmpty(text))
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, cmdSetting._argTypes[index]._paramName, cmdSetting._cmdString);
		}
		return text;
	}

	private static void ValidateCommandParams(CommandType cmdType, string command, StringDictionary keyValues)
	{
		int num = 0;
		int num2 = 0;
		CommandSetting commandSetting = GetCommandSetting(command, cmdType);
		if (keyValues.Count - 1 > commandSetting._argTypes.Length)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidNumberOfParams, string.Empty, command);
		}
		foreach (object keyValue in keyValues)
		{
			string text = ((DictionaryEntry)keyValue).Key as string;
			if (text.Equals("o", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			int i;
			for (i = 0; i < commandSetting._argTypes.Length; i++)
			{
				ArgType argType = commandSetting._argTypes[i];
				if (text.Equals(argType._paramName, StringComparison.OrdinalIgnoreCase) || text.Equals(argType._paramNameAlternate, StringComparison.OrdinalIgnoreCase))
				{
					if (argType._isRequired)
					{
						num++;
					}
					break;
				}
			}
			if (i == commandSetting._argTypes.Length)
			{
				throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParam, text, command);
			}
		}
		for (int i = 0; i < commandSetting._argTypes.Length; i++)
		{
			if (commandSetting._argTypes[i]._isRequired)
			{
				num2++;
			}
		}
		if (num2 == num)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		for (int i = 0; i < commandSetting._argTypes.Length; i++)
		{
			ArgType argType2 = commandSetting._argTypes[i];
			if (argType2._isRequired && !keyValues.ContainsKey(argType2._paramName) && (string.IsNullOrEmpty(argType2._paramNameAlternate) || !keyValues.ContainsKey(argType2._paramNameAlternate)))
			{
				string value = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineMissingArgument), new object[1] { argType2._paramName });
				stringBuilder.Append(value);
				stringBuilder.Append("\n");
			}
		}
		throw new StsAdmCommandsHandlerException(StdAtdmException.RequiredParamsNotSet, stringBuilder.ToString(), command);
	}

	private static string GetFormIdentifierFromParameters(string formid, string filename)
	{
		if ((string.IsNullOrEmpty(formid) && string.IsNullOrEmpty(filename)) || (!string.IsNullOrEmpty(formid) && !string.IsNullOrEmpty(filename)))
		{
			throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineBothFormIdAndFileNameSpecified));
		}
		if (!string.IsNullOrEmpty(formid))
		{
			return formid;
		}
		string text = FilePathUtils.ConvertToAbsoluteFileName(filename, verifyExistance: false, InfoPathResourceManager.Ids.AdminOMErrorFileNotFound);
		if (!File.Exists(text))
		{
			throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineFileNotFound));
		}
		SolutionInformation solutionInformation;
		try
		{
			solutionInformation = FormTemplate.GetSolutionInformation(text);
		}
		catch (InfoPathException)
		{
			ULS.SendTraceTag(1831956589u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Sts command failed due to invalid XSN parameter");
			throw new InfoPathException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineFileInvalidXsn));
		}
		return solutionInformation.Name.ToString();
	}

	private static void UploadFormTemplate(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("uploadformtemplate", CommandType.UploadFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "filename");
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("uploadformtemplate");
		paramValue = FilePathUtils.ConvertToAbsoluteFileName(paramValue, InfoPathResourceManager.Ids.AdminOMErrorFileNotFound);
		FilePathUtils.VerifySolutionFileName(paramValue);
		try
		{
			formsServiceOrThrowException.FormTemplates.UploadFormTemplate(paramValue);
		}
		catch (ConverterException)
		{
			ULS.SendTraceTag(1831956590u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Upload form template failed with a conversion error");
			output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineConversionFailureUploadFormTemplate);
			return;
		}
		output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineSuccessUploadFormTemplate);
	}

	private static void RemoveFormTemplate(StringDictionary keyValues, out string output)
	{
		FormTemplate formTemplate = null;
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("removeformtemplate", CommandType.RemoveFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "filename");
		paramValue = GetFormIdentifierFromParameters(paramValue, paramValue2);
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("removeformtemplate");
		formTemplate = formsServiceOrThrowException.FormTemplates.Item(paramValue);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { paramValue }));
		}
		formsServiceOrThrowException.FormTemplates.RemoveFormTemplate(formTemplate);
		output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineSuccessRemoveFormTemplate);
	}

	private static void UpgradeFormTemplate(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("upgradeformtemplate", CommandType.UpgradeFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "filename");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "upgradetype");
		FormTemplateCollection.UpgradeType upgradeType;
		if (string.IsNullOrEmpty(paramValue2))
		{
			upgradeType = FormTemplateCollection.UpgradeType.Gradual;
		}
		else if (string.Compare(paramValue2, "gradual", StringComparison.OrdinalIgnoreCase) == 0)
		{
			upgradeType = FormTemplateCollection.UpgradeType.Gradual;
		}
		else
		{
			if (string.Compare(paramValue2, "overwrite", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, commandSetting._argTypes[1]._paramName, commandSetting._cmdString);
			}
			upgradeType = FormTemplateCollection.UpgradeType.Overwrite;
		}
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("upgradeformtemplate");
		try
		{
			formsServiceOrThrowException.FormTemplates.UpgradeFormTemplate(paramValue, upgradeType);
		}
		catch (ConverterException)
		{
			ULS.SendTraceTag(1831956591u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Upload form template failed with a conversion error");
			output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineConversionFailureUpgradeFormTemplate);
			return;
		}
		output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineSuccessUpgradeFormTemplate);
	}

	private static void ActivateFormTemplate(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("activateformtemplate", CommandType.ActivateFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "url");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue3 = GetParamValue(keyValues, commandSetting, "filename");
		paramValue2 = GetFormIdentifierFromParameters(paramValue2, paramValue3);
		ActivateFormTemplateHelper(activateOnSite: true, paramValue, paramValue2, "activateformtemplate");
		output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineSuccessActivateFormTemplate);
	}

	private static void DeActivateFormTemplate(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("deactivateformtemplate", CommandType.DeactivateFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "url");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue3 = GetParamValue(keyValues, commandSetting, "filename");
		paramValue2 = GetFormIdentifierFromParameters(paramValue2, paramValue3);
		ActivateFormTemplateHelper(activateOnSite: false, paramValue, paramValue2, "deactivateformtemplate");
		output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineSuccessDeactivateFormTemplate);
	}

	private static void ActivateFormTemplateHelper(bool activateOnSite, string siteUrl, string formid, string command)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		FormTemplate formTemplate = null;
		SPSite val = null;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException(command);
		formTemplate = formsServiceOrThrowException.FormTemplates.Item(formid);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { formid }));
		}
		Uri uri;
		try
		{
			uri = new Uri(siteUrl, UriKind.Absolute);
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(1831956592u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Activation failed due to invalid site URL");
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminPagesErrorSiteNotFound), new object[2] { formid, siteUrl }));
		}
		try
		{
			val = new SPSite(siteUrl);
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(1831956593u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Activation failed due to invalid site URL");
			throw new InfoPathException(ex2.Message);
		}
		SPSite val2 = val;
		try
		{
			Uri uri2 = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri);
			Uri uri3 = new Uri(val.Url, UriKind.Absolute);
			if ((!uri.IsLoopback && !uri2.Equals(uri3)) || (uri.IsLoopback && !uri2.PathAndQuery.Equals(uri3.PathAndQuery, StringComparison.OrdinalIgnoreCase)))
			{
				throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminPagesErrorSiteNotFound), new object[2] { formid, siteUrl }));
			}
			if (activateOnSite)
			{
				formTemplate.Activate(val);
			}
			else
			{
				formTemplate.Deactivate(val);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static void EnumFormTemplates(StringDictionary keyValues, out string output)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		output = string.Empty;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("enumformtemplates");
		if (((SPPersistedObjectCollection<FormTemplate>)(object)formsServiceOrThrowException.FormTemplates).Count == 0)
		{
			stringBuilder.Append(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ZeroEnumFormTemplates));
		}
		else
		{
			foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)formsServiceOrThrowException.FormTemplates)
			{
				stringBuilder.Append(item.GetProperty("OriginalFileName"));
				stringBuilder.Append("\t");
				stringBuilder.Append(item.FormId);
				stringBuilder.Append("\n");
			}
		}
		output = stringBuilder.ToString();
	}

	private static void GetFormTemplateProperty(StringDictionary keyValues, out string output)
	{
		FormTemplate formTemplate = null;
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("getformtemplateproperty", CommandType.GetFormTemplateProperty);
		string paramValue = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "filename");
		string paramValue3 = GetParamValue(keyValues, commandSetting, "pn");
		paramValue = GetFormIdentifierFromParameters(paramValue, paramValue2);
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("getformtemplateproperty");
		formTemplate = formsServiceOrThrowException.FormTemplates.Item(paramValue);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { paramValue }));
		}
		if (FormTemplatePropertyMapper.Properties.ContainsKey(paramValue3))
		{
			output = FormTemplatePropertyMapper.Properties[paramValue3].GetValue(formTemplate);
			if (output == null)
			{
				output = string.Empty;
			}
			return;
		}
		throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidFormTemplatePropertyName), new object[1] { paramValue3 }));
	}

	private static void SetFormTemplateProperty(StringDictionary keyValues, out string output)
	{
		FormTemplate formTemplate = null;
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("setformtemplateproperty", CommandType.SetFormTemplateProperty);
		string paramValue = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "filename");
		string paramValue3 = GetParamValue(keyValues, commandSetting, "pn");
		string paramValue4 = GetParamValue(keyValues, commandSetting, "pv");
		paramValue = GetFormIdentifierFromParameters(paramValue, paramValue2);
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("setformtemplateproperty");
		formTemplate = formsServiceOrThrowException.FormTemplates.Item(paramValue);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { paramValue }));
		}
		if (FormTemplatePropertyMapper.Properties.ContainsKey(paramValue3))
		{
			FormTemplatePropertyMapper.FormTemplatePropertyInfo formTemplatePropertyInfo = FormTemplatePropertyMapper.Properties[paramValue3];
			if (formTemplatePropertyInfo.ReadOnly)
			{
				throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplatePropertyIsReadonly), new object[1] { paramValue3 }));
			}
			formTemplatePropertyInfo.SetValue(formTemplate, paramValue4);
			output = string.Empty;
			return;
		}
		throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidFormTemplatePropertyName), new object[1] { paramValue3 }));
	}

	private static void VerifyFormTemplate(StringDictionary keyValues, out string output)
	{
		int num = 0;
		int num2 = 0;
		StringBuilder stringBuilder = new StringBuilder(1024);
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("verifyformtemplate", CommandType.VerifyFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "filename");
		GetFormsServiceOrThrowException("verifyformtemplate");
		paramValue = FilePathUtils.ConvertToAbsoluteFileName(paramValue, InfoPathResourceManager.Ids.AdminOMErrorFileNotFound);
		FilePathUtils.VerifySolutionFileName(paramValue);
		FormTemplateCollection.VerifyFormTemplateInternal(paramValue, out var converterLog);
		for (int i = 0; i < converterLog.Count; i++)
		{
			ConverterLogEntry converterLogEntry = converterLog[i];
			switch (converterLogEntry.MessageInfo.Action)
			{
			case ConverterLogAction.FatalError:
			case ConverterLogAction.FatalErrorNoThrow:
				num2++;
				break;
			case ConverterLogAction.Ignored:
			case ConverterLogAction.DegradedFunctionality:
			case ConverterLogAction.DegradedLayout:
			case ConverterLogAction.DegradedPerformance:
				num++;
				break;
			}
			stringBuilder.Append(converterLogEntry.MessageInfo.Action.ToString());
			stringBuilder.Append(" : ");
			stringBuilder.Append(converterLogEntry.DetailedMessage);
			stringBuilder.Append("\n");
		}
		string text = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterSummaryText), new object[2] { num2, num });
		text += "\n\n";
		stringBuilder.Insert(0, text);
		output = stringBuilder.ToString();
	}

	private static void QuiesceFormTemplate(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("quiesceformtemplate", CommandType.QuiesceFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "filename");
		string paramValue3 = GetParamValue(keyValues, commandSetting, "maxduration");
		paramValue = GetFormIdentifierFromParameters(paramValue, paramValue2);
		if (string.IsNullOrEmpty(paramValue3) || !int.TryParse(paramValue3, out var result) || result <= 0 || result > 1440)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineInvalidParameter), new object[1] { "maxduration" }));
		}
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("quiesceformtemplate");
		FormTemplate formTemplate = formsServiceOrThrowException.FormTemplates.Item(paramValue);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { paramValue }));
		}
		formTemplate.Quiesce(new TimeSpan(0, result, 0));
		((SPPersistedObject)formTemplate).Update();
		output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineSuccessQuiesceFormTemplate), new object[1] { formTemplate.QuiesceEndTime().ToLocalTime().ToString() });
	}

	private static void UnQuiesceFormTemplate(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("unquiesceformtemplate", CommandType.UnquiesceFormTemplate);
		string paramValue = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "filename");
		paramValue = GetFormIdentifierFromParameters(paramValue, paramValue2);
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("unquiesceformtemplate");
		FormTemplate formTemplate = formsServiceOrThrowException.FormTemplates.Item(paramValue);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { paramValue }));
		}
		formTemplate.Unquiesce();
		((SPPersistedObject)formTemplate).Update();
		output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineSuccessUnquiesceFormTemplate);
	}

	private static void QuiesceFormTemplateStatus(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("formtemplatequiescestatus", CommandType.FormTemplateQuiesceStatus);
		string paramValue = GetParamValue(keyValues, commandSetting, "formid");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "filename");
		paramValue = GetFormIdentifierFromParameters(paramValue, paramValue2);
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("formtemplatequiescestatus");
		FormTemplate formTemplate = formsServiceOrThrowException.FormTemplates.Item(paramValue);
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormTemplateNotFound), new object[1] { paramValue }));
		}
		switch (formTemplate.QuiesceStatus)
		{
		case FormTemplate.QuiesceMode.Normal:
			output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineQuiesceStateNormal));
			break;
		case FormTemplate.QuiesceMode.Quiescing:
		{
			DateTime dateTime = formTemplate.QuiesceEndTime().ToLocalTime();
			output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineQuiesceStateQuiescing), new object[1] { dateTime.ToString(CultureInfo.CurrentCulture) });
			break;
		}
		case FormTemplate.QuiesceMode.Quiesced:
			output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CommandLineQuiesceStateQuiesced));
			break;
		}
	}

	private static int ConvertFromStringToInt(string stringValue, CommandSetting cmdSetting)
	{
		try
		{
			return Convert.ToInt32(stringValue, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, cmdSetting._argTypes[1]._paramName, cmdSetting._cmdString);
		}
		catch (OverflowException)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, cmdSetting._argTypes[1]._paramName, cmdSetting._cmdString);
		}
	}

	private static bool ConvertStringToBool(string stringValue, string paramName, string cmdString)
	{
		if (string.Compare(stringValue, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		if (string.Compare(stringValue, bool.FalseString, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return false;
		}
		throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, paramName, cmdString);
	}

	private static void SetFormsServiceProperty(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("setformsserviceproperty");
		CommandSetting commandSetting = GetCommandSetting("setformsserviceproperty", CommandType.SetFormsServiceProperty);
		string paramValue = GetParamValue(keyValues, commandSetting, "pn");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "pv");
		if (FormsServicePropertyMapper.Properties.ContainsKey(paramValue))
		{
			object value = FormsServicePropertyMapper.Properties[paramValue].ValueType switch
			{
				FormsServicePropertyMapper.FormsServicePropertyInfo.PropertyValueType.BooleanValue => ConvertStringToBool(paramValue2, commandSetting._argTypes[1]._paramName, commandSetting._cmdString), 
				FormsServicePropertyMapper.FormsServicePropertyInfo.PropertyValueType.IntValue => ConvertFromStringToInt(paramValue2, commandSetting), 
				FormsServicePropertyMapper.FormsServicePropertyInfo.PropertyValueType.StringValue => paramValue2, 
				_ => null, 
			};
			try
			{
				output = FormsServicePropertyMapper.Properties[paramValue].SetValue(formsServiceOrThrowException, value);
				if (output == null)
				{
					output = string.Empty;
				}
				return;
			}
			catch (ArgumentException ex)
			{
				if (FormsServicePropertyMapper.Properties[paramValue].CreateStsAdmCommandHandlerException)
				{
					throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, commandSetting._argTypes[1]._paramName, commandSetting._cmdString);
				}
				throw new InfoPathException(ex.Message);
			}
		}
		throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, commandSetting._argTypes[0]._paramName, commandSetting._cmdString);
	}

	private static void GetFormsServiceProperty(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		CommandSetting commandSetting = GetCommandSetting("getformsserviceproperty", CommandType.GetFormsServiceProperty);
		string paramValue = GetParamValue(keyValues, commandSetting, "pn");
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("getformsserviceproperty");
		if (FormsServicePropertyMapper.Properties.ContainsKey(paramValue))
		{
			output = FormsServicePropertyMapper.Properties[paramValue].GetValue(formsServiceOrThrowException);
			if (output == null)
			{
				output = string.Empty;
			}
			return;
		}
		throw new StsAdmCommandsHandlerException(StdAtdmException.InvalidParamValue, commandSetting._argTypes[0]._paramName, commandSetting._cmdString);
	}

	private static void AddDataConnectionFile(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("adddataconnectionfile");
		bool overwriteNotAllowedError = false;
		CommandSetting commandSetting = GetCommandSetting("adddataconnectionfile", CommandType.AddDataConnectionFile);
		string paramValue = GetParamValue(keyValues, commandSetting, "fileName");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "webAccessible");
		bool webAccessible = !string.IsNullOrEmpty(paramValue2) && ConvertStringToBool(paramValue2, commandSetting._argTypes[1]._paramName, commandSetting._cmdString);
		string paramValue3 = GetParamValue(keyValues, commandSetting, "overwrite");
		bool overwrite = string.IsNullOrEmpty(paramValue3) || ConvertStringToBool(paramValue3, commandSetting._argTypes[2]._paramName, commandSetting._cmdString);
		string paramValue4 = GetParamValue(keyValues, commandSetting, "category");
		try
		{
			output = string.Format(format: InfoPathResourceManager.GetString((!formsServiceOrThrowException.DataConnectionFiles.AddInternal(paramValue, webAccessible, overwrite, paramValue4, out overwriteNotAllowedError)) ? InfoPathResourceManager.Ids.DataConnectionFileAddSuccess : InfoPathResourceManager.Ids.DataConnectionFileOverwriteSuccess), provider: CultureInfo.InvariantCulture, args: new object[1] { paramValue });
		}
		catch (InfoPathLocalizedException)
		{
			ULS.SendTraceTag(1831956596u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "AddDataConnectionFile failure");
			if (overwriteNotAllowedError)
			{
				output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CmdLineAddDataConnectionFileOverwriteFailure), new object[1] { paramValue });
				return;
			}
			throw;
		}
	}

	private static void RemoveDataConnectionFile(StringDictionary keyValues, out string output)
	{
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("removedataconnectionfile");
		CommandSetting commandSetting = GetCommandSetting("removedataconnectionfile", CommandType.RemoveDataConnectionFile);
		string paramValue = GetParamValue(keyValues, commandSetting, "fileName");
		try
		{
			formsServiceOrThrowException.DataConnectionFiles.RemoveInternal(paramValue);
			output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileRemoveSuccess), new object[1] { paramValue });
		}
		catch (InfoPathLocalizedException)
		{
			throw;
		}
	}

	private static void EnumerateDataConnectionFiles(StringDictionary keyValues, out string output)
	{
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("enumdataconnectionfiles");
		CommandSetting commandSetting = GetCommandSetting("enumdataconnectionfiles", CommandType.EnumDataConnectionFiles);
		string paramValue = GetParamValue(keyValues, commandSetting, "mode");
		EnumMode enumMode;
		string[] array = formsServiceOrThrowException.DataConnectionFiles.EnumerateInternal(paramValue, out enumMode);
		StringBuilder stringBuilder = new StringBuilder();
		if (array.Length > 0)
		{
			string[] array2 = array;
			foreach (string value in array2)
			{
				stringBuilder.Append(value);
				stringBuilder.Append("\n");
			}
			output = stringBuilder.ToString();
		}
		else
		{
			output = InfoPathResourceManager.GetString((enumMode == EnumMode.emAll) ? InfoPathResourceManager.Ids.DataConnectionFileEnumNoDataConnectionFiles : InfoPathResourceManager.Ids.DataConnectionFileEnumNoUnreferencedDataConnectionFiles);
		}
	}

	private static void EnumerateDataConnectionFileDependents(StringDictionary keyValues, out string output)
	{
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("enumdataconnectionfiledependants");
		CommandSetting commandSetting = GetCommandSetting("enumdataconnectionfiledependants", CommandType.EnumDataConnectionFileDependents);
		string paramValue = GetParamValue(keyValues, commandSetting, "fileName");
		string[] array = formsServiceOrThrowException.DataConnectionFiles.EnumerateDependents(paramValue);
		StringBuilder stringBuilder = new StringBuilder();
		if (array.Length > 0)
		{
			string[] array2 = array;
			foreach (string value in array2)
			{
				stringBuilder.Append(value);
				stringBuilder.Append("\n");
			}
			output = stringBuilder.ToString();
		}
		else
		{
			output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileEnumDependentsNoReferenceFailure);
		}
	}

	private static void GetDataConnectionFileProperty(StringDictionary keyValues, out string output)
	{
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("getdataconnectionfileproperty");
		CommandSetting commandSetting = GetCommandSetting("getdataconnectionfileproperty", CommandType.GetDataConnectionFileProperty);
		string paramValue = GetParamValue(keyValues, commandSetting, "fileName");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "pn");
		output = formsServiceOrThrowException.DataConnectionFiles.GetProperty(paramValue, paramValue2);
	}

	private static void SetDataConnectionFileProperty(StringDictionary keyValues, out string output)
	{
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("setdataconnectionfileproperty");
		CommandSetting commandSetting = GetCommandSetting("setdataconnectionfileproperty", CommandType.SetDataConnectionFileProperty);
		string paramValue = GetParamValue(keyValues, commandSetting, "fileName");
		string paramValue2 = GetParamValue(keyValues, commandSetting, "pn");
		string paramValue3 = GetParamValue(keyValues, commandSetting, "pv");
		formsServiceOrThrowException.DataConnectionFiles.SetProperty(paramValue, paramValue2, paramValue3);
		output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileSetPropertySuccess), new object[2] { paramValue3, paramValue });
	}

	private static void AllowWebServiceProxy(StringDictionary keyValues, out string output)
	{
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("allowwebserviceproxy");
		CommandSetting commandSetting = GetCommandSetting("allowwebserviceproxy", CommandType.AllowWebServiceProxy);
		string paramValue = GetParamValue(keyValues, commandSetting, "url");
		bool enable = ConvertStringToBool(GetParamValue(keyValues, commandSetting, "enable"), commandSetting._argTypes[1]._paramName, commandSetting._cmdString);
		formsServiceOrThrowException.AllowWebServiceProxy(paramValue, enable);
		output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsServiceProxyWebEnableProxySuccess));
	}

	private static void AllowUserFormWebServiceProxy(StringDictionary keyValues, out string output)
	{
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("allowuserformwebserviceproxy");
		CommandSetting commandSetting = GetCommandSetting("allowuserformwebserviceproxy", CommandType.AllowUserFormWebServiceProxy);
		string paramValue = GetParamValue(keyValues, commandSetting, "url");
		bool enable = ConvertStringToBool(GetParamValue(keyValues, commandSetting, "enable"), commandSetting._argTypes[1]._paramName, commandSetting._cmdString);
		formsServiceOrThrowException.AllowUserFormWebServiceProxy(paramValue, enable);
		output = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormsServiceProxyWebEnableProxySuccess));
	}

	private static void AddExemptUserAgent(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("addexemptuseragent");
		CommandSetting commandSetting = GetCommandSetting("addexemptuseragent", CommandType.AddExemptUserAgent);
		string paramValue = GetParamValue(keyValues, commandSetting, "name");
		formsServiceOrThrowException.ExemptUserAgents.Add(paramValue);
	}

	private static void RemoveExemptUserAgent(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("removeexemptuseragent");
		CommandSetting commandSetting = GetCommandSetting("removeexemptuseragent", CommandType.RemoveExemptUserAgent);
		string paramValue = GetParamValue(keyValues, commandSetting, "name");
		formsServiceOrThrowException.ExemptUserAgents.Remove(paramValue);
	}

	private static void EnumExemptUserAgents(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("enumexemptuseragents");
		if (((SPPersistedObjectCollection<ExemptUserAgent>)(object)formsServiceOrThrowException.ExemptUserAgents).Count == 0)
		{
			output = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ZeroEnumExemptUserAgents);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ExemptUserAgent item in (SPPersistedObjectCollection<ExemptUserAgent>)(object)formsServiceOrThrowException.ExemptUserAgents)
		{
			stringBuilder.Append(((SPPersistedObject)item).DisplayName);
			stringBuilder.Append("\n");
		}
		output = stringBuilder.ToString();
	}

	private static void ReconvertAllFormTemplates(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		FormsService formsServiceOrThrowException = GetFormsServiceOrThrowException("reconvertallformtemplates");
		formsServiceOrThrowException.FormTemplates.ReconvertAll();
	}

	private static void ExportIpfsAdminObjects(StringDictionary keyValues, out string output)
	{
		output = string.Empty;
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService == (SPPersistedObject)null)
		{
			throw new StsAdmCommandsHandlerException(StdAtdmException.FormServerNotEnabled, string.Empty, "exportipfsadminobjects");
		}
		CommandSetting commandSetting = GetCommandSetting("exportipfsadminobjects", CommandType.ExportIpfsAdminObjects);
		string paramValue = GetParamValue(keyValues, commandSetting, "filename");
		string text = FilePathUtils.ConvertToAbsoluteFileName(paramValue, verifyExistance: false, InfoPathResourceManager.Ids.AdminImportFileNotFound);
		if (File.Exists(text))
		{
			output = string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminExportFileExists), new object[1] { text });
		}
		else
		{
			AdminImportExport.ExportAdminObjects(formsService, text, out var warnings, out var errors);
			warnings.AddRange(errors);
			output = string.Join("\n", warnings.ToArray());
		}
	}
}
