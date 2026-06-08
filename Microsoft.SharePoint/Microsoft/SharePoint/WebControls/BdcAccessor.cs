using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200355A RID: 13658
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class BdcAccessor
	{
		// Token: 0x0601FC95 RID: 130197 RVA: 0x00B0210F File Offset: 0x00B0030F
		public BdcAccessor(uint matchLimit)
		{
			if (matchLimit > 0U)
			{
				this.matchLimit = matchLimit;
			}
		}

		// Token: 0x1700A34F RID: 41807
		// (get) Token: 0x0601FC96 RID: 130198 RVA: 0x00B02135 File Offset: 0x00B00335
		// (set) Token: 0x0601FC97 RID: 130199 RVA: 0x00B0213D File Offset: 0x00B0033D
		public uint MatchLimit
		{
			get
			{
				return this.matchLimit;
			}
			set
			{
				this.matchLimit = value;
			}
		}

		// Token: 0x0601FC98 RID: 130200 RVA: 0x00B02146 File Offset: 0x00B00346
		public void AddMatchValidator(BdcAccessor.Validator validator)
		{
			if (validator == null)
			{
				throw new ArgumentNullException("validator");
			}
			if (!this.validators.Contains(validator))
			{
				this.validators.Add(validator);
			}
		}

		// Token: 0x0601FC99 RID: 130201 RVA: 0x00B02170 File Offset: 0x00B00370
		internal IList<Pair<ILobSystemInstance, IEntity>> FindMatching(string lobSystemOrEntityNameFragment, out bool matchLimitExceeded)
		{
			bool flag = false;
			List<Pair<ILobSystemInstance, IEntity>> list = new List<Pair<ILobSystemInstance, IEntity>>(Convert.ToInt32(this.MatchLimit));
			Dictionary<IEntity, bool> dictionary = new Dictionary<IEntity, bool>();
			for (int i = 0; i < 2; i++)
			{
				try
				{
					foreach (ILobSystem lobSystem in BdcClientUtil.MetadataCatalog.GetLobSystems("*").Values)
					{
						INamedLobSystemInstanceDictionary lobSystemInstances = lobSystem.GetLobSystemInstances();
						foreach (ILobSystemInstance lobSystemInstance in lobSystemInstances.Values)
						{
							string defaultDisplayName = lobSystemInstance.GetDefaultDisplayName();
							string text = (lobSystemInstance.ContainsLocalizedDisplayName() ? lobSystemInstance.GetLocalizedDisplayName() : null);
							if (-1 != defaultDisplayName.IndexOf(lobSystemOrEntityNameFragment, StringComparison.CurrentCultureIgnoreCase) || (text != null && -1 != text.IndexOf(lobSystemOrEntityNameFragment, StringComparison.CurrentCultureIgnoreCase)))
							{
								this.FillMatchingEntitiesForSystemInstance(string.Empty, lobSystemInstance, list, dictionary, out flag);
							}
							else
							{
								this.FillMatchingEntitiesForSystemInstance(lobSystemOrEntityNameFragment, lobSystemInstance, list, dictionary, out flag);
							}
							if (flag)
							{
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
					break;
				}
				catch (MetadataObjectNotFoundException ex)
				{
					ULS.SendTraceTag(892498030U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "EntityPicker got: " + ex.Message + ". This may be ok, but only once.");
				}
			}
			list.Sort(new BdcAccessor.LobSystemInstanceEntityPairComparator());
			matchLimitExceeded = flag;
			return list;
		}

		// Token: 0x0601FC9A RID: 130202 RVA: 0x00B022E8 File Offset: 0x00B004E8
		private void FillMatchingEntitiesForSystemInstance(string entityNameFragment, ILobSystemInstance lobSystemInstance, IList<Pair<ILobSystemInstance, IEntity>> matchingEntities, Dictionary<IEntity, bool> validated, out bool matchLimitExceeded)
		{
			matchLimitExceeded = false;
			foreach (INamedEntityDictionary namedEntityDictionary in lobSystemInstance.GetEntities().Values)
			{
				if (namedEntityDictionary.Count == 0)
				{
					ULS.SendTraceTag(1681157685U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "There are no entities available for LOB System Instance: " + lobSystemInstance.Name);
				}
				foreach (IEntity entity in namedEntityDictionary.Values)
				{
					string defaultDisplayName = entity.GetDefaultDisplayName();
					string text = (entity.ContainsLocalizedDisplayName() ? entity.GetLocalizedDisplayName() : null);
					string text2 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text", new object[0]), new object[]
					{
						BdcClientUtil.GetLocalizedName(entity),
						BdcClientUtil.GetLocalizedName(lobSystemInstance)
					});
					if (-1 != defaultDisplayName.IndexOf(entityNameFragment, StringComparison.CurrentCultureIgnoreCase) || (text != null && -1 != text.IndexOf(entityNameFragment, StringComparison.CurrentCultureIgnoreCase)) || -1 != text2.IndexOf(entityNameFragment, StringComparison.CurrentCultureIgnoreCase))
					{
						bool flag = true;
						if (!validated.TryGetValue(entity, out flag))
						{
							flag = true;
							try
							{
								foreach (BdcAccessor.Validator validator in this.validators)
								{
									flag &= validator(entity);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1647540075U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Entity validation failed.  Error: " + ex.ToString());
								flag = false;
							}
							validated[entity] = flag;
						}
						if (flag)
						{
							if ((long)matchingEntities.Count >= (long)((ulong)this.MatchLimit))
							{
								matchLimitExceeded = true;
								break;
							}
							matchingEntities.Add(new Pair<ILobSystemInstance, IEntity>(lobSystemInstance, entity));
						}
					}
				}
				if (matchLimitExceeded)
				{
					break;
				}
			}
		}

		// Token: 0x04019F64 RID: 106340
		private IList<BdcAccessor.Validator> validators = new List<BdcAccessor.Validator>();

		// Token: 0x04019F65 RID: 106341
		private uint matchLimit = 100U;

		// Token: 0x0200355B RID: 13659
		// (Invoke) Token: 0x0601FC9C RID: 130204
		public delegate bool Validator(IMetadataObject metadataObject);

		// Token: 0x0200355C RID: 13660
		internal class LobSystemInstanceEntityPairComparator : IComparer<Pair<ILobSystemInstance, IEntity>>
		{
			// Token: 0x0601FC9F RID: 130207 RVA: 0x00B02520 File Offset: 0x00B00720
			public int Compare(Pair<ILobSystemInstance, IEntity> pair1, Pair<ILobSystemInstance, IEntity> pair2)
			{
				string text = pair1.First.GetDefaultDisplayName() + pair1.Second.GetDefaultDisplayName();
				string text2 = pair2.First.GetDefaultDisplayName() + pair2.Second.GetDefaultDisplayName();
				return string.Compare(text, text2, StringComparison.CurrentCulture);
			}
		}

		// Token: 0x0200355D RID: 13661
		internal static class BdcAccessorMatchValidators
		{
			// Token: 0x0601FCA1 RID: 130209 RVA: 0x00B0257C File Offset: 0x00B0077C
			public static bool ValidateEntitySecurity(IMetadataObject metadataObject)
			{
				IEntity entity = metadataObject as IEntity;
				if (entity == null)
				{
					return true;
				}
				bool flag = entity.GetAccessControlList().AccessCheck(BdcRights.SelectableInClients);
				if (!flag)
				{
					ULS.SendTraceTag(1681157686U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateEntitySecurity failed for entity: " + entity.Name);
				}
				return flag;
			}

			// Token: 0x0601FCA2 RID: 130210 RVA: 0x00B025CC File Offset: 0x00B007CC
			public static bool ValidateFindSpecificExistence(IMetadataObject metadataObject)
			{
				IEntity entity = metadataObject as IEntity;
				if (entity == null)
				{
					return true;
				}
				bool flag = entity.GetMethodInstances(MethodInstanceType.SpecificFinder).Count > 0;
				if (!flag)
				{
					ULS.SendTraceTag(1681157687U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateFindSpecificExistence failed for entity: " + entity.Name);
				}
				return flag;
			}

			// Token: 0x0601FCA3 RID: 130211 RVA: 0x00B0261C File Offset: 0x00B0081C
			public static bool ValidateFinderExistence(IMetadataObject metadataObject)
			{
				IEntity entity = metadataObject as IEntity;
				if (entity == null)
				{
					return true;
				}
				bool flag = entity.GetMethodInstances(MethodInstanceType.Finder).Count > 0;
				if (!flag)
				{
					ULS.SendTraceTag(1714974563U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateFinderExistence failed for entity: " + entity.Name);
				}
				return flag;
			}

			// Token: 0x0601FCA4 RID: 130212 RVA: 0x00B0266C File Offset: 0x00B0086C
			public static bool ValidateFindSpecificOrFindFilteredExistence(IMetadataObject metadataObject)
			{
				IEntity entity = metadataObject as IEntity;
				if (entity == null)
				{
					return true;
				}
				bool flag = entity.GetMethodInstances(MethodInstanceType.SpecificFinder).Count > 0 || entity.GetMethodInstances(MethodInstanceType.Finder).Count > 0;
				if (!flag)
				{
					ULS.SendTraceTag(1714974564U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateFindSpecificOrFindFilteredExistence failed for entity: " + entity.Name);
				}
				return flag;
			}

			// Token: 0x0601FCA5 RID: 130213 RVA: 0x00B026D0 File Offset: 0x00B008D0
			public static bool ValidateDestinationAssociationExistence(IMetadataObject metadataObject)
			{
				IEntity entity = metadataObject as IEntity;
				if (entity == null)
				{
					return true;
				}
				bool flag = entity.GetDestinationAssociations().Count != 0;
				if (!flag)
				{
					ULS.SendTraceTag(1714974565U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateDestinationAssociationExistence failed for entity: " + entity.Name);
				}
				return flag;
			}

			// Token: 0x0601FCA6 RID: 130214 RVA: 0x00B02724 File Offset: 0x00B00924
			public static bool ValidateSingleIdentifierExistence(IMetadataObject metadataObject)
			{
				IEntity entity = metadataObject as IEntity;
				if (entity == null)
				{
					return true;
				}
				bool flag = entity.GetIdentifierCount() == 1;
				if (!flag)
				{
					ULS.SendTraceTag(1714974566U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateSingleIdentifierExistence failed for entity: " + entity.Name);
				}
				return flag;
			}

			// Token: 0x0601FCA7 RID: 130215 RVA: 0x00B02770 File Offset: 0x00B00970
			public static bool ValidateDefaultFindSpecificWithFinderExistence(IMetadataObject metadataObject)
			{
				bool flag = false;
				IEntity entity = metadataObject as IEntity;
				if (entity == null)
				{
					return true;
				}
				if (entity.GetMethodInstances(MethodInstanceType.SpecificFinder).Count != 0)
				{
					IView defaultSpecificFinderView = entity.GetDefaultSpecificFinderView();
					foreach (IMethodInstance methodInstance in entity.GetMethodInstances(MethodInstanceType.Finder).Values)
					{
						IView finderView = entity.GetFinderView(methodInstance.Name);
						bool flag2 = SPExternalList.MethodInViewGroup(entity, methodInstance, finderView, defaultSpecificFinderView);
						if (flag2 && SPExternalList.FinderHasSimpleFilters(methodInstance))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(1714974567U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ValidateDefaultFindSpecificWithFinderExistence failed for entity: " + entity.Name);
				}
				return flag;
			}
		}
	}
}
