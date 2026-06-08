using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class Action : MetadataObject, IAction, IMetadataObject, IMetadataStruct
{
	private Entity entity;

	private NamedActionParameterDictionary napd;

	private string url;

	private string imageUrl;

	private byte position;

	private bool isOpenedInNewWindow;

	public string ImageUrl => imageUrl;

	public bool IsOpenedInNewWindow => isOpenedInNewWindow;

	public byte Position => position;

	public string Url => url;

	internal Action(string name, IDynamicMetadataProvider provider, string url, string imageUrl, bool isOpenedInNewWindow, byte position, Entity entity)
		: base(name, provider)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrl"), "url");
		}
		if (url.Length > 2080)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrlLength"), "url");
		}
		if (imageUrl != null && imageUrl.Length > 2080)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadImageUrlLength"), "imageUrl");
		}
		if (position == 0)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadPosition"), "position");
		}
		this.entity = entity;
		this.position = position;
		this.isOpenedInNewWindow = isOpenedInNewWindow;
		this.url = url;
		this.imageUrl = imageUrl;
	}

	public INamedActionParameterDictionary GetActionParameters()
	{
		if (napd == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				napd = base.DynamicMetadataProvider.GetActionParameters(this);
			}
			else
			{
				napd = new NamedActionParameterDictionary(0);
			}
		}
		return (INamedActionParameterDictionary)(object)napd;
	}

	public IDataClass GetDataClass()
	{
		return (IDataClass)(object)entity;
	}

	public string GetParameterizedUrl(IInstance instance)
	{
		INamedActionParameterDictionary actionParameters = GetActionParameters();
		if (((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count > 0)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return instance.GetActionUrl((IAction)(object)this);
		}
		return Url;
	}

	public bool DoesWorkWith(IView view)
	{
		return DataClassRuntime.Instance.DoesActionWorkWithView((IAction)(object)this, view);
	}

	internal static Action ReadXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return ActionParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl)
		{
			Action action = new Action(name, null, url, imageUrl, isOpenedInNewWindow, position, entity);
			action.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return action;
		}, delegate(Action action)
		{
			action.ReadResources(xmlReader, parseContext, packageContents);
		}, delegate(Action action)
		{
			ActionParameter actionParameter = ActionParameter.ReadXml(xmlReader, parseContext, action, packageContents, metadataCatalog);
			action.AddActionParameter(actionParameter);
			return actionParameter;
		});
	}

	internal static Action MergeXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		return ActionParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			IAction val = null;
			((IReadOnlyDictionary<string, IAction>)(object)entity.GetActions()).TryGetValue(name, ref val);
			return (Action)(object)val;
		}, delegate(Action action)
		{
			action.ReadResources(xmlReader, parseContext, packageContents);
		}, (Action action3) => ActionParameter.MergeXml(xmlReader, parseContext, action3, packageContents, metadataCatalog));
	}

	private void AddActionParameter(ActionParameter actionParameter)
	{
		NamedActionParameterDictionary namedActionParameterDictionary = GetActionParameters() as NamedActionParameterDictionary;
		if (namedActionParameterDictionary == null)
		{
			if (napd != null)
			{
				namedActionParameterDictionary = new NamedActionParameterDictionary(napd.Count);
				foreach (KeyValuePair<string, IActionParameter> item in napd)
				{
					namedActionParameterDictionary.Set(item.Key, item.Value);
				}
			}
			else
			{
				namedActionParameterDictionary = new NamedActionParameterDictionary();
			}
			napd = namedActionParameterDictionary;
		}
		namedActionParameterDictionary.Set(actionParameter.Name, (IActionParameter)(object)actionParameter);
	}
}
