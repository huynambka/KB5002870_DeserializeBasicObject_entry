using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Resources;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal sealed class RCResourceManager : ResourceManager, IRCResourceManager
{
	private static object LockHelper = new object();

	private static volatile RCResourceManager SingleInstance;

	public static RCResourceManager Instance
	{
		get
		{
			if (SingleInstance == null)
			{
				lock (LockHelper)
				{
					if (SingleInstance == null)
					{
						SingleInstance = GetInstance();
					}
				}
			}
			return SingleInstance;
		}
	}

	private RCResourceManager(string baseName, Assembly assembly)
		: base(baseName, assembly)
	{
		ULS.SendTraceTag(909469028u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Resource assembly dll {0} is loaded.", assembly.FullName);
	}

	private static RCResourceManager GetInstance()
	{
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "Microsoft.Office.Project.Shared.Intl";
		assemblyName.Version = name.Version;
		assemblyName.SetPublicKey(name.GetPublicKey());
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		return new RCResourceManager("Microsoft.Office.Project.ReportCenterResources", Assembly.Load(assemblyName));
	}

	public string GetStringValue(string stringId, CultureInfo ci)
	{
		try
		{
			return GetString(stringId, ci);
		}
		catch
		{
			return stringId;
		}
	}

	public string GetColumnName(string colName, CultureInfo ci)
	{
		string stringId = string.Format(CultureInfo.InvariantCulture, "FIELD_{0}", new object[1] { colName.Replace(" ", "").ToUpper(CultureInfo.InvariantCulture) });
		return GetStringValue(stringId, ci);
	}

	public string GetLocalizedFileName(string stringId, CultureInfo ci)
	{
		return StripInvalidCharacters(GetStringValue(stringId, ci));
	}

	public string StripInvalidCharacters(string text)
	{
		ULS.SendTraceTag(2433175u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, "Text to Clean: {0}", PIIUtility.FormatForPIIScrub(text));
		HashSet<char> hashSet = new HashSet<char>();
		hashSet.Add('<');
		hashSet.Add('>');
		hashSet.Add(':');
		hashSet.Add('"');
		hashSet.Add('/');
		hashSet.Add('\\');
		hashSet.Add('|');
		hashSet.Add('?');
		hashSet.Add('*');
		hashSet.Add('#');
		hashSet.Add('%');
		hashSet.Add('&');
		hashSet.Add('{');
		hashSet.Add('}');
		hashSet.Add('~');
		HashSet<char> hashSet2 = hashSet;
		char[] array = text.TrimStart('.').TrimEnd('.').ToCharArray();
		int num = -1;
		for (int i = 0; i < array.Length; i++)
		{
			if (hashSet2.Contains(array[i]))
			{
				array[i] = '_';
			}
			else if (array[i] == '.')
			{
				if (num != -1)
				{
					array[num] = '_';
				}
				num = i;
			}
		}
		return new string(array);
	}
}
