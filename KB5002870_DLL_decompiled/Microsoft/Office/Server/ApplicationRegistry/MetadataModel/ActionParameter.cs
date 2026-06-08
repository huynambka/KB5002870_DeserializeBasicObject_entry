using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ActionParameter : MetadataObject
{
	internal const string IndexFieldName = "index";

	internal const string ActionIdFieldName = "actionId";

	private static IActionParameterMaterializer actionParameterMaterializer = MaterializerFactory.CreateActionParameterMaterializer();

	private static IActionMaterializer actionMaterializer = MaterializerFactory.CreateActionMaterializer();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte index;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint actionId;

	public byte Index => index;

	internal ActionParameter()
	{
		Initialize();
	}

	public Action GetAction()
	{
		return (Action)actionMaterializer.GetById(actionId);
	}

	public static ActionParameter GetById(uint metadataObjectId)
	{
		return (ActionParameter)actionParameterMaterializer.GetById(metadataObjectId);
	}

	protected new void Initialize()
	{
		index = 0;
		actionId = 0u;
	}
}
