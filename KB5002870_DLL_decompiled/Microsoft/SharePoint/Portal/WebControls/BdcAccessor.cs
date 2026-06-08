using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Administration;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BdcAccessor
{
	public delegate bool Validator(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject metadataObject);

	internal class LobSystemInstanceEntityPairComparator : IComparer<Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity>>
	{
		public int Compare(Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity> pair1, Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity> pair2)
		{
			string strA = pair1.First.GetDefaultDisplayName() + pair1.Second.GetDefaultDisplayName();
			string strB = pair2.First.GetDefaultDisplayName() + pair2.Second.GetDefaultDisplayName();
			return string.Compare(strA, strB, StringComparison.CurrentCulture);
		}
	}

	internal static class BdcAccessorMatchValidators
	{
		public static bool ValidateEntitySecurity(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject metadataObject)
		{
			if (!(metadataObject is Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity entity))
			{
				return true;
			}
			return entity.GetAccessControlList().AccessCheck(BdcRights.SelectableInClients);
		}

		public static bool ValidateFindSpecificExistence(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject metadataObject)
		{
			if (!(metadataObject is Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity entity))
			{
				return true;
			}
			return entity.HasSpecificFinder();
		}

		public static bool ValidateFinderExistence(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject metadataObject)
		{
			if (!(metadataObject is Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity entity))
			{
				return true;
			}
			return entity.HasFinder();
		}

		public static bool ValidateFindSpecificOrFindFilteredExistence(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject metadataObject)
		{
			if (!(metadataObject is Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity entity))
			{
				return true;
			}
			if (!entity.HasSpecificFinder())
			{
				return entity.HasFinder();
			}
			return true;
		}

		public static bool ValidateDestinationAssociationExistence(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject metadataObject)
		{
			if (!(metadataObject is Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity entity))
			{
				return true;
			}
			if (entity.GetDestinationAssociations().Count != 0)
			{
				return true;
			}
			return false;
		}

		public static bool ValidateSingleIdentifierExistence(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject metadataObject)
		{
			if (!(metadataObject is Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity entity))
			{
				return true;
			}
			if (entity.GetIdentifierCount() == 1)
			{
				return true;
			}
			return false;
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

	public BdcAccessor()
	{
	}

	public BdcAccessor(uint matchLimit)
	{
		this.matchLimit = matchLimit;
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

	internal IList<Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity>> FindMatching(string lobSystemOrEntityNameFragment)
	{
		List<Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity>> list = new List<Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity>>(Convert.ToInt32(matchLimit));
		for (int i = 0; i < 2; i = checked(i + 1))
		{
			try
			{
				NamedLobSystemInstanceDictionary lobSystemInstances = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.ApplicationRegistry.GetLobSystemInstances();
				foreach (KeyValuePair<string, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance> item in lobSystemInstances)
				{
					Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance value = item.Value;
					string defaultDisplayName = value.GetDefaultDisplayName();
					string text = (value.ContainsLocalizedDisplayName() ? value.GetLocalizedDisplayName() : null);
					if (defaultDisplayName.StartsWith(lobSystemOrEntityNameFragment, StringComparison.CurrentCultureIgnoreCase) || (text != null && text.StartsWith(lobSystemOrEntityNameFragment, StringComparison.CurrentCultureIgnoreCase)))
					{
						FillMatchingEntitiesForSystemInstance(string.Empty, value, list);
					}
					else
					{
						FillMatchingEntitiesForSystemInstance(lobSystemOrEntityNameFragment, value, list);
					}
					if (list.Count > matchLimit)
					{
						break;
					}
				}
			}
			catch (Microsoft.Office.Server.ApplicationRegistry.Administration.MetadataObjectNotFoundException ex)
			{
				ULS.SendTraceTag(1635149161u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "EntityPicker got: " + ex.Message + ". This may be ok, but only once.");
				continue;
			}
			catch (Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObjectNotFoundException ex2)
			{
				ULS.SendTraceTag(1635149162u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Monitorable, "EntityPicker got: " + ex2.Message + ". This may be ok, but only once.");
				continue;
			}
			break;
		}
		list.Sort(new LobSystemInstanceEntityPairComparator());
		return list;
	}

	private void FillMatchingEntitiesForSystemInstance(string entityNameFragment, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance lobSystemInstance, IList<Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity>> matchingEntities)
	{
		NamedEntityDictionary entities = lobSystemInstance.GetEntities();
		foreach (KeyValuePair<string, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity> item in entities)
		{
			Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity value = item.Value;
			string defaultDisplayName = value.GetDefaultDisplayName();
			string text = (value.ContainsLocalizedDisplayName() ? value.GetLocalizedDisplayName() : null);
			string text2 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6278), new object[2]
			{
				BdcClientUtil.GetLocalizedName(value),
				BdcClientUtil.GetLocalizedName(lobSystemInstance)
			});
			if (defaultDisplayName.StartsWith(entityNameFragment, StringComparison.CurrentCultureIgnoreCase) || (text != null && text.StartsWith(entityNameFragment, StringComparison.CurrentCultureIgnoreCase)) || text2.StartsWith(entityNameFragment, StringComparison.CurrentCultureIgnoreCase))
			{
				bool flag = true;
				foreach (Validator validator in validators)
				{
					flag &= validator(value);
				}
				if (flag)
				{
					matchingEntities.Add(new Pair<Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance, Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity>(lobSystemInstance, value));
				}
			}
			if (matchingEntities.Count > matchLimit)
			{
				break;
			}
		}
	}
}
