using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public enum DistinguishedFolderIdNameType
{
	calendar,
	contacts,
	deleteditems,
	drafts,
	inbox,
	journal,
	notes,
	outbox,
	sentitems,
	tasks,
	msgfolderroot,
	publicfoldersroot,
	root,
	junkemail,
	searchfolders,
	voicemail
}
