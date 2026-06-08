using System;
using System.Data;
using System.Linq.Expressions;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface IResultItemBuilder
{
	object ResultItem { get; }

	Type ResultItemType { get; }

	ParameterExpression CurrentOdataResultItemParameter { get; }

	void Setup(ICommandBuilder commandBuilder);

	void AppendToResultItem(IDataReader dataRecord);

	void SetCustomItemBuilderExpression(MemberInitExpression newCustomItem);

	void CurrentOdataResultItemParameterReferenceEncountered();

	void InitializeResultItem(IDataReader dataRecord);

	bool IsSameItem(IDataReader dataRecord);
}
