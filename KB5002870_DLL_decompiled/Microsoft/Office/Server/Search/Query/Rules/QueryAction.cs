using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public abstract class QueryAction : IUpdateChecker
{
	private const int MaxResultTableTypeLength = 64;

	protected QueryRule _Parent;

	[DataMember]
	internal string _ResultTableType;

	[DataMember]
	internal QueryActionEnableOnClickThroughOptions _EnableOnClickThroughOptions;

	internal abstract QueryActionType Type { get; }

	[DataMember]
	public Guid Id { get; internal set; }

	[DataMember]
	internal LicenseType LicenseRequired { get; set; }

	public bool IsReadOnly
	{
		get
		{
			if (Parent != null)
			{
				return Parent.IsReadOnly;
			}
			return false;
		}
	}

	public string ResultTableType
	{
		get
		{
			return _ResultTableType;
		}
		set
		{
			OnPreChange();
			DataVerification.ThrowIfInvalidString(value, "ResultTableType", StringRestrictions.MustNotBeTooLong, 64);
			_ResultTableType = value;
			OnAfterChange();
		}
	}

	internal abstract QueryRule Parent { get; set; }

	internal QueryAction(QueryRule parent)
	{
		Parent = parent;
		_ResultTableType = null;
		LicenseRequired = LicenseType.Enterprise;
	}

	internal QueryAction(QueryAction source, QueryRule parent)
	{
		Id = Guid.NewGuid();
		_Parent = parent;
		ResultTableType = source.ResultTableType;
		LicenseRequired = source.LicenseRequired;
		_EnableOnClickThroughOptions = source._EnableOnClickThroughOptions;
	}

	internal abstract QueryAction Copy(QueryRule targetParent);

	internal static QueryAction CreateQueryAction(QueryActionType actionType, QueryRule parent)
	{
		QueryAction queryAction = null;
		queryAction = actionType switch
		{
			QueryActionType.ChangeQuery => new ChangeQueryAction(parent), 
			QueryActionType.AssignBestBet => new AssignBestBetsAction(parent), 
			_ => new CreateResultBlockAction(parent), 
		};
		queryAction.Id = Guid.NewGuid();
		return queryAction;
	}

	public void OnPreChange(string objectName)
	{
		if (Parent != null)
		{
			Parent.OnPreChange(objectName);
		}
	}

	internal void OnPreChange()
	{
		OnPreChange(GetType().Name);
	}

	public void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}
}
