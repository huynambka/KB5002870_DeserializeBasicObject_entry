using System.IO;
using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal sealed class MainCSSEntry : ServerScriptDataManagerEntry
{
	private string _lcid;

	internal string Lcid => _lcid;

	internal MainCSSEntry(string lcid)
	{
		_lcid = lcid;
		_encoding = Encoding.UTF8;
		_scriptFileBuffer = Encoding.UTF8.GetBytes(GetMainCSS());
	}

	private static string GetMainCSS()
	{
		string text = "";
		StreamReader streamReader = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				streamReader = new StreamReader(UrlManager.GetLocalFilePath(LocalizedServerFile.MainStyles));
			}
			return streamReader.ReadToEnd();
		}
		catch (IOException innerException)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError, innerException);
		}
		finally
		{
			streamReader?.Dispose();
		}
	}

	public override int GetHashCode()
	{
		return Lcid.GetHashCode();
	}
}
