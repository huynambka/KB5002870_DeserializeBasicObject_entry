using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryRule : IUpdateChecker
{
	internal class QueryRuleConstants
	{
		public const int MaxDisplayNameLength = 64;

		public const int MaxContactLength = 256;

		public static readonly DateTime MinSupportedDate = new DateTime(1900, 1, 1);

		public static readonly DateTime MaxSupportedDate = new DateTime(8900, 12, 31);
	}

	[DataMember]
	private Guid _Id;

	[DataMember]
	private SearchObjectOwner _Owner;

	[DataMember]
	private string _DisplayName;

	[DataMember]
	private DateTime? _StartDate;

	[DataMember]
	private DateTime? _EndDate;

	[DataMember]
	private DateTime? _ReviewDate;

	[DataMember]
	private string _Contact;

	[DataMember]
	private bool _IsActive;

	[DataMember]
	internal GroupProcessingDirective _ProcessingDirective;

	private bool _IsDeleted;

	[DataMember]
	private bool _IsReadOnlyExplicit;

	[DataMember]
	private bool _IsBestBetOnly;

	[DataMember]
	private bool _IsDeactivatedAtHigherLevel;

	private bool? _IsUIModifiable;

	public string DisplayName
	{
		get
		{
			return _DisplayName;
		}
		set
		{
			OnPreChange(GetType().Name);
			ThrowIfInvalidDisplayName(value);
			_DisplayName = value;
			OnAfterChange();
		}
	}

	[DataMember]
	public DateTime LastModified { get; internal set; }

	[DataMember]
	internal DateTime CreationDate { get; set; }

	public DateTime? StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			OnPreChange(GetType().Name);
			DataVerification.ThrowIfDateNotUTC(value, "StartDate");
			if (value.HasValue)
			{
				DataVerification.ThrowIfOutOfRange(value.Value, "StartDate", QueryRuleConstants.MinSupportedDate, QueryRuleConstants.MaxSupportedDate);
			}
			_StartDate = value;
			OnAfterChange();
		}
	}

	public DateTime? EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			OnPreChange(GetType().Name);
			DataVerification.ThrowIfDateNotUTC(value, "EndDate");
			if (value.HasValue)
			{
				DataVerification.ThrowIfOutOfRange(value.Value, "EndDate", QueryRuleConstants.MinSupportedDate, QueryRuleConstants.MaxSupportedDate);
			}
			_EndDate = value;
			OnAfterChange();
		}
	}

	public DateTime? ReviewDate
	{
		get
		{
			return _ReviewDate;
		}
		set
		{
			OnPreChange(GetType().Name);
			DataVerification.ThrowIfDateNotUTC(value, "ReviewDate");
			if (value.HasValue)
			{
				DataVerification.ThrowIfOutOfRange(value.Value, "ReviewDate", QueryRuleConstants.MinSupportedDate, QueryRuleConstants.MaxSupportedDate);
			}
			_ReviewDate = value;
			OnAfterChange();
		}
	}

	public string Contact
	{
		get
		{
			return _Contact;
		}
		set
		{
			ThrowIfInvalidContact(value);
			OnPreChange(GetType().Name);
			_Contact = value;
			OnAfterChange();
		}
	}

	[DataMember]
	public bool IsSystem { get; internal set; }

	[DataMember]
	public bool IsActive
	{
		get
		{
			return _IsActive;
		}
		set
		{
			ThrowIfDeleted();
			_IsActive = value;
			OnAfterChange();
		}
	}

	public bool IsReadOnly
	{
		get
		{
			bool flag = IsSystem || _IsReadOnlyExplicit;
			if (!flag && Owner != null && !Owner.Equals(Consumer))
			{
				flag = true;
			}
			return flag;
		}
		internal set
		{
			_IsReadOnlyExplicit = value;
		}
	}

	[DataMember]
	public Guid? GroupId { get; internal set; }

	public GroupProcessingDirective ProcessingDirective
	{
		get
		{
			return _ProcessingDirective;
		}
		set
		{
			if (!GroupId.HasValue)
			{
				throw new InvalidOperationException("Cannot add ProcessingDirective to a query rule which is not part of a QueryRuleGroup");
			}
			OnPreChange(GetType().Name);
			_ProcessingDirective = value;
			OnAfterChange();
		}
	}

	public bool IsDeactivatedAtHigherLevel
	{
		get
		{
			return _IsDeactivatedAtHigherLevel;
		}
		internal set
		{
			_IsDeactivatedAtHigherLevel = value;
		}
	}

	[DataMember]
	internal byte OrderInGroup { get; set; }

	internal bool IsBestBetOnly => _IsBestBetOnly;

	[DataMember]
	public QueryConditionCollection QueryConditions { get; private set; }

	[DataMember]
	public ContextConditionCollection ContextConditions { get; private set; }

	internal bool IsEnterpriseOnly
	{
		get
		{
			bool flag = false;
			if (CreateResultBlockActions == null && ChangeQueryAction == null)
			{
				return flag;
			}
			if (!flag && CreateResultBlockActions != null && CreateResultBlockActions.Count > 0)
			{
				CreateResultBlockAction createResultBlockAction = CreateResultBlockActions.FirstOrDefault((CreateResultBlockAction rb) => rb.LicenseRequired == LicenseType.Enterprise);
				flag = createResultBlockAction != null;
			}
			if (!flag && ChangeQueryAction != null)
			{
				flag = ChangeQueryAction.LicenseRequired == LicenseType.Enterprise;
			}
			return flag;
		}
	}

	[DataMember]
	public AssignBestBetsAction AssignBestBetsAction { get; internal set; }

	[DataMember]
	public QueryActionCollection<CreateResultBlockAction> CreateResultBlockActions { get; internal set; }

	[DataMember]
	public ChangeQueryAction ChangeQueryAction { get; internal set; }

	internal IQueryRuleOperations Manager { get; set; }

	[DataMember]
	internal bool IsStoredInSql { get; set; }

	public Guid Id
	{
		get
		{
			return _Id;
		}
		internal set
		{
			if (IsStoredInSql)
			{
				throw new InvalidOperationException("Changing the id of existing query rule is not allowed");
			}
			_Id = value;
		}
	}

	public SearchObjectOwner Owner
	{
		get
		{
			return _Owner;
		}
		set
		{
			OnPreChange(GetType().Name);
			if (IsStoredInSql)
			{
				throw new InvalidOperationException("Cannot change the owner after creation");
			}
			ThrowIfInvalidOwner(value);
			_Owner = value;
			OnAfterChange();
		}
	}

	[DataMember]
	internal SearchObjectOwner Consumer { get; set; }

	[DataMember]
	internal int DefaultLanguageLCID { get; set; }

	internal QueryRuleCollection Parent { get; set; }

	internal QueryRule(IQueryRuleOperations manager, SearchObjectOwner consumer, bool isReadOnly, int defaultLanguageLCID)
	{
		Manager = manager;
		QueryConditions = new QueryConditionCollection(this);
		ContextConditions = new ContextConditionCollection(this);
		CreateResultBlockActions = new QueryActionCollection<CreateResultBlockAction>(this);
		IsReadOnly = isReadOnly;
		Consumer = consumer;
		_IsActive = true;
		DefaultLanguageLCID = defaultLanguageLCID;
		_IsDeactivatedAtHigherLevel = false;
	}

	internal QueryRule(IQueryRuleOperations manager, SearchObjectOwner consumer, QueryRuleRecord record, bool isReadOnly, int defaultLanguageLCID)
	{
		Manager = manager;
		_Id = record.Id;
		_DisplayName = record.DisplayName;
		IsSystem = record.IsSystem;
		_StartDate = record.StartDate;
		_EndDate = record.EndDate;
		_ReviewDate = record.ReviewDate;
		_Contact = record.Contact;
		_Owner = record.Owner;
		LastModified = record.LastModified;
		_IsActive = record.IsActive;
		IsStoredInSql = record.IsStoredInSql;
		Consumer = consumer;
		QueryConditions = new QueryConditionCollection(this);
		ContextConditions = new ContextConditionCollection(this);
		CreateResultBlockActions = new QueryActionCollection<CreateResultBlockAction>(this);
		IsReadOnly = isReadOnly;
		_IsBestBetOnly = record.IsBestBetOnly;
		DefaultLanguageLCID = defaultLanguageLCID;
		CreationDate = record.CreationDate;
		_IsDeactivatedAtHigherLevel = false;
	}

	internal QueryRule(QueryRule source)
	{
		Manager = source.Manager;
		_DisplayName = source.DisplayName + " - Copy";
		IsSystem = false;
		StartDate = source.StartDate;
		EndDate = source.EndDate;
		ReviewDate = source.ReviewDate;
		Contact = source.Contact;
		_Owner = source.Consumer;
		_IsActive = source.IsActive;
		IsStoredInSql = false;
		Consumer = source.Consumer;
		DefaultLanguageLCID = source.DefaultLanguageLCID;
		QueryConditions = source.QueryConditions.Copy(this);
		ContextConditions = source.ContextConditions.Copy(this);
		CreateResultBlockActions = source.CreateResultBlockActions.Copy(this);
		if (source.AssignBestBetsAction != null)
		{
			AssignBestBetsAction = (AssignBestBetsAction)source.AssignBestBetsAction.Copy(this);
		}
		if (source.ChangeQueryAction != null)
		{
			ChangeQueryAction = (ChangeQueryAction)source.ChangeQueryAction.Copy(this);
		}
		_IsBestBetOnly = source._IsBestBetOnly;
		_IsDeactivatedAtHigherLevel = source._IsDeactivatedAtHigherLevel;
	}

	public GenericContextCondition CreateGenericContextCondition(string expression)
	{
		return CreateGenericContextCondition(expression, null);
	}

	public GenericContextCondition CreateGenericContextCondition(string expression, Dictionary<string, Type> inputParameters)
	{
		OnPreChange(GetType().Name);
		GenericContextCondition genericContextCondition = new GenericContextCondition(this, Guid.NewGuid(), expression, inputParameters);
		genericContextCondition.Validate();
		ContextConditions.Add(genericContextCondition);
		OnAfterChange();
		return genericContextCondition;
	}

	public SourceContextCondition CreateSourceContextCondition(Source source)
	{
		if (source == null)
		{
			throw new ArgumentException("Argument cannot be null", "source");
		}
		OnPreChange(GetType().Name);
		SourceContextCondition sourceContextCondition = new SourceContextCondition(this, Guid.NewGuid(), source.Id);
		sourceContextCondition.Validate();
		ContextConditions.Add(sourceContextCondition);
		OnAfterChange();
		return sourceContextCondition;
	}

	public UserSegmentContextCondition CreateUserSegmentContextCondition(UserSegment userSegment)
	{
		if (userSegment == null)
		{
			throw new ArgumentException("Argument cannot be null", "userSegment");
		}
		OnPreChange(GetType().Name);
		UserSegmentContextCondition userSegmentContextCondition = new UserSegmentContextCondition(this, Guid.NewGuid(), userSegment.Id);
		userSegmentContextCondition.Validate();
		ContextConditions.Add(userSegmentContextCondition);
		OnAfterChange();
		return userSegmentContextCondition;
	}

	public CategoryContextCondition CreateCategoryContextCondition(Term term)
	{
		if (term == null)
		{
			throw new ArgumentException("Argument cannot be null", "term");
		}
		OnPreChange(GetType().Name);
		CategoryContextCondition categoryContextCondition = new CategoryContextCondition(this, Guid.NewGuid(), term.Id, term.TermSet.Id, term.TermStore.Id);
		categoryContextCondition.Validate();
		ContextConditions.Add(categoryContextCondition);
		OnAfterChange();
		return categoryContextCondition;
	}

	public CategoryContextCondition CreateCategoryContextCondition(TermSet termSet)
	{
		if (termSet == null)
		{
			throw new ArgumentException("Argument cannot be null", "termSet");
		}
		OnPreChange(GetType().Name);
		CategoryContextCondition categoryContextCondition = new CategoryContextCondition(this, Guid.NewGuid(), Guid.Empty, termSet.Id, termSet.TermStore.Id);
		categoryContextCondition.Validate();
		ContextConditions.Add(categoryContextCondition);
		OnAfterChange();
		return categoryContextCondition;
	}

	public QueryAction CreateQueryAction(QueryActionType actionType)
	{
		OnPreChange(GetType().Name);
		if (actionType == QueryActionType.ChangeQuery && ChangeQueryAction != null)
		{
			throw new ArgumentException("Cannot define more than one ChangeQueryAction for a QueryRule");
		}
		if (actionType == QueryActionType.AssignBestBet && AssignBestBetsAction != null)
		{
			throw new ArgumentException("Cannot define more than one AssignBestBetAction for a QueryRule");
		}
		QueryAction queryAction = QueryAction.CreateQueryAction(actionType, this);
		switch (actionType)
		{
		case QueryActionType.ChangeQuery:
			ChangeQueryAction = (ChangeQueryAction)queryAction;
			break;
		case QueryActionType.AssignBestBet:
			AssignBestBetsAction = (AssignBestBetsAction)queryAction;
			break;
		default:
			CreateResultBlockActions.AddInternal((CreateResultBlockAction)queryAction);
			break;
		}
		OnAfterChange();
		return queryAction;
	}

	public void RemoveQueryAction(QueryAction action)
	{
		OnPreChange(GetType().Name);
		if (action.Type == QueryActionType.ChangeQuery)
		{
			ChangeQueryAction = null;
		}
		else if (action.Type == QueryActionType.AssignBestBet)
		{
			AssignBestBetsAction = null;
		}
		else
		{
			CreateResultBlockActions.Remove(action as CreateResultBlockAction);
		}
		OnAfterChange();
	}

	public void Update()
	{
		Update(skipReadonlyCheckForSystem: false);
	}

	internal void Update(bool skipReadonlyCheckForSystem)
	{
		ThrowIfDeleted();
		ThrowIfInvalidOwner(Owner);
		if (!skipReadonlyCheckForSystem || !IsSystem)
		{
			ThrowIfReadonly(GetType().Name);
		}
		ThrowIfNotEditable();
		ThrowIfInvalidDisplayName(DisplayName);
		if (!IsStoredInSql)
		{
			Id = Guid.NewGuid();
			LastModified = DateTime.UtcNow;
		}
		QueryRule queryRule = this;
		Manager.CommitQueryRule(ref queryRule);
		LastModified = queryRule.LastModified;
		if (!IsStoredInSql)
		{
			Owner.DatabaseId = queryRule.Owner.DatabaseId;
		}
		IsStoredInSql = true;
		if (Parent != null)
		{
			Parent.OnRuleUpdate(this);
		}
	}

	public void UpdateActiveStatus()
	{
		ThrowIfDeleted();
		ThrowIfInvalidOwner(Consumer);
		Manager.UpdateQueryRuleActiveStatus(this);
		if (Parent != null)
		{
			Parent.OnRuleUpdate(this);
		}
	}

	public void MoveToGroup(QueryRuleGroup group, GroupProcessingDirective processingDirective)
	{
		OnPreChange(GetType().Name);
		ThrowIfInvalidMoveToGroupOperation(group);
		MoveToGroupInternal(group, processingDirective, 0, addRuleAtTheEnd: true);
		OnAfterChange();
	}

	public void MoveToGroup(QueryRuleGroup group, GroupProcessingDirective processingDirective, int index)
	{
		OnPreChange(GetType().Name);
		ThrowIfInvalidMoveToGroupOperation(group);
		MoveToGroupInternal(group, processingDirective, index, addRuleAtTheEnd: false);
		OnAfterChange();
	}

	private void MoveToGroupInternal(QueryRuleGroup group, GroupProcessingDirective processingDirective, int index, bool addRuleAtTheEnd)
	{
		_ProcessingDirective = processingDirective;
		group.QueryRules.Add(this);
		GroupId = group.Id;
		if (!addRuleAtTheEnd)
		{
			group.QueryRules.MoveTo(index, this);
		}
		group.Update();
		GroupId = group.Id;
	}

	public void OnPreChange(string objectName)
	{
		ThrowIfDeleted();
		ThrowIfReadonly(objectName);
	}

	internal void MarkAsDeleted()
	{
		_IsDeleted = true;
	}

	public void OnAfterChange()
	{
		_IsUIModifiable = null;
	}

	internal void ReparentChildren()
	{
		if (QueryConditions != null)
		{
			QueryConditions.Parent = this;
		}
		if (ContextConditions != null)
		{
			ContextConditions.Parent = this;
		}
		if (ChangeQueryAction != null)
		{
			ChangeQueryAction.Parent = this;
		}
		if (AssignBestBetsAction != null)
		{
			AssignBestBetsAction.Parent = this;
		}
		if (CreateResultBlockActions != null)
		{
			CreateResultBlockActions.Parent = this;
		}
	}

	internal string GetQueryActionsSummary()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		if (AssignBestBetsAction != null && AssignBestBetsAction.BestBetIds.Count > 0)
		{
			stringBuilder.AppendLine($"{StringResourceManager.GetString(LocStringId.BestBetsActionType)}");
			IEnumerable<BestBet> bestBetsFromIds = AssignBestBetsAction.BestBetIds.GetBestBetsFromIds();
			foreach (BestBet item in bestBetsFromIds)
			{
				stringBuilder.AppendLine(string.Format("\n{0}{1}", item.Title, (num + 1 == AssignBestBetsAction.BestBetIds.Count) ? ";" : ""));
				num++;
			}
		}
		IEnumerable<CreateResultBlockAction> enumerable = CreateResultBlockActions.Where((CreateResultBlockAction action) => action.AlwaysShow);
		if (enumerable != null && enumerable.Count() > 0)
		{
			stringBuilder.AppendLine($"{StringResourceManager.GetString(LocStringId.CreateResultBlockActionTypeAlwaysShown)}");
			num = 0;
			foreach (CreateResultBlockAction item2 in enumerable)
			{
				stringBuilder.AppendLine(string.Format("\n{0}{1}", item2.ResultTitle, (num + 1 == enumerable.Count()) ? ";" : ""));
				num++;
			}
		}
		IEnumerable<CreateResultBlockAction> enumerable2 = CreateResultBlockActions.Where((CreateResultBlockAction action) => !action.AlwaysShow);
		if (enumerable2 != null && enumerable2.Count() > 0)
		{
			stringBuilder.AppendLine($"{StringResourceManager.GetString(LocStringId.CreateResultBlockActionTypeRanked)}");
			num = 0;
			foreach (CreateResultBlockAction item3 in enumerable2)
			{
				stringBuilder.AppendLine(string.Format("\n{0}{1}", item3.ResultTitle, (num + 1 == enumerable2.Count()) ? ";" : ""));
				num++;
			}
		}
		if (ChangeQueryAction != null && ChangeQueryAction.QueryTransform != null)
		{
			stringBuilder.AppendLine($"{StringResourceManager.GetString(LocStringId.ChangeQueryActionType)}");
			stringBuilder.AppendLine(string.Format("{0}", string.IsNullOrEmpty(ChangeQueryAction.QueryTransform.QueryTemplate) ? "" : ChangeQueryAction.QueryTransform.QueryTemplate));
		}
		return stringBuilder.ToString();
	}

	internal bool IsUIModifiable()
	{
		if (_IsUIModifiable.HasValue)
		{
			return _IsUIModifiable.Value;
		}
		bool flag = true;
		if (ChangeQueryAction != null && ChangeQueryAction.QueryTransform != null && ChangeQueryAction.QueryTransform.QueryPropertyExpressions.Count > 0)
		{
			flag = false;
		}
		else if (CreateResultBlockActions != null && CreateResultBlockActions.Count > 0 && CreateResultBlockActions.Any((CreateResultBlockAction action) => action != null && action.QueryTransform != null && action.QueryTransform.QueryPropertyExpressions.Count > 0))
		{
			flag = false;
		}
		if (Consumer.SPSiteSubscriptionId != Guid.Empty && Consumer.SPSiteSubscriptionId != SearchObjectOwner.DefaultTenantId)
		{
			foreach (QueryCondition queryCondition in QueryConditions)
			{
				if (queryCondition.Type == QueryConditionType.RegularExpression)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			foreach (ContextCondition contextCondition in ContextConditions)
			{
				if (contextCondition.Type == ContextConditionType.Generic)
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			foreach (QueryCondition queryCondition2 in QueryConditions)
			{
				if ((queryCondition2.MatchingOptions & MatchingOptions.FullQuery) != 0 && queryCondition2.SubjectTermsOrigin == BoundVariableOrigin.Remainder)
				{
					flag = false;
					break;
				}
			}
		}
		_IsUIModifiable = flag;
		return _IsUIModifiable.Value;
	}

	private void ThrowIfInvalidMoveToGroupOperation(QueryRuleGroup group)
	{
		DataVerification.ThrowIfNull(group, "group");
		if (GroupId.HasValue)
		{
			throw new InvalidOperationException("Cannot move the query rule which is already part of a query rule group");
		}
		if (!group.Owner.Equals(Owner))
		{
			throw new InvalidOperationException("Cannot move query rule to a group which is not at the same level");
		}
	}

	private static void ThrowIfInvalidDisplayName(string displayName)
	{
		DataVerification.ThrowIfInvalidString(displayName, "DisplayName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 64);
	}

	private static void ThrowIfInvalidContact(string contact)
	{
		DataVerification.ThrowIfInvalidString(contact, "Contact", StringRestrictions.MustNotBeTooLong, 256);
	}

	private static void ThrowIfInvalidOwner(SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("Owner");
		}
	}

	internal void ThrowIfReadonly(string objectName)
	{
		DataVerification.ThrowIfReadOnly(IsReadOnly, objectName);
	}

	internal void ThrowIfNotEditable()
	{
		SearchObjectAccessChecker searchObjectAccessChecker = new SearchObjectAccessChecker();
		searchObjectAccessChecker.CheckChildFarmRights(Owner, SearchObjectRight.Manage, throwException: true);
	}

	private void ThrowIfDeleted()
	{
		if (_IsDeleted)
		{
			throw new DeletedConcurrencyException("Object is deleted");
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Query Rule: Name={0} Id={1}. ", _DisplayName, _Id);
		if (QueryConditions.Count > 0)
		{
			stringBuilder.Append("QueryConditions: ");
			bool flag = true;
			foreach (QueryCondition queryCondition in QueryConditions)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				flag = false;
				stringBuilder.AppendFormat("({0})", queryCondition.ToString());
			}
			stringBuilder.Append(". ");
		}
		if (ContextConditions.Count > 0)
		{
			stringBuilder.Append("ContextConditions: ");
			bool flag2 = true;
			foreach (ContextCondition contextCondition in ContextConditions)
			{
				if (!flag2)
				{
					stringBuilder.Append(", ");
				}
				flag2 = false;
				stringBuilder.AppendFormat("({0})", contextCondition.ToString());
			}
			stringBuilder.Append(". ");
		}
		if (CreateResultBlockActions.Count > 0)
		{
			stringBuilder.Append("CreateResultBlockActions: ");
			bool flag3 = true;
			foreach (CreateResultBlockAction createResultBlockAction in CreateResultBlockActions)
			{
				if (!flag3)
				{
					stringBuilder.Append(", ");
				}
				flag3 = false;
				stringBuilder.AppendFormat("({0})", createResultBlockAction.ToString());
			}
			stringBuilder.Append(". ");
		}
		if (AssignBestBetsAction != null)
		{
			stringBuilder.AppendFormat("{0}. ", AssignBestBetsAction.ToString());
		}
		if (ChangeQueryAction != null)
		{
			stringBuilder.AppendFormat("{0}. ", ChangeQueryAction.ToString());
		}
		return stringBuilder.ToString();
	}
}
