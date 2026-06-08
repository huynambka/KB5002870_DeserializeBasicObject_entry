namespace Microsoft.SharePoint.FileSync;

internal class SyncKnowledge
{
	public static SyncKnowledge Empty = new SyncKnowledge();

	public string ExternalSecurityStateToken { get; set; }

	public SyncKnowledgeFlags Flags { get; set; }
}
