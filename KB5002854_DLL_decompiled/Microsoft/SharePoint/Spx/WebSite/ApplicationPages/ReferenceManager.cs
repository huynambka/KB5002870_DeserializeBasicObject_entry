using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Reflection;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

internal class ReferenceManager : WebFormsReferenceManager
{
	private ArrayList directives;

	private ITypeResolutionService typeResolutionService;

	internal ReferenceManager(ITypeResolutionService typeResolutionService)
	{
		this.typeResolutionService = typeResolutionService;
		directives = new ArrayList();
		RegisterDirective value = new RegisterDirective("iws", "Microsoft.SharePoint.Spx.WebSite.Controls", Assembly.GetExecutingAssembly().FullName);
		directives.Add(value);
	}

	public override Type GetType(string tagPrefix, string tagName)
	{
		foreach (object directive in directives)
		{
			RegisterDirective registerDirective = (RegisterDirective)directive;
			if (registerDirective.TagPrefix == tagPrefix)
			{
				string name = registerDirective.ConstructTypeName(tagName);
				return typeResolutionService.GetType(name);
			}
		}
		return null;
	}

	public override string GetTagPrefix(Type objectType)
	{
		string fullName = objectType.Assembly.FullName;
		string text = objectType.Namespace;
		foreach (object directive in directives)
		{
			RegisterDirective registerDirective = (RegisterDirective)directive;
			if (registerDirective.Namespace == text && registerDirective.Assembly == fullName)
			{
				return registerDirective.TagPrefix;
			}
		}
		return null;
	}

	public override string RegisterTagPrefix(Type objectType)
	{
		return null;
	}

	public override ICollection GetRegisterDirectives()
	{
		ArrayList arrayList = new ArrayList(directives.Count);
		foreach (object directive in directives)
		{
			RegisterDirective registerDirective = (RegisterDirective)directive;
			arrayList.Add(registerDirective.Html);
		}
		return arrayList;
	}

	public override string GetUserControlPath(string tagPrefix, string tagName)
	{
		return null;
	}
}
