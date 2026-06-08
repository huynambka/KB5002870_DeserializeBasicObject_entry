using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ActionParameter : AccessControlledMetadataObject
{
	private byte index;

	private uint actionId;

	public new string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_BadName")), base.Id, Name, "Name", typeof(ActionParameter));
			}
			if (value.Length > 4000)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_BadNameLength")), base.Id, Name, "Name", typeof(ActionParameter));
			}
			if (!Action.Entity.HasSpecificFinder())
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_InvalidForEntity"), new object[1] { Action.Entity.Name }));
			}
			bool flag = false;
			foreach (Property property in base.Properties)
			{
				if (property.Name.Equals("IdOrdinal", StringComparison.Ordinal))
				{
					flag = true;
				}
			}
			if (!flag && !MetadataCatalog.ServiceApplicationProxy.CheckPathInMethodInstances(Action.Entity.Id, value, (MethodInstanceType)2, MetadataCatalog.PartitionId, out var _))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_NoField"), new object[2] { Action.Name, base.Name }), "value");
			}
			base.Name = value;
		}
	}

	public byte Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public Action Action => Action.GetById(actionId, MetadataCatalog);

	internal ActionParameter(string name, bool isCached, int version, byte index, uint actionId, uint id, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		this.actionId = actionId;
		base.Name = name;
		this.index = index;
	}

	public static ActionParameter GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		ActionParameterStruct actionParameterById = metadataCatalog.ServiceApplicationProxy.GetActionParameterById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(actionParameterById, metadataCatalog);
	}

	internal static ActionParameter Create(string name, bool isCached, byte index, Action action, bool resolveName, AdministrationMetadataCatalog metadataCatalog)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "ActionParameter" }), "name");
		}
		if (name.Length > 4000)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_BadNameLength"), "name");
		}
		if (resolveName && !metadataCatalog.ServiceApplicationProxy.CheckPathInMethodInstances(action.Entity.Id, name, (MethodInstanceType)2, action.MetadataCatalog.PartitionId, out var _))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_NoField"), new object[2] { action.Name, name }), "name");
		}
		return CreateParameterCommon(name, isCached, index, action, metadataCatalog);
	}

	internal static ActionParameter Create(byte idOrdinal, bool isCached, byte index, Action action, AdministrationMetadataCatalog metadataCatalog)
	{
		Identifier identifier = null;
		foreach (Identifier identifier2 in action.Entity.Identifiers)
		{
			if (identifier2.OrdinalNumber == idOrdinal)
			{
				identifier = identifier2;
				break;
			}
		}
		if (identifier == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_OrdinalInvalid"), new object[2]
			{
				action.Entity.Name,
				idOrdinal
			}), "idOrdinal");
		}
		string text = ConstructParameterName(identifier.Name, idOrdinal);
		ActionParameter actionParameter = CreateParameterCommon(text, isCached, index, action, metadataCatalog);
		actionParameter.Properties.Add("IdOrdinal", idOrdinal);
		return actionParameter;
	}

	private static TypeDescriptor GetIdentifierTypeDescriptor(Entity entity, byte idOrdinal)
	{
		IdentifierStruct[] identifiersForEntity = entity.MetadataCatalog.ServiceApplicationProxy.GetIdentifiersForEntity(entity.Id, entity.MetadataCatalog.PartitionId);
		View defaultSpecificFinderView = entity.GetDefaultSpecificFinderView();
		foreach (TypeDescriptor field in defaultSpecificFinderView.Fields)
		{
			if (!field.ContainsIdentifier)
			{
				continue;
			}
			if (field.IsIdentifierSet)
			{
				if (field.IdentifierReference.EntityReference.Name == entity.Name && field.IdentifierReference.EntityReference.Namespace == entity.Namespace)
				{
					Identifier identifier = field.IdentifierReference.GetIdentifier();
					if (identifier.OrdinalNumber == idOrdinal)
					{
						return field;
					}
				}
				continue;
			}
			TypeDescriptorStruct[] childTypeDescriptorsWithIdentifiersForTypeDescriptor = entity.MetadataCatalog.ServiceApplicationProxy.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor((TypeDescriptorStruct)field.CreateStruct());
			TypeDescriptorStruct[] array = childTypeDescriptorsWithIdentifiersForTypeDescriptor;
			foreach (TypeDescriptorStruct typeDescriptorStruct in array)
			{
				if (!(typeDescriptorStruct.IdentifierReferenceEntityName == entity.Name) || !(typeDescriptorStruct.IdentifierReferenceEntityNamespace == entity.Namespace))
				{
					continue;
				}
				IdentifierStruct identifierStruct = null;
				if (typeDescriptorStruct.IdentifierId != 0)
				{
					identifierStruct = entity.MetadataCatalog.ServiceApplicationProxy.GetIdentifierById(typeDescriptorStruct.IdentifierId, performErrorCheck: true, entity.MetadataCatalog.PartitionId);
				}
				else
				{
					IdentifierStruct[] array2 = identifiersForEntity;
					foreach (IdentifierStruct identifierStruct2 in array2)
					{
						if (typeDescriptorStruct.IdentifierReferenceName.Equals(identifierStruct2.Name))
						{
							identifierStruct = identifierStruct2;
							break;
						}
					}
				}
				if (identifierStruct.OrdinalNumber == idOrdinal)
				{
					return TypeDescriptor.CreateFrom(typeDescriptorStruct, entity.MetadataCatalog);
				}
			}
		}
		return null;
	}

	internal static string ConstructParameterName(string typeDescriptorName, byte idOrdinal)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[2] { typeDescriptorName, idOrdinal });
	}

	private static ActionParameter CreateParameterCommon(string name, bool isCached, byte index, Action action, AdministrationMetadataCatalog metadataCatalog)
	{
		ActionParameterStruct rawValues = new ActionParameterStruct(0u, name, isCached, 0, metadataCatalog.PartitionId, index, action.Id);
		ActionParameterStruct actionParameterStruct = (ActionParameterStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, action.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(actionParameterStruct, metadataCatalog);
	}

	public override void Read()
	{
		ActionParameterStruct actionParameterById = MetadataCatalog.ServiceApplicationProxy.GetActionParameterById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(actionParameterById);
		Index = actionParameterById.Index;
		if (actionId != actionParameterById.ActionId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Action", "ActionParameter" }));
		}
	}

	public static ActionParameter MergeXml(string xml, out string[] errors, PackageContents packageContents, Action action, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct mergedStruct = new ActionParameterStruct();
		action.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, action.CreateStruct(), ref mergedStruct, settingId);
		action.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((ActionParameterStruct)mergedStruct, action.MetadataCatalog);
	}

	public static ActionParameter ReadXml(string xml, out string[] errors, PackageContents packageContents, Action action)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		MetadataObjectStruct readStruct = new ActionParameterStruct();
		action.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, action.CreateStruct(), ref readStruct);
		action.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((ActionParameterStruct)readStruct, action.MetadataCatalog);
	}

	internal static ActionParameter CreateFrom(ActionParameterStruct actionParameterStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		return new ActionParameter(actionParameterStruct.Name, actionParameterStruct.IsCached, actionParameterStruct.ObjectVersion, actionParameterStruct.Index, actionParameterStruct.ActionId, actionParameterStruct.Id, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new ActionParameterStruct(this);
	}
}
