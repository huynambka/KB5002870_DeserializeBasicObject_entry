namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToDataEdit
{
	private readonly ConvertToDataEditFromWebProj m_fromWebProj = new ConvertToDataEditFromWebProj();

	private readonly ConvertToDataEditFromDatabase m_fromDatabase = new ConvertToDataEditFromDatabase();

	public ConvertToDataEditFromWebProj FromWebProj => m_fromWebProj;

	public ConvertToDataEditFromDatabase FromDatabase => m_fromDatabase;
}
