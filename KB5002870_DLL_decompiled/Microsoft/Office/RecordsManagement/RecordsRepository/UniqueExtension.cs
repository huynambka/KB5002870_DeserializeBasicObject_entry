using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class UniqueExtension
{
	private static Random rand = new Random((int)DateTime.Now.Ticks);

	private static int cchDigits = 6;

	private static string Separator = "_";

	public static int Length => cchDigits + Separator.Length;

	public static string GetUniqueExtension()
	{
		StringBuilder stringBuilder = new StringBuilder(Separator);
		for (int i = 0; i < cchDigits; i++)
		{
			uint num = (uint)rand.Next(36);
			if (num < 10)
			{
				stringBuilder.Append(num);
			}
			else
			{
				stringBuilder.Append((char)(65 + (num - 10)));
			}
		}
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(1634695784u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Verbose, "Generated unique extension {0}", text);
		return text;
	}
}
