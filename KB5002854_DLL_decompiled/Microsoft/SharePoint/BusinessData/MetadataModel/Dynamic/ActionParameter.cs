using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class ActionParameter : MetadataObject, IActionParameter, IMetadataObject, IMetadataStruct
{
	private Action action;

	private byte index;

	public byte Index => index;

	internal ActionParameter(string name, IDynamicMetadataProvider provider, byte index, Action action)
		: base(name, provider)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		this.action = action;
		this.index = index;
	}

	public IAction GetAction()
	{
		return (IAction)(object)action;
	}

	internal static ActionParameter ReadXml(XmlReader xmlReader, ParseContext parseContext, Action action, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return ActionParameterParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte index)
		{
			ActionParameter actionParameter = new ActionParameter(name, null, index, action);
			actionParameter.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return actionParameter;
		}, delegate(ActionParameter actionParameter)
		{
			actionParameter.ReadResources(xmlReader, parseContext, packageContents);
		}, (ActionParameter actionParameter3) => actionParameter3);
	}

	internal static ActionParameter MergeXml(XmlReader xmlReader, ParseContext parseContext, Action action, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		return ActionParameterParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			IActionParameter val = null;
			((IReadOnlyDictionary<string, IActionParameter>)(object)action.GetActionParameters()).TryGetValue(name, ref val);
			return (ActionParameter)(object)val;
		}, delegate(ActionParameter actionParameter)
		{
			actionParameter.ReadResources(xmlReader, parseContext, packageContents);
		});
	}

	internal static string ConstructParameterName(string typeDescriptorName, byte idOrdinal)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[2] { typeDescriptorName, idOrdinal });
	}
}
