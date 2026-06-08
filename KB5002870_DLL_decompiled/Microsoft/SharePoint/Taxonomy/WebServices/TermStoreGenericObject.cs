using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TermStoreGenericObject
{
	private const int TreeNodeTypeGroup = 1;

	private const int TreeNodeTypeTermSet = 3;

	private const int TreeNodeTypeTerm = 4;

	private string name;

	private long childCount;

	private string id;

	private string description;

	private string owner;

	private string languages;

	private string defaultLanguage;

	private string displayLanguage;

	private string stackholders;

	private string sspId;

	private bool isAvailableForTagging;

	private bool isOpenForTermCreation;

	private bool isDeprecated;

	private bool isKeyword;

	private bool isSystemGroup;

	private bool isReadOnly;

	private bool isSiteCollectionGroup;

	private bool isReused;

	private bool isOrphane;

	private bool isSiteCollectionSet;

	private bool isSourceTerm;

	private List<TermLanguageSpecificInfo> labels;

	private string customProperties;

	private long lastModifiedTime;

	private string groupManagers;

	private string contributors;

	private string siteCollectionUrls;

	private bool hasMoreChildBefore;

	private bool hasMoreChildAfter;

	private int doesUserHasWritePermission;

	private bool haveSourceWritePermission;

	private bool useCustomSortOrder;

	private int type;

	private string mailto = string.Empty;

	private bool isRightToLeft;

	public string Nm
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public long Cc
	{
		get
		{
			return childCount;
		}
		set
		{
			childCount = value;
		}
	}

	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public string Ds
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public string Ow
	{
		get
		{
			return owner;
		}
		set
		{
			owner = value;
		}
	}

	public string La
	{
		get
		{
			return languages;
		}
		set
		{
			languages = value;
		}
	}

	public string OLa { get; set; }

	public string OWL { get; set; }

	public string Dl
	{
		get
		{
			return defaultLanguage;
		}
		set
		{
			defaultLanguage = value;
		}
	}

	public string Di
	{
		get
		{
			return displayLanguage;
		}
		set
		{
			displayLanguage = value;
		}
	}

	public string Sh
	{
		get
		{
			return stackholders;
		}
		set
		{
			stackholders = value;
		}
	}

	public string Sp
	{
		get
		{
			return sspId;
		}
		set
		{
			sspId = value;
		}
	}

	public bool It
	{
		get
		{
			return isAvailableForTagging;
		}
		set
		{
			isAvailableForTagging = value;
		}
	}

	public bool Io
	{
		get
		{
			return isOpenForTermCreation;
		}
		set
		{
			isOpenForTermCreation = value;
		}
	}

	public bool Ip
	{
		get
		{
			return isDeprecated;
		}
		set
		{
			isDeprecated = value;
		}
	}

	public bool Ik
	{
		get
		{
			return isKeyword;
		}
		set
		{
			isKeyword = value;
		}
	}

	public bool Ig
	{
		get
		{
			return isSystemGroup;
		}
		set
		{
			isSystemGroup = value;
		}
	}

	public bool Iro
	{
		get
		{
			return isReadOnly;
		}
		set
		{
			isReadOnly = value;
		}
	}

	public bool Iscg
	{
		get
		{
			return isSiteCollectionGroup;
		}
		set
		{
			isSiteCollectionGroup = value;
		}
	}

	public bool Ir
	{
		get
		{
			return isReused;
		}
		set
		{
			isReused = value;
		}
	}

	public bool Irp { get; set; }

	public bool Tb
	{
		get
		{
			return isOrphane;
		}
		set
		{
			isOrphane = value;
		}
	}

	public bool Ic
	{
		get
		{
			return isSiteCollectionSet;
		}
		set
		{
			isSiteCollectionSet = value;
		}
	}

	public bool Is
	{
		get
		{
			return isSourceTerm;
		}
		set
		{
			isSourceTerm = value;
		}
	}

	public List<TermLanguageSpecificInfo> Lb
	{
		get
		{
			if (labels == null)
			{
				labels = new List<TermLanguageSpecificInfo>();
			}
			return labels;
		}
	}

	public string SCP
	{
		get
		{
			return customProperties;
		}
		set
		{
			customProperties = value;
		}
	}

	public long Lm
	{
		get
		{
			return lastModifiedTime;
		}
		set
		{
			lastModifiedTime = value;
		}
	}

	public string Gm
	{
		get
		{
			return groupManagers;
		}
		set
		{
			groupManagers = value;
		}
	}

	public string Cb
	{
		get
		{
			return contributors;
		}
		set
		{
			contributors = value;
		}
	}

	public string Scu
	{
		get
		{
			return siteCollectionUrls;
		}
		set
		{
			siteCollectionUrls = value;
		}
	}

	public bool Hb
	{
		get
		{
			return hasMoreChildBefore;
		}
		set
		{
			hasMoreChildBefore = value;
		}
	}

	public bool Ha
	{
		get
		{
			return hasMoreChildAfter;
		}
		set
		{
			hasMoreChildAfter = value;
		}
	}

	public int Dw
	{
		get
		{
			return doesUserHasWritePermission;
		}
		set
		{
			doesUserHasWritePermission = value;
		}
	}

	public bool Sw
	{
		get
		{
			return haveSourceWritePermission;
		}
		set
		{
			haveSourceWritePermission = value;
		}
	}

	public bool So
	{
		get
		{
			return useCustomSortOrder;
		}
		set
		{
			useCustomSortOrder = value;
		}
	}

	public int Tp
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public string Mt
	{
		get
		{
			return mailto;
		}
		set
		{
			mailto = value;
		}
	}

	public bool Rl
	{
		get
		{
			return isRightToLeft;
		}
		set
		{
			isRightToLeft = value;
		}
	}

	public TermStoreGenericObject()
	{
	}

	public TermStoreGenericObject(Group group)
	{
		if (group == null)
		{
			return;
		}
		Lm = group.LastModifiedDate.Ticks;
		Tp = 1;
		id = group.Id.ToString();
		name = group.Name;
		description = group.Description;
		isSystemGroup = group.IsSystemGroup;
		isReadOnly = group.IsReadOnlySiteCollectionGroup;
		isSiteCollectionGroup = group.IsSiteCollectionGroup;
		childCount = group.TermSetsCount;
		doesUserHasWritePermission = checked((int)group.GetEffectivePermissions());
		if (group.DoesUserHavePermissions(TaxonomyRights.ManageTermStore) || group.DoesUserHavePermissions(TaxonomyRights.GroupManager))
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TaxonomyTermStoreImprovedPeoplePicker))
			{
				groupManagers = TermStoreManager15.CreateEntitiesXml(group.GroupManagers);
			}
			else
			{
				SPAcl<TaxonomyRights> val = group.GroupManagers;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPAce<TaxonomyRights> item in val)
				{
					stringBuilder.Append(TermStoreManager.GetValidPeoplePickerValue(item.PrincipalName, item.DisplayName));
					stringBuilder.Append("; ");
				}
				groupManagers = stringBuilder.ToString();
			}
			if (isSiteCollectionGroup && !isReadOnly)
			{
				Scu = group.SerializeSiteCollectionReadOnlyAccessUrls();
			}
		}
		if (!group.DoesUserHavePermissions(TaxonomyRights.AddTermSetEditPermissions) && !group.DoesUserHavePermissions(TaxonomyRights.Contributor))
		{
			return;
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TaxonomyTermStoreImprovedPeoplePicker))
		{
			Cb = TermStoreManager15.CreateEntitiesXml(group.Contributors);
			return;
		}
		SPAcl<TaxonomyRights> val2 = group.Contributors;
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (SPAce<TaxonomyRights> item2 in val2)
		{
			stringBuilder2.Append(TermStoreManager.GetValidPeoplePickerValue(item2.PrincipalName, item2.DisplayName));
			stringBuilder2.Append("; ");
		}
		Cb = stringBuilder2.ToString();
	}

	public TermStoreGenericObject(TermStore termStore)
	{
		if (termStore != null)
		{
			Tp = 11;
			id = termStore.Id.ToString();
			name = termStore.Name;
			childCount = termStore.TrimmedGroups.Count;
		}
	}

	public TermStoreGenericObject(TermSet termSet)
		: this(termSet, includeLanguages: false)
	{
	}

	public TermStoreGenericObject(TermSet termSet, bool includeLanguages)
	{
		if (termSet == null)
		{
			return;
		}
		Lm = termSet.LastModifiedDate.Ticks;
		Tp = 3;
		id = termSet.Id.ToString();
		name = termSet.Name;
		description = termSet.Description;
		isAvailableForTagging = termSet.IsAvailableForTagging;
		isOpenForTermCreation = termSet.IsOpenForTermCreation;
		childCount = termSet.TermsCount;
		isReadOnly = termSet.Group.IsReadOnlySiteCollectionGroup;
		if (!string.IsNullOrEmpty(termSet.CustomSortOrder))
		{
			useCustomSortOrder = true;
		}
		if (termSet.Type == TermSetType.Keyword)
		{
			isKeyword = true;
		}
		else if (termSet.Type == TermSetType.Orphaned)
		{
			isOrphane = true;
		}
		else if (termSet.Group.IsSiteCollectionGroup)
		{
			isSiteCollectionSet = true;
		}
		if (includeLanguages && termSet.TermStore != null)
		{
			sspId = termSet.TermStore.Id.ToString();
			languages = GetLanguages(termSet.TermStore);
			defaultLanguage = termSet.TermStore.DefaultLanguage.ToString(CultureInfo.CurrentCulture.NumberFormat);
			displayLanguage = termSet.TermStore.WorkingLanguage.ToString(CultureInfo.CurrentCulture.NumberFormat);
		}
		ReadOnlyCollection<string> stakeholders = termSet.Stakeholders;
		StringBuilder stringBuilder = new StringBuilder();
		if (stakeholders != null)
		{
			foreach (string item in stakeholders)
			{
				stringBuilder.Append(item);
				stringBuilder.Append("; ");
			}
		}
		mailto = termSet.Contact;
		stackholders = stringBuilder.ToString();
		owner = termSet.Owner;
		if (termSet.DoesUserHavePermissions(TaxonomyRights.EditTermSet))
		{
			doesUserHasWritePermission = 2;
		}
		SCP = SerializeCustomProperties(termSet.CustomProperties);
	}

	public TermStoreGenericObject(Term term, bool isOrphane)
	{
		if (term == null)
		{
			return;
		}
		Lm = term.LastModifiedDate.Ticks;
		Tp = 4;
		name = term.Name;
		id = term.Id.ToString();
		isAvailableForTagging = term.IsAvailableForTagging;
		isSourceTerm = term.IsSourceTerm;
		isReused = term.IsReused;
		Irp = term.IsPinned;
		isDeprecated = term.IsDeprecated;
		isKeyword = term.IsKeyword;
		isReadOnly = term.ParentGroup.IsReadOnlySiteCollectionGroup;
		if (!string.IsNullOrEmpty(term.CustomSortOrder))
		{
			useCustomSortOrder = true;
		}
		childCount = term.TermsCount;
		this.isOrphane = isOrphane;
		if (term.TermSet != null)
		{
			isOpenForTermCreation = term.TermSet.IsOpenForTermCreation;
		}
		if (term.Labels != null && term.TermStore != null && term.TermStore.Languages != null)
		{
			foreach (int language in term.TermStore.Languages)
			{
				TermLanguageSpecificInfo termLanguageSpecificInfo = new TermLanguageSpecificInfo
				{
					Lc = language.ToString(CultureInfo.InvariantCulture.NumberFormat),
					Ds = term.GetDescription(language)
				};
				StringBuilder stringBuilder = new StringBuilder();
				LabelCollection allLabels = term.GetAllLabels(language);
				stringBuilder.Append(term.GetDefaultLabel(language));
				foreach (Label item in allLabels)
				{
					if (!item.IsDefaultForLanguage)
					{
						stringBuilder.Append('|');
						stringBuilder.Append(item.Value);
					}
				}
				termLanguageSpecificInfo.Ln = stringBuilder.ToString();
				Lb.Add(termLanguageSpecificInfo);
			}
		}
		if (!term.DoesUserHavePermissions(TaxonomyRights.EditTerm))
		{
			return;
		}
		doesUserHasWritePermission = 1;
		if (isReused)
		{
			if (term.SourceTerm != null)
			{
				haveSourceWritePermission = term.SourceTerm.DoesUserHavePermissions(TaxonomyRights.EditTerm);
			}
			else
			{
				haveSourceWritePermission = false;
			}
		}
	}

	internal static string SerializeCustomProperties(Microsoft.SharePoint.Taxonomy.Generic.ReadOnlyDictionary<string, string> customProperties)
	{
		return Serializer.Shared.SerializeToJson((object)customProperties);
	}

	private static string GetLanguages(TermStore termStore)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		Collection<int> termStoreLcids = termStore.Languages;
		StringBuilder langSb = new StringBuilder();
		Guid siteID = SPContext.Current.Site.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected O, but got Unknown
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				if (val != null)
				{
					SPWeb rootWeb = val.RootWeb;
					try
					{
						SPLanguageCollection installedLanguages = rootWeb.RegionalSettings.InstalledLanguages;
						SPLocaleCollection locales = rootWeb.RegionalSettings.Locales;
						foreach (int item in termStoreLcids)
						{
							langSb.Append(item);
							langSb.Append(';');
							bool flag = false;
							foreach (SPLanguage item2 in (SPBaseCollection)installedLanguages)
							{
								SPLanguage val2 = item2;
								if (val2.LCID == item)
								{
									langSb.Append(val2.DisplayName);
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								foreach (SPLocale item3 in (SPBaseCollection)locales)
								{
									SPLocale val3 = item3;
									if (val3.LCID == item)
									{
										langSb.Append(val3.DisplayName);
										flag = true;
										break;
									}
								}
							}
							if (!flag)
							{
								CultureInfo cultureInfo = new CultureInfo(item);
								langSb.Append(cultureInfo.DisplayName);
							}
							langSb.Append('|');
						}
						return;
					}
					finally
					{
						((IDisposable)rootWeb)?.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return langSb.ToString();
	}
}
