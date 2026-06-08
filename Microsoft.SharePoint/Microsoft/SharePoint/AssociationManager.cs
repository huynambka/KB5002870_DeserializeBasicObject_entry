using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020013B2 RID: 5042
	internal class AssociationManager
	{
		// Token: 0x0600C9BA RID: 51642 RVA: 0x0050ACC8 File Offset: 0x00508EC8
		internal AssociationManager(SPFieldCollection fldcoll)
		{
			this.m_fldcollParent = fldcoll;
		}

		// Token: 0x17003D01 RID: 15617
		// (get) Token: 0x0600C9BB RID: 51643 RVA: 0x0050ACED File Offset: 0x00508EED
		internal int NumSPFieldsRequired
		{
			get
			{
				return this.m_lstfldinfo.Count * 2;
			}
		}

		// Token: 0x17003D02 RID: 15618
		// (get) Token: 0x0600C9BC RID: 51644 RVA: 0x0050ACFC File Offset: 0x00508EFC
		internal List<AssociationFieldInfo> AssociationFieldInfoList
		{
			get
			{
				return this.m_lstfldinfo;
			}
		}

		// Token: 0x0600C9BD RID: 51645 RVA: 0x0050AD04 File Offset: 0x00508F04
		internal void HandleAssociationIfPresent(IField ifld)
		{
			IAssociation association = null;
			IEntity entity = null;
			bool flag = false;
			int num = 0;
			SPExternalList.GetForeignKeyAssociationAndEntityForField(ifld, out association, out entity, out flag, out num);
			if (association != null)
			{
				AssociationFieldInfo associationFieldInfo = this.GetAssociationFieldInfo(association, entity);
				if (associationFieldInfo == null)
				{
					AssociationFieldInfo associationFieldInfo2 = new AssociationFieldInfo();
					associationFieldInfo2.Association = association;
					associationFieldInfo2.ForeignKeyEntity = entity;
					associationFieldInfo2.EntityCounter = 0;
					associationFieldInfo2.FieldRequired = flag;
					associationFieldInfo2.ForeignKeyFields = new List<AssociationFieldInfo.ForeignKeyFieldInfo>();
					int num2 = 0;
					this.m_dictEntityCount.TryGetValue(entity, out num2);
					num2++;
					associationFieldInfo2.EntityCounter = num2;
					this.m_dictEntityCount[entity] = num2;
					this.m_lstfldinfo.Add(associationFieldInfo2);
					associationFieldInfo = associationFieldInfo2;
				}
				associationFieldInfo.ForeignKeyFields.Add(new AssociationFieldInfo.ForeignKeyFieldInfo(ifld, num));
			}
		}

		// Token: 0x0600C9BE RID: 51646 RVA: 0x0050ADC8 File Offset: 0x00508FC8
		internal AssociationFieldInfo GetAssociationFieldInfo(IAssociation assoc, IEntity entAssociated)
		{
			AssociationFieldInfo associationFieldInfo = null;
			foreach (AssociationFieldInfo associationFieldInfo2 in this.m_lstfldinfo)
			{
				if (associationFieldInfo2.Association.Name == assoc.Name && associationFieldInfo2.ForeignKeyEntity.Name == entAssociated.Name && associationFieldInfo2.ForeignKeyEntity.Namespace == entAssociated.Namespace)
				{
					associationFieldInfo = associationFieldInfo2;
					break;
				}
			}
			return associationFieldInfo;
		}

		// Token: 0x0600C9BF RID: 51647 RVA: 0x0050AE64 File Offset: 0x00509064
		internal SPField CreateAssociationSPField(int ifldSPList)
		{
			int num = (ifldSPList - this.m_fldcollParent.m_cfldViableSPFields) / 2;
			AssociationFieldInfo associationFieldInfo = this.m_lstfldinfo[num];
			bool flag = (ifldSPList - this.m_fldcollParent.m_cfldViableSPFields) % 2 == 0;
			string text = SPExternalList.ComputeSPFieldNameFromBdcFieldName(this.m_fldcollParent.Web, associationFieldInfo.Association.Name + "_" + associationFieldInfo.ForeignKeyEntity.Name);
			SPField spfield;
			if (flag)
			{
				spfield = this.CreateBusinessDataLookupField(text, associationFieldInfo.ForeignKeyEntity, associationFieldInfo.Association);
			}
			else
			{
				spfield = this.CreateBusinessDataIDsField(text);
			}
			spfield.AssociationInfo = associationFieldInfo;
			return spfield;
		}

		// Token: 0x0600C9C0 RID: 51648 RVA: 0x0050AF00 File Offset: 0x00509100
		private SPBusinessDataField CreateBusinessDataLookupField(string fldnmBase, IEntity entForLookup, IAssociation association)
		{
			SPBusinessDataField spbusinessDataField = new SPBusinessDataField(this.m_fldcollParent, "BusinessData", "bdil_" + fldnmBase);
			SPListDataSource dataSource = this.m_fldcollParent.List.DataSource;
			spbusinessDataField.SystemInstanceName = AssociationManager.GetAssociatedLSIName(entForLookup, dataSource.LobSystemInstanceName);
			spbusinessDataField.EntityNamespace = entForLookup.Namespace;
			spbusinessDataField.EntityName = entForLookup.Name;
			spbusinessDataField.HasActions = true;
			spbusinessDataField.Profile = BdcClientUtil.BuildActionRedirectorUrlForAssociatedEntityInstance(dataSource.EntityNamespace, dataSource.EntityName, dataSource.LobSystemInstanceName, dataSource.SpecificFinderName, association.Name, entForLookup.Namespace, entForLookup.Name, spbusinessDataField.SystemInstanceName, null, null, true);
			spbusinessDataField.BdcFieldName = AssociationManager.ChooseBdcFieldNameFromEntity(entForLookup);
			return spbusinessDataField;
		}

		// Token: 0x0600C9C1 RID: 51649 RVA: 0x0050AFB8 File Offset: 0x005091B8
		private SPFieldMultiLineText CreateBusinessDataIDsField(string fldnmBase)
		{
			return new SPFieldMultiLineText(this.m_fldcollParent, "Note", "bdilid_" + fldnmBase);
		}

		// Token: 0x0600C9C2 RID: 51650 RVA: 0x0050AFE4 File Offset: 0x005091E4
		private static string GetAssociatedLSIName(IEntity entForLookup, string lobSystemInstanceName)
		{
			string text = null;
			if (entForLookup != null && !string.IsNullOrEmpty(lobSystemInstanceName))
			{
				INamedLobSystemInstanceDictionary lobSystemInstances = entForLookup.GetLobSystem().GetLobSystemInstances();
				if (lobSystemInstances != null)
				{
					if (lobSystemInstances.Count == 1)
					{
						text = lobSystemInstances[0].Value.Name;
					}
					else
					{
						if (lobSystemInstances.Count == 0)
						{
							string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_NoLSIForLookupField", new object[] { entForLookup.Name, lobSystemInstanceName });
							ULS.SendTraceTag(1719022194U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
							throw new SPException(@string);
						}
						if (!lobSystemInstances.ContainsKey(lobSystemInstanceName))
						{
							string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_NoLSIForLookupField", new object[] { entForLookup.Name, lobSystemInstanceName });
							ULS.SendTraceTag(1719022195U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, string2);
							throw new SPException(string2);
						}
						text = lobSystemInstanceName;
					}
				}
			}
			return text;
		}

		// Token: 0x0600C9C3 RID: 51651 RVA: 0x0050B0D4 File Offset: 0x005092D4
		private static string ChooseBdcFieldNameFromEntity(IEntity entity)
		{
			string text = null;
			object obj = null;
			bool flag = entity.GetProperties().TryGetValue("Title", out obj);
			if (flag)
			{
				text = obj as string;
			}
			if (string.IsNullOrEmpty(text))
			{
				IFieldCollection fields = entity.GetDefaultSpecificFinderView().Fields;
				foreach (IField field in fields)
				{
					ITypeDescriptor typeDescriptor = field.TypeDescriptor;
					if (typeDescriptor.ContainsIdentifier)
					{
						text = field.Name;
						break;
					}
				}
			}
			return text;
		}

		// Token: 0x0400822D RID: 33325
		private SPFieldCollection m_fldcollParent;

		// Token: 0x0400822E RID: 33326
		private List<AssociationFieldInfo> m_lstfldinfo = new List<AssociationFieldInfo>();

		// Token: 0x0400822F RID: 33327
		private Dictionary<IEntity, int> m_dictEntityCount = new Dictionary<IEntity, int>();
	}
}
