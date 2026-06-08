using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreateResultBlockAction : QueryAction
{
	internal const int MaxResultTitleLength = 256;

	private const int MaxResultTitleUrlLength = 2048;

	private const int MaxTemplateIdLength = 2048;

	[DataMember]
	internal QueryTransform _QueryTransform;

	[DataMember]
	internal MultiLingualString<CreateResultBlockAction> _ResultTitle;

	[DataMember]
	internal string _ResultTitleUrl;

	[DataMember]
	internal string _GroupTemplateId;

	[DataMember]
	internal string _ItemTemplateId;

	[DataMember]
	internal bool _AlwaysShow;

	internal override QueryActionType Type => QueryActionType.CreateResultBlock;

	public QueryTransform QueryTransform
	{
		get
		{
			return _QueryTransform;
		}
		internal set
		{
			_QueryTransform = value;
			_QueryTransform.Parent = this;
		}
	}

	public MultiLingualString<CreateResultBlockAction> ResultTitle => _ResultTitle;

	public string ResultTitleUrl
	{
		get
		{
			return _ResultTitleUrl;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidResultTitleUrl(value);
			_ResultTitleUrl = value;
			OnAfterChange();
		}
	}

	public string GroupTemplateId
	{
		get
		{
			return _GroupTemplateId;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidGroupTemplate(value);
			ThrowIfSameGroupAndItemTemplate(_ItemTemplateId, value);
			_GroupTemplateId = value;
			OnAfterChange();
		}
	}

	public string ItemTemplateId
	{
		get
		{
			return _ItemTemplateId;
		}
		set
		{
			OnPreChange();
			ThrowIfInvalidItemTemplate(value);
			ThrowIfSameGroupAndItemTemplate(value, _GroupTemplateId);
			_ItemTemplateId = value;
			OnAfterChange();
		}
	}

	public bool AlwaysShow
	{
		get
		{
			return _AlwaysShow;
		}
		set
		{
			OnPreChange();
			_AlwaysShow = value;
			OnAfterChange();
		}
	}

	public bool EnableOnAllPages
	{
		get
		{
			return (_EnableOnClickThroughOptions & QueryActionEnableOnClickThroughOptions.NextPage) == QueryActionEnableOnClickThroughOptions.NextPage;
		}
		set
		{
			if (value)
			{
				_EnableOnClickThroughOptions |= QueryActionEnableOnClickThroughOptions.NextPage;
			}
			else
			{
				_EnableOnClickThroughOptions &= ~QueryActionEnableOnClickThroughOptions.NextPage;
			}
		}
	}

	public bool EnableOnRefinement
	{
		get
		{
			return (_EnableOnClickThroughOptions & QueryActionEnableOnClickThroughOptions.Refinement) == QueryActionEnableOnClickThroughOptions.Refinement;
		}
		set
		{
			if (value)
			{
				_EnableOnClickThroughOptions |= QueryActionEnableOnClickThroughOptions.Refinement;
			}
			else
			{
				_EnableOnClickThroughOptions &= ~QueryActionEnableOnClickThroughOptions.Refinement;
			}
		}
	}

	internal override QueryRule Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
			if (_QueryTransform != null)
			{
				_QueryTransform.ParentRule = value;
			}
		}
	}

	internal CreateResultBlockAction(QueryRule parent)
		: base(parent)
	{
		_QueryTransform = new QueryTransform(this);
		_ResultTitle = new MultiLingualString<CreateResultBlockAction>(256, GetSSAInstalledLanguage(), this);
		_EnableOnClickThroughOptions = QueryActionEnableOnClickThroughOptions.NextPage | QueryActionEnableOnClickThroughOptions.Refinement;
	}

	internal CreateResultBlockAction(CreateResultBlockAction source, QueryRule parent)
		: base(parent)
	{
		_GroupTemplateId = source._GroupTemplateId;
		_ItemTemplateId = source._ItemTemplateId;
		if (source._ResultTitle != null)
		{
			_ResultTitle = source._ResultTitle.Copy(this);
		}
		_ResultTitleUrl = source._ResultTitleUrl;
		AlwaysShow = source.AlwaysShow;
		if (source._QueryTransform != null)
		{
			_QueryTransform = source._QueryTransform.Copy(this);
		}
	}

	internal override QueryAction Copy(QueryRule targetParent)
	{
		return new CreateResultBlockAction(this, targetParent);
	}

	internal static void ThrowIfInvalidResultTitle(string value, bool addParameterName = true)
	{
		DataVerification.ThrowIfInvalidString(value, addParameterName ? "ResultTitle" : string.Empty, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 256);
	}

	internal static void ThrowIfInvalidResultTitleUrl(string value, bool addParameterName = true)
	{
		DataVerification.ThrowIfInvalidString(value, addParameterName ? "ResultTitleUrl" : string.Empty, StringRestrictions.MustNotBeTooLong, 2048);
	}

	internal static void ThrowIfInvalidGroupTemplate(string value, bool addParameterName = true)
	{
		DataVerification.ThrowIfInvalidString(value, addParameterName ? "GroupTemplateId" : string.Empty, StringRestrictions.MustNotBeTooLong, 2048);
	}

	internal static void ThrowIfInvalidItemTemplate(string value, bool addParameterName = true)
	{
		DataVerification.ThrowIfInvalidString(value, addParameterName ? "ItemTemplateId" : string.Empty, StringRestrictions.MustNotBeTooLong, 2048);
	}

	internal static void ThrowIfSameGroupAndItemTemplate(string itemTemplate, string groupTemplate)
	{
		if (string.IsNullOrWhiteSpace(itemTemplate) || string.IsNullOrWhiteSpace(groupTemplate) || !itemTemplate.Equals(groupTemplate, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryRules_SameGroupAndItemTemplateError));
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("CreateResultBlockAction: Id={0}, ResultTitle={1}", base.Id, ResultTitle.DefaultLanguageString);
		if (_QueryTransform != null)
		{
			stringBuilder.AppendFormat(", QueryTransform: {0}", QueryTransform.ToString());
		}
		stringBuilder.Append(". ");
		return stringBuilder.ToString();
	}

	internal int GetSSAInstalledLanguage()
	{
		return Parent.DefaultLanguageLCID;
	}
}
