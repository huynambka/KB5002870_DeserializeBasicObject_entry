using System;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public abstract class SPComplianceItemContainer : ComplianceItemContainer
{
	private ContentIterator contentIterator;

	public ContentIterator ContentIterator
	{
		get
		{
			if (contentIterator == null)
			{
				contentIterator = new ContentIterator();
			}
			return contentIterator;
		}
		protected set
		{
			contentIterator = value;
		}
	}

	public abstract SPWeb SearchContextWeb { get; }

	public abstract string SearchScopePath { get; }

	public override Workload Workload => Workload.SharePoint;

	public abstract Guid WebApplicationId { get; }
}
