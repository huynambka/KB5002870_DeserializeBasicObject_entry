using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AssignBestBetsAction : QueryAction
{
	[DataMember]
	internal BestBetIdCollection BestBetIdCollection { get; set; }

	public BestBetIdCollection BestBetIds => BestBetIdCollection;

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

	internal override QueryActionType Type => QueryActionType.AssignBestBet;

	internal override QueryRule Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
			if (BestBetIdCollection != null)
			{
				BestBetIdCollection.ParentRule = value;
			}
		}
	}

	internal AssignBestBetsAction(QueryRule parent)
		: base(parent)
	{
		BestBetIdCollection = new BestBetIdCollection(this);
		_EnableOnClickThroughOptions = QueryActionEnableOnClickThroughOptions.None;
		base.LicenseRequired = LicenseType.Standard;
	}

	internal AssignBestBetsAction(AssignBestBetsAction source, QueryRule parent)
		: base(parent)
	{
		BestBetIdCollection = new BestBetIdCollection(this);
	}

	internal override QueryAction Copy(QueryRule targetParent)
	{
		return new AssignBestBetsAction(this, targetParent);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("AssignBestBetsAction: Id={0}, ", base.Id);
		if (BestBetIds != null)
		{
			stringBuilder.Append("BestBets: ");
			bool flag = true;
			IEnumerable<BestBet> bestBetsFromIds = BestBetIdCollection.GetBestBetsFromIds();
			foreach (BestBet item in bestBetsFromIds)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				flag = false;
				stringBuilder.AppendFormat("({0})", item.ToString());
			}
		}
		stringBuilder.Append(". ");
		return stringBuilder.ToString();
	}
}
