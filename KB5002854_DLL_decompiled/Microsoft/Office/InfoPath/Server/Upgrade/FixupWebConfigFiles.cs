using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

[TargetSchemaVersion("14.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.9999.0")]
internal class FixupWebConfigFiles : IisWebSiteAction
{
	private const string InfoPathOMAssembly = "Microsoft.Office.InfoPath";

	private const string InfoPathServerAssembly = "Microsoft.Office.InfoPath.Server";

	private const string InfoPathServerControlNamespace = "Microsoft.Office.InfoPath.Server.Controls.WebUI";

	private string[] assemblyNames = new string[2] { "Microsoft.Office.InfoPath", "Microsoft.Office.InfoPath.Server" };

	private string[] mergeActionIds = new string[3] { "0F718BD6-3CFC-4158-97FE-2DBB459E6BC9", "5173FCBB-1DEF-4030-A6B9-3720FC5D4D33", "AF8445E4-5685-4a45-AC60-C7BCB4FA8036" };

	public override string Description => "Add required IPFS web.config sections to the web application's web.config.";

	public override void Upgrade()
	{
		string text = "12.0.0.0";
		string text2 = "16.0.0.0";
		((SPAction)this).Log.Info("Ensuring InfoPath Web controls are marked safe");
		XmlNode safeControlsNode = base.SafeControlsNode;
		((SPAction)this).Log.Debug(string.Format(CultureInfo.InvariantCulture, "Ensuring namespace {0} in assembly {1} is marked safe", new object[2] { "Microsoft.Office.InfoPath.Server.Controls.WebUI", "Microsoft.Office.InfoPath.Server" }));
		m_WebConfigurationModified |= EnsureSafeControlNode(safeControlsNode, "Microsoft.Office.InfoPath.Server, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.InfoPath.Server.Controls.WebUI", "*", addSafeAgainstScript: true);
		((SPAction)this).Log.Info("Adding/updating runtime assembly bindings");
		XmlNode runtimeAssemblyBindingNode = base.RuntimeAssemblyBindingNode;
		string[] array = assemblyNames;
		foreach (string text3 in array)
		{
			((SPAction)this).Log.Debug(string.Format(CultureInfo.InvariantCulture, "Ensuring assembly binding for assembly {0} is redirected from version {1} to version {2}", new object[3] { text3, text, text2 }));
			m_WebConfigurationModified |= EnsureRedirectionEntry(runtimeAssemblyBindingNode, text3, "71e9bce111e9429c", "neutral", text, text2);
		}
		m_WebConfigurationModified |= FixAssemblyVersion("configuration/system.web/compilation/assemblies/add", "assembly", "Microsoft.Office.InfoPath.Server", text, text2);
		XmlNode mergedActionsNode = base.MergedActionsNode;
		((SPAction)this).Log.Info("Ensure IPFS merge action Ids exist and have the correct src attribute");
		string[] array2 = mergeActionIds;
		foreach (string mergedActionId in array2)
		{
			m_WebConfigurationModified |= EnsureMergedActionId(mergedActionsNode, mergedActionId, IisWebSiteAction.IpfsWebConfigSourceFile, forceUpdate: true);
		}
	}
}
