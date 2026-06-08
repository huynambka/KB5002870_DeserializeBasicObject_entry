using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
public enum WebObjectDatabaseRelationshipType
{
	IssueToTaskGeneral = 2,
	IssueToRiskGeneral = 3,
	IssueToIssueGeneral = 4,
	RiskToRiskGeneral = 9,
	RiskToIssueGeneral = 10,
	DeliverableTaskProvider = 11,
	DeliverableTaskConsumer = 12,
	DeliverableProjectProvider = 13,
	DeliverableProjectConsumer = 14,
	RiskToTaskGeneral = 15,
	TaskToTaskGeneral = 16,
	TaskToRiskGeneral = 17,
	TaskToIssueGeneral = 18
}
