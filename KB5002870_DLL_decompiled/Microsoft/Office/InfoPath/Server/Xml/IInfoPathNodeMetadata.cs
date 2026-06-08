namespace Microsoft.Office.InfoPath.Server.Xml;

internal interface IInfoPathNodeMetadata
{
	InfoPathNodeMetadata Metadata { get; set; }

	bool Exists { get; }
}
