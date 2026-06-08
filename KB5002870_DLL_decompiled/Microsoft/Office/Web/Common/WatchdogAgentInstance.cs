using System.Text;

namespace Microsoft.Office.Web.Common;

public class WatchdogAgentInstance : ConsoleAgentInstance
{
	public string ShouldRunSettingName { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(base.ToString());
		stringBuilder.AppendFormat("\tShouldRunSettingName: {0}\n", ShouldRunSettingName);
		return stringBuilder.ToString();
	}
}
