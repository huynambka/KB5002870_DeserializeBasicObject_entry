using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IIdeasListWrapper : IDisposable
{
	Guid WebId { get; }

	Guid ListId { get; }

	int ItemId { get; }

	Guid ProjectUid { get; set; }

	Guid ProjectPublishJobId { get; set; }

	string ProjectStatus { get; set; }

	Dictionary<string, string> XmlMappings { get; }

	object this[string fieldName] { get; }

	object this[Guid fieldId] { get; }

	SPFieldType GetSPType(string fieldName);
}
