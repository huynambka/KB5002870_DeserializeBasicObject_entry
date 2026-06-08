using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.SPExtensions.ISPCompMgr;

namespace Microsoft.SharePoint.Client;

internal class CompMgr : ICompMgrInit
{
	internal struct CompSet
	{
		public string name;

		public string compMgrFile;

		public Assembly compMgrAsm;

		public CompSet(string nameIn)
		{
			name = nameIn;
			compMgrFile = null;
			compMgrAsm = null;
		}
	}

	private CompSet csProduction;

	private LoggerDelegate logger;

	private InstallPathDelegate installPath;

	private string appName;

	void ICompMgrInit.SetAppName(string appNameIn)
	{
		appName = appNameIn;
	}

	private bool CheckFolderHasCompMgr(string folder)
	{
		LogWrapper("CheckFolderHasCompMgr:Checking " + folder, TraceLevel.Info);
		string path = Path.Combine(folder, "compmgr.dll");
		return File.Exists(path);
	}

	string ICompMgrInit.FindProductionCompSetPath()
	{
		string text = Path.Combine(InstallPathWrapper(), appName);
		text += "\\production";
		IEnumerable<string> enumerable = Directory.EnumerateDirectories(text);
		string text2 = "";
		foreach (string item in enumerable)
		{
			if (string.Compare(item, text2) > 0 && CheckFolderHasCompMgr(item))
			{
				text2 = item;
			}
		}
		LogWrapper("FindProductionCompSetPath = " + text2, TraceLevel.Info);
		return text2;
	}

	bool ICompMgrInit.GetAllData(string folderProduction)
	{
		csProduction = BuildCompSet(CompMgrRoot.defaultSetName, folderProduction);
		LogWrapper("Built initial compset", TraceLevel.Info);
		return true;
	}

	ICompMgr ICompMgrInit.Reload()
	{
		object obj = csProduction.compMgrAsm.CreateInstance(CompMgrRoot.typeNameCompMgr);
		ICompMgr result = (ICompMgr)((obj is ICompMgr) ? obj : null);
		LogWrapper("Loaded real CompMgr", TraceLevel.Info);
		return result;
	}

	void ICompMgrInit.SetLogger(LoggerDelegate loggerIn)
	{
		logger = loggerIn;
	}

	void ICompMgrInit.SetInstallPath(InstallPathDelegate installPathIn)
	{
		installPath = installPathIn;
	}

	private string InstallPathWrapper()
	{
		if (installPath != null)
		{
			return installPath.Invoke();
		}
		return "";
	}

	private void LogWrapper(string s, TraceLevel level)
	{
		if (logger != null)
		{
			logger.Invoke("Init Component Manager: " + s, (short)level);
		}
	}

	private CompSet BuildCompSet(string name, string folder)
	{
		CompSet result = new CompSet(name);
		result.compMgrFile = GetCompMgrName(folder);
		result.compMgrAsm = LoadAssembly(result.compMgrFile);
		return result;
	}

	private string GetCompMgrName(string pathCompSet)
	{
		return pathCompSet + "\\compmgr.dll";
	}

	private Assembly LoadAssembly(string assemblyPath)
	{
		Assembly assembly = null;
		try
		{
			return Assembly.LoadFile(assemblyPath);
		}
		catch (Exception ex)
		{
			LogWrapper("assembly: " + assemblyPath, TraceLevel.Error);
			throw new InvalidOperationException(ex.Message);
		}
	}
}
