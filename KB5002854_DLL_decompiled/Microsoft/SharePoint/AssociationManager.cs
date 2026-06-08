using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class AssociationManager
{
	private SPFieldCollection m_fldcollParent;

	private List<AssociationFieldInfo> m_lstfldinfo = new List<AssociationFieldInfo>();

	private Dictionary<IEntity, int> m_dictEntityCount = new Dictionary<IEntity, int>();

	internal int NumSPFieldsRequired => m_lstfldinfo.Count * 2;

	internal List<AssociationFieldInfo> AssociationFieldInfoList => m_lstfldinfo;

	internal AssociationManager(SPFieldCollection fldcoll)
	{
		m_fldcollParent = fldcoll;
	}

	internal void HandleAssociationIfPresent(IField ifld)
	{
		IAssociation assoc = null;
		IEntity entForeign = null;
		bool fFieldRequired = false;
		int iidForeignKey = 0;
		SPExternalList.GetForeignKeyAssociationAndEntityForField(ifld, out assoc, out entForeign, out fFieldRequired, out iidForeignKey);
		if (assoc != null)
		{
			AssociationFieldInfo associationFieldInfo = GetAssociationFieldInfo(assoc, entForeign);
			if (associationFieldInfo == null)
			{
				AssociationFieldInfo associationFieldInfo2 = new AssociationFieldInfo();
				associationFieldInfo2.Association = assoc;
				associationFieldInfo2.ForeignKeyEntity = entForeign;
				associationFieldInfo2.EntityCounter = 0;
				associationFieldInfo2.FieldRequired |= fFieldRequired;
				associationFieldInfo2.ForeignKeyFields = new List<AssociationFieldInfo.ForeignKeyFieldInfo>();
				int value = 0;
				m_dictEntityCount.TryGetValue(entForeign, out value);
				value = (associationFieldInfo2.EntityCounter = value + 1);
				m_dictEntityCount[entForeign] = value;
				m_lstfldinfo.Add(associationFieldInfo2);
				associationFieldInfo = associationFieldInfo2;
			}
			associationFieldInfo.ForeignKeyFields.Add(new AssociationFieldInfo.ForeignKeyFieldInfo(ifld, iidForeignKey));
		}
	}

	internal AssociationFieldInfo GetAssociationFieldInfo(IAssociation assoc, IEntity entAssociated)
	{
		AssociationFieldInfo result = null;
		foreach (AssociationFieldInfo item in m_lstfldinfo)
		{
			if (((IMetadataStruct)item.Association).Name == ((IMetadataStruct)assoc).Name && ((IMetadataStruct)item.ForeignKeyEntity).Name == ((IMetadataStruct)entAssociated).Name && ((IDataClass)item.ForeignKeyEntity).Namespace == ((IDataClass)entAssociated).Namespace)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	internal SPField CreateAssociationSPField(int ifldSPList)
	{
		SPField sPField = null;
		int index = (ifldSPList - m_fldcollParent.m_cfldViableSPFields) / 2;
		AssociationFieldInfo associationFieldInfo = m_lstfldinfo[index];
		bool flag = (ifldSPList - m_fldcollParent.m_cfldViableSPFields) % 2 == 0;
		string fldnmBase = SPExternalList.ComputeSPFieldNameFromBdcFieldName(m_fldcollParent.Web, ((IMetadataStruct)associationFieldInfo.Association).Name + "_" + ((IMetadataStruct)associationFieldInfo.ForeignKeyEntity).Name);
		sPField = ((!flag) ? ((SPField)CreateBusinessDataIDsField(fldnmBase)) : ((SPField)CreateBusinessDataLookupField(fldnmBase, associationFieldInfo.ForeignKeyEntity, associationFieldInfo.Association)));
		sPField.AssociationInfo = associationFieldInfo;
		return sPField;
	}

	private SPBusinessDataField CreateBusinessDataLookupField(string fldnmBase, IEntity entForLookup, IAssociation association)
	{
		SPBusinessDataField sPBusinessDataField = new SPBusinessDataField(m_fldcollParent, "BusinessData", "bdil_" + fldnmBase);
		SPListDataSource dataSource = m_fldcollParent.List.DataSource;
		sPBusinessDataField.SystemInstanceName = GetAssociatedLSIName(entForLookup, dataSource.LobSystemInstanceName);
		sPBusinessDataField.EntityNamespace = ((IDataClass)entForLookup).Namespace;
		sPBusinessDataField.EntityName = ((IMetadataStruct)entForLookup).Name;
		sPBusinessDataField.HasActions = true;
		sPBusinessDataField.Profile = BdcClientUtil.BuildActionRedirectorUrlForAssociatedEntityInstance(dataSource.EntityNamespace, dataSource.EntityName, dataSource.LobSystemInstanceName, dataSource.SpecificFinderName, ((IMetadataStruct)association).Name, ((IDataClass)entForLookup).Namespace, ((IMetadataStruct)entForLookup).Name, sPBusinessDataField.SystemInstanceName, null, null, prepareForItemId: true);
		sPBusinessDataField.BdcFieldName = ChooseBdcFieldNameFromEntity(entForLookup);
		return sPBusinessDataField;
	}

	private SPFieldMultiLineText CreateBusinessDataIDsField(string fldnmBase)
	{
		return new SPFieldMultiLineText(m_fldcollParent, "Note", "bdilid_" + fldnmBase);
	}

	private static string GetAssociatedLSIName(IEntity entForLookup, string lobSystemInstanceName)
	{
		string result = null;
		if (entForLookup != null && !string.IsNullOrEmpty(lobSystemInstanceName))
		{
			INamedLobSystemInstanceDictionary lobSystemInstances = ((IDataClass)entForLookup).GetLobSystem().GetLobSystemInstances();
			if (lobSystemInstances != null)
			{
				if (((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)lobSystemInstances).Count == 1)
				{
					result = ((IMetadataStruct)((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)lobSystemInstances)[0].Value).Name;
				}
				else
				{
					if (((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)lobSystemInstances).Count == 0)
					{
						string text = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_NoLSIForLookupField", ((IMetadataStruct)entForLookup).Name, lobSystemInstanceName);
						ULS.SendTraceTag(1719022194u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, text);
						throw new SPException(text);
					}
					if (!((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances).ContainsKey(lobSystemInstanceName))
					{
						string text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_NoLSIForLookupField", ((IMetadataStruct)entForLookup).Name, lobSystemInstanceName);
						ULS.SendTraceTag(1719022195u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, text2);
						throw new SPException(text2);
					}
					result = lobSystemInstanceName;
				}
			}
		}
		return result;
	}

	private static string ChooseBdcFieldNameFromEntity(IEntity entity)
	{
		string text = null;
		object obj = null;
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)entity).GetProperties()).TryGetValue("Title", ref obj))
		{
			text = obj as string;
		}
		if (string.IsNullOrEmpty(text))
		{
			IFieldCollection fields = entity.GetDefaultSpecificFinderView().Fields;
			foreach (IField item in (IEnumerable<IField>)fields)
			{
				ITypeDescriptor typeDescriptor = item.TypeDescriptor;
				if (typeDescriptor.ContainsIdentifier)
				{
					text = item.Name;
					break;
				}
			}
		}
		return text;
	}
}
