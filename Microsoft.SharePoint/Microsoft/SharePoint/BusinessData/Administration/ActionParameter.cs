using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035A5 RID: 13733
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ActionParameter : AccessControlledMetadataObject
	{
		// Token: 0x0601FF18 RID: 130840 RVA: 0x00B12A1C File Offset: 0x00B10C1C
		internal ActionParameter(string name, bool isCached, int version, byte index, uint actionId, uint id, AdministrationMetadataCatalog metadataCatalog)
			: base(id, name, isCached, version, metadataCatalog)
		{
			this.actionId = actionId;
			base.Name = name;
			this.index = index;
		}

		// Token: 0x1700A409 RID: 41993
		// (get) Token: 0x0601FF19 RID: 130841 RVA: 0x00B12A42 File Offset: 0x00B10C42
		// (set) Token: 0x0601FF1A RID: 130842 RVA: 0x00B12A4C File Offset: 0x00B10C4C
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
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_BadName"), new object[0]), base.Id, this.Name, "Name", typeof(ActionParameter));
				}
				if (value.Length > 4000)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_BadNameLength"), new object[0]), base.Id, this.Name, "Name", typeof(ActionParameter));
				}
				if (!this.Action.Entity.HasSpecificFinder())
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_InvalidForEntity"), new object[] { this.Action.Entity.Name }));
				}
				bool flag = false;
				foreach (Property property in base.Properties)
				{
					if (property.Name.Equals("IdOrdinal", StringComparison.Ordinal))
					{
						flag = true;
					}
				}
				uint num;
				if (!flag && !this.MetadataCatalog.ServiceApplicationProxy.CheckPathInMethodInstances(this.Action.Entity.Id, value, MethodInstanceType.SpecificFinder, this.MetadataCatalog.PartitionId, out num))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_NoField"), new object[]
					{
						this.Action.Name,
						base.Name
					}), "value");
				}
				base.Name = value;
			}
		}

		// Token: 0x1700A40A RID: 41994
		// (get) Token: 0x0601FF1B RID: 130843 RVA: 0x00B12C18 File Offset: 0x00B10E18
		// (set) Token: 0x0601FF1C RID: 130844 RVA: 0x00B12C20 File Offset: 0x00B10E20
		public byte Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x1700A40B RID: 41995
		// (get) Token: 0x0601FF1D RID: 130845 RVA: 0x00B12C29 File Offset: 0x00B10E29
		public Action Action
		{
			get
			{
				return Action.GetById(this.actionId, this.MetadataCatalog);
			}
		}

		// Token: 0x0601FF1E RID: 130846 RVA: 0x00B12C3C File Offset: 0x00B10E3C
		public static ActionParameter GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			ActionParameterStruct actionParameterById = metadataCatalog.ServiceApplicationProxy.GetActionParameterById(id, true, metadataCatalog.PartitionId);
			return ActionParameter.CreateFrom(actionParameterById, metadataCatalog);
		}

		// Token: 0x0601FF1F RID: 130847 RVA: 0x00B12C74 File Offset: 0x00B10E74
		internal static ActionParameter Create(string name, bool isCached, byte index, Action action, bool resolveName, AdministrationMetadataCatalog metadataCatalog)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[] { "ActionParameter" }), "name");
			}
			if (name.Length > 4000)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_BadNameLength"), "name");
			}
			uint num;
			if (resolveName && !metadataCatalog.ServiceApplicationProxy.CheckPathInMethodInstances(action.Entity.Id, name, MethodInstanceType.SpecificFinder, action.MetadataCatalog.PartitionId, out num))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_NoField"), new object[] { action.Name, name }), "name");
			}
			return ActionParameter.CreateParameterCommon(name, isCached, index, action, metadataCatalog);
		}

		// Token: 0x0601FF20 RID: 130848 RVA: 0x00B12D54 File Offset: 0x00B10F54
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
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ActionParameterAdmin_OrdinalInvalid"), new object[]
				{
					action.Entity.Name,
					idOrdinal
				}), "idOrdinal");
			}
			string text = ActionParameter.ConstructParameterName(identifier.Name, idOrdinal);
			ActionParameter actionParameter = ActionParameter.CreateParameterCommon(text, isCached, index, action, metadataCatalog);
			actionParameter.Properties.Add("IdOrdinal", idOrdinal);
			return actionParameter;
		}

		// Token: 0x0601FF21 RID: 130849 RVA: 0x00B12E30 File Offset: 0x00B11030
		private static TypeDescriptor GetIdentifierTypeDescriptor(Entity entity, byte idOrdinal)
		{
			IdentifierStruct[] identifiersForEntity = entity.MetadataCatalog.ServiceApplicationProxy.GetIdentifiersForEntity(entity.Id, entity.MetadataCatalog.PartitionId);
			View defaultSpecificFinderView = entity.GetDefaultSpecificFinderView();
			foreach (TypeDescriptor typeDescriptor in defaultSpecificFinderView.Fields)
			{
				if (typeDescriptor.ContainsIdentifier)
				{
					if (typeDescriptor.IsIdentifierSet)
					{
						if (typeDescriptor.IdentifierReference.EntityReference.Name == entity.Name && typeDescriptor.IdentifierReference.EntityReference.Namespace == entity.Namespace)
						{
							Identifier identifier = typeDescriptor.IdentifierReference.GetIdentifier();
							if (identifier.OrdinalNumber == idOrdinal)
							{
								return typeDescriptor;
							}
						}
					}
					else
					{
						TypeDescriptorStruct[] childTypeDescriptorsWithIdentifiersForTypeDescriptor = entity.MetadataCatalog.ServiceApplicationProxy.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor((TypeDescriptorStruct)typeDescriptor.CreateStruct());
						foreach (TypeDescriptorStruct typeDescriptorStruct in childTypeDescriptorsWithIdentifiersForTypeDescriptor)
						{
							if (typeDescriptorStruct.IdentifierReferenceEntityName == entity.Name && typeDescriptorStruct.IdentifierReferenceEntityNamespace == entity.Namespace)
							{
								IdentifierStruct identifierStruct = null;
								if (typeDescriptorStruct.IdentifierId != 0U)
								{
									identifierStruct = entity.MetadataCatalog.ServiceApplicationProxy.GetIdentifierById(typeDescriptorStruct.IdentifierId, true, entity.MetadataCatalog.PartitionId);
								}
								else
								{
									foreach (IdentifierStruct identifierStruct2 in identifiersForEntity)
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
					}
				}
			}
			return null;
		}

		// Token: 0x0601FF22 RID: 130850 RVA: 0x00B13024 File Offset: 0x00B11224
		internal static string ConstructParameterName(string typeDescriptorName, byte idOrdinal)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[] { typeDescriptorName, idOrdinal });
		}

		// Token: 0x0601FF23 RID: 130851 RVA: 0x00B13058 File Offset: 0x00B11258
		private static ActionParameter CreateParameterCommon(string name, bool isCached, byte index, Action action, AdministrationMetadataCatalog metadataCatalog)
		{
			ActionParameterStruct actionParameterStruct = new ActionParameterStruct(0U, name, isCached, 0, metadataCatalog.PartitionId, index, action.Id);
			ActionParameterStruct actionParameterStruct2 = (ActionParameterStruct)metadataCatalog.ServiceApplicationProxy.Create(actionParameterStruct, action.CreateStruct());
			metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return ActionParameter.CreateFrom(actionParameterStruct2, metadataCatalog);
		}

		// Token: 0x0601FF24 RID: 130852 RVA: 0x00B130AC File Offset: 0x00B112AC
		public override void Read()
		{
			ActionParameterStruct actionParameterById = this.MetadataCatalog.ServiceApplicationProxy.GetActionParameterById(base.Id, true, this.MetadataCatalog.PartitionId);
			this.ReadCommon(actionParameterById);
			this.Index = actionParameterById.Index;
			if (this.actionId != actionParameterById.ActionId)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[] { "Action", "ActionParameter" }));
			}
		}

		// Token: 0x0601FF25 RID: 130853 RVA: 0x00B13134 File Offset: 0x00B11334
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
			MetadataObjectStruct metadataObjectStruct = new ActionParameterStruct();
			action.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, action.CreateStruct(), ref metadataObjectStruct, settingId);
			action.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return ActionParameter.CreateFrom((ActionParameterStruct)metadataObjectStruct, action.MetadataCatalog);
		}

		// Token: 0x0601FF26 RID: 130854 RVA: 0x00B131C4 File Offset: 0x00B113C4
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
			MetadataObjectStruct metadataObjectStruct = new ActionParameterStruct();
			action.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, action.CreateStruct(), ref metadataObjectStruct);
			action.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
			return ActionParameter.CreateFrom((ActionParameterStruct)metadataObjectStruct, action.MetadataCatalog);
		}

		// Token: 0x0601FF27 RID: 130855 RVA: 0x00B1324F File Offset: 0x00B1144F
		internal static ActionParameter CreateFrom(ActionParameterStruct actionParameterStruct, AdministrationMetadataCatalog metadataCatalog)
		{
			return new ActionParameter(actionParameterStruct.Name, actionParameterStruct.IsCached, actionParameterStruct.ObjectVersion, actionParameterStruct.Index, actionParameterStruct.ActionId, actionParameterStruct.Id, metadataCatalog);
		}

		// Token: 0x0601FF28 RID: 130856 RVA: 0x00B1327B File Offset: 0x00B1147B
		internal override MetadataObjectStruct CreateStruct()
		{
			return new ActionParameterStruct(this);
		}

		// Token: 0x0401A394 RID: 107412
		private byte index;

		// Token: 0x0401A395 RID: 107413
		private uint actionId;
	}
}
