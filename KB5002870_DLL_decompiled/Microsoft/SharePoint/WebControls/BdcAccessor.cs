using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BdcAccessor
{
	public delegate bool Validator(IMetadataObject metadataObject);

	internal class LobSystemInstanceEntityPairComparator : IComparer<Pair<ILobSystemInstance, IEntity>>
	{
		public int Compare(Pair<ILobSystemInstance, IEntity> pair1, Pair<ILobSystemInstance, IEntity> pair2)
		{
			string strA = ((IMetadataObject)pair1.First).GetDefaultDisplayName() + ((IMetadataObject)pair1.Second).GetDefaultDisplayName();
			string strB = ((IMetadataObject)pair2.First).GetDefaultDisplayName() + ((IMetadataObject)pair2.Second).GetDefaultDisplayName();
			return string.Compare(strA, strB, StringComparison.CurrentCulture);
		}
	}

	internal static class BdcAccessorMatchValidators
	{
		public static bool ValidateEntitySecurity(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			bool flag = ((IAccessControlledMetadataObject)val).GetAccessControlList().AccessCheck((BdcRights)16);
			if (!flag)
			{
				ULS.SendTraceTag(1681157686u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateEntitySecurity failed for entity: " + ((IMetadataStruct)val).Name);
			}
			return flag;
		}

		public static bool ValidateFindSpecificExistence(IMetadataObject metadataObject)
		{
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			bool flag = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)2)).Count > 0;
			if (!flag)
			{
				ULS.SendTraceTag(1681157687u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateFindSpecificExistence failed for entity: " + ((IMetadataStruct)val).Name);
			}
			return flag;
		}

		public static bool ValidateFinderExistence(IMetadataObject metadataObject)
		{
			bool flag = false;
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			flag = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)1)).Count > 0;
			if (!flag)
			{
				ULS.SendTraceTag(1714974563u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateFinderExistence failed for entity: " + ((IMetadataStruct)val).Name);
			}
			return flag;
		}

		public static bool ValidateFindSpecificOrFindFilteredExistence(IMetadataObject metadataObject)
		{
			bool flag = false;
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			flag = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)2)).Count > 0 || ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)1)).Count > 0;
			if (!flag)
			{
				ULS.SendTraceTag(1714974564u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateFindSpecificOrFindFilteredExistence failed for entity: " + ((IMetadataStruct)val).Name);
			}
			return flag;
		}

		public static bool ValidateDestinationAssociationExistence(IMetadataObject metadataObject)
		{
			bool flag = false;
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			flag = ((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)val.GetDestinationAssociations()).Count != 0;
			if (!flag)
			{
				ULS.SendTraceTag(1714974565u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateDestinationAssociationExistence failed for entity: " + ((IMetadataStruct)val).Name);
			}
			return flag;
		}

		public static bool ValidateSingleIdentifierExistence(IMetadataObject metadataObject)
		{
			bool flag = false;
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			flag = val.GetIdentifierCount() == 1;
			if (!flag)
			{
				ULS.SendTraceTag(1714974566u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateSingleIdentifierExistence failed for entity: " + ((IMetadataStruct)val).Name);
			}
			return flag;
		}

		public static bool ValidateDefaultFindSpecificWithFinderExistence(IMetadataObject metadataObject)
		{
			bool flag = false;
			IEntity val = (IEntity)(object)((metadataObject is IEntity) ? metadataObject : null);
			if (val == null)
			{
				return true;
			}
			if (((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)2)).Count != 0)
			{
				IView defaultSpecificFinderView = val.GetDefaultSpecificFinderView();
				foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)val).GetMethodInstances((MethodInstanceType)1)).Values)
				{
					IView finderView = val.GetFinderView(((IMetadataStruct)value).Name);
					if (SPExternalList.MethodInViewGroup(val, value, finderView, defaultSpecificFinderView) && SPExternalList.FinderHasSimpleFilters(value))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1714974567u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateDefaultFindSpecificWithFinderExistence failed for entity: " + ((IMetadataStruct)val).Name);
			}
			return flag;
		}
	}

	private IList<Validator> validators = new List<Validator>();

	private uint matchLimit = 100u;

	public uint MatchLimit
	{
		get
		{
			return matchLimit;
		}
		set
		{
			matchLimit = value;
		}
	}

	public BdcAccessor(uint matchLimit)
	{
		if (matchLimit != 0)
		{
			this.matchLimit = matchLimit;
		}
	}

	public void AddMatchValidator(Validator validator)
	{
		if (validator == null)
		{
			throw new ArgumentNullException("validator");
		}
		if (!validators.Contains(validator))
		{
			validators.Add(validator);
		}
	}

	internal IList<Pair<ILobSystemInstance, IEntity>> FindMatching(string lobSystemOrEntityNameFragment, out bool matchLimitExceeded)
	{
		//IL_0100: Expected O, but got Unknown
		bool matchLimitExceeded2 = false;
		List<Pair<ILobSystemInstance, IEntity>> list = new List<Pair<ILobSystemInstance, IEntity>>(Convert.ToInt32(MatchLimit));
		Dictionary<IEntity, bool> validated = new Dictionary<IEntity, bool>();
		for (int i = 0; i < 2; i++)
		{
			try
			{
				foreach (ILobSystem value in ((IReadOnlyDictionary<string, ILobSystem>)(object)BdcClientUtil.MetadataCatalog.GetLobSystems("*")).Values)
				{
					INamedLobSystemInstanceDictionary lobSystemInstances = value.GetLobSystemInstances();
					foreach (ILobSystemInstance value2 in ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)lobSystemInstances).Values)
					{
						string defaultDisplayName = ((IMetadataObject)value2).GetDefaultDisplayName();
						string text = (((IMetadataObject)value2).ContainsLocalizedDisplayName() ? ((IMetadataObject)value2).GetLocalizedDisplayName() : null);
						if (-1 != defaultDisplayName.IndexOf(lobSystemOrEntityNameFragment, StringComparison.CurrentCultureIgnoreCase) || (text != null && -1 != text.IndexOf(lobSystemOrEntityNameFragment, StringComparison.CurrentCultureIgnoreCase)))
						{
							FillMatchingEntitiesForSystemInstance(string.Empty, value2, list, validated, out matchLimitExceeded2);
						}
						else
						{
							FillMatchingEntitiesForSystemInstance(lobSystemOrEntityNameFragment, value2, list, validated, out matchLimitExceeded2);
						}
						if (matchLimitExceeded2)
						{
							break;
						}
					}
					if (matchLimitExceeded2)
					{
						break;
					}
				}
			}
			catch (MetadataObjectNotFoundException ex)
			{
				MetadataObjectNotFoundException ex2 = ex;
				ULS.SendTraceTag(892498030u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "EntityPicker got: " + ((Exception)(object)ex2).Message + ". This may be ok, but only once.");
				continue;
			}
			break;
		}
		list.Sort(new LobSystemInstanceEntityPairComparator());
		matchLimitExceeded = matchLimitExceeded2;
		return list;
	}

	private void FillMatchingEntitiesForSystemInstance(string entityNameFragment, ILobSystemInstance lobSystemInstance, IList<Pair<ILobSystemInstance, IEntity>> matchingEntities, Dictionary<IEntity, bool> validated, out bool matchLimitExceeded)
	{
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		matchLimitExceeded = false;
		foreach (INamedEntityDictionary value2 in ((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)lobSystemInstance.GetEntities()).Values)
		{
			if (((IReadOnlyCollection<KeyValuePair<string, IEntity>>)(object)value2).Count == 0)
			{
				ULS.SendTraceTag(1681157685u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "There are no entities available for LOB System Instance: " + ((IMetadataStruct)lobSystemInstance).Name);
			}
			foreach (IEntity value3 in ((IReadOnlyDictionary<string, IEntity>)(object)value2).Values)
			{
				string defaultDisplayName = ((IMetadataObject)value3).GetDefaultDisplayName();
				string text = (((IMetadataObject)value3).ContainsLocalizedDisplayName() ? ((IMetadataObject)value3).GetLocalizedDisplayName() : null);
				string text2 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text"), new object[2]
				{
					BdcClientUtil.GetLocalizedName((IMetadataObject)(object)value3),
					BdcClientUtil.GetLocalizedName((IMetadataObject)(object)lobSystemInstance)
				});
				if (-1 == defaultDisplayName.IndexOf(entityNameFragment, StringComparison.CurrentCultureIgnoreCase) && (text == null || -1 == text.IndexOf(entityNameFragment, StringComparison.CurrentCultureIgnoreCase)) && -1 == text2.IndexOf(entityNameFragment, StringComparison.CurrentCultureIgnoreCase))
				{
					continue;
				}
				bool value = true;
				if (!validated.TryGetValue(value3, out value))
				{
					value = true;
					try
					{
						foreach (Validator validator in validators)
						{
							value &= validator((IMetadataObject)(object)value3);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1647540075u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Entity validation failed.  Error: " + ex.ToString());
						value = false;
					}
					validated[value3] = value;
				}
				if (value)
				{
					if (matchingEntities.Count >= MatchLimit)
					{
						matchLimitExceeded = true;
						break;
					}
					matchingEntities.Add(new Pair<ILobSystemInstance, IEntity>(lobSystemInstance, value3));
				}
			}
			if (matchLimitExceeded)
			{
				break;
			}
		}
	}
}
