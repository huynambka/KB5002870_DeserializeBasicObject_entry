using System;
using System.Collections.Generic;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Offlining;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003609 RID: 13833
	internal class IdentifierProvider
	{
		// Token: 0x060202D7 RID: 131799 RVA: 0x00B263C8 File Offset: 0x00B245C8
		public IdentifierProvider(object[] args, IParameterCollection parameters)
		{
			if (parameters.Count == 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_IdentifierProvider_InternalError1"));
			}
			this.entity = parameters[0].GetMethod().GetDataClass() as IEntity;
			this.args = args;
			this.parameters = parameters;
			this.method = parameters[0].GetMethod();
		}

		// Token: 0x060202D8 RID: 131800 RVA: 0x00B26434 File Offset: 0x00B24634
		public IdentifierProvider(object[] args, IParameter parameter, IEntity entity)
		{
			ParameterCollection parameterCollection = new ParameterCollection(1);
			parameterCollection.Add(parameter);
			this.method = parameter.GetMethod();
			this.entity = entity;
			this.args = args;
			this.parameters = parameterCollection;
		}

		// Token: 0x060202D9 RID: 131801 RVA: 0x00B264A8 File Offset: 0x00B246A8
		public CompositeIdentifier GetPrimaryIdentifier()
		{
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = this.BuildCandidateIdentifierTypeDescriptors((ITypeDescriptor candidate) => !candidate.IsAssociationSet && candidate.IsIdentifierSet && candidate.GetIdentifier().GetEntity().Id == this.entity.Id);
			return new CompositeIdentifier(array, this.entity, this.parameters, this.args, this.method, null);
		}

		// Token: 0x060202DA RID: 131802 RVA: 0x00B26520 File Offset: 0x00B24720
		public CompositeIdentifier GetPrimaryIdentifier(IEntity targetEntity)
		{
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = this.BuildCandidateIdentifierTypeDescriptors((ITypeDescriptor candidate) => !candidate.IsAssociationSet && candidate.IsIdentifierSet && candidate.GetIdentifier().GetEntity().Id == targetEntity.Id);
			return new CompositeIdentifier(array, targetEntity, this.parameters, this.args, this.method, null);
		}

		// Token: 0x060202DB RID: 131803 RVA: 0x00B26598 File Offset: 0x00B24798
		public CompositeIdentifier GetPrimaryIdentifierForMethodInstanceReturnTypeDescriptor(IMethodInstance mi)
		{
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = new Pair<ITypeDescriptor, IList<ITypeDescriptor>>[this.args.Length];
			ITypeDescriptor typeDescriptor = mi.GetReturnTypeDescriptor();
			if (typeDescriptor.IsCollection && !typeDescriptor.IsLeaf())
			{
				typeDescriptor = typeDescriptor.GetChildTypeDescriptors()[0];
			}
			IParameter parameter = typeDescriptor.GetParameter();
			array[(int)parameter.OrdinalNumber] = new Pair<ITypeDescriptor, IList<ITypeDescriptor>>(typeDescriptor, new List<ITypeDescriptor>(3));
			if (typeDescriptor.ContainsIdentifier)
			{
				ITypeDescriptorInternal typeDescriptorInternal = typeDescriptor as ITypeDescriptorInternal;
				ITypeDescriptorCollection typeDescriptorsRecursive = typeDescriptorInternal.GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => candidate.IsIdentifierSet && candidate.GetIdentifier().GetEntity().Id == this.entity.Id);
				foreach (ITypeDescriptor typeDescriptor2 in typeDescriptorsRecursive)
				{
					array[(int)parameter.OrdinalNumber].Second.Add(typeDescriptor2);
				}
			}
			return new CompositeIdentifier(array, this.entity, this.parameters, this.args, this.method, null);
		}

		// Token: 0x060202DC RID: 131804 RVA: 0x00B266FC File Offset: 0x00B248FC
		public IDictionary<IEntity, CompositeIdentifier> GetForeignCompositeIdentifiersForMethodInstanceReturnTypeDescriptor(IMethodInstance mi, IList<IEntityInstance> sourceEntityInstances, IAssociation association)
		{
			IDictionary<IEntity, CompositeIdentifier> cidsByEntity = new Dictionary<IEntity, CompositeIdentifier>();
			foreach (IEntityInstance entityInstance in sourceEntityInstances)
			{
				cidsByEntity[entityInstance.Entity] = null;
			}
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = new Pair<ITypeDescriptor, IList<ITypeDescriptor>>[this.args.Length];
			ITypeDescriptor typeDescriptor = mi.GetReturnTypeDescriptor();
			if (typeDescriptor.IsCollection && !typeDescriptor.IsLeaf())
			{
				typeDescriptor = typeDescriptor.GetChildTypeDescriptors()[0];
			}
			IParameter parameter = typeDescriptor.GetParameter();
			array[(int)parameter.OrdinalNumber] = new Pair<ITypeDescriptor, IList<ITypeDescriptor>>(typeDescriptor, new List<ITypeDescriptor>(3));
			if (typeDescriptor.ContainsIdentifier)
			{
				ITypeDescriptorInternal typeDescriptorInternal = typeDescriptor as ITypeDescriptorInternal;
				AssociationInfo associationInfo = new AssociationInfo(association);
				ITypeDescriptorCollection typeDescriptorsRecursive = typeDescriptorInternal.GetTypeDescriptorsRecursive((ITypeDescriptor candidate) => candidate.IsIdentifierSet && candidate.IsAssociationSet && associationInfo.IsSameAssociation(candidate.GetAssociation()) && cidsByEntity.ContainsKey(candidate.GetIdentifier().GetEntity()));
				foreach (ITypeDescriptor typeDescriptor2 in typeDescriptorsRecursive)
				{
					array[(int)parameter.OrdinalNumber].Second.Add(typeDescriptor2);
				}
			}
			foreach (IEntityInstance entityInstance2 in sourceEntityInstances)
			{
				cidsByEntity[entityInstance2.Entity] = new CompositeIdentifier(array, entityInstance2.Entity, this.parameters, this.args, this.method, association);
			}
			return cidsByEntity;
		}

		// Token: 0x060202DD RID: 131805 RVA: 0x00B26918 File Offset: 0x00B24B18
		public CompositeIdentifier GetForeignIdentifier(IEntity foreignEntity, IAssociation association)
		{
			AssociationInfo associationInfo = new AssociationInfo(association);
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = this.BuildCandidateIdentifierTypeDescriptors((ITypeDescriptor candidate) => candidate.IsIdentifierSet && candidate.IsAssociationSet && associationInfo.IsSameAssociation(candidate.GetAssociation()) && candidate.GetIdentifier().GetEntity().Id == foreignEntity.Id);
			return new CompositeIdentifier(array, foreignEntity, this.parameters, this.args, this.method, association);
		}

		// Token: 0x060202DE RID: 131806 RVA: 0x00B269B8 File Offset: 0x00B24BB8
		public IDictionary<IEntity, CompositeIdentifier> GetForeignCompositeIdentifiers(IList<IEntityInstance> sourceEntityInstances, IAssociation association)
		{
			IDictionary<IEntity, CompositeIdentifier> cidsByEntity = new Dictionary<IEntity, CompositeIdentifier>();
			foreach (IEntityInstance entityInstance in sourceEntityInstances)
			{
				cidsByEntity[entityInstance.Entity] = null;
			}
			AssociationInfo associationInfo = new AssociationInfo(association);
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = this.BuildCandidateIdentifierTypeDescriptors((ITypeDescriptor candidate) => candidate.IsIdentifierSet && candidate.IsAssociationSet && associationInfo.IsSameAssociation(candidate.GetAssociation()) && cidsByEntity.ContainsKey(candidate.GetIdentifier().GetEntity()));
			foreach (IEntityInstance entityInstance2 in sourceEntityInstances)
			{
				cidsByEntity[entityInstance2.Entity] = new CompositeIdentifier(array, entityInstance2.Entity, this.parameters, this.args, this.method, association);
			}
			return cidsByEntity;
		}

		// Token: 0x060202DF RID: 131807 RVA: 0x00B26AF4 File Offset: 0x00B24CF4
		public IDictionary<IEntity, CompositeIdentifier> GetForeignCompositeIdentifiers(IEnumerable<Pair<IEntity, Identity>> sourceEntities, IAssociation association)
		{
			IDictionary<IEntity, CompositeIdentifier> cidsByEntity = new Dictionary<IEntity, CompositeIdentifier>();
			foreach (Pair<IEntity, Identity> pair in sourceEntities)
			{
				cidsByEntity[pair.First] = null;
			}
			AssociationInfo associationInfo = new AssociationInfo(association);
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = this.BuildCandidateIdentifierTypeDescriptors((ITypeDescriptor candidate) => candidate.IsIdentifierSet && candidate.IsAssociationSet && associationInfo.IsSameAssociation(candidate.GetAssociation()) && cidsByEntity.ContainsKey(candidate.GetIdentifier().GetEntity()));
			foreach (Pair<IEntity, Identity> pair2 in sourceEntities)
			{
				cidsByEntity[pair2.First] = new CompositeIdentifier(array, pair2.First, this.parameters, this.args, this.method, association);
			}
			return cidsByEntity;
		}

		// Token: 0x060202E0 RID: 131808 RVA: 0x00B26C1C File Offset: 0x00B24E1C
		public IDictionary<IAssociation, IDictionary<IEntity, CompositeIdentifier>> GetForeignCompositeIdentifiers(AssociationEntityInstancesDictionary entityInstancesByAssociation)
		{
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = this.BuildCandidateIdentifierTypeDescriptors((ITypeDescriptor candidate) => candidate.IsAssociationSet && entityInstancesByAssociation.ContainsKey(candidate.GetAssociation()) && candidate.IsIdentifierSet);
			IDictionary<IAssociation, IDictionary<IEntity, CompositeIdentifier>> dictionary = new Dictionary<IAssociation, IDictionary<IEntity, CompositeIdentifier>>();
			foreach (KeyValuePair<IAssociation, Microsoft.BusinessData.Runtime.EntityInstanceCollection> keyValuePair in entityInstancesByAssociation)
			{
				dictionary[keyValuePair.Key] = new Dictionary<IEntity, CompositeIdentifier>();
				foreach (IEntityInstance entityInstance in keyValuePair.Value)
				{
					dictionary[keyValuePair.Key][entityInstance.Entity] = new CompositeIdentifier(array, entityInstance.Entity, this.parameters, this.args, this.method, keyValuePair.Key);
				}
			}
			return dictionary;
		}

		// Token: 0x060202E1 RID: 131809 RVA: 0x00B26D28 File Offset: 0x00B24F28
		private Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] BuildCandidateIdentifierTypeDescriptors(Microsoft.SharePoint.BusinessData.MetadataModel.Filter candidateFilterDelegate)
		{
			Pair<ITypeDescriptor, IList<ITypeDescriptor>>[] array = new Pair<ITypeDescriptor, IList<ITypeDescriptor>>[this.args.Length];
			foreach (IParameter parameter in this.parameters)
			{
				ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
				array[(int)parameter.OrdinalNumber] = new Pair<ITypeDescriptor, IList<ITypeDescriptor>>(rootTypeDescriptor, new List<ITypeDescriptor>(3));
				if (rootTypeDescriptor.ContainsIdentifier)
				{
					ITypeDescriptorInternal typeDescriptorInternal = rootTypeDescriptor as ITypeDescriptorInternal;
					ITypeDescriptorCollection typeDescriptorsRecursive = typeDescriptorInternal.GetTypeDescriptorsRecursive(candidateFilterDelegate);
					foreach (ITypeDescriptor typeDescriptor in typeDescriptorsRecursive)
					{
						array[(int)parameter.OrdinalNumber].Second.Add(typeDescriptor);
					}
				}
			}
			return array;
		}

		// Token: 0x0401A4C9 RID: 107721
		private object[] args;

		// Token: 0x0401A4CA RID: 107722
		private IMethod method;

		// Token: 0x0401A4CB RID: 107723
		private IParameterCollection parameters;

		// Token: 0x0401A4CC RID: 107724
		private IEntity entity;
	}
}
