using System.IO;
using System.Reflection;
using System.Text;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

internal abstract class BdcDatabaseExtensionUpgradeAction : SPContentDatabaseExtensionUpgradeAction
{
	protected void ExecuteScriptFromResource(string resourceName)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
		using StreamReader sqlReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, 1024, leaveOpen: true);
		ExecuteSql(sqlReader, 0);
	}
}
