namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToDatabase
{
	private readonly ConvertToDatabaseFromDataEdit m_fromDataEdit = new ConvertToDatabaseFromDataEdit();

	private readonly ConvertToDatabaseFromWebProj m_fromWebProj = new ConvertToDatabaseFromWebProj();

	public ConvertToDatabaseFromDataEdit FromDataEdit => m_fromDataEdit;

	public ConvertToDatabaseFromWebProj FromWebProj => m_fromWebProj;
}
