namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal interface IBinaryWritable
{
	string Serialize();

	void Deserialize(string EncodedId);
}
