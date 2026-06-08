namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToWebProj
{
	private readonly ConvertToWebProjFromDataEdit m_fromDataEdit = new ConvertToWebProjFromDataEdit();

	private readonly ConvertToWebProjFromDatabase m_fromDatabase = new ConvertToWebProjFromDatabase();

	public ConvertToWebProjFromDataEdit FromDataEdit => m_fromDataEdit;

	public ConvertToWebProjFromDatabase FromDatabase => m_fromDatabase;
}
