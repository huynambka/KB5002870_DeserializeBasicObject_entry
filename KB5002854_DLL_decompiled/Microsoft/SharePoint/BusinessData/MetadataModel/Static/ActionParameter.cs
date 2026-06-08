using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class ActionParameter : MetadataObject, IActionParameter, IMetadataObject, IMetadataStruct
{
	internal const string IndexFieldName = "index";

	internal const string ActionFieldName = "action";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte index;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Action action;

	private uint actionObjectCacheInvalidationStamp;

	public byte Index => index;

	internal ActionParameter(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	public IAction GetAction()
	{
		IActionMaterializer actionMaterializer = base.MaterializerFactory.CreateActionMaterializer();
		if (actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (actionObjectCacheInvalidationStamp != actionMaterializer.ObjectCacheInvalidationStamp)
				{
					action = (Action)actionMaterializer.GetById(Convert.ToUInt32(action.Id, CultureInfo.InvariantCulture));
					actionObjectCacheInvalidationStamp = actionMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IAction)(object)action;
	}

	internal static ActionParameter GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (ActionParameter)materializerFactory.CreateActionParameterMaterializer().GetById(metadataObjectId);
	}

	protected new void Initialize()
	{
		index = 0;
		action = null;
		actionObjectCacheInvalidationStamp = uint.MaxValue;
	}
}
