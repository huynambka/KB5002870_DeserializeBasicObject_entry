using System.Reflection;

namespace Microsoft.Web.Design.Server;

internal interface IExecutableServerElementMethods
{
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void GetValues();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void GetTemplates();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void SetRegionContent(string regionName, string content);

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	void SetTemplateContent(string templateName, string content);
}
