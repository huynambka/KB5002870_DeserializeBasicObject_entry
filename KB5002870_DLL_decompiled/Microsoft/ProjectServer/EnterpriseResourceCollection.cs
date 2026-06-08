using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "4906f478-38f2-405a-aeb9-3533866f500d", CollectionChildItemType = typeof(EnterpriseResource), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources")]
public class EnterpriseResourceCollection : PJClientCallable, IQueryable<EnterpriseResource>, IEnumerable<EnterpriseResource>, IQueryable, IEnumerable
{
	internal const string UrlSegment = "EnterpriseResources";

	internal const string UrlPath = "ProjectServer/EnterpriseResources";

	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources";

	private bool? _isSingleRowModeFlightEnabled = null;

	private Lazy<ResourceDataSet> _resourcesData;

	private Lazy<Dictionary<Guid, Lazy<EnterpriseResource>>> _resourcesById;

	private bool _usingTestDataSet;

	private Lazy<Dictionary<string, Lazy<EnterpriseResource>>> _resourcesByAccount;

	private Dictionary<Guid, string> _pendingUserLinks = new Dictionary<Guid, string>();

	private EnterpriseResourceQueryProvider _provider;

	private Query<EnterpriseResource> _resourcesQuery;

	private ResourceDataSet _incrementalResourcesData;

	private Dictionary<Guid, EnterpriseResource> _incrementalResourcesById;

	private Dictionary<string, EnterpriseResource> _incrementalResourcesByAccount;

	internal static EnterpriseResourceCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new EnterpriseResourceCollection()).Value;

	internal bool IsSingleRowModeFlightEnabled
	{
		get
		{
			if (!_isSingleRowModeFlightEnabled.HasValue)
			{
				return false;
			}
			return _isSingleRowModeFlightEnabled.Value;
		}
		set
		{
			_isSingleRowModeFlightEnabled = value;
		}
	}

	internal ResourceDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _resourcesData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_resourcesData = new Lazy<ResourceDataSet>(() => value);
			_incrementalResourcesData = value;
			IsSingleRowModeFlightEnabled = false;
		}
	}

	internal Dictionary<Guid, string> PendingUserLinks => _pendingUserLinks;

	public Expression Expression => _resourcesQuery.AsQueryable().Expression;

	public Type ElementType => typeof(EnterpriseResource);

	public IQueryProvider Provider => _provider;

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "Self")]
	public EnterpriseResource Self => EnterpriseResource.Self;

	private EnterpriseResourceCollection()
	{
		_provider = new EnterpriseResourceQueryProvider();
		_resourcesQuery = new Query<EnterpriseResource>(_provider);
		InitDataMembers();
	}

	private void InitDataMembers()
	{
		_resourcesData = new Lazy<ResourceDataSet>(() => _provider.GetDataSetForExpression(_resourcesQuery.Expression));
		_resourcesById = new Lazy<Dictionary<Guid, Lazy<EnterpriseResource>>>(delegate
		{
			CheckEnterpriseResourceAppPermission(write: false);
			return (from r in _resourcesData.Value.Resources.OfType<ResourceDataSet.ResourcesRow>()
				where r.RES_TYPE != 0
				select r).ToDictionary((ResourceDataSet.ResourcesRow r) => r.RES_UID, (ResourceDataSet.ResourcesRow r) => new Lazy<EnterpriseResource>(() => CreateResource(r)));
		});
		_resourcesByAccount = new Lazy<Dictionary<string, Lazy<EnterpriseResource>>>(delegate
		{
			CheckEnterpriseResourceAppPermission(write: false);
			return (from r in _resourcesData.Value.Resources.OfType<ResourceDataSet.ResourcesRow>()
				where EnterpriseResource.HasAccount(r)
				select r).ToDictionary((ResourceDataSet.ResourcesRow r) => r.WRES_ACCOUNT.ToLowerInvariant(), (ResourceDataSet.ResourcesRow r) => new Lazy<EnterpriseResource>(() => CreateResource(r)), ignoreMultipleEntries: true);
		});
	}

	internal static void CheckEnterpriseResourceAppPermission(bool write)
	{
		AppPermissions.Right right = AppPermissions.Right.Write;
		if (!write)
		{
			right |= AppPermissions.Right.Read;
		}
		if (!AppPermission.Check(AppPermissions.Scope.EnterpriseResources, right) && (write || !AppPermission.Check(AppPermissions.Scope.Statusing, AppPermissions.Right.SubmitStatus)))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	private EnterpriseResource CreateResource(ResourceDataSet.ResourcesRow row)
	{
		EnterpriseResource enterpriseResource = new EnterpriseResource();
		enterpriseResource.ClientId = row.RES_UID;
		enterpriseResource.ResourcesData = (ShouldPeformSingleRowMode() ? _incrementalResourcesData : _resourcesData.Value);
		enterpriseResource.ResourceRow = row;
		return enterpriseResource;
	}

	internal EnterpriseResource GetCurrent()
	{
		return GetByUser(base.Context.Web.CurrentUser);
	}

	internal bool IsCurrent(EnterpriseResource resource)
	{
		if (!_usingTestDataSet)
		{
			if (resource != null)
			{
				return resource.Id == base.Context.ContextInfo.UserGuid;
			}
			return false;
		}
		return false;
	}

	internal void StopDelegation()
	{
		using (new BypassDelegateCheckScope(this))
		{
			CallPSITag(2132122u, delegate(PSI psi)
			{
				psi.CSOMWebService.UserDelegationDeactivateDelegation(base.Context.ContextInfo.UserGuid);
			});
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public EnterpriseResource GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public EnterpriseResource GetByGuid(Guid uid)
	{
		if (ShouldPeformSingleRowMode())
		{
			return GetByGuid_SingleRow(uid);
		}
		if (_resourcesById.Value.TryGetValue(uid, out var value))
		{
			return value.Value;
		}
		return null;
	}

	internal bool TryGetByUser(SPUser user, out EnterpriseResource resource)
	{
		resource = null;
		Lazy<EnterpriseResource> value = null;
		if (user != null && !string.IsNullOrWhiteSpace(((SPPrincipal)user).LoginName) && _resourcesByAccount.Value.TryGetValue(((SPPrincipal)user).LoginName.ToLowerInvariant(), out value))
		{
			resource = value.Value;
			return true;
		}
		return false;
	}

	internal EnterpriseResource GetByLoginName(SPUser user, Guid projectId)
	{
		CheckEnterpriseResourceAppPermission(write: false);
		EnterpriseResource enterpriseResource = null;
		ResourceDataSet result = null;
		bool dataSetByLoginName = _provider.GetDataSetByLoginName(((SPPrincipal)user).LoginName.ToLowerInvariant(), projectId, out result);
		if (dataSetByLoginName && result != null && result.Resources.Count > 0)
		{
			EnterpriseResource enterpriseResource2 = new EnterpriseResource();
			enterpriseResource2.ClientId = result.Resources[0].RES_UID;
			enterpriseResource2.ResourceRow = result.Resources[0];
			return enterpriseResource2;
		}
		if (!dataSetByLoginName)
		{
			return Instance.GetByUser(user);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public EnterpriseResource GetByUser(SPUser user)
	{
		bool flag = false;
		if (!((!ShouldPeformSingleRowMode()) ? TryGetByUser(user, out var resource) : TryGetByUser_SingleRow(user, out resource)))
		{
			if (((SPPrincipal)user).LoginName.Equals(base.Context.UserName, StringComparison.OrdinalIgnoreCase))
			{
				ResourceDataSet.ResourcesRow resourcesRow = new ResourceDataSet().Resources.NewResourcesRow();
				resourcesRow.RES_UID = base.Context.UserGuid;
				resourcesRow.RES_NAME = base.Context.UserName;
				resourcesRow.RES_TYPE = 1;
				resourcesRow.WRES_ACCOUNT = ((SPPrincipal)base.Context.Web.CurrentUser).LoginName;
				return CreateResource(resourcesRow);
			}
			throw new PJClientCallableException(PSErrorID.CSOMUnknownUser);
		}
		return resource;
	}

	public IEnumerator<EnterpriseResource> GetEnumerator()
	{
		return _resourcesById.Value.Values.Select((Lazy<EnterpriseResource> r) => r.Value).OrderBy((EnterpriseResource r) => r.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "An enterprise resource with the specified Id already exists.", ErrorType = typeof(PJClientCallableException), ErrorCode = 2001)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise resources.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The specified EnterpriseResourceType is unknown.", ErrorType = typeof(PJClientCallableException), ErrorCode = 2040)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public EnterpriseResource Add(EnterpriseResourceCreationInformation parameters)
	{
		CheckEnterpriseResourceAppPermission(write: true);
		EnterpriseResource result = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		ResourceDataSet.ResourcesRow resourcesRow = null;
		if (ShouldPeformSingleRowMode())
		{
			if (GetByGuid(parameters.Id) != null)
			{
				throw new PJClientCallableException(PSErrorID.ResourceAlreadyExists);
			}
			resourcesRow = _incrementalResourcesData.Resources.NewResourcesRow();
		}
		else
		{
			resourcesRow = (flag ? null : _resourcesData.Value.Resources.FindByRES_UID(parameters.Id));
			if (resourcesRow != null)
			{
				throw new PJClientCallableException(PSErrorID.ResourceAlreadyExists);
			}
			resourcesRow = _resourcesData.Value.Resources.NewResourcesRow();
		}
		resourcesRow.RES_UID = parameters.Id;
		resourcesRow.RES_NAME = parameters.Name;
		switch (parameters.ResourceType)
		{
		case EnterpriseResourceType.NotSpecified:
		case EnterpriseResourceType.Work:
			resourcesRow.RES_TYPE = ((!parameters.IsGeneric) ? (parameters.IsBudget ? 50 : 2) : (parameters.IsBudget ? 53 : 20));
			break;
		case EnterpriseResourceType.Material:
			resourcesRow.RES_TYPE = ((!parameters.IsGeneric) ? (parameters.IsBudget ? 52 : 21) : (parameters.IsBudget ? 55 : 22));
			break;
		case EnterpriseResourceType.Cost:
			resourcesRow.RES_TYPE = ((!parameters.IsGeneric) ? (parameters.IsBudget ? 51 : 25) : (parameters.IsBudget ? 54 : 26));
			break;
		default:
			throw new PJClientCallableException(PSErrorID.ResourceTypeInvalid);
		}
		if (parameters.IsInactive)
		{
			resourcesRow.RES_TYPE += 100;
		}
		if (ShouldPeformSingleRowMode())
		{
			_incrementalResourcesData.Resources.AddResourcesRow(resourcesRow);
		}
		else
		{
			_resourcesData.Value.Resources.AddResourcesRow(resourcesRow);
		}
		result = CreateResource(resourcesRow);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(result);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		if (ShouldPeformSingleRowMode())
		{
			if (_incrementalResourcesById != null)
			{
				_incrementalResourcesById.Add(parameters.Id, result);
			}
		}
		else if (_resourcesById.IsValueCreated)
		{
			_resourcesById.Value.Add(parameters.Id, new Lazy<EnterpriseResource>(() => result));
		}
		return result;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "Attempted to delete current enterprise resource.", ErrorType = typeof(PJClientCallableException), ErrorCode = 2047)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise resources.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(EnterpriseResource resource)
	{
		CheckEnterpriseResourceAppPermission(write: true);
		if (IsCurrent(resource))
		{
			throw new PJClientCallableException(PSErrorID.ResourceCannotDeleteCallingUserAccount);
		}
		if (ShouldPeformSingleRowMode())
		{
			ResourceDataSet.ResourcesRow resourcesRow = null;
			EnterpriseResource byGuid_SingleRow = GetByGuid_SingleRow(resource.Id);
			if (byGuid_SingleRow != null)
			{
				resourcesRow = _incrementalResourcesData.Resources.FindByRES_UID(resource.Id);
			}
			if (resourcesRow != null)
			{
				foreach (DataRelation childRelation in _incrementalResourcesData.Resources.ChildRelations)
				{
					DataRow[] childRows = resourcesRow.GetChildRows(childRelation);
					foreach (DataRow dataRow in childRows)
					{
						dataRow.Delete();
					}
				}
				resourcesRow.Delete();
				if (_incrementalResourcesById != null)
				{
					_incrementalResourcesById.Remove(resource.Id);
				}
			}
			return null != resourcesRow;
		}
		ResourceDataSet.ResourcesRow resourcesRow2 = _resourcesData.Value.Resources.FindByRES_UID(resource.Id);
		if (resourcesRow2 != null)
		{
			foreach (DataRelation childRelation2 in _resourcesData.Value.Resources.ChildRelations)
			{
				DataRow[] childRows2 = resourcesRow2.GetChildRows(childRelation2);
				foreach (DataRow dataRow2 in childRows2)
				{
					dataRow2.Delete();
				}
			}
			resourcesRow2.Delete();
			if (_resourcesById.IsValueCreated)
			{
				_resourcesById.Value.Remove(resource.Id);
			}
		}
		return null != resourcesRow2;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise resources.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckEnterpriseResourceAppPermission(write: true);
		Lazy<ResourceDataSet> sourceDataSet = null;
		if (ShouldPeformSingleRowMode())
		{
			if (_incrementalResourcesData == null)
			{
				return;
			}
			sourceDataSet = new Lazy<ResourceDataSet>(() => _incrementalResourcesData);
			_ = sourceDataSet.Value;
		}
		else
		{
			sourceDataSet = _resourcesData;
		}
		if (sourceDataSet.IsValueCreated && sourceDataSet.Value.HasChanges())
		{
			Guid[] resUidsToCheckOut = GetUidsOfModifiedAndDeletedResources(sourceDataSet.Value);
			if (_usingTestDataSet)
			{
				sourceDataSet.Value.AcceptChanges();
				return;
			}
			bool checkedOut = false;
			CallPSITag(1943698u, delegate(PSI psi)
			{
				if (resUidsToCheckOut.Any())
				{
					psi.CSOMWebService.CheckOutResources(resUidsToCheckOut);
					checkedOut = true;
				}
				psi.CSOMWebService.UpdateResources(sourceDataSet.Value, validateOnly: false, autoCheckIn: true, validateRequiredCFs: false);
				checkedOut = false;
			}, delegate(PSI psi, PSClientError err)
			{
				if (checkedOut)
				{
					psi.CSOMWebService.CheckInResources(resUidsToCheckOut, force: false);
				}
			});
			ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProjectCsomUpdateResourceInfo: Cached resource count: {0} Updated resource count {1}", sourceDataSet.Value.Resources.Count, resUidsToCheckOut.Length);
			sourceDataSet.Value.AcceptChanges();
		}
		if (_pendingUserLinks.Any())
		{
			try
			{
				CallPSITag(2488013u, delegate(PSI psi)
				{
					foreach (KeyValuePair<Guid, string> pendingUserLink in _pendingUserLinks)
					{
						psi.CSOMWebService.SecurityLinkResourceWithUser(pendingUserLink.Key, pendingUserLink.Value);
					}
				});
			}
			finally
			{
				_pendingUserLinks.Clear();
			}
		}
		UsersCollection.Instance.Invalidate();
	}

	internal static Guid[] GetUidsOfModifiedAndDeletedResources(ResourceDataSet rds)
	{
		if (!(rds.GetChanges() is ResourceDataSet resourceDataSet))
		{
			return new Guid[0];
		}
		Dictionary<bool, HashSet<Guid>> dictionary = (from row in resourceDataSet.Resources.OfType<ResourceDataSet.ResourcesRow>()
			group row by row.RowState != DataRowState.Added).ToDictionary((IGrouping<bool, ResourceDataSet.ResourcesRow> grp) => grp.Key, (IGrouping<bool, ResourceDataSet.ResourcesRow> grp) => grp.ToSet((ResourceDataSet.ResourcesRow row) => row.Field<Guid>("RES_UID", (row.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current)));
		if (!dictionary.TryGetValue(key: false, out var addedRowsByResUid))
		{
			addedRowsByResUid = new HashSet<Guid>();
		}
		if (!dictionary.TryGetValue(key: true, out var value))
		{
			value = new HashSet<Guid>();
		}
		IEnumerable<Guid> second = resourceDataSet.Resources.ChildRelations.OfType<DataRelation>().SelectMany((DataRelation relation) => from row in relation.ChildTable.Rows.OfType<DataRow>()
			where row.RowState == DataRowState.Deleted
			select row.Field<Guid>("RES_UID", DataRowVersion.Original) into resUid
			where !addedRowsByResUid.Contains(resUid)
			select resUid);
		return value.Concat(second).Distinct().ToArray();
	}

	private bool ShouldPeformSingleRowMode()
	{
		if (_usingTestDataSet)
		{
			return _isSingleRowModeFlightEnabled.Value;
		}
		if (_resourcesData.IsValueCreated)
		{
			return false;
		}
		if (!_isSingleRowModeFlightEnabled.HasValue)
		{
			_isSingleRowModeFlightEnabled = true;
		}
		return _isSingleRowModeFlightEnabled.Value;
	}

	private EnterpriseResource GetByGuid_SingleRow(Guid uid)
	{
		if (_incrementalResourcesById != null && _incrementalResourcesById.TryGetValue(uid, out var value))
		{
			return value;
		}
		if (!_usingTestDataSet)
		{
			IQueryable<EnterpriseResource> queryable = _resourcesQuery.Where((EnterpriseResource r) => r.Id == uid);
			ResourceDataSet dataSetForExpression = _provider.GetDataSetForExpression(queryable.Expression);
			AddResourcesToCache(dataSetForExpression);
			if (_incrementalResourcesById != null && _incrementalResourcesById.TryGetValue(uid, out value))
			{
				return value;
			}
			return null;
		}
		return null;
	}

	private bool TryGetByUser_SingleRow(SPUser user, out EnterpriseResource resource)
	{
		resource = null;
		if (_incrementalResourcesByAccount != null && _incrementalResourcesByAccount.TryGetValue(((SPPrincipal)user).LoginName.ToLowerInvariant(), out resource))
		{
			return true;
		}
		ResourceDataSet result;
		bool dataSetByLoginName = _provider.GetDataSetByLoginName(((SPPrincipal)user).LoginName, Guid.Empty, out result);
		if (dataSetByLoginName && result != null && result.Resources.Count > 0)
		{
			resource = GetByGuid(result.Resources[0].RES_UID);
			if (resource != null)
			{
				return true;
			}
		}
		else if (!dataSetByLoginName && TryGetByUser(user, out resource))
		{
			return true;
		}
		return false;
	}

	private void AddResourcesToCache(ResourceDataSet dataSet)
	{
		CheckEnterpriseResourceAppPermission(write: false);
		if (dataSet == null)
		{
			return;
		}
		if (_incrementalResourcesData == null)
		{
			_incrementalResourcesData = dataSet;
		}
		else
		{
			_incrementalResourcesData.Merge(dataSet);
		}
		if (dataSet.Resources.Count == 0)
		{
			if (_incrementalResourcesById == null)
			{
				_incrementalResourcesById = new Dictionary<Guid, EnterpriseResource>();
				_incrementalResourcesByAccount = new Dictionary<string, EnterpriseResource>();
			}
			return;
		}
		Guid newResourceId = dataSet.Resources[0].RES_UID;
		Dictionary<Guid, EnterpriseResource> dictionary = (from r in _incrementalResourcesData.Resources.OfType<ResourceDataSet.ResourcesRow>()
			where r.RES_TYPE != 0 && r.RES_UID == newResourceId
			select r).ToDictionary((ResourceDataSet.ResourcesRow r) => r.RES_UID, (ResourceDataSet.ResourcesRow r) => CreateResource(r));
		Dictionary<string, EnterpriseResource> dictionary2 = (from r in _incrementalResourcesData.Resources.OfType<ResourceDataSet.ResourcesRow>()
			where EnterpriseResource.HasAccount(r) && r.RES_UID == newResourceId
			select r).ToDictionary((ResourceDataSet.ResourcesRow r) => r.WRES_ACCOUNT.ToLowerInvariant(), (ResourceDataSet.ResourcesRow r) => CreateResource(r), ignoreMultipleEntries: true);
		if (_incrementalResourcesById == null)
		{
			_incrementalResourcesById = dictionary;
			_incrementalResourcesByAccount = dictionary2;
		}
		else
		{
			AppendDictionaryIgnoreDuplicate(_incrementalResourcesById, dictionary);
			AppendDictionaryIgnoreDuplicate(_incrementalResourcesByAccount, dictionary2);
		}
	}

	private void AppendDictionaryIgnoreDuplicate<TKey, TValue>(Dictionary<TKey, TValue> original, Dictionary<TKey, TValue> newmap)
	{
		if (original == null)
		{
			original = newmap;
		}
		foreach (KeyValuePair<TKey, TValue> item in newmap)
		{
			if (!original.ContainsKey(item.Key))
			{
				original.Add(item.Key, item.Value);
			}
		}
	}
}
