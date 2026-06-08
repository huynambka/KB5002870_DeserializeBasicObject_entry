using System;
using System.Collections;
using System.Web.UI.Design;

namespace Microsoft.Web.Design;

internal class ReferenceManager : WebFormsReferenceManager, IWebFormReferenceManager
{
	private RegisterDirectiveManager _registerDirectiveManager;

	internal ReferenceManager(RegisterDirectiveManager registerDirectiveManager)
	{
		_registerDirectiveManager = registerDirectiveManager;
	}

	internal void Dispose()
	{
		_registerDirectiveManager = null;
	}

	Type IWebFormReferenceManager.GetObjectType(string tagPrefix, string typeName)
	{
		return GetType(tagPrefix, typeName);
	}

	string IWebFormReferenceManager.GetTagPrefix(Type objectType)
	{
		return GetTagPrefix(objectType);
	}

	string IWebFormReferenceManager.GetRegisterDirectives()
	{
		return _registerDirectiveManager.GetRegisterDirectivesHtml();
	}

	public override Type GetType(string tagPrefix, string tagName)
	{
		return _registerDirectiveManager.GetCustomControlType(tagPrefix, tagName);
	}

	public override string GetTagPrefix(Type objectType)
	{
		return _registerDirectiveManager.GetTagPrefix(objectType);
	}

	public override string RegisterTagPrefix(Type objectType)
	{
		string result = null;
		RegisterDirective registerDirective = null;
		registerDirective = _registerDirectiveManager.EnsureCustomControlRegisterDirective(objectType);
		if (registerDirective != null)
		{
			result = registerDirective.TagPrefix;
		}
		return result;
	}

	public override ICollection GetRegisterDirectives()
	{
		return _registerDirectiveManager.GetRegisterDirectivesHtmlCollection();
	}

	public override string GetUserControlPath(string tagPrefix, string tagName)
	{
		string userControlPath = _registerDirectiveManager.GetUserControlPath(tagPrefix, tagName);
		if (userControlPath != null)
		{
			return userControlPath;
		}
		if (tagPrefix.Equals("_controltemplates"))
		{
			userControlPath = "~/_controltemplates/";
			return userControlPath + tagName;
		}
		return null;
	}
}
